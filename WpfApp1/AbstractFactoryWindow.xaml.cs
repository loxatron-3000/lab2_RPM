using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp1
{

    // Абстрактная фабрика
    public abstract class ShapeFactory
    {
        public abstract Shape CreateCircle();
        public abstract Shape CreateSquare();
        public abstract Shape CreateTriangle();

        protected void ApplyStyle(Shape shape, Color color)
        {
            shape.Fill = new SolidColorBrush(color);
            shape.Stroke = Brushes.Black;
            shape.StrokeThickness = 1;
        }

        protected virtual double GetShapeSize() => 60;
    }

    // Красная фабрика
    public class RedFactory : ShapeFactory
    {
        public override Shape CreateCircle()
        {
            var circle = new Ellipse { Width = GetShapeSize(), Height = GetShapeSize() };
            ApplyStyle(circle, Colors.Red);
            return circle;
        }

        public override Shape CreateSquare()
        {
            var square = new Rectangle { Width = GetShapeSize(), Height = GetShapeSize() };
            ApplyStyle(square, Colors.Red);
            return square;
        }

        public override Shape CreateTriangle()
        {
            var triangle = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(GetShapeSize()/2, 0),
                    new Point(GetShapeSize(), GetShapeSize()),
                    new Point(0, GetShapeSize())
                }
            };
            ApplyStyle(triangle, Colors.Red);
            return triangle;
        }
    }

    // Синяя фабрика
    public class BlueFactory : ShapeFactory
    {
        public override Shape CreateCircle()
        {
            var circle = new Ellipse { Width = GetShapeSize(), Height = GetShapeSize() };
            ApplyStyle(circle, Colors.Blue);
            return circle;
        }

        public override Shape CreateSquare()
        {
            var square = new Rectangle { Width = GetShapeSize(), Height = GetShapeSize() };
            ApplyStyle(square, Colors.Blue);
            return square;
        }

        public override Shape CreateTriangle()
        {
            var triangle = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(GetShapeSize()/2, 0),
                    new Point(GetShapeSize(), GetShapeSize()),
                    new Point(0, GetShapeSize())
                }
            };
            ApplyStyle(triangle, Colors.Blue);
            return triangle;
        }
    }

    // Зелёная фабрика
    public class GreenFactory : ShapeFactory
    {
        public override Shape CreateCircle()
        {
            var circle = new Ellipse { Width = GetShapeSize(), Height = GetShapeSize() };
            ApplyStyle(circle, Colors.Green);
            return circle;
        }

        public override Shape CreateSquare()
        {
            var square = new Rectangle { Width = GetShapeSize(), Height = GetShapeSize() };
            ApplyStyle(square, Colors.Green);
            return square;
        }

        public override Shape CreateTriangle()
        {
            var triangle = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(GetShapeSize()/2, 0),
                    new Point(GetShapeSize(), GetShapeSize()),
                    new Point(0, GetShapeSize())
                }
            };
            ApplyStyle(triangle, Colors.Green);
            return triangle;
        }
    }

    public partial class AbstractFactoryWindow : Window
    {
        private ShapeFactory currentFactory;

        public AbstractFactoryWindow()
        {
            InitializeComponent();
            ColorComboBox.SelectedIndex = 0; 
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string colorName = selectedItem.Tag.ToString();
                currentFactory = GetFactory(colorName);
                RedrawShapes();
            }
        }

        private ShapeFactory GetFactory(string colorName)
        {
            return colorName switch
            {
                "Red" => new RedFactory(),
                "Blue" => new BlueFactory(),
                "Green" => new GreenFactory(),
                _ => throw new ArgumentException("Неизвестный цвет")
            };
        }

        private void RedrawShapes()
        {
            DrawingCanvas.Children.Clear();

            Shape[] shapes = new Shape[]
            {
                currentFactory.CreateCircle(),
                currentFactory.CreateSquare(),
                currentFactory.CreateTriangle()
            };

            double x = 20;
            foreach (var shape in shapes)
            {
                Canvas.SetLeft(shape, x);
                Canvas.SetTop(shape, 20);
                DrawingCanvas.Children.Add(shape);
                x += 80;
            }
        }
    }
}