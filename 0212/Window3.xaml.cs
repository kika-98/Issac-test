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
    /// Логика взаимодействия для Window3.xaml
    /// </summary>
    public partial class Window3 : Window
    {
        public Window3()
        {
            InitializeComponent();
        }
        Window4 q8 = new Window4();
        
        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if(q4v3.IsChecked == true )
            {
                Data.Score++;
                
                this.Hide();
                q8.Show();
            }
            if ( q5v1.IsChecked == true )
            {
                Data.Score++;
                
                this.Hide();
                q8.Show();
            }
            if (q6v1.IsChecked == true)
            {
                Data.Score++;
                
                this.Hide();
                q8.Show();
            }
            if (q7v3.IsChecked == true)
            {
                Data.Score++;
                
                this.Hide();
                q8.Show();

            }
            else
            {
                
                this.Hide();
                q8.Show();


               
            }
        }
    }
}
