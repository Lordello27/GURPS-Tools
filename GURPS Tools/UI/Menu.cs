class InitialMenu
{
    public static NpcTypes AskType() //método público, estático, do tipo NpcTypes com nome AskType.
    {
        int choice;

        while (true)
        {
            Console.WriteLine("Escolha, digitando o número correspondente, entre as opções para NPC:\n1 - Weak\n2 - Average\n3 - Strong\n");
            
            string? usertype = Console.ReadLine();
            if (int.TryParse(usertype, out choice) && Enum.IsDefined(typeof(NpcTypes), choice)) //conferir se é int e se tá dentro do enum NpcTypes.cs
            {
                return (NpcTypes)choice; //TypeCast para converter int em enum. A função retorna o enum.
            }
            Console.WriteLine("\nPor favor, escolha somente o número das opções\n");
        }

        
    }

}

//Como o método é estático, não preciso criar um objeto antes para chamá-lo.
//Se não fosse static, seria objeto.Método(parâmetro)
//Como é static, fica classe/tipo.Método(parâmetro)