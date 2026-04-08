using Cysharp.Threading.Tasks;
using UnityEngine;

namespace UISystem.Examples
{
    public class GameController : MonoBehaviour
    {
        [SerializeField] private GameMenu _gameMenuPrefab;
        [SerializeField] private HealthView _healthViewPrefab;
        [SerializeField] private SettingsPanel _settingsPanelPrefab;

        private void Awake()
        {
            UIManager.RegisterPrefab(_gameMenuPrefab);
            UIManager.RegisterPrefab(_healthViewPrefab);
            UIManager.RegisterPrefab(_settingsPanelPrefab);
        }

        private void Start()
        {
            UIManager.Show<GameMenu>();
            UIManager.Show<HealthView>();
        }

        private async void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (UIManager.IsVisible<SettingsPanel>())
                {
                    await UIManager.Hide<SettingsPanel>();
                }
                else if (UIManager.IsVisible<GameMenu>())
                {
                    await UIManager.Hide<GameMenu>();
                }
                else
                {
                    await UIManager.Show<GameMenu>();
                }
            }

            if (Input.GetKeyDown(KeyCode.H))
            {
                var healthView = UIManager.GetPanel<HealthView>();
                if (healthView != null)
                {
                    if (UIManager.IsVisible<HealthView>())
                    {
                        await UIManager.Hide<HealthView>();
                    }
                    else
                    {
                        await UIManager.Show<HealthView>();
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                var healthView = UIManager.GetPanel<HealthView>();
                healthView?.TakeDamage(10f);
            }
        }
    }
}
