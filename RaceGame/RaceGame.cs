
using System.Media;

namespace Race
{
    public partial class RaceGame : Form
    {
        Label[] LanesOne;
        Label[] LanesTwo;
        Label[] LanesMenuOne;
        Label[] LanesMenuTwo;
        Random random = new Random();
        int score = 0;
        int coins = 0;
        int carSpeed = 2;
        int rightBorder;
        int leftBorder = 0;
        User user;
        private SoundPlayer _menuMusic;
        private SoundPlayer _backGroundMusic;
        private SoundPlayer _crushMusic;
        private SoundPlayer _coinMusic;
        public RaceGame()
        {
            InitializeComponent();
        }
        private void RaceGame_Load(object sender, EventArgs e)
        {
            rightBorder = this.ClientSize.Width;

            LanesOne = new Label[5] { LaneOne1, LaneOne2, LaneOne3, LaneOne4, LaneOne5 };
            LanesTwo = new Label[5] { LaneTwo1, LaneTwo2, LaneTwo3, LaneTwo4, LaneTwo5 };
            LanesMenuOne = new Label[5] { MenuOneLane1, MenuOneLane2, MenuOneLane3, MenuOneLane4, MenuOneLane5 };
            LanesMenuTwo = new Label[5] { MenuTwoLane1, MenuTwoLane2, MenuTwoLane3, MenuTwoLane4, MenuTwoLane5 };

            string musicPath = Path.Combine(Application.StartupPath, "Resources", "get-low.wav");
            _menuMusic = new SoundPlayer(musicPath);
            string music2Path = Path.Combine(Application.StartupPath, "Resources", "taxi.wav");
            _backGroundMusic = new SoundPlayer(music2Path);
            string music3Path = Path.Combine(Application.StartupPath, "Resources", "run.wav");
            _crushMusic = new SoundPlayer(music3Path);
            PauseGame();
            panelMenu.Show();
            menuMusicOn();
        }

        private void menuMusicOn()
        {
            _menuMusic.PlayLooping();
        }
        private void backGroundMusicOn()
        {
            _backGroundMusic.PlayLooping();
        }

        private void TimerRoad_Tick(object sender, EventArgs e)
        {
            labelScore.Text = "Score: " + score / 10;
            for (int i = 0; i < LanesOne.Length; ++i)
            {
                LanesOne[i].Top += carSpeed;
                if (LanesOne[i].Top >= Height)
                {
                    LanesOne[i].Top = -LanesOne[i].Height;
                }
                if (carSpeed != 0)
                    score++;
            }
            for (int i = 0; i < LanesTwo.Length; ++i)
            {
                LanesTwo[i].Top += carSpeed;
                if (LanesTwo[i].Top >= Height)
                    LanesTwo[i].Top = -LanesTwo[i].Height;
            }
            UpdatePicture(Coin1, carSpeed, 0);
            UpdatePicture(Coin2, carSpeed, 0);
            UpdatePicture(Coin3, carSpeed, 0);
            CollectCoins();
        }

        private void CollectCoins()
        {
            if (IsIntersect(Coin1))
            {
                coins++;
                labelCoins.Text = "Coins: " + coins;
                ShowRandomly(Coin1, 0, 120);
            }
            if (IsIntersect(Coin2))
            {
                coins++;
                labelCoins.Text = "Coins: " + coins;
                ShowRandomly(Coin2, 120, 240);
            }

            if (IsIntersect(Coin3))
            {
                coins++;
                labelCoins.Text = "Coins: " + coins;
                ShowRandomly(Coin3, 240, 300);
            }
        }

        private bool IsIntersect(PictureBox coin)
        {
            if (mainCar.Bounds.IntersectsWith(coin.Bounds))
            {
                return true;
            }
            return false;
        }

        private void RaceGame_KeyDown(object sender, KeyEventArgs e)
        {
            if (carSpeed != 0)
            {
                if (e.KeyCode == Keys.Right)
                {
                    if (mainCar.Right < rightBorder + mainCar.Size.Width)
                        mainCar.Left += 25;

                    if (mainCar.Right > rightBorder + mainCar.Size.Width / 2)
                        mainCar.Left = leftBorder - mainCar.Size.Width / 2;
                }
                if (e.KeyCode == Keys.Left)
                {
                    if (mainCar.Left > leftBorder - mainCar.Size.Width)
                        mainCar.Left -= 25;

                    if (mainCar.Left < leftBorder - mainCar.Size.Width / 2)
                        mainCar.Left = rightBorder - mainCar.Size.Width / 2;
                }
            }
            if (e.KeyCode == Keys.Up)
            {
                if (carSpeed < 21)
                    carSpeed++;
            }
            if (e.KeyCode == Keys.Down)
            {
                if (carSpeed > 0)
                    carSpeed--;
            }
            if (e.KeyCode == Keys.Escape)
            {
                PauseGame();
                panelPause.Show();
            }
        }

