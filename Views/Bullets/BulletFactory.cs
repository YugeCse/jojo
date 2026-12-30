using Godot;
using System;

namespace Jojo.Views.Bullets;

/// <summary>
/// 子弹工厂类
/// </summary>
public class BulletFactory
{

    /// <summary>
    /// 创建弹药
    /// </summary>
    /// <returns></returns>
    public static BaseBullet Create(
        Vector2 position,
        Vector2 shootDir,
        float speed,
        BulletOwner owner,
        BulletPower power = BulletPower.Base)
    {
        if (power == BulletPower.Base)
        {
            return new BaseBullet
            {
                Radius = 1f,
                Speed = speed,
                BulletOwner = owner,
                Velocity = shootDir,
                GlobalPosition = position,
            };
        }
        return new PowerBullet
        {
            Radius = 2f,
            Speed = speed * 1.2f,
            BulletOwner = owner,
            Velocity = shootDir,
            GlobalPosition = position,
        };
    }

}
