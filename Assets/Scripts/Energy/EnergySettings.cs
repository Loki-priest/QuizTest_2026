using UnityEngine;

namespace QuizPlease.Energy
{
    [CreateAssetMenu(fileName = "EnergySettings", menuName = "Quiz Please/Energy Settings")]
    /// <summary>
    /// Конфиг системы энергии: лимит энергии и скорость восстановления.
    /// </summary>
    public sealed class EnergySettings : ScriptableObject
    {
        [Min(1)]
        [SerializeField] private int _maxEnergy = 100;

        [Min(0.05f)]
        [SerializeField] private float _regenSeconds = 5f;

        public int MaxEnergy => Mathf.Max(1, _maxEnergy);
        public float RegenSeconds => Mathf.Max(0.05f, _regenSeconds);

#if UNITY_EDITOR
        private void OnValidate()
        {
            _maxEnergy = Mathf.Max(1, _maxEnergy);
            _regenSeconds = Mathf.Max(0.05f, _regenSeconds);
        }
#endif
    }
}
