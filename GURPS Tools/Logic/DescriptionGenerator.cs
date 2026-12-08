class DescriptionGenerator
{
    public static readonly string[] japanesewoman = {"Sakura", "Hana", "Mizuki", "Yuki", "Akari", "Sayuri", "Naomi", "Megumi", "Himari", "Rin", "Yuna", "Rina", "Chihiro", "Mirai", "Mayumi", "Harumi", "Akemi", "Mahina", "Ayumi", "Misaki", "Natsuki", "Sachiko", "Mei", "Riko", "Hina", "Yoshiko", "Emi", "Mio", "Mina"};
    public static readonly string[] organizations = {"Test"};
    public static readonly string[] gender = {"Female", "Male"};
    //TODO age, height, weight
    public static readonly string[] hair = {"Black", "Red", "White", "Purple", "Blonde", "Brown", "Soft Black", "Dark Brown", "Chestnut Brown", "Copper", "Ginger", "Golden", "Golden Blond", "Ash Blond", "Platinum", "Grey", "Light Brown", "Platinum Blonde"};
    public static readonly string[] eyes = {"Test"};
    public static readonly string[] skin = {"Test"};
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
        else
        {
            int age = Random.Shared.Next(50, 75 + 1);
            return age;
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
    public static Description Generate(NameTypes nameType, AgeTypes ageType) //Esse método vai pegar todos os returns dos métodos acima e criar um novo objeto da Classe Description, com todas as propriedades definidas pelo Constructor.
    {
        string name = DescriptionGenerator.NameSelector(nameType);
        string organization = DescriptionGenerator.OrganizationSelector();
        string gender = DescriptionGenerator.GenderSelector();
        int age = DescriptionGenerator.AgeSelector(ageType);
        double height = 111;
        double weight = 111;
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