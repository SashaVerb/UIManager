using System;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace UISystem
{
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class UIPanel : MonoBehaviour
    {
        [SerializeField] private UIPanelAnimator _animator;
        
        [field: SerializeField] public CanvasGroup CanvasGroupComponent { get; private set; }
        
        public UIPanelState State { get; private set; } = UIPanelState.Hidden;

        public bool IsInteractable => State == UIPanelState.Visible;
        
        public event Action OnShowStarted;
        public event Action OnShowCompleted;
        public event Action OnHideStarted;
        public event Action OnHideCompleted;

        protected virtual void Awake()
        {
            _animator.SetupInitialState(this);
            SetInteractable(false);
        }

        public async UniTask Show()
        {
            if (State == UIPanelState.Visible || State == UIPanelState.Showing)
                return;

            State = UIPanelState.Showing;
            gameObject.SetActive(true);
            SetInteractable(false);
            
            OnShowStarted?.Invoke();
            OnShowStart();

            if (_animator != null)
            {
                await _animator.AnimateShow(this);
            }

            State = UIPanelState.Visible;
            SetInteractable(true);
            
            OnShowCompleted?.Invoke();
            OnShowComplete();
        }

        public async UniTask Hide()
        {
            if (State == UIPanelState.Hidden || State == UIPanelState.Hiding)
                return;

            State = UIPanelState.Hiding;
            SetInteractable(false);
            
            OnHideStarted?.Invoke();
            OnHideStart();

            if (_animator != null)
            {
                await _animator.AnimateHide(this);
            }

            State = UIPanelState.Hidden;
            gameObject.SetActive(false);
            
            OnHideCompleted?.Invoke();
            OnHideComplete();
        }

        public void ShowImmediate()
        {
            State = UIPanelState.Visible;
            gameObject.SetActive(true);
            SetInteractable(true);
        }

        public void HideImmediate()
        {
            State = UIPanelState.Hidden;
            gameObject.SetActive(false);
            SetInteractable(false);
        }

        private void SetInteractable(bool interactable)
        {
            if(CanvasGroupComponent != null)
                CanvasGroupComponent.blocksRaycasts = interactable;
        }

        protected virtual void OnShowStart() { }
        protected virtual void OnShowComplete() { }
        protected virtual void OnHideStart() { }
        protected virtual void OnHideComplete() { }

        private void OnValidate()
        {
            CanvasGroupComponent = GetComponent<CanvasGroup>();
        }
    }
}
