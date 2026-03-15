// Práctica polimorfismo - 2
// Karla Baez 25-0661

using System;
class Ave
{
    public virtual void Volar()
    {
        Console.WriteLine("El ave está volando.");
    }

    public virtual void Cantar()
    {
        Console.WriteLine("El ave está cantando.");
    }

    public virtual void Comer()
    {
        Console.WriteLine("El ave está comiendo.");
    }
}

class Aguila : Ave
{
    public override void Volar()
    {
        Console.WriteLine("El águila vuela muy alto.");
    }

    public override void Cantar()
    {
        Console.WriteLine("El águila hace un sonido fuerte.");
    }
}

class Loro : Ave
{
    public override void Cantar()
    {
        Console.WriteLine("El loro imita palabras.");
    }

    public override void Comer()
    {
        Console.WriteLine("El loro come frutas.");
    }
}

class Pinguino : Ave
{
    public override void Volar()
    {
        Console.WriteLine("El pingüino no puede volar.");
    }

    public override void Comer()
    {
        Console.WriteLine("El pingüino come pescado.");
    }
}

class Program
{
    static void Main()
    {
        Ave ave1 = new Aguila();
        Ave ave2 = new Loro();
        Ave ave3 = new Pinguino();

        ave1.Volar();
        ave1.Cantar();
        ave1.Comer();

        Console.WriteLine();

        ave2.Volar();
        ave2.Cantar();
        ave2.Comer();

        Console.WriteLine();

        ave3.Volar();
        ave3.Cantar();
        ave3.Comer();
    }
}
