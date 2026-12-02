using System;

namespace LoginMonitor.Exceptions
{
    // My own exception for problems with the login data file.
    // It inherits from Exception so I can catch it separately.
    public class LoginDataException : Exception
    {
        public LoginDataException(string message) : base(message)
        {
        }

        public LoginDataException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
