using System;
using System.Windows.Forms;
using System.Drawing;

namespace win94
{
    public partial class Form1 : Form
    {
        Label pl;
        Timer gameTimer = new Timer();
        bool left, right, jumping;
        int velocityY = 0;
        int gravity = 2;
        int jumpStrength = -25;
        Label em;
        Random rnd = new Random();
        bool invulnerable = false;
        Timer respawnDelayTimer = new Timer();
        Timer invulnerabilityTimer = new Timer();
        Timer blinkTimer = new Timer();

        // HUD
        Label vd; // Vidas
        Label sc; // Puntaje
        int vidas = 5;
        int score = 0;

        // Enemigo 2
        Label em2;
        int em2Speed = 2; // Más lento como tortuga
        int em2Dir = 1; // 1 = derecha, -1 = izquierda
        bool em2Quieto = false;
        bool em2Rapido = false;

        // Estrella
        Label star;
        int starVelocityX;
        int starVelocityY;

        // Enemigo 3
        Label em3;
        int em3SpeedX = 2;
        int em3Dir = 1;
        int em3VelocityY = 0;
        int em3SmallJumpCount = 0;
        const int em3SmallJumpsBeforeBigJump = 5;
        const int em3SmallJumpStrength = -12;
        const int em3BigJumpStrength = -22;
        bool em3Quieto = false;
        bool em3Rapido = false;

        // Modo IA
        bool isAiControlled = false;
        string playerName = ""; // Se establece desde el menú de inicio

        // Menu
        Label playerNameLabel;
        TextBox nameInput;
        Button startButton;
        Label namePrompt;

        public Form1()
        {
            InitializeComponent();
            ShowMenu();
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
        }

        private void ShowMenu()
        {
            namePrompt = new Label();
            namePrompt.Text = "Cuál es tu nombre?";
            namePrompt.Font = new Font("Consolas", 16);
            namePrompt.AutoSize = true;
            namePrompt.BackColor = Color.Transparent;
            namePrompt.Location = new Point((this.ClientSize.Width - 250) / 2, 100);
            this.Controls.Add(namePrompt);

            nameInput = new TextBox();
            nameInput.Font = new Font("Consolas", 14);
            nameInput.Size = new Size(200, 30);
            nameInput.Location = new Point((this.ClientSize.Width - nameInput.Width) / 2, 140);
            this.Controls.Add(nameInput);

            startButton = new Button();
            startButton.Text = "Jugar";
            startButton.Font = new Font("Consolas", 14, FontStyle.Bold);
            startButton.Size = new Size(100, 40);
            startButton.Location = new Point((this.ClientSize.Width - startButton.Width) / 2, 190);
            startButton.Click += StartGame;
            this.Controls.Add(startButton);

            namePrompt.Left = (this.ClientSize.Width - namePrompt.Width) / 2;
        }

        private void StartGame(object sender, EventArgs e)
        {
            playerName = nameInput.Text;

            // Ocultar menú
            namePrompt.Visible = false;
            nameInput.Visible = false;
            startButton.Visible = false;

            // Inicializar componentes del juego
            InitPlayer();
            InitHUD();
            InitEm();
            InitEm2();
            InitEm3();
            InitStar();
            InitPlayerNameLabel();

            // Comprobar modo IA
            if (playerName.ToLower() == "bot" || playerName.ToLower() == "ia")
            {
                isAiControlled = true;
                this.Text = "Modo IA Activado";
            }
            else
            {
                this.Text = $"Jugando como: {playerName}";
            }

            // Iniciar el bucle del juego
            gameTimer.Interval = 20;
            gameTimer.Tick += GameTick;
            gameTimer.Start();
        }

        private void RespawnEnemy()
        {
            int maxX = this.ClientSize.Width - em.Width;
            if (maxX < 0) maxX = 0;
            em.Location = new Point(rnd.Next(0, maxX + 1), 0);
        }

