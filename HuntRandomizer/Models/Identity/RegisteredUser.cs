using Microsoft.AspNetCore.Identity;

namespace HuntRandomizer.Models.Identity
{
    public class RegisteredUser : IdentityUser
    {
        public RegisteredUser() { }
        public RegisteredUser(string firstName, string lastName) : base()
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;
    }
}