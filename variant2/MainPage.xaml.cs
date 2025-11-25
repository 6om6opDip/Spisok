using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;

namespace variant2
{
    public partial class MainPage : ContentPage, INotifyPropertyChanged
    {
        private ObservableCollection<ShoppingItem> _shoppingItems;
        public ObservableCollection<ShoppingItem> ShoppingItems
        {
            get => _shoppingItems;
            set
            {
                _shoppingItems = value;
                OnPropertyChanged();
                UpdateStats();
            }
        }

        private int _totalItemsCount;
        public int TotalItemsCount
        {
            get => _totalItemsCount;
            set
            {
                _totalItemsCount = value;
                OnPropertyChanged();
            }
        }

        private int _purchasedItemsCount;
        public int PurchasedItemsCount
        {
            get => _purchasedItemsCount;
            set
            {
                _purchasedItemsCount = value;
                OnPropertyChanged();
            }
        }

        public MainPage()
        {
            InitializeComponent();

            ShoppingItems = new ObservableCollection<ShoppingItem>
            {
                new ShoppingItem { Name = "Хлеб", Quantity = 1, Unit = "шт." },
                new ShoppingItem { Name = "Молоко", Quantity = 2, Unit = "л" },
                new ShoppingItem { Name = "Яйца", Quantity = 10, Unit = "шт." },
                new ShoppingItem { Name = "Сыр", Quantity = 300, Unit = "г" },
                new ShoppingItem { Name = "Яблоки", Quantity = 1, Unit = "кг" },
                new ShoppingItem { Name = "Помидоры", Quantity = 500, Unit = "г" },
                new ShoppingItem { Name = "Курица", Quantity = 1, Unit = "кг" },
                new ShoppingItem { Name = "Лосось", Quantity = 400, Unit = "г" }
            };

            ShoppingListCollectionView.ItemsSource = ShoppingItems;
            ShoppingItems.CollectionChanged += (s, e) => UpdateStats();
        }

        private void UpdateStats()
        {
            if (ShoppingItems == null) return;

            TotalItemsCount = (int)ShoppingItems.Sum(item => item.Quantity);
            PurchasedItemsCount = (int)ShoppingItems.Where(item => item.IsPurchased).Sum(item => item.Quantity);
        }

        private void OnItemCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.BindingContext is ShoppingItem item)
            {
                item.IsPurchased = e.Value;
                UpdateStats();
            }
        }

        private async void OnAddItemClicked(object sender, EventArgs e)
        {
            string name = await DisplayPromptAsync("Добавить продукт", "Введите название продукта:");
            if (string.IsNullOrWhiteSpace(name)) return;

            string quantityStr = await DisplayPromptAsync("Количество", "Введите количество:", "OK", "Отмена", "1", -1, Keyboard.Numeric);
            if (string.IsNullOrWhiteSpace(quantityStr)) return;

            if (!double.TryParse(quantityStr, out double quantity))
            {
                await DisplayAlert("Ошибка", "Введите корректное число", "OK");
                return;
            }

            string unit = await DisplayActionSheet("Выберите единицу измерения:", "Отмена", null,
                "шт.", "кг", "г", "л", "мл", "уп.", "пачка");

            if (unit == "Отмена" || string.IsNullOrEmpty(unit)) return;

            ShoppingItems.Add(new ShoppingItem
            {
                Name = name,
                Quantity = quantity,
                Unit = unit,
                IsPurchased = false
            });
        }

        private async void OnEditQuantityClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is ShoppingItem item)
            {
                string quantityStr = await DisplayPromptAsync("Изменить количество",
                    $"Текущее: {item.QuantityWithUnit}\nВведите новое количество:",
                    "OK", "Отмена", item.Quantity.ToString(), -1, Keyboard.Numeric);

                if (string.IsNullOrWhiteSpace(quantityStr)) return;

                if (!double.TryParse(quantityStr, out double newQuantity))
                {
                    await DisplayAlert("Ошибка", "Введите корректное число", "OK");
                    return;
                }

                string newUnit = await DisplayActionSheet("Выберите единицу измерения:", "Отмена", null,
                    "шт.", "кг", "г", "л", "мл", "уп.", "пачка");

                if (newUnit != "Отмена" && !string.IsNullOrEmpty(newUnit))
                {
                    item.Quantity = newQuantity;
                    item.Unit = newUnit;
                    UpdateStats();
                }
            }
        }

        private async void OnRemoveItemClicked(object sender, EventArgs e)
        {
            if (ShoppingItems.Count == 0)
            {
                await DisplayAlert("Внимание", "Список покупок пуст!", "OK");
                return;
            }

            string[] items = ShoppingItems.Select(x => $"{x.Name} - {x.QuantityWithUnit}").ToArray();
            string selectedItem = await DisplayActionSheet("Выберите продукт для удаления:", "Отмена", null, items);

            if (!string.IsNullOrEmpty(selectedItem) && selectedItem != "Отмена")
            {
                var itemName = selectedItem.Split('-')[0].Trim();
                var itemToRemove = ShoppingItems.FirstOrDefault(x => x.Name == itemName);
                if (itemToRemove != null)
                {
                    ShoppingItems.Remove(itemToRemove);
                }
            }
        }

        private void OnDeleteItemClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is ShoppingItem item)
            {
                ShoppingItems.Remove(item);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class ShoppingItem : INotifyPropertyChanged
    {
        private string _name;
        private bool _isPurchased;
        private double _quantity;
        private string _unit;

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public bool IsPurchased
        {
            get => _isPurchased;
            set
            {
                _isPurchased = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(QuantityWithUnit));
            }
        }

        public double Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(QuantityWithUnit));
            }
        }

        public string Unit
        {
            get => _unit;
            set
            {
                _unit = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(QuantityWithUnit));
            }
        }

        public string QuantityWithUnit => $"{Quantity} {Unit}";

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}