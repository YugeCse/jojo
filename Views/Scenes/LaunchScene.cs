using Godot;

namespace Jojo.Views.Scenes;

/// <summary>
/// 启动场景
/// </summary>
public partial class LaunchScene : Control
{

    /// <summary>
    /// 主场景资源
    /// </summary>
    [Export]
    public PackedScene MainScene;

    /// <summary>
    /// 启动图的精灵对象
    /// </summary>
    [Export]
    public TextureRect SplashTexture;

    /// <summary>
    /// 启动图的图帧资源
    /// </summary>
    [Export]
    public Resource LaunchSpriteFramesResource;

    /// <summary>
    /// 动画图的fps数据
    /// </summary>
    private double animateFps;

    private double timerMsc = 0;

    private int _frameIndex = 0;

    private SpriteFrames SpriteFrames;

    private bool isClickEnterGame = false;

    public override void _EnterTree()
    {
        base._EnterTree();
        var winSize = GetWindow().Size;
        var scale = (float)ProjectSettings
            .GetSetting("display/window/stretch/scale", 2.0f).AsDouble();
        DisplayServer.WindowSetSize(
            new Vector2I((int)(winSize.X * scale), (int)(winSize.Y * scale)));
    }

    public override void _Ready()
    {
        base._Ready();
        SpriteFrames = LaunchSpriteFramesResource as SpriteFrames;
        animateFps = SpriteFrames.GetAnimationSpeed("default");
    }

    public override void _PhysicsProcess(double delta)
    {
        var isAcceptPressed =
            Input.IsActionJustPressed("ui_accept");
        if (isAcceptPressed && !isClickEnterGame)
        {
            isClickEnterGame = true;
            GotoMainScene(); //跳转到主场景
            return;
        }
        timerMsc += delta;
        if (timerMsc >= 1.0 / animateFps)
        {
            timerMsc = 0;
            var frameCount = SpriteFrames
                .GetFrameCount("default");
            SplashTexture.Texture = SpriteFrames
                .GetFrameTexture("default", _frameIndex);
            _frameIndex = (_frameIndex + 1) % frameCount;
        }
        AdjustSplashTexturePosition(); //调整启动时图的坐标信息
    }

    /// <summary>
    /// 调整启动时图的坐标信息
    /// </summary>
    private void AdjustSplashTexturePosition()
    {
        var visibleRectSize =
            GetViewport().GetVisibleRect().Size;
        var offsetX = (visibleRectSize.X - SplashTexture.Size.X) / 2f;
        var offsetY = (visibleRectSize.Y - SplashTexture.Size.Y) / 2f;
        SplashTexture.Position = new Vector2(offsetX, offsetY);
    }

    public override void _Input(InputEvent @event)
    {
        if (!isClickEnterGame &&
           ((@event is InputEventMouseButton me && me.Pressed) ||
            (@event is InputEventScreenTouch touch && touch.Pressed)))
        {
            isClickEnterGame = true;
            GotoMainScene(); //跳转到主场景
            GD.Print($"touch the screen");
        }
    }

    /// <summary>
    /// 跳转到主场景
    /// </summary>
    private void GotoMainScene() => GetTree().ChangeSceneToPacked(MainScene);

}
