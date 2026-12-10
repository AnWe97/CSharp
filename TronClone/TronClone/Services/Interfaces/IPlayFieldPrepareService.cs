namespace TronClone.Services.Interfaces;

public interface IPlayFieldPrepareService
{
    string[,] PreparePlayField(int width, int height);
}