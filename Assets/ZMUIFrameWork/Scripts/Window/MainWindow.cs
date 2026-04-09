/*----------------------------
 *Title:UI表现层脚本自动化生成工具
 *Author:铸梦
 *Date:2026/4/8 18:19:27
 *Description:表现层，该层只负责界面的交互、表现相关的更新，不允许编写任何业务逻辑代码
 *注意:以下文件是自动生成的，再次生成不会覆盖原有的代码，会在原有的代码上进行新增，可放心使用
 ----------------------------*/
using UnityEngine.UI;
using UnityEngine;
namespace ZMUIFrameWork
{
	public class MainWindow:WindowBase
	{
	
		public MainWindowDataComponent dataCompt;
	
		#region 声明周期函数
		//调用机制与Mono Awake一致
		public override void OnAwake()
		{
			dataCompt = gameObject.GetComponent<MainWindowDataComponent>();
			dataCompt.InitComponent(this);
			mDisAbleAnim = true;//主窗口禁用动画
			base.OnAwake();
			Debug.Log("MainWindow OnAwake");
		}
		//物体显示时执行
		public override void OnShow()
		{
			base.OnShow();
			Debug.Log("MainWindow OnShow");
			//UIModule.Instance.PushWindowToStack<LogicWindow>();
			//UIModule.Instance.PushWindowToStack<TestWindow>();

			//UIModule.Instance.StartPopFirstStackWindow();

			UIModule.Instance.PreLoadWindow<LogicWindow>();
		}
		//物体隐藏时执行
		public override void OnHide()
		{
			base.OnHide();
		}
		//物体销毁时执行
		public override void OnDestroy()
		{
			base.OnDestroy();
		}
		#endregion
		#region API Function
		//在这里编写对外提供的API函数，供外部调用，切记：表现层禁止编写任何业务逻辑代码
		#endregion
		#region UI组件事件
		public void OnStartButtonClick()
		{
			UIModule.Instance.PopupWindow<TestWindow>();
			Debug.Log("点击了开始按钮");
		}
		public void OnSettingButtonClick()
		{
			UIModule.Instance.PopupWindow<LogicWindow>();
			Debug.Log("点击了设置按钮");
		}
		public void OnQuitButtonClick()
		{
			UIModule.Instance.HideWindow<MainWindow>();
			Debug.Log("点击了退出按钮");
		}
		public void OnIsOpenSoundToggleChange(bool state,Toggle toggle)
		{
		
		}
		#endregion
	}
}
