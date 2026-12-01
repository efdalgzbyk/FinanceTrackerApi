using System.Text.Json.Serialization;

namespace FinanceTrackerApi.Models
{
    public class Category
    {
        public int id { get; set; }
        public string name { get; set; } = string.Empty;

        [JsonIgnore]
        public List<Transaction> transactions { get; set; } = new(); // iliskinin "cok" tarafi ilerde json hatasi alamamak icin System.Text.Json.Serialization eklicez 

    }
}
