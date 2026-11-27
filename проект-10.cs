using System;
using System.Collections.Generic;

class Team
{
    public string Name { get; set; }
    public int People { get; set; }

    public Team(string name, int people)
    {
        Name = name;
        People = people;
    }
}

interface IGame
{
    void Play(Team team);
}

class Beach : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " играет в игру Пляж");
    }
}

class Mousetrap : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " играет в игру Мышеловка");
    }
}

class Sea : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " играет в игру Море");
    }
}

class Fishing : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " играет в игру Рыбалка");
    }
}

class Postmen : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " играет в игру Почтальоны");
    }
}

class Slide : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " играет в игру Горка");
    }
}

class TreasureHunt : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " играет в игру Поиск сокровищ");
    }
}

// Класс передачи Большие гонки
class BigRaces
{
    private List<IGame> games;

    public BigRaces(List<IGame> games)
    {
        this.games = games;
    }

    public void Start(List<Team> teams)
    {
        foreach (Team team in teams)
        {
            Console.WriteLine("Команда: " + team.Name);
            Console.WriteLine("Количество участников: " + team.People);

            foreach (IGame game in games)
            {
                game.Play(team);
            }
        }
    }
}

class Program
{
    static void Main()
    {
        List<Team> teams = new List<Team>()
        {
            new Team("Россия", 15),
            new Team("Франция", 15),
            new Team("Китай", 15),
            new Team("Казахстан", 15)
        };

        List<IGame> games = new List<IGame>()
        {
            new Beach(),
            new Mousetrap(),
            new Sea(),
            new Fishing(),
            new Postmen(),
            new Slide(),
            new TreasureHunt()
        };

        BigRaces show = new BigRaces(games);

        show.Start(teams);
    }
}
