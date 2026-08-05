namespace Race
{
	public partial class RaceGame : Form
	{
		private static readonly Random Random = new();
		private Label[] _gameLines = new Label[1];
		private Label[] _menuLines = new Label[1];
		private PictureBox[] _towardCars = new PictureBox[1];
		private PictureBox[] _menuCars = new PictureBox[1];
		private PictureBox[] _coins = new PictureBox[1];

		private int _score;
		private int _coinsCount;
		private int _carSpeed = GameConstants.InitialCarSpeed;

		public RaceGame()
		{
			InitializeComponent();
		}

		private void timerRoad_Tick(object sender, EventArgs e)
		{
			foreach (var line in _gameLines)
			{
				MoveGameObject(line, _carSpeed);
			}

			foreach (var coin in _coins)
			{
				MoveGameObject(coin, _carSpeed);
			}
			
			if (_carSpeed != GameConstants.MinSpeed)
			{
				ChangeScore(1);
			}

			CollectCoins();
		}

		private void CollectCoins()
		{
			foreach (var coin in _coins.Where(c => IsMainCarIntersectsWith(c.Bounds)))
			{
				ChangeCoins(1);
				coin.Top = -coin.Height;
				var index = Array.IndexOf(_coins, coin);
				var left = index == 0 ? 0 : GameConstants.CoinGenerationBoundsX[index - 1];
				coin.Left = Random.Next(left, GameConstants.CoinGenerationBoundsX[index]);
			}
		}

		private void RaceGame_Load(object sender, EventArgs e)
		{
			_gameLines = new[]
			{
				GameLeftLine1, GameLeftLine2, GameLeftLine3, GameLeftLine4, GameLeftLine5, GameRightLine1,
				GameRightLine2, GameRightLine3, GameRightLine4, GameRightLine5
			};

			_menuLines = new[]
			{
				MenuLeftLine1, MenuLeftLine2, MenuLeftLine3, MenuLeftLine4, MenuLeftLine5, MenuRightLine1,
				MenuRightLine2, MenuRightLine3, MenuRightLine4, MenuRightLine5
			};

			_towardCars = new[] { towardCar1, towardCar2, towardCar3 };
			_menuCars = new[] { CarMenu1, CarMenu2, CarMenu3 };
			_coins = new[] { Coin1, Coin2, Coin3 };


			timerRoad.Stop();
			timerTowardCars.Stop();
			panelMenu.Show();
		}

		private void RaceGame_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.KeyCode)
			{
				case Keys.Right:
					MoveCarRight();
					break;
				case Keys.Left:
					MoveCarLeft();
					break;
				case Keys.Up:
					IncreaseSpeed();
					break;
				case Keys.Down:
					DecreaseSpeed();
					break;
				case Keys.Escape:
					timerRoad.Enabled = false;
					timerTowardCars.Enabled = false;
					panelPause.Show();
					break;
			}
		}

		private void timerTowardCars_Tick(object sender, EventArgs e)
		{
			foreach (var towardCar in _towardCars)
			{
				var index = Array.IndexOf(_towardCars, towardCar);
				MoveGameObject(towardCar, GameConstants.TowardCarSpeeds[index]);
			}

			if (_towardCars.Any(tc => IsMainCarIntersectsWith(tc.Bounds)))
			{
				GameOver();
			}
		}

		private void GameOver()
		{
			timerRoad.Stop();
			timerTowardCars.Stop();

			var message = _coinsCount < GameConstants.RestartCost
				? "Game Over!"
				: $"Продолжить? (-{GameConstants.RestartCost} coins)";
			var buttons = _coinsCount < GameConstants.RestartCost ? MessageBoxButtons.OK : MessageBoxButtons.YesNo;

			if (MessageBox.Show(message, "Приехали!", buttons) != DialogResult.Yes)
			{
				panelPause.Show();
				panelMenu.Show();
				return;
			}

			Restart();
		}

		private void Restart()
		{
			ChangeCoins(-GameConstants.RestartCost);
			ProcessGameStart();
		}

		private void StartGame()
		{
			ChangeScore(-_score);
			ChangeCoins(-_coinsCount);
			ProcessGameStart();
			panelPause.Hide();
			panelGame.Show();
			panelMenu.Hide();
		}

		private void ProcessGameStart()
		{
			_carSpeed = GameConstants.InitialCarSpeed;
			timerRoad.Start();
			timerTowardCars.Start();

			foreach (var towardCar in _towardCars)
			{
				GenerateTowardCar(towardCar);
			}
		}

		private void timerMenu_Tick(object sender, EventArgs e)
		{
			foreach (var menuLine in _menuLines)
			{
				MoveGameObject(menuLine, _carSpeed);
			}

			foreach (var menuCar in _menuCars)
			{
				var index = Array.IndexOf(_menuCars, menuCar);
				MoveGameObject(menuCar, GameConstants.TowardCarSpeeds[index]);
			}
		}

		private void buttonPause_Click(object sender, EventArgs e)
		{

			timerRoad.Enabled = false;
			timerTowardCars.Enabled = false;
			panelPause.Show();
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
			Help.ShowHelp(this, Path.Combine(Application.StartupPath, "help.chm"), HelpNavigator.TableOfContents);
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

		private void ChangeScore(int diff)
		{
			_score += diff;
			labelScore.Text = $"Score: {_score}";
		}

		private void ChangeCoins(int diff)
		{
			_coinsCount += diff;
			labelCoins.Text = $"Coins: {_coinsCount}";
		}

		private void MoveGameObject(Label gameObject, int diffY)
		{
			gameObject.Top += diffY;

			if (gameObject.Top <= Height)
			{
				return;
			}

			gameObject.Top = -gameObject.Height;
		}

		private void MoveGameObject(PictureBox pictureBox, int diffY)
		{
			pictureBox.Top += diffY + _carSpeed;

			if (pictureBox.Top <= Height) return;
			
			GenerateTowardCar(pictureBox);
		}

		private bool IsMainCarIntersectsWith(Rectangle rectangle) => mainCar.Bounds.IntersectsWith(rectangle);

		private void GenerateTowardCar(PictureBox car)
		{
			car.Top = -car.Height;
			car.Left = Random.Next(0, Width - car.Width);
		}

		private void IncreaseSpeed()
		{
			if (_carSpeed == GameConstants.MaxSpeed)
			{
				return;
			}

			_carSpeed++;
		}

		private void DecreaseSpeed()
		{
			if (_carSpeed == GameConstants.MinSpeed)
			{
				return;
			}
			
			_carSpeed--;
		}

		private void MoveCar(int diffX)
		{
			if (_carSpeed == GameConstants.MinSpeed)
			{
				return;
			}
			
			if (diffX < 0)
			{
				mainCar.Left += diffX;
				if (mainCar.Left < 0)
				{
					mainCar.Left = 0;
				}

				return;
			}
			
			mainCar.Left += diffX;
			if (mainCar.Left + mainCar.Width > Width)
			{
				mainCar.Left = Width - mainCar.Width;
			}
		}
		
		private void MoveCarLeft() => MoveCar(-GameConstants.SideStep);
		private void MoveCarRight() => MoveCar(GameConstants.SideStep);
	}
	

}

