namespace Race
{
	public partial class RaceGame : Form
	{
		private static readonly Random Random = new ();
		private Label[] _gameLines;
		private Label[] _menuLines;
		private PictureBox[] _towardCars;
		private PictureBox[] _menuCars;
		private PictureBox[] _coins;
		
		public RaceGame()
		{
			InitializeComponent();
		}

		
		int score;
		int coins;
		int carSpeed = GameConstants.InitalCarSpeed;
		private void timerRoad_Tick(object sender, EventArgs e)
		{
			foreach (var line in _gameLines)
			{
				MoveGameObject(line, carSpeed);
				if (carSpeed != 0)
				{
					ChangeScore(1);
				}
			}
			

			foreach (var coin in _coins)
			{
				MoveGameObject(coin, carSpeed);
			}
			coinsCollect();
		}
		void coinsCollect()
		{
			if (mainCar.Bounds.IntersectsWith(Coin1.Bounds))
			{
				ChangeCoins(1);
				Coin1.Top = -Coin1.Height;
				Coin1.Left = Random.Next(0, 120);
			}
			if (mainCar.Bounds.IntersectsWith(Coin2.Bounds))
			{
				ChangeCoins(1);
				Coin2.Top = -Coin2.Height;
				Coin2.Left = Random.Next(120, 240);
			}
			if (mainCar.Bounds.IntersectsWith(Coin3.Bounds))
			{
				ChangeCoins(1);
				Coin3.Top = -Coin3.Height;
				Coin3.Left = Random.Next(240, 300);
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
			if (carSpeed != 0)
			{
				if (e.KeyCode == Keys.Right)
				{
					if (mainCar.Right < 500)
						mainCar.Left += 9;
				}
				if (e.KeyCode == Keys.Left)
				{
					if (mainCar.Left > 0)
						mainCar.Left -= 9;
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
				timerRoad.Enabled = false;
				timerTowardCars.Enabled = false;
				panelPause.Show();
			}
		}

		private void timerTowardCars_Tick(object sender, EventArgs e)
		{
			foreach (var towardCar in _towardCars)
			{
				var index = Array.IndexOf(_towardCars, towardCar);
				MoveGameObject(towardCar, GameConstants.TowardCarSpeeds[index]);
			}

			if (mainCar.Bounds.IntersectsWith(towardCar1.Bounds))
				GameOver();
			if (mainCar.Bounds.IntersectsWith(towardCar2.Bounds))
				GameOver();
			if (mainCar.Bounds.IntersectsWith(towardCar3.Bounds))
				GameOver();
		}
		private void GameOver()
		{
			timerRoad.Stop();
			timerTowardCars.Stop();
			if (coins < GameConstants.RestartCost)
			{
				DialogResult dd = MessageBox.Show("Game Over!", "Приехали!");
				panelPause.Show();
				panelMenu.Show();
			}
			else
			{
				DialogResult dr = MessageBox.Show($"Продолжить? (-{GameConstants.RestartCost} coins)", "Приехали!",
				MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (dr == DialogResult.Yes)
					Restart();
				else if (dr == DialogResult.No)
				{
					panelPause.Show();
					panelMenu.Show();
				}
			}
		}

		private void Restart()
		{
			ChangeCoins(-GameConstants.RestartCost);
			carSpeed = GameConstants.InitalCarSpeed;
			timerRoad.Start();
			timerTowardCars.Start();
			towardCar1.Top = -towardCar1.Height;
			towardCar1.Left = Random.Next(0, Width - towardCar1.Width);
			towardCar2.Top = -towardCar2.Height;
			towardCar2.Left = Random.Next(0, Width - towardCar2.Width);
			towardCar3.Top = -towardCar3.Height;
			towardCar3.Left = Random.Next(0, Width - towardCar3.Width);
		}
		private void StartGame()
		{
			ChangeScore(-score);
			ChangeCoins(-coins);
			carSpeed = GameConstants.InitalCarSpeed;
			timerRoad.Start();
			timerTowardCars.Start();
			towardCar1.Top = -towardCar1.Height;
			towardCar1.Left = Random.Next(0, Width - towardCar1.Width);
			towardCar2.Top = -towardCar2.Height;
			towardCar2.Left = Random.Next(0, Width - towardCar2.Width);
			towardCar3.Top = -towardCar3.Height;
			towardCar3.Left = Random.Next(0, Width - towardCar3.Width);
			panelPause.Hide();
			panelGame.Show();
			panelMenu.Hide();
		}
		private void timerMenu_Tick(object sender, EventArgs e)
		{
			foreach (var menuLine in _menuLines)
			{
				MoveGameObject(menuLine, carSpeed);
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
			Help.ShowHelp(this, @"C:\Users\khha4\Race\help.chm", HelpNavigator.TableOfContents);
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
			score += diff;
			labelScore.Text = $"Score: {score}";
		}

		private void ChangeCoins(int diff)
		{
			coins += diff;
			labelCoins.Text = $"Coins: {coins}";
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
			pictureBox.Top += diffY;
			
			if (pictureBox.Top <= Height) return;
			
			pictureBox.Top = -pictureBox.Height;
			pictureBox.Left = Random.Next(0, Width - pictureBox.Width);
		}
		
	}
}