        private void InitPlayer()
        {
            pl = new Label();
            pl.BackColor = Color.Red;
            pl.Size = new Size(40, 40);
            pl.Location = new Point(100, this.ClientSize.Height - pl.Height);
            this.Controls.Add(pl);
            pl.BringToFront();

            // Timer para el retraso antes de reaparecer
            respawnDelayTimer.Interval = 1500; // 1.5 segundos de pausa
            respawnDelayTimer.Tick += RespawnPlayer;

            // Timer para el periodo de invulnerabilidad DESPUÉS de reaparecer
            invulnerabilityTimer.Interval = 2000; // 2 segundos de invulnerabilidad
            invulnerabilityTimer.Tick += (s, e) =>
            {
                invulnerabilityTimer.Stop();
                blinkTimer.Stop();
                invulnerable = false;
                pl.Visible = true; // Asegurarse de que el jugador sea visible al final
            };

            // Timer para el efecto de parpadeo
            blinkTimer.Interval = 200;
            blinkTimer.Tick += (s, e) =>
            {
                pl.Visible = !pl.Visible;
            };
        }

        private void RespawnPlayer(object sender, EventArgs e)
        {
            respawnDelayTimer.Stop();

            pl.Location = new Point(100, this.ClientSize.Height - pl.Height);
            Rectangle playerRespawnBounds = new Rectangle(pl.Location, pl.Size);

            // Reaparecer enemigos, asegurándose de que no colisionen con el jugador al instante.
            RespawnEnemy();
            do { RespawnEm2(); } while (em2.Bounds.IntersectsWith(playerRespawnBounds));
            do { RespawnEm3(); } while (em3.Bounds.IntersectsWith(playerRespawnBounds));

            // Hacerlos visibles de nuevo
            em.Visible = true;
            em2.Visible = true;
            em3.Visible = true;

            velocityY = 0;
            jumping = false;

            // Iniciar invulnerabilidad y parpadeo
            invulnerable = true;
            invulnerabilityTimer.Start();
            blinkTimer.Start();

            gameTimer.Start(); // Reanudar el juego
        }

     

        private void InitEm()
        {
            em = new Label();
            em.BackColor = Color.Brown;
            em.Size = new Size(40, 40);
            this.Controls.Add(em);
            em.BringToFront();
            RespawnEnemy();
        }

        private void InitHUD()
        {
            vd = new Label();
            vd.Text = "Vidas: 5";
            vd.Font = new Font("Consolas", 14, FontStyle.Bold);
            vd.ForeColor = Color.Black;
            vd.BackColor = Color.Transparent;
            vd.AutoSize = true;
            vd.Location = new Point(10, 10);
            this.Controls.Add(vd);

            sc = new Label();
            sc.Text = "000000";
            sc.Font = new Font("Consolas", 14, FontStyle.Bold);
            sc.ForeColor = Color.Black;
            sc.BackColor = Color.Transparent;
            sc.AutoSize = true;
            sc.Location = new Point(10, 40);
            this.Controls.Add(sc);
        }

        private void UpdateHUD()
        {
            vd.Text = $"Vidas: {vidas}";
            sc.Text = score.ToString("D6");
        }

        private void InitEm2()
        {
            em2 = new Label();
            em2.BackColor = Color.Green;
            em2.Size = new Size(40, 40);
            RespawnEm2();
            this.Controls.Add(em2);
            em2.BringToFront();
        }

        private void RespawnEm2()
        {
            int x = (this.ClientSize.Width - em2.Width) / 2;
            int y = this.ClientSize.Height - em2.Height;
            em2.Location = new Point(x, y);
            em2Dir = rnd.Next(0, 2) == 0 ? -1 : 1;
            em2Speed = 2; // Más lento como tortuga
            em2Quieto = false;
            em2Rapido = false;
        }

        private void InitEm3()
        {
            em3 = new Label();
            em3.BackColor = Color.Purple;
            em3.Size = new Size(40, 40);
            this.Controls.Add(em3);
            em3.BringToFront();
            RespawnEm3();
        }

