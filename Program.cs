using GeometryWars3;

namespace Geometry_Wars_3_Dimensions
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            using var game = new GeometryWarsGame();
            game.Run();
        }
    }
}
