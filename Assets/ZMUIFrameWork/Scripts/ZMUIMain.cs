using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZMUIFrameWork;

public class ZMUIMain : MonoBehaviour
{
    void Awake()
    {
        UIModule.Instance.InitModule();
    }
    void Start()
    {
        //LogicWindow logicWindow = UIModule.Instance.PopupWindow<LogicWindow>();
        //logicWindow.Test();
        //LogicWindow logicWindow1 = UIModule.Instance.GetWindow<LogicWindow>();
        //logicWindow1.Test2();
        // LogicWindow logicWindow2 = UIModule.Instance.GetWindow<LogicWindow>();
        // logicWindow2.Test2();
        MainWindow mainWindow = UIModule.Instance.PopupWindow<MainWindow>();

        #region 测试堆栈系统
        // UIModule.Instance.PushWindowToStack<TestAWindow>();
        // UIModule.Instance.PushWindowToStack<TestBWindow>();
        // UIModule.Instance.PopStackWindow();
        #endregion
        
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            //UIModule.Instance.HideWindow<LogicWindow>();
            //Debug.Log($"测试遮罩系统开关:{UISetting.Instance.SINGMASK_SYSTEM}");
            //UIModule.Instance.PopupWindow<TestBWindow>();
            
            // 测试自动化生成工具生成的窗口
            //UIModule.Instance.PopupWindow<TestWindow>();
            
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            //UIModule.Instance.DestroyWindow<LogicWindow>();
            //UIModule.Instance.DestroyAllWindow();
            //UIModule.Instance.PopupWindow<TestAWindow>();
            //UIModule.Instance.HideWindow<TestWindow>();
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            UIModule.Instance.DestroyAllWindow(new List<string>() { "LogicWindow" });// 测试是否正常过滤不销毁LogicWindow窗口
            Debug.Log("销毁所有窗口，过滤LogicWindow窗口");
            //UIModule.Instance.PopupWindow<TestBWindow>();
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            UIModule.Instance.HideWindow<TestAWindow>();
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            UIModule.Instance.HideWindow<TestBWindow>();
        }

    }
}
