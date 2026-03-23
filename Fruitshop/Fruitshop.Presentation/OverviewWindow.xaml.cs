using Fruitshop.Application;
using Fruitshop.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Fruitshop.Presentation
{
    /// <summary>
    /// Interaction logic for OverviewWindow.xaml
    /// </summary>
    public partial class OverviewWindow : Window
    {
        FruitService _service = new FruitService();

        public OverviewWindow()
        {
            InitializeComponent();
            RefreshListBox();
        }

        private void RefreshListBox()
        {
            fruitListBox.ItemsSource = null;
            fruitListBox.ItemsSource = _service.GetAllFruits();
        }

        private void fruitListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            EditFruitWindow editWindow = new EditFruitWindow((Fruit)fruitListBox.SelectedItem);
            if (editWindow.ShowDialog() == true)
            {
                RefreshListBox();
            }
        }

        private void createFruitButton_Click(object sender, RoutedEventArgs e)
        {
            //_service.Add(new Fruit() { Name = "Koen", Color = "Blauw", Season = "Zomer" });
            EditFruitWindow editWindow = new EditFruitWindow(null);
            if (editWindow.ShowDialog() == true)
            {
                RefreshListBox();
            }
        }

        private void deleteFruitButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Bent u zeker dat u dit fruit wil verwijderen?", "Bevestiging", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                _service.Delete(((Fruit)fruitListBox.SelectedItem).Id);
            }
            RefreshListBox();
        }
    }
}
