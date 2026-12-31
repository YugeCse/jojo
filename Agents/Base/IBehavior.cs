#nullable enable

namespace Jojo.Agents.Base;

/// <summary>
/// 行为执行结果状态
/// </summary>
public enum BehaviorStatus
{
    /// <summary>
    /// 执行中
    /// </summary>
    Running,
    /// <summary>
    /// 执行失败
    /// </summary>
    Failed,
    /// <summary>
    /// 执行成功
    /// </summary>
    Success,
    /// <summary>
    /// 取消
    /// </summary>
    Cancelled,
    /// <summary>
    /// 发生错误
    /// </summary>
    Error
}

/// <summary>
/// 行为执行结果
/// </summary>
public readonly struct BehaviorResult(
    BehaviorStatus status,
    string? reason = null,
    object? context = null)
{
    /// <summary>
    /// 行为状态
    /// </summary>
    /// <value>行为状态</value>
    public BehaviorStatus Status { get; } = status;

    /// <summary>
    /// 行为执行结果原因
    /// </summary>
    /// <value></value>
    public string? Reason { get; } = reason;

    /// <summary>
    /// 行为执行数据
    /// </summary>
    /// <value></value>
    public object? Context { get; } = context;

    /// <summary>
    /// 行为正在执行中
    /// </summary>
    /// <returns></returns>
    public static BehaviorResult Running()
    => new(BehaviorStatus.Running, string.Empty, null);

    /// <summary>
    /// 行为执行成功
    /// </summary>
    /// <returns></returns>
    public static BehaviorResult Success()
    => new(BehaviorStatus.Success, string.Empty, null);

    /// <summary>
    /// 行为执行失败
    /// </summary>
    /// <param name="reason"></param>
    /// <param name="ctx"></param>
    /// <returns></returns>
    public static BehaviorResult Failed(string reason, object? ctx = null)
    => new(BehaviorStatus.Failed, reason, ctx);

    /// <summary>
    /// 行为被取消
    /// </summary>
    /// <param name="reason"></param>
    /// <param name="ctx"></param>
    /// <returns></returns>
    public static BehaviorResult Cancelled(string reason = "Cancelled",
                                           object? ctx = null)
    => new(BehaviorStatus.Cancelled, reason, ctx);

    /// <summary>
    /// 执行错误
    /// </summary>
    /// <param name="reason"></param>
    /// <param name="ctx"></param>
    /// <returns></returns>
    public static BehaviorResult Error(string reason, object? ctx = null)
    => new(BehaviorStatus.Error, reason, ctx);
}

/// <summary>
/// 行为接口
/// </summary>
/// <typeparam name="A">演员泛型</typeparam>
public interface IBehavior<A> where A : IActor
{
    /// <summary>
    /// 准备执行行为
    /// </summary>
    /// <param name="actor"></param>
    void Enter(A actor);

    /// <summary>
    /// 退出行为执行
    /// </summary>
    /// <param name="actor"></param>
    void Exit(A actor);

    /// <summary>
    /// 正在执行行为
    /// </summary>
    /// <param name="actor"></param>
    BehaviorResult Execute(A actor, double delta);

}
