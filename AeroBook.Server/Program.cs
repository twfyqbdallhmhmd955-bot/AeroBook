namespace AeroBook.Server
{
    internal static class Program
    {
        /// <summary>
        ///  AeroBook Server: start this first, then open one or more AeroBook apps
        ///  and press "Live server" > Connect in each of them.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new ServerForm());
        }
    }
}
