using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ejerciciosestructuras : MonoBehaviour
{
    // EJERCICIO 1
    public List<int> MiFuncion(int tamaño, int rangoInferior, int rangoSuperior)
    {
        List<int> numeros = new List<int>();

        for (int i = 0; i < tamaño; i++)
        {
            int numeroAleatorio = Random.Range(rangoInferior, rangoSuperior + 1);
            numeros.Add(numeroAleatorio);
        }

        return numeros;
    }

    // EJERCICIO 2
    public int[] OrdenarDescendente(int[] numeros)
    {
        int[] resultado = (int[])numeros.Clone();

        System.Array.Sort(resultado);
        System.Array.Reverse(resultado);

        return resultado;
    }

    // EJERCICIO 3
    public HashSet<T> EliminarRepetidos<T>(List<T> elementos)
    {
        HashSet<T> resultado = new HashSet<T>(elementos);

        return resultado;
    }

    // EJERCICIO 4
    public void TrabajarConPilaYCola(Stack<string> pila)
    {
        Queue<string> cola = new Queue<string>();

        Debug.Log("===== CONTENIDO DE LA PILA =====");

        foreach (string elemento in pila)
        {
            Debug.Log(elemento);
        }

        while (pila.Count > 0)
        {
            string elemento = pila.Peek();

            cola.Enqueue(elemento);

            pila.Pop();
        }

        Debug.Log("===== CONTENIDO DE LA COLA =====");

        while (cola.Count > 0)
        {
            string elemento = cola.Dequeue();

            Debug.Log(elemento);
        }
    }

    void Start()
    {
        

        List<int> lista = MiFuncion(5, 1, 10);

        foreach (int numero in lista)
        {
            Debug.Log(numero);
        }


        int[] numeros = { 8, 2, 10, 5, 1 };

        int[] ordenados = OrdenarDescendente(numeros);

        foreach (int numero in ordenados)
        {
            Debug.Log(numero);
        }

        List<int> repetidos = new List<int>()
        {
            1, 2, 2, 3, 4, 4, 5
        };

        HashSet<int> sinRepetidos = EliminarRepetidos(repetidos);

        foreach (int numero in sinRepetidos)
        {
            Debug.Log(numero);
        }

        Stack<string> pila = new Stack<string>();

        pila.Push("Manzana");
        pila.Push("Pera");
        pila.Push("Naranja");

        TrabajarConPilaYCola(pila);
    }
}














    
