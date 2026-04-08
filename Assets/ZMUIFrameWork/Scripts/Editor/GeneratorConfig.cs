using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GeneratorType
{
    Find, // 组件查找
    Bind, // 组件绑定
}
public enum ParseType
{
    Name,
    Tag,
}
public class GeneratorConfig
{
    //自动生成脚本存放路径
    public static string BindComponentGeneratorPath = Application.dataPath + "/ZMUIFrameWork/Scripts/BindComponent";
    public static string FindComponentGeneratorPath = Application.dataPath + "/ZMUIFrameWork/Scripts/FindComponent";
    public static string WindowGeneratorPath = Application.dataPath + "/ZMUIFrameWork/Scripts/Window";
    public static string OBJDATALIST_KEY = "objDataList";
    public static GeneratorType GeneratorType = GeneratorType.Bind;
    public static ParseType ParseType = ParseType.Name;
    public static string[] TAGArr = { "Image", "RawImage", "Text", "Button", "Slider", "Toggle", "Dropdown", "InputField", "Canvas", "Panel", "ScrollRect" };
}
