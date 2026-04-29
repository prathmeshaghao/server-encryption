using System.Net;
using System.Net.Sockets;
using System.Text;
using Service;

class Program
{
    static async Task Main()
    {
        int port = 5000;
        var listener = new TcpListener(IPAddress.Any, port);

        listener.Start();
        Console.WriteLine($"Server started on port {port}...");

        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            Console.WriteLine("Client connected");

            _ = HandleClientAsync(client); 
        }
    }

    static async Task HandleClientAsync(TcpClient client)
    {
        try
        {
            using var stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

            string encryptedMessage = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            string message = EncryptionService.Decrypt(encryptedMessage);

            Console.WriteLine($"Received: {message}");

            string response = ProcessRequest(message);

            if (response.StartsWith("VALID"))
            {
                int count = int.Parse(response.Split(':')[1]);

                for (int i = 0; i < count; i++)
                {
                    string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string encryptedTime = EncryptionService.Encrypt(time + "\n");

                    byte[] timeBytes = Encoding.UTF8.GetBytes(encryptedTime);

                    await stream.WriteAsync(timeBytes, 0, timeBytes.Length);

                    await Task.Delay(1000);
                }
            }
            else
            {
                string encryptedError = EncryptionService.Encrypt("EMPTY");
                byte[] errorBytes = Encoding.UTF8.GetBytes(encryptedError);
                await stream.WriteAsync(errorBytes, 0, errorBytes.Length);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            client.Close();
        }
    }

    static string ProcessRequest(string input)
{
    if (string.IsNullOrWhiteSpace(input))
        return "EMPTY";

    var parts = input.Split('-');

    if (parts.Length != 2)
        return "EMPTY";

    string setName = parts[0];
    string keyName = parts[1];

    if (!DataStore.Data.ContainsKey(setName))
        return "EMPTY";

    var subset = DataStore.Data[setName];

    if (!subset.ContainsKey(keyName))
        return "EMPTY";

    int count = subset[keyName];

    return $"VALID:{count}";
}
} 