namespace FlappyBird;

// Arka planı, sütunları ve zemini piksel sanatı tarzında çizer
public sealed class SceneRenderer : IDisposable
{
    private const int Pixel = 4; // bir "büyük pikselin" kenar uzunluğu
    private const int CapHeight = 16;

    private readonly Bitmap _background;
    private readonly SolidBrush _dark = new(Color.FromArgb(38, 82, 42));
    private readonly SolidBrush _body = new(Color.FromArgb(104, 168, 58));
    private readonly SolidBrush _light = new(Color.FromArgb(170, 214, 92));
    private readonly SolidBrush _shade = new(Color.FromArgb(72, 130, 48));

    // Arka plan bir kez çizilir, sonraki karelerde hazır resim kullanılır
    public SceneRenderer() => _background = CreateBackground();

    public void DrawBackground(Graphics g) =>
        g.DrawImageUnscaled(_background, 0, 0);

    public void DrawPipe(Graphics g, Pipe pipe)
    {
        DrawColumn(g, pipe.TopBounds, capAtBottom: true);
        DrawColumn(g, pipe.BottomBounds(GameEngine.GroundY), capAtBottom: false);
    }

    // Çizim, çarpışma alanının dışına taşmaz
    private void DrawColumn(Graphics g, RectangleF bounds, bool capAtBottom)
    {
        var area = Rectangle.Round(bounds);

        g.FillRectangle(_dark, area);
        g.FillRectangle(_body, area.X + Pixel, area.Y, area.Width - 2 * Pixel, area.Height);
        g.FillRectangle(_light, area.X + 3 * Pixel, area.Y, 2 * Pixel, area.Height);
        g.FillRectangle(_shade, area.Right - 4 * Pixel, area.Y, 3 * Pixel, area.Height);

        // Bambu boğumları
        for (int y = area.Y + 40; y < area.Bottom - Pixel; y += 52)
        {
            g.FillRectangle(_dark, area.X, y, area.Width, Pixel);
            g.FillRectangle(_light, area.X + Pixel, y + Pixel, area.Width - 2 * Pixel, Pixel);
        }

        // Boşluğa bakan uçtaki başlık
        int capY = capAtBottom ? area.Bottom - CapHeight : area.Y;
        g.FillRectangle(_dark, area.X, capY, area.Width, CapHeight);
        g.FillRectangle(_light, area.X + Pixel, capY + Pixel, area.Width - 2 * Pixel, CapHeight - 2 * Pixel);
        g.FillRectangle(_shade, area.X + Pixel, capY + 2 * Pixel, area.Width - 2 * Pixel, Pixel);
    }

    public void DrawGround(Graphics g)
    {
        using var grass = new SolidBrush(Color.FromArgb(92, 158, 62));
        using var soil = new SolidBrush(Color.FromArgb(142, 98, 62));
        using var stone = new SolidBrush(Color.FromArgb(112, 76, 50));

        int top = GameEngine.GroundY;
        g.FillRectangle(soil, 0, top, GameEngine.FieldWidth, GameEngine.FieldHeight - top);
        g.FillRectangle(grass, 0, top, GameEngine.FieldWidth, 3 * Pixel);

        for (int x = 0; x < GameEngine.FieldWidth; x += 6 * Pixel)
        {
            g.FillRectangle(grass, x, top + 3 * Pixel, 2 * Pixel, Pixel);
            g.FillRectangle(stone, x + 2 * Pixel, top + 6 * Pixel, 2 * Pixel, Pixel);
            g.FillRectangle(stone, x + 4 * Pixel, top + 10 * Pixel, Pixel, Pixel);
        }
    }

    private static Bitmap CreateBackground()
    {
        var bitmap = new Bitmap(GameEngine.FieldWidth, GameEngine.FieldHeight);
        using var g = Graphics.FromImage(bitmap);
        g.Clear(Color.FromArgb(126, 196, 222));

        DrawCloud(g, 50, 90);
        DrawCloud(g, 320, 150);
        DrawCloud(g, 190, 260);

        DrawMountain(g, 90, 300, Color.FromArgb(128, 156, 184));
        DrawMountain(g, 390, 330, Color.FromArgb(128, 156, 184));
        DrawMountain(g, 250, 370, Color.FromArgb(108, 138, 166));

        using var forest = new SolidBrush(Color.FromArgb(62, 118, 98));
        for (int x = 0; x < GameEngine.FieldWidth + 24; x += 28)
            DrawPine(g, forest, x, 460 + (x / 28 % 3) * 12);
        g.FillRectangle(forest, 0, 515, GameEngine.FieldWidth, GameEngine.GroundY - 515);

        return bitmap;
    }

    private static void DrawCloud(Graphics g, int x, int y)
    {
        using var white = new SolidBrush(Color.FromArgb(232, 244, 250));
        g.FillRectangle(white, x, y, 96, 4 * Pixel);
        g.FillRectangle(white, x + 4 * Pixel, y - 3 * Pixel, 12 * Pixel, 3 * Pixel);
        g.FillRectangle(white, x + 8 * Pixel, y - 5 * Pixel, 5 * Pixel, 2 * Pixel);
    }

    // Basamaklı dikdörtgenlerden oluşan, tepesi karlı dağ
    private static void DrawMountain(Graphics g, int centerX, int peakY, Color color)
    {
        using var rock = new SolidBrush(color);
        using var snow = new SolidBrush(Color.FromArgb(236, 242, 246));

        int halfWidth = 2 * Pixel;
        for (int y = peakY; y < GameEngine.GroundY; y += 2 * Pixel)
        {
            Brush brush = y < peakY + 32 ? snow : rock;
            g.FillRectangle(brush, centerX - halfWidth, y, 2 * halfWidth, 2 * Pixel);
            halfWidth += 2 * Pixel;
        }
    }

    private static void DrawPine(Graphics g, Brush brush, int centerX, int topY)
    {
        for (int row = 0; row < 10; row++)
        {
            int halfWidth = (row % 4 + 1 + row / 4) * Pixel;
            g.FillRectangle(brush, centerX - halfWidth, topY + row * 2 * Pixel, 2 * halfWidth, 2 * Pixel);
        }
    }

    public void Dispose()
    {
        _background.Dispose();
        _dark.Dispose();
        _body.Dispose();
        _light.Dispose();
        _shade.Dispose();
    }
}
