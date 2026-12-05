while (true)
{
    NpcTypes userchoice = InitialMenu.AskType(); //Variável userchoice, do tipo NpcTypes, é igual ao método do tipo/classe InitialMenu de nome AskType.
    Console.WriteLine($"\n-------------------------\nVocê escolheu: {userchoice}\n-------------------------\n"); //Basicamente, estou salvando na variável userchoice (enum) a operação da função AskType().

    PrimaryAttributes PA = PrimaryAttributesGenerator.Generate(userchoice); //Uma variável PA (PrimaryAttributes) que chama a função Generate(Parâmetros - > userchoice).
    SecondaryAttributes SA = SecondaryAttributesGenerator.Generate(userchoice);

    Console.WriteLine($"{PA.ShowAttributes()}"); //Chama a função ShowAttributes.
    Console.WriteLine($"{SA.ShowAttributes()}");

    while (true)
    {

        Console.WriteLine("\n-------------------------\n1 - Criar nova ficha\n2 - Fechar programa\n-------------------------");
        string? option = Console.ReadLine();

        if (option == "1")
        {
            break;
        }

        if (option == "2")
        {
            return;
        }

        else
        {
            Console.WriteLine("\nEscolha dentre as opções.");
        }
    }
    
}

