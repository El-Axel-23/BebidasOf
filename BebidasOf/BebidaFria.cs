using System;
using System.Collections.Generic;
using System.Text;

namespace BebidasOf
{
    internal class BebidaFria : Bebidas
    {
        //atributo
        private int hielo;
        //propiedad
        public int Hielo
        {
            get { return hielo; }
            set { hielo = value; }
        }
        //constructor
        public BebidaFria(string _nombre, string _tamaño, float _precio, int _Hielo) : base(_nombre, _tamaño, _precio)
        {
            hielo = _Hielo;
        }
        //metodo sobrescrito
        public override string Preparar()
        {
            return $"preparando un {nombre}, de tamaño {tamaño}, con {hielo} cubos de hielo, a ${precio}";
        }
        

    }
}
