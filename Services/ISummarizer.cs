using System.Threading.Tasks;
using FoodReview.Models;
public interface ISummarizer
{
    Task<string> SummarizeAsync(ShortVideo video);
}
