namespace PowerUp.Domain.Requests.Trainings;

public class TrainingsRequest : PaginationBase
{
    public string? SearchField { get; set; }
}