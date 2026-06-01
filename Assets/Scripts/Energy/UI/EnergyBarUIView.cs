using QuizPlease.Core.Reactive;
using QuizPlease.Core.UI;
using UnityEngine;
using UnityEngine.UI;

namespace QuizPlease.Energy.UI
{
    /// <summary>
    /// Unity-представление полосы энергии: связывает UI-элементы с данными ViewModel.
    /// </summary>
    public sealed class EnergyBarUIView : UIView<EnergyBarUIViewModel>
    {
        [SerializeField] private Text _currentText;
        [SerializeField] private Image _secondsToNextFill;
        [SerializeField] private Button _spendButton;

        private CompositeDisposable _bindings;

        public void AssignReferences(Text currentText, Image secondsToNextFill, Button spendButton)
        {
            _currentText = currentText;
            _secondsToNextFill = secondsToNextFill;
            _spendButton = spendButton;
        }

        protected override void OnInitialize()
        {
            base.OnInitialize();
            EnsureConstructed();
            EnsureSerializedReferences();

            _bindings = new CompositeDisposable();

            _bindings.Add(ViewModel.Current.Subscribe(OnCurrentChanged));
            _bindings.Add(ViewModel.SecondsToNext.Subscribe(OnSecondsToNextChanged));

            _spendButton.onClick.AddListener(OnSpendClicked);
            _bindings.Add(DisposableAction.Create(() => _spendButton.onClick.RemoveListener(OnSpendClicked)));
        }

        protected override void OnRelease()
        {
            _bindings?.Dispose();
            _bindings = null;

            base.OnRelease();
        }

        private void OnCurrentChanged(int current)
        {
            _currentText.text = $"{current} / {ViewModel.MaxEnergy}";
            _spendButton.interactable = current >= ViewModel.SpendAmount;
        }

        private void OnSecondsToNextChanged(float progress)
        {
            _secondsToNextFill.fillAmount = Mathf.Clamp01(progress);
        }

        private void OnSpendClicked()
        {
            ViewModel.Spend();
        }

        private void EnsureSerializedReferences()
        {
            if (_currentText == null)
                throw new MissingReferenceException($"{nameof(_currentText)} is not assigned.");

            if (_secondsToNextFill == null)
                throw new MissingReferenceException($"{nameof(_secondsToNextFill)} is not assigned.");

            if (_spendButton == null)
                throw new MissingReferenceException($"{nameof(_spendButton)} is not assigned.");
        }
    }
}