        private void RespawnEm3()
        {
            int x = rnd.Next(0, this.ClientSize.Width - em3.Width);
            int y = this.ClientSize.Height - em3.Height;
            em3.Location = new Point(x, y);
            em3Dir = rnd.Next(0, 2) == 0 ? -1 : 1;
            em3VelocityY = 0;
            em3SmallJumpCount = 0;
            em3Quieto = false;
            em3Rapido = false;
            em3SpeedX = 2;
        }


        private void InitStar()
        {
            star = new Label();
            star.Text = "★";
            star.Font = new Font("Segoe UI Symbol", 20);
            star.ForeColor = Color.Gold;
            star.BackColor = Color.Transparent;
            star.Size = new Size(40, 40);
            star.AutoSize = false;
            star.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(star);
            star.BringToFront();
            RespawnStar();
        }

        private void RespawnStar()
        {
            // Start on the ground at a random x position
            star.Location = new Point(rnd.Next(40, this.ClientSize.Width - 40), this.ClientSize.Height - star.Height);
            // Give it an initial upward velocity to jump
            starVelocityY = -25; // A strong jump
            // Give it a random horizontal direction
            starVelocityX = rnd.Next(0, 2) == 0 ? 4 : -4;
        }

        private void InitPlayerNameLabel()
        {
            playerNameLabel = new Label();
            playerNameLabel.Text = string.IsNullOrWhiteSpace(playerName) ? "Player 1" : playerName;
            playerNameLabel.Font = new Font("Consolas", 8, FontStyle.Bold);
            playerNameLabel.ForeColor = Color.White;
            playerNameLabel.BackColor = Color.Black;
            playerNameLabel.AutoSize = true;
            this.Controls.Add(playerNameLabel);
            playerNameLabel.BringToFront();
        }

        private void TakeDamage()
        {
            if (invulnerable) return;

            vidas--;
            UpdateHUD();
            Console.Beep(500, 200);
            Console.Beep(300, 200);
            Console.Beep(200, 200);
            gameTimer.Stop();

            // Ocultar enemigos inmediatamente para que "desaparezcan"
            em.Visible = false;
            em2.Visible = false;
            em3.Visible = false;

            if (vidas <= 0)
            {
                gameTimer.Stop();
                MessageBox.Show("¡Game Over!");
                Application.Exit();
            }
            else
            {
                respawnDelayTimer.Start();
            }
        }

        private void AiControl()
        {
            left = false;
            right = false;

            // --- LÓGICA DE LA IA ---

            // --- 1. ANÁLISIS DE AMENAZAS (SUPERVIVENCIA) ---
            Control closestThreat = null;
            int minDistance = 150; // Radio de alerta

            Control[] allEnemies = { em, em2, em3 };
            foreach (var enemy in allEnemies)
            {
                int distance = Math.Abs(pl.Left - enemy.Left);
                // Considerar solo enemigos en el mismo "carril" o muy cerca
                if (distance < minDistance && Math.Abs(pl.Bottom - enemy.Bottom) < pl.Height)
                {
                    minDistance = distance;
                    closestThreat = enemy;
                }
            }

            // Si hay una amenaza cercana, la prioridad es esquivarla.
            if (closestThreat != null)
            {
                // Si no estamos saltando, un salto es la mejor evasión.
                if (!jumping)
                {
                    velocityY = jumpStrength;
                    jumping = true;
                }
                return; // Decisión de evasión tomada, no hacer más nada.
            }

            // --- 2. ANÁLISIS DE OPORTUNIDADES (PUNTUACIÓN) ---
            // Si no hay amenazas, buscar puntos.
            // Prioridad 1: Pisar al enemigo que cae (em)
            if (em.Bottom < this.ClientSize.Height)
            {
                // Moverse debajo de 'em' para interceptarlo
                if (Math.Abs(pl.Left - em.Left) > 5)
                {
                    if (pl.Left < em.Left) right = true;
                    else left = true;
                }
                return; // Decisión de ataque tomada.
            }

            // Prioridad 2: Ir a por la estrella
            if (Math.Abs(pl.Left - star.Left) > 5)
            {
                if (pl.Left < star.Left) right = true;
                else left = true;
            }
        }

