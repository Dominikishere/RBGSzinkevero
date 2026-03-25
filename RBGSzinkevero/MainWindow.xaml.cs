using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Input;
using System.Windows.Controls;

namespace RgbMixer
{
    public partial class MainWindow : Window
    {
        Random rnd = new Random();
        bool isDrawing = false;

        public MainWindow()
        {
            InitializeComponent();
            UpdateColor();
        }

        private void ColorChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateColor();
        }

        private void UpdateColor()
        {
            byte r = (byte)RedSlider.Value;
            byte g = (byte)GreenSlider.Value;
            byte b = (byte)BlueSlider.Value;

            Color color = Color.FromRgb(r, g, b);

            PreviewBox.Background = new SolidColorBrush(color);

            RgbText.Text = $"RGB: ({r}, {g}, {b})";
            HexText.Text = $"HEX: #{r:X2}{g:X2}{b:X2}";
        }

        private void RandomColor_Click(object sender, RoutedEventArgs e)
        {
            if (RedLock.IsChecked != true) RedSlider.Value = rnd.Next(256);
            if (GreenLock.IsChecked != true) GreenSlider.Value = rnd.Next(256);
            if (BlueLock.IsChecked != true) BlueSlider.Value = rnd.Next(256);
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            RedSlider.Value = 0;
            GreenSlider.Value = 0;
            BlueSlider.Value = 0;
        }

        private void ClearCanvas_Click(object sender, RoutedEventArgs e)
        {
            DrawCanvas.Children.Clear();
        }

        private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            isDrawing = true;
            Draw(e);
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                Draw(e);
            }
        }

        private void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            isDrawing = false;
        }

        private void Draw(MouseEventArgs e)
        {
            var pos = e.GetPosition(DrawCanvas);

            byte r = (byte)RedSlider.Value;
            byte g = (byte)GreenSlider.Value;
            byte b = (byte)BlueSlider.Value;

            Brush brush = new SolidColorBrush(Color.FromRgb(r, g, b));
            double size = BrushSize.Value;

            Shape shape;

            if (CircleBrush.IsChecked == true)
                shape = new Ellipse();
            else
                shape = new Rectangle();

            shape.Width = size;
            shape.Height = size;
            shape.Fill = brush;

            Canvas.SetLeft(shape, pos.X - size / 2);
            Canvas.SetTop(shape, pos.Y - size / 2);

            DrawCanvas.Children.Add(shape);
        }
    }
}