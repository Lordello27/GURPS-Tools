Console.WriteLine($"{DescriptionGenerator.japanesewomanArraySizeFinder()}"); //Provisório, só pra ver o tamanho das Arrays de nomes.
Console.WriteLine($"{DescriptionGenerator.NameSelector()}");
Console.WriteLine($"{DescriptionGenerator.GenderSelector()}");
Console.WriteLine($"{DescriptionGenerator.HairSelector()}");
Console.WriteLine($"{DescriptionGenerator.HandSelector()}");
while (true)
{
    NpcTypes userchoice = InitialMenu.AskType(); //Variável userchoice, do tipo NpcTypes, é igual ao método do tipo/classe InitialMenu de nome AskType.
    Console.WriteLine($"\n-------------------------\nYou have chosen: {userchoice}\n-------------------------\n"); //Basicamente, estou salvando na variável userchoice (enum) a operação da função AskType().

    PrimaryAttributes PA = PrimaryAttributesGenerator.Generate(userchoice); //Uma variável PA (PrimaryAttributes) que chama a função Generate(Parâmetros - > userchoice).
    SecondaryAttributes SA = SecondaryAttributesGenerator.Generate(userchoice);

    Console.WriteLine($"{PA.ShowAttributes()}"); //Chama a função ShowAttributes.
    Console.WriteLine($"{SA.ShowAttributes()}");

    while (true)
    {

        Console.WriteLine("\n-------------------------\n1 - Create new character sheet\n2 - Close program\n-------------------------");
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
            Console.WriteLine("\nPlease select one of the valid options.\n");
        }
    }
}
