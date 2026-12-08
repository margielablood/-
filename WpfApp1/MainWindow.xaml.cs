using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DynamicElements
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonPanel_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;

            if (e.OriginalSource != ButtonPanel)
                return;

            Point position = e.GetPosition(ButtonPanel);

            Button button = new Button();

            button.Width = 110;
            button.Height = 35;
            button.Content = "Кнопка";

            Canvas.SetLeft(button, position.X);
            Canvas.SetTop(button, position.Y);

            ButtonPanel.Children.Add(button);
        }

        private void MainCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource != MainCanvas)
                return;

            Point position = e.GetPosition(MainCanvas);

            TextBox textBox = new TextBox();

            textBox.Width = 150;
            textBox.Height = 30;

            Canvas.SetLeft(textBox, position.X);
            Canvas.SetTop(textBox, position.Y);

            MainCanvas.Children.Add(textBox);
        }
    }
}
