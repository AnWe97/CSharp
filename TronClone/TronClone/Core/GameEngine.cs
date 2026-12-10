using TronClone.CLI;
using TronClone.Entities;
using TronClone.IO.Interfaces;
using TronClone.Services.Interfaces;

namespace TronClone.Core;

public class GameEngine
{
    private readonly ILogger _logger;
    private readonly IPlayField _playField;
    private readonly IPlayFieldPrintService _playFieldPrintService;
    private readonly IDirectionService _directionService;
    private readonly IMoveService _moveService;
    private readonly IFieldCheckService _fieldCheckService;

    public GameEngine
    (
        ILogger logger,
        IPlayField playField,
        IPlayFieldPrintService playFieldPrintService,
        IDirectionService directionService,
        IMoveService moveService,
        IFieldCheckService fieldCheckService
    )
    
    {
        _logger = logger;
        _playField = playField;
        _playFieldPrintService = playFieldPrintService;
        _directionService = directionService;
        _moveService = moveService;
        _fieldCheckService = fieldCheckService;
    }

    public void Run(List<Player> players)
    {
        //Menu Logic?
        
        while (true)
        {
            bool gameEnd = false;
            _logger.Clear();
            _playFieldPrintService.PrintPlayField(_playField);
            _directionService.ChooseDirection(players);
            
            foreach (var player in players)
            {
                if (!_fieldCheckService.CheckFieldValid(player,  _playField))
                {
                    player.IsAlive =  false;
                    // _logger.Clear();
                    _logger.Log($"{player.Sign} has lost the game.");
                    gameEnd = true;
                    break;
                }
                _moveService.Move(player, _playField);
            }

            if (gameEnd)
            {
                break;
            }
            
            Thread.Sleep(300);
        }
        
    }
}