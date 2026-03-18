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

namespace TranslitApp
{
    /// <summary>
    /// Логика взаимодействия для ChangeAdd.xaml
    /// </summary>
    public partial class ChangeAdd : Window
    {
        public ChangeAdd()
        {
            InitializeComponent();
        }

        private void ConfirmChangeButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)this.Owner).ChangeTable(OriginalSymbol.Text, TranslitSymbol.Text);
            MessageBox.Show("Успешно сохранено!");
            this.Owner.Activate();
            this.Close();
        }
    }
}
