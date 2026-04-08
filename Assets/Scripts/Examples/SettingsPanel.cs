using UnityEngine;
using UnityEngine.UI;

namespace UISystem.Examples
{
    public class SettingsPanel : UIPanel
    {
        [SerializeField] private Button _closeButton;
        [SerializeField] private Slider _volumeSlider;

        protected override void Awake()
        {
            base.Awake();
            _closeButton?.onClick.AddListener(OnCloseClicked);
        }

        private async void OnCloseClicked()
        {
            await UIManager.Hide<SettingsPanel>();
        }

        private void OnDestroy()
        {
            _closeButton?.onClick.RemoveListener(OnCloseClicked);
        }
    }
}
