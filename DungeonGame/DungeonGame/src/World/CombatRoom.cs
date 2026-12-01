using DungeonGame.Combat;
using DungeonGame.Core.Interfaces;
using DungeonGame.Entities.Interfaces;
using DungeonGame.World.Interfaces;

namespace DungeonGame.World;

public class CombatRoom : IRoom
{
    private List<ICombatant> _enemies;
    private readonly BattleSystem _battleSystem;

    public CombatRoom(string roomName, List<ICombatant> enemies, BattleSystem battleSystem)
    {
        Name = roomName;
        _enemies = enemies;
        _battleSystem = battleSystem;
    }
    
    public void Enter(ICombatant player)
    {
        _battleSystem.Battle(player, _enemies, $"{Name}");
    }
    
    public String Name { get; }
}