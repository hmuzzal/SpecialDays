using SQLite;

namespace SpecialDays.Models;

public class SpecialDay
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public DateTime EventDate { get; set; }
}
