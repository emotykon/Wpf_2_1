using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace wpf_lab2_1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public class Dane
        {
            public int number { get; set; }
            public int number2 { get; set; }
            public string text1 { get; set; }
            public Dane(int number,int number2,string t)
            {
                this.number = number;
                this.number2 = number2;
                this.text1 = t;
            }
        }
        public MainWindow()
        {
            InitializeComponent();
            Items = new ObservableCollection<Dane>();
            this.DataContext = this;
            Items.Add(new Dane(5,4,"66sf"));
            Items.Add(new Dane(57,2, "6e6sf"));

        }
        public ObservableCollection<Dane> Items { get; set; }
        private void Open_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Bar_Click(object sender, RoutedEventArgs e)
        {
            double currentPos = myBar.Value;

            // Podanie 'null' jako animacji zatrzymuje system animowania tej właściwości
            myBar.BeginAnimation(ProgressBar.ValueProperty, null);

            // Przypisujemy paskowi wartość, na której skończył
            myBar.Value = currentPos;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DoubleAnimation anim = new DoubleAnimation(0, 100, TimeSpan.FromSeconds(3));
            myBar.BeginAnimation(ProgressBar.ValueProperty, anim);
        }

        private async void DrawSomething_Click(object sender, RoutedEventArgs e)
        {
            await Task.Delay(1000);
            Ellipse circle = new Ellipse();
            circle.Width = Items.ElementAt(0).number;
            circle.Height = 30;
            circle.Fill = Brushes.Green;

            Canvas.SetLeft(circle, 150);
            Canvas.SetTop(circle, 100);

            myCanvas.Children.Add(circle);
        }
    }
}