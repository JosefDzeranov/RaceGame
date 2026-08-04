namespace Race
{
	partial class RaceGame
	{
		/// <summary>
		/// Обязательная переменная конструктора.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Освободить все используемые ресурсы.
		/// </summary>
		/// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Код, автоматически созданный конструктором форм Windows

		/// <summary>
		/// Требуемый метод для поддержки конструктора — не изменяйте 
		/// содержимое этого метода с помощью редактора кода.
		/// </summary>
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RaceGame));
			timerRoad = new System.Windows.Forms.Timer(components);
			panelGame = new Panel();
			panelMenu = new Panel();
			buttonHelp = new Button();
			buttonMenuExit = new Button();
			buttonStart = new Button();
			label3 = new Label();
			CarMenu1 = new PictureBox();
			CarMenu3 = new PictureBox();
			CarMenu2 = new PictureBox();
			MenuRightLine5 = new Label();
			MenuRightLine4 = new Label();
			MenuRightLine3 = new Label();
			MenuRightLine2 = new Label();
			MenuRightLine1 = new Label();
			MenuLeftLine5 = new Label();
			MenuLeftLine4 = new Label();
			MenuLeftLine3 = new Label();
			MenuLeftLine2 = new Label();
			MenuLeftLine1 = new Label();
			label12 = new Label();
			panelPause = new Panel();
			buttonExit = new Button();
			buttonResume = new Button();
			pictureFlag = new PictureBox();
			labelPause = new Label();
			labelScore = new Label();
			labelCoins = new Label();
			label = new Label();
			towardCar2 = new PictureBox();
			towardCar1 = new PictureBox();
			towardCar3 = new PictureBox();
			Coin3 = new PictureBox();
			Coin2 = new PictureBox();
			Coin1 = new PictureBox();
			buttonPause = new Button();
			mainCar = new PictureBox();
			GameRightLine5 = new Label();
			GameRightLine4 = new Label();
			GameRightLine3 = new Label();
			GameRightLine2 = new Label();
			GameRightLine1 = new Label();
			GameLeftLine5 = new Label();
			GameLeftLine4 = new Label();
			GameLeftLine3 = new Label();
			GameLeftLine2 = new Label();
			GameLeftLine1 = new Label();
			MiddleLane = new Label();
			timerTowardCars = new System.Windows.Forms.Timer(components);
			timerMenu = new System.Windows.Forms.Timer(components);
			panelGame.SuspendLayout();
			panelMenu.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)CarMenu1).BeginInit();
			((System.ComponentModel.ISupportInitialize)CarMenu3).BeginInit();
			((System.ComponentModel.ISupportInitialize)CarMenu2).BeginInit();
			panelPause.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pictureFlag).BeginInit();
			((System.ComponentModel.ISupportInitialize)towardCar2).BeginInit();
			((System.ComponentModel.ISupportInitialize)towardCar1).BeginInit();
			((System.ComponentModel.ISupportInitialize)towardCar3).BeginInit();
			((System.ComponentModel.ISupportInitialize)Coin3).BeginInit();
			((System.ComponentModel.ISupportInitialize)Coin2).BeginInit();
			((System.ComponentModel.ISupportInitialize)Coin1).BeginInit();
			((System.ComponentModel.ISupportInitialize)mainCar).BeginInit();
			SuspendLayout();
			// 
			// timerRoad
			// 
			timerRoad.Enabled = true;
			timerRoad.Interval = 1;
			timerRoad.Tick += timerRoad_Tick;
			// 
			// panelGame
			// 
			panelGame.BackColor = SystemColors.ControlDarkDark;
			panelGame.Controls.Add(panelPause);
			panelGame.Controls.Add(labelScore);
			panelGame.Controls.Add(labelCoins);
			panelGame.Controls.Add(label);
			panelGame.Controls.Add(towardCar2);
			panelGame.Controls.Add(towardCar1);
			panelGame.Controls.Add(towardCar3);
			panelGame.Controls.Add(Coin3);
			panelGame.Controls.Add(Coin2);
			panelGame.Controls.Add(Coin1);
			panelGame.Controls.Add(buttonPause);
			panelGame.Controls.Add(mainCar);
			panelGame.Controls.Add(GameRightLine5);
			panelGame.Controls.Add(GameRightLine4);
			panelGame.Controls.Add(GameRightLine3);
			panelGame.Controls.Add(GameRightLine2);
			panelGame.Controls.Add(GameRightLine1);
			panelGame.Controls.Add(GameLeftLine5);
			panelGame.Controls.Add(GameLeftLine4);
			panelGame.Controls.Add(GameLeftLine3);
			panelGame.Controls.Add(GameLeftLine2);
			panelGame.Controls.Add(GameLeftLine1);
			panelGame.Controls.Add(MiddleLane);
			panelGame.Location = new Point(0, 0);
			panelGame.Margin = new Padding(4, 5, 4, 5);
			panelGame.Name = "panelGame";
			panelGame.Size = new Size(512, 866);
			panelGame.TabIndex = 0;
			// 
			// panelMenu
			// 
			panelMenu.BackColor = SystemColors.ControlDarkDark;
			panelMenu.Controls.Add(buttonHelp);
			panelMenu.Controls.Add(buttonMenuExit);
			panelMenu.Controls.Add(buttonStart);
			panelMenu.Controls.Add(label3);
			panelMenu.Controls.Add(CarMenu1);
			panelMenu.Controls.Add(CarMenu3);
			panelMenu.Controls.Add(CarMenu2);
			panelMenu.Controls.Add(MenuRightLine5);
			panelMenu.Controls.Add(MenuRightLine4);
			panelMenu.Controls.Add(MenuRightLine3);
			panelMenu.Controls.Add(MenuRightLine2);
			panelMenu.Controls.Add(MenuRightLine1);
			panelMenu.Controls.Add(MenuLeftLine5);
			panelMenu.Controls.Add(MenuLeftLine4);
			panelMenu.Controls.Add(MenuLeftLine3);
			panelMenu.Controls.Add(MenuLeftLine2);
			panelMenu.Controls.Add(MenuLeftLine1);
			panelMenu.Controls.Add(label12);
			panelMenu.Location = new Point(0, 0);
			panelMenu.Margin = new Padding(4, 5, 4, 5);
			panelMenu.Name = "panelMenu";
			panelMenu.Size = new Size(515, 867);
			panelMenu.TabIndex = 57;
			// 
			// buttonHelp
			// 
			buttonHelp.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold, GraphicsUnit.Point);
			buttonHelp.Location = new Point(413, 812);
			buttonHelp.Margin = new Padding(4, 5, 4, 5);
			buttonHelp.Name = "buttonHelp";
			buttonHelp.Size = new Size(93, 49);
			buttonHelp.TabIndex = 82;
			buttonHelp.Text = "Help";
			buttonHelp.UseVisualStyleBackColor = true;
			buttonHelp.Click += buttonHelp_Click;
			// 
			// buttonMenuExit
			// 
			buttonMenuExit.Font = new Font("Microsoft YaHei", 20.25F, FontStyle.Bold, GraphicsUnit.Point);
			buttonMenuExit.Location = new Point(167, 506);
			buttonMenuExit.Margin = new Padding(4, 5, 4, 5);
			buttonMenuExit.Name = "buttonMenuExit";
			buttonMenuExit.Size = new Size(176, 72);
			buttonMenuExit.TabIndex = 67;
			buttonMenuExit.Text = "Exit";
			buttonMenuExit.UseVisualStyleBackColor = true;
			buttonMenuExit.Click += buttonMenuExit_Click;
			// 
			// buttonStart
			// 
			buttonStart.Font = new Font("Microsoft YaHei", 20.25F, FontStyle.Bold, GraphicsUnit.Point);
			buttonStart.Location = new Point(148, 405);
			buttonStart.Margin = new Padding(4, 5, 4, 5);
			buttonStart.Name = "buttonStart";
			buttonStart.Size = new Size(213, 91);
			buttonStart.TabIndex = 65;
			buttonStart.Text = "Start";
			buttonStart.UseVisualStyleBackColor = true;
			buttonStart.Click += buttonStart_Click;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.BackColor = Color.FromArgb(64, 64, 64);
			label3.Font = new Font("Microsoft Tai Le", 105F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
			label3.ForeColor = SystemColors.Control;
			label3.Location = new Point(0, 0);
			label3.Margin = new Padding(4, 0, 4, 0);
			label3.Name = "label3";
			label3.Size = new Size(481, 223);
			label3.TabIndex = 66;
			label3.Text = "Race";
			// 
			// CarMenu1
			// 
			CarMenu1.BackColor = Color.Transparent;
			CarMenu1.Image = (Image)resources.GetObject("CarMenu1.Image");
			CarMenu1.Location = new Point(16, 20);
			CarMenu1.Margin = new Padding(4, 5, 4, 5);
			CarMenu1.Name = "CarMenu1";
			CarMenu1.Size = new Size(67, 169);
			CarMenu1.SizeMode = PictureBoxSizeMode.Zoom;
			CarMenu1.TabIndex = 80;
			CarMenu1.TabStop = false;
			// 
			// CarMenu3
			// 
			CarMenu3.BackColor = Color.Transparent;
			CarMenu3.Image = (Image)resources.GetObject("CarMenu3.Image");
			CarMenu3.Location = new Point(429, 40);
			CarMenu3.Margin = new Padding(4, 5, 4, 5);
			CarMenu3.Name = "CarMenu3";
			CarMenu3.Size = new Size(67, 169);
			CarMenu3.SizeMode = PictureBoxSizeMode.Zoom;
			CarMenu3.TabIndex = 81;
			CarMenu3.TabStop = false;
			// 
			// CarMenu2
			// 
			CarMenu2.BackColor = Color.Transparent;
			CarMenu2.Image = (Image)resources.GetObject("CarMenu2.Image");
			CarMenu2.Location = new Point(172, 5);
			CarMenu2.Margin = new Padding(4, 5, 4, 5);
			CarMenu2.Name = "CarMenu2";
			CarMenu2.Size = new Size(67, 169);
			CarMenu2.SizeMode = PictureBoxSizeMode.Zoom;
			CarMenu2.TabIndex = 79;
			CarMenu2.TabStop = false;
			// 
			// MenuTwoLane5
			// 
			MenuRightLine5.BackColor = Color.White;
			MenuRightLine5.ForeColor = SystemColors.Control;
			MenuRightLine5.Location = new Point(385, 797);
			MenuRightLine5.Margin = new Padding(4, 0, 4, 0);
			MenuRightLine5.Name = "MenuRightLine5";
			MenuRightLine5.Size = new Size(20, 138);
			MenuRightLine5.TabIndex = 78;
			MenuRightLine5.TextAlign = ContentAlignment.TopCenter;
			// 
			// MenuTwoLane4
			// 
			MenuRightLine4.BackColor = Color.White;
			MenuRightLine4.ForeColor = SystemColors.Control;
			MenuRightLine4.Location = new Point(385, 582);
			MenuRightLine4.Margin = new Padding(4, 0, 4, 0);
			MenuRightLine4.Name = "MenuRightLine4";
			MenuRightLine4.Size = new Size(20, 138);
			MenuRightLine4.TabIndex = 77;
			MenuRightLine4.TextAlign = ContentAlignment.TopCenter;
			// 
			// MenuTwoLane3
			// 
			MenuRightLine3.BackColor = Color.White;
			MenuRightLine3.ForeColor = SystemColors.Control;
			MenuRightLine3.Location = new Point(385, 366);
			MenuRightLine3.Margin = new Padding(4, 0, 4, 0);
			MenuRightLine3.Name = "MenuRightLine3";
			MenuRightLine3.Size = new Size(20, 138);
			MenuRightLine3.TabIndex = 76;
			MenuRightLine3.TextAlign = ContentAlignment.TopCenter;
			// 
			// MenuTwoLane2
			// 
			MenuRightLine2.BackColor = Color.White;
			MenuRightLine2.ForeColor = SystemColors.Control;
			MenuRightLine2.Location = new Point(385, 151);
			MenuRightLine2.Margin = new Padding(4, 0, 4, 0);
			MenuRightLine2.Name = "MenuRightLine2";
			MenuRightLine2.Size = new Size(20, 138);
			MenuRightLine2.TabIndex = 75;
			MenuRightLine2.TextAlign = ContentAlignment.TopCenter;
			// 
			// MenuTwoLane1
			// 
			MenuRightLine1.BackColor = Color.White;
			MenuRightLine1.ForeColor = SystemColors.Control;
			MenuRightLine1.Location = new Point(385, -65);
			MenuRightLine1.Margin = new Padding(4, 0, 4, 0);
			MenuRightLine1.Name = "MenuRightLine1";
			MenuRightLine1.Size = new Size(20, 138);
			MenuRightLine1.TabIndex = 74;
			MenuRightLine1.TextAlign = ContentAlignment.TopCenter;
			// 
			// MenuOneLane5
			// 
			MenuLeftLine5.BackColor = Color.White;
			MenuLeftLine5.ForeColor = SystemColors.Control;
			MenuLeftLine5.Location = new Point(119, 797);
			MenuLeftLine5.Margin = new Padding(4, 0, 4, 0);
			MenuLeftLine5.Name = "MenuLeftLine5";
			MenuLeftLine5.Size = new Size(20, 138);
			MenuLeftLine5.TabIndex = 73;
			MenuLeftLine5.TextAlign = ContentAlignment.TopCenter;
			// 
			// MenuOneLane4
			// 
			MenuLeftLine4.BackColor = Color.White;
			MenuLeftLine4.ForeColor = SystemColors.Control;
			MenuLeftLine4.Location = new Point(119, 582);
			MenuLeftLine4.Margin = new Padding(4, 0, 4, 0);
			MenuLeftLine4.Name = "MenuLeftLine4";
			MenuLeftLine4.Size = new Size(20, 138);
			MenuLeftLine4.TabIndex = 72;
			MenuLeftLine4.TextAlign = ContentAlignment.TopCenter;
			// 
			// MenuOneLane3
			// 
			MenuLeftLine3.BackColor = Color.White;
			MenuLeftLine3.ForeColor = SystemColors.Control;
			MenuLeftLine3.Location = new Point(119, 366);
			MenuLeftLine3.Margin = new Padding(4, 0, 4, 0);
			MenuLeftLine3.Name = "MenuLeftLine3";
			MenuLeftLine3.Size = new Size(20, 138);
			MenuLeftLine3.TabIndex = 71;
			MenuLeftLine3.TextAlign = ContentAlignment.TopCenter;
			// 
			// MenuOneLane2
			// 
			MenuLeftLine2.BackColor = Color.White;
			MenuLeftLine2.ForeColor = SystemColors.Control;
			MenuLeftLine2.Location = new Point(119, 151);
			MenuLeftLine2.Margin = new Padding(4, 0, 4, 0);
			MenuLeftLine2.Name = "MenuLeftLine2";
			MenuLeftLine2.Size = new Size(20, 138);
			MenuLeftLine2.TabIndex = 70;
			MenuLeftLine2.TextAlign = ContentAlignment.TopCenter;
			// 
			// MenuOneLane1
			// 
			MenuLeftLine1.BackColor = Color.White;
			MenuLeftLine1.ForeColor = SystemColors.Control;
			MenuLeftLine1.Location = new Point(119, -65);
			MenuLeftLine1.Margin = new Padding(4, 0, 4, 0);
			MenuLeftLine1.Name = "MenuLeftLine1";
			MenuLeftLine1.Size = new Size(20, 138);
			MenuLeftLine1.TabIndex = 69;
			MenuLeftLine1.TextAlign = ContentAlignment.TopCenter;
			// 
			// label12
			// 
			label12.BackColor = Color.White;
			label12.ForeColor = SystemColors.Control;
			label12.Location = new Point(245, -6);
			label12.Margin = new Padding(4, 0, 4, 0);
			label12.Name = "label12";
			label12.Size = new Size(23, 872);
			label12.TabIndex = 68;
			label12.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// panelPause
			// 
			panelPause.BackColor = SystemColors.ControlDarkDark;
			panelPause.Controls.Add(panelMenu);
			panelPause.Controls.Add(buttonExit);
			panelPause.Controls.Add(buttonResume);
			panelPause.Controls.Add(pictureFlag);
			panelPause.Controls.Add(labelPause);
			panelPause.Location = new Point(0, 0);
			panelPause.Margin = new Padding(4, 5, 4, 5);
			panelPause.Name = "panelPause";
			panelPause.Size = new Size(515, 872);
			panelPause.TabIndex = 57;
			// 
			// buttonExit
			// 
			buttonExit.Font = new Font("Microsoft YaHei", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
			buttonExit.Location = new Point(159, 740);
			buttonExit.Margin = new Padding(4, 5, 4, 5);
			buttonExit.Name = "buttonExit";
			buttonExit.Size = new Size(203, 62);
			buttonExit.TabIndex = 53;
			buttonExit.Text = "Exit";
			buttonExit.UseVisualStyleBackColor = true;
			buttonExit.Click += buttonExit_Click;
			// 
			// buttonResume
			// 
			buttonResume.Font = new Font("Microsoft YaHei", 22F, FontStyle.Bold, GraphicsUnit.Point);
			buttonResume.Location = new Point(159, 625);
			buttonResume.Margin = new Padding(4, 5, 4, 5);
			buttonResume.Name = "buttonResume";
			buttonResume.Size = new Size(203, 89);
			buttonResume.TabIndex = 52;
			buttonResume.Text = "Resume";
			buttonResume.UseVisualStyleBackColor = true;
			buttonResume.Click += buttonResume_Click;
			// 
			// pictureFlag
			// 
			pictureFlag.BackColor = SystemColors.ControlDarkDark;
			pictureFlag.Image = (Image)resources.GetObject("pictureFlag.Image");
			pictureFlag.Location = new Point(-3, 166);
			pictureFlag.Margin = new Padding(4, 5, 4, 5);
			pictureFlag.Name = "pictureFlag";
			pictureFlag.Size = new Size(515, 485);
			pictureFlag.SizeMode = PictureBoxSizeMode.Zoom;
			pictureFlag.TabIndex = 55;
			pictureFlag.TabStop = false;
			// 
			// labelPause
			// 
			labelPause.AutoSize = true;
			labelPause.Font = new Font("Microsoft YaHei", 90F, FontStyle.Bold, GraphicsUnit.Point);
			labelPause.Location = new Point(0, 0);
			labelPause.Margin = new Padding(4, 0, 4, 0);
			labelPause.Name = "labelPause";
			labelPause.Size = new Size(528, 199);
			labelPause.TabIndex = 54;
			labelPause.Text = "Pause";
			// 
			// labelScore
			// 
			labelScore.AutoSize = true;
			labelScore.BackColor = Color.Black;
			labelScore.Font = new Font("Microsoft YaHei", 22F, FontStyle.Bold, GraphicsUnit.Point);
			labelScore.ForeColor = SystemColors.ButtonHighlight;
			labelScore.Location = new Point(16, 14);
			labelScore.Margin = new Padding(4, 0, 4, 0);
			labelScore.Name = "labelScore";
			labelScore.Size = new Size(136, 50);
			labelScore.TabIndex = 56;
			labelScore.Text = "Score:";
			// 
			// labelCoins
			// 
			labelCoins.AutoSize = true;
			labelCoins.BackColor = Color.Black;
			labelCoins.Font = new Font("Microsoft YaHei", 22F, FontStyle.Bold, GraphicsUnit.Point);
			labelCoins.ForeColor = SystemColors.ButtonHighlight;
			labelCoins.Location = new Point(276, 14);
			labelCoins.Margin = new Padding(4, 0, 4, 0);
			labelCoins.Name = "labelCoins";
			labelCoins.Size = new Size(135, 50);
			labelCoins.TabIndex = 57;
			labelCoins.Text = "Coins:";
			// 
			// label
			// 
			label.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
			label.BackColor = SystemColors.ActiveCaptionText;
			label.Font = new Font("Microsoft Sans Serif", 100F, FontStyle.Regular, GraphicsUnit.Point);
			label.ForeColor = SystemColors.ControlText;
			label.Location = new Point(-3, 0);
			label.Margin = new Padding(4, 0, 4, 0);
			label.Name = "label";
			label.Size = new Size(515, 91);
			label.TabIndex = 55;
			// 
			// towardCar2
			// 
			towardCar2.BackColor = Color.Transparent;
			towardCar2.Image = (Image)resources.GetObject("towardCar2.Image");
			towardCar2.Location = new Point(16, 35);
			towardCar2.Margin = new Padding(4, 5, 4, 5);
			towardCar2.Name = "towardCar2";
			towardCar2.Size = new Size(67, 169);
			towardCar2.SizeMode = PictureBoxSizeMode.Zoom;
			towardCar2.TabIndex = 49;
			towardCar2.TabStop = false;
			// 
			// towardCar1
			// 
			towardCar1.BackColor = Color.Transparent;
			towardCar1.Image = (Image)resources.GetObject("towardCar1.Image");
			towardCar1.Location = new Point(172, 20);
			towardCar1.Margin = new Padding(4, 5, 4, 5);
			towardCar1.Name = "towardCar1";
			towardCar1.Size = new Size(67, 169);
			towardCar1.SizeMode = PictureBoxSizeMode.Zoom;
			towardCar1.TabIndex = 48;
			towardCar1.TabStop = false;
			// 
			// towardCar3
			// 
			towardCar3.BackColor = Color.Transparent;
			towardCar3.Image = (Image)resources.GetObject("towardCar3.Image");
			towardCar3.Location = new Point(429, 55);
			towardCar3.Margin = new Padding(4, 5, 4, 5);
			towardCar3.Name = "towardCar3";
			towardCar3.Size = new Size(67, 169);
			towardCar3.SizeMode = PictureBoxSizeMode.Zoom;
			towardCar3.TabIndex = 50;
			towardCar3.TabStop = false;
			// 
			// Coin3
			// 
			Coin3.BackColor = Color.Transparent;
			Coin3.Image = (Image)resources.GetObject("Coin3.Image");
			Coin3.Location = new Point(429, 343);
			Coin3.Margin = new Padding(4, 5, 4, 5);
			Coin3.Name = "Coin3";
			Coin3.Size = new Size(45, 49);
			Coin3.SizeMode = PictureBoxSizeMode.Zoom;
			Coin3.TabIndex = 54;
			Coin3.TabStop = false;
			// 
			// Coin2
			// 
			Coin2.BackColor = Color.Transparent;
			Coin2.Image = (Image)resources.GetObject("Coin2.Image");
			Coin2.Location = new Point(295, 240);
			Coin2.Margin = new Padding(4, 5, 4, 5);
			Coin2.Name = "Coin2";
			Coin2.Size = new Size(45, 49);
			Coin2.SizeMode = PictureBoxSizeMode.Zoom;
			Coin2.TabIndex = 53;
			Coin2.TabStop = false;
			// 
			// Coin1
			// 
			Coin1.BackColor = Color.Transparent;
			Coin1.Image = (Image)resources.GetObject("Coin1.Image");
			Coin1.Location = new Point(147, 388);
			Coin1.Margin = new Padding(4, 5, 4, 5);
			Coin1.Name = "Coin1";
			Coin1.Size = new Size(45, 49);
			Coin1.SizeMode = PictureBoxSizeMode.Zoom;
			Coin1.TabIndex = 52;
			Coin1.TabStop = false;
			// 
			// buttonPause
			// 
			buttonPause.Font = new Font("Microsoft YaHei", 12F, FontStyle.Bold, GraphicsUnit.Point);
			buttonPause.Location = new Point(0, 803);
			buttonPause.Margin = new Padding(4, 5, 4, 5);
			buttonPause.Name = "buttonPause";
			buttonPause.Size = new Size(109, 58);
			buttonPause.TabIndex = 1;
			buttonPause.Text = "Pause";
			buttonPause.UseVisualStyleBackColor = true;
			buttonPause.Click += buttonPause_Click;
			// 
			// mainCar
			// 
			mainCar.BackColor = Color.Transparent;
			mainCar.BackgroundImageLayout = ImageLayout.None;
			mainCar.Image = (Image)resources.GetObject("mainCar.Image");
			mainCar.Location = new Point(295, 677);
			mainCar.Margin = new Padding(4, 5, 4, 5);
			mainCar.Name = "mainCar";
			mainCar.Size = new Size(67, 169);
			mainCar.SizeMode = PictureBoxSizeMode.Zoom;
			mainCar.TabIndex = 47;
			mainCar.TabStop = false;
			// 
			// LaneTwo5
			// 
			GameRightLine5.BackColor = Color.White;
			GameRightLine5.ForeColor = SystemColors.Control;
			GameRightLine5.Location = new Point(385, 812);
			GameRightLine5.Margin = new Padding(4, 0, 4, 0);
			GameRightLine5.Name = "GameRightLine5";
			GameRightLine5.Size = new Size(20, 138);
			GameRightLine5.TabIndex = 43;
			GameRightLine5.TextAlign = ContentAlignment.TopCenter;
			// 
			// LaneTwo4
			// 
			GameRightLine4.BackColor = Color.White;
			GameRightLine4.ForeColor = SystemColors.Control;
			GameRightLine4.Location = new Point(385, 596);
			GameRightLine4.Margin = new Padding(4, 0, 4, 0);
			GameRightLine4.Name = "GameRightLine4";
			GameRightLine4.Size = new Size(20, 138);
			GameRightLine4.TabIndex = 42;
			GameRightLine4.TextAlign = ContentAlignment.TopCenter;
			// 
			// LaneTwo3
			// 
			GameRightLine3.BackColor = Color.White;
			GameRightLine3.ForeColor = SystemColors.Control;
			GameRightLine3.Location = new Point(385, 382);
			GameRightLine3.Margin = new Padding(4, 0, 4, 0);
			GameRightLine3.Name = "GameRightLine3";
			GameRightLine3.Size = new Size(20, 138);
			GameRightLine3.TabIndex = 41;
			GameRightLine3.TextAlign = ContentAlignment.TopCenter;
			// 
			// LaneTwo2
			// 
			GameRightLine2.BackColor = Color.White;
			GameRightLine2.ForeColor = SystemColors.Control;
			GameRightLine2.Location = new Point(385, 166);
			GameRightLine2.Margin = new Padding(4, 0, 4, 0);
			GameRightLine2.Name = "GameRightLine2";
			GameRightLine2.Size = new Size(20, 138);
			GameRightLine2.TabIndex = 40;
			GameRightLine2.TextAlign = ContentAlignment.TopCenter;
			// 
			// LaneTwo1
			// 
			GameRightLine1.BackColor = Color.White;
			GameRightLine1.ForeColor = SystemColors.Control;
			GameRightLine1.Location = new Point(385, -49);
			GameRightLine1.Margin = new Padding(4, 0, 4, 0);
			GameRightLine1.Name = "GameRightLine1";
			GameRightLine1.Size = new Size(20, 138);
			GameRightLine1.TabIndex = 39;
			GameRightLine1.TextAlign = ContentAlignment.TopCenter;
			// 
			// LaneOne5
			// 
			GameLeftLine5.BackColor = Color.White;
			GameLeftLine5.ForeColor = SystemColors.Control;
			GameLeftLine5.Location = new Point(119, 812);
			GameLeftLine5.Margin = new Padding(4, 0, 4, 0);
			GameLeftLine5.Name = "GameLeftLine5";
			GameLeftLine5.Size = new Size(20, 138);
			GameLeftLine5.TabIndex = 38;
			GameLeftLine5.TextAlign = ContentAlignment.TopCenter;
			// 
			// LaneOne4
			// 
			GameLeftLine4.BackColor = Color.White;
			GameLeftLine4.ForeColor = SystemColors.Control;
			GameLeftLine4.Location = new Point(119, 597);
			GameLeftLine4.Margin = new Padding(4, 0, 4, 0);
			GameLeftLine4.Name = "GameLeftLine4";
			GameLeftLine4.Size = new Size(20, 138);
			GameLeftLine4.TabIndex = 37;
			GameLeftLine4.TextAlign = ContentAlignment.TopCenter;
			// 
			// LaneOne3
			// 
			GameLeftLine3.BackColor = Color.White;
			GameLeftLine3.ForeColor = SystemColors.Control;
			GameLeftLine3.Location = new Point(119, 382);
			GameLeftLine3.Margin = new Padding(4, 0, 4, 0);
			GameLeftLine3.Name = "GameLeftLine3";
			GameLeftLine3.Size = new Size(20, 138);
			GameLeftLine3.TabIndex = 36;
			GameLeftLine3.TextAlign = ContentAlignment.TopCenter;
			// 
			// LaneOne2
			// 
			GameLeftLine2.BackColor = Color.White;
			GameLeftLine2.ForeColor = SystemColors.Control;
			GameLeftLine2.Location = new Point(119, 166);
			GameLeftLine2.Margin = new Padding(4, 0, 4, 0);
			GameLeftLine2.Name = "GameLeftLine2";
			GameLeftLine2.Size = new Size(20, 138);
			GameLeftLine2.TabIndex = 35;
			GameLeftLine2.TextAlign = ContentAlignment.TopCenter;
			// 
			// LaneOne1
			// 
			GameLeftLine1.BackColor = Color.White;
			GameLeftLine1.ForeColor = SystemColors.Control;
			GameLeftLine1.Location = new Point(119, -49);
			GameLeftLine1.Margin = new Padding(4, 0, 4, 0);
			GameLeftLine1.Name = "GameLeftLine1";
			GameLeftLine1.Size = new Size(20, 138);
			GameLeftLine1.TabIndex = 34;
			GameLeftLine1.TextAlign = ContentAlignment.TopCenter;
			// 
			// MiddleLane
			// 
			MiddleLane.BackColor = Color.White;
			MiddleLane.ForeColor = SystemColors.Control;
			MiddleLane.Location = new Point(245, -6);
			MiddleLane.Margin = new Padding(4, 0, 4, 0);
			MiddleLane.Name = "MiddleLane";
			MiddleLane.Size = new Size(23, 872);
			MiddleLane.TabIndex = 33;
			MiddleLane.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// timerTowardCars
			// 
			timerTowardCars.Enabled = true;
			timerTowardCars.Interval = 1;
			timerTowardCars.Tick += timerTowardCars_Tick;
			// 
			// timerMenu
			// 
			timerMenu.Enabled = true;
			timerMenu.Interval = 1;
			timerMenu.Tick += timerMenu_Tick;
			// 
			// RaceGame
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.ButtonHighlight;
			ClientSize = new Size(512, 865);
			Controls.Add(panelGame);
			FormBorderStyle = FormBorderStyle.FixedToolWindow;
			KeyPreview = true;
			Margin = new Padding(4, 5, 4, 5);
			Name = "RaceGame";
			SizeGripStyle = SizeGripStyle.Hide;
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Race";
			Load += RaceGame_Load;
			KeyDown += RaceGame_KeyDown;
			panelGame.ResumeLayout(false);
			panelGame.PerformLayout();
			panelMenu.ResumeLayout(false);
			panelMenu.PerformLayout();
			((System.ComponentModel.ISupportInitialize)CarMenu1).EndInit();
			((System.ComponentModel.ISupportInitialize)CarMenu3).EndInit();
			((System.ComponentModel.ISupportInitialize)CarMenu2).EndInit();
			panelPause.ResumeLayout(false);
			panelPause.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pictureFlag).EndInit();
			((System.ComponentModel.ISupportInitialize)towardCar2).EndInit();
			((System.ComponentModel.ISupportInitialize)towardCar1).EndInit();
			((System.ComponentModel.ISupportInitialize)towardCar3).EndInit();
			((System.ComponentModel.ISupportInitialize)Coin3).EndInit();
			((System.ComponentModel.ISupportInitialize)Coin2).EndInit();
			((System.ComponentModel.ISupportInitialize)Coin1).EndInit();
			((System.ComponentModel.ISupportInitialize)mainCar).EndInit();
			ResumeLayout(false);
		}

		#endregion
		private System.Windows.Forms.Timer timerRoad;
		private System.Windows.Forms.Panel panelGame;
		private System.Windows.Forms.Label GameRightLine5;
		private System.Windows.Forms.Label GameRightLine4;
		private System.Windows.Forms.Label GameRightLine3;
		private System.Windows.Forms.Label GameRightLine2;
		private System.Windows.Forms.Label GameRightLine1;
		private System.Windows.Forms.Label GameLeftLine5;
		private System.Windows.Forms.Label GameLeftLine4;
		private System.Windows.Forms.Label GameLeftLine3;
		private System.Windows.Forms.Label GameLeftLine2;
		private System.Windows.Forms.Label GameLeftLine1;
		private System.Windows.Forms.Label MiddleLane;
		private System.Windows.Forms.PictureBox towardCar2;
		private System.Windows.Forms.PictureBox towardCar3;
		private System.Windows.Forms.PictureBox towardCar1;
		private System.Windows.Forms.PictureBox mainCar;
		private System.Windows.Forms.Timer timerTowardCars;
		private System.Windows.Forms.Timer timerMenu;
		private System.Windows.Forms.Label labelPause;
		private System.Windows.Forms.Button buttonExit;
		private System.Windows.Forms.Button buttonResume;
		private System.Windows.Forms.Button buttonPause;
		private System.Windows.Forms.PictureBox Coin1;
		private System.Windows.Forms.PictureBox Coin3;
		private System.Windows.Forms.PictureBox Coin2;
		private System.Windows.Forms.Panel panelPause;
		private System.Windows.Forms.PictureBox pictureFlag;
		private System.Windows.Forms.Label labelCoins;
		private System.Windows.Forms.Label labelScore;
		private System.Windows.Forms.Label label;
		private Panel panelMenu;
		private Button buttonHelp;
		private Button buttonMenuExit;
		private Button buttonStart;
		private Label label3;
		private PictureBox CarMenu1;
		private PictureBox CarMenu3;
		private PictureBox CarMenu2;
		private Label MenuRightLine5;
		private Label MenuRightLine4;
		private Label MenuRightLine3;
		private Label MenuRightLine2;
		private Label MenuRightLine1;
		private Label MenuLeftLine5;
		private Label MenuLeftLine4;
		private Label MenuLeftLine3;
		private Label MenuLeftLine2;
		private Label MenuLeftLine1;
		private Label label12;
	}
}