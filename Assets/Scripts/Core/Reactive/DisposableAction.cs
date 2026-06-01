using System;

namespace QuizPlease.Core.Reactive
{
    /// <summary>
    /// Обертка над Action, превращающая его в одноразовый IDisposable.
    /// </summary>
    public sealed class DisposableAction : IDisposable
    {
        private Action _disposeAction;
        private bool _isDisposed;

        private DisposableAction(Action disposeAction)
        {
            _disposeAction = disposeAction ?? throw new ArgumentNullException(nameof(disposeAction));
        }

        public static IDisposable Create(Action disposeAction)
        {
            return new DisposableAction(disposeAction);
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;
            _disposeAction.Invoke();
            _disposeAction = null;
        }
    }
}
