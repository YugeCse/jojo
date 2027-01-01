using Godot;
using System;

namespace Jojo.Utilities;

/// <summary>
/// 抛物线工具类
/// </summary>
public class ParabolaUtility
{

    /// <summary>
    /// 计算抛物线
    /// </summary>
    /// <param name="a">已知点A</param>
    /// <param name="vertex">顶点坐标</param>
    /// <param name="inputX">输入的点X坐标</param>
    public static float FromPoints(Vector2 a, Vector2 vertex, float inputX)
    {
        if (a == vertex)
            throw new Exception("点A不能与顶点坐标相同！");
        var coefficient =
            (a.X - vertex.X) / MathF.Pow(a.Y - vertex.Y, 2f);
        return coefficient * MathF.Pow(inputX - vertex.X, 2f) + vertex.Y;
    }

}
