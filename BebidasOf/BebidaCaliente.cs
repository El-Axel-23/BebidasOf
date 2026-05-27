using System;
using System.Collections.Generic;
using System.Text;

namespace BebidasOf
{
    internal class BebidaCaliente : Bebidas
    {
        // atributo
        private float temperatura;
        // propiedad
        public float Temperatura
        {
            get { return temperatura; }
            set { temperatura = value; }
        }
        // constructor
        public BebidaCaliente(string _nombre, string _tamaño, float _precio, float _temperatura)
            : base(_nombre, _tamaño, _precio)
        {
            this.temperatura = _temperatura;
        }
        // metodo sobrescrito
        public override string Preparar()
        {
            return $"Preparando {nombre} de tamaño {tamaño} " + $"con un precio de {precio} " + $"a una temperatura de {temperatura} grados";
        }
    }
}