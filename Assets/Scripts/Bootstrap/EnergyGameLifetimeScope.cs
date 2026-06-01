using QuizPlease.Energy;
using QuizPlease.Energy.UI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace QuizPlease.Bootstrap
{
    /// <summary>
    /// Корневой DI-контейнер сцены: регистрирует настройки, сервис энергии, VM и View.
    /// </summary>
    public sealed class EnergyGameLifetimeScope : LifetimeScope
    {
        [SerializeField] private EnergySettings _energySettings;
        [SerializeField] private EnergyBarUIView _energyBarView;

        protected override void Configure(IContainerBuilder builder)
        {
            if (_energySettings == null)
                throw new MissingReferenceException($"{nameof(EnergySettings)} asset is not assigned to {nameof(EnergyGameLifetimeScope)}.");

            if (_energyBarView == null)
                throw new MissingReferenceException($"{nameof(EnergyBarUIView)} is not assigned.");

            builder.RegisterInstance(_energySettings);
            builder.Register<EnergyService>(Lifetime.Singleton).As<IEnergyService>();
            builder.Register<EnergyBarUIViewModel>(Lifetime.Singleton);
            builder.RegisterComponent(_energyBarView);
            builder.RegisterEntryPoint<AppEntryPoint>();
        }
    }
}
