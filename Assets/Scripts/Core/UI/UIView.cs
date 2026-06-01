using UnityEngine;

namespace QuizPlease.Core.UI
{
    /// <summary>
    /// Базовое представление Unity с управляемым жизненным циклом Initialize/Release.
    /// </summary>
    public abstract class UIView : MonoBehaviour
    {
        private bool _isInitialized;

        public void Initialize()
        {
            if (_isInitialized)
                return;

            _isInitialized = true;
            OnInitialize();
        }

        public void Release()
        {
            if (!_isInitialized)
                return;

            OnRelease();
            _isInitialized = false;
        }

        protected virtual void OnInitialize()
        {
        }

        protected virtual void OnRelease()
        {
        }

        protected virtual void OnDestroy()
        {
            Release();
        }
    }
}
