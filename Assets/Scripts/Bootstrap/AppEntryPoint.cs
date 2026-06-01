using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using QuizPlease.Energy;
using QuizPlease.Energy.UI;
using UnityEngine;
using VContainer.Unity;

namespace QuizPlease.Bootstrap
{
    /// <summary>
    /// Координирует запуск и остановку сервиса энергии и UI при старте приложения.
    /// </summary>
    public sealed class AppEntryPoint : IAsyncStartable, IDisposable
    {
        private readonly IEnergyService _energyService;
        private readonly EnergyBarUIViewModel _viewModel;
        private readonly EnergyBarUIView _view;

        private readonly CancellationTokenSource _shutdownCancellation = new();
        private bool _started;

        public AppEntryPoint(IEnergyService energyService, EnergyBarUIViewModel viewModel, EnergyBarUIView view)
        {
            _energyService = energyService ?? throw new ArgumentNullException(nameof(energyService));
            _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
            _view = view ?? throw new ArgumentNullException(nameof(view));
        }

        public async UniTask StartAsync(CancellationToken cancellationToken)
        {
            using CancellationTokenSource linkedCancellation = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                _shutdownCancellation.Token);

            await _energyService.InitializeAsync(linkedCancellation.Token);

            _view.Construct(_viewModel);
            _view.Initialize();

            _started = true;
        }

        public void Dispose()
        {
            _shutdownCancellation.Cancel();

            if (_started)
                _view.Release();

            _energyService
                .ReleaseAsync(CancellationToken.None)
                .Forget(exception => Debug.LogException(exception));

            _shutdownCancellation.Dispose();
        }
    }
}
