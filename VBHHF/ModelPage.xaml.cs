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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace VBHHF
{
    /// <summary>
    /// Логика взаимодействия для ModelPage.xaml
    /// </summary>
    public partial class ModelPage : Page
    {
        public ModelPage()
        {
            InitializeComponent();
        }
        private void ModelComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedModel = (ModelComboBox.SelectedItem as ComboBoxItem).Content.ToString();
            ConfiguratorData.SoxranenieModel = selectedModel;
            string model1 = "Lada granta";
            string model2 = "Mercedes";
            string model3 = "Lexus";
            string model4 = "BMW";

            int price1 = 500000;
            int price2 = 4500000;
            int price3 = 6000000;
            int price4 = 2300000;

            int selectedPrice;

            if (selectedModel == model1)
            {
                selectedPrice = price1;
            }
            else if (selectedModel == model2)
            {
                selectedPrice = price2;
            }
            else if (selectedModel == model3)
            {
                selectedPrice = price3;
            }
            else if (selectedModel == model4)
            {
                selectedPrice = price4;
            }
            else
            {
                MessageBox.Show("Не выбрано авто");
                return;
            }
            PriceTextBlock.Text = "Стоимость: " + selectedPrice.ToString("N0") + "руб";
            ConfiguratorData.SoxraneniePrice = selectedPrice;

        }
        private void DvigatelComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedDvigatel = (DvigatelComboBox.SelectedItem as ComboBoxItem).Content.ToString();
            ConfiguratorData.SoxranenieDvigatel = selectedDvigatel;
            string dvigatel1 = "V6";
            string dvigatel2 = "V8";
            string dvigatel3 = "V12";
            int price1 = 150000;
            int price2 = 300000;
            int price3 = 500000;
            int selectedPriceD;
            if (selectedDvigatel == dvigatel1)
            {
                selectedPriceD = price1;
            }
            else if (selectedDvigatel == dvigatel2)
            {
                selectedPriceD = price2;
            }
            else if ( selectedDvigatel == dvigatel3)
            {
                selectedPriceD = price3;
            }
            else
            {
                MessageBox.Show("Не выбран двигатель");
                    return;
            }
            int totalPrice = ConfiguratorData.SoxraneniePrice + selectedPriceD;
            PriceTextBlock.Text = "Стоимость: " + totalPrice.ToString("N0") + "руб";

           
        }
    }
}
