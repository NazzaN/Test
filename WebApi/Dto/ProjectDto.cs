namespace WebApi.Dto
{
    public class ProjectDto : IDatable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
    }
}
