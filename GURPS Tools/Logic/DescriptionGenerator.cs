class DescriptionGenerator
{
    public static readonly string[] japanesewoman = {"Sakura", "Hana", "Mizuki", "Yuki", "Akari", "Sayuri", "Naomi", "Megumi", "Himari", "Rin", "Yuna", "Rina", "Chihiro", "Mirai", "Mayumi", "Harumi", "Akemi", "Mahina", "Ayumi", "Misaki", "Natsuki", "Sachiko", "Mei", "Riko", "Hina", "Yoshiko", "Emi", "Mio", "Mina"};
    public static readonly string[] organizations = {};
    public static readonly string[] gender = {"Female", "Male"};
    //TODO age, height, weight
    public static readonly string[] hair = {"Black", "Red", "White", "Purple", "Blonde", "Brown", "Soft Black", "Dark Brown", "Chestnut Brown", "Copper", "Ginger", "Golden", "Golden Blond", "Ash Blond", "Platinum", "Grey", "Light Brown", "Platinum Blonde"};
    public static readonly string[] eyes = {};
    public static readonly string[] skin = {};
    public static readonly string[] hand = {"Right-Handed", "Left-Handed"};
    public static string NameSelector()
    {
        int arraysize = japanesewoman.Length;
        int arraylocation = Random.Shared.Next(0, arraysize);

        string namechoice = japanesewoman[arraylocation];
        return namechoice;
    }
    public static string GenderSelector()
    {
        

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
    public static string HandSelector()
    {
        int arraylocation = Random.Shared.Next(0, 1);

        string handchoice = hand[arraylocation];
        return handchoice;
    }




    public static int japanesewomanArraySizeFinder()
    {
         int arraysize = japanesewoman.Length;
         return arraysize;
    }
}



//TODO modificar o método para funcionar para todas as descrições (o método de pegar o array size)