        private void TimerTowardCars_Tick(object sender, EventArgs e)
        {
            UpdatePicture(towardCar1, 4, 0);
            UpdatePicture(towardCar2, 2, 0);
            UpdatePicture(towardCar3, 3, 0);

            if (mainCar.Bounds.IntersectsWith(towardCar1.Bounds))
            {
                _crushMusic.Play();
                GameOver();
            }
            if (mainCar.Bounds.IntersectsWith(towardCar2.Bounds))
            {
                _crushMusic.Play();
                GameOver();
            }
            if (mainCar.Bounds.IntersectsWith(towardCar3.Bounds))
            {
                _crushMusic.Play();
                GameOver();
            }
        }

        private void UpdatePicture(PictureBox picture, int speedOffset, int num)
        {
            if (num == 0)
            {
                picture.Top += carSpeed + speedOffset;
            }
            else
            {
                picture.Top += speedOffset;
            }

            if (picture.Top > Height)
            {
                ShowRandomly(picture, 0, Width - picture.Width);
            }
        }

        private void ShowRandomly(PictureBox picture, int startPoint, int endPoint)
        {
            picture.Top = -picture.Height;
            picture.Left = random.Next(startPoint, endPoint);
        }

        private void GameOver()
        {
            PauseGame();
            if (coins <= 15)
            {
                RecordUser();
                MessageBox.Show("Game Over!", "Приехали!");
                ShowMenu();
            }
            else
            {
                DialogResult continuation = MessageBox.Show("Продолжить? (-15 coins)", "Приехали!",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (continuation == DialogResult.Yes)
                    Restart();
                else if (continuation == DialogResult.No)
                {
                    ShowMenu();
                    RecordUser();
                }
            }
        }

        private void RecordUser()
        {
            user.Score = score;
            user.Coins = coins;
            user.lastTime = DateTime.Now;
            UserResults.SaveUserResult(user);
        }

        private void ShowMenu()
        {
            panelMenu.Show();
            _menuMusic.PlayLooping();
            panelPause.Show();
        }

        private void HideMenu()
        {
            panelMenu.Hide();
            _menuMusic.Stop();
            panelPause.Hide();
        }

        private void Restart()
        {
            coins -= 15;
            labelCoins.Text = "Coins: " + coins;
            InitiateStartCondition();
        }
        private void StartGame()
        {
            score = 0;
            coins = 0;
            InitiateStartCondition();
            HideMenu();
            panelGame.Show();
            backGroundMusicOn();
        }

        private void InitiateStartCondition()
        {
            carSpeed = 2;
            ResumeGame();
            ShowRandomly(towardCar1, 0, Width - towardCar1.Width);
            ShowRandomly(towardCar2, 0, Width - towardCar2.Width);
            ShowRandomly(towardCar3, 0, Width - towardCar3.Width);
        }
        private void TimerMenu_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < LanesMenuOne.Length; ++i)
            {
                UpdateLabel(LanesMenuOne[i]);
            }
            for (int i = 0; i < LanesMenuTwo.Length; ++i)
            {
                UpdateLabel(LanesMenuTwo[i]);
            }
            UpdatePicture(CarMenu1, 5, 1);
            UpdatePicture(CarMenu2, 3, 1);
            UpdatePicture(CarMenu3, 4, 1);
        }

        private void UpdateLabel(Label label)
        {
            label.Top += carSpeed;
            if (label.Top >= Height)
            {
                label.Top = -label.Height;
            }
        }

        private void ButtonPause_Click(object sender, EventArgs e)
        {
            PauseGame();
            panelPause.Show();
        }

        private void ButtonResume_Click(object sender, EventArgs e)
        {
            ResumeGame();
            panelPause.Hide();
        }

        private void ButtonExit_Click(object sender, EventArgs e)
        {
            panelMenu.Show();
        }

        private void PauseGame()
        {
            timerRoad.Enabled = false;
            timerTowardCars.Enabled = false;
        }

        private void ResumeGame()
        {
            timerRoad.Enabled = true;
            timerTowardCars.Enabled = true;
        }

        private void ButtonHelp_Click(object sender, EventArgs e)
        {
            string helpFile = Path.Combine(Application.StartupPath, "help.chm");

            if (File.Exists(helpFile))
            {
                Help.ShowHelp(this, helpFile, HelpNavigator.TableOfContents);
            }
            else
            {
                MessageBox.Show($"Файл справки не найден: {helpFile}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ButtonStart_Click(object sender, EventArgs e)
        {
            if (nameTextBox.Text == string.Empty)
            {
                MessageBox.Show("Сначала введите имя");
            }
            else
            {
                user = new User(nameTextBox.Text);
                StartGame();
            }
        }

        private void ButtonMenuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void resultButton_Click(object sender, EventArgs e)
        {
            var resultWindow = new Records();
            resultWindow.ShowDialog();
        }
    }
}

