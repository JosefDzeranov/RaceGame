using System.Runtime.InteropServices;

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

            PauseGame();
            panelMenu.Show();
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
            UpdatePicture(Coin1, carSpeed);
            UpdatePicture(Coin2, carSpeed);
            UpdatePicture(Coin3, carSpeed);
            CoinsCollect();
        }

        private void CoinsCollect()
        {
            if (mainCar.Bounds.IntersectsWith(Coin1.Bounds))
            {
                coins++;
                labelCoins.Text = "Coins: " + coins;
                ShowRandomly(Coin1, 0, 120);
            }
            if (mainCar.Bounds.IntersectsWith(Coin2.Bounds))
            {
                coins++;
                labelCoins.Text = "Coins: " + coins;
                ShowRandomly(Coin2, 120, 240);
            }
            if (mainCar.Bounds.IntersectsWith(Coin3.Bounds))
            {
                coins++;
                labelCoins.Text = "Coins: " + coins;
                ShowRandomly(Coin3, 240, 300);
            }
        }

        private void RaceGame_KeyDown(object sender, KeyEventArgs e)
        {
            if (carSpeed != 0)
            {
                if (e.KeyCode == Keys.Right)
                {
                    if (mainCar.Right < rightBorder)
                        mainCar.Left += 20;
                }
                if (e.KeyCode == Keys.Left)
                {
                    if (mainCar.Left > leftBorder)
                        mainCar.Left -= 20;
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
            UpdatePicture(towardCar1, 4);
            UpdatePicture(towardCar2, 2);
            UpdatePicture(towardCar3, 3);

            if (mainCar.Bounds.IntersectsWith(towardCar1.Bounds))
                GameOver();
            if (mainCar.Bounds.IntersectsWith(towardCar2.Bounds))
                GameOver();
            if (mainCar.Bounds.IntersectsWith(towardCar3.Bounds))
                GameOver();
        }

        private void UpdatePicture(PictureBox picture, int speedOffset)
        {
            picture.Top += carSpeed + speedOffset;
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
                MessageBox.Show("Game Over!", "Приехали!");
                ToggleMenu();
            }
            else
            {
                DialogResult continuation = MessageBox.Show("Продолжить? (-15 coins)", "Приехали!",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (continuation == DialogResult.Yes)
                    Restart();
                else if (continuation == DialogResult.No)
                {
                    ToggleMenu();
                }
            }
        }

        private void ToggleMenu()
        {
            if (panelMenu.Visible)
            {
                panelPause.Hide();
                panelMenu.Hide();
                return;
            }
            panelPause.Show();
            panelMenu.Show();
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
            ToggleMenu();
            panelGame.Show();
        }

        private void InitiateStartCondition()
        {
            carSpeed = 2;
            ResumeGame();
            ShowRandomly(towardCar1, 0, Width - towardCar1.Width);
            ShowRandomly(towardCar2, 0, Width - towardCar1.Width);
            ShowRandomly(towardCar3, 0, Width - towardCar1.Width);
        }
        private void TimerMenu_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < LanesMenuOne.Length; ++i)
            {
                LanesMenuOne[i].Top += carSpeed;
                if (LanesMenuOne[i].Top >= Height)
                {
                    LanesMenuOne[i].Top = -LanesMenuOne[i].Height;
                }
            }
            for (int i = 0; i < LanesMenuTwo.Length; ++i)
            {
                LanesMenuTwo[i].Top += carSpeed;
                if (LanesMenuTwo[i].Top >= Height)
                    LanesMenuTwo[i].Top = -LanesMenuTwo[i].Height;
            }
            CarMenu1.Top += 5;
            if (CarMenu1.Top > Height)
            {
                ShowRandomly(CarMenu1, 0, CarMenu1.Width);
                CarMenu1.Top = -CarMenu1.Height;
                CarMenu1.Left = random.Next(0, Width - CarMenu1.Width);
            }
            CarMenu2.Top += 3;
            if (CarMenu2.Top > Height)
            {
                CarMenu2.Top = -CarMenu2.Height;
                CarMenu2.Left = random.Next(0, Width - CarMenu2.Width);
            }
            CarMenu3.Top += 4;
            if (CarMenu3.Top > Height)
            {
                CarMenu3.Top = -CarMenu3.Height;
                CarMenu3.Left = random.Next(0, Width - CarMenu3.Width);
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
            StartGame();
            panelGame.Show();
            panelMenu.Hide();
        }

        private void ButtonMenuExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

