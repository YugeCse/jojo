using Godot;

namespace Utilities;

/// <summary>
/// 
/// </summary>
public static class AnimatedSpriteUtility
{

    /// <summary>
    /// 播放目标动画
    /// </summary>
    /// <param name="animatedSprite"></param>
    /// <param name="animName"></param>
    public static void PlayAnimation(this AnimatedSprite2D animatedSprite, string animName)
    {
        if (animatedSprite.Animation != animName)
        {
            animatedSprite.Animation = animName;
            animatedSprite.Play();
        }
        else if (!animatedSprite.IsPlaying())
        {
            animatedSprite.Play();

        }
    }

}