using System.Collections.Generic;
using System.Threading.Tasks;
using FoodReview.Models;

public interface IYouTubeService
{
    /// query ví dụ: "bún bò Huế", "Vietnam street food"
    Task<IEnumerable<ShortVideo>> SearchShortsAsync(string query, bool onlyShorts, bool useShortsHashtag);
}
