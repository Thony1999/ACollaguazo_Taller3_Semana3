using System;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace ACollaguazo_Taller3_Semana3
{
    internal class Program : MauiApplication
    {
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        static void Main(string[] args)
        {
            var app = new Program();
            app.Run(args);
        }
    }
}
