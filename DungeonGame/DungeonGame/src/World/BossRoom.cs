using DungeonGame.Combat;
using DungeonGame.Core.Interfaces;
using DungeonGame.Entities.Interfaces;
using DungeonGame.World.Interfaces;

namespace DungeonGame.World;

public class BossRoom : IRoom
{
    private readonly IGameLogger _logger;
    private List<ICombatant> _enemies;
    private readonly BattleSystem _battleSystem;

    public BossRoom(String name, IGameLogger logger, List<ICombatant> enemies, BattleSystem battleSystem)
    {
        Name = name;
        _logger = logger;
        _enemies = enemies;
        _battleSystem = battleSystem;
    }
    
    public void Enter(ICombatant player)
    {
        _battleSystem.Battle(player, _enemies, Name);

        if (player.IsAlive)
        {
            _logger.Log($"{player.Name} defeated the boss and cleared the dungeon.");
        }
    }
    
    public string Name { get; }
}