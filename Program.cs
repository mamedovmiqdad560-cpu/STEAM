using STEAM.CONTROLLERS;
using STEAM.MODELS;
using System;
using System.Collections;

public class Program
{
    public static void Main()
    {
        ArrayList games = new ArrayList
        {
            new Game { Id = 1, Name = "CS2" },
            new Game { Id = 2, Name = "EA FC 26" },
            new Game { Id = 3, Name = "GTA V" },
            new Game { Id = 4, Name = "COD" },
            new Game { Id = 5, Name = "Valorant" }
        };

        ArrayList users = new ArrayList
        {
            new User { Id = 1, Nickname = "Ali", Status = UserStatus.Online },
            new User { Id = 2, Nickname = "Nigar", Status = UserStatus.Online },
            new User { Id = 3, Nickname = "Murad", Status = UserStatus.Offline },
            new User { Id = 4, Nickname = "Leyla", Status = UserStatus.Online },
            new User { Id = 5, Nickname = "Kamal", Status = UserStatus.Online }
        };

        var userController = new UserController(users, games);
        var gameController = new GameController(users, games);

        while (true)
        {
            Console.WriteLine("1. Show all users");
            Console.WriteLine("2. Show user status");
            Console.WriteLine("3. Show friend list");
            Console.WriteLine("4. Add friend");
            Console.WriteLine("5. Change current game");
            Console.WriteLine("6. Show players per game");
            Console.WriteLine("7. Show player counts");
            Console.WriteLine("0. Exit");

            Console.Write("Choose option: ");
            string input = Console.ReadLine();
            int choice;
            if (!int.TryParse(input, out choice))
            {
                Console.WriteLine("Invalid input. Enter a number.");
                continue;
            }

            if (choice == 0) break;

            switch (choice)
            {
                case 1:
                    userController.ShowAllUsers();
                    break;

                case 2:
                    Console.Write("Enter user ID: ");
                    int uid1;
                    if (!int.TryParse(Console.ReadLine(), out uid1))
                    {
                        Console.WriteLine("Invalid user ID.");
                        break;
                    }
                    userController.ShowUserStatus(uid1);
                    break;

                case 3:
                    Console.Write("Enter user ID: ");
                    int uid2;
                    if (!int.TryParse(Console.ReadLine(), out uid2))
                    {
                        Console.WriteLine("Invalid user ID.");
                        break;
                    }
                    userController.ShowFriendList(uid2);
                    break;

                case 4:
                    Console.Write("Enter your user ID: ");
                    int uid3;
                    if (!int.TryParse(Console.ReadLine(), out uid3))
                    {
                        Console.WriteLine("Invalid user ID.");
                        break;
                    }

                    Console.Write("Enter friend ID to add: ");
                    int fid;
                    if (!int.TryParse(Console.ReadLine(), out fid))
                    {
                        Console.WriteLine("Invalid friend ID.");
                        break;
                    }

                    userController.AddFriend(uid3, fid);
                    break;

                case 5:
                    Console.Write("Enter user ID: ");
                    int uid4;
                    if (!int.TryParse(Console.ReadLine(), out uid4))
                    {
                        Console.WriteLine("Invalid user ID.");
                        break;
                    }

                    Console.WriteLine("Available games:");
                    foreach (Game g in games)
                    {
                        Console.WriteLine(g.Id + ". " + g.Name);
                    }

                    Console.Write("Enter game ID (0 to stop playing): ");
                    int gid;
                    if (!int.TryParse(Console.ReadLine(), out gid))
                    {
                        Console.WriteLine("Invalid game ID.");
                        break;
                    }

                    if (gid == 0)
                        userController.StopGame(uid4);
                    else
                        userController.StartGame(uid4, gid);

                    break;

                case 6:
                    Console.Write("Enter game ID: ");
                    int gid2;
                    if (!int.TryParse(Console.ReadLine(), out gid2))
                    {
                        Console.WriteLine("Invalid game ID.");
                        break;
                    }
                    gameController.ShowPlayersForGame(gid2);
                    break;

                case 7:
                    gameController.ShowPlayerCounts();
                    break;

                default:
                    Console.WriteLine("Invalid option");
                    break;
            }
        }

        
    }
}
