using DungeonGame.Combat;
using DungeonGame.Combat.Interfaces;
using DungeonGame.Core;
using DungeonGame.Core.Interfaces;
using DungeonGame.Entities;
using DungeonGame.Factories;
using DungeonGame.Factories.Interfaces;
using DungeonGame.IO;
using DungeonGame.Items;
using DungeonGame.Items.Interfaces;
using DungeonGame.Services;
using DungeonGame.Services.Interfaces;
using DungeonGame.World.Interfaces;

var settings = new GameBalanceSettings();
var logger = new ConsoleLogger();
var playerItems = new List<IItem>
{
    new SmallHealingPotion(settings.SmallHealingPotionHealAmount),
    new Bomb(settings.BombDamage)
};

IEnemyFactory enemyFactory = new EnemyFactory(settings, logger);
IAttackSelector attackSelector = new ConsoleAttackSelector(logger);
IDungeonActionSelector dungeonActionSelector = new ConsoleDungeonActionSelector(logger);
ICombatActionSelector combatActionSelector = new ConsoleCombatActionSelector(logger);
IItemSelector itemSelector = new ConsoleItemSelector(logger);
IStatusDisplay statusDisplay = new StatusDisplay(logger);
IEnemySelector enemySelector = new ConsoleCombatEnemySelector(logger);
IItemUsageService itemUsageService = new ItemUsageService(itemSelector, logger, enemySelector);
BattleSystem system = new BattleSystem(logger, combatActionSelector, itemUsageService, statusDisplay, enemySelector);
IRoomFactory roomFactory = new RoomFactory(settings, system, enemyFactory, logger);

var playerAttacks = new List<IAttack>
{
    new LightAttack(
        settings.PlayerLightDamage,
        logger,
        settings.PlayerLightMissChance,
        settings.PlayerCritChance,
        settings.PlayerLightCritDamage),
    new HeavyAttack(
        settings.PlayerHeavyDamage,
        logger,
        settings.PlayerHeavyMissChance,
        settings.PlayerCritChance,
        settings.PlayerHeavyCritDamage)
};

var rooms = new List<IRoom>();

for (int i = 0; i < settings.CombatRoomAmount; i++)
{
    rooms.Add(roomFactory.CreateRoom(RoomType.CombatRoom));
}
rooms.Add(roomFactory.CreateRoom(RoomType.BossRoom));

GameEngine engine = new GameEngine(rooms, logger, itemUsageService, dungeonActionSelector, statusDisplay);

Player player = new Player(settings.PlayerMaxHealth, playerItems, playerAttacks, attackSelector);

engine.Run(player);