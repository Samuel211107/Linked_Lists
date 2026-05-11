using System;
using System.Collections.Generic;
using System.Linq;

ListaDoble<string> miLista = new ListaDoble<string>();
int opcion = -1;

while (opcion != 0)
{
    Console.WriteLine("\n--- MENÚ DE LISTA ---");
    Console.WriteLine("1. Adicionar\n2. Mostrar adelante\n3. Mostrar atras\n4. Ordenar desc\n5. Moda\n6. Grafico\n7. Existe\n8. Eliminar una\n9. Eliminar todas\n0. Salir");
    Console.Write("Seleccione: ");

    if (int.TryParse(Console.ReadLine(), out opcion))
    {
        switch (opcion)
        {
            case 1:
                Console.Write("Ingrese dato: ");
                miLista.Adicionar(Console.ReadLine().Trim());
                break;
            case 2: miLista.MostrarAdelante(); break;
            case 3: miLista.MostrarAtras(); break;
            case 4: miLista.OrdenarDescendente(); break;
            case 5: miLista.MostrarModa(); break;
            case 6: miLista.MostrarGrafico(); break;
            case 7:
                Console.Write("Dato a buscar: ");
                string d = Console.ReadLine().Trim();
                Console.WriteLine(miLista.Existe(d) ? $"Si existe el {d}" : $"No existe el {d}");
                break;
            case 8:
                Console.Write("Eliminar una ocurrencia: ");
                miLista.EliminarUna(Console.ReadLine().Trim());
                break;
            case 9:
                Console.Write("Eliminar todas: ");
                miLista.EliminarTodas(Console.ReadLine().Trim());
                break;
        }
    }
}



public class Nodo<T>
{
    public T Dato { get; set; }
    public Nodo<T> Siguiente { get; set; }
    public Nodo<T> Anterior { get; set; }
    public Nodo(T dato) { Dato = dato; }
}

public class ListaDoble<T> where T : IComparable<T>
{
    private Nodo<T> cabeza;

    public void Adicionar(T dato)
    {
        Nodo<T> nuevo = new Nodo<T>(dato);
        if (cabeza == null || dato.CompareTo(cabeza.Dato) <= 0)
        {
            nuevo.Siguiente = cabeza;
            if (cabeza != null) cabeza.Anterior = nuevo;
            cabeza = nuevo;
            return;
        }
        Nodo<T> actual = cabeza;
        while (actual.Siguiente != null && actual.Siguiente.Dato.CompareTo(dato) < 0)
            actual = actual.Siguiente;

        nuevo.Siguiente = actual.Siguiente;
        if (actual.Siguiente != null) actual.Siguiente.Anterior = nuevo;
        actual.Siguiente = nuevo;
        nuevo.Anterior = actual;
    }

    public void MostrarAdelante()
    {
        Nodo<T> actual = cabeza;
        while (actual != null) { Console.Write(actual.Dato + " "); actual = actual.Siguiente; }
        Console.WriteLine();
    }

    public void MostrarAtras()
    {
        if (cabeza == null) return;
        Nodo<T> actual = cabeza;
        while (actual.Siguiente != null) actual = actual.Siguiente;
        while (actual != null) { Console.Write(actual.Dato + " "); actual = actual.Anterior; }
        Console.WriteLine();
    }

    public void OrdenarDescendente()
    {
        if (cabeza == null) return;
        Nodo<T> actual = cabeza;
        Nodo<T> temp = null;
        while (actual != null)
        {
            temp = actual.Anterior;
            actual.Anterior = actual.Siguiente;
            actual.Siguiente = temp;
            cabeza = actual;
            actual = actual.Anterior;
        }
    }

    public void MostrarModa()
    {
        if (cabeza == null) return;
        var counts = new Dictionary<T, int>();
        Nodo<T> actual = cabeza;
        while (actual != null)
        {
            if (counts.ContainsKey(actual.Dato)) counts[actual.Dato]++;
            else counts[actual.Dato] = 1;
            actual = actual.Siguiente;
        }
        int maxFreq = counts.Values.Max();
        var modes = counts.Where(x => x.Value == maxFreq).Select(x => x.Key);
        Console.WriteLine("Las modas son: " + string.Join(", ", modes));
    }

    public void MostrarGrafico()
    {
        if (cabeza == null) return;

        Dictionary<T, int> conteo = new Dictionary<T, int>();

        Nodo<T> actual = cabeza;


        while (actual != null)
        {
            if (conteo.ContainsKey(actual.Dato))
                conteo[actual.Dato]++;
            else
                conteo[actual.Dato] = 1;

            actual = actual.Siguiente;
        }


        foreach (var item in conteo)
        {
            Console.WriteLine($"{item.Key} {new string('*', item.Value)}");
        }
    }

    public bool Existe(T dato)
    {
        Nodo<T> actual = cabeza;
        while (actual != null)
        {
            if (actual.Dato.Equals(dato)) return true;
            actual = actual.Siguiente;
        }
        return false;
    }

    public void EliminarUna(T dato)
    {
        Nodo<T> actual = cabeza;
        while (actual != null)
        {
            if (actual.Dato.Equals(dato))
            {
                if (actual.Anterior != null) actual.Anterior.Siguiente = actual.Siguiente;
                else cabeza = actual.Siguiente;
                if (actual.Siguiente != null) actual.Siguiente.Anterior = actual.Anterior;
                return;
            }
            actual = actual.Siguiente;
        }
    }

    public void EliminarTodas(T dato)
    {
        Nodo<T> actual = cabeza;
        while (actual != null)
        {
            Nodo<T> next = actual.Siguiente;
            if (actual.Dato.Equals(dato))
            {
                if (actual.Anterior != null) actual.Anterior.Siguiente = actual.Siguiente;
                else cabeza = actual.Siguiente;
                if (actual.Siguiente != null) actual.Siguiente.Anterior = actual.Anterior;
            }
            actual = next;
        }
    }
}