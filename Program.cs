using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using TicTacToeServer.Entities;
using TicTacToeServer.Game;
using TicTacToeServer.Network;

class Program
{
    static async Task Main(string[] args)
    {
       
        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();
        Console.WriteLine(">>> SERVER: Oyunçular gözlənilir...");

        ClientHandler[] players = new ClientHandler[2];
        TicTacToeLogic logic = new TicTacToeLogic();

        
        for (int i = 0; i < 2; i++)
        {
            TcpClient client = await listener.AcceptTcpClientAsync();
            players[i] = new ClientHandler(client);

        
            players[i].PlayerName = await players[i].Reader.ReadLineAsync();
            Console.WriteLine($"{players[i].PlayerName} qoşuldu ({(i == 0 ? "X" : "O")})");
        }

        
        string saveFile = $"{players[0].PlayerName}-{players[1].PlayerName}.json";
        if (File.Exists(saveFile))
        {
            string oldData = await File.ReadAllTextAsync(saveFile);
            var savedState = JsonSerializer.Deserialize<GameState>(oldData);
            logic.Board = savedState.Game;
            Console.WriteLine("Köhnə oyun tapıldı və lövhə bərpa olundu!");
        }

       
        int turn = 0;
        while (true)
        {
            int currentIdx = turn % 2;
            int opponentIdx = (turn + 1) % 2;

            
            await players[currentIdx].Writer.WriteLineAsync("YOUR_TURN");
            await players[currentIdx].Writer.WriteLineAsync(JsonSerializer.Serialize(logic.Board));

            
            string moveJson = await players[currentIdx].Reader.ReadLineAsync();
            if (string.IsNullOrEmpty(moveJson)) break;

            var move = JsonSerializer.Deserialize<GameMove>(moveJson);

           
            int playerValue = (currentIdx == 0) ? 1 : -1;
            if (logic.UpdateBoard(move.Row, move.Col, playerValue))
            {
                
                var state = new GameState
                {
                    Gamer1 = players[0].PlayerName,
                    Gamer2 = players[1].PlayerName,
                    Game = logic.Board
                };
                await File.WriteAllTextAsync(saveFile, JsonSerializer.Serialize(state));

               
                await players[opponentIdx].Writer.WriteLineAsync("OPPONENT_MOVED");
                await players[opponentIdx].Writer.WriteLineAsync(moveJson);

               
                if (logic.CheckWinner())
                {
                    string msg = $"WINNER:{players[currentIdx].PlayerName}";
                    await players[0].Writer.WriteLineAsync(msg);
                    await players[1].Writer.WriteLineAsync(msg);
                    Console.WriteLine(msg);
                    break;
                }
                turn++;
            }
        }
        Console.WriteLine("Oyun başa çatdı.");
    }
}
