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

namespace _0212
{
    /// <summary>
    /// Логика взаимодействия для Window6.xaml
    /// </summary>
    public partial class Window6 : Window
    {
        public Window6()
        {
            InitializeComponent();
        }
        Window7 q11 = new Window7();
        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (q10v1.IsChecked == true)
            {
                Data.Score++;
                Data.answer = true;
                

                q11.Show();
                this.Hide();
                Data.answer = false;
            }
            if (Data.answer == true)
            {
                Data.Score += -1;
            }

            if (q10v2.IsChecked == true || q10v3.IsChecked == true)
            {
                q11.Show();
                this.Hide();
            }
        }
    }
}
