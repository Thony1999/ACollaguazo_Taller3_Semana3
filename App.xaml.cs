namespace ACollaguazo_Taller3_Semana3
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new Views.vContacto());

        }

        //protected override Window CreateWindow(IActivationState? activationState)
        //{
        //    //return new Window(new Views.vContacto());
        //}
    }
}