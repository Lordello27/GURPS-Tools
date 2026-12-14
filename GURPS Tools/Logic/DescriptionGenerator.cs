class DescriptionGenerator
{
    public static readonly string[] japanesewoman = {"Sakura", "Hana", "Mizuki", "Yuki", "Akari", "Sayuri", "Naomi", "Megumi", "Himari", "Rin", "Yuna", "Rina", "Chihiro", "Mirai", "Mayumi", "Harumi", "Akemi", "Mahina", "Ayumi", "Misaki", "Natsuki", "Sachiko", "Mei", "Riko", "Hina", "Yoshiko", "Emi", "Mio", "Mina", "Mikuru", "Kobayashi", "Kumi", "Hanasaki"};
    public static readonly string[] organizations = {"(None for now)"};
    public static readonly string[] gender = {"Female", "Male"};
    public static readonly string[] hair = {"Black", "Red", "White", "Purple", "Blonde", "Brown", "Soft Black", "Dark Brown", "Chestnut Brown", "Copper", "Ginger", "Golden", "Golden Blond", "Ash Blond", "Platinum", "Grey", "Light Brown", "Platinum Blonde"};
    public static readonly string[] eyes = {"Black", "Brown", "Blue", "Red", "Green", "Purple", "Yellow"};
    public static readonly string[] skin = {"White", "Black", "Brown"};
    public static readonly string[] hand = {"Right-Handed", "Left-Handed"};
    
    public static string NameSelector(NameTypes nameType)
    {
        if (nameType == NameTypes.JapaneseWoman)
        {
            int arraySize = japanesewoman.Length;
            int arrayLocation = Random.Shared.Next(0, arraySize);

            string nameChoice = japanesewoman[arrayLocation];
            return nameChoice;
        }
        else if (nameType == NameTypes.JapaneseMan)
        {
           Console.WriteLine("Test");
           return "test";
        }
        else if (nameType == NameTypes.EnglishWoman)
        {
            Console.WriteLine("Test");
            return "test";
        }
        else if (nameType == NameTypes.EnglishMan)
        {
            Console.WriteLine("Test");
            return "test";
        }
        else if (nameType == NameTypes.RussianWoman)
        {
            Console.WriteLine("Test");
            return "test";
        }
        else if (nameType == NameTypes.RussianMan)
        {
            Console.WriteLine("Test");
            return "test";
        }
        else if (nameType == NameTypes.MedievalWoman)
        {
            Console.WriteLine("Test");
            return "test";
        }
        else
        {
            Console.WriteLine("Test");
            return "test";
        }
    }
    public static string OrganizationSelector()
    {
        int arraySize = organizations.Length;
        int arrayLocation = Random.Shared.Next(0, arraySize);

        string organizationChoice = organizations[arrayLocation];
        return organizationChoice;
    }
    public static string GenderSelector()
    {
        //modificar isso daqui com um if para coincidir com os nomes.

        string genderChoice = gender[0];
        return genderChoice;
    }
    public static int AgeSelector(AgeTypes ageType)
    {
        if (ageType == AgeTypes.Young)
        {
            int age = Random.Shared.Next(14, 18 + 1); //Pegando uma idade aleatória. Note que o + 1 é necessário para retornar no máximo 18.
            return age;
        }
        else if (ageType == AgeTypes.YoungAdult)
        {
            int age = Random.Shared.Next(19, 29 + 1);
            return age;
        }
        else if (ageType == AgeTypes.Adult)
        {
            int age = Random.Shared.Next(30, 49 + 1);
            return age;
        }
        else //Old
        {
            int age = Random.Shared.Next(50, 75 + 1);
            return age;
        }
    }
    public static int HeightSelector(HeightTypes heightType)
    {
        if (heightType == HeightTypes.Small)
        {
            int height = Random.Shared.Next(140, 160 + 1);
            return height;
        }
        else if (heightType == HeightTypes.Average)
        {
            int height = Random.Shared.Next(161, 180 + 1);
            return height;
        }
        else //Big
        {
            int height = Random.Shared.Next(181, 190 + 1);
            return height;
        }
    }
    public static int WeightSelector(WeightTypes weightType)
    {
        if (weightType == WeightTypes.Slim)
        {
            int weight = Random.Shared.Next(30, 45 + 1);
            return weight;
        }
        else if (weightType == WeightTypes.Average)
        {
            int weight = Random.Shared.Next(46, 67 + 1);
            return weight;
        }
        else //Fat
        {
            int weight = Random.Shared.Next(68, 90);
            return weight;
        }
    }
    public static string HairSelector()
    {
        int arraySize = hair.Length;
        int arrayLocation = Random.Shared.Next(0, arraySize);

        string hairChoice = hair[arrayLocation];
        return hairChoice;
    }
    public static string EyesSelector()
    {
        int arraySize = eyes.Length;
        int arrayLocation = Random.Shared.Next(0, arraySize);

        string eyesChoice = eyes[arrayLocation];
        return eyesChoice;
    }
    public static string SkinSelector()
    {
        int arraySize = skin.Length;
        int arrayLocation = Random.Shared.Next(0, arraySize);

        string skinChoice = skin[arrayLocation];
        return skinChoice;
    }
    public static string HandSelector()
    {
        int arrayLocation = Random.Shared.Next(0, hand.Length);

        string handChoice = hand[arrayLocation];
        return handChoice;
    }
    public static Description Generate(NameTypes nameType, AgeTypes ageType, HeightTypes heightTypes, WeightTypes weightTypes) //Esse método vai pegar todos os returns dos métodos acima e criar um novo objeto da Classe Description, com todas as propriedades definidas pelo Constructor.
    {
        string name = DescriptionGenerator.NameSelector(nameType);
        string organization = DescriptionGenerator.OrganizationSelector();
        string gender = DescriptionGenerator.GenderSelector();
        int age = DescriptionGenerator.AgeSelector(ageType);
        int height = DescriptionGenerator.HeightSelector(heightTypes);
        int weight = DescriptionGenerator.WeightSelector(weightTypes);
        string hair = DescriptionGenerator.HairSelector();
        string eyes = DescriptionGenerator.EyesSelector();
        string skin = DescriptionGenerator.SkinSelector();
        string hand = DescriptionGenerator.HandSelector();

        return new Description(name, organization, gender, age, height, weight, hair, eyes, skin, hand);
    }



    public static int japanesewomanArraySizeFinder()
    {
         int arraysize = japanesewoman.Length;
         return arraysize;
    }
}
//TODO modificar o método para funcionar para todas as descrições (o método de pegar o array size)