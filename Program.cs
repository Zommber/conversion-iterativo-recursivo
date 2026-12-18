using System.Diagnostics;

namespace RecursividadCSharp;

public static class Program
{
    private static readonly char[][] Laberinto =
    [
        "S..#.".ToCharArray(),
        "#.#..".ToCharArray(),
        "...#.".ToCharArray(),
        ".#...".ToCharArray(),
        "...#G".ToCharArray()
    ];

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("UNIDAD 2 - RECURSIVIDAD EN C#\n");
        Console.WriteLine($"Factorial(4) = {Factorial(4)}");
        Console.WriteLine($"Fibonacci(5) = {FibonacciMemo(5)}");
        Console.WriteLine($"Suma([2,4,1]) = {Suma(new[] { 2, 4, 1 })}");
        Console.WriteLine($"Buscar([8,3,5], 5) = índice {Buscar(new[] { 8, 3, 5 }, 5)}");
        var movimientos = Hanoi(2, 'A', 'B', 'C');
        Console.WriteLine($"Hanoi(2): {string.Join(", ", movimientos)} ({movimientos.Count} movimientos)");

        var sw = Stopwatch.StartNew();
        var resultado = ResolverLaberinto(Laberinto);
        sw.Stop();
        Console.WriteLine("\nLaberinto:");
        ImprimirLaberinto(Laberinto, resultado.Camino);
        Console.WriteLine($"Encontrado: {resultado.Encontrado}");
        Console.WriteLine($"Llamadas: {resultado.Llamadas}; profundidad máxima: {resultado.ProfundidadMaxima}");
        Console.WriteLine($"Tiempo observado: {sw.Elapsed.TotalMilliseconds:F4} ms (una ejecución; variable por equipo)");
    }

    // Caso base n=0; cada llamada disminuye n. Tiempo y pila: O(n).
    private static long Factorial(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n), "n debe ser >= 0");
        if (n == 0) return 1;
        checked { return n * Factorial(n - 1); }
    }

    // Fibonacci con memoización: casos base 0 y 1. Tiempo O(n), pila O(n).
    private static long FibonacciMemo(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n), "n debe ser >= 0");
        var memo = new Dictionary<int, long> { [0] = 0, [1] = 1 };
        return Calcular(n);
        long Calcular(int k)
        {
            if (memo.TryGetValue(k, out var valor)) return valor;
            checked { valor = Calcular(k - 1) + Calcular(k - 2); }
            memo[k] = valor;
            return valor;
        }
    }

    // Caso base: índice al final. Paso: avanzar una posición. O(n) tiempo y pila.
    private static int Suma(int[] arreglo, int indice = 0)
    {
        if (indice == arreglo.Length) return 0;
        return checked(arreglo[indice] + Suma(arreglo, indice + 1));
    }

    // Termina al encontrar valor o al alcanzar el final. O(n) tiempo y pila.
    private static int Buscar(int[] arreglo, int objetivo, int indice = 0)
    {
        if (indice == arreglo.Length) return -1;
        if (arreglo[indice] == objetivo) return indice;
        return Buscar(arreglo, objetivo, indice + 1);
    }

    // Hanoi: base n=0; dos subproblemas de n-1 y un movimiento. O(2^n).
    private static List<string> Hanoi(int n, char origen, char auxiliar, char destino)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        var movimientos = new List<string>();
        Mover(n, origen, auxiliar, destino);
        return movimientos;
        void Mover(int discos, char desde, char apoyo, char hasta)
        {
            if (discos == 0) return;
            Mover(discos - 1, desde, hasta, apoyo);
            movimientos.Add($"{desde}→{hasta}");
            Mover(discos - 1, apoyo, desde, hasta);
        }
    }

    private sealed record ResultadoLaberinto(bool Encontrado, List<(int Fila, int Columna)> Camino,
        int Llamadas, int ProfundidadMaxima);

    // DFS con backtracking. Cada celda se acepta una sola vez: O(R*C).
    private static ResultadoLaberinto ResolverLaberinto(char[][] mapa)
    {
        if (mapa.Length == 0 || mapa.Any(f => f.Length != mapa[0].Length))
            throw new ArgumentException("El mapa debe ser rectangular y no vacío.");
        var inicio = BuscarMarca('S');
        var meta = BuscarMarca('G');
        if (inicio is null || meta is null) throw new ArgumentException("El mapa requiere S y G.");
        var visitadas = new HashSet<(int, int)>();
        var camino = new List<(int, int)>();
        int llamadas = 0, profundidadMaxima = 0;

        bool Explorar(int fila, int columna, int profundidad)
        {
            llamadas++;
            profundidadMaxima = Math.Max(profundidadMaxima, profundidad);
            if (fila < 0 || fila >= mapa.Length || columna < 0 || columna >= mapa[0].Length) return false;
            if (mapa[fila][columna] == '#' || !visitadas.Add((fila, columna))) return false;
            camino.Add((fila, columna));
            if ((fila, columna) == meta.Value) return true; // base exitosa
            foreach (var (df, dc) in new[] { (0, 1), (1, 0), (0, -1), (-1, 0) })
                if (Explorar(fila + df, columna + dc, profundidad + 1)) return true;
            camino.RemoveAt(camino.Count - 1); // retroceso al callejón sin salida
            return false;                      // base sin solución en esta rama
        }

        var encontrado = Explorar(inicio.Value.Fila, inicio.Value.Columna, 1);
        return new ResultadoLaberinto(encontrado, encontrado ? camino : new List<(int, int)>(), llamadas, profundidadMaxima);

        (int Fila, int Columna)? BuscarMarca(char marca)
        {
            for (var f = 0; f < mapa.Length; f++)
                for (var c = 0; c < mapa[f].Length; c++)
                    if (mapa[f][c] == marca) return (f, c);
            return null;
        }
    }

    private static void ImprimirLaberinto(char[][] mapa, List<(int Fila, int Columna)> camino)
    {
        var salida = mapa.Select(f => (char[])f.Clone()).ToArray();
        foreach (var (f, c) in camino)
            if (salida[f][c] is not ('S' or 'G')) salida[f][c] = '*';
        foreach (var fila in salida) Console.WriteLine(new string(fila));
    }
}

