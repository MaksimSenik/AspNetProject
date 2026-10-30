namespace WebApplication1.Models
{
    public class Profile
    {
        public enum Role 
        {
            User,
            Admin

        }
        public Profile(int id, string login, string password, string email, string regTime,  Role role)
        {
            Id = id;
            Login = login;
            Password = password;
            Email = email;
            RegTime = regTime;
            role = roles;
        }

        public int Id { get; set; }
        public string Login {  get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string RegTime { get; set; }
        public Role roles { get; set; }
    }
}
