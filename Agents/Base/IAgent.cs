#nullable enable

namespace Jojo.Agents.Base;

using System;
using Godot;

/// <summary>
/// Agent执行结果状态
/// </summary>
public enum AgentResultStatus
{
    /// <summary>
    /// 执行成功
    /// </summary>
    Success,
    /// <summary>
    /// 行为正常执行，但目标没达成
    /// </summary>
    Failed,
    /// <summary>
    /// 外部打断，主动放弃
    /// </summary>
    Cancelled,
    /// <summary>
    /// 异常、参数非法、资源不存在
    /// </summary>
    Error
}

/// <summary>
/// Agent执行结果
/// </summary>
public readonly struct AgentResult
{
    public AgentResultStatus Status { get; }

    public string Reason { get; }

    public object? Context { get; }

    private AgentResult(
        AgentResultStatus status,
        string reason,
        object? context
    )
    {
        Status = status;
        Status = status;
        Reason = reason;
        Context = context;
    }

    public static AgentResult Success(object? context = null)
    => new(AgentResultStatus.Success, string.Empty, context);

    public static AgentResult Failed(
        string reason,
        object? context = null
    ) => new(AgentResultStatus.Failed, reason, context);

    public static AgentResult Cancelled(
        string reason = "Cancelled",
        object? context = null
    ) => new(AgentResultStatus.Cancelled, reason, context);

    public static AgentResult Error(
        string reason,
        object? context = null
    ) => new(AgentResultStatus.Error, reason, context);

    public bool IsSuccess => Status == AgentResultStatus.Success;

    public bool IsFailed => Status == AgentResultStatus.Failed;

    public bool IsError => Status == AgentResultStatus.Error;

    public bool IsCancelled => Status == AgentResultStatus.Cancelled;
}

/// <summary>
/// Agent接口
/// </summary>
/// <typeparam name="A">演员泛型</typeparam>
/// <typeparam name="S">状态泛型</typeparam>
/// <typeparam name="SY">决策泛型</typeparam>
public interface IAgent<A, S> where A : IActor where S : struct, Enum
{

    /// <summary>
    /// 更新帧方法
    /// </summary>
    /// <param name="delta"></param>
    public void Update(double delta);

    /// <summary>
    ///  演员的决策对象
    /// </summary>
    public IStrategy<A, S> ActorStrategy { get; }

    /// <summary>
    /// 当前正在执行的行为
    /// </summary>
    public IBehavior<A> CurrentBehavior { get; }

}
