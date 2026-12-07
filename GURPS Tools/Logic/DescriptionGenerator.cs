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
    public static string NameSelector(NameTypes type)
    {
        if (type == NameTypes.JapaneseWoman)
        {
            int arraysize = japanesewoman.Length;
            int arraylocation = Random.Shared.Next(0, arraysize);

            string namechoice = japanesewoman[arraylocation];
            return namechoice;
        }
        else if (type == NameTypes.JapaneseMan)
        {
           Console.WriteLine("Test");
           return "test";
        }
        else if (type == NameTypes.EnglishWoman)
        {
            Console.WriteLine("Test");
            return "test";
        }
        else if (type == NameTypes.EnglishMan)
        {
            Console.WriteLine("Test");
            return "test";
        }
        else if (type == NameTypes.RussianWoman)
        {
            Console.WriteLine("Test");
            return "test";
        }
        else if (type == NameTypes.RussianMan)
        {
            Console.WriteLine("Test");
            return "test";
        }
        else if (type == NameTypes.MedievalWoman)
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
        int arraysize = organizations.Length;
        int arraylocation = Random.Shared.Next(0, arraysize);

        string organizationchoice = organizations[arraylocation];
        return organizationchoice;
    }
    public static string GenderSelector()
    {
        //modificar isso daqui com um if para coincidir com os nomes.

        string genderchoice = gender[0];
        return genderchoice;
    }
    public static string HairSelector()
    {
        int arraysize = hair.Length;
        int arraylocation = Random.Shared.Next(0, arraysize);

        string hairchoice = hair[arraylocation];
        return hairchoice;
    }
    public static string EyesSelector()
    {
        int arraysize = eyes.Length;
        int arraylocation = Random.Shared.Next(0, arraysize);

        string eyeschoice = eyes[arraylocation];
        return eyeschoice;
    }
    public static string SkinSelector()
    {
        int arraysize = skin.Length;
        int arraylocation = Random.Shared.Next(0, arraysize);

        string skinchoice = skin[arraylocation];
        return skinchoice;
    }
    public static string HandSelector()
    {
        int arraylocation = Random.Shared.Next(0, hand.Length);

        string handchoice = hand[arraylocation];
        return handchoice;
    }
    public static Description Generate(NameTypes type) //Esse método vai pegar todos os returns dos métodos acima e criar um novo objeto da Classe Description, com todas as propriedades definidas pelo Constructor.
    {
        string name = DescriptionGenerator.NameSelector(type);
        string organization = DescriptionGenerator.OrganizationSelector();
        string gender = DescriptionGenerator.GenderSelector();
        string age = "agetest"; //TODO mudar para int.
        string height = "heighttest"; //TODO mudar para double.
        string weight = "weighttest"; //TODO mudar para double.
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