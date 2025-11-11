using System;

namespace workshop3
{
    //Task 2:Null Operations//

    internal class NullOperations
    {
        public void PerformNullChecks()
        {
            string username = null;
            Console.WriteLine(username == null ? "Username is not available" : username);
            Console.WriteLine(username ?? "Username is not available");
            username ??= "DefaultUser";
            Console.WriteLine(username);
        }
    }
}
