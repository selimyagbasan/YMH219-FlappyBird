namespace FlappyBird;

// Oyun kuralları: hareket, engel yenileme, skor ve çarpışma
public class GameEngine
{
    public const int FieldWidth = 500;
    public const int FieldHeight = 600;
    public const int GroundY = 540;

    private const int PipeCount = 3;
    private const int PipeSpacing = 230;
    private const int MinGapTop = 60;

    private readonly Random _random = new();
    private readonly List<Pipe> _pipes = new();

    public Bird Bird { get; } = new(FieldHeight / 2f);
    public GameState State { get; } = new();
    public IReadOnlyList<Pipe> Pipes => _pipes;

    public GameEngine() => Reset();

    public void Reset()
    {
        State.Reset();
        Bird.Reset(FieldHeight / 2f);
        _pipes.Clear();
        for (int i = 0; i < PipeCount; i++)
            _pipes.Add(new Pipe(FieldWidth + i * PipeSpacing, RandomGapTop()));
    }

    public void Flap()
    {
        if (State.IsGameOver) return;
        State.Start();
        Bird.Jump();
    }

    // Timer her tetiklendiğinde bir oyun adımı çalışır
    public void Update()
    {
        if (!State.IsRunning) return;

        Bird.Update();

        foreach (var pipe in _pipes)
        {
            pipe.Move(State.Speed);

            if (!pipe.Passed && pipe.X + Pipe.Width < Bird.X)
            {
                pipe.Passed = true;
                State.AddPoint();
            }

            if (pipe.X + Pipe.Width < 0)
            {
                float lastX = _pipes.Max(p => p.X);
                pipe.Reset(lastX + PipeSpacing, RandomGapTop());
            }
        }

        bool hitGround = Bird.Y + Bird.Height >= GroundY;
        bool hitPipe = _pipes.Any(p => p.CollidesWith(Bird.Bounds, GroundY));
        if (hitGround || hitPipe)
            State.End();
    }

    private int RandomGapTop() =>
        _random.Next(MinGapTop, GroundY - Pipe.Gap - MinGapTop);
}
