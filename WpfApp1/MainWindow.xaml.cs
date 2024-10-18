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

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            PDF_List.PDF_Path = @"C:\Program Files (x86)\COPA-DATA\zenon 8.20\HELP\ENGLISH\";
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            textBox.Text = PDF_List.PDF_Selected;
        }
    }
}
