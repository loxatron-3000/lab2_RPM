using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp1{ 
    // Базовый создатель
    public abstract class ShapeCreator
    {
        public abstract Shape CreateShape(Color color);
    }

    // Создатель круга
    public class CircleCreator : ShapeCreator
    {
        public override Shape CreateShape(Color color)
        {
            return new Ellipse
            {
                Width = 60,
                Height = 60,
                Fill = new SolidColorBrush(color),
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
        }
    }

    // Создатель квадрата
    public class SquareCreator : ShapeCreator
    {
        public override Shape CreateShape(Color color)
        {
            return new Rectangle
            {
                Width = 60,
                Height = 60,
                Fill = new SolidColorBrush(color),
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
        }
    }

    // Создатель треугольника
    public class TriangleCreator : ShapeCreator
    {
        public override Shape CreateShape(Color color)
        {
            Polygon triangle = new Polygon
            {
                Fill = new SolidColorBrush(color),
                Stroke = Brushes.Black,
                StrokeThickness = 1,
                Points = new PointCollection { new Point(30, 0), new Point(60, 60), new Point(0, 60) }
            };
            return triangle;
        }
    }

    public partial class MainWindow : Window
    {
        private readonly ShapeCreator[] creators = new ShapeCreator[]
        {
            new CircleCreator(),
            new SquareCreator(),
            new TriangleCreator()
        };

        public MainWindow()
        {
            InitializeComponent();
            ColorComboBox.SelectedIndex = 0; 
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string colorName = selectedItem.Tag.ToString();
                Color color = (Color)ColorConverter.ConvertFromString(colorName);
                RedrawShapes(color);
            }
        }

        private void RedrawShapes(Color color)
        {
            DrawingCanvas.Children.Clear();

            double x = 20;
            foreach (var creator in creators)
            {
                Shape shape = creator.CreateShape(color);
                Canvas.SetLeft(shape, x);
                Canvas.SetTop(shape, 20);
                DrawingCanvas.Children.Add(shape);
                x += 80; 
            }
        }
    
            private void OpenAbstractFactoryButton_Click(object sender, RoutedEventArgs e)
        {
            AbstractFactoryWindow abstractFactoryWindow = new AbstractFactoryWindow();
            abstractFactoryWindow.Show();
        }
    }
}
