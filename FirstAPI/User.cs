namespace FirstAPI
{
    public class  UserBase
    {
        public int Id { get; set; }
        public string? Name { get; set; } = "Undefind";
        public int? Age { get; set; } = 20;
    }

    public class User : UserBase
    {
        static int _id = 0;
        public User()
        {
            Id = ++_id;
        }
    }
}
