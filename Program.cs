int playerScore = 0;
int dealerScore = 0;

string playerName = "";
const string DealerName = "Dealer";

string playerChoice = "";

System.Random random = new System.Random();
int cardValue = 0;
int credits = 0;
bool gameOver = false;


Console.WriteLine("Bienvenido al 21 del C A S I N O");

Console.WriteLine("Instrucciones: El objetivo del juego es acercarse lo más posible a 21 sin pasarse. Si te pasas de 21, pierdes automáticamente. Si el dealer se pasa de 21, tú ganas automáticamente. Si ambos tienen el mismo puntaje, es un empate.");
Console.WriteLine("Para terminar el juego, escribe 'n' cuando se te pregunte si deseas tomar otra carta, de lo contrario, escribe 's' para tomar otra carta.");

Console.WriteLine("Ingrese su nombre:");
playerName = Console.ReadLine();
Console.WriteLine($"Hola, {playerName}!");

Console.WriteLine($"{playerName}, ¿cuántas vidas deseas jugar?");
credits = int.Parse(Console.ReadLine());

do
{
    Console.WriteLine("¿Desea tomar una carta? (s/n)");
    playerChoice = Console.ReadLine();

    switch (playerChoice.ToLower())
    {
        case "s":
            // Lógica para tomar una carta
            cardValue = random.Next(1, 12); // Genera un valor aleatorio entre 1 y 11
            playerScore += cardValue;
            Console.WriteLine($"{playerName} ha tomado una carta con valor {cardValue}. Su puntaje actual es {playerScore}.");

            if (playerScore > 21)
            {
                Console.WriteLine($"{playerName} se ha pasado de 21 con un puntaje de {playerScore}. ¡{DealerName} gana!");
                gameOver = true;
            }

            cardValue = random.Next(1, 12); // Genera un valor aleatorio entre 1 y 11
            dealerScore += cardValue;
            Console.WriteLine($"{DealerName} ha tomado una carta con valor {cardValue}. Su puntaje actual es {dealerScore}.");

            if (dealerScore > 21)
            {
                Console.WriteLine($"{DealerName} se ha pasado de 21 con un puntaje de {dealerScore}. ¡{playerName} gana!");
                gameOver = true;
            }

            if (playerScore == 21 && dealerScore == 21)
            {
                Console.WriteLine($"¡Empate! Ambos jugadores han alcanzado 21.");
                gameOver = true;
            }
            else if (playerScore == 21)
            {
                Console.WriteLine($"{playerName} ha alcanzado 21. ¡{playerName} gana!");
                gameOver = true;
            }
            else if (dealerScore == 21)
            {
                Console.WriteLine($"{DealerName} ha alcanzado 21. ¡{DealerName} gana!");
                gameOver = true;
            }

            if (gameOver)
            {
                credits--;
                Console.WriteLine($"Te quedan {credits} vidas.");
                if (credits <= 0)
                {
                    Console.WriteLine("El juego ha terminado. ¿Desea jugar de nuevo?");
                    if (Console.ReadLine().ToLower() == "s")
                    {
                        Console.WriteLine($"{playerName}, ¿cuántas vidas deseas jugar?");
                        credits = int.Parse(Console.ReadLine());

                        playerScore = 0;
                        dealerScore = 0;
                        gameOver = false;
                        Console.WriteLine("El juego ha sido reiniciado.");
                    }
                    else
                    {
                        Console.WriteLine($"Gracias por jugar, {playerName}! ¡Hasta la próxima!");
                        return;
                    }
                }
                else
                {
                    playerScore = 0;
                    dealerScore = 0;
                    gameOver = false;
                    Console.WriteLine("El juego ha sido reiniciado.");
                }
            }
            break;
        case "n":
            // Lógica para plantarse
            Console.WriteLine("Has decidido terminar el juego.");

            Console.WriteLine($"{playerName} tiene un puntaje de {playerScore}.");
            Console.WriteLine($"{DealerName} tiene un puntaje de {dealerScore}.");

            if (playerScore > dealerScore)
            {
                Console.WriteLine($"{playerName} gana el juego con un puntaje de {playerScore} sobre {dealerScore}!");
            }
            else
            {
                Console.WriteLine($"{DealerName} gana el juego con un puntaje de {dealerScore} sobre {playerScore}!");
            }
            break;
        default:
            Console.WriteLine("Opción no válida. Por favor, ingrese 's' para tomar una carta o 'n' para terminar.");
            playerChoice = "retry";
            break;
    }
} while (playerChoice.ToLower() == "s" || playerChoice.ToLower() == "retry");
