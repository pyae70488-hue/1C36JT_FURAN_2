using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private TimeSpan remainingTime = TimeSpan.Zero;
        private MediaPlayer player;
        private bool isRunning = false;
        private bool soundReady = false;

        public MainWindow()
        {
            InitializeComponent();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            player = new MediaPlayer();

            // Check the sound file location
            string soundPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "C:\\Users\\pyae7\\source\\repos\\KichenTimer1\\KichenTimer1\\sound\\emotional-damage-meme.mp3"
            );

            player.MediaOpened += (s, e) =>
            {
                soundReady = true;
            };

            player.MediaFailed += (s, e) =>
            {
                MessageBox.Show(
                    "Cannot load sound: " + e.ErrorException.Message
                );
            };

            if (File.Exists(soundPath))
            {
                player.Open(new Uri(soundPath, UriKind.Absolute));
            }
            else
            {
                MessageBox.Show(
                    "Sound file not found:\n" + soundPath
                );
            }

            UpdateTime();
        }

        private void UpdateTime()
        {
            int minutes = (int)remainingTime.TotalMinutes;
            int seconds = remainingTime.Seconds;

            TimeText.Text = $"{minutes:00}:{seconds:00}";
        }

        private void Minute_Click(object sender, RoutedEventArgs e)
        {
            if (isRunning) return;

            remainingTime = remainingTime.Add(
                TimeSpan.FromMinutes(1)
            );

            UpdateTime();
        }

        private void Second_Click(object sender, RoutedEventArgs e)
        {
            if (isRunning) return;

            remainingTime = remainingTime.Add(
                TimeSpan.FromSeconds(1)
            );

            UpdateTime();
        }

        private void StartStop_Click(object sender, RoutedEventArgs e)
        {
            if (isRunning)
            {
                timer.Stop();
                isRunning = false;
                StartStopButton.Content = "▶ Start";
            }
            else
            {
                if (remainingTime.TotalSeconds <= 0)
                {
                    MessageBox.Show(
                        "Please set the countdown time first."
                    );
                    return;
                }

                isRunning = true;
                StartStopButton.Content = "Ⅱ Pause";
                timer.Start();
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (remainingTime.TotalSeconds > 0)
            {
                remainingTime = remainingTime.Subtract(
                    TimeSpan.FromSeconds(1)
                );

                UpdateTime();
            }

            if (remainingTime.TotalSeconds <= 0)
            {
                timer.Stop();

                remainingTime = TimeSpan.Zero;
                isRunning = false;

                UpdateTime();
                StartStopButton.Content = "▶ Start";

                // Play sound only after it has loaded
                if (soundReady)
                {
                    player.Position = TimeSpan.Zero;
                    player.Play();
                }
                else
                {
                    MessageBox.Show(
                        "The sound is not ready. Check alarm.mp3."
                    );
                }
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
            player.Stop();

            remainingTime = TimeSpan.Zero;
            isRunning = false;

            StartStopButton.Content = "▶ Start";

            UpdateTime();
        }

        protected override void OnClosed(EventArgs e)
        {
            timer.Stop();
            player.Stop();
            player.Close();

            base.OnClosed(e);
        }
    }
}
