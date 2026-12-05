// Examen final ADA 1
// Primeor se le mostrara al usuario una bienvenida en la primera linea
Console.WriteLine("--- BIENVENIDO AL KIT DE GEOMETRÍA ---");
int opcion = 0;

// Aqui se muestran todas las salidas que da el codigo cuando se selecciona una opcion
// Tambien en caso de poner algo que no pueda leer el codigo manda un error

do
{
    Menu(ref opcion);

    if (opcion == 1)
    {
        Console.WriteLine("\n--OPCIÓN PARA CALCULAR EL ÁREA DE UN RECTÁNGULO--");
        ValidarDouble("Primer lado: ", out double baseRect);
        ValidarDouble("Segundo lado: ", out double altura);
        Console.WriteLine($"RESULTADO DEL ÁREA DEL RECTÁNGULO: {AreaRectangulo(baseRect, altura):0.##}");
    }
    else if (opcion == 2)
    {
        Console.WriteLine("\n--OPCIÓN PARA CALCULAR EL ÁREA DE UN TRIÁNGULO--");
        ValidarDouble("Base: ", out double ladoA);
        ValidarDouble("Altura: ", out double ladoB);
        Console.WriteLine($"RESULTADO DEL ÁREA DEL TRIÁNGULO: {AreaTriangulo(ladoA, ladoB):0.##}");
    }
    else if (opcion == 3)
    {
        Console.WriteLine("\n--OPCIÓN PARA CALCULAR EL ÁREA DE UN CÍRCULO--");
        ValidarDouble("Radio: ", out double radio);
        Console.WriteLine($"RESULTADO DEL ÁREA DEL CÍRCULO: {AreaCirculo(radio):0.##}");
    }
    else if (opcion == 4)
    {
        Console.WriteLine("Gracias por usar el kit de geometría.");
    }
    else
    {
        Console.WriteLine("Opción incorrecta. Ingresa una opción válida.");
    }
} while (opcion != 4);

// Mostramos las opciones y se avanza a la que el usuario eliga
// En caso de que la validacion sea incorrecta se le muestra un error

static void Menu(ref int opcion)
{
    Console.WriteLine("+--------------------------------+");
    Console.WriteLine("| --- MENÚ DE GEOMETRÍA ---       |");
    Console.WriteLine("| Elige una opción (número):     |");
    Console.WriteLine("| 1.- Área del rectángulo        |");
    Console.WriteLine("| 2.- Área del triángulo         |");
    Console.WriteLine("| 3.- Área del círculo           |");
    Console.WriteLine("| 4.- Salida                     |");
    Console.WriteLine("+--------------------------------+");
    ValidarInt("Opción: ", out opcion);
}

// Aqui es como funcionan las formulas de las opciones a elegir

static double AreaTriangulo(double ladoA, double ladoB)
{
    return (ladoA * ladoB) / 2;
}

static double AreaRectangulo(double baseRect, double altura)
{
    return baseRect * altura;
}

static double AreaCirculo(double radio)
{
    return Math.PI * radio * radio;
}

// Se le solicita al usuario que no ingrese numero decimales.
// NO LETRAS Y SOLO NUMEROS ENTEROS!!!!!!!

static void ValidarInt(string mensaje, out int opcion)
{
    Console.Write(mensaje);
    while (!int.TryParse(Console.ReadLine(), out opcion))
    {
        Console.WriteLine("Entrada incorrecta. Selecciona una entrada correcta.");
        Console.Write(mensaje);
    }
}

static void ValidarDouble(string mensaje, out double resultado)
{
    bool valido;
    do
    {
        Console.Write(mensaje);
        valido = double.TryParse(Console.ReadLine(), out resultado);
        if (!valido)
            Console.WriteLine("Dato incorrecto, Por favor ingresar un número.");
        else if (!(resultado > 0) || double.IsInfinity(resultado))
        {
            Console.WriteLine("La medida debe ser mayor a cero.");
            valido = false;
        }
    } while (!valido);
}
