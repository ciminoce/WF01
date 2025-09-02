namespace WF.Consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Suma de dos números ---");
            double numero1 = ObtenerNumeroValido("Ingrese el primer número: ");
            double numero2 = ObtenerNumeroValido("Ingrese el segundo número: ");

            double suma = numero1 + numero2;
            Console.WriteLine($"La suma de {numero1} y {numero2} es: {suma}");
        }

        public static double ObtenerNumeroValido(string mensaje)
        {
            double numero;
            bool esValido;
            do
            {
                Console.Write(mensaje);
                esValido = double.TryParse(Console.ReadLine(), out numero);
                if (!esValido)
                {
                    Console.WriteLine("Entrada no válida. Por favor, ingrese un número.");
                }
            } while (!esValido);
            return numero;
        }
    }
}
