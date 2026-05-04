using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToeServer.Entities
{
    public class GameState
    {
        
        public string? Gamer1 { get; set; }

        
        public string? Gamer2 { get; set; }

      
        public int[][]? Game { get; set; }
    }
}
