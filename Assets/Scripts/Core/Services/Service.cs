using System.Threading;
using Cysharp.Threading.Tasks;

namespace QuizPlease.Core.Services
{
    /// <summary>
    /// Базовый класс сервиса с асинхронными методами инициализации и освобождения.
    /// </summary>
    public abstract class Service : IService
    {
        public virtual UniTask InitializeAsync(CancellationToken cancellationToken)
        {
            return UniTask.CompletedTask;
        }

        public virtual UniTask ReleaseAsync(CancellationToken cancellationToken)
        {
            return UniTask.CompletedTask;
        }
    }
}
