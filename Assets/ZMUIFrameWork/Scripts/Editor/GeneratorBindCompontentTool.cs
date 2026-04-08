using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class GeneratorBindCompontentTool : Editor
{

    public static List<EditorObjectData> objDataList;//存储对象数据的列表

    [MenuItem("GameObject/生成组件数据脚本", false, 0)]
    static void CreateFindComponentScripts()
    {
        GameObject obj = Selection.objects.First() as GameObject;// 获取当前选择的物体
        if (obj == null)
        {
            Debug.LogError("请选择 GameObject");
            return;
        }
        objDataList = new();

        // 设置脚本生成路径
        if (!Directory.Exists(GeneratorConfig.BindComponentGeneratorPath))
        {
            Directory.CreateDirectory(GeneratorConfig.BindComponentGeneratorPath);
        }
        // 解析窗口节点数据
        if(GeneratorConfig.ParseType == ParseType.Tag)
        {
            ParseWindowDateByTag(obj.transform, obj.name);
        }
        else
        {
            PresWindowNodeData(obj.transform, obj.name);
        }

        // 存储字段名称
        string datalistJson = JsonConvert.SerializeObject(objDataList);
        PlayerPrefs.SetString(GeneratorConfig.OBJDATALIST_KEY, datalistJson);
        
        // 生成CS脚本
        string csContent = CreateCS(obj.name);
        Debug.Log("CsContent:\n" + csContent);
        // 输出生成的CS脚本到指定路径
        string cspath = GeneratorConfig.BindComponentGeneratorPath + "/" + obj.name + "DataComponent.cs";
        // 显示生成窗口
        UIWindowEditor.ShowWindow(csContent, cspath);
        EditorPrefs.SetString("GeneratorClassName", obj.name + "DataComponent");
    }
    /// <summary>
    /// 解析窗口节点数据
    /// </summary>
    /// <param name="trans"></param>
    /// <param name="WinName"></param>
    public static void PresWindowNodeData(Transform trans, string WinName)
    {
        // 遍历当前节点的所有子节点
        for (int i = 0; i < trans.childCount; i++)
        {
            GameObject obj = trans.GetChild(i).gameObject;
            string name = obj.name;
            if (name.Contains("[") && name.Contains("]"))
            {
                int index = name.IndexOf("]") + 1;
                string fieldName = name.Substring(index, name.Length - index); //获取字段昵称
                string fieldType = name.Substring(1, index - 2); //获取字段类型

                objDataList.Add(new EditorObjectData { fieldName = fieldName, fieldType = fieldType, insID = obj.GetInstanceID() });
            }
            PresWindowNodeData(trans.GetChild(i), WinName);
        } 
    }  
    public static void ParseWindowDateByTag(Transform trans, string WinName)
    {
        // 遍历当前节点的所有子节点
        for (int i = 0; i < trans.childCount; i++)
        {
            GameObject obj = trans.GetChild(i).gameObject;
            string tagName = obj.tag;
            if (GeneratorConfig.TAGArr.Contains(tagName))
            {
                string fieldName = obj.name; //获取字段昵称
                string fieldType = tagName; //获取字段类型

                objDataList.Add(new EditorObjectData { fieldName = fieldName, fieldType = fieldType, insID = obj.GetInstanceID() });
            }
            ParseWindowDateByTag(trans.GetChild(i), WinName);
        } 
    }
    public static string CreateCS(string name)
    {
        StringBuilder sb = new();
        string nameSpaceName = "ZMUIFrameWork";
        sb.AppendLine("/*----------------------------");
        sb.AppendLine(" *Title:UI自动化组件生成代码生成工具");
        sb.AppendLine(" *Author:铸梦");
        sb.AppendLine(" *Date:" + System.DateTime.Now);
        sb.AppendLine(" *Description:变量需要以[Text]括号加组件类型的格式进行声明，然后右键窗口物体—— 一键生成UI数据组件脚本即可");
        sb.AppendLine(" *注意:以下文件是自动生成的，任何手动修改都会被下次生成覆盖，若手动修改后，尽量避免自动生成");
        sb.AppendLine(" ----------------------------*/");
        // 引入命名空间
        sb.AppendLine("using UnityEngine.UI;");
        sb.AppendLine("using UnityEngine;");
        // 换行分隔
        sb.AppendLine();
        // 生成命名空间
        if (!string.IsNullOrEmpty(nameSpaceName))
        {
            sb.AppendLine($"namespace {nameSpaceName}");
            sb.AppendLine("{");
        }
        sb.AppendLine($"\tpublic class {name + "DataComponent:MonoBehaviour"}");
        sb.AppendLine("\t{");

        // 根据字段数据列表 声明字段
        foreach (var item in objDataList)
        {
            sb.AppendLine($"\t\tpublic {item.fieldType} {item.fieldName}{item.fieldType};");
        }
        // 声明初始化组件的方法
        sb.AppendLine("\t\tpublic void InitComponent(WindowBase target)");
        sb.AppendLine("\t\t{");
        
        sb.AppendLine("\t\t\t//组件事件绑定");
        // 得到逻辑类 WindowBase => LoginWindow
        sb.AppendLine($"\t\t\t{name} mWindow=({name})target;");

        // 生成UI事件绑定代码
        foreach (var item in objDataList)
        {
            string type = item.fieldType;
            string methodName = item.fieldName;
            string suffix = "";
            if (type.Contains("Button"))
            {
                suffix = "Click";
                sb.AppendLine($"\t\t\ttarget.AddButtonClickListener({methodName}{type}, mWindow.On{methodName}Button{suffix});");
            }
            if (type.Contains("InputField"))
            {
                sb.AppendLine($"\t\t\ttarget.AddInputFieldListener({methodName}{type}, mWindow.On{methodName}InputChange, mWindow.On{methodName}InputEnd);");
            }
            if (type.Contains("Toggle"))
            {
                suffix = "Change";
                sb.AppendLine($"\t\t\ttarget.AddToggleClickListener({methodName}{type}, mWindow.On{methodName}Toggle{suffix});");
            }
        }

        sb.AppendLine("\t\t}");
        sb.AppendLine("\t}");

        if (!string.IsNullOrEmpty(nameSpaceName))
        {
            sb.AppendLine("}");
        }
        return sb.ToString();
    }
    
    public static EditorObjectData GetEditorObjectData(int insID)
    {
        foreach (var item in objDataList)
        {
            if (item.insID == insID)
            {
                return item;
            }
        }
        return null;
    }

    // 编译完成后自动调用该方法，给窗口物体添加组件
    [UnityEditor.Callbacks.DidReloadScripts]
    public static void AddComponent2Window()
    {
        // 如果没有这个键，说明不是通过生成窗口物体组件的方式来编译的，就直接返回
        string className = EditorPrefs.GetString("GeneratorClassName");
        if (string.IsNullOrEmpty(className))
        {
            return;
        }
        // 1.通过反射的方式，从程序集中找到这个脚本，把它挂载到当前的物体上
        // 获取所有的程序集
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();
        // 找到C#程序集
        var cSharpAssembly = assemblies.First(a => a.GetName().Name == "Assembly-CSharp");
        // 获取类所在的程序集路径
        string relClassName = "ZMUIFrameWork." + className;
        Type type = cSharpAssembly.GetType(relClassName);
        if (type == null)
        {
            return;
        }
        // 获取要挂载的那个物体
        string windowObjName = className.Replace("DataComponent", "");
        GameObject windowObj = GameObject.Find(windowObjName);
        if (windowObj == null)
        {
            windowObj = GameObject.Find("UIRoot/" + windowObjName);
            if (windowObj == null)
            {                
                return;
            }
        }
        // 先判断物体上是否已经挂载了这个组件，如果没有就添加
        Component compt = windowObj.GetComponent(type);
        if (compt == null)
        {
            compt = windowObj.AddComponent(type);
        }
        // 2.通过反射的方式，便利数据列表，找到对应的字段，并赋值
        // 获取对象数据列表
        string datalistJson = PlayerPrefs.GetString(GeneratorConfig.OBJDATALIST_KEY);
        List<EditorObjectData> objDataList = JsonConvert.DeserializeObject<List<EditorObjectData>>(datalistJson);
        // 获取脚本所有字段
        FieldInfo[] fieldInfoList = type.GetFields();

        foreach (var item in fieldInfoList)
        {
            foreach (var objData in objDataList)
            {
                if (item.Name == objData.fieldName + objData.fieldType)
                {
                    // 根据InsID找到对应的对象
                    GameObject uiObject = EditorUtility.InstanceIDToObject(objData.insID) as GameObject;
                    // 设置该字段所对应的对象
                    if (string.Equals(objData.fieldType, "GameObject"))
                    {
                        item.SetValue(compt, uiObject);
                    }
                    else
                    {
                        item.SetValue(compt, uiObject.GetComponent(objData.fieldType));
                    }
                    break;
                }
            }
        }
        EditorPrefs.DeleteKey("GeneratorClassName");
    }
}
