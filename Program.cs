using System;
using System.Collections.Generic;
using System.Linq;

class Player
{
    public string Nickname;
    public int Level;
    public int Points;
    public string Class;

    public Player(string nickname, int level, int points, string playerClass)
    {
        Nickname = nickname;
        Level = level;
        Points = points;
        Class = playerClass;
    }
}

class Program
{
    static void Main()
    {
        List<Player> players = new List<Player>()
        {
            new Player("Dragon", 25, 5200, "Воин"),
            new Player("Shadow", 18, 3100, "Маг"),
            new Player("Wolf", 7, 900, "Лучник"),
            new Player("Ninja", 30, 7800, "Лучник"),
            new Player("Storm", 12, 2100, "Маг"),
            new Player("Hunter", 9, 1500, "Лучник"),
            new Player("Knight", 22, 4600, "Воин"),
            new Player("Wizard", 15, 2700, "Маг"),
            new Player("Tiger", 5, 400, "Воин"),
            new Player("Phoenix", 28, 6900, "Маг"),
            new Player("Viking", 11, 1900, "Воин"),
            new Player("Archer", 20, 3900, "Лучник"),
            new Player("Ghost", 3, 250, "Маг"),
            new Player("Titan", 17, 3300, "Воин"),
            new Player("Falcon", 10, 1700, "Лучник")
        };

        Console.WriteLine("Игроки выше 10 уровня:");
        foreach (var p in players.Where(p => p.Level > 10))
            Console.WriteLine(p.Nickname + " - " + p.Level);

        Console.WriteLine("\nТоп-3 по очкам:");
        foreach (var p in players.OrderByDescending(p => p.Points).Take(3))
            Console.WriteLine(p.Nickname + " - " + p.Points);

        Console.WriteLine("\nСредний уровень по классам:");
        foreach (var g in players.GroupBy(p => p.Class))
            Console.WriteLine(g.Key + ": " + Math.Round(g.Average(p => p.Level), 1));

        Console.ReadLine();
    }
}