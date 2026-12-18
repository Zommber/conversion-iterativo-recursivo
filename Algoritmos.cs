namespace RecursividadCSharp;

public static class Algoritmos
{
    public static long Factorial(int n)
    {
        if (n < 0 || n > 20) throw new ArgumentOutOfRangeException(nameof(n), "Usa un número entre 0 y 20.");
        if (n == 0) return 1; // Caso base
        return checked(n * Factorial(n - 1)); // Caso recursivo
    }

    public static long Fibonacci(int n)
    {
        if (n < 0 || n > 92) throw new ArgumentOutOfRangeException(nameof(n), "Usa un número entre 0 y 92.");
        var memoria = new Dictionary<int, long> { [0] = 0, [1] = 1 };
        return Calcular(n);
        long Calcular(int k)
        {
            if (memoria.TryGetValue(k, out long valor)) return valor; // Casos base y resultados guardados
            valor = checked(Calcular(k - 1) + Calcular(k - 2));
            memoria[k] = valor;
            return valor;
        }
    }

    public static int Suma(int[] valores, int i = 0)
    {
        if (i == valores.Length) return 0; // Caso base
        return checked(valores[i] + Suma(valores, i + 1));
    }

    public static int Buscar(int[] valores, int objetivo, int i = 0)
    {
        if (i == valores.Length) return -1;
        if (valores[i] == objetivo) return i; // Caso base con coincidencia
        return Buscar(valores, objetivo, i + 1);
    }

    public static List<string> Hanoi(int n)
    {
        if (n < 0 || n > 10) throw new ArgumentOutOfRangeException(nameof(n), "Usa entre 0 y 10 discos.");
        var movimientos = new List<string>();
        Mover(n, 'A', 'B', 'C');
        return movimientos;
        void Mover(int discos, char origen, char auxiliar, char destino)
        {
            if (discos == 0) return;
            Mover(discos - 1, origen, destino, auxiliar);
            movimientos.Add($"{origen} → {destino}");
            Mover(discos - 1, auxiliar, origen, destino);
        }
    }

    public sealed record ResultadoLaberinto(bool Encontrado, List<(int Fila, int Columna)> Camino,
        int Llamadas, int ProfundidadMaxima);

    public static char[][] CrearLaberinto(int tamano)
    {
        if (tamano == 5) return new[] { "S..#.", "#.#..", "...#.", ".#...", "...#G" }.Select(f => f.ToCharArray()).ToArray();
        if (tamano < 3 || tamano % 2 == 0 || tamano > 15) throw new ArgumentOutOfRangeException(nameof(tamano));
        var mapa = Enumerable.Range(0, tamano).Select(_ => Enumerable.Repeat('#', tamano).ToArray()).ToArray();
        for (int f = 0; f < tamano; f += 2)
        {
            for (int c = 0; c < tamano; c++) mapa[f][c] = '.';
            if (f + 1 < tamano) mapa[f + 1][(f / 2) % 2 == 0 ? tamano - 1 : 0] = '.';
        }
        mapa[0][0] = 'S';
        mapa[tamano - 1][((tamano - 1) / 2) % 2 == 0 ? tamano - 1 : 0] = 'G';
        return mapa;
    }

    public static ResultadoLaberinto ResolverLaberinto(char[][] mapa)
    {
        if (mapa.Length == 0 || mapa[0].Length == 0 || mapa.Any(f => f.Length != mapa[0].Length))
            throw new ArgumentException("El mapa debe ser rectangular y no vacío.");
        (int Fila, int Columna)? inicio = null, meta = null;
        for (int f = 0; f < mapa.Length; f++)
            for (int c = 0; c < mapa[f].Length; c++)
            {
                if (mapa[f][c] == 'S') inicio = (f, c);
                if (mapa[f][c] == 'G') meta = (f, c);
            }
        if (inicio is null || meta is null) throw new ArgumentException("El mapa requiere S y G.");
        var visitadas = new HashSet<(int, int)>();
        var camino = new List<(int Fila, int Columna)>();
        int llamadas = 0, profundidad = 0;
        bool Explorar(int f, int c, int nivel)
        {
            llamadas++;
            profundidad = Math.Max(profundidad, nivel);
            if (f < 0 || f >= mapa.Length || c < 0 || c >= mapa[0].Length) return false;
            if (mapa[f][c] == '#' || !visitadas.Add((f, c))) return false;
            camino.Add((f, c));
            if ((f, c) == meta.Value) return true;
            foreach (var (df, dc) in new[] { (0, 1), (1, 0), (0, -1), (-1, 0) })
                if (Explorar(f + df, c + dc, nivel + 1)) return true;
            camino.RemoveAt(camino.Count - 1); // Retroceso
            return false;
        }
        bool encontrado = Explorar(inicio.Value.Fila, inicio.Value.Columna, 1);
        return new ResultadoLaberinto(encontrado, encontrado ? camino : new(), llamadas, profundidad);
    }
}
