namespace FlappyBird;

public class GameForm : Form
{
    private readonly GameEngine _engine = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 20 };
    private readonly GamePanel _panel = new();
    private readonly SceneRenderer _scene = new();
    private readonly Image _birdImage = LoadBirdImage();

    // Görseldeki şeffaf üst ve alt boşluklar çizime dahil edilmez
    private static readonly Rectangle BirdSource = new(0, 148, 1024, 701);

    public GameForm()
    {
        Text = "Flappy Bird";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;

        // MenuStrip klavye odağını almaz; boşluk tuşu her zaman oyuna gider
        var menu = new MenuStrip();
        var newGame = new ToolStripMenuItem("Yeni Oyun (F2)") { ShortcutKeys = Keys.F2 };
        newGame.Click += (_, _) => RestartGame();
        menu.Items.Add(newGame);

        _panel.Location = new Point(0, menu.PreferredSize.Height);
        _panel.Size = new Size(GameEngine.FieldWidth, GameEngine.FieldHeight);
        _panel.Paint += DrawGame;

        MainMenuStrip = menu;
        Controls.Add(_panel);
        Controls.Add(menu);
        ClientSize = new Size(GameEngine.FieldWidth, GameEngine.FieldHeight + menu.PreferredSize.Height);

        KeyDown += OnGameKeyDown;
        _timer.Tick += OnTick;
        _timer.Start();
    }

    private void OnGameKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Up)
        {
            _engine.Flap();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _engine.Update();
        _panel.Invalidate();
    }

    private void RestartGame()
    {
        _engine.Reset();
        _panel.Invalidate();
    }

    private void DrawGame(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        _scene.DrawBackground(g);
        foreach (var pipe in _engine.Pipes)
            _scene.DrawPipe(g, pipe);
        _scene.DrawGround(g);
        DrawBird(g);

        using var bigFont = new Font("Segoe UI", 28, FontStyle.Bold);
        using var smallFont = new Font("Segoe UI", 13, FontStyle.Bold);
        using var center = new StringFormat { Alignment = StringAlignment.Center };
        float middle = GameEngine.FieldWidth / 2f;

        g.DrawString($"Skor: {_engine.State.Score}", smallFont, Brushes.Black, 10, 10);

        if (_engine.State.IsGameOver)
        {
            g.DrawString("GAME OVER", bigFont, Brushes.DarkRed, middle, 200, center);
            g.DrawString($"Skorunuz: {_engine.State.Score}\nYeniden başlatmak için F2",
                smallFont, Brushes.Black, middle, 265, center);
        }
        else if (!_engine.State.IsStarted)
        {
            g.DrawString("Başlamak için Boşluk veya Yukarı Ok",
                smallFont, Brushes.Black, middle, 200, center);
        }
    }

    private void DrawBird(Graphics g)
    {
        // Piksel görselin keskin kalması için
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
        g.DrawImage(_birdImage, Rectangle.Round(_engine.Bird.Bounds), BirdSource, GraphicsUnit.Pixel);
    }

    // Görsel, derleme sırasında uygulamanın içine gömülür
    private static Image LoadBirdImage()
    {
        using Stream stream = typeof(GameForm).Assembly.GetManifestResourceStream("FlappyBird.Assets.bird.png")
            ?? throw new InvalidOperationException("Kuş görseli bulunamadı.");
        using var original = Image.FromStream(stream);
        return new Bitmap(original);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Dispose();
            _birdImage.Dispose();
            _scene.Dispose();
        }
        base.Dispose(disposing);
    }

    // Titremeyi önlemek için çift tamponlu çizim paneli
    private sealed class GamePanel : Panel
    {
        public GamePanel() => DoubleBuffered = true;
    }
}
