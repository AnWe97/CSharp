using TronClone.CLI;
using TronClone.Core;
using TronClone.Entities;
using TronClone.IO;
using TronClone.IO.Interfaces;
using TronClone.Services;
using TronClone.Services.Interfaces;

var settings = new Settings();
var logger = new Logger();

IMoveService moveService = new MoveService();
IDirectionService directionService = new DirectionService();
IPlayFieldPrintService playFieldPrintService = new PlayFieldPrintService(logger);
IPlayFieldPrepareService prepareService = new PlayFieldPrepareService();
IFieldCheckService fieldCheckService = new FieldCheckService();

string[,] preparedPlayField = prepareService.PreparePlayField(settings.PlayFieldWidth, settings.PlayFieldHeight);

IPlayField playField = new PlayField(preparedPlayField);

List<Player> players = new List<Player>();

for (int i = 0; i < settings.PlayerCount; i++)
{
    players.Add(new Player($"{settings.PlayerSigns[i]}", true, settings.PlayerXStartCoordinate, settings.PlayerYStartCoordinate, (i+1)));
    settings.PlayerYStartCoordinate += 5;
}

GameEngine gameEngine = new GameEngine(logger, playField, playFieldPrintService, directionService, moveService, fieldCheckService);

gameEngine.Run(players);


//To Do:
//- Collision (Fields/Border)
//- End Screen
//- Menu?
