using UnityEngine;
using UnityEngine.UI;
using UIManagement;

namespace UISystem.Examples
{
    public class GameMenu : UIPanel
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _exitButton;

        private SettingsPanel _settingsPanel;

        protected override void Awake()
        {
            base.Awake();
            
            _playButton?.onClick.AddListener(OnPlayClicked);
            _settingsButton?.onClick.AddListener(OnSettingsClicked);
            _exitButton?.onClick.AddListener(OnExitClicked);

            OnShowCompleted += () => Debug.Log("Game Menu показано!");
            OnHideCompleted += () => Debug.Log("Game Menu скрыто!");
        }

        public void SetSettingsPanel(SettingsPanel settingsPanel)
        {
            _settingsPanel = settingsPanel;
        }

        private async void OnPlayClicked()
        {
            await Hide();
        }

        private async void OnSettingsClicked()
        {
            if (_settingsPanel != null)
            {
                await _settingsPanel.Show();
            }
        }

        private void OnExitClicked()
        {
            Application.Quit();
        }

        private void OnDestroy()
        {
            _playButton?.onClick.RemoveListener(OnPlayClicked);
            _settingsButton?.onClick.RemoveListener(OnSettingsClicked);
            _exitButton?.onClick.RemoveListener(OnExitClicked);
        }
    }
}
