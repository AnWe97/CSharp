namespace DungeonGame.Core;

public class GameBalanceSettings
{
    //Player
    public int PlayerMaxHealth { get; } = 50;
    public int PlayerLightDamage { get; } = 6;
    public int PlayerLightCritDamage { get; } = 9;
    public int PlayerHeavyDamage { get; } = 10;
    public int PlayerHeavyCritDamage { get; } = 15;
    public int PlayerCritChance { get; } = 10;
    public int PlayerLightMissChance { get; } = 5;
    public int PlayerHeavyMissChance { get; } = 30;

    // Orc
    public int OrcMaxHealth { get; } = 10;
    public int OrcMinAttackDamage { get; } = 2;
    public int OrcMaxAttackDamage { get; } = 4;
    public int OrcMinGold { get; } = 0;
    public int OrcMaxGold { get; } = 100;
    public int OrcMissChance { get; } = 20;
    public int OrcCritChance { get; } = 0;
    public int OrcCritDamage { get; } = 0;
    
    //Orc Queen
    public int OrcQueenMaxHealth { get; } = 25;
    public int OrcQueenLightAttackDamage { get; } = 5;
    public int OrcQueenHeavyAttackDamage { get; } = 10;
    public int OrcQueenGold { get; } = 200;
    public int OrcQueenLightMissChance { get; } = 20;
    public int OrcQueenHeavyMissChance { get; } = 50;
    public int OrcQueenCritChance { get; } = 0;
    public int OrcQueenCritDamage { get; } = 0;
    
    //Combat Room
    public int CombatRoomAmount { get; } = 4;
    public int CombatRoomMinOrcs { get; } = 0;
    public int CombatRoomMaxOrcs { get; } = 3;
    
    //BossRoom
    public int BossRoomOrcAmount { get; } = 2;
    
    //Bomb
    public int BombDamage { get; } = 20;
    
    //Small Healing Potion
    public int SmallHealingPotionHealAmount { get; } = 20;
}