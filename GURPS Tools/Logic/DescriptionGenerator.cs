class DescriptionGenerator
{
    public static readonly string[] japanesewoman = {"Sakura", "Hana", "Mizuki", "Yuki", "Akari", "Sayuri", "Naomi", "Megumi", "Himari", "Rin", "Yuna", "Rina", "Chihiro", "Mirai", "Mayumi", "Harumi", "Akemi", "Mahina", "Ayumi", "Misaki", "Natsuki", "Sachiko", "Mei", "Riko", "Hina", "Yoshiko", "Emi", "Mio", "Mina"};
    
    public static string NameSelector()
    {

        int arraysize = japanesewoman.Length;
        int arraylocation = Random.Shared.Next(0, arraysize);

        string name = japanesewoman[arraylocation];
        return name;
    }

    public static int ArraySizeFinder()
    {
        int arraysize = japanesewoman.Length;
        return arraysize;
    }
}