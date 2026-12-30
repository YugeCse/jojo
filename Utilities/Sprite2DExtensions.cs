using Godot;

namespace Jojo.Utilities;

/// <summary>
/// 
/// </summary>
public static class AnimatedSprite2DExtensions
{

    extension(AnimatedSprite2D node)
    {
        /// <summary>
        /// 播放目标动画
        /// </summary>
        /// <param name="animatedSprite"></param>
        /// <param name="animName"></param>
        public void PlayAnimation(
            string animName,
            bool repeat = false)
        {
            var needPlayAnim = repeat;
            if (node.Animation != animName)
            {
                needPlayAnim = true;
                node.Animation = animName;
            }
            if (needPlayAnim) node.Play();
        }
    }

}
