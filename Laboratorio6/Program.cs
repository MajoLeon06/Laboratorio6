int number = 0;
bool correcto;
string sn;
int suma = 0;
int contador = 0;
int especiales = 0;
int noespeciales = 0;
int digitos = 0;
int ultimo = 0;


int Sumar(int n, int suma, int digitos)
{
    do
    {
        suma+= n % 10;
        n/= 10;
        digitos++;
    }while(n > 0);
    return suma;
}
int Contar(int n)
{
    while (n > 0)
    {
        ultimo = n % 10;
        suma += ultimo;
        n/= 10; 
        digitos++;
    }
    digitos = digitos;
    return digitos;
        return suma;
}
void Especial()
{
    if(suma%2==0 && digitos%2==0 && number!=0)
    {
        especiales++;
        Console.WriteLine("Resultado: Número especial");
        
    }
    else
    {
        noespeciales++;
        Console.WriteLine("Resultado: Número no especial");
        
    }
}

do
{
    do
    {
        Console.Clear();
        Console.WriteLine("Ingrese un número:");
        correcto = int.TryParse(Console.ReadLine(), out number);
        if(!correcto || number<0)
        {
            Console.WriteLine("Dato no válido... intente nuevamente");
        }
    } while (!correcto || number < 0);
    contador++;
    Sumar(number, suma, digitos);
    Contar(number);
    Console.WriteLine($"Suma: {suma}");
    Console.WriteLine($"Digitos: {digitos}");
    Especial();
    Console.ReadKey();
    do
    {
        Console.Clear();
        Console.WriteLine("¿Desea continuar? (s/n)");
        sn = Console.ReadLine();
        if (sn != "s" && sn != "n")
        {
            Console.WriteLine("Dato no válido.. intente nuevamente");
        }
        Console.ReadKey();
    }while(sn != "s" && sn != "n");
    if(sn=="s")
    {
        digitos = 0;
        suma = 0;
    }
} while (sn == "s");
Console.WriteLine($"Números ingresados: {contador}");
Console.WriteLine($"Números especiales: {especiales}");
Console.WriteLine($"Números no especiales: {noespeciales}");