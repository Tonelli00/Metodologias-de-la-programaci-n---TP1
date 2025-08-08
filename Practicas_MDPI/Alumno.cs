/*
 * Creado por SharpDevelop.
 * Usuario: tonel
 * Fecha: 28/3/2025
 * Hora: 17:09
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace Practicas_MDPI
{
	//Ejercicio 12 practica 1
	public class Alumno:Persona
	{
		private int legajo; 
		private int promedio;
		
		public Alumno(string nombre,int dni,int l,int p):base(nombre,dni)
		{
			this.legajo=l;
			this.promedio=p;
			
		}
	
		public override string getNombre()
		{
			return this.nombre;
		}
		public override int getDNI()
		{return this.dni;}
		
		public int getPROMEDIO(){
			return this.promedio;
		}
		
		public int getLEGAJO(){
		return this.legajo;
		}
		
		public override bool sosMayor(Comparable c)
		{
			return(this.promedio>((Alumno)c).getPROMEDIO());
		}
		public override bool sosMenor(Comparable c)
		{
			return(this.promedio<((Alumno)c).getPROMEDIO());
		}
		public override bool sosIgual(Comparable c)
		{
			return(this.promedio==((Numero)c).getValor()); //Lo casteo a numero porque se que al final para usar el metodo contiene de colecccionable compara numeros. 
			//Ya que nosotros le ingresamos un numero y lo va a comparar con el promedio.
		}
		public override string ToString(){
			return this.getNombre()+"|LONGITUD NOMBRE:"+this.getNombre().Length+ "|-DNI:"+ this.getDNI()+"|-PROMEDIO:"+this.getPROMEDIO()+ "|-LEGAJO:"+ this.getLEGAJO() ;
		}
		
		

	}
}
