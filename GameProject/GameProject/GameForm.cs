using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameProject
{
    public partial class Form1 : Form
    {
        class Item
        {
            public PictureBox Pic;
            public int VX, VY, Life;
        }

        enum State { Playing, LevelComplete, GameOver, Win }

        Timer timer = new Timer();
        Random rnd = new Random();

        // Images
        Image imgPlayer, imgBullet, imgEnemyBullet, imgExplosion;
        Image[] imgEnemy = new Image[4];

        // PictureBoxes / Labels
        PictureBox player;
        Label lblScore, lblLevel, lblLives, lblMsg;

        List<Item> bullets = new List<Item>();
        List<Item> enemies = new List<Item>();
        List<Item> enemyBullets = new List<Item>();
        List<Item> explosions = new List<Item>();

        bool left, right, space;
        int cooldown, spawnTimer, invincible;
        int score, lives, level;
        State state;

        int[] levelTarget = { 0, 100, 250, 450 };
        int[] spawnDelay = { 0, 45, 33, 24 };

        public Form1()
        {
            InitializeComponent();

            Text = "Space Shooter";
            ClientSize = new Size(600, 700);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            KeyPreview = true;
            BackColor = Color.Black;

            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;

            LoadImages();
            CreateControls();

            timer.Interval = 16;
            timer.Tick += GameLoop;

            NewGame();
            timer.Start();
        }

       
        void LoadImages()
        {
            imgPlayer = LoadFile("player.png") ?? MakePlayer();
            imgBullet = LoadFile("bullet.png") ?? MakeBullet(Color.Yellow);
            imgEnemyBullet = LoadFile("enemybullet.png") ?? MakeBullet(Color.OrangeRed);
            imgExplosion = LoadFile("explosion.png") ?? MakeExplosion();

            Color[] cols = { Color.Black, Color.LimeGreen, Color.Orange, Color.Crimson };
            for (int i = 1; i <= 3; i++)
                imgEnemy[i] = LoadFile("enemy" + i + ".png") ?? LoadFile("enemy.png") ?? MakeEnemy(cols[i]);
        }

        Image LoadFile(string name)
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, name);
                if (File.Exists(path))
                {
                    using (Image tmp = Image.FromFile(path)) return new Bitmap(tmp);
                }
            }
            catch { }
            return null;
        }

        Bitmap MakePlayer()
        {
            Bitmap b = new Bitmap(50, 50);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                PointF[] ship = { new PointF(25, 0), new PointF(50, 50), new PointF(25, 38), new PointF(0, 50) };
                g.FillPolygon(Brushes.DeepSkyBlue, ship);
                g.FillEllipse(Brushes.White, 20, 18, 10, 14);
            }
            return b;
        }

        Bitmap MakeEnemy(Color c)
        {
            Bitmap b = new Bitmap(40, 40);
            using (Graphics g = Graphics.FromImage(b))
            using (Brush br = new SolidBrush(c))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                PointF[] shape = { new PointF(0, 0), new PointF(40, 0), new PointF(20, 40) };
                g.FillPolygon(br, shape);
                g.FillEllipse(Brushes.Black, 15, 8, 10, 10);
            }
            return b;
        }

        Bitmap MakeBullet(Color c)
        {
            Bitmap b = new Bitmap(6, 16);
            using (Graphics g = Graphics.FromImage(b))
            using (Brush br = new SolidBrush(c))
                g.FillRectangle(br, 0, 0, 6, 16);
            return b;
        }

        Bitmap MakeExplosion()
        {
            Bitmap b = new Bitmap(60, 60);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillEllipse(Brushes.OrangeRed, 0, 0, 60, 60);
                g.FillEllipse(Brushes.Orange, 8, 8, 44, 44);
                g.FillEllipse(Brushes.Yellow, 18, 18, 24, 24);
            }
            return b;
        }

       
        PictureBox AddPic(Image img, int w, int h, int x, int y)
        {
            PictureBox pb = new PictureBox();
            pb.Image = img;
            pb.SizeMode = PictureBoxSizeMode.StretchImage;
            pb.BackColor = Color.Transparent;
            pb.Size = new Size(w, h);
            pb.Location = new Point(x, y);
            Controls.Add(pb);
            return pb;
        }

        Label MakeLabel(Color c, int x, int y)
        {
            Label l = new Label();
            l.AutoSize = true;
            l.Font = new Font("Consolas", 14, FontStyle.Bold);
            l.ForeColor = c;
            l.BackColor = Color.Transparent;
            l.Location = new Point(x, y);
            Controls.Add(l);
            return l;
        }

        void CreateControls()
        {
            player = AddPic(imgPlayer, 50, 50, 275, 620);

            lblScore = MakeLabel(Color.White, 10, 8);
            lblLevel = MakeLabel(Color.Yellow, 240, 8);
            lblLives = MakeLabel(Color.Red, 490, 8);

            lblMsg = new Label();
            lblMsg.AutoSize = false;
            lblMsg.Size = new Size(600, 120);
            lblMsg.Location = new Point(0, 250);
            lblMsg.TextAlign = ContentAlignment.MiddleCenter;
            lblMsg.Font = new Font("Consolas", 20, FontStyle.Bold);
            lblMsg.ForeColor = Color.Gold;
            lblMsg.BackColor = Color.Transparent;
            lblMsg.Visible = false;
            Controls.Add(lblMsg);

            lblScore.BringToFront();
            lblLevel.BringToFront();
            lblLives.BringToFront();
            lblMsg.BringToFront();
        }

       
        void ClearList(List<Item> list)
        {
            foreach (var it in list)
            {
                Controls.Remove(it.Pic);
                it.Pic.Dispose();
            }
            list.Clear();
        }

        void RemoveAt(List<Item> list, int i)
        {
            Controls.Remove(list[i].Pic);
            list[i].Pic.Dispose();
            list.RemoveAt(i);
        }

        void NewGame()
        {
            score = 0; lives = 3; level = 1;
            StartLevel();
            state = State.Playing;
            lblMsg.Visible = false;
        }

        void StartLevel()
        {
            ClearList(bullets);
            ClearList(enemies);
            ClearList(enemyBullets);
            ClearList(explosions);
            player.Location = new Point(275, 620);
            spawnTimer = 0; cooldown = 0; invincible = 90;
        }

        void ShowMsg(string text)
        {
            lblMsg.Text = text;
            lblMsg.Visible = true;
            lblMsg.BringToFront();
        }

        void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) left = true;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) right = true;
            if (e.KeyCode == Keys.Space) space = true;

            if (e.KeyCode == Keys.Enter)
            {
                if (state == State.LevelComplete)
                {
                    StartLevel();
                    state = State.Playing;
                    lblMsg.Visible = false;
                }
                else if (state == State.GameOver || state == State.Win) NewGame();
            }
            e.Handled = true;
        }

        void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) left = false;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) right = false;
            if (e.KeyCode == Keys.Space) space = false;
        }

        void Beep(int freq, int ms)
        {
            Task.Run(() => { try { Console.Beep(freq, ms); } catch { } });
        }

        void GameLoop(object sender, EventArgs e)
        {
            if (state == State.Playing) UpdateGame();

            lblScore.Text = "Score: " + score;
            lblLevel.Text = "Level: " + level + "/3";
            lblLives.Text = "Lives: " + lives;
        }

        void UpdateGame()
        {
            if (invincible > 0) invincible--;
            player.Visible = invincible <= 0 || (invincible / 6) % 2 == 0;

            // Player movement
            if (left && player.Left > 0) player.Left -= 7;
            if (right && player.Right < 600) player.Left += 7;

            // Shooting
            if (cooldown > 0) cooldown--;
            if (space && cooldown <= 0)
            {
                var b = new Item();
                b.Pic = AddPic(imgBullet, 6, 16, player.Left + 22, player.Top - 10);
                b.VY = -11;
                bullets.Add(b);
                cooldown = 12;
                Beep(900, 30);
            }

            // Enemy spawn
            spawnTimer++;
            if (spawnTimer >= spawnDelay[level])
            {
                spawnTimer = 0;
                var en = new Item();
                en.Pic = AddPic(imgEnemy[level], 40, 40, rnd.Next(0, 560), -40);
                en.VY = 2 + level;
                if (level == 3) en.VX = rnd.Next(2) == 0 ? -3 : 3;   // level 3 me zigzag
                enemies.Add(en);
            }

            // Move bullets
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].Pic.Top += bullets[i].VY;
                if (bullets[i].Pic.Bottom < 0) RemoveAt(bullets, i);
            }

            // Move enemies (+ level 2/3 me firing)
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                var en = enemies[i];
                en.Pic.Top += en.VY;
                en.Pic.Left += en.VX;
                if (en.Pic.Left < 0 || en.Pic.Right > 600) en.VX = -en.VX;

                if (level >= 2 && rnd.Next(340 - level * 70) == 0)
                {
                    var eb = new Item();
                    eb.Pic = AddPic(imgEnemyBullet, 6, 14, en.Pic.Left + 17, en.Pic.Bottom);
                    eb.VY = 5 + level;
                    enemyBullets.Add(eb);
                }

                if (en.Pic.Top > 720) RemoveAt(enemies, i);
            }

            // Move enemy bullets
            for (int i = enemyBullets.Count - 1; i >= 0; i--)
            {
                enemyBullets[i].Pic.Top += enemyBullets[i].VY;
                if (enemyBullets[i].Pic.Top > 720) RemoveAt(enemyBullets, i);
            }

            // Bullet vs Enemy
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                for (int j = enemies.Count - 1; j >= 0; j--)
                {
                    if (bullets[i].Pic.Bounds.IntersectsWith(enemies[j].Pic.Bounds))
                    {
                        Explode(enemies[j].Pic.Left + 20, enemies[j].Pic.Top + 20);
                        RemoveAt(enemies, j);
                        RemoveAt(bullets, i);
                        score += 10;
                        Beep(300, 60);
                        break;
                    }
                }
            }

            // Enemy / enemy bullet vs Player
            if (invincible <= 0)
            {
                for (int j = enemies.Count - 1; j >= 0; j--)
                {
                    if (enemies[j].Pic.Bounds.IntersectsWith(player.Bounds))
                    {
                        Explode(enemies[j].Pic.Left + 20, enemies[j].Pic.Top + 20);
                        RemoveAt(enemies, j);
                        HitPlayer();
                    }
                }
                for (int k = enemyBullets.Count - 1; k >= 0; k--)
                {
                    if (enemyBullets[k].Pic.Bounds.IntersectsWith(player.Bounds))
                    {
                        RemoveAt(enemyBullets, k);
                        HitPlayer();
                    }
                }
            }

            // Explosions
            for (int i = explosions.Count - 1; i >= 0; i--)
            {
                explosions[i].Life--;
                if (explosions[i].Life <= 0) RemoveAt(explosions, i);
            }

            // Level complete check
            if (state == State.Playing && score >= levelTarget[level])
            {
                if (level == 3)
                {
                    state = State.Win;
                    ShowMsg("YOU WIN!\nScore: " + score + "\nEnter dabayein - dobara khelne ke liye");
                    Beep(1200, 300);
                }
                else
                {
                    level++;
                    state = State.LevelComplete;
                    ShowMsg("LEVEL COMPLETE!\nEnter dabayein - Level " + level + " shuru");
                    Beep(1000, 200);
                }
            }
        }

        void Explode(int cx, int cy)
        {
            var ex = new Item();
            ex.Pic = AddPic(imgExplosion, 60, 60, cx - 30, cy - 30);
            ex.Pic.BringToFront();
            ex.Life = 15;
            explosions.Add(ex);
        }

        void HitPlayer()
        {
            lives--;
            invincible = 90;
            Beep(150, 200);
            if (lives <= 0)
            {
                state = State.GameOver;
                player.Visible = false;
                ShowMsg("GAME OVER\nScore: " + score + "\nEnter dabayein - dobara khelne ke liye");
                Beep(100, 500);
            }
        }
    }
}
