using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.Linq;
using System.IO;
using System.Text;
using Newtonsoft.Json;
//using Unity.Plastic.Newtonsoft.Json;
public class GeneratorFindComponentTool : Editor
{
    public static Dictionary<int, string> objFindPaathDic;// key:InstanceID value:代表物体的查找路径
    public static List<EditorObjectData> objDataList;//存储对象数据的列表

    [MenuItem("GameObject/生成查找组件脚本", false, 0)]
    static void CreateFindComponentScripts()
    {
        GameObject obj = Selection.objects.First() as GameObject;// 获取当前选择的物体
        if (obj == null)
        {
            Debug.LogError("请选择 GameObject");
            return;
        }
        objDataList = new();
        objFindPaathDic = new();

        // 设置脚本生成路径
        // 检查指定目录（文件夹）是否存在 如果不存在则创建
        if (!Directory.Exists(GeneratorConfig.FindComponentGeneratorPath))
        {
            Directory.CreateDirectory(GeneratorConfig.FindComponentGeneratorPath);
        }
        // 解析窗口节点数据
        PresWindowNodeData(obj.transform, obj.name);
        // 存储字段名称
        string datalistJson = JsonConvert.SerializeObject(objDataList);
        PlayerPrefs.SetString(GeneratorConfig.OBJDATALIST_KEY, datalistJson);

        #region 输出解析结果(测试用)
        // foreach (var item in objDataList)
        // {
        //     Debug.Log($"字段名称: {item.fieldName} 字段类型: {item.fieldType} 对象ID: {item.insID}");
        // }
        // foreach (var item in objFindPaathDic)
        // {
        //     Debug.Log($"查找路径: {item.Value}");
        // }
        #endregion
        
        // 生成CS脚本
        string csContent = CreateCS(obj.name);
        Debug.Log("CsContent:\n" + csContent);
        // 输出生成的CS脚本到指定路径
        string cspath = GeneratorConfig.FindComponentGeneratorPath + "/" + obj.name + "UIComponent.cs";
        // 显示生成窗口
        UIWindowEditor.ShowWindow(csContent, cspath);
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

                // 计算该节点的查找路径
                string objPath = name;
                Transform parent = obj.transform;
                // 最多向上查找20层父节点，避免死循环
                for (int j = 0; j < 20; j++)
                {
                    parent = parent.parent;
                    // 父节点为空，终止查找
                    if (parent == null) break;
                    // 找到目标窗口节点，终止查找
                    if (string.Equals(parent.name, WinName)) break;
                    // 拼接父节点名称到路径前
                    objPath = parent.name + "/" + objPath;
                }
                objFindPaathDic.Add(obj.GetInstanceID(), objPath);
                //objFindPaathDic[obj.GetInstanceID()] = objPath;// 存储对象ID和路径到字典中
            }
            PresWindowNodeData(trans.GetChild(i), WinName);
        }
    }    

    public static string CreateCS(string name)
    {
        StringBuilder sb = new();
        string nameSpaceName = "ZMUIFrameWork";
        sb.AppendLine("/*----------------------------");
        sb.AppendLine(" *Title:UI自动化组件查找代码生成工具");
        sb.AppendLine(" *Author:铸梦");
        sb.AppendLine(" *Date:" + System.DateTime.Now);
        sb.AppendLine(" *Description:变量需要以[Text]括号加组件类型的格式进行声明，然后右键窗口物体—— 一键生成UI组件查找脚本即可");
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
        sb.AppendLine($"\tpublic class {name + "UIComponent"}");
        sb.AppendLine("\t{");

        // 根据字段数据列表 声明字段
        foreach (var item in objDataList)
        {
            sb.AppendLine($"\t\tpublic {item.fieldType} {item.fieldName}{item.fieldType};");
        }
        // 声明初始化组件的方法
        sb.AppendLine("\t\tpublic void InitComponent(WindowBase target)");
        sb.AppendLine("\t\t{");
        sb.AppendLine("\t\t\t//组件查找");

        // 根据查找路径字典 和字段数据列表生成组件查找代码
        foreach (var item in objFindPaathDic)
        {
            EditorObjectData itemData = GetEditorObjectData(item.Key);
            string relFieldName = itemData.fieldName + itemData.fieldType;

            if (string.Equals("GameObject", itemData.fieldType))
            {
                sb.AppendLine($"\t\t\t{relFieldName} = target.transform.Find(\"{item.Value}\").gameObject;");
            }
            else if (string.Equals("Transform", itemData.fieldType))
            {
                sb.AppendLine($"\t\t\t{relFieldName} = target.transform.Find(\"{item.Value}\").transform;");
            }
            else
            {
                sb.AppendLine($"\t\t\t{relFieldName} = target.transform.Find(\"{item.Value}\").GetComponent<{itemData.fieldType}>();");
            }
        }

        sb.AppendLine("\t\t");
        sb.AppendLine("\t\t");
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
}
public class EditorObjectData
{
    public int insID;
    public string fieldName;
    public string fieldType;
}
