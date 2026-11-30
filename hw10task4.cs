using System;
public class GameTimer
{
    private int seconds;
    public event Action? TimeUp;
    public GameTimer(int startSeconds)
    {
        seconds = startSeconds;
    }
    public void Tick()
    {
        if (seconds > 0)
        {
            seconds--;
            if (seconds == 0)
            {
                TimeUp?.Invoke();
            }
        }
    }
}
public class Program
{
    static void Main()
    {
        GameTimer timer = new GameTimer(3);
        timer.TimeUp += () => Console.WriteLine("Время вышло!");
        timer.Tick();
        timer.Tick();
        timer.Tick();
    }
}