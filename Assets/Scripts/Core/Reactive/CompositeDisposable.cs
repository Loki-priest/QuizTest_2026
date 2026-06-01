using System;
using System.Collections.Generic;

namespace QuizPlease.Core.Reactive
{
    /// <summary>
    /// Хранит набор IDisposable и освобождает их одним вызовом в обратном порядке.
    /// </summary>
    public sealed class CompositeDisposable : IDisposable
    {
        private readonly List<IDisposable> _items = new();
        private bool _isDisposed;

        public void Add(IDisposable disposable)
        {
            if (disposable == null)
                throw new ArgumentNullException(nameof(disposable));

            if (_isDisposed)
            {
                disposable.Dispose();
                return;
            }

            _items.Add(disposable);
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;

            for (int i = _items.Count - 1; i >= 0; i--)
                _items[i].Dispose();

            _items.Clear();
        }
    }
}
