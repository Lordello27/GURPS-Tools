// Console.WriteLine($"{DescriptionGenerator.japanesewomanArraySizeFinder()}"); //Provisório, só pra ver o tamanho das Arrays de nomes.
// Console.WriteLine($"{DescriptionGenerator.NameSelector()}");
// Console.WriteLine($"{DescriptionGenerator.GenderSelector()}");
// Console.WriteLine($"{DescriptionGenerator.HairSelector()}");
// Console.WriteLine($"{DescriptionGenerator.HandSelector()}");
while (true)
{
    NpcTypes userchoiceNPCTypes = InitialMenu.AskNPCType(); //Variável userchoiceNPCTypes, do tipo NpcTypes, é igual ao método do tipo/classe InitialMenu de nome AskType.
    Console.WriteLine($"\n-------------------------\nYou have chosen: {userchoiceNPCTypes}\n-------------------------\n"); //Basicamente, estou salvando na variável userchoiceNPCTypes (enum) a operação da função AskType().
    NameTypes userchoiceNameTypes = InitialMenu.AskNPCNameTypes();
    Console.WriteLine($"\n-------------------------\nYou have chosen: {userchoiceNameTypes}\n-------------------------\n");

    PrimaryAttributes PA = PrimaryAttributesGenerator.Generate(userchoiceNPCTypes); //Uma variável PA (PrimaryAttributes) que chama a função Generate(Parâmetros - > userchoiceNPCTypes).
    SecondaryAttributes SA = SecondaryAttributesGenerator.Generate(userchoiceNPCTypes);
    Description DG = DescriptionGenerator.Generate(userchoiceNameTypes);

    Console.WriteLine($"{PA.ShowAttributes()}"); //Chama a função ShowAttributes.
    Console.WriteLine($"{SA.ShowAttributes()}");
    Console.WriteLine($"{DG.ShowAttributes()}");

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
