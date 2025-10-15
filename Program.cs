using System.Threading.Tasks;

internal class Program
{
    static async Task Main(string[] args)
    {
        VestaBoard board = new VestaBoard();
        await board.Main();
    }
}