namespace DungeonGame.Core;

public class GameBalanceSettings
{
    //Player
    public int PlayerMaxHealth { get; } = 50;
    public int PlayerLightDamage { get; } = 6;
    public int PlayerHeavyDamage { get; } = 6;
    public int PlayerCritDamage { get; } = 9;
    public int PlayerCritChance { get; } = 10;
    public int PlayerMissChance { get; } = 5;

    // Orc
    public int OrcMaxHealth { get; } = 10;
    public int OrcMinAttackDamage { get; } = 2;
    public int OrcMaxAttackDamage { get; } = 4;
    public int OrcMinGold { get; } = 0;
    public int OrcMaxGold { get; } = 100;
    public int OrcMissChance { get; } = 20;
    
    //Orc Queen
    public int OrcQueenMaxHealth { get; } = 25;
    public int OrcQueenLightAttackDamage { get; } = 5;
    public int OrcQueenHeavyAttackDamage { get; } = 7;
    public int OrcQueenGold { get; } = 200;
    public int OrcQueenMissChance { get; } = 20;
    
    //Combat Room
    public int CombatRoomAmount { get; } = 4;
    public int CombatRoomMinOrcs { get; } = 0;
    public int CombatRoomMaxOrcs { get; } = 3;
    
    //BossRoom
    public int BossRoomOrcAmount { get; } = 2;
}