using System;

namespace UserAccount
{
    internal class Cashier
    {
        private readonly string username;
        private readonly string password;
        private readonly string fullName;
        private readonly string department;

        public Cashier(string username, string password, string fullName, string department)
        {
            this.username = username ?? string.Empty;
            this.password = password ?? string.Empty;
            this.fullName = fullName ?? string.Empty;
            this.department = department ?? string.Empty;
        }

        public bool ValidateLogin(string username, string password)
        {
            if (username == null || password == null)
                return false;

            return string.Equals(this.username, username, StringComparison.Ordinal) &&
                   string.Equals(this.password, password, StringComparison.Ordinal);
        }

        public string GetUserInfo()
        {
            return $"Name: {fullName}\r\nDepartment: {department}";
        }
    }
}
