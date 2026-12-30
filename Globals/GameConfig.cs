using Jojo.Views.Bullets;

namespace Jojo.Globals;

/// <summary>
/// 道具配置
/// </summary>
public class GameConfig
{
    /// <summary>
    /// 玩家生命数
    /// </summary>
    public static int PlayerLifeCount = 3;

    /// <summary>
    /// 玩家血量
    /// </summary>
    public static float PlayerLifeBlood = 200;

    /// <summary>
    /// 玩家弹药火力
    /// </summary>
    public static BulletPower PlayerBulletPower = BulletPower.Double;

}
