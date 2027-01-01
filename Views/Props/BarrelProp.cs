using Godot;

namespace Jojo.Views.Props;

/// <summary>
/// 油桶颜色
/// </summary>
public enum BarrelColor
{

    /// <summary>
    /// 黑色
    /// </summary>
    Black,

    /// <summary>
    /// 红色
    /// </summary>
    Red,

}

/// <summary>
/// 油桶道具对象
/// </summary>

public partial class BarrelProp : PropArea2D
{

    /// <summary>
    /// 油桶颜色
    /// </summary>
    [Export]
    public BarrelColor Color
    {
        get;
        set
        {
            field = value;
            UpdateBarrelColor(value);
        }
    } = BarrelColor.Black;

    /// <summary>
    /// 是否已经爆炸了
    /// </summary>
    private bool _isExplosion = false;

    /// <summary>
    /// 是否已经爆炸了
    /// </summary>
    /// <value></value>
    public bool IsExplosion { get => _isExplosion; }

    public override void _Ready()
    {
        base._Ready();
        UpdateBarrelColor(Color); //更新油桶颜色
    }

    /// <summary>
    /// 更新油桶颜色
    /// </summary>
    /// <param name="value"></param>
    public void UpdateBarrelColor(BarrelColor value)
    {
        var propType =
            value == BarrelColor.Black
            ? PropType.barrel : PropType.red_barrel;
        PropType = propType;
        Sprite?.Texture = PropResources[propType];
    }

    /// <summary>
    /// 显示炸飞的效果
    /// </summary>
    public void ShowFlyEffect()
    {
        var topPointY = -10f;
        var startPosition = GlobalPosition;
    }

    /// <summary>
    /// 显示爆炸效果
    /// </summary>
    public void ShowExplosionEffect()
    {
        if (_isExplosion) return;
        _isExplosion = true;
        var targetPosition = GlobalPosition;
        var animSprite = new AnimatedSprite2D
        {
            GlobalPosition = targetPosition,
            SpriteFrames = ResourceLoader.Load<SpriteFrames>(
                "res://Assets/Resources/explosion_smooke_frames.tres")
        };
        animSprite.AnimationFinished += animSprite.QueueFree;
        animSprite.Play();
        GetTree().Root.AddChild(animSprite);
    }

}
