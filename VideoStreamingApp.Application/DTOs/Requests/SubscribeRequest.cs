namespace VideoStreamingApp.Application.DTOs.Requests
{
    public class SubscribeRequest
    {
        public string UserId { get; set; }
        public string PlanId { get; set; }
        public DateTime StartDate { get; set; }
    }
}
