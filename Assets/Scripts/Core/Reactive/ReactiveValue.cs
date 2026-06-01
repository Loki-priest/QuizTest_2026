using System;
using System.Collections.Generic;

namespace QuizPlease.Core.Reactive
{
    /// <summary>
    /// Реактивное значение с подписками и уведомлением слушателей при изменении.
    /// </summary>
    public sealed class ReactiveValue<T> : IReadOnlyReactiveValue<T>
    {
        private readonly List<Action<T>> _subscribers = new();
        private readonly List<Action<T>> _dispatchBuffer = new();

        public ReactiveValue(T initialValue)
        {
            Value = initialValue;
        }

        public T Value { get; private set; }

        public IDisposable Subscribe(Action<T> callback, bool invokeImmediately = true)
        {
            if (callback == null)
                throw new ArgumentNullException(nameof(callback));

            _subscribers.Add(callback);

            if (invokeImmediately)
                callback.Invoke(Value);

            return DisposableAction.Create(() => _subscribers.Remove(callback));
        }

        public void SetValue(T value)
        {
            if (EqualityComparer<T>.Default.Equals(Value, value))
                return;

            Value = value;
            Notify(value);
        }

        private void Notify(T value)
        {
            _dispatchBuffer.Clear();
            _dispatchBuffer.AddRange(_subscribers);

            for (int i = 0; i < _dispatchBuffer.Count; i++)
            {
                if (_subscribers.Contains(_dispatchBuffer[i]))
                    _dispatchBuffer[i].Invoke(value);
            }

            _dispatchBuffer.Clear();
        }
    }
}
