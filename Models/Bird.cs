namespace FlappyBird;

// Oyuncu: konum, hız ve yer çekimi
public class Bird
{
    private const float Gravity = 0.5f;
    private const float JumpSpeed = -8f;
    // Görselin görünen kısmının en-boy oranına uygun boyut
    public const int Width = 44;
    public const int Height = 30;

    public float X { get; } = 80;
    public float Y { get; private set; }
    public float VelocityY { get; private set; }

    public RectangleF Bounds => new(X, Y, Width, Height);

    public Bird(float startY) => Reset(startY);

    public void Reset(float startY)
    {
        Y = startY;
        VelocityY = 0;
    }

    public void Jump() => VelocityY = JumpSpeed;

    public void Update()
    {
        VelocityY += Gravity;
        Y += VelocityY;

        // Kuş ekranın üstünden dışarı çıkamaz
        if (Y < 0)
        {
            Y = 0;
            VelocityY = 0;
        }
    }
}
