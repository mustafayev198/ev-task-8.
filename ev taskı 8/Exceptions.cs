using System;

namespace LoginSystemApp
{
    // Username xətası
    public class InvalidUsernameException : Exception
    {
        public InvalidUsernameException() : base("ERROR: Username 3 simvoldan az ola bilməz!") { }
    }

    // Şifrə xətası
    public class InvalidPasswordException : Exception
    {
        public InvalidPasswordException() : base("ERROR: Password 6 simvoldan az ola bilməz!") { }
    }

    // İstifadəçi tapılmadı xətası
    public class UserNotFoundException : Exception
    {
        public UserNotFoundException(string name) : base($"ERROR: {name} adlı istifadəçi tapılmadı!") { }
    }

    // Yanlış şifrə xətası (Cəhd sayını göstərir)
    public class IncorrectPasswordException : Exception
    {
        public IncorrectPasswordException(int left) : base($"WARNING: Şifrə səhvdir! Qalan cəhd: {left}") { }
    }

    // Bloklanma xətası (Bonus)
    public class AccountLockedException : Exception
    {
        public AccountLockedException() : base("CRITICAL: Hesab bloklanıb! Adminlə əlaqə saxlayın.") { }
    }
}