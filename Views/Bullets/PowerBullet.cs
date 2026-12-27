using Godot;
using System;
using Views.Collisions;

namespace Views.Bullets;

/// <summary>
/// 强力弹药
/// </summary>
public partial class PowerBullet : BaseBullet
{

    /// <summary>
    /// 子弹绘制的半径
    /// </summary>
    [Export]
    public override float Radius
    {
        get;
        set
        {
            field = value;
            base.Radius = value;
        }
    } = 6;

    /// <summary>
    /// 子弹绘制的颜色
    /// </summary>
    [Export]
    public override Color Color
    {
        get;
        set;
    } = Colors.OrangeRed;

    public override void _Ready() => base._Ready();

}
