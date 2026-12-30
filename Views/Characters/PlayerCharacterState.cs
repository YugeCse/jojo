namespace Jojo.Views.Characters;

/// <summary>
/// 玩家状态
/// </summary>
public enum PlayerCharacterState
{
    Idle,
    Run,
    Crouch,         // 蹲
    Jump,           // 起跳/空中
    StandLookUp,    // 站立朝上
    StandDiagUp,    // 斜上
    StandDiagDown   // 斜下
}
