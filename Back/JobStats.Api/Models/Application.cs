namespace JobStats.Api.Models
{
    public class Application

    {

        public int id { get; set; }
        public string company { get; set; }
        public string position { get; set; }
        public DateTime applicationDate { get; set; }
        public string status { get; set; }
        public string comments {get; set; }

    }
}