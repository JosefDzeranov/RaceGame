namespace Race
{
    public partial class RaceGame : Form
    {
        private const int INITIAL_CAR_SPEED = 2;
        private const int MAX_CAR_SPEED = 21;
        private const int CAR_MOVE_STEP = 9;
        private const int MAX_CAR_RIGHT_POSITION = 500;
        private const int COIN_COLLECTION_COST = 15;
        private const int LANES_COUNT = 5;
        private const int SCORE_DIVIDER = 10;

        private const int COIN_1_MIN_X = 0;
        private const int COIN_1_MAX_X = 120;
        private const int COIN_2_MIN_X = 120;
        private const int COIN_2_MAX_X = 240;
        private const int COIN_3_MIN_X = 240;
        private const int COIN_3_MAX_X = 300;

        private const int MENU_CAR_1_SPEED = 5;
        private const int MENU_CAR_2_SPEED = 3;
        private const int MENU_CAR_3_SPEED = 4;

        private const int OPPONENT_CAR_1_SPEED_BONUS = 4;
        private const int OPPONENT_CAR_2_SPEED_BONUS = 2;
        private const int OPPONENT_CAR_3_SPEED_BONUS = 3;

        private Label[] lanesOne = new Label[LANES_COUNT];
        private Label[] lanesTwo = new Label[LANES_COUNT];
        private Label[] lanesMenuOne = new Label[LANES_COUNT];
        private Label[] lanesMenuTwo = new Label[LANES_COUNT];
        private Random random = new Random();
        private int score = 0;
        private int coins = 0;
        private int carSpeed = INITIAL_CAR_SPEED;

        private List<MovingObject> coinsList = new List<MovingObject>();
        private List<MovingObject> menuCars = new List<MovingObject>();

        public RaceGame()
        {
            InitializeComponent();
            CenterToScreen();
        }

        private void timerRoad_Tick(object sender, EventArgs e)
        {
            labelScore.Text = "Score: " + score / SCORE_DIVIDER;
            MoveLanes();
            MoveCoins();
            CollectCoins();
        }

        private void CollectCoins()
        {
            foreach (var coin in coinsList)
            {
                var (minX, maxX) = ((int, int))coin.Control.Tag;
                CollectCoin(coin, minX, maxX);
            }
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
            foreach (var coin in coinsList)
            {
                coin.Move(Height, Width);
            }
        }

        private void MoveLanes()
        {
            MoveLaneArray(lanesOne);
            MoveLaneArray(lanesTwo);

            if (carSpeed != 0)
            {
                score += lanesOne.Length;
            }
        }

        private void MoveLaneArray(Label[] lanes)
        {
            foreach (var lane in lanes)
            {
                lane.Top += carSpeed;

                if (lane.Top >= Height)
                {
                    lane.Top = -lane.Height;
                }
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
            coinsList.Clear();

            var coin1 = new MovingObject(Coin1, carSpeed, random);
            coin1.Control.Tag = (COIN_1_MIN_X, COIN_1_MAX_X);
            coinsList.Add(coin1);

            var coin2 = new MovingObject(Coin2, carSpeed, random);
            coin2.Control.Tag = (COIN_2_MIN_X, COIN_2_MAX_X);
            coinsList.Add(coin2);

            var coin3 = new MovingObject(Coin3, carSpeed, random);
            coin3.Control.Tag = (COIN_3_MIN_X, COIN_3_MAX_X);
            coinsList.Add(coin3);

            menuCars.Clear();
            menuCars.Add(new MovingObject(CarMenu1, MENU_CAR_1_SPEED, random));
            menuCars.Add(new MovingObject(CarMenu2, MENU_CAR_2_SPEED, random));
            menuCars.Add(new MovingObject(CarMenu3, MENU_CAR_3_SPEED, random));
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
                if (e.KeyCode == Keys.Right && mainCar.Right < MAX_CAR_RIGHT_POSITION)
                {
                    mainCar.Left += CAR_MOVE_STEP;
                }

                if (e.KeyCode == Keys.Left && mainCar.Left > 0)
                {
                    mainCar.Left -= CAR_MOVE_STEP;
                }
            }

            if (e.KeyCode == Keys.Up && carSpeed < MAX_CAR_SPEED)
            {
                carSpeed++;
            }

            if (e.KeyCode == Keys.Down && carSpeed > 0)
            {
                carSpeed--;
            }

            if (e.KeyCode == Keys.Escape)
            {
                PauseGame();
            }
        }

        private void PauseGame()
        {
            timerRoad.Enabled = false;
            timerTowardCars.Enabled = false;
            panelPause.Show();
        }

        private void timerTowardCars_Tick(object sender, EventArgs e)
        {
            MoveCar(towardCar1, carSpeed + OPPONENT_CAR_1_SPEED_BONUS);
            MoveCar(towardCar2, carSpeed + OPPONENT_CAR_2_SPEED_BONUS);
            MoveCar(towardCar3, carSpeed + OPPONENT_CAR_3_SPEED_BONUS);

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
            Control[] opponentCars = { towardCar1, towardCar2, towardCar3 };

            foreach (var car in opponentCars)
            {
                if (mainCar.Bounds.IntersectsWith(car.Bounds))
                {
                    GameOver();
                    return;
                }
            }
        }

        private void GameOver()
        {
            timerRoad.Stop();
            timerTowardCars.Stop();

            ResetMenuSpeed();

            if (coins < COIN_COLLECTION_COST)
            {
                MessageBox.Show("Game Over!", "Приехали!");
                panelPause.Show();
                panelMenu.Show();
            }
            else
            {
                var dr = MessageBox.Show($"Продолжить? (-{COIN_COLLECTION_COST} coins)", "Приехали!",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    Restart();
                }

                else
                {
                    panelPause.Show();
                    panelMenu.Show();
                }
            }
        }

        private void Restart()
        {
            coins -= COIN_COLLECTION_COST;
            labelCoins.Text = "Coins: " + coins;
            carSpeed = INITIAL_CAR_SPEED;
            timerRoad.Start();
            timerTowardCars.Start();
            ResetOpponentCars();
        }

        private void ResetOpponentCars()
        {
            Control[] opponentCars = { towardCar1, towardCar2, towardCar3 };

            foreach (var car in opponentCars)
            {
                car.Top = -car.Height;
                car.Left = random.Next(0, Width - car.Width);
            }
        }

        private void StartGame()
        {
            score = 0;
            coins = 0;
            carSpeed = INITIAL_CAR_SPEED;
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

            foreach (var car in menuCars)
            {
                car.Move(Height, Width);
            }
        }

        private void ResetMenuSpeed()
        {
            carSpeed = INITIAL_CAR_SPEED;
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
            var pathHelp = Path.Combine(Directory.GetCurrentDirectory(), "help.chm");

            if (File.Exists(pathHelp))
            {
                Help.ShowHelp(this, pathHelp, HelpNavigator.TableOfContents);
            }
            else
            {
                MessageBox.Show("Файл справки не найден");
            }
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
