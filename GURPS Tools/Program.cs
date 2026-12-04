NpcTypes userchoice = InitialMenu.AskType(); //Variável userchoice, do tipo NpcTypes, é igual ao método do tipo/classe InitialMenu de nome AskType.
Console.WriteLine($"--------------------\nVocê escolheu: {userchoice}\n--------------------"); //Basicamente, estou salvando na variável userchoice (enum) a operação da função AskType().

PrimaryAttributes PA = PrimaryAttributesGenerator.Generate(userchoice); //Uma variável PA (PrimaryAttributes) que chama a função Generate(Parâmetros - > userchoice).

Console.WriteLine($"{PA.ShowAttributes()}"); //Chama a função ShowAttributes.

Console.ReadLine();