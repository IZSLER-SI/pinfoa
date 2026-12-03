namespace Ivf.Pinfoa.Web.Models;

public class Search<T>
{
    public T? Fields { get; set; }
    public List<T>? Values { get; set; }
    public int Page { get; set; } = 0;
}