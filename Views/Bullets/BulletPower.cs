namespace Jojo.Views.Bullets;

/// <summary>
/// 弹药火力
/// </summary>
public enum BulletPower
{

    /// <summary>
    /// 基础
    /// </summary>
    Base,

    /// <summary>
    /// 加强火力
    /// </summary>
    Double,

}

/// <summary>
/// 弹药能量工具类
/// </summary>
public class BulletPowerUtility
{

    /// <summary>
    /// 获取伤害点数
    /// </summary>
    /// <param name="power"></param>
    /// <returns></returns>
    public static float GetHurtValue(BulletPower power)
    {
        if (power == BulletPower.Base)
            return 10f;
        return 15f; //BulletPower.Double
    }

}
