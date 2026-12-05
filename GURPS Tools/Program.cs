NpcTypes userchoice = InitialMenu.AskType(); //Variável userchoice, do tipo NpcTypes, é igual ao método do tipo/classe InitialMenu de nome AskType.
Console.WriteLine($"\n-------------------------\nVocê escolheu: {userchoice}\n-------------------------\n"); //Basicamente, estou salvando na variável userchoice (enum) a operação da função AskType().

PrimaryAttributes PA = PrimaryAttributesGenerator.Generate(userchoice); //Uma variável PA (PrimaryAttributes) que chama a função Generate(Parâmetros - > userchoice).
SecondaryAttributes SA = SecondaryAttributesGenerator.Generate(userchoice);

Console.WriteLine($"{PA.ShowAttributes()}"); //Chama a função ShowAttributes.
Console.WriteLine($"{SA.ShowAttributes()}");

Console.WriteLine("\n-------------------------\nAperte qualquer tecla para fechar.\n-------------------------");
Console.ReadLine();