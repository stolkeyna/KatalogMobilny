namespace KatalogMobilny
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            //zarejestrujemy sobie stronę nowego produltu
            Routing.RegisterRoute(nameof(NewProductPage), typeof(NewProductPage));
        }
    }
}
