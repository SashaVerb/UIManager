using Cysharp.Threading.Tasks;
using UnityEngine;
using UIManagement;

namespace UISystem.Examples
{
    public class GameController : MonoBehaviour
    {
        [SerializeField] private GameMenu _gameMenuPrefab;
        [SerializeField] private HealthView _healthViewPrefab;
        [SerializeField] private SettingsPanel _settingsPanelPrefab;

        private GameMenu _gameMenu;
        private HealthView _healthView;
        private SettingsPanel _settingsPanel;

        private async void Start()
        {
            _gameMenu = UIManager.Instantiate(_gameMenuPrefab);
            _healthView = UIManager.Instantiate(_healthViewPrefab);
            _settingsPanel = UIManager.Instantiate(_settingsPanelPrefab);

            _gameMenu.SetSettingsPanel(_settingsPanel);

            await _gameMenu.Show();
            await _healthView.Show();
        }

        private async void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_settingsPanel != null && _settingsPanel.IsVisible)
                {
                    await _settingsPanel.Hide();
                }
                else if (_gameMenu != null && _gameMenu.IsVisible)
                {
                    await _gameMenu.Hide();
                }
                else if (_gameMenu != null)
                {
                    await _gameMenu.Show();
                }
            }

            if (Input.GetKeyDown(KeyCode.H))
            {
                if (_healthView != null)
                {
                    if (_healthView.IsVisible)
                    {
                        await _healthView.Hide();
                    }
                    else
                    {
                        await _healthView.Show();
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                _healthView?.TakeDamage(10f);
            }
        }
    }
}
