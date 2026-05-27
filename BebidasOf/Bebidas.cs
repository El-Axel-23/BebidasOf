using System;
using System.Collections.Generic;
using System.Text;

namespace BebidasOf
{
    internal class Bebidas : Program
    {

        protected string nombre;
        protected string tamaño;
        protected float precio;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public string Tamaño
        {
            get { return tamaño; }
            set { tamaño = value; }
        }
        public float Precio
        {
            get { return precio; }
            set
            {
                if (precio > 0)
                {
                    precio = value;
                }
                else
                {
                    precio = -1;
                }
            }
        }
        //constructor
        public Bebidas()
        {
            precio = 0;
            nombre = "";
            tamaño = "";
        }
        //constructor parametrizado
        public Bebidas(string _nombre, string _tamaño, float _precio)
        {
            this.nombre = _nombre;
            this.tamaño = _tamaño;
            this.precio = _precio;
        }
        //////////////////////////////////
        ///Metodo Prepaprar


        public virtual string Preparar()
        {
            return $"Preparando {nombre} de tamaño {tamaño} con un precio de {precio}";
        }

        public void Descuento(float descuento)
        {
            precio = precio * (1 - (descuento / 100));
        }
    }
}
