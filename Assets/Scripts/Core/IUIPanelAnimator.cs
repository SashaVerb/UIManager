using Cysharp.Threading.Tasks;

namespace UISystem
{
    public interface IUIPanelAnimator
    {
        UniTask AnimateShow(UIPanel panel);
        UniTask AnimateHide(UIPanel panel);
        void SetupInitialState(UIPanel panel);
    }
}
