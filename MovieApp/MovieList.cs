namespace MovieApp;
public class MovieList
{
    private List<Movie> movies = new List<Movie>();

    public int Count
    {
        get {return movies.Count; }
    }

    public void Add(Movie movie)
    {
        movies.Add(movie);
    }

    public bool MarkWatched(string title)
    {
        foreach (Movie moie in movies)
        {
            if (movie.Title.Equals(title,StringComparisonOrdinalIgnoreCase))
            {
                movie. IsWatched=true;
                return true;
            }
        }
        return false;
    }

    public List<Movie> GetUnwatched()
    {
        return movies.Where(x=> !x.IsWatched).ToList();
    }

    public List<Movie> SortedByRating()
    {
        return movies.OrderByDescending(x=>x.Rating).ToList();
    }
}