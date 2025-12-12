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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Random random = new Random();
        private DispatcherTimer timer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Создаем снежинки
            for (int i = 0; i < 150; i++)
            {
                CreateSnowflake();
            }

            // Таймер для создания новых снежинок
            timer.Interval = TimeSpan.FromMilliseconds(300);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // Создаем новые снежинки
            if (SnowCanvas.Children.Count < 200)
            {
                CreateSnowflake();
            }
        }

        private void CreateSnowflake()
        {
            // Создаем эллипс для снежинки
            Ellipse snowflake = new Ellipse
            {
                Width = random.Next(2, 6),
                Height = random.Next(2, 6),
                Fill = Brushes.White,
                Opacity = random.Next(5, 10) / 10.0
            };

            // Позиционируем снежинку
            Canvas.SetLeft(snowflake, random.Next(0, (int)SnowCanvas.ActualWidth));
            Canvas.SetTop(snowflake, -10);

            SnowCanvas.Children.Add(snowflake);

            // Анимация падения
            DoubleAnimation fallAnimation = new DoubleAnimation
            {
                To = SnowCanvas.ActualHeight + 10,
                Duration = TimeSpan.FromSeconds(random.Next(3, 10)),
                EasingFunction = new QuadraticEase() { EasingMode = EasingMode.EaseIn }
            };

            DoubleAnimation swayAnimation = new DoubleAnimation
            {
                From = Canvas.GetLeft(snowflake),
                To = Canvas.GetLeft(snowflake) + random.Next(-50, 50),
                Duration = TimeSpan.FromSeconds(random.Next(2, 5)),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            // Запускаем анимации
            snowflake.BeginAnimation(Canvas.TopProperty, fallAnimation);
            snowflake.BeginAnimation(Canvas.LeftProperty, swayAnimation);

            // Удаляем снежинку после падения
            fallAnimation.Completed += (s, e) =>
            {
                SnowCanvas.Children.Remove(snowflake);
            };
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            timer.Stop();
        }
    }
}
