namespace Race;

public partial class RaceGame : Form
{
    private readonly Label[] _lanesOne = new Label[5];
    private readonly Label[] _lanesTwo = new Label[5];
    private readonly Label[] _lanesMenuOne = new Label[5];
    private readonly Label[] _lanesMenuTwo = new Label[5];
    private readonly Random _random = new Random();

    private int _score;
    private int _coins;
    private int _carSpeed = 2;

    public RaceGame()
    {
        InitializeComponent();
    }

    private void TimerRoad_Tick(object sender, EventArgs e)
    {
        labelScore.Text = $"Score: {_score / 10}";

        MoveLanes(_lanesOne);
        MoveLanes(_lanesTwo);

        if (_carSpeed != 0)
            _score++;

        MoveCoin(Coin1);
        MoveCoin(Coin2);
        MoveCoin(Coin3);

        CollectCoins();
    }

    private void MoveLanes(Label[] lanes)
    {
        foreach (var lane in lanes)
        {
            lane.Top += _carSpeed;
            if (lane.Top >= Height)
            {
                lane.Top = -lane.Height;
            }
        }
    }

    private void MoveCoin(Control coin)
    {
        coin.Top += _carSpeed;
        if (coin.Top > Height)
        {
            coin.Top = -coin.Height;
            coin.Left = _random.Next(0, Width - coin.Width);
        }
    }

    private void CollectCoins()
    {
        var coins = new[] { Coin1, Coin2, Coin3 };
        var coinSections = new[] { (0, 120), (120, 240), (240, 300) };

        for (int i = 0; i < coins.Length; i++)
        {
            if (mainCar.Bounds.IntersectsWith(coins[i].Bounds))
            {
                _coins++;
                labelCoins.Text = $"Coins: {_coins}";
                coins[i].Top = -coins[i].Height;
                coins[i].Left = _random.Next(coinSections[i].Item1, coinSections[i].Item2);
            }
        }
    }

    private void RaceGame_Load(object sender, EventArgs e)
    {
        _lanesOne[0] = LaneOne1;
        _lanesOne[1] = LaneOne2;
        _lanesOne[2] = LaneOne3;
        _lanesOne[3] = LaneOne4;
        _lanesOne[4] = LaneOne5;

        _lanesTwo[0] = LaneTwo1;
        _lanesTwo[1] = LaneTwo2;
        _lanesTwo[2] = LaneTwo3;
        _lanesTwo[3] = LaneTwo4;
        _lanesTwo[4] = LaneTwo5;

        _lanesMenuOne[0] = MenuOneLane1;
        _lanesMenuOne[1] = MenuOneLane2;
        _lanesMenuOne[2] = MenuOneLane3;
        _lanesMenuOne[3] = MenuOneLane4;
        _lanesMenuOne[4] = MenuOneLane5;

        _lanesMenuTwo[0] = MenuTwoLane1;
        _lanesMenuTwo[1] = MenuTwoLane2;
        _lanesMenuTwo[2] = MenuTwoLane3;
        _lanesMenuTwo[3] = MenuTwoLane4;
        _lanesMenuTwo[4] = MenuTwoLane5;

        timerRoad.Stop();
        timerTowardCars.Stop();
        panelMenu.Show();
        panelGame.Hide();
        panelPause.Hide();
    }

