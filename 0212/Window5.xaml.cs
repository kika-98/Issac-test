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
    /// Логика взаимодействия для Window5.xaml
    /// </summary>
    public partial class Window5 : Window
    {
        public Window5()
        {
            InitializeComponent();
        }
        Window6 q10 = new Window6();
        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (q9v1.IsChecked == true )
            {
                Data.Score++;
                Data.answer = true;
                

                q10.Show();
                this.Hide();
                Data.answer = false;
            }
            if (Data.answer == true)
            {
                Data.Score += -1;
            }

            if (q9v2.IsChecked == true ||  q9v3.IsChecked == true)
            {
                q10.Show();
                this.Hide();
            }
        }
    }
}
