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

namespace laba_4_270925
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (textBox.Text == "Пример текста")
            {
                textBox.Text = "";
            }
            else
            {
                textBox.Text = "Пример текста";
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            var zd_3 = new Window1();
            zd_3.Show();
            this.Close();
        }
    }
}