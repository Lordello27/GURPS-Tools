class InitialMenu
{
    public static NpcTypes AskNPCType() //método público, estático, do tipo NpcTypes com nome AskType.
    {
        int choice;

        while (true)
        {
            Console.WriteLine("Choose between these NPC options by typing their number:\n1 - Weak\n2 - Average\n3 - Strong\n");
            
            string? usertype = Console.ReadLine();
            if (int.TryParse(usertype, out choice) && Enum.IsDefined(typeof(NpcTypes), choice)) //conferir se é int e se tá dentro do enum NpcTypes.cs
            {
                return (NpcTypes)choice; //TypeCast para converter int em enum. A função retorna o enum.
            }
            Console.WriteLine("\nPlease select one of the valid options.\n");
        }
    }
    public static NameTypes AskNPCNameType()
    {
        int choice;

        while (true)
        {
            Console.WriteLine("Choose between these names options by typing their number:\n1 - Japanese Woman\n2 - Japanese Man\n3 - English Woman\n4 - English Man\n5 - Russian Woman\n6 - Russian Man\n7 - Medieval Woman\n8 - Medieval Man\n");
            
            string? usertype = Console.ReadLine();
            if (int.TryParse(usertype, out choice) && Enum.IsDefined(typeof(NameTypes), choice))
            {
                return (NameTypes)choice;
            }
            Console.WriteLine("\nPlease select one of the valid options.\n");
        }
    }
    public static AgeTypes AskNPCAgeType()
    {
        int choice;

        while (true)
        {
            Console.WriteLine("Choose between these age group options by typing their number:\n1 - Young\n2 - Young Adult\n3 - Adult\n4 - Old Adult\n");
            
            string? usertype = Console.ReadLine();
            if (int.TryParse(usertype, out choice) && Enum.IsDefined(typeof(AgeTypes), choice))
            {
                return (AgeTypes)choice;
            }
            Console.WriteLine("\nPlease select one of the valid options.\n");
        }
    }
    public static HeightTypes AskNPCHeightType()
    {
        int choice;

        while (true)
        {
            Console.WriteLine("Choose between these height group options by typing their number:\n1 - Small\n2 - Average\n3 - Big\n");
            
            string? usertype = Console.ReadLine();
            if (int.TryParse(usertype, out choice) && Enum.IsDefined(typeof(HeightTypes), choice))
            {
                return (HeightTypes)choice;
            }
            Console.WriteLine("\nPlease select one of the valid options.\n");
        }
    }
    public static WeightTypes AskNPCWeightType()
    {
        int choice;

        while (true)
        {
            Console.WriteLine("Choose between these weight group options by typing their number:\n1 - Slim\n2 - Average\n3 - Fat\n");
            
            string? usertype = Console.ReadLine();
            if (int.TryParse(usertype, out choice) && Enum.IsDefined(typeof(WeightTypes), choice))
            {
                return (WeightTypes)choice;
            }
            Console.WriteLine("\nPlease select one of the valid options.\n");
        }
    }
}

//Como o método é estático, não preciso criar um objeto antes para chamá-lo.
//Se não fosse static, seria objeto.Método(parâmetro)
//Como é static, fica classe/tipo.Método(parâmetro)