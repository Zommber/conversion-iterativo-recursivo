# Recursividad: conversión iterativo a recursivo (C#)

Autor: Giovani Moreno

Proyecto de consola .NET 8 para la Unidad 2. Incluye factorial, Fibonacci con memoización, Hanoi, suma recursiva, búsqueda lineal y DFS con backtracking para laberinto.

## Ejecutar

```sh
dotnet run --project RecursividadCSharp.csproj
```

La salida muestra ejemplos de los cinco ejercicios y, para el laberinto, ruta, llamadas, profundidad máxima y tiempo de una ejecución. El tiempo es orientativo; comparar llamadas/profundidad o repetir ejecuciones para una medición más estable.

## Casos base y complejidad

| Ejercicio | Caso base | Complejidad |
| --- | --- | --- |
| Factorial | n = 0 devuelve 1 | O(n) tiempo y pila |
| Fibonacci memoizado | n = 0 o n = 1 | O(n) tiempo y pila |
| Hanoi | n = 0 no mueve discos | O(2^n) tiempo |
| Suma de arreglo | índice = longitud devuelve 0 | O(n) |
| Búsqueda lineal | coincidencia o índice = longitud | O(n) |
| Laberinto DFS | meta, límite/pared/visitada, o callejón | O(R*C) |

En laberintos muy grandes la pila recursiva puede alcanzar límites del runtime; una búsqueda iterativa con pila/cola explícita evita depender de esa profundidad.

## Exposición

Las actividades se presentan en archivos PowerPoint independientes, con un guion DOCX por cada presentación. El proyecto fue compilado y ejecutado con .NET 8.

## Resultado de ejecución observado

- Factorial(4): 24
- Fibonacci(5): 5
- Suma([2,4,1]): 7
- Buscar([8,3,5], 5): índice 2
- Hanoi(2): 3 movimientos
- Laberinto 5×5: ruta encontrada, 17 llamadas y profundidad máxima 9

El tiempo impreso en consola corresponde a una sola ejecución y depende del equipo.

## Publicar en GitHub

Nombre sugerido: `conversion-iterativo-recursivo` bajo la cuenta `Zommber`.

Después de crear un repositorio vacío en GitHub, ejecutar en esta carpeta:

```sh
git remote add origin https://github.com/Zommber/conversion-iterativo-recursivo.git
git push -u origin main
```
