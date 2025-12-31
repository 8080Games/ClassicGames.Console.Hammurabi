using ClassicGames.Console;
using ClassicGames.Engine;
using ClassicGames.Games;

namespace ClassicGames.Console.Hammurabi;

class Program
{
    static void Main(string[] args)
    {
        var runner = new HammurabiRunner();
        runner.Run();
    }
}

class HammurabiRunner : ConsoleGameRunner
{
    protected override GameEngine CreateGame()
    {
        return HammurabiGame.CreateGame();
    }
}
