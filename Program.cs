namespace LotteryTry2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] playerTickets = PurchaseTickets(0, 50);
            int totalAmount = CompareTickets(playerTickets, WinningNumbers());
            Console.WriteLine($"Antal rätt lotter: {totalAmount}");
        }

        static int[] PurchaseTickets(int min, int max)
        {
            Console.WriteLine("Du ska få köpa max 5st lotter. Skriv in vilka nummer mellan 1-50 du vill ha, skriv 0 ifall du är nöjd med antal lotter");

            int[] chosenNumbers = new int[5];
            int i = 0;

            //Loop som sätter användarens nummer i en array
            while (i < 5)
            {
                int numberFromUser;
                while (!int.TryParse(Console.ReadLine(), out numberFromUser) || numberFromUser < min || numberFromUser > max)
                {
                    Console.WriteLine("Du måste skriva ett heltal mellan 1-50");
                }
                chosenNumbers[i] = numberFromUser;
                i++;

                if (numberFromUser == 0)
                {
                    break;
                }
            }
            return chosenNumbers;
        }

        static int[] WinningNumbers()
        {
            int[] luckyNumbers = new int[3];

            //Loop som skriver in random tal i en array
            for (int i = 0; i < 3; i++)
            {
                Random random = new Random();
                int randomNumber = random.Next(1, 51);
                luckyNumbers[i] = randomNumber;
            }

            return luckyNumbers;
        }

        static int CompareTickets(int[] tickets, int[] winningNumbers)
        {
            int amount = 0;
            foreach (int ticket in tickets)
            {
                foreach (int winningNumber in winningNumbers)
                {
                    if (ticket == winningNumber)
                    {
                        amount++;
                    }
                }
            }
            return amount;
        }
    }
}
