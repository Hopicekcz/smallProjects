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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
        }

        
        private void Button(object sender, RoutedEventArgs e)
        {
            int n1 = int.Parse(Number1.Text);
            int n2 = int.Parse(Number2.Text);
            string op = Operator.Text;
            if(op == "+")
            {
                Result.Text = (n1 + n2).ToString();
            } else if(op == "-")
            {
                Result.Text = (n1 - n2).ToString();
            } else if(op == "*")
            {
                Result.Text = (n1 * n2).ToString();
            } else if(op == "/")
            {
                if(n2 == 0)
                {
                    Result.Text = "Nelze dělit nulou";
                }
                else
                {
                    Result.Text = (n1 / n2).ToString();
                }
            }
        }
    }
}
