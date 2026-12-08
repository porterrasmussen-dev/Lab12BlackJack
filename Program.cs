using System.Diagnostics;
using System.IO;
Console.Clear();

//Load player information
Dictionary<string, int> players = new Dictionary<string, int>();
string[] data = File.ReadAllLines("people.txt");
foreach (string line in data)
{
    string[] parts = line.Split(',');
    int.TryParse(parts[1], out int money);
    players.Add(parts[0],money);
}
foreach (var entry in players)
{
    Console.WriteLine($"{entry.Key}: {entry.Value}");
}


Console.WriteLine("=== Welcome to Blackjack ===");
Console.WriteLine("What is your name?");
string name = Console.ReadLine()!;
while (name == "")
{
    Console.WriteLine("You must enter a name!");
    name = Console.ReadLine()!;
}
Debug.Assert(name != "");

bool newPlayer = true;
foreach (var entry in players)
{
    string a = entry.Key;
    if (a.ToUpper() == name.ToUpper())
    {
        newPlayer = false;
        name = entry.Key;
    }
}
if (newPlayer)
{
    players.Add(name, 100);
}
using (StreamWriter writer = new StreamWriter("people.txt"))
{
    foreach (var player in players)
    {
        writer.WriteLine($"{player.Key},{player.Value}");
    }
}
Console.WriteLine($"Welcome {name}! Your current balance is ${players[name]}.");
bool playing = true;
while (playing)
{
    Console.WriteLine("What would you like to do?\n1 - Play Blackjack\n2 - Learn Rules\n3 - Check Balance\n4 - Quit");
    bool validInput = int.TryParse(Console.ReadLine(), out int action);
    while (!validInput || action < 1 || action > 4)
    {
        Console.WriteLine("That was not a valid input! Make sure you use numbers only, and stay between 1 and 4.");
        Console.WriteLine("What would you like to do?\n1 - Play Blackjack\n2 - Learn Rules\n3 - Check Balance\n4 - Quit");
        validInput = int.TryParse(Console.ReadLine(), out action);
    }
    Debug.Assert(validInput);
    switch (action)
    {
        
    }
}