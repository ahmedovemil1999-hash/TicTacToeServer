using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToeServer.Entities
{
    public class GameMove
    {
        public string? PlayerName { get; set; }

        
        public int Row { get; set; }

       
        public int Col { get; set; }
    }
}
