namespace TicTacToeServer.Game;

public class TicTacToeLogic
{
    
    public int[][] Board { get; set; }

    public TicTacToeLogic()
    {
        
        Board = new int[3][]
        {
            new int[3],
            new int[3],
            new int[3]
        };
    }

   
    public bool UpdateBoard(int row, int col, int value)
    {
        
        if (row >= 0 && row < 3 && col >= 0 && col < 3 && Board[row][col] == 0)
        {
            Board[row][col] = value;
            return true;
        }
        return false;
    }

  
    public bool CheckWinner()
    {
        
        for (int i = 0; i < 3; i++)
        {
            
            if (Math.Abs(Board[i][0] + Board[i][1] + Board[i][2]) == 3) return true;

           
            if (Math.Abs(Board[0][i] + Board[1][i] + Board[2][i]) == 3) return true;
        }

     
        if (Math.Abs(Board[0][0] + Board[1][1] + Board[2][2]) == 3) return true;
        if (Math.Abs(Board[0][2] + Board[1][1] + Board[2][0]) == 3) return true;

        return false;
    }
}
