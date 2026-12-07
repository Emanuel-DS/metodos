using System;

class Exercicio6
{
    static int verificaQuadrante(double x, double y)
    {
        if (x > 0 && y > 0) return 1;
        if (x < 0 && y > 0) return 2;
        if (x < 0 && y < 0) return 3;
        if (x > 0 && y < 0) return 4;
        return 0; 
    }

    static void Main()
    {
        Console.Write("Informe o valor de X: ");
        double x = double.Parse(Console.ReadLine());
        Console.Write("Informe o valor de Y: ");
        double y = double.Parse(Console.ReadLine());

        int quadrante = verificaQuadrante(x, y);

        if (quadrante == 0)
            Console.WriteLine("A coordenada está sobre um dos eixos ou na origem");
        else
            Console.WriteLine($"A coordenada pertence ao {quadrante}º Quadrante");
    }
}
