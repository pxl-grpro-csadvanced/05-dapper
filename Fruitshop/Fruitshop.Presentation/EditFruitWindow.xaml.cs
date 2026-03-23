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
    /// Interaction logic for EditFruitWindow.xaml
    /// </summary>
    public partial class EditFruitWindow : Window
    {
        private Fruit _fruit;

        public EditFruitWindow(Fruit fruit)
        {
            InitializeComponent();

            //this.Fruit = fruit ?? new Fruit();
            if (fruit != null)
            {
                _fruit = fruit;
                nameTextBox.Text = fruit.Name;
                colorTextBox.Text = fruit.Color;
                seasonTextBox.Text = fruit.Season;
            }
        }

        private void okButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                FruitService service = new FruitService();
                if (_fruit != null)
                {
                    _fruit.Name = nameTextBox.Text;
                    _fruit.Color = colorTextBox.Text;
                    _fruit.Season = seasonTextBox.Text;
                    service.Update(_fruit);
                }
                else
                {
                    service.Add(new Fruit() { Name = nameTextBox.Text, Color = colorTextBox.Text, Season = seasonTextBox.Text });
                }
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Melding", MessageBoxButton.OK, MessageBoxImage.Exclamation);

            }
        }

        private void cancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
