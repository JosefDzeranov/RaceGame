namespace Race
{
    public partial class RaceGame : Form
    {
        private Label[] lanesOne = new Label[5];
        private Label[] lanesTwo = new Label[5];
        private Label[] lanesMenuOne = new Label[5];
        private Label[] lanesMenuTwo = new Label[5];
        private Random random = new Random();
        private int score = 0;
        private int coins = 0;
        private int carSpeed = 2;

        private MovingObject coin1;
        private MovingObject coin2;
        private MovingObject coin3;
        private MovingObject carMenu1;
        private MovingObject carMenu2;
        private MovingObject carMenu3;

        public RaceGame()
        {
            InitializeComponent();
            CenterToScreen();
        }

        private void timerRoad_Tick(object sender, EventArgs e)
        {
            labelScore.Text = "Score: " + score / 10;
            MoveLanes();
            MoveCoins();
            CollectCoins();
        }

        private void CollectCoins()
        {
            CollectCoin(coin1, 0, 120);
            CollectCoin(coin2, 120, 240);
            CollectCoin(coin3, 240, 300);
        }

        private void CollectCoin(MovingObject coin, int minX, int maxX)
        {
            if (mainCar.Bounds.IntersectsWith(coin.Control.Bounds))
            {
                coins++;
                labelCoins.Text = "Coins: " + coins;
                coin.Control.Top = -coin.Control.Height;
                coin.Control.Left = random.Next(minX, maxX);
            }
        }

        private void MoveCoins()
        {
            coin1.Move(Height, Width);
            coin2.Move(Height, Width);
            coin3.Move(Height, Width);
        }

        private void MoveLanes()
        {
            MoveLaneArray(lanesOne);
            MoveLaneArray(lanesTwo);

            if (carSpeed != 0)
                score += lanesOne.Length;
        }

        private void MoveLaneArray(Label[] lanes)
        {
            foreach (var lane in lanes)
            {
                lane.Top += carSpeed;

                if (lane.Top >= Height)
                    lane.Top = -lane.Height;
            }
        }

        private void RaceGame_Load(object sender, EventArgs e)
        {
            InitializeArrays();
            InitializeMovingObjects();
            timerRoad.Stop();
            timerTowardCars.Stop();
            panelMenu.Show();
        }

        private void InitializeMovingObjects()
        {
            coin1 = new MovingObject(Coin1, carSpeed, random);
            coin2 = new MovingObject(Coin2, carSpeed, random);
            coin3 = new MovingObject(Coin3, carSpeed, random);

            carMenu1 = new MovingObject(CarMenu1, 5, random);
            carMenu2 = new MovingObject(CarMenu2, 3, random);
            carMenu3 = new MovingObject(CarMenu3, 4, random);
        }

        private void InitializeArrays()
        {
            lanesOne[0] = LaneOne1;
            lanesOne[1] = LaneOne2;
            lanesOne[2] = LaneOne3;
            lanesOne[3] = LaneOne4;
            lanesOne[4] = LaneOne5;

            lanesTwo[0] = LaneTwo1;
            lanesTwo[1] = LaneTwo2;
            lanesTwo[2] = LaneTwo3;
            lanesTwo[3] = LaneTwo4;
            lanesTwo[4] = LaneTwo5;

            lanesMenuOne[0] = MenuOneLane1;
            lanesMenuOne[1] = MenuOneLane2;
            lanesMenuOne[2] = MenuOneLane3;
            lanesMenuOne[3] = MenuOneLane4;
            lanesMenuOne[4] = MenuOneLane5;

            lanesMenuTwo[0] = MenuTwoLane1;
            lanesMenuTwo[1] = MenuTwoLane2;
            lanesMenuTwo[2] = MenuTwoLane3;
            lanesMenuTwo[3] = MenuTwoLane4;
            lanesMenuTwo[4] = MenuTwoLane5;
        }

        private void RaceGame_KeyDown(object sender, KeyEventArgs e)
        {
            if (carSpeed != 0)
            {
                if (e.KeyCode == Keys.Right && mainCar.Right < 500)
                    mainCar.Left += 9;
                if (e.KeyCode == Keys.Left && mainCar.Left > 0)
                    mainCar.Left -= 9;
            }

            if (e.KeyCode == Keys.Up && carSpeed < 21)
                carSpeed++;
            if (e.KeyCode == Keys.Down && carSpeed > 0)
                carSpeed--;

            if (e.KeyCode == Keys.Escape)
                PauseGame();
        }

        private void PauseGame()
        {
            timerRoad.Enabled = false;
            timerTowardCars.Enabled = false;
            panelPause.Show();
        }

        private void timerTowardCars_Tick(object sender, EventArgs e)
        {
            MoveCar(towardCar1, carSpeed + 4);
            MoveCar(towardCar2, carSpeed + 2);
            MoveCar(towardCar3, carSpeed + 3);

            CheckCollisions();
        }

        private void MoveCar(Control car, int speed)
        {
            car.Top += speed;

            if (car.Top > Height)
            {
                car.Top = -car.Height;
                car.Left = random.Next(0, Width - car.Width);
            }
        }

        private void CheckCollisions()
        {
            if (mainCar.Bounds.IntersectsWith(towardCar1.Bounds) ||
                mainCar.Bounds.IntersectsWith(towardCar2.Bounds) ||
                mainCar.Bounds.IntersectsWith(towardCar3.Bounds))
            {
                GameOver();
            }
        }

        private void GameOver()
        {
            timerRoad.Stop();
            timerTowardCars.Stop();

            if (coins < 15)
            {
                MessageBox.Show("Game Over!", "Приехали!");
                panelPause.Show();
                panelMenu.Show();
            }
            else
            {
                var dr = MessageBox.Show("Продолжить? (-15 coins)", "Приехали!",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                    Restart();
                else
                {
                    panelPause.Show();
                    panelMenu.Show();
                }
            }
        }

        private void Restart()
        {
            coins -= 15;
            labelCoins.Text = "Coins: " + coins;
            carSpeed = 2;
            timerRoad.Start();
            timerTowardCars.Start();
            ResetOpponentCars();
        }

        private void ResetOpponentCars()
        {
            ResetCar(towardCar1);
            ResetCar(towardCar2);
            ResetCar(towardCar3);
        }

        private void ResetCar(Control car)
        {
            car.Top = -car.Height;
            car.Left = random.Next(0, Width - car.Width);
        }

        private void StartGame()
        {
            score = 0;
            coins = 0;
            carSpeed = 2;
            timerRoad.Start();
            timerTowardCars.Start();
            ResetOpponentCars();
            panelPause.Hide();
            panelGame.Show();
            panelMenu.Hide();
        }
        private void timerMenu_Tick(object sender, EventArgs e)
        {
            MoveLaneArray(lanesMenuOne);
            MoveLaneArray(lanesMenuTwo);
            carMenu1.Move(Height, Width);
            carMenu2.Move(Height, Width);
            carMenu3.Move(Height, Width);
        }

        private void buttonPause_Click(object sender, EventArgs e)
        {
            PauseGame();
        }

        private void buttonResume_Click(object sender, EventArgs e)
        {
            timerRoad.Enabled = true;
            timerTowardCars.Enabled = true;
            panelPause.Hide();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            panelMenu.Show();
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, Path.Combine(Directory.GetCurrentDirectory(), "help.chm"), HelpNavigator.TableOfContents);
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            StartGame();
            panelGame.Show();
            panelMenu.Hide();
        }

        private void buttonMenuExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
