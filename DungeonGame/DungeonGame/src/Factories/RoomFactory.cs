using DungeonGame.Combat;
using DungeonGame.Core;
using DungeonGame.Core.Interfaces;
using DungeonGame.Entities;
using DungeonGame.Entities.Interfaces;
using DungeonGame.Factories.Interfaces;
using DungeonGame.World;
using DungeonGame.World.Interfaces;

namespace DungeonGame.Factories;

public class RoomFactory : IRoomFactory
{
    private int _roomNumber = 1;
    private readonly GameBalanceSettings _settings;
    private readonly BattleSystem _battleSystem;
    private readonly IEnemyFactory _enemyFactory;
    private readonly IGameLogger _logger;
    
    public RoomFactory(GameBalanceSettings settings, BattleSystem battleSystem, IEnemyFactory enemyFactory, IGameLogger logger)
    {
        _settings = settings;
        _battleSystem = battleSystem;
        _enemyFactory = enemyFactory;
        _logger = logger;
    }

    public IRoom CreateRoom(RoomType type)
    {
        switch (type)
        {
            case(RoomType.CombatRoom):
                int roomNumber = _roomNumber;
                _roomNumber++;
                
                int orcAmount = Random.Shared.Next(_settings.CombatRoomMinOrcs,  _settings.CombatRoomMaxOrcs + 1);

                List<ICombatant> orcArray = new List<ICombatant>();;
                
                for (int i = 0; i < orcAmount; i++)
                {
                    orcArray.Add(_enemyFactory.CreateEnemy(EnemyType.Orc));
                }
                
                return new CombatRoom($"Room {roomNumber}", orcArray, _battleSystem);
            
            case(RoomType.BossRoom):
                List<ICombatant> bossArray = new List<ICombatant>();
                
                for (int i = 0; i < _settings.BossRoomOrcAmount; i++)
                {
                    bossArray.Add(_enemyFactory.CreateEnemy(EnemyType.Orc));
                }
                
                bossArray.Add(_enemyFactory.CreateEnemy(EnemyType.OrcQueen));
                
                return new BossRoom("Throne Room", _logger, bossArray,  _battleSystem);
            
            default:
                throw new ArgumentOutOfRangeException(nameof(type));
        }
    }
}