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
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void ModelButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ModelPage());
        }
        private void ColorButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ColorPage());
        }
        private void OpciiButton_Click(object sender, RoutedEventArgs e)
        {

        }
        private void CreditButton_Click(object sender, RoutedEventArgs e)
        {

        }
        private void ZayavkaButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
