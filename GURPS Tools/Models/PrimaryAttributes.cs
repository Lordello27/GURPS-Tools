class PrimaryAttributes //O molde.
{
    public int HP { get; set; } //Tudo aqui são propriedades (dados) que objetos criados com esse molde vão ter.
    public int FP { get; set; } //get e set -> permite ler, permite alterar.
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

