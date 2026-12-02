using LoginMonitor.Menu;

namespace LoginMonitor
{
    // Program.cs is kept minimal: it only starts the menu.
    public class Program
    {
        public static void Main(string[] args)
        {
            MenuApp app = new MenuApp();
            app.Run();
        }
    }
}
