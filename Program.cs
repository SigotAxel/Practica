using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace practica1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //EJERCICIO 1

            //Saludo simple

            //Pedir el nombre al usuario y mostrar:
            //Hola, [nombre].

            Console.WriteLine("Ingrese su nombre"); 
            string nombre = Console.ReadLine(); 
            Console.WriteLine("Hola " + nombre);

            **********************************************

                //EJERCICIO 2

                //Número par o impar

                //Pedir un número y decir si es par o impar.

            int nu;

            Console.WriteLine("Ingrese un numero");
            nu = int.Parse(Console.ReadLine());

            if (nu % 2 == 0)
                Console.WriteLine("El numero es par");
            else
                Console.WriteLine("El numero es impar");

            ***********************************************

                //EJERCICIO 3

                //Mayor de edad

                //Pedir la edad.

                //Mostrar si es mayor o menor de edad.

            int edad;
            Console.WriteLine("ingrese su edad ");

            edad = int.Parse(Console.ReadLine());

            if (edad >= 18)
                Console.WriteLine("Sos mayor de edad");

            else
                Console.WriteLine("sos menor");

            //EJERCICIO 4
            //Suma de dos números

            //Pedir dos números.

            //Mostrar la suma.

            int a, b, r;

            Console.WriteLine("ingrese un numero");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese otro numero");
            b = int.Parse(Console.ReadLine());

            r = a + b;

            Console.WriteLine("el resultado es " + r);


            //EJERCICIO 5
            //Número positivo, negativo o cero

            //Pedir un número y clasificarlo.

            int a;
            Console.WriteLine("ingrese un numero");

            a = int.Parse(Console.ReadLine());

            if (a > 0)
                Console.WriteLine("positivo");
            else if (a == 0)
                Console.WriteLine("cero");
            else
                Console.WriteLine("negetivo");

            //EJERCICIO 6
            //El mayor de tres números

            //Pedir tres números.

            //Mostrar cuál es el mayor.

            int a, b, c;

            Console.WriteLine("ingrese un numero");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese otro numero");
            b = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese otro numero");
            c = int.Parse(Console.ReadLine());

            if (a > b && a > c)
                Console.WriteLine("A es mayor");
            else if (b > a && b > c)
                Console.WriteLine("B es mayor");
            else
                Console.WriteLine("C es mayor");

            //EJERCICIO 7
            //Calculadora simple

            //Pedir dos números.

            //Pedir una operación: +, -, *, /.

            //Mostrar el resultado.

            int a, b, r;
            string operacion;

            Console.WriteLine("ingrese un numero");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese otro numero");
            b = int.Parse(Console.ReadLine());

            Console.WriteLine("ingrese la operacion");
            Console.WriteLine(" +, -, %, *");
            operacion = Console.ReadLine();


            switch (operacion)
            {
                case "+":
                    r = a + b;
                    Console.WriteLine("Tu resultado es " + r);
                    break;

                case "-":
                    r = a - b;
                    Console.WriteLine("tu resultado es " + r);
                    break;

                case "/":
                    if (b != 0)
                    {
                        r = a / b;
                        Console.WriteLine("Tu resultado es " + r);
                    }
                    else
                    {
                        Console.WriteLine("No se puede dividir por cero");
                    }
                    break;

                case "*":
                    r = a * b;
                    Console.WriteLine("tu resultado es " + r);
                    break;

                default:
                    Console.WriteLine("Operacion no valida");
                    break;


            }

            //EJERCICIO 8
            //Descuento en compra

            //Pedir el precio de un producto.

            //Si el precio es mayor a 10.000, aplicar 10 % de descuento.


            int precio;

            Console.WriteLine("Ingrese el precio del producto");
            precio = int.Parse(Console.ReadLine());

            if (precio > 10000)
            {
                int descuento = precio * 10 / 100;
                int precioFinal = precio - descuento;
                Console.WriteLine("Tenes un descuento del 10%");
                Console.WriteLine("Precio final: " + precioFinal);
            }
            else
            {
                Console.WriteLine("No tenes descuento");
                Console.WriteLine("Precio final: " + precio);
            }

            //EJERCICIO 9
            //Clasificación de nota

            //Pedir una nota del 1 al 10.

            //Mostrar:

            //1–3: Reprobado

            //4–6: Aprobado

            //7–8: Notable

            //9–10: Sobresaliente

            int nota;

            Console.WriteLine("ingrese su nota del 1 al 10");

            nota = int.Parse(Console.ReadLine());

            if (nota >= 0 && nota <= 3)
                Console.WriteLine("Reprobado");
            else if (nota >= 4 && nota <= 6)
                Console.WriteLine("Aprobado");
            else if (nota >= 7 && nota <= 8)
                Console.WriteLine("Notable");
            else if (nota >= 9 && nota <= 10)
                Console.WriteLine("Sobresaliente");

            //EJERCICIO 10
            //Contar del 1 al 10

            //Usar un for para mostrar los números del 1 al 10.

            for (int x = 1; x <= 10; x++)
            {
                    Console.WriteLine(x);
            }

        }
}
