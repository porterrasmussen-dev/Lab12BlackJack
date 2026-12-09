using System.Diagnostics;
using System.IO;
using System.Net;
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
/*
foreach (var entry in players)
{
    Console.WriteLine($"{entry.Key}: {entry.Value}");
}*/


Console.WriteLine("=== Welcome to Blackjack ===");
Console.WriteLine("What is your name?");
string name = Console.ReadLine()!;
while (string.IsNullOrWhiteSpace(name) || name.Contains(","))
{
    Console.WriteLine("That is an invalid name!");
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

Console.Write("Press any key to continue. ");
Console.ReadKey(true);

while (playing)
{
    Console.Clear();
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
        case 1:
            Console.Clear();
            if (players[name] <= 0)
            {
                Console.WriteLine("I'm sorry, you have no more money to bet. Better luck next time.");
                Console.Write("Press any key to continue. ");
                Console.ReadKey(true);
                break;
            }
            players[name] = PlayGame(players[name],name);
            Console.WriteLine($"You total money is now ${players[name]}.");
            using (StreamWriter writer = new StreamWriter("people.txt"))
            {
                foreach (var player in players)
                {
                    writer.WriteLine($"{player.Key},{player.Value}");
                }
            }
            Console.Write("Press any key to continue. ");
            Console.ReadKey(true);
            break;
        case 2:
            Console.Clear();
            LearnRules();
            Console.Write("Press any key to continue. ");
            Console.ReadKey(true);
            break;
        case 3:
            Console.Clear();
            Console.WriteLine($"Your balance is ${players[name]}");
            Console.Write("Press any key to continue. ");
            Console.ReadKey(true);
            break;
        case 4:
            Console.Clear();
            playing = false;
            break;
    }
}

using (StreamWriter writer = new StreamWriter("people.txt"))
{
    foreach (var player in players)
    {
        writer.WriteLine($"{player.Key},{player.Value}");
    }
}


