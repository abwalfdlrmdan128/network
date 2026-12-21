using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace CalculatorServer
{
    class Program
    {
        private const int Port = 6000;

        static void Main(string[] args)
        {
            TcpListener server = new TcpListener(IPAddress.Any, Port);
            server.Start();

            Console.WriteLine($"Calculator Server started on port {Port}...");
            Console.WriteLine("Waiting for clients connections...");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();
                Console.WriteLine($"New client connected: {client.Client.RemoteEndPoint}");

                Thread clientThread = new Thread(() => HandleClient(client));
                clientThread.Start();
            }
        }

        private static void HandleClient(TcpClient client)
        {
            string endpoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";

            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream))
                using (StreamWriter writer = new StreamWriter(stream) { AutoFlush = true })
                {
                    while (true)
                    {
                        string request = reader.ReadLine();
                        if (request == null || request.Equals("exit", StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine($"Client disconnected: {endpoint}");
                            break;
                        }

                        Console.WriteLine($"Received from {endpoint}: {request}");
                        string response = Calculate(request);
                        writer.WriteLine(response);
                    }
                }
            }
            catch (IOException)
            {
                Console.WriteLine($"Client closed connection: {endpoint}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private static string Calculate(string request)
        {
            string[] parts = request.Split(',');
            if (parts.Length != 3)
            {
                return "Error: Invalid format. Expected num1,op,num2";
            }

            if (!double.TryParse(parts[0].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out double num1) ||
                !double.TryParse(parts[2].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out double num2))
            {
                return "Error: Please enter valid numbers";
            }

            string op = parts[1].Trim();
            double result;

            switch (op)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num2 == 0)
                    {
                        return "Error: Cannot divide by zero";
                    }
                    result = num1 / num2;
                    break;
                default:
                    return "Error: Unsupported operator. Use +, -, *, or /";
            }

            return "Result = " + result.ToString(CultureInfo.InvariantCulture);
        }
    }
}
