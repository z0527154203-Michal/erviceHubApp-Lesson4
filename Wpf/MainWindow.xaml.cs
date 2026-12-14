using BL;
using System.Windows;

namespace UI_WPF_ServiceHubApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            dgAllCategories.ItemsSource = new CategoryBL().GetAll();
        }

        private void BtnOpenAdd_Click(object sender, RoutedEventArgs e)
        {
            AddCategoryWindow addWin = new AddCategoryWindow();
            addWin.ShowDialog();
            dgAllCategories.ItemsSource = new CategoryBL().GetAll();
        }
    }
}