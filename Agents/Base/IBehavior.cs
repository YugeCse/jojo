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

public readonly struct BehaviorResult
{
    public BehaviorStatus Status { get; }
    public string ? Reason { get; }
    public object ? Context { get; }

    public BehaviorResult(
        BehaviorStatus status,
        string ? reason = null,
        object ? context = null)
    {
        Status = status;
        Reason = reason;
        Context = context;
    }

    public static BehaviorResult Running()
    => new (BehaviorStatus.Running, string.Empty, null);

    public static BehaviorResult Success()
    => new (BehaviorStatus.Success, string.Empty, null);

    public static BehaviorResult Failed(string reason, object ? ctx = null)
    => new (BehaviorStatus.Failed, reason, ctx);

    public static BehaviorResult Cancelled(string reason = "Cancelled",
                                           object ? ctx = null)
    => new (BehaviorStatus.Cancelled, reason, ctx);

    public static BehaviorResult Error(string reason, object ? ctx = null)
    => new (BehaviorStatus.Error, reason, ctx);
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
    /// <param name="Actor"></param>
    BehaviorResult Execute(A Actor, double delta);

}
