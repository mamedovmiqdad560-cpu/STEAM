using STEAM.MODELS;
using System;
using System.Collections;

namespace STEAM.CONTROLLERS
{


    public class GameController
    {
        public ArrayList _users;
        public ArrayList _games;

        public GameController(ArrayList users, ArrayList games)
        {
            this._users = users;
            this._games = games;
        }

        public void ShowPlayersForGame(int gameId)
        {
            Game game = FindGameById(gameId);
            if (game == null)
            {
                Console.WriteLine("Game not found");
                return;
            }

            Console.WriteLine("Players playing " + game.Name + ":");

            bool any = false;

            foreach (User u in _users)
            {
                if (u.CurrentGame != null)
                {
                    if (u.CurrentGame.Id == gameId)
                    {
                        Console.WriteLine("- " + u.Nickname);
                        any = true;
                    }
                }
            }

            if (!any)
            {
                Console.WriteLine("No players");
            }
        }

        public void ShowPlayerCounts()
        {
            Console.WriteLine("Player count per game:");

            foreach (Game g in _games)
            {
                int count = 0;

                foreach (User u in _users)
                {
                    if (u.CurrentGame != null)
                    {
                        if (u.CurrentGame.Id == g.Id)
                        {
                            count++;
                        }
                    }
                }

                Console.WriteLine(g.Name + ": " + count + " players");
            }
        }

        private Game FindGameById(int id)
        {
            foreach (Game g in _games)
            {
                if (g.Id == id)
                {
                    return g;
                }
            }
            return null;
        }
    }

}
