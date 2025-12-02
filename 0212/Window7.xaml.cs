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
    /// Логика взаимодействия для Window7.xaml
    /// </summary>
    public partial class Window7 : Window
    {
        public Window7()
        {
            InitializeComponent();
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (q11v3.IsChecked == true)
            {
                Data.Score++;
               
                this.Hide();
                this.Close();
            }
            if (q12v3.IsChecked == true)
            {
                Data.Score++;
                
                this.Hide();
                this.Close();
            }
            if (q13v3.IsChecked == true)
            {
                Data.Score++;
                
                this.Hide();
                this.Close();
            }
            if (q14v2.IsChecked == true)
            {
                Data.Score++;
                
                this.Hide();
                this.Close();

            }
            if (q15v2.IsChecked == true)
            {
                Data.Score++;
                
                this.Hide();
                this.Close();


            }
            else
            {
                
                this.Hide();
                this.Close();




            }
            MessageBox.Show($"Ваши баллы{Data.Score}");
            this.Close();
        }
    }
}
