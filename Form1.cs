using System.Diagnostics;
using System.Globalization;

namespace RecursividadCSharp;

public partial class Form1 : Form
{
    private readonly string[] nombres = { "Factorial", "Fibonacci", "Torres de Hanoi", "Suma de arreglo", "Búsqueda lineal", "Laberinto" };
    private readonly string[] descripciones =
    {
        "Multiplica n por el factorial de n − 1. El caso base es factorial de 0 igual a 1.",
        "Calcula la sucesión con dos casos base y guarda los resultados para evitar repetir cálculos.",
        "Mueve los discos entre tres postes. El caso base es no tener discos que mover.",
        "Suma el elemento actual y el resto del arreglo. Al llegar al final devuelve 0.",
        "Busca un valor desde el primer elemento. Termina al encontrarlo o al llegar al final.",
        "Explora una cuadrícula con llamadas recursivas y retrocede cuando una rama no tiene salida."
    };

    public Form1()
    {
        InitializeComponent();
        exerciseList.Items.AddRange(nombres);
        scenarioBox.Items.AddRange(new object[] { "5 × 5 · ejemplo", "9 × 9 · corredor", "15 × 15 · corredor" });
        scenarioBox.SelectedIndex = 0;
        exerciseList.SelectedIndexChanged += (_, _) => ConfigurarPantalla();
        runButton.Click += (_, _) => Ejecutar();
        measureButton.Click += (_, _) => Medir();
        exerciseList.SelectedIndex = 0;
    }

    private void ConfigurarPantalla()
    {
        int opcion = exerciseList.SelectedIndex;
        if (opcion < 0) return;
        bool laberinto = opcion == 5;
        titleLabel.Text = nombres[opcion];
        descriptionLabel.Text = descripciones[opcion];
        inputLabel.Visible = inputBox.Visible = !laberinto;
        targetLabel.Visible = targetBox.Visible = opcion == 4;
        scenarioLabel.Visible = scenarioBox.Visible = laberinto;
        measureButton.Visible = mazeGrid.Visible = laberinto;
        scenarioLabel.Text = "Tamaño del laberinto";
        targetLabel.Text = "Valor a buscar";
        inputLabel.Text = opcion >= 3 ? "Arreglo separado por comas" : "Número";
        inputBox.Text = opcion switch { 0 => "4", 1 => "5", 2 => "2", 3 => "2, 4, 1", 4 => "8, 3, 5", _ => "" };
        targetBox.Text = "5";
        resultBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        if (laberinto)
        {
            resultBox.Height = 96;
            Ejecutar();
        }
        else
        {
            resultBox.Height = Math.Max(100, contentPanel.ClientSize.Height - 315);
            resultBox.Anchor |= AnchorStyles.Bottom;
            resultBox.Text = "Escribe la entrada y pulsa Ejecutar.";
            statusLabel.Text = "Listo para ejecutar";
        }
    }

    private static int LeerEntero(string texto)
    {
        if (!int.TryParse(texto.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int valor))
            throw new ArgumentException("Escribe un número entero válido.");
        return valor;
    }

