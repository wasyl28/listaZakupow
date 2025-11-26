using System.Collections.ObjectModel;
namespace sklep
{

    public partial class MainPage : ContentPage
    {
        public class ShoppingItem
        {
            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public decimal Total => Price * Quantity;
        }
        ObservableCollection<ShoppingItem> Items = new();
        public MainPage()
        {
            InitializeComponent();
            ProductsView.ItemsSource = Items;
        }
        void OnAddClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameEntry.Text))
                return;
            if (!decimal.TryParse(PriceEntry.Text, out decimal price))
                return;

            int qty = (int)QuantityStepper.Value;

            Items.Add(new ShoppingItem
            {
                Name = NameEntry.Text,
                Price = price,
                Quantity = qty
            });
            UpdateTotal();

            NameEntry.Text = "";
            PriceEntry.Text = "";
            QuantityStepper.Value = 1;
        }
        void OnRemoveClicked(object sender, EventArgs e)
        {
            var item = (sender as Button)?.CommandParameter as ShoppingItem;
            if (item != null)
            {
                Items.Remove(item);
                UpdateTotal();
            }
        }
        void UpdateTotal()
        {
            decimal sum = Items.Sum(i => i.Total);
            TotalSumLabel.Text = $"Suma: {sum:C}";
        }

    }
}
