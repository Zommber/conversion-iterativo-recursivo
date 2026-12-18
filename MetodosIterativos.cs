namespace RecursividadCSharp;

public static class MetodosIterativos
{
    public static long Factorial(int n)
    {
        if (n < 0 || n > 20) throw new ArgumentOutOfRangeException(nameof(n));
        long resultado = 1;
        for (int i = 2; i <= n; i++) resultado = checked(resultado * i);
        return resultado;
    }

    public static long Fibonacci(int n)
    {
        if (n < 0 || n > 92) throw new ArgumentOutOfRangeException(nameof(n));
        if (n == 0) return 0;
        long anterior = 0, actual = 1;
        for (int i = 2; i <= n; i++) (anterior, actual) = (actual, checked(anterior + actual));
        return actual;
    }

    public static int Suma(int[] valores)
    {
        int suma = 0;
        foreach (int valor in valores) suma = checked(suma + valor);
        return suma;
    }

    public static int Buscar(int[] valores, int objetivo)
    {
        for (int i = 0; i < valores.Length; i++) if (valores[i] == objetivo) return i;
        return -1;
    }

    public static List<string> Hanoi(int n)
    {
        if (n < 0 || n > 10) throw new ArgumentOutOfRangeException(nameof(n));
        var movimientos = new List<string>();
        var pendientes = new Stack<(int Discos, char Origen, char Auxiliar, char Destino, bool Mover)>();
        pendientes.Push((n, 'A', 'B', 'C', false));
        while (pendientes.Count > 0)
        {
            var paso = pendientes.Pop();
            if (paso.Mover) movimientos.Add($"{paso.Origen} → {paso.Destino}");
            else if (paso.Discos > 0)
            {
                pendientes.Push((paso.Discos - 1, paso.Auxiliar, paso.Origen, paso.Destino, false));
                pendientes.Push((1, paso.Origen, paso.Auxiliar, paso.Destino, true));
                pendientes.Push((paso.Discos - 1, paso.Origen, paso.Destino, paso.Auxiliar, false));
            }
        }
        return movimientos;
    }
}
