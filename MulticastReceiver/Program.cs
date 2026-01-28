using System.Net;
using System.Net.Sockets;
using System.Text;

class MulticastReceiver
{
    static void Main(string[] args)
    {
        IPAddress multicastAddress = IPAddress.Parse("239.255.0.1");
        int port = 12345;

        IPAddress localInterface = IPAddress.Any;

        if (args.Length > 0)
        {
            localInterface = IPAddress.Parse(args[0]);
        }

        using (UdpClient client = new UdpClient())
        {
            client.ExclusiveAddressUse = false;
            client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            client.Client.Bind(new IPEndPoint(IPAddress.Any, port));

            client.JoinMulticastGroup(multicastAddress, localInterface);

            while (true)
            {
                IPEndPoint? remoteEndPoint = null;
                byte[] data = client.Receive(ref remoteEndPoint);

                string message = Encoding.UTF8.GetString(data);

                Console.WriteLine(
                    $"[{DateTime.Now:HH:mm:ss}] Получено от {remoteEndPoint.Address}: {message}"
                );
            }
        }
    }
}