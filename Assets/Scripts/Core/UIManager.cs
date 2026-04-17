using System;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace UISystem
{
    public static class UIManager
    {
        private static readonly Dictionary<Type, UIPanel> _panels = new();
        private static readonly Dictionary<Type, UIPanel> _prefabs = new();
        private static Canvas _canvas;
        private static Transform _canvasTransform;
        private static UIManagerSettings _settings;
        private static bool _isInitialized;

        private static void EnsureInitialized()
        {
            if (_isInitialized)
                return;

            LoadSettings();
            CreateCanvas();
            _isInitialized = true;
        }

        private static void LoadSettings()
        {
            _settings = Resources.Load<UIManagerSettings>("UIManagerSettings");
            
            if (_settings == null)
            {
                Debug.LogError("[UIManager] UIManagerSettings not found in Resources folder! Create it via Assets/Create/UI System/UI Manager Settings");
            }
        }

        private static void CreateCanvas()
        {
            if (_settings?.CanvasPrefab == null)
            {
                Debug.LogError("[UIManager] Canvas prefab is not assigned in UIManagerSettings!");
                CreateDefaultCanvas();
                return;
            }

            _canvas = UnityEngine.Object.Instantiate(_settings.CanvasPrefab);
            _canvas.name = "[UIManager] Canvas";
            _canvasTransform = _canvas.transform;
            UnityEngine.Object.DontDestroyOnLoad(_canvas.gameObject);
        }

        private static void CreateDefaultCanvas()
        {
            var canvasGO = new GameObject("[UIManager] Canvas (Default)");
            _canvas = canvasGO.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 100;
            
            var scaler = canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            
            _canvasTransform = _canvas.transform;
            UnityEngine.Object.DontDestroyOnLoad(canvasGO);
            
            Debug.LogWarning("[UIManager] Created default Canvas. Consider creating a Canvas prefab and assigning it in UIManagerSettings.");
        }
        
        public static T Instantiate<T>(T prefab) where T : UIPanel
        {
            EnsureInitialized();
            
            var type = typeof(T);
            
            if (_prefabs.ContainsKey(type))
            {
                Debug.LogWarning($"[UIManager] Prefab of type {type.Name} is already registered. Replacing.");
            }
            
            _prefabs[type] = prefab;
            
            var instance = UnityEngine.Object.Instantiate(prefab, _canvasTransform) as T;
            instance.HideImmediate();
            
            return instance;
        }
        
        public static void RegisterPrefab<T>(T prefab) where T : UIPanel
        {
            EnsureInitialized();
            
            var type = typeof(T);
            
            if (_prefabs.ContainsKey(type))
            {
                Debug.LogWarning($"[UIManager] Prefab of type {type.Name} is already registered. Replacing.");
            }
            
            _prefabs[type] = prefab;
        }

        public static void RegisterPrefab(UIPanel prefab)
        {
            EnsureInitialized();
            
            var type = prefab.GetType();
            
            if (_prefabs.ContainsKey(type))
            {
                Debug.LogWarning($"[UIManager] Prefab of type {type.Name} is already registered. Replacing.");
            }
            
            _prefabs[type] = prefab;
        }

        private static T CreatePanel<T>() where T : UIPanel
        {
            var type = typeof(T);
            
            if (!_prefabs.TryGetValue(type, out var prefab))
            {
                Debug.LogError($"[UIManager] Prefab for panel type {type.Name} is not registered. Call RegisterPrefab first.");
                return null;
            }

            var instance = UnityEngine.Object.Instantiate(prefab, _canvasTransform) as T;
            instance.HideImmediate();
            
            return instance;
        }

        public static void Unregister<T>() where T : UIPanel
        {
            _panels.Remove(typeof(T));
        }

        public static async UniTask Show<T>(Action onComplete = null) where T : UIPanel
        {
            EnsureInitialized();
            
            var panel = GetOrCreatePanel<T>();
            if (panel == null)
                return;

            await panel.Show();
            onComplete?.Invoke();
        }

        public static async UniTask Hide<T>(Action onComplete = null) where T : UIPanel
        {
            var panel = GetPanel<T>();
            if (panel == null)
                return;

            await panel.Hide();
            onComplete?.Invoke();
        }

        public static void ShowImmediate<T>() where T : UIPanel
        {
            EnsureInitialized();
            
            var panel = GetOrCreatePanel<T>();
            if (panel == null)
                return;

            panel.ShowImmediate();
        }

        public static void HideImmediate<T>() where T : UIPanel
        {
            var panel = GetPanel<T>();
            if (panel == null)
                return;

            panel.HideImmediate();
        }

        public static async UniTask HideAll(Action onComplete = null)
        {
            var tasks = new List<UniTask>();
            
            foreach (var panel in _panels.Values)
            {
                if (panel.State == UIPanelState.Visible || panel.State == UIPanelState.Showing)
                {
                    tasks.Add(panel.Hide());
                }
            }

            await UniTask.WhenAll(tasks);
            onComplete?.Invoke();
        }

        private static T GetOrCreatePanel<T>() where T : UIPanel
        {
            var type = typeof(T);
            
            if (_panels.TryGetValue(type, out var existingPanel))
            {
                return existingPanel as T;
            }

            var newPanel = CreatePanel<T>();
            if (newPanel != null)
            {
                _panels[type] = newPanel;
            }
            
            return newPanel;
        }

        public static T GetPanel<T>() where T : UIPanel
        {
            if (_panels.TryGetValue(typeof(T), out var panel))
            {
                return panel as T;
            }

            return null;
        }

        public static bool IsVisible<T>() where T : UIPanel
        {
            var panel = GetPanel<T>();
            return panel != null && panel.State == UIPanelState.Visible;
        }

        public static UIPanelState GetState<T>() where T : UIPanel
        {
            var panel = GetPanel<T>();
            return panel?.State ?? UIPanelState.Hidden;
        }

        public static void DestroyPanel<T>() where T : UIPanel
        {
            var type = typeof(T);
            
            if (_panels.TryGetValue(type, out var panel))
            {
                UnityEngine.Object.Destroy(panel.gameObject);
                _panels.Remove(type);
            }
        }

        public static void Clear()
        {
            foreach (var panel in _panels.Values)
            {
                if (panel != null)
                {
                    UnityEngine.Object.Destroy(panel.gameObject);
                }
            }
            
            _panels.Clear();
            _prefabs.Clear();
            
            if (_canvas != null)
            {
                UnityEngine.Object.Destroy(_canvas.gameObject);
                _canvas = null;
                _canvasTransform = null;
            }
            
            _isInitialized = false;
        }

        public static Canvas GetCanvas() => _canvas;
    }
}
