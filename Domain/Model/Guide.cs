namespace BookingApp.Model
{
    public class Guide : User
    {
        public Guide() { }

        public Guide(string username, string password) : base(username, password, UserRole.Guide) { }
    }
}
