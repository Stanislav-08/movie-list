namespace MovieApp;

public class MovieApp
{
    public string Title {get; set;} = "";
    public int Year {get; set;}
    public int Rating {get; set;}
    public bool IsWatched {get; set;}

    public override string ToString()
    {
        string mark=IsWatched ? "x" : " ";
        return $"[{mark}] {Title} ({Year}), оценка {Rating}";
    }
}