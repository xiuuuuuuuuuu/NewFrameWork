using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEditor;
using System.IO;
using Newtonsoft.Json;

public class GeneratorWindowTool : Editor
{
    private static Dictionary<string, string> methodDic = new();
    [MenuItem("GameObject/生成Window脚本", false, 0)]
    static void CreateFindComponentScripts()
    {
        GameObject obj = Selection.objects.First() as GameObject;// 获取当前选择的物体
        if (obj == null)
        {
            Debug.LogError("请选择 GameObject");
            return;
        }

        // 设置脚本生成路径
        // 检查指定目录（文件夹）是否存在 如果不存在则创建
        if (!Directory.Exists(GeneratorConfig.WindowGeneratorPath))
        {
            Directory.CreateDirectory(GeneratorConfig.WindowGeneratorPath);
        }
        
        // 生成CS脚本
        string csContent = CreateWindowCS(obj.name);

        Debug.Log("CsContent:\n" + csContent);
        // 输出生成的CS脚本到指定路径
        string cspath = GeneratorConfig.WindowGeneratorPath + "/" + obj.name + ".cs";
        UIWindowEditor.ShowWindow(csContent, cspath, methodDic);
    }
    public static string CreateWindowCS(string name)
    {
        // 从PlayerPrefs获取对象数据列表
        string datalistJson = PlayerPrefs.GetString(GeneratorConfig.OBJDATALIST_KEY);
        List<EditorObjectData> objDataList = JsonConvert.DeserializeObject<List<EditorObjectData>>(datalistJson);
        methodDic.Clear();
        StringBuilder sb = new();
        string nameSpaceName = "ZMUIFrameWork";
        sb.AppendLine("/*----------------------------");
        sb.AppendLine(" *Title:UI表现层脚本自动化生成工具");
        sb.AppendLine(" *Author:铸梦");
        sb.AppendLine(" *Date:" + System.DateTime.Now);
        sb.AppendLine(" *Description:表现层，该层只负责界面的交互、表现相关的更新，不允许编写任何业务逻辑代码");
        sb.AppendLine(" *注意:以下文件是自动生成的，再次生成不会覆盖原有的代码，会在原有的代码上进行新增，可放心使用");
        sb.AppendLine(" ----------------------------*/");
        sb.AppendLine("using UnityEngine.UI;");
        sb.AppendLine("using UnityEngine;");
        //生成命名空间
        if (!string.IsNullOrEmpty(nameSpaceName))
        {
            sb.AppendLine($"namespace {nameSpaceName}");
            sb.AppendLine("{");
        }
        // 生成类名
        sb.AppendLine($"\tpublic class {name}:WindowBase");
        sb.AppendLine("\t{");
        sb.AppendLine("\t");
        if (GeneratorConfig.GeneratorType == GeneratorType.Bind)
        {
            // 生成字段
            sb.AppendLine($"\t\tpublic {name}DataComponent dataCompt;");
        }
        else
        {
            // 生成字段
            sb.AppendLine($"\t\tpublic {name}UIComponent uiCompt=new {name}UIComponent();");
        }
    
        // 生成声明周期函数 Awake
        sb.AppendLine("\t");
        sb.AppendLine($"\t\t#region 声明周期函数");
        sb.AppendLine($"\t\t//调用机制与Mono Awake一致");
        sb.AppendLine("\t\tpublic override void OnAwake()");
        sb.AppendLine("\t\t{");
        if (GeneratorConfig.GeneratorType == GeneratorType.Bind)
        {
            sb.AppendLine($"\t\t\tdataCompt = gameObject.GetComponent<{name}DataComponent>();");
            sb.AppendLine($"\t\t\tdataCompt.InitComponent(this);");
        }
        else
        {
            sb.AppendLine($"\t\t\tuiCompt.InitComponent(this);");
        }
        sb.AppendLine("\t\t\tbase.OnAwake();");
        sb.AppendLine("\t\t}");

        // OnShow
        sb.AppendLine($"\t\t//物体显示时执行");
        sb.AppendLine("\t\tpublic override void OnShow()");
        sb.AppendLine("\t\t{");
        sb.AppendLine("\t\t\tbase.OnShow();");
        sb.AppendLine("\t\t}");

        // OnHide
        sb.AppendLine($"\t\t//物体隐藏时执行");
        sb.AppendLine("\t\tpublic override void OnHide()");
        sb.AppendLine("\t\t{");
        sb.AppendLine("\t\t\tbase.OnHide();");
        sb.AppendLine("\t\t}");

        // OnDestroy
        sb.AppendLine($"\t\t//物体销毁时执行");
        sb.AppendLine("\t\tpublic override void OnDestroy()");
        sb.AppendLine("\t\t{");
        sb.AppendLine("\t\t\tbase.OnDestroy();");
        sb.AppendLine("\t\t}");

        sb.AppendLine($"\t\t#endregion");

        // API Function
        sb.AppendLine($"\t\t#region API Function");
        sb.AppendLine($"\t\t//在这里编写对外提供的API函数，供外部调用，切记：表现层禁止编写任何业务逻辑代码");
        sb.AppendLine($"\t\t#endregion");

        // UI组件事件生成
        sb.AppendLine($"\t\t#region UI组件事件");
        foreach (var item in objDataList)
        {
            string type = item.fieldType;
            string methodName = "On" + item.fieldName;
            string suffix = "";
            if (type.Contains("Button"))
            {
                suffix = "ButtonClick";
                CreateMethod(sb, ref methodDic, methodName + suffix);
            }
            else if (type.Contains("InputField"))
            {
                suffix = "InputChange";
                CreateMethod(sb, ref methodDic, methodName + suffix, "string text");
                suffix = "InputEnd";
                CreateMethod(sb, ref methodDic, methodName + suffix, "string text");
            }
            else if (type.Contains("Toggle"))
            {
                suffix = "ToggleChange";
                CreateMethod(sb, ref methodDic, methodName + suffix, "bool state,Toggle toggle");
            }
        }

        sb.AppendLine($"\t\t#endregion");
        sb.AppendLine("\t}");
        if (!string.IsNullOrEmpty(nameSpaceName))
        {
            sb.AppendLine("}");
        }
        return sb.ToString();
    }
    /// <summary>
    /// 生成UI事件方法
    /// </summary>
    /// <param name="sb"></param>
    /// <param name="methodDic"></param>
    /// <param name="methodName"></param>
    /// <param name="param"></param>
    public static void CreateMethod(StringBuilder sb, ref Dictionary<string, string> methodDic, string methodName, string param = "")
    {
        // 声明UI组件事件
        sb.AppendLine($"\t\tpublic void {methodName}({param})");
        sb.AppendLine("\t\t{");
        sb.AppendLine("\t\t");

        // 针对关闭按钮的特殊逻辑：自动生成关闭窗口代码
        if (methodName == "OnCloseButtonClick")
        {
            sb.AppendLine("\t\t\tHideWindow();");
        }

        sb.AppendLine("\t\t}");

        // 存储UI组件事件 提供给后续新增代码使用
        StringBuilder builder = new StringBuilder();
        builder.AppendLine($"\t\tpublic void {methodName}({param})");
        builder.AppendLine("\t\t{");
        builder.AppendLine("\t\t");
        builder.AppendLine("\t\t}");
        methodDic.Add(methodName, builder.ToString());
    }
}
