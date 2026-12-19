namespace Jojo.Views.Props;

using System.Collections.Generic;
using Godot;

/// <summary>
/// 道具类型
/// </summary>
public enum PropType
{
    /// <summary>
    /// 弹药
    /// </summary>
    Ammo = 0,
    /// <summary>
    /// 油桶
    /// </summary>
    barrel = 1,
    /// <summary>
    /// 木箱
    /// </summary>
    crate = 2,
    /// <summary>
    /// 大木箱
    /// </summary>
    big_crate = 3,
    /// <summary>
    /// 植物
    /// </summary>
    plant = 4,
    /// <summary>
    /// 红色油桶
    /// </summary>
    red_barrel = 5,
    /// <summary>
    /// 庇护所、避难所
    /// </summary>
    shelter = 6,
    /// <summary>
    /// 骷髅面板
    /// </summary>
    skull_panel = 7,
}

/// <summary>
/// 道具对象实体
/// </summary>
[GlobalClass]
public partial class PropArea2D : Area2D
{

    /// <summary>
    /// 精灵对象
    /// </summary>
    [Export]
    public Sprite2D Sprite { get; set; }

    /// <summary>
    /// 碰撞形状对象
    /// </summary>
    [Export]
    public CollisionShape2D CollisionShape { get; set; }

    /// <summary>
    /// 道具资源字典对象
    /// </summary>
    [Export]
    public Godot.Collections.Dictionary<PropType, Texture2D> PropResources = new()
    {
        { PropType.Ammo, ResourceLoader.Load("res://Assets/Textures/props/ammo.png") as Texture2D },
        { PropType.barrel, ResourceLoader.Load("res://Assets/Textures/props/barrel.png") as Texture2D },
        { PropType.red_barrel, ResourceLoader.Load("res://Assets/Textures/props/red_barrel.png") as Texture2D },
        { PropType.crate, ResourceLoader.Load("res://Assets/Textures/props/crate.png") as Texture2D },
        { PropType.big_crate, ResourceLoader.Load("res://Assets/Textures/props/bigcrate.png") as Texture2D },
        { PropType.plant, ResourceLoader.Load("res://Assets/Textures/props/plant.png") as Texture2D },
        { PropType.shelter, ResourceLoader.Load("res://Assets/Textures/props/shelter.png") as Texture2D },
        { PropType.skull_panel, ResourceLoader.Load("res://Assets/Textures/props/skullpanel.png") as Texture2D },
    };

    /// <summary>
    /// 道具类型
    /// </summary>
    [Export]
    public PropType PropType
    {
        get;
        set
        {
            field = value;
            Sprite?.Texture = PropResources[value];
        }
    }

    /// <summary>
    /// 设置是否被激活
    /// </summary>
    public bool IsActive { get; protected set; } = true;

    /// <summary>
    /// 设置激活状态
    /// </summary>
    /// <param name="isActive">是否激活</param>
    public void SetActiveState(bool isActive)
    {
        if (isActive != IsActive)
        {
            IsActive = isActive;
            Monitoring = isActive;
            Monitorable = isActive;
            SetProcess(isActive);
            SetPhysicsProcess(isActive);
        }
    }

    public override void _Ready()
    {
        base._Ready();
        BodyEntered += OnBodyEntered;
    }

    public virtual void OnBodyEntered(Node2D node) { }

}
