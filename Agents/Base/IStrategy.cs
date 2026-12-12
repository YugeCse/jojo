using System;

namespace Jojo.Agents.Base;

/// <summary>
/// 策略上下文对象
/// </summary>
/// <typeparam name="A">演员泛型</typeparam>
/// <typeparam name="S">状态泛型</typeparam>
/// <typeparam name="R">执行结果泛型</typeparam>
/// <param name="Actor">演员对象</param>
/// <param name="CurrentState">当前的状态</param>
/// <param name="LastExecResult">上次执行的结果</param>
public record class StrategyContext<A, S>(
        A Actor,
        S CurrentState,
        BehaviorResult? LastExecResult
    ) where A : IActor where S : struct, Enum;

/// <summary>
/// 策略接口类
/// </summary>
/// <typeparam name="A">演员泛型</typeparam>
/// <typeparam name="S">Ai状态泛型</typeparam>
public interface IStrategy<A, S> where A : IActor where S : struct, Enum
{

    /// <summary>
    /// 决策方法
    /// </summary>
    /// <param name="ctx">决策依据</param>
    /// <returns>获得支持的新状态</returns>
    AgentResult Decide(StrategyContext<A, S> ctx, double delta);

}
