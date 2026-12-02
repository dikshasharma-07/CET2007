using System.Collections.Generic;
using LoginMonitor.Models;

namespace LoginMonitor.Rules
{
    // Abstract base class for all security rules.
    // Each rule is a child class that overrides Check (polymorphism).
    public abstract class SecurityRule
    {
        private readonly string name;

        protected SecurityRule(string name)
        {
            this.name = name;
        }

        public string Name
        {
            get { return name; }
        }

        // looks at the login attempts and returns one sentence for every problem found
        public abstract List<string> Check(List<LoginAttempt> attempts);
    }
}
