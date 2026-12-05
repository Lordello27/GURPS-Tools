class SecondaryAttributesGenerator //Se eu quiser ler o que coisa faz, leia o PrimaryAttributesGenerator.cs
{
    public static SecondaryAttributes Generate(NpcTypes type) 
    {
        int min;
        int max;
        if (type == NpcTypes.Weak)
        {
             min = 6;
             max = 10;
        }

        else if (type == NpcTypes.Average)
        {
            min = 8;
            max = 12;
        }

        else //Esse 'else' é temporário, pois eu posso adicionar mais opções de NpcTypes.
        {
            min = 10;
            max = 14;
        }
            int will = RollInRange(min, max);
            int perception = RollInRange(min, max);
            int vision = RollInRange(min, max);
            int hearing = RollInRange(min, max);
            int taste = RollInRange(min, max);
            int smell = RollInRange(min, max);
            int touch = RollInRange(min, max);
        return new SecondaryAttributes(will, perception, vision, hearing, taste, smell, touch);
    } 
    private static int RollInRange(int min, int max)
    {
        return Random.Shared.Next(min, max + 1);
    }
}
