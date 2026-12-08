class PrimaryAttributes //O molde.
{
    public int HP { get; set; } //Tudo aqui são propriedades (dados) que objetos criados com esse molde vão ter.
    public int FP { get; set; } //get e set -> permite ler, permite alterar.
    public int ST { get; set; }
    public int DX { get; set; }
    public int IQ { get; set; }
    public int HT { get; set; }

    public PrimaryAttributes(int hp, int fp, int st, int dx, int iq, int ht) //O construtor é um tipo especial de método, 
    // com o mesmo nome da Classe, sem tipo de retorno, e é disparado automaticamente pelo new apenas uma vez na vida daquele
    // objeto.
    {
        HP = hp;
        FP = fp;
        ST = st;
        DX = dx;
        IQ = iq;
        HT = ht;
    }

    public string ShowAttributes() // Método para exibir uma Array.
    {
        return $"Your character has been generated:\nPrimary Attributes:\n\nHP: {HP,2}\tFP: {FP,2}\nST: {ST,2}\tDX: {DX,2}\nIQ: {IQ,2}\tHT: {HT,2}";
    }
}

//Se o método precisa dos dados de um objeto (HP, FP...), ele não pode ser static. O método não lê nem altera dados de nenhum objeto. Ele só recebe parâmetros e devolve um resultado.

//Se o método não depende de dados de nenhum objeto (como o Generate e o RollInRange), ele pode ser static. Cada objeto precisa ter seus próprios valores,
// diferentes dos outros (PA e PA2 com atributos diferentes).