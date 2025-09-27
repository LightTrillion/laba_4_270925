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

namespace laba_4_270925
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            // Сброс стилей всех больших текстовых полей
            LeftLargeTextBox.Style = (Style)Resources["LargeTextBoxStyle"];
            RightLargeTextBox.Style = (Style)Resources["LargeTextBoxStyle"];

            // Сброс стилей всех маленьких текстовых полей
            LeftSmallTextBox1.Style = (Style)Resources["SmallTextBoxStyle"];
            LeftSmallTextBox2.Style = (Style)Resources["SmallTextBoxStyle"];
            RightSmallTextBox1.Style = (Style)Resources["SmallTextBoxStyle"];
            RightSmallTextBox2.Style = (Style)Resources["SmallTextBoxStyle"];

            var textBox = sender as TextBox;
            if (textBox != null)
            {
                // Применение соответствующего стиля в зависимости от типа текстового поля
                if (textBox == LeftLargeTextBox || textBox == RightLargeTextBox)
                {
                    textBox.Style = (Style)Resources["ActiveLargeTextBoxStyle"];
                }
                else
                {
                    // Для маленьких полей можно добавить активный стиль, если нужно
                    textBox.Style = (Style)Resources["SmallTextBoxStyle"];
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var zd_2 = new MainWindow();
            zd_2.Show();
            this.Close();
        }
    }
}
