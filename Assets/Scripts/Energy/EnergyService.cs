using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using QuizPlease.Core.Reactive;
using QuizPlease.Core.Services;
using UnityEngine;

namespace QuizPlease.Energy
{
    /// <summary>
    /// Сервис энергии: хранит текущее значение, обрабатывает трату и фоновую регенерацию.
    /// </summary>
    public sealed class EnergyService : Service, IEnergyService
    {
        private readonly EnergySettings _settings;
        private readonly ReactiveValue<int> _current;
        private readonly ReactiveValue<float> _secondsToNext;

        private CancellationTokenSource _regenCancellation;
        private UniTask _regenLoopTask = UniTask.CompletedTask;
        private float _regenProgress;

        public EnergyService(EnergySettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));

            _current = new ReactiveValue<int>(_settings.MaxEnergy);
            _secondsToNext = new ReactiveValue<float>(1f);
        }

        public IReadOnlyReactiveValue<int> Current => _current;
        public IReadOnlyReactiveValue<float> SecondsToNext => _secondsToNext;

        public override UniTask InitializeAsync(CancellationToken cancellationToken)
        {
            if (_regenCancellation != null)
                return UniTask.CompletedTask;

            _regenCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            _regenLoopTask = RegenLoopAsync(_regenCancellation.Token);

            return UniTask.CompletedTask;
        }

        public override async UniTask ReleaseAsync(CancellationToken cancellationToken)
        {
            CancellationTokenSource cancellation = _regenCancellation;
            if (cancellation == null)
                return;

            cancellation.Cancel();

            try
            {
                await _regenLoopTask.AttachExternalCancellation(cancellationToken);
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested || cancellationToken.IsCancellationRequested)
            {
            }
            finally
            {
                cancellation.Dispose();

                if (ReferenceEquals(_regenCancellation, cancellation))
                    _regenCancellation = null;

                _regenLoopTask = UniTask.CompletedTask;
            }
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0)
                return false;

            int current = _current.Value;
            if (current < amount)
                return false;

            bool wasFull = current >= _settings.MaxEnergy;
            _current.SetValue(current - amount);

            if (wasFull)
            {
                _regenProgress = 0f;
                _secondsToNext.SetValue(0f);
            }

            return true;
        }

        private async UniTask RegenLoopAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                int maxEnergy = _settings.MaxEnergy;

                if (_current.Value >= maxEnergy)
                {
                    _regenProgress = 1f;
                    _secondsToNext.SetValue(1f);

                    await UniTask.WaitUntil(
                        () => _current.Value < _settings.MaxEnergy,
                        PlayerLoopTiming.Update,
                        cancellationToken);

                    _regenProgress = 0f;
                    _secondsToNext.SetValue(0f);
                    continue;
                }

                float secondsPerUnit = _settings.RegenSeconds;
                _regenProgress = Mathf.Clamp01(_regenProgress + Time.deltaTime / secondsPerUnit);
                _secondsToNext.SetValue(_regenProgress);

                if (_regenProgress >= 1f)
                {
                    _current.SetValue(Mathf.Min(_current.Value + 1, maxEnergy));
                    _regenProgress = 0f;
                    _secondsToNext.SetValue(_current.Value >= maxEnergy ? 1f : 0f);
                }

                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
            }
        }
    }
}