    private void RaceGame_KeyDown(object sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Right:
                mainCar.Left += 9;
                if (mainCar.Left >= Width)
                    mainCar.Left = -mainCar.Width;
                break;
            case Keys.Left:
                mainCar.Left -= 9;
                if (mainCar.Right <= 0)
                    mainCar.Left = Width;
                break;
            case Keys.Up when _carSpeed < 21:
                _carSpeed++;
                break;
            case Keys.Down when _carSpeed > 0:
                _carSpeed--;
                break;
            case Keys.Escape:
                timerRoad.Stop();
                timerTowardCars.Stop();
                panelPause.Show();
                break;
        }
    }

    private void TimerTowardCars_Tick(object sender, EventArgs e)
    {
        towardCar1.Top += _carSpeed + 4;
        if (towardCar1.Top > Height)
        {
            towardCar1.Top = -towardCar1.Height;
            towardCar1.Left = _random.Next(0, Width - towardCar1.Width);
        }

        towardCar2.Top += _carSpeed + 2;
        if (towardCar2.Top > Height)
        {
            towardCar2.Top = -towardCar2.Height;
            towardCar2.Left = _random.Next(0, Width - towardCar2.Width);
        }

        towardCar3.Top += _carSpeed + 3;
        if (towardCar3.Top > Height)
        {
            towardCar3.Top = -towardCar3.Height;
            towardCar3.Left = _random.Next(0, Width - towardCar3.Width);
        }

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

        if (_coins < 15)
        {
            MessageBox.Show("Game Over!", "Приехали!");
            panelPause.Show();
            panelMenu.Show();
            panelGame.Hide();
        }
        else
        {
            var result = MessageBox.Show("Продолжить? (-15 coins)", "Приехали!",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                RestartGame();
            else
            {
                panelPause.Show();
                panelMenu.Show();
                panelGame.Hide();
            }
        }
    }

    private void RestartGame()
    {
        _coins -= 15;
        labelCoins.Text = $"Coins: {_coins}";
        _carSpeed = 2;
        timerRoad.Start();
        timerTowardCars.Start();
        towardCar1.Top = -towardCar1.Height;
        towardCar1.Left = _random.Next(0, Width - towardCar1.Width);
        towardCar2.Top = -towardCar2.Height;
        towardCar2.Left = _random.Next(0, Width - towardCar2.Width);
        towardCar3.Top = -towardCar3.Height;
        towardCar3.Left = _random.Next(0, Width - towardCar3.Width);
    }

    private void StartNewGame()
    {
        _score = 0;
        _coins = 0;
        _carSpeed = 2;
        labelScore.Text = "Score: 0";
        labelCoins.Text = "Coins: 0";
        timerRoad.Start();
        timerTowardCars.Start();
        towardCar1.Top = -towardCar1.Height;
        towardCar1.Left = _random.Next(0, Width - towardCar1.Width);
        towardCar2.Top = -towardCar2.Height;
        towardCar2.Left = _random.Next(0, Width - towardCar2.Width);
        towardCar3.Top = -towardCar3.Height;
        towardCar3.Left = _random.Next(0, Width - towardCar3.Width);
        panelPause.Hide();
        panelGame.Show();
        panelMenu.Hide();
    }

    private void TimerMenu_Tick(object sender, EventArgs e)
    {
        foreach (var lane in _lanesMenuOne)
        {
            lane.Top += _carSpeed;
            if (lane.Top >= Height)
            {
                lane.Top = -lane.Height;
            }
        }

        foreach (var lane in _lanesMenuTwo)
        {
            lane.Top += _carSpeed;
            if (lane.Top >= Height)
                lane.Top = -lane.Height;
        }

        CarMenu1.Top += 5;
        if (CarMenu1.Top > Height)
        {
            CarMenu1.Top = -CarMenu1.Height;
            CarMenu1.Left = _random.Next(0, Width - CarMenu1.Width);
        }

        CarMenu2.Top += 3;
        if (CarMenu2.Top > Height)
        {
            CarMenu2.Top = -CarMenu2.Height;
            CarMenu2.Left = _random.Next(0, Width - CarMenu2.Width);
        }

        CarMenu3.Top += 4;
        if (CarMenu3.Top > Height)
        {
            CarMenu3.Top = -CarMenu3.Height;
            CarMenu3.Left = _random.Next(0, Width - CarMenu3.Width);
        }
    }

    private void ButtonPause_Click(object sender, EventArgs e)
    {
        timerRoad.Stop();
        timerTowardCars.Stop();
        panelPause.Show();
    }

    private void ButtonResume_Click(object sender, EventArgs e)
    {
        timerRoad.Start();
        timerTowardCars.Start();
        panelPause.Hide();
    }

    private void ButtonExit_Click(object sender, EventArgs e)
    {
        panelMenu.Show();
        panelPause.Hide();
        panelGame.Hide();
    }

    private void ButtonHelp_Click(object sender, EventArgs e)
    {
        try
        {
            Help.ShowHelp(this, @"help.chm", HelpNavigator.TableOfContents);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Файл справки не найден: {ex.Message}");
        }
    }

    private void ButtonStart_Click(object sender, EventArgs e)
    {
        StartNewGame();
    }

    private void ButtonMenuExit_Click(object sender, EventArgs e)
    {
        Close();
    }
}



