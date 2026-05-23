using System;

namespace UserAccount
{
    public class UserAcc
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Department { get; set; }

        public UserAcc()
        {
        }

        public UserAcc(string username, string password, string fullName, string department)
        {
            Username = username ?? string.Empty;
            Password = password ?? string.Empty;
            FullName = fullName ?? string.Empty;
            Department = department ?? string.Empty;
        }
    }
}
