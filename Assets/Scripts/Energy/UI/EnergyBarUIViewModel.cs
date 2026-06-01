using System;
using QuizPlease.Core.Reactive;
using QuizPlease.Core.UI;

namespace QuizPlease.Energy.UI
{
    /// <summary>
    /// ViewModel полосы энергии: предоставляет данные для UI и команду траты энергии.
    /// </summary>
    public sealed class EnergyBarUIViewModel : IUIViewModel
    {
        private readonly IEnergyService _energyService;
        private readonly EnergySettings _settings;

        public EnergyBarUIViewModel(IEnergyService energyService, EnergySettings settings)
        {
            _energyService = energyService ?? throw new ArgumentNullException(nameof(energyService));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public IReadOnlyReactiveValue<int> Current => _energyService.Current;
        public IReadOnlyReactiveValue<float> SecondsToNext => _energyService.SecondsToNext;

        public int MaxEnergy => _settings.MaxEnergy;
        public int SpendAmount => 10;

        public void Spend()
        {
            _energyService.TrySpend(SpendAmount);
        }
    }
}
