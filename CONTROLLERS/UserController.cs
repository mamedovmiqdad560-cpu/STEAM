using STEAM.MODELS;
using System;
using System.Collections;

namespace STEAM.CONTROLLERS
{


    public class UserController
    {
        public ArrayList _users;
        public ArrayList _games;

        public UserController(ArrayList users, ArrayList games)
        {
            this._users = users;
            this._games = games;
        }

        public void ShowAllUsers()
        {
            Console.WriteLine("All users:");
            foreach (User u in _users)
            {
                Console.WriteLine(u.Id + ". " + u.Nickname + " - " + u.Status);
            }
        }

        public void ShowUserStatus(int userId)
        {
            User user = FindUserById(userId);
            if (user == null)
            {
                Console.WriteLine("User not found");
                return;
            }

            string gameName = "None";
            if (user.CurrentGame != null)
            {
                gameName = user.CurrentGame.Name;
            }

            Console.WriteLine(user.Nickname + " - Status: " + user.Status + ", Game: " + gameName);
        }

        public void AddFriend(int userId, int friendId)
        {
            if (userId == friendId)
            {
                Console.WriteLine("You cannot add yourself as a friend");
                return;
            }

            User user = FindUserById(userId);
            User friend = FindUserById(friendId);

            if (user == null || friend == null)
            {
                Console.WriteLine("User not found");
                return;
            }

            if (user.Friends.Contains(friend))
            {
                Console.WriteLine(friend.Nickname + " is already a friend of " + user.Nickname);
                return;
            }

            user.Friends.Add(friend);
            friend.Friends.Add(user);

            Console.WriteLine(user.Nickname + " and " + friend.Nickname + " are now friends");
        }
        public void StartGame(int userId, int gameId)
        {
            User user = FindUserById(userId);
            Game game = FindGameById(gameId);

            if (user == null || game == null)
            {
                Console.WriteLine("User or Game not found");
                return;
            }

            user.CurrentGame = game;
            user.Status = UserStatus.InGame;

            Console.WriteLine($"{user.Nickname} started playing {game.Name}");
        }

        public void StopGame(int userId)
        {
            User user = FindUserById(userId);
            if (user == null)
            {
                Console.WriteLine("User not found");
                return;
            }

            if (user.CurrentGame == null)
            {
                Console.WriteLine($"{user.Nickname} is not playing any game");
                return;
            }

            string gameName = user.CurrentGame.Name;

            user.CurrentGame = null;
            user.Status = UserStatus.Online;

            Console.WriteLine($"{user.Nickname} stopped playing {gameName}");
        }


        public void ShowFriendList(int userId)
        {
            User user = FindUserById(userId);
            if (user == null)
            {
                Console.WriteLine("User not found");
                return;
            }

            Console.WriteLine("Friends of " + user.Nickname + ":");

            if (user.Friends.Count == 0)
            {
                Console.WriteLine("No friends");
                return;
            }

            foreach (User friend in user.Friends)
            {
                Console.WriteLine("- " + friend.Nickname);
            }
        }

        private User FindUserById(int id)
        {
            foreach (User u in _users)
            {
                if (u.Id == id)
                {
                    return u;
                }
            }
            return null;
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
