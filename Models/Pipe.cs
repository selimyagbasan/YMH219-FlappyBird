namespace FlappyBird;

// Engel: aralarında boşluk bulunan üst ve alt boru
public class Pipe
{
    public const int Width = 60;
    public const int Gap = 160;

    public float X { get; private set; }
    public int GapTop { get; private set; }
    public bool Passed { get; set; }

    public Pipe(float x, int gapTop) => Reset(x, gapTop);

    // Ekrandan çıkan engel yeni konumuna taşınır
    public void Reset(float x, int gapTop)
    {
        X = x;
        GapTop = gapTop;
        Passed = false;
    }

    public void Move(float speed) => X -= speed;

    public RectangleF TopBounds => new(X, 0, Width, GapTop);

    public RectangleF BottomBounds(int groundY) =>
        new(X, GapTop + Gap, Width, groundY - GapTop - Gap);

    public bool CollidesWith(RectangleF target, int groundY) =>
        TopBounds.IntersectsWith(target) || BottomBounds(groundY).IntersectsWith(target);
}
