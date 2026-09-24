using UnityEngine;

// 这个特性确保脚本只在编辑器中可用
#if UNITY_EDITOR
using UnityEditor;

public class ResourceReference : MonoBehaviour
{
    [Tooltip("资源相对路径，例如：texture/a.png")]
    public string resourcePath;
    
    [Tooltip("资源类型")]
    public ResourceType resourceType;
    
    // 当前加载的资源基础路径
    public string currentBasePath = "Cache";
    
    public enum ResourceType
    {
        Sprite,
        Texture,
        Material,
        TextAsset
    }
    
    // 修改获取完整路径的方法
    public string GetFullPath()
    {
        // 确保使用正斜杠
        string normalizedBasePath = currentBasePath.Replace('\\', '/');
        string normalizedResourcePath = resourcePath.Replace('\\', '/');
        if (resourceType == ResourceType.Sprite)
        {
            normalizedResourcePath = normalizedResourcePath + ".png";
        }
        if (resourceType == ResourceType.Texture)
        {
            normalizedResourcePath = normalizedResourcePath + ".png";
        }
        if (resourceType == ResourceType.Material)
        {
            normalizedResourcePath = normalizedResourcePath + ".mat";
        }
        if (resourceType == ResourceType.TextAsset)
        {
            normalizedResourcePath = normalizedResourcePath + ".txt";
        }
        
        // 组合路径
        string fullPath = "Assets/" + normalizedBasePath + "/" + normalizedResourcePath;
        
        // 确保没有重复的斜杠
        fullPath = fullPath.Replace("//", "/");
        
        return fullPath;
    }
}
#endif 