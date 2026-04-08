using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[CreateAssetMenu(fileName = "WindowConfig", menuName = "WindowConfig",order = 0)]
public class WindowConfig : ScriptableObject
{
    private string[] windowRootArr = new string[] { "Game", "Hall", "Window" };
    public List<WindowData> windowDataList = new();

    public void GeneratorWindowConfig()
    {
        // 检测预制体有没有新增,如果没有就不需要生成配置
        int count = 0;
        foreach (var item in windowRootArr)
        {
            string[] filePathArr = Directory.GetFiles(Application.dataPath + "/ZMUIFrameWork/Resources/" + item, "*.prefab", SearchOption.AllDirectories);
            foreach (var path in filePathArr)
            {
                if (path.EndsWith(".meta"))
                {
                    continue;
                }
                count++;
            }
        }
        if (count == windowDataList.Count)
        {
            Debug.Log("窗口预制体没有新增，无需生成窗口配置");
            return;
        }
        windowDataList.Clear();
        foreach (var root in windowRootArr)
        {
            // 获取预制体文件夹读取路径
            string floder = Application.dataPath + "/ZMUIFrameWork/Resources/" + root;
            // 获取文件夹下所有Prefab文件
            string[] filePathArr = Directory.GetFiles(floder, "*.prefab", SearchOption.AllDirectories);
            foreach (var path in filePathArr)
            {
                if (path.EndsWith(".meta"))
                {
                    continue;
                }
                // 获取预制体名字
                string fileName = Path.GetFileNameWithoutExtension(path);
                // 计算文件读取路径
                string filePath = root + "/" + fileName;
                WindowData data = new WindowData() { windowName = fileName, windowPrefabPath = filePath };
                windowDataList.Add(data);
            }
        }
    }

    public string GetWindowPrefabPath(string windowName)
    {
        foreach (var data in windowDataList)
        {
            if (string.Equals(data.windowName, windowName))
            {
                return data.windowPrefabPath;
            }
        }
        Debug.LogError($"没有找到窗口:{windowName}的预制体路径，请检查预制体存放位置，或配置文件");
        return string.Empty;
    }
}
[System.Serializable]
public class WindowData
{
    public string windowName;
    public string windowPrefabPath;
}

