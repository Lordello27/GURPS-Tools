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

    public string ShowAttributes() // Método para exibir uma Array.
    {
        return $"\nSecondary Attributes:\n\nWill: {Will,2}\tPerception: {Perception,2}\nVision: {Vision,2}\tHearing: {Hearing,2}\nTaste: {Taste,2}\tSmell: {Smell,2}\nTouch: {Touch,2}";
    }
}