class Description
{
    public string Name { get; set; }
    public string Organization { get; set; }
    public string Gender { get; set; }
    public string Age { get; set; }
    public string Height { get; set; }
    public string Weight { get; set; }
    public string Hair { get; set; }
    public string Eyes { get; set; }
    public string Skin { get; set; }
    public string Hand { get; set; }
    public Description(string name, string organization, string gender, string age, string height, string weight, string hair, string eyes, string skin, string hand)
    {
        Name = name;
        Organization = organization;
        Gender = gender;
        Age = age;
        Height = height;
        Weight = weight;
        Hair = hair;
        Eyes = eyes;
        Skin = skin;
        Hand = hand;
    }
}