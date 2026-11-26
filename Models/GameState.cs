namespace FlappyBird;

// Oyunun hız, skor ve durum bilgileri
public class GameState
{
    public int Score { get; private set; }
    public float Speed { get; } = 4f;
    public bool IsGameOver { get; private set; }
    public bool IsStarted { get; private set; }

    public bool IsRunning => IsStarted && !IsGameOver;

    public void Start() => IsStarted = true;
    public void End() => IsGameOver = true;
    public void AddPoint() => Score++;

    public void Reset()
    {
        Score = 0;
        IsStarted = false;
        IsGameOver = false;
    }
}
