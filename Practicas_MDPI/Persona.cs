/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 28/3/2025
 * Hora: 17:00
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{
	//Ejercicio 11 practica 1
	public abstract class Persona:Comparable
	{
		protected string nombre;
		protected int dni;
		public Persona(string n,int d)
		{
			this.nombre=n;
			this.dni=d;
	}

		
		public abstract string getNombre();
		public abstract int getDNI();
		
		public virtual bool sosMayor(Comparable c)
		{
			return(dni>((Persona)c).getDNI());
		}
		public virtual  bool sosMenor(Comparable c)
		{
			return(this.dni < ((Persona)c).getDNI());
		}
		public virtual bool sosIgual(Comparable c)
		{
		return(dni==((Persona)c).getDNI());
		}
		
		public override string ToString()
		{
			return this.nombre+" "+"DNI-->"+this.dni; //LO HAGO PARA SABER CUALES SON LOS DNI.
		}
		

		
	}
}
