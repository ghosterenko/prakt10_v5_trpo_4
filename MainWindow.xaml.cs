using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using prakt10_v5.Models;

namespace prakt10_v5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Files> files { get; set; } = new ObservableCollection<Files>();
        Files file = new("da", 1000, DateTime.Now);
        Files file2 = new("da", 2000, DateTime.Now);
        public MainWindow()
        {
            InitializeComponent();
            files.Add(file);
            files.Add(file2);
            FilesList.ItemsSource = files;
        }
    }
}