using System.Net.Sockets;
using System.Text;
using System.Xml.Serialization;
using Service;

class Program
{
    static async Task Main()
    {
        string serverIp = "127.0.0.1";
        int port = 5000;

        using var client = new TcpClient();

        await client.ConnectAsync(serverIp, port);

        Console.WriteLine("Connected to server");

        using var stream = client.GetStream();

        Console.Write("Enter message: ");
        string message = Console.ReadLine();

        string encrypted = EncryptionService.Encrypt(message);

        byte[] data = Encoding.UTF8.GetBytes(encrypted);

        await stream.WriteAsync(data, 0, data.Length);

        byte[] buffer = new byte[1024];

        while (true)
        {
        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

        if (bytesRead == 0) break;

        string encryptedResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        string response = EncryptionService.Decrypt(encryptedResponse);

        Console.Write(response);
        }

        
    }
}