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
    /// Логика взаимодействия для Window4.xaml
    /// </summary>
    public partial class Window4 : Window
    {
        public Window4()
        {
            InitializeComponent();
        }
        Window5 q9 = new Window5();
        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (q8v1.IsChecked == true & q8v3.IsChecked == true)
            {
                Data.Score++;
                Data.answer = true;
                

                q9.Show();
                this.Hide();
                Data.answer = false;
            }
            else
            {
                Data.Score += -1;
                
                q9.Show();
                this.Hide();
            }
            if (Data.answer == true)
            {
                Data.Score += -1;
            }

            
        }
    }
}
