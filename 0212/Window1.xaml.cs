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
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    /// 

   
        public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        Window2 q3 = new Window2();
        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            
            if(q2v1.IsChecked == true & q2v2.IsChecked == true & q2v3.IsChecked == true)
            {
                Data.answer = true;
                Data.Score++;
                
                q3.Show();
                this.Hide();
                Data.answer = false;


            }
            else
            {
                Data.Score += -1;
                q3.Show();
                this.Hide();
                Data.answer = false;
            }

            if (Data.answer == true)
            {
                Data.Score += -1;
            }
        }
    }
}
