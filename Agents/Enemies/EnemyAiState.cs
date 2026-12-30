namespace Jojo.Agents.Enemies;

/// <summary>
/// 敌人的AI行为状态
/// </summary>
public enum EnemyAiState
{

    /// <summary>
    /// 无状态
    /// </summary>
    None,
    /// <summary>
    /// 巡逻
    /// </summary>
    Patrol,
    /// <summary>
    /// 感知
    /// </summary>
    Perception,
    /// <summary>
    /// 调查
    /// </summary>
    Investigate,
    /// <summary>
    /// 攻击
    /// </summary>
    Attack,
    /// <summary>
    /// 追击
    /// </summary>
    Chase,
    /// <summary>
    /// 逃跑
    /// </summary>
    Flee,
}