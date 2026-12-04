class PrimaryAttributesGenerator
{
    public static PrimaryAttributes Generate(NpcTypes type)  //Métodos costumam ser verbos, por isso 'generate'.
    {
        int min;
        int max;
        if (type == NpcTypes.Weak)
        {
             min = 6;
             max = 10;
        }

        else if (type == NpcTypes.Average)
        {
            min = 8;
            max = 12;
        }

        else //Esse 'else' é temporário, pois eu posso adicionar mais opções de NpcTypes.
        {
            min = 10;
            max = 14;
        }
            int hp = RollInRange(min + 1, max);
            int fp = RollInRange(min + 1, max);
            int st = RollInRange(min, max);
            int dx = RollInRange(min, max);
            int iq = RollInRange(min, max);
            int ht = RollInRange(min, max);
        return new PrimaryAttributes(hp, fp, st, dx, iq, ht);
    } 
    private static int RollInRange(int min, int max)
    {
        return Random.Shared.Next(min, max + 1);
    }
}

//Estou criando um método chamado Generate, ele recebe tipo NpcTypes (do arquivo NpcTypes), com nome da variável type, 
// é público e estático, e devolverá um objeto da classe PrimaryAttributes (tipo PrimaryAttributes)

//Quando escrevo return new... estou de fato criando o objeto dessa classe PrimaryAttributes, 
// usando o construtor do arquivo PrimaryAttributes.cs.

//Uma classe que eu crio vira um tipo novo, e podem ser usadas em quaisquer lugares onde int, string etc seriam usados.
//Interessante.

//Outra anotação: não foi necessário criar uma variável para dar nome ao objeto que criei, ex:
//PrimaryAttributes attributes = new PrimaryAttributes(hp, fp, st, dx, iq, ht);
//Isso se deve ao fato de que já criei o objeto com new, mas não precisei dar nome. Objetos criados na memória assim não
// têm nome, apenas um tipo (classe PrimaryAttributes) e um endereço na memória.