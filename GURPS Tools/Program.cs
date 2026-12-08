// Console.WriteLine($"{DescriptionGenerator.japanesewomanArraySizeFinder()}"); //Provisório, só pra ver o tamanho das Arrays de nomes.
// Console.WriteLine($"{DescriptionGenerator.NameSelector()}");
// Console.WriteLine($"{DescriptionGenerator.GenderSelector()}");
// Console.WriteLine($"{DescriptionGenerator.HairSelector()}");
// Console.WriteLine($"{DescriptionGenerator.HandSelector()}");
while (true)
{
    NpcTypes userChoiceNPCTypes = InitialMenu.AskNPCType(); //Variável userchoiceNPCTypes, do tipo NpcTypes, é igual ao método do tipo/classe InitialMenu de nome AskType.
    Console.WriteLine($"\n-------------------------\nYou have chosen: {userChoiceNPCTypes}\n-------------------------\n"); //Basicamente, estou salvando na variável userchoiceNPCTypes (enum) a operação da função AskType().
    NameTypes userChoiceNameTypes = InitialMenu.AskNPCNameType();
    Console.WriteLine($"\n-------------------------\nYou have chosen: {userChoiceNameTypes}\n-------------------------\n");
    AgeTypes userChoiceAgeTypes = InitialMenu.AskNPCAgeType();
    Console.WriteLine($"\n-------------------------\nYou have chosen: {userChoiceAgeTypes}\n-------------------------\n");
    HeightTypes userChoiceHeightTypes = InitialMenu.AskNPCHeightType();
    Console.WriteLine($"\n-------------------------\nYou have chosen: {userChoiceHeightTypes}\n-------------------------\n");
    WeightTypes userChoiceWeightTypes = InitialMenu.AskNPCWeightType();
    Console.WriteLine($"\n-------------------------\nYou have chosen: {userChoiceWeightTypes}\n-------------------------\n");

    PrimaryAttributes PA = PrimaryAttributesGenerator.Generate(userChoiceNPCTypes); //Uma variável PA (PrimaryAttributes) que chama a função Generate(Parâmetros - > userchoiceNPCTypes).
    SecondaryAttributes SA = SecondaryAttributesGenerator.Generate(userChoiceNPCTypes);
    Description DG = DescriptionGenerator.Generate(userChoiceNameTypes, userChoiceAgeTypes, userChoiceHeightTypes, userChoiceWeightTypes);

    Console.WriteLine(DG.ShowAttributes()); //Chama a função ShowAttributes.
    Console.WriteLine(PA.ShowAttributes());
    Console.WriteLine(SA.ShowAttributes());
    
    while (true)
    {

        Console.WriteLine("\n-------------------------\n1 - Create new character sheet\n2 - Close program\n-------------------------");
        string? option = Console.ReadLine();

        if (option == "1")
        {
            break;
        }

        else if (option == "2")
        {
            return;
        }

        else
        {
            Console.WriteLine("\nPlease select one of the valid options.\n");
        }
    }
}