        private void GameTick(object sender, EventArgs e)
        {
            if (isAiControlled) AiControl();

            // Movimiento lateral del jugador
            if (left && pl.Left > 0)
                pl.Left -= 5;
            if (right && pl.Right < this.ClientSize.Width)
                pl.Left += 5;

            if (pl.Left < 0)
                pl.Left = 0;
            if (pl.Right > this.ClientSize.Width)
                pl.Left = this.ClientSize.Width - pl.Width;

            // Actualizar la posición de la etiqueta del nombre del jugador
            if (playerNameLabel != null)
            {
                playerNameLabel.Left = pl.Left + (pl.Width / 2) - (playerNameLabel.Width / 2);
                playerNameLabel.Top = pl.Top - playerNameLabel.Height;
            }

            // Gravedad para el jugador
            if (pl.Bottom < this.ClientSize.Height || velocityY < 0)
            {
                pl.Top += velocityY;
                velocityY += gravity;
            }

            if (pl.Bottom >= this.ClientSize.Height)
            {
                pl.Top = this.ClientSize.Height - pl.Height;
                velocityY = 0;
                jumping = false;
            }

            if (pl.Top < 0)
            {
                pl.Top = 0;
                velocityY = 0;
            }

            // Movimiento del enemigo (caída solo si no está en el suelo)
            if (em.Bottom < this.ClientSize.Height)
            {
                em.Top += 7;
            }
            else
            {
                em.Top = this.ClientSize.Height - em.Height;
            }

            if (em.Left < 0)
                em.Left = 0;
            if (em.Right > this.ClientSize.Width)
                em.Left = this.ClientSize.Width - em.Width;

            // --- EM2 MOVIMIENTO ---
            if (!em2Quieto)
            {
                int speed = em2Rapido ? 5 : em2Speed;
                em2.Left += em2Dir * speed;
            }
            // Siempre en el suelo
            em2.Top = this.ClientSize.Height - em2.Height;

            // Si em2 toca borde izquierdo o derecho, desaparece y reaparece, y suma 200 puntos
            if (em2.Left <= 0 || em2.Right >= this.ClientSize.Width)
            {
                score += 200; // Sumar 200 puntos al morir em2
                UpdateHUD();
                em2Dir = (em2.Left <= 0) ? 1 : -1;
                RespawnEm2();
            }

            // --- EM3 MOVIMIENTO ---
            if (!em3Quieto)
            {
                em3.Top += em3VelocityY;
                em3VelocityY += gravity;
                int speed = em3Rapido ? 4 : em3SpeedX;
                em3.Left += em3Dir * speed;

                if (em3.Bottom >= this.ClientSize.Height)
                {
                    em3.Top = this.ClientSize.Height - em3.Height;
                    em3VelocityY = 0;

                    if (em3SmallJumpCount >= em3SmallJumpsBeforeBigJump)
                    {
                        em3VelocityY = em3BigJumpStrength;
                        em3SmallJumpCount = 0;
                    }
                    else
                    {
                        em3VelocityY = em3SmallJumpStrength;
                        em3SmallJumpCount++;
                    }
                }
            }
            else
            {
                // Si está quieto, asegurarse que esté en el suelo
                if (em3.Bottom < this.ClientSize.Height) em3.Top += gravity * 2;
                if (em3.Bottom >= this.ClientSize.Height) em3.Top = this.ClientSize.Height - em3.Height;
            }

            if (em3.Left <= 0 || em3.Right >= this.ClientSize.Width)
            {
                score += 200; // Igual que em2
                UpdateHUD();
                RespawnEm3();
            }
            // --- MOVIMIENTO DE LA ESTRELLA ---
            star.Left += starVelocityX;
            star.Top += starVelocityY;
            starVelocityY += gravity;

            // Rebote en el suelo
            if (star.Bottom >= this.ClientSize.Height)
            {
                star.Top = this.ClientSize.Height - star.Height;
                starVelocityY = -25; // Saltar de nuevo
            }

            // Rebote en el techo
            if (star.Top < 0)
            {
                star.Top = 0;
                starVelocityY = 1; // Empezar a caer
            }

            // Desaparecer y reaparecer en los bordes izquierdo/derecho
            if (star.Left <= 0 || star.Right >= this.ClientSize.Width)
            {
                RespawnStar();
            }
            // --- COLISIONES ---

            // pl vs em
            if (pl.Bounds.IntersectsWith(em.Bounds))
            {
                bool colisionPorArriba =
                    (pl.Bottom - velocityY <= em.Top + 5) &&
                    (pl.Right > em.Left + 5) &&
                    (pl.Left < em.Right - 5) &&
                    velocityY > 0;

                if (colisionPorArriba)
                {
                    RespawnEnemy();
                    velocityY = jumpStrength / 2;
                    score += 100;
                    UpdateHUD();
                }
                else if (!invulnerable)
                {
                    TakeDamage();
                }
            }

            // pl vs em2
            if (pl.Bounds.IntersectsWith(em2.Bounds))
            {
                bool colisionPorArriba =
                    (pl.Bottom - velocityY <= em2.Top + 5) &&
                    (pl.Right > em2.Left + 5) &&
                    (pl.Left < em2.Right - 5) &&
                    velocityY > 0;

                if (colisionPorArriba)
                {
                    if (!em2Quieto)
                    {
                        em2Quieto = true;
                        em2Rapido = false;
                    }
                    else
                    {
                        // Cambia dirección y velocidad
                        em2Quieto = false;
                        em2Rapido = true;
                        if (pl.Left + pl.Width / 2 < em2.Left + em2.Width / 2)
                            em2Dir = 1; // pl viene de la izquierda, em2 va a la derecha
                        else
                            em2Dir = -1; // pl viene de la derecha, em2 va a la izquierda
                    }
                    velocityY = jumpStrength / 2;
                }
                else if (!invulnerable)
                {
                    TakeDamage();
                }
            }

            // pl vs em3
            if (pl.Bounds.IntersectsWith(em3.Bounds))
            {
                bool colisionPorArriba =
                    (pl.Bottom - velocityY <= em3.Top + 5) &&
                    (pl.Right > em3.Left + 5) &&
                    (pl.Left < em3.Right - 5) &&
                    velocityY > 0;

                if (colisionPorArriba)
                {
                    if (!em3Quieto)
                    {
                        em3Quieto = true;
                        em3Rapido = false;
                    }
                    else
                    {
                        em3Quieto = false;
                        em3Rapido = true;
                        em3SpeedX = 4; // Kicked speed
                        if (pl.Left + pl.Width / 2 < em3.Left + em3.Width / 2) em3Dir = 1;
                        else em3Dir = -1;
                    }
                    velocityY = jumpStrength / 2; // Bounce
                    score += 100;
                    UpdateHUD();
                }
                else if (!invulnerable)
                {
                    TakeDamage();
                }
            }

            // em2 vs em
            if (em2.Bounds.IntersectsWith(em.Bounds))
            {
                // Si em2 golpea a em por la izquierda
                if (em2Dir == 1 && em2.Right >= em.Left && em2.Left < em.Left)
                {
                    RespawnEnemy();
                    em2Dir = -1;
                    em2Rapido = true;
                    score += 100;           // Sumar 100 puntos al puntaje
                    UpdateHUD();
                }
                // Si em2 golpea a em por la derecha
                else if (em2Dir == -1 && em2.Left <= em.Right && em2.Right > em.Right)
                {
                    RespawnEnemy();
                    em2Dir = 1;
                    em2Rapido = true;
                    score += 100;           // Sumar 100 puntos al puntaje
                    UpdateHUD();
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (isAiControlled || !gameTimer.Enabled) return;

            if (e.KeyCode == Keys.Left)
                left = true;
            if (e.KeyCode == Keys.Right)
                right = true;
            if (e.KeyCode == Keys.Space && !jumping)
            {
                velocityY = jumpStrength;
                jumping = true;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (isAiControlled || !gameTimer.Enabled) return;

            if (e.KeyCode == Keys.Left)
                left = false;
            if (e.KeyCode == Keys.Right)
                right = false;
        }
    }
}