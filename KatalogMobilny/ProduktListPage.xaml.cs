namespace KatalogMobilny;

public partial class ProduktListPage : ContentPage
{
    private List<Product> produkty = new List<Product>
    {
        new Product("Procesor AMD Ryzen 5", 899, "Procesory", 4, 1),
        new Product("Karta graficzna RTX 4060", 1649, "Karty graficzne", 0, 1),
        new Product("Pamięć RAM 16 GB", 229, "Pamięci RAM", 12, 1),
        new Product("Dysk SSD 1 TB", 349, "Dyski SSD", 7, 1)
    };
    public ProduktListPage()
	{
        InitializeComponent();
        ProductCollectionView.ItemsSource = produkty;
        ProductCountLabel.Text = $"Produktów: {produkty.Count}";
    }

    private async Task ProductCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if(e.CurrentSelection.FirstOrDefault() is Product selectedProduct)
        {
            await DisplayAlertAsync("Wybrano",
                $"Wybrano produkt: {selectedProduct.Name}",
                "OK");
        }
    }
}