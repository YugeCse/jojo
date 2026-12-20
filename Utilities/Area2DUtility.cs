using Godot;
using System;

/// <summary>
/// 针对Area2D的扩展方法
/// </summary>
public static class Area2DUtility
{

    /// <summary>
    /// 激活碰撞机制
    /// </summary>
    /// <param name="enabled">是否可用</param>
    public static void ActiveMonitor(this Area2D node,bool enabled)
    {
        node.SetDeferred("monitoring", enabled);
        node.SetDeferred("monitorable", enabled);
    }

}
