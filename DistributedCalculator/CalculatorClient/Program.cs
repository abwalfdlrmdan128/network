using System;
using System.IO;
using System.Net.Sockets;

namespace CalculatorClient
{
    class Program
    {
        private const string ServerIp = "127.0.0.1";
        private const int Port = 6000;

        static void Main(string[] args)
        {
            try
            {
                using (TcpClient client = new TcpClient(ServerIp, Port))
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream))
                using (StreamWriter writer = new StreamWriter(stream) { AutoFlush = true })
                {
                    Console.WriteLine("Connected to Distributed Calculator Server.");
                    Console.WriteLine("Type 'exit' anytime to quit.");

                    while (true)
                    {
                        Console.Write("\nEnter first number (or 'exit'): ");
                        string num1 = (Console.ReadLine() ?? "").Trim();
                        if (num1.Equals("exit", StringComparison.OrdinalIgnoreCase))
                        {
                            writer.WriteLine("exit");
                            break;
                        }

                        Console.Write("Enter operator (+, -, *, /): ");
                        string op = (Console.ReadLine() ?? "").Trim();

                        Console.Write("Enter second number: ");
                        string num2 = (Console.ReadLine() ?? "").Trim();

                        string message = $"{num1},{op},{num2}";
                        writer.WriteLine(message);

                        string result = reader.ReadLine();
                        Console.WriteLine($"Server -> {result}");
                    }
                }

                Console.WriteLine("Connection closed.");
            }
            catch (SocketException)
            {
                Console.WriteLine($"Could not connect to server at {ServerIp}:{Port}. Make sure CalculatorServer is running.");
            }
        }
    }
}
