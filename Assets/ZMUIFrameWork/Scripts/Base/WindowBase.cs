using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class WindowBase : WindowBehaviour
{
    private List<Button> mAllButtonList = new();//所有Button列表
    private List<Toggle> mAllToggleList = new();//所有Toggle列表
    private List<InputField> mAllInputList = new();//所有输入框列表
    
    private CanvasGroup mCanvasGroup;
    private CanvasGroup mUIMask;
    protected Transform mUIContent;
    protected bool mDisAbleAnim = false;//是否禁用动画

    // 初始化基类组件
    private void InitBaseComponent()
    {
        mCanvasGroup = transform.GetComponent<CanvasGroup>();
        mUIMask = transform.Find("UIMask").GetComponent<CanvasGroup>();
        mUIContent = transform.Find("UIContent").transform;
    }

    #region 生命周期
    public override void OnAwake()
    {
        base.OnAwake();
        InitBaseComponent();
    }
    public override void OnShow()
    {
        base.OnShow();
        ShowAnimation();
    }
    public override void OnUpdate()
    {
        base.OnUpdate();
    }
    public override void OnHide()
    {
        base.OnHide();
    }
    public override void OnDestroy()
    {
        base.OnDestroy();
        RemoveAllButtonListener();
        RemoveAllToggleListener();
        RemoveAllInputFieldListener();
        mAllButtonList.Clear();
        mAllToggleList.Clear();
        mAllInputList.Clear();
    }
    #endregion

    #region 动画管理
    public void ShowAnimation()
    {
        // 基础窗口不需要动画
        if (Canvas.sortingOrder > 90 && mDisAbleAnim == false)
        {
            // Mask动画
            // mUIMask.alpha = 0;
            // mUIMask.DOFade(1, 0.2f);
            // 缩放动画
            mUIContent.localScale = Vector3.one * 0.8f;
            mUIContent.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        }
    }
    public void HideAnimation()
    {
        if (Canvas.sortingOrder > 90 && mDisAbleAnim == false)
        {
            mUIContent.DOScale(Vector3.one * 1.1f,0.2f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                UIModule.Instance.HideWindow(Name);
            });
        }
        else
        {
            UIModule.Instance.HideWindow(Name);
        }
        
    }
    #endregion
    
    public void HideWindow()
    {
        HideAnimation();
        // UIModule.Instance.HideWindow(Name);
    }
    public override void SetVisible(bool isVisible)
    {
        // gameObject.SetActive(isVisible);//临时代码
        mCanvasGroup.alpha = isVisible ? 1 : 0;
        mCanvasGroup.blocksRaycasts = isVisible;
        Visible = isVisible;
    }

    #region 事件管理
    public void AddButtonClickListener(Button btn,UnityAction action)
    {
        if (btn != null)
        {
            if (!mAllButtonList.Contains(btn))
            {
                mAllButtonList.Add(btn);
            }
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(action);
        }
    }

    public void AddToggleClickListener(Toggle toggle,UnityAction<bool, Toggle> action)
    {
        if (toggle != null)
        {
            if (!mAllToggleList.Contains(toggle))
            {
                mAllToggleList.Add(toggle);
            }
            toggle.onValueChanged.RemoveAllListeners();
            toggle.onValueChanged.AddListener((isOn) => { action?.Invoke(isOn, toggle); });
        }
    }
    
    public void AddInputFieldListener(InputField input,UnityAction<string> onChangeAction,UnityAction<string> endAction)
    {
        if (input != null)
        {
            if (!mAllInputList.Contains(input))
            {
                mAllInputList.Add(input);
            }
            input.onValueChanged.RemoveAllListeners();
            input.onEndEdit.RemoveAllListeners();
            input.onValueChanged.AddListener(onChangeAction);
            input.onEndEdit.AddListener(endAction);
        }
    }

    public void RemoveAllButtonListener()
    {
        foreach (var btn in mAllButtonList)
        {
            btn.onClick.RemoveAllListeners();
        }
    }
    public void RemoveAllToggleListener()
    {
        foreach (var toggle in mAllToggleList)
        {
            toggle.onValueChanged.RemoveAllListeners();
        }
    }
    public void RemoveAllInputFieldListener()
    {
        foreach (var input in mAllInputList)
        {
            input.onValueChanged.RemoveAllListeners();
            input.onEndEdit.RemoveAllListeners();
        }
    }
    #endregion

    public void SetMaskVisible(bool isVisible)
    {
        if (!UISetting.Instance.SINGMASK_SYSTEM) return;// 不是单遮就不处理
        mUIMask.alpha = isVisible ? 1 : 0;
    }
}
