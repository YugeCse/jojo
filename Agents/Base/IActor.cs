using Godot;

namespace Jojo.Agents.Base;

/// <summary>
/// 演员泛型
/// </summary>
public interface IActor
{

    /// <summary>
    /// 运动速度
    /// </summary>
    double Speed { get; set; }

    /// <summary>
    /// 向量速度
    /// </summary>
    Vector2 Velocity { get; set; }

    /// <summary>
    /// 局部坐标
    /// </summary>
    Vector2 Position { get; set; }

    /// <summary>
    /// 全局坐标
    /// </summary>
    Vector2 GlobalPosition { get; set; }

}