//Methods
static int PlayGame(int playerMoney, string playerName)
{
    bool win = false;
    bool tie = false;
    //Get bet
    Random rand = new Random();
    Console.WriteLine("Welcome! Please enter your bet using numbers only (e.g. 50).\nYou may only bet up to how much money you have.");
    string response = Console.ReadLine()!;
    int bet;
    while (!int.TryParse(response, out bet)|| bet < 1 || bet > playerMoney)
    {
        Console.WriteLine("That is an invalid bet! Please try again.");
        response = Console.ReadLine()!;
    }

    //Make deck
    List<string> deck = new List<string>();
    deck.Add("♦A"); deck.Add("♥A"); deck.Add("♠A"); deck.Add("♣A");
    deck.Add("♦K"); deck.Add("♥K"); deck.Add("♠K"); deck.Add("♣K");
    deck.Add("♦Q"); deck.Add("♥Q"); deck.Add("♠Q"); deck.Add("♣Q");
    deck.Add("♦J"); deck.Add("♥J"); deck.Add("♠J"); deck.Add("♣J");
    deck.Add("♦2"); deck.Add("♥2"); deck.Add("♠2"); deck.Add("♣2");
    deck.Add("♦3"); deck.Add("♥3"); deck.Add("♠3"); deck.Add("♣3");
    deck.Add("♦4"); deck.Add("♥4"); deck.Add("♠4"); deck.Add("♣4");
    deck.Add("♦5"); deck.Add("♥5"); deck.Add("♠5"); deck.Add("♣5");
    deck.Add("♦6"); deck.Add("♥6"); deck.Add("♠6"); deck.Add("♣6");
    deck.Add("♦7"); deck.Add("♥7"); deck.Add("♠7"); deck.Add("♣7");
    deck.Add("♦8"); deck.Add("♥8"); deck.Add("♠8"); deck.Add("♣8");
    deck.Add("♦9"); deck.Add("♥9"); deck.Add("♠9"); deck.Add("♣9"); 
    deck.Add("♦10"); deck.Add("♥10"); deck.Add("♠10"); deck.Add("♣10");

    //Make player & dealer hands
    List<string> playerHand = new List<string>();
    List<string> dealerHand = new List<string>();

    int randomIndex = rand.Next(deck.Count);
    playerHand.Add(deck[randomIndex]);
    deck.RemoveAt(randomIndex);
    randomIndex = rand.Next(deck.Count);
    playerHand.Add(deck[randomIndex]);
    deck.RemoveAt(randomIndex);
    int playerScore = CalculateScore(playerHand);

    randomIndex = rand.Next(deck.Count);
    dealerHand.Add(deck[randomIndex]);
    deck.RemoveAt(randomIndex);
    randomIndex = rand.Next(deck.Count);
    dealerHand.Add(deck[randomIndex]);
    deck.RemoveAt(randomIndex);
    int dealerScore = CalculateScore(dealerHand);
    

    bool stillGoing = true;
    if (playerScore >= 21 && dealerScore < 21)
    {
        Console.Write($"{playerName}'s hand has ({playerHand.Count} cards): ");
        foreach (string card in playerHand)
        {
            Console.Write($"[{card}] ");
        }
        Console.WriteLine($"| Current Score: {playerScore}");
        Console.WriteLine("You got a blackjack! you earned 1.5 X you bet!");
        int bonus = (bet * 3)/2;
        return playerMoney + bonus;
    }
    if (dealerScore == 21 && playerScore == 21)
    {
        Console.WriteLine("You tied with the dealer. You get your money back.");
        return playerMoney;
    }
    if (dealerScore == 21)
    {
        Console.WriteLine("The dealer started with 21, so you lost! You lost the amount you bet!");
        return playerMoney - bet;
    }
    while (stillGoing)
    {
        Console.Write($"{playerName}'s hand has ({playerHand.Count} cards): ");
        foreach (string card in playerHand)
        {
            Console.Write($"[{card}] ");
        }
        Console.WriteLine($"| Current Score: {playerScore}");
        Console.WriteLine($"The dealer shows: [{dealerHand[0]}] [?]");
        Console.Write("(H)it, (S)tand, (D)ouble? ");
        string action = Console.ReadLine()!.ToUpper();
        while (action != "H" && action != "S" && action != "D")
        {
            Console.WriteLine("That was not a valid action! Please try again.");
            action = Console.ReadLine()!.ToUpper();
        }
        switch (action)
        {
            case "H":
                randomIndex = rand.Next(deck.Count);
                string newCard = deck[randomIndex];
                playerHand.Add(newCard);
                Console.WriteLine($"You got the card [{newCard}]");
                playerScore = CalculateScore(playerHand);
                deck.RemoveAt(randomIndex);
                if (playerScore > 21) 
                {
                    stillGoing = false;
                    Console.WriteLine("You busted!");
                    return playerMoney - bet;
                }
                if (playerScore == 21)
                {
                    Console.WriteLine("You got 21 points exatly! Good job!");
                    stillGoing = false;
                }
                break;
            case "S":
                Console.WriteLine($"You chose to stand with {playerScore} points.");
                stillGoing = false;
                break;
            case "D":
                if (playerHand.Count != 2)
                {
                    Console.WriteLine("You can only double down on your first two cards.");
                }
                else if (playerMoney < bet * 2)
                {
                    Console.WriteLine("You don't have enough money to double down.");
                }
                else
                {
                    bet *= 2;
                    randomIndex = rand.Next(deck.Count);
                    string drawnCard = deck[randomIndex];
                    playerHand.Add(drawnCard);
                    playerScore = CalculateScore(playerHand);
                    Console.WriteLine($"You doubled down and got the card [{drawnCard}].\nYour score is now {playerScore}. Your bet is now ${bet}.");
                    deck.RemoveAt(randomIndex);
                    stillGoing = false;
                }
                break;
        }
    }
    
        Console.Write($"Dealer's hand has ({dealerHand.Count} cards): ");
        foreach (string card in dealerHand)
        {
            Console.Write($"[{card}] ");
        }
        Console.WriteLine($"| Current Score: {dealerScore}");

    bool dealerGoing = true;
    if (dealerScore >= 17) dealerGoing = false;
    while (dealerGoing)
    {
        Console.WriteLine("The dealer hit.");
        randomIndex = rand.Next(deck.Count);
        string newCard = deck[randomIndex];
        dealerHand.Add(newCard);
        dealerScore = CalculateScore(dealerHand);
        deck.RemoveAt(randomIndex);
        Console.Write($"Dealer's hand now has ({dealerHand.Count} cards): ");
        foreach (string card in dealerHand)
        {
            Console.Write($"[{card}] ");
        }
        Console.WriteLine($"| Current Score: {dealerScore}");
        if (dealerScore > 16) dealerGoing = false;
    }
    
    if (playerScore > 21 && dealerScore > 21) tie = true;
    if (playerScore == dealerScore) tie = true;
    if (playerScore < dealerScore) win = false;
    if (playerScore > dealerScore) win = true;
    if (playerScore > 21) win = false;
    if (dealerScore > 21) win = true;


    if (tie)
    {
        Console.WriteLine("You tied with the dealer. You get your money back.");
        return playerMoney;
    }
    if (win)
    {
        Console.WriteLine("You won! You earned the amount you bet!");
        return playerMoney + bet;
    }
    if (!win)
    {
        Console.WriteLine("You lost! You lost the amount you bet!");
        return playerMoney - bet;
    }


    return playerMoney;
}

static int CalculateScore(List<string> hand)
{
    int score = 0;
    int aces = 0;

    foreach (string card in hand)
    {
        string type = card.Substring(1);
        if (type == "A")
        {
            aces++;
        }
        score += GetBaseCardValue(card);
    }

    while (score > 21 && aces > 0)
    {
        score -= 10;
        aces--;
    }

    return score;
}

static int GetBaseCardValue(string card)
{
    
    string rank = card.Substring(1);

    switch (rank)
    {
        case "A":
            return 11;
        case "K":
        case "Q":
        case "J":
        case "10":
            return 10;
        default:
            int.TryParse(rank, out int value);
            return value; // "2" through "9" -> 2 through 9
    }
}

static void LearnRules()
{
    Console.WriteLine(@"=== How to Play Blackjack ===
- Goal: Get closer to 21 than the dealer without going over. Going over 21 is a 'bust' (automatic loss).
- Card Values: 2-10 = face value | J, Q, K = 10 | Ace = 1 or 11.
- Blackjack: An Ace + a 10-value card on your first two cards. Beats any regular 21 and pays 3:2 or 1.5x your bet. (Rounded down)
- Your Turn: Choose 'Hit' to draw another card, or 'Stand' to keep your hand.
- Dealer's Turn: The dealer reveals their hidden card and hits until reaching 17 or higher.
- Payouts & Push: A regular win pays 1:1 (equal to your bet). If you and the dealer tie, it is a 'push' and you get your bet back.
- Losing: If the dealer wins, you lose your bet.");
}