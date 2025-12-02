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

namespace _0212
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 

    public static class Data
    {
        public static int Score { get; set; } = 0;
        public static bool answer { get; set; }

    }
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        Window1 q2 = new Window1();
        



        //ВОПРОС 1
        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            
            if (q1v1.IsChecked == true ) 
            {
                Data.Score++;
                Data.answer = true;
                
                
                q2.Show();
                this.Hide();
                Data.answer = false;
            }
            if(Data.answer == true)
            {
                Data.Score += -1;
            }

            if (q1v2.IsChecked == true || q1v3.IsChecked == true)
            {
                q2.Show();
                this.Hide();
            }
            //ВОПРОС 1
        }
    }
}