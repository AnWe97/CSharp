namespace TronClone.Core;

public class Settings
{
    public int PlayFieldWidth { get; } = 100;
    public int PlayFieldHeight { get; } = 30;
    public int PlayerCount { get; } = 2;
    public string[] PlayerSigns { get; } = ["@", "#"];
    public int PlayerXStartCoordinate { get; } = 5;
    public int PlayerYStartCoordinate { get; set; } = 5;
}