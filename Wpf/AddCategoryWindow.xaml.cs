using BL;
using DAL;
using System.Windows;

namespace UI_WPF_ServiceHubApp
{
    public partial class AddCategoryWindow : Window
    {
        public AddCategoryWindow()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("נא להזין שם קטגוריה");
                return;
            }

            Category newCat = new Category
            {
                Name = txtCategoryName.Text.Trim()
            };

            new CategoryBL().AddNew(newCat);
            MessageBox.Show("הקטגוריה נוספה בהצלחה!");
            this.Close();
        }
    }
}