    private int[] LeerArreglo()
    {
        string texto = inputBox.Text.Trim().Trim('[', ']');
        if (string.IsNullOrWhiteSpace(texto)) return Array.Empty<int>();
        var partes = texto.Split(new[] { ',', ';', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (partes.Length > 500) throw new ArgumentException("Usa hasta 500 elementos.");
        return partes.Select(LeerEntero).ToArray();
    }

    private int TamanoSeleccionado() => scenarioBox.SelectedIndex switch { 1 => 9, 2 => 15, _ => 5 };

    private void Ejecutar()
    {
        try
        {
            int opcion = exerciseList.SelectedIndex;
            switch (opcion)
            {
                case 0:
                    int n = LeerEntero(inputBox.Text);
                    resultBox.Text = $"Factorial({n}) = {Algoritmos.Factorial(n)}\n\nIterativo = {MetodosIterativos.Factorial(n)}\nCaso base: 0! = 1\nPaso recursivo: n × Factorial(n − 1)";
                    break;
                case 1:
                    int f = LeerEntero(inputBox.Text);
                    resultBox.Text = $"Fibonacci({f}) = {Algoritmos.Fibonacci(f)}\n\nIterativo = {MetodosIterativos.Fibonacci(f)}\nCasos base: F(0) = 0, F(1) = 1\nPaso recursivo: F(n − 1) + F(n − 2)";
                    break;
                case 2:
                    int discos = LeerEntero(inputBox.Text);
                    var movimientos = Algoritmos.Hanoi(discos);
                    resultBox.Text = $"Hanoi con {discos} discos\nMovimientos: {movimientos.Count}\nCoincide con iterativo: {movimientos.SequenceEqual(MetodosIterativos.Hanoi(discos))}\n\n" +
                        string.Join("\n", movimientos.Select((m, i) => $"{i + 1}. {m}"));
                    break;
                case 3:
                    int[] valores = LeerArreglo();
                    resultBox.Text = $"Suma = {Algoritmos.Suma(valores)}\n\nIterativo = {MetodosIterativos.Suma(valores)}\nCaso base: índice = longitud\nPaso recursivo: valor actual + suma del resto";
                    break;
                case 4:
                    int[] arreglo = LeerArreglo();
                    int objetivo = LeerEntero(targetBox.Text);
                    int indice = Algoritmos.Buscar(arreglo, objetivo);
                    resultBox.Text = indice < 0 ? $"No se encontró {objetivo}.\nÍndice devuelto = -1" : $"Se encontró {objetivo} en el índice {indice}.";
                    resultBox.AppendText($"\nIterativo = {MetodosIterativos.Buscar(arreglo, objetivo)}");
                    break;
                case 5:
                    var mapa = Algoritmos.CrearLaberinto(TamanoSeleccionado());
                    var reloj = Stopwatch.StartNew();
                    var resultado = Algoritmos.ResolverLaberinto(mapa);
                    reloj.Stop();
                    resultBox.Text = $"Ruta encontrada = {resultado.Encontrado}\nLlamadas = {resultado.Llamadas}   Profundidad máxima = {resultado.ProfundidadMaxima}\nTiempo = {reloj.Elapsed.TotalMilliseconds:F3} ms";
                    MostrarMapa(mapa, resultado.Camino);
                    break;
            }
            statusLabel.Text = "Ejecución completada";
        }
        catch (Exception ex) when (ex is ArgumentException or OverflowException or FormatException)
        {
            resultBox.Text = "Revisa la entrada.\n" + ex.Message;
            statusLabel.Text = "Entrada inválida";
        }
    }

    private void MostrarMapa(char[][] mapa, List<(int Fila, int Columna)> camino)
    {
        var ruta = camino.ToHashSet();
        mazeGrid.Rows.Clear();
        mazeGrid.Columns.Clear();
        for (int c = 0; c < mapa[0].Length; c++) mazeGrid.Columns.Add($"c{c}", "");
        mazeGrid.Rows.Add(mapa.Length);
        int alto = Math.Max(16, Math.Min(30, (mazeGrid.ClientSize.Height - 8) / mapa.Length));
        for (int f = 0; f < mapa.Length; f++)
        {
            mazeGrid.Rows[f].Height = alto;
            for (int c = 0; c < mapa[f].Length; c++)
            {
                var celda = mazeGrid.Rows[f].Cells[c];
                char simbolo = mapa[f][c];
                bool enRuta = ruta.Contains((f, c));
                celda.Value = simbolo is 'S' or 'G' ? simbolo.ToString() : enRuta ? "•" : "";
                celda.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                celda.Style.BackColor = simbolo == '#' ? Color.FromArgb(38, 55, 73) : enRuta ? Color.FromArgb(113, 205, 181) : Color.White;
                celda.Style.ForeColor = Color.FromArgb(25, 43, 61);
                celda.Style.SelectionBackColor = celda.Style.BackColor;
                celda.Style.SelectionForeColor = celda.Style.ForeColor;
            }
        }
        mazeGrid.ClearSelection();
    }

    private void Medir()
    {
        var lineas = new List<string> { "Medición de tres mapas (25 ejecuciones por mapa)" };
        foreach (int tamano in new[] { 5, 9, 15 })
        {
            var mapa = Algoritmos.CrearLaberinto(tamano);
            var resultado = Algoritmos.ResolverLaberinto(mapa);
            var reloj = Stopwatch.StartNew();
            for (int i = 0; i < 25; i++) resultado = Algoritmos.ResolverLaberinto(mapa);
            reloj.Stop();
            lineas.Add($"{tamano}×{tamano}  llamadas {resultado.Llamadas}  profundidad {resultado.ProfundidadMaxima}  media {reloj.Elapsed.TotalMilliseconds / 25:F3} ms");
        }
        resultBox.Text = string.Join("\n", lineas);
        resultBox.Height = 100;
        statusLabel.Text = "Medición completada · el tiempo depende del equipo";
    }
}


