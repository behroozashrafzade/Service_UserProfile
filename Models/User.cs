namespace Service_UserProfile.Models
{
    public class User
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Email { get; set; }

        public DateTime DateOfBirth { get; set; }

        public static IReadOnlyList<User> GetUsers()
            => new List<User>
            {
                new User
                {
                    Id = Guid.NewGuid(),
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "JohnDoe@gmail.com",
                    DateOfBirth = DateTime.Now


                },
                new User {
                    Id = Guid.NewGuid(),
                    FirstName = "Jane",
                    LastName = "Doe",
                    Email = "JaneDoe@gmail.com",
                    DateOfBirth= DateTime.Now
                }
            };
    }
}

