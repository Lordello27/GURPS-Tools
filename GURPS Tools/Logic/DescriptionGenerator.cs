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
    public static string NameSelector()
    {
        int arraysize = japanesewoman.Length;
        int arraylocation = Random.Shared.Next(0, arraysize);

        string namechoice = japanesewoman[arraylocation];
        return namechoice;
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
        int arraylocation = Random.Shared.Next(0, 1);

        string handchoice = hand[arraylocation];
        return handchoice;
    }
    public static Description Generate() //Esse método vai pegar todos os returns dos métodos acima e criar um novo objeto da Classe Description, com todas as propriedades definidas pelo Constructor.
    {
        string name = DescriptionGenerator.NameSelector();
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