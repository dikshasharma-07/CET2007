using System;
using System.Net;
using System.Text.Json.Serialization;

namespace LoginMonitor.Models
{
    // One row of login data: who tried to log in, when, from where and if it worked.
    public class LoginAttempt : IComparable<LoginAttempt>
    {
        // private set = the values can only be changed inside this class (encapsulation)
        // [JsonInclude] lets the JSON reader fill in the private setters
        [JsonInclude]
        public string Username { get; private set; }

        [JsonInclude]
        public DateTime Timestamp { get; private set; }

        [JsonInclude]
        public string IpAddress { get; private set; }

        [JsonInclude]
        public bool Successful { get; private set; }

        // empty constructor needed by the JSON reader
        public LoginAttempt()
        {
        }

        public LoginAttempt(string username, DateTime timestamp, string ipAddress, bool successful)
        {
            Username = username;
            Timestamp = timestamp;
            IpAddress = ipAddress;
            Successful = successful;
        }

        // lets a list of attempts be sorted by time with List.Sort()
        public int CompareTo(LoginAttempt other)
        {
            return Timestamp.CompareTo(other.Timestamp);
        }

        // checks that the record has usable values
        public bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                return false;
            }
            if (Timestamp == default(DateTime))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(IpAddress) || !IPAddress.TryParse(IpAddress, out _))
            {
                return false;
            }
            return true;
        }

        public override string ToString()
        {
            string result = Successful ? "SUCCESS" : "FAILED";
            return Timestamp.ToString("yyyy-MM-dd HH:mm:ss") + " | " + Username.PadRight(10) + " | " + IpAddress.PadRight(15) + " | " + result;
        }
    }
}
