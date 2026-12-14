using System.Collections.ObjectModel;
namespace KatalogMobilny;

public partial class ProduktListPage : ContentPage
{
    private ObservableCollection<Product> produkty = new ObservableCollection<Product>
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

    private /*async*/ void ProductSelected(object sender, SelectionChangedEventArgs e)
    {
        //if(e.CurrentSelection.FirstOrDefault() is Produkt selectedProduct)
        //{
        //    await DisplayAlertAsync("Wybrano", 
        //                            $"Wybrano produkt: {selectedProduct.Nazwa}", 
        //                            "OK");
        //}
        if (e.CurrentSelection.FirstOrDefault() is Product selectedProduct)
        {
            SelectedProductLabel.Text = $"Wybrano produkt: {selectedProduct.Name}";
        }
        else
        {
            SelectedProductLabel.Text = "Wybrany produkt: Brak";
        }
    }

    private void AddProduct(object sender, EventArgs e)
    {
        int licznik = produkty.Count + 1;
        produkty.Add(new Product($"Nowy produkt {licznik}", 0, "Kategoria", 0, 1));
        RefreshCounter();
    }
    private void RefreshCounter()
    {
        ProductCountLabel.Text = $"Produktów: {produkty.Count}";
    }

    private void ProductRemoved(object sender, EventArgs e)
    {
        //jeżeli zaznaczon pyzycja jest instancja klasy product
        if (ProductCollectionView.SelectedItem is Product selectedProduct) 
        {
            //możemy ją usunąć z ObservableCollection
            produkty.Remove(selectedProduct);
            RefreshCounter();
        }
        else{
            //jeżeli nie to wyświetlimy stosowny komunikat
            //DisplayAlert jest przestarzały ale na ten jeden raz zostanie
            DisplayAlert("Usuń", "Najpierw wybierz produkt z listy", "OK");
        }
    }

    private void EditProdukt(object sender, EventArgs e)
    {
        //tylko na test żeby pokazać - zwiększa cene produktu o 10 zł
        if (ProductCollectionView.SelectedItem is Product selectedProduct)
        {
            //możemy ją usunąć z ObservableCollection
            selectedProduct.Price += 10;
        }
    }

    private async void NewProdukt(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(NewProductPage));
    }
}