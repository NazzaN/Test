namespace WebApi.Dto
{
    public class DeveloperDto: IDatable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Followers { get; set; }
        public int Age { get; set; } // Implementing IDatable interface property
    }
}
