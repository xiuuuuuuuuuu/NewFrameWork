using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public class UIWindowEditor : EditorWindow
{
    private string scriptContent;
    private string filePath;
    private Vector2 scroll = new();
    private Dictionary<string, string> mMethodDic = new();

    public static void ShowWindow(string content,string filePath,Dictionary<string,string> insterDic = null)
    {   
        // 创建代码展示窗口
        UIWindowEditor window = (UIWindowEditor)GetWindowWithRect(typeof(UIWindowEditor), new Rect(100, 50, 800, 700), true, "生成窗口脚本");
        window.scriptContent = content;
        window.filePath = filePath;
        // 处理代码新增
        window.mMethodDic = insterDic;
        string originScript = string.Empty;
        bool isInsterSuccess = false;
        if (File.Exists(window.filePath) && insterDic != null)
        {
            // 获取原始代码
            originScript = File.ReadAllText(window.filePath);
            if (string.IsNullOrEmpty(originScript) == false)
            {
                foreach (var item in insterDic)
                {
                    // 如果老代码中没有这个代码就进行插入操作
                    if (!originScript.Contains(item.Key))
                    {
                        int index = window.GetInserIndex(originScript);
                        // 插入新增的代码
                        originScript = window.scriptContent = originScript.Insert(index, item.Value);
                        isInsterSuccess = true;
                    }
                }
            }
            if (isInsterSuccess == false)
            {
                window.scriptContent = originScript;
            }
        }
        originScript = null;
        insterDic = null;
        window.Show();
    }

    public void OnGUI()
    {
        // 绘制滚动视图
        // 绘制一个固定高度600、宽度800的滚动区域
        scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.Height(600), GUILayout.Width(800));
        // 绘制脚本内容区域（假设内容是动态生成的）
        EditorGUILayout.TextArea(scriptContent);
        // 结束滚动视图
        EditorGUILayout.EndScrollView();
        // 添加垂直间距
        EditorGUILayout.Space();

        // 绘制脚本生成路径标题
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.TextArea("脚本生成路径:" + filePath);
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.Space();

        // 绘制按钮区域
        EditorGUILayout.BeginHorizontal();
        // 绘制"生成脚本"按钮，高度为30
        if (GUILayout.Button("生成脚本", GUILayout.Height(30)))
        {
            // 🔴 按钮事件：这里填写具体的业务逻辑
            ButtonClick();
        }
        EditorGUILayout.EndHorizontal();
    }

    public void ButtonClick()
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
        StreamWriter writer = File.CreateText(filePath);
        writer.Write(scriptContent);
        writer.Close();
        writer.Dispose();
        AssetDatabase.Refresh();
        if(EditorUtility.DisplayDialog("自动化生成工具", "脚本生成成功！", "确定"))
        {
            Close();
        }
    }


    /// <summary>
    /// 获取指定内容中，第一个出现的 "public" 字符串
    /// 要求：该 "public" 必须出现在 "UI事件组件" 字符串之后
    /// </summary>
    /// <param name="content">待查找的原始字符串</param>
    /// <returns>返回匹配到的public起始索引；若不满足条件则返回 -1</returns>
    public int GetInserIndex(string content)
    {
        // 1. 匹配关键字 "UI组件事件"
        Regex regex = new Regex("UI组件事件");
        Match match = regex.Match(content);
        // 2. 匹配所有出现的 "public"
        Regex regex1 = new Regex("public");
        MatchCollection matchCollection = regex1.Matches(content);

        // 3. 遍历所有 "public" 匹配项
        // 逻辑：找到第一个 index 大于 match.Index 的 "public"，返回其 index
        for (int i = 0; i < matchCollection.Count; i++)
        {
            if (matchCollection[i].Index > match.Index)
            {
                //return matchCollection[i].Index;
                int publicIndex = matchCollection[i].Index;
                int lineStart = content.LastIndexOf('\n', publicIndex);
                return lineStart >= 0 ? lineStart + 1 : publicIndex;
            }
        }
        return -1;
    }

}
