namespace Tyuiu.AytuvarovTK.Sprint7.V10
{
    internal static class Program
    {
        // Точка входа в программу. Здесь всё начинается.
        [STAThread]
        static void Main()
        {
            // Эта строчка настраивает приложение (шрифты, DPI и т.п.)
            ApplicationConfiguration.Initialize();
            // Открываю нашу главную форму с заказами
            Application.Run(new FormMain());
        }
    }
}