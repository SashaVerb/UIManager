using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UIManagement;

namespace UISystem.Examples
{
    public class HealthView : UIPanel
    {
        [SerializeField] private Slider _healthSlider;
        [SerializeField] private TextMeshProUGUI _healthText;

        private float _currentHealth = 100f;
        private float _maxHealth = 100f;

        public void SetHealth(float current, float max)
        {
            _currentHealth = current;
            _maxHealth = max;
            UpdateUI();
        }

        public void TakeDamage(float damage)
        {
            _currentHealth = Mathf.Max(0, _currentHealth - damage);
            UpdateUI();
        }

        public void Heal(float amount)
        {
            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (_healthSlider != null)
            {
                _healthSlider.value = _currentHealth / _maxHealth;
            }

            if (_healthText != null)
            {
                _healthText.text = $"{_currentHealth:F0} / {_maxHealth:F0}";
            }
        }

        protected override void Awake()
        {
            base.Awake();
            OnShowStarted += UpdateUI;
        }
    }
}
