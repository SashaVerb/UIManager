using UnityEngine;
using Cysharp.Threading.Tasks;

namespace UISystem
{
    public abstract class UIPanelAnimator : ScriptableObject
    {
        public abstract UniTask AnimateShow(UIPanel panel);
        public abstract UniTask AnimateHide(UIPanel panel);
        public abstract void SetupInitialState(UIPanel panel);
    }
}
