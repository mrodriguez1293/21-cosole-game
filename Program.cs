int playerScore = 0;
int dealerScore = 0;

string playerName = "";
const string DealerName = "Dealer";

string playerChoice = "";

System.Random random = new System.Random();


Console.WriteLine("Bienvenido al 21 del C A S I N O");

Console.WriteLine("Instrucciones: El objetivo del juego es acercarse lo más posible a 21 sin pasarse. Si te pasas de 21, pierdes automáticamente. Si el dealer se pasa de 21, tú ganas automáticamente. Si ambos tienen el mismo puntaje, es un empate.");
Console.WriteLine("Para terminar el juego, escribe 'n' cuando se te pregunte si deseas tomar otra carta, de lo contrario, escribe 's' para tomar otra carta.");

Console.WriteLine("Ingrese su nombre:");
playerName = Console.ReadLine();
Console.WriteLine($"Hola, {playerName}!");

do
{
    Console.WriteLine("¿Desea tomar una carta? (s/n)");
    playerChoice = Console.ReadLine();

    switch (playerChoice.ToLower())
    {
        case "s":
            // Lógica para tomar una carta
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
