using System.Net;
using System.Net.NetworkInformation;
using static System.Console;
namespace WorkingWithNetworkResources
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Write("Enter a valid web address (or press Enter): ");
            string? url = ReadLine();
            if (string.IsNullOrWhiteSpace(url)) // if they enter nothing...
            {
                // ... set a default URL
                url = "https://stackoverflow.com/search?q=securestring";

            }
            Uri uri = new Uri(url);
            WriteLine($"URL: {url}");
            WriteLine($"Scheme: {uri.Scheme}");
            WriteLine($"Port: {uri.Port}");
            WriteLine($"Host: {uri.Host}");
            WriteLine($"Path: {uri.AbsolutePath}");
            WriteLine($"Query: {uri.Query}");
            IPHostEntry hostEntry = Dns.GetHostEntry(uri.Host);
            WriteLine($"{hostEntry.HostName} has the following IP addresses:");
            foreach (IPAddress address in hostEntry.AddressList)
            {
                WriteLine($"  {address} ({address.AddressFamily})");
            }


            // Ping

            try
            {
                Ping ping = new Ping();
                PingReply reply = ping.Send(uri.Host);
                WriteLine($"{uri.Host} was pinged and replied: {reply.Status}.");
                if (reply.Status == IPStatus.Success)
                {
                    WriteLine($"{reply.Address} reply: {reply.RoundtripTime} ms");
                }

            }
            catch (PingException ex)
            {
                WriteLine($"{ex.GetType().ToString()} say: {ex.Message}");
            }
            ReadKey();
        }
    }
}
