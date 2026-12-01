class SecondaryAttributes
{
    public int Will { get; set; }
    public int Perception { get; set; }
    public int Vision { get; set; }
    public int Hearing { get; set; }
    public int Taste { get; set; }
    public int Smell { get; set; }
    public int Touch { get; set; }

    public SecondaryAttributes(int will, int perception, int vision, int hearing, int taste, int smell, int touch)
    {
        Will = will;
        Perception = perception;
        Vision = vision;
        Hearing = hearing;
        Taste = taste;
        Smell = smell;
        Touch = touch;
    }
}