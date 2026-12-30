using Godot;

namespace Jojo.Utilities;

/// <summary>
/// Area2D的相关扩展
/// </summary>
public static class Area2DExtensions
{
    /// <summary>
    /// 针对Area2D的扩展
    /// </summary>
    /// <param name="node">Area2D节点</param>
    extension(Area2D node)
    {

        /// <summary>
        /// 激活碰撞机制
        /// </summary>
        /// <param name="enabled">是否可用</param>
        public void ActiveMonitor(bool enabled)
        {

            node.SetDeferred("monitoring", enabled);
            node.SetDeferred("monitorable", enabled);
        }
    }

}
