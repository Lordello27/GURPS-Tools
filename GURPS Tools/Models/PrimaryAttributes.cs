class PrimaryAttributes
{
    public int HP { get; set; }
    public int FP { get; set; }
    public int ST { get; set; }
    public int DX { get; set; }
    public int IQ { get; set; }
    public int HT { get; set; }

    public PrimaryAttributes(int hp, int fp, int st, int dx, int iq, int ht)
    {
        HP = hp;
        FP = fp;
        ST = st;
        DX = dx;
        IQ = iq;
        HT = ht;
    }
}

