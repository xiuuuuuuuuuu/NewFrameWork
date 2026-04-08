using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestAWindow : WindowBase
{
    //public Button btnClose;
    
    
    public override void OnAwake()
    {
        base.OnAwake();
        Debug.Log("TestAWindow OnAwake");
    }
    public override void OnShow()
    {
        base.OnShow();
        Debug.Log("TestAWindow OnShow");
        //btnClose.onClick.AddListener(() => UIModule.Instance.HideWindow<TestAWindow>());
    }
    public override void OnHide()
    {
        base.OnHide();
        Debug.Log("TestAWindow OnHide");
    }
    public override void OnDestroy()
    {
        base.OnDestroy();
        Debug.Log("TestAWindow OnDestroy");
    }
}
