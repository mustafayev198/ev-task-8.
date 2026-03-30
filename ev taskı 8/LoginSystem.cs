using System;

namespace LoginSystemApp
{
    public class LoginSystem
    {
        private User[] users;
        private const int MaxAttempts = 3;

        public LoginSystem()
        {
            users = new User[] {
                new User("admin", "admin123"),
                new User("student", "student123"),
                new User("teacher", "teacher123")
            };
        }

        public void Login(string username, string password)
        {
            if (username.Length < 3) throw new InvalidUsernameException();
            if (password.Length < 6) throw new InvalidPasswordException();

            User foundUser = null;
            foreach (var u in users)
            {
                if (u.Username.ToLower() == username.ToLower()) foundUser = u;
            }

            if (foundUser == null) throw new UserNotFoundException(username);
            if (foundUser.IsLocked) throw new AccountLockedException();

            if (foundUser.Password == password)
            {
                foundUser.FailedAttempts = 0;
                Console.WriteLine("Login successful! Welcome!");
            }
            else
            {
                foundUser.FailedAttempts++;
                int left = MaxAttempts - foundUser.FailedAttempts;
                if (left > 0) throw new IncorrectPasswordException(left);
                else
                {
                    foundUser.IsLocked = true;
                    throw new AccountLockedException();
                }
            }
        }
    }
}