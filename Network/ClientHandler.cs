using System.Net.Sockets;
using System.Text;

namespace TicTacToeServer.Network;

public class ClientHandler
{
    
    public string PlayerName { get; set; }

    
    public StreamReader Reader { get; }

   
    public StreamWriter Writer { get; }

    public ClientHandler(TcpClient client)
    {
         var stream = client.GetStream();

        
        Reader = new StreamReader(stream, Encoding.UTF8);
        Writer = new StreamWriter(stream, Encoding.UTF8)
        {
          
            AutoFlush = true
        };
    }
}