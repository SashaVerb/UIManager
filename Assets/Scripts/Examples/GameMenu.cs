using UnityEngine;
using UnityEngine.UI;

namespace UISystem.Examples
{
    public class GameMenu : UIPanel
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _exitButton;

        protected override void Awake()
        {
            base.Awake();
            
            _playButton?.onClick.AddListener(OnPlayClicked);
            _settingsButton?.onClick.AddListener(OnSettingsClicked);
            _exitButton?.onClick.AddListener(OnExitClicked);
        }

        protected override void OnShowComplete()
        {
            Debug.Log("Game Menu показано!");
        }

        protected override void OnHideComplete()
        {
            Debug.Log("Game Menu скрыто!");
        }

        private async void OnPlayClicked()
        {
            await UIManager.Hide<GameMenu>();
        }

        private async void OnSettingsClicked()
        {
            await UIManager.Show<SettingsPanel>();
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
