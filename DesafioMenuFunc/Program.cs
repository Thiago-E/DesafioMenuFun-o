/*Baseado no código que o professor explicou na sala de aula, exemplo abaixo, você deverá criar uma função para cada opção, conforme explicado no review de funções. 

você deve criar um novo programa chamado DesafioMenuFuncao - no final você deve criar um repositório apenas com este desafio e postar o link aqui na atividade.

CÓDIGO BASE*/


Console.Clear();//limpa tela
Console.WriteLine($"Digite seu nome:");//pede o nome do usuário
string nomeUsuario = Console.ReadLine();//guarda o nome na variável
Cumprimento(nomeUsuario);//chama a função e passa o nome

int opcao = -1;


void funçãoOpção1 (String text)
{
Console.WriteLine(text);
};

void funçãoOpção2 (String text)
{
Console.WriteLine(text);
};

void funçãoOpção3 (String text)
{
Console.WriteLine(text);
};

void funçãoOpção4 (String text)
{
Console.WriteLine(text);
};

void funçãoOpção0 (String text)
{
Console.WriteLine(text);
};

void funçãoOpçãoInvalida (String text)
{
Console.WriteLine(text);
};



do
{//todo o programa aqui dentro
 //desenha um menu de opções
    Console.WriteLine("Escolha uma opção no menu abaixo:");
    Console.WriteLine(" 1 - Coxinha");
    Console.WriteLine(" 2 - Pastel");
    Console.WriteLine(" 3 - Caldo de Cana");
    Console.WriteLine(" 4 - Bolo de Chocolate");
    Console.WriteLine(" 0 - Sair");
    //captura a opção do usuário
    opcao = int.Parse(Console.ReadLine());

    //escolhe a opção indicada pelo usuário
    switch (opcao)
    {
        case 1:
            funçãoOpção1($"Você escolheu a opção 1 - Coxinha {opcao * 2}");
            Console.WriteLine();
            break;
        case 2:
            funçãoOpção2($"Você escolheu a opção 2 - Pastel");
            Console.WriteLine();
            break;
        case 3:
            Saudacao();
            funçãoOpção3($"Você escolheu a opção 3 - Caldo de Cana");
            Console.WriteLine();
            break;

        case 4:
            funçãoOpção4($"Você escolheu a opção 4 - Bolo de Chocolate");
            Console.WriteLine();
            break;
        case 0:
            funçãoOpção0($"Você escolheu sair - Obrigado por usar o programa");
            Console.WriteLine();
            break;
        default:
            funçãoOpçãoInvalida($"Não temos esta opção {opcao} !!");
            Console.WriteLine();
            break;
    }

} while (opcao != 0);

Console.Clear();
Console.WriteLine($"FIM DO PROGRAMA");



// tipoDeDado Nome (parâmetros){corpo}

void Saudacao()
{
Console.WriteLine("Olá, Meu amigo :)");
}

void Cumprimento(string n)
{
Console.WriteLine($"Olá, {n}");
}