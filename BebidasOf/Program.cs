namespace BebidasOf
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Arreglo basado en la superclase
            Bebidas[] pedido =
            {
                new BebidaCaliente("Café Americano", "Grande", 45.0f, 90),
                new BebidaFria("Frappé de Chocolate", "Mediano", 60.0f, 5),
                new BebidaCaliente("Chocolate Caliente", "Chico", 40.0f, 95),
                new BebidaFria("Limonada", "Grande", 35.0f, 8),
                new BebidaCaliente("Té", "Mediano", 30.0f, 80)
            };

            float total = 0;

            // Recorrer arreglo
            for (int i = 0; i < pedido.Length; i++)
            {
                // Mostrar preparación
                Console.WriteLine(pedido[i].Preparar());

                // Validar bebidas calientes
                if (pedido[i] is BebidaCaliente)
                {
                    BebidaCaliente caliente = (BebidaCaliente)pedido[i];

                    if (caliente.Temperatura > 88)
                    {
                        Console.WriteLine("[!] ADVERTENCIA: ¡Cuidado, bebida muy caliente!");
                    }
                }

                // Sumar precio
                total = total + pedido[i].Precio;

                Console.WriteLine();
            }

            Console.WriteLine("Total a pagar: $" + total);
        }
    }
}
