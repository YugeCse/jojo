using Godot;
using System;

namespace Jojo.Views.Huds;

/// <summary>
/// 玩家HUD视图
/// </summary>
public partial class HeroHud : CanvasLayer
{

    /// <summary>
    /// 生命进度条
    /// </summary>
    [Export]
    TextureProgressBar LifeProgressBar;

    /// <summary>
    /// 生命总量表示容器
    /// </summary>
    [Export]
    HBoxContainer LifeCountContainer;

    /// <summary>
    /// 生命表示的图片资源
    /// </summary>
    [Export]
    Texture2D LifeMedalTextureResource;

    /// <summary>
    /// 更新生命血量百分值
    /// </summary>
    /// <param name="percent">小数值</param>
    public void UpdateLifeBlood(float percent)
    {
        LifeProgressBar?.Value = percent * 100f;
    }

    /// <summary>
    /// 更新当前生命数
    /// </summary>
    /// <param name="count">生命数</param>
    public void UpdateLifeCount(int count)
    {
        if (LifeCountContainer == null) return;
        var childCount =
            LifeCountContainer.GetChildCount();
        if (count >= 3 && childCount == 3) return;
        var diff =
            Math.Min(Math.Max(3, count), count) - childCount;
        if (diff > 0)
        {
            for (int i = 0; i < diff; i++)
            {
                var sprite =
                    CreateLifeMedalSprite();
                LifeCountContainer.AddChild(sprite);
            }
        }
        else
        {
            for (int i = 0; i > diff; i--)
            {
                if (childCount - 1 < 0) break;
                var node = LifeCountContainer
                    .GetChild(childCount - 1);
                childCount--; //已经删除1个了，所以这里要减少
                LifeCountContainer.RemoveChild(node);
            }
        }
    }

    /// <summary>
    /// 创建生命Medal的精灵图像
    /// </summary>
    /// <returns></returns>
    private TextureRect CreateLifeMedalSprite()
    {
        return new TextureRect
        {
            Texture = LifeMedalTextureResource
        };
    }

}
