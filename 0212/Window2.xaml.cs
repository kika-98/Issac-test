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
    /// Логика взаимодействия для Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();
        }
        Window3 q4 = new Window3 ();
        
        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (q3v1.IsChecked == true)
            {
                Data.Score++;
                Data.answer = true;
                

                q4.Show();
                this.Hide();

                Data.answer = false;
            }
            if (Data.answer == true)
            {
                Data.Score += -1;
            }

            if (q3v2.IsChecked == true || q3v3.IsChecked == true)
            {
                q4.Show();
                this.Hide();
            }
        }
    }
}
