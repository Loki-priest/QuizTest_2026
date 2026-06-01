using System;

namespace QuizPlease.Core.Reactive
{
    public interface IReadOnlyReactiveValue<T>
    {
        T Value { get; }

        IDisposable Subscribe(Action<T> callback, bool invokeImmediately = true);
    }
}
