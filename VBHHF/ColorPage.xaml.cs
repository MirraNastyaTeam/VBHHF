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
    /// Логика взаимодействия для ColorPage.xaml
    /// </summary>
    public partial class ColorPage : Page
    {
        public ColorPage()
        {
            InitializeComponent();
        }
        private void Color_Cheked(object sender, RoutedEventArgs e)
        {
            RadioButton selectedColor = sender as RadioButton;
            ConfiguratorData.SoxranenieColor = selectedColor.Content.ToString();
        }

    }
}
