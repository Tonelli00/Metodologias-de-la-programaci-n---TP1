/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 28/3/2025
 * Hora: 12:13
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{
	class Program
	{
		public static void Main(string[] args)
		{
			
			Pila pila1 = new Pila();
			Cola cola1 = new Cola();
			ColeccionMultiple Co_Mu1 = new ColeccionMultiple(pila1,cola1);
			llenarAlumnos(pila1);
			llenarAlumnos(cola1);
			informar(Co_Mu1);
			
			
			
			
			Console.Write("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
		//Ejercicio  5 practica 1.	
		public static void llenar(Coleccionable C)
		{
			for(int i=0;i<20;i++)
			{
				Comparable aux = new Numero (i); //aca creo un objeto de tipo comparable llamado aux que sea un objeto de tipo numero y lo agrego a la lista de coleccionable
				C.agregar(aux);
			}
		}
		//Ejercicio 6 practica 1
		public static void informar(Coleccionable C)
		{
			Console.WriteLine(C.cuantos());
			Console.WriteLine(C.minimo());
			Console.WriteLine(C.maximo());
			Console.WriteLine("Ingrese un promedio:");
			int numero = int.Parse(Console.ReadLine());
			Comparable A_Comparar= new Numero(numero);
			if(C.contiene(A_Comparar))
			{
				Console.WriteLine("El elemento leído está en la colección");
			}
			else{Console.WriteLine("El elemento leído no está en la colección");}
			
		}
		//Ejeercicio 13 practica 1
		public static void llenarAlumnos(Coleccionable co)
		{
		AyudaRandom r= new AyudaRandom();
		for (int i = 0; i < 20; i++)
		{
			Comparable alumno = new Alumno(r.seleccionarNombre(),r.seleccionardni(),i,r.seleccionarPromedio()); 
			co.agregar(alumno);
		}
		}
	}
}
