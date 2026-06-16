using MauiAppFit.Helpers;
using Microsoft.Extensions.DependencyInjection;
using SQLite;


namespace MauiAppFit
{
    public partial class App : Application
       
    {
        static SQLiteDatabaseHelper? database;

        public static SQLiteDatabaseHelper? Database
        {
            get
            {
                if (database == null)
                {
                    var local_instalacao = Environment.SpecialFolder.ApplicationData;
                    var caminho_local = Environment.GetFolderPath(local_instalacao);
                    string arquivo_sqlite = Path.Combine(caminho_local, "atividade.db3");
                    database = new SQLiteDatabaseHelper(arquivo_sqlite);
                }
                return database;
            }
        }


        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Window w = new Window( new AppShell());
            w.Width = 430;
            w.Height = 860;
            return w;
        }
    }
}