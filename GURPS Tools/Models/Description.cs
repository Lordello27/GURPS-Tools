class Description
{
    public string Name { get; set; }
    public string Organization { get; set; }
    public string Gender { get; set; }
    public int Age { get; set; }
    public int Height { get; set; }
    public int Weight { get; set; }
    public string Hair { get; set; }
    public string Eyes { get; set; }
    public string Skin { get; set; }
    public string Hand { get; set; }
    public Description(string name, string organization, string gender, int age, int height, int weight, string hair, string eyes, string skin, string hand)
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
    public string ShowAttributes() // Método para exibir uma Array.
    {
    return $"Your character has been generated:\n\nDescription:\n\nName: {Name,2}\tOrganization: {Organization,2}\nGender: {Gender,2}\tAge: {Age,2}\nHeight (cm): {Height,2}\tWeight (kg): {Weight,2}\nHair: {Hair,2}\tEyes: {Eyes,2}\nSkin: {Skin,2}\nHand: {Hand,2}";
    }
}