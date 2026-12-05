# Kit de Geometría — Calculadora de Áreas en C#

Aplicación de consola desarrollada en **C# (.NET)** que resuelve el cálculo de áreas de figuras
geométricas planas a través de un menú interactivo, con validación estricta de la entrada del
usuario y control del ciclo de ejecución.

Proyecto desarrollado como examen final de la asignatura **Análisis y Diseño de Algoritmos I (ADA 1)**.

---

## Descripción

El programa presenta un menú en consola desde el cual el usuario elige la figura a calcular.
El sistema solicita únicamente las medidas necesarias, valida que sean numéricas y positivas,
y devuelve el área con un formato legible. El menú se mantiene activo hasta que el usuario
decide salir, por lo que permite realizar múltiples cálculos en una sola sesión.

### Figuras soportadas

| Opción | Figura | Datos de entrada | Fórmula aplicada |
| :----: | :----- | :--------------- | :--------------- |
| 1 | Rectángulo | Lado A, Lado B | `A = base × altura` |
| 2 | Triángulo | Base, Altura | `A = (base × altura) / 2` |
| 3 | Círculo | Radio | `A = π × r²` |
| 4 | Salida | — | Finaliza la ejecución |

---

## Características técnicas

- **Arquitectura modular:** cada fórmula está aislada en su propio método (`AreaRectangulo`,
  `AreaTriangulo`, `AreaCirculo`), lo que separa la lógica de cálculo de la lógica de
  presentación y facilita su reutilización o prueba.
- **Validación defensiva de entrada:** los métodos `ValidarInt` y `ValidarDouble` emplean
  `TryParse` para evitar excepciones no controladas ante texto no numérico, e insisten en la
  petición hasta recibir un dato válido.
- **Validación de dominio matemático:** se rechazan valores menores o iguales a cero y valores
  infinitos, garantizando que toda medida sea geométricamente válida.
- **Parámetros por referencia:** uso de `ref` y `out` para la propagación de resultados sin
  depender de variables globales.
- **Control de flujo con `do-while`:** el menú se repite hasta que se solicita la salida de
  forma explícita, sin terminaciones abruptas del programa.
- **Top-level statements:** aprovecha la sintaxis moderna de C# para un punto de entrada limpio.

---

## Requisitos

- [.NET SDK 6.0](https://dotnet.microsoft.com/download) o superior

## Ejecución

```bash
# Clonar el repositorio
git clone https://github.com/santimaalvz/Final-ADA-1.git
cd Final-ADA-1

# Crear un proyecto de consola y usar el archivo fuente
dotnet new console -o KitGeometria
cp Final1_Santiago_Morales_Alvarez.cs KitGeometria/Program.cs

# Compilar y ejecutar
dotnet run --project KitGeometria
```

> También puede abrirse directamente desde Visual Studio, JetBrains Rider o Visual Studio Code
> reemplazando el contenido de `Program.cs` por el de este archivo fuente.

---

## Ejemplo de uso

```text
--- BIENVENIDO AL KIT DE GEOMETRÍA ---
+--------------------------------+
| --- MENÚ DE GEOMETRÍA ---      |
| Elige una opción (número):     |
| 1.- Área del rectángulo        |
| 2.- Área del triángulo         |
| 3.- Área del círculo           |
| 4.- Salida                     |
+--------------------------------+
Opción: 3

--OPCIÓN PARA CALCULAR EL ÁREA DE UN CÍRCULO--
Radio: 5
RESULTADO DEL ÁREA DEL CÍRCULO: 78.54
```

---

## Estructura del repositorio

```text
.
├── Final1_Santiago_Morales_Alvarez.cs   # Código fuente de la aplicación
├── .gitignore                           # Exclusiones de compilación e IDE
└── README.md                            # Documentación del proyecto
```

---

## Conceptos aplicados

`Estructuras de control` · `Métodos y modularización` · `Paso de parámetros (ref / out)`
`Validación de entrada` · `Manejo de tipos numéricos` · `Interacción por consola`

---

## Autor

**Santiago Morales Álvarez**
Análisis y Diseño de Algoritmos I — Examen Final
