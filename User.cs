namespace UserPostJSON
{
    public class User
    {
        public int Id;
        public string Name;
        public string Username;
        public string Email;
        public string Phone;
        public string Website;
        public bool IsDeleted = false;

        public int GetId() => Id;
    }
}
