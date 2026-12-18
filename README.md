# Conversión iterativo a recursivo

Proyecto de Windows Forms en C# para la Unidad 2. Autor indicado en el proyecto académico, Giovani Moreno.

## Abrir en Visual Studio

Abre `Recursividad.sln` o `RecursividadCSharp.csproj` en Visual Studio con la carga de trabajo de desarrollo de escritorio de .NET y el SDK de .NET 8. Selecciona el proyecto y pulsa F5. El formulario se llama `Form1` y su diseño está en `Form1.Designer.cs`.

También puedes ejecutarlo desde una terminal en Windows, dentro de esta carpeta.

```powershell
dotnet run --project RecursividadCSharp.csproj
```

## Usar la ventana

Selecciona un ejercicio en el menú izquierdo. Escribe la entrada y pulsa Ejecutar. Para suma y búsqueda, separa los números con comas. La búsqueda también solicita el valor objetivo. Los resultados recursivos se comparan con sus versiones iterativas.

En Laberinto puedes elegir un mapa y pulsar Ejecutar para ver la ruta, las llamadas y la profundidad. Medir profundidades compara mapas de 5×5, 9×9 y 15×15 mediante 25 ejecuciones por mapa. El tiempo depende del equipo.

## Archivos

- `Program.cs` inicia Windows Forms.
- `Form1.cs` contiene las acciones de la ventana.
- `Form1.Designer.cs` define los controles del formulario.
- `Algoritmos.cs` contiene las soluciones recursivas y el laberinto con backtracking.
- `MetodosIterativos.cs` contiene las soluciones iterativas para comparar.

## Casos base

| Ejercicio | Caso base | Complejidad recursiva |
| --- | --- | --- |
| Factorial | n = 0 devuelve 1 | O(n) tiempo y pila |
| Fibonacci | n = 0 o n = 1 | O(n) tiempo con memoria de resultados |
| Hanoi | cero discos | O(2^n) tiempo |
| Suma | índice igual a longitud | O(n) |
| Búsqueda | coincidencia o fin del arreglo | O(n) |
| Laberinto | meta, pared, límite o celda visitada | O(filas × columnas) |

## Materiales de exposición

Cada tarea tiene una presentación PowerPoint y un guion DOCX independiente. Los archivos llevan el número de la tarea en su nombre.
