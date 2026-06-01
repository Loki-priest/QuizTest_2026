using System;

namespace QuizPlease.Core.UI
{
    /// <summary>
    /// Обобщенное представление, хранящее и проверяющее привязанный ViewModel.
    /// </summary>
    public abstract class UIView<TViewModel> : UIView where TViewModel : IUIViewModel
    {
        protected TViewModel ViewModel { get; private set; }

        public void Construct(TViewModel viewModel)
        {
            ViewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        }

        protected void EnsureConstructed()
        {
            if (ViewModel == null)
                throw new InvalidOperationException($"{GetType().Name} is not constructed with a view model.");
        }
    }
}
