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

namespace _1._59
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void DrawTree_Click(object sender, RoutedEventArgs e)
        {
            Rectangle trunk = new Rectangle
            {
                Width = 30,
                Height = 100,
                Fill = Brushes.SaddleBrown
            };
            Canvas.SetLeft(trunk, 200);
            Canvas.SetTop(trunk, 200);
            MyCanvas.Children.Add(trunk);

            Polygon crown = new Polygon
            {
                Fill = Brushes.Green,
                Stroke = Brushes.DarkGreen,
                StrokeThickness = 2,
                Points = new PointCollection
                {
                    new Point(215,100),
                    new Point(150,200),
                    new Point(285,200)
                }
            };
            MyCanvas.Children.Add(crown);

            Polygon crown2 = new Polygon
            {
                Fill = Brushes.Green,
                Stroke = Brushes.DarkGreen,
                StrokeThickness = 2,
                Points = new PointCollection
                {
                    new Point(215,140),
                    new Point(160,240),
                    new Point(270,240)
                }
            };
            MyCanvas.Children.Add(crown2);
        }
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            MyCanvas.Children.Clear();
        }
    }
}