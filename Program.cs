namespace carros
{
    class Program
    {
        public static void Main(string[] args)
        {
            // metodo sin return
            sumaNumeros(2,3);
            
            // metodo con return
            Console.WriteLine(divisionNumeros(16, 3));
            
            // metodo con flecha =>
            Console.WriteLine(restaNumeros(3,7));

            // Metodo con parametro opcional (1)
            Console.WriteLine(SumaOpcional(3, 7));
            
            // Metodo con parametro opcional (2)
            Console.WriteLine(Multiplicacion(3,4));

            
            
            // SIMPLIFICACION DE CONDICIONAL IF:
            // Funciona de esta manera cuando la expresion solo tiene una unica linea
            int edad = -8;
            if (edad >= 0 && edad <= 12) Console.WriteLine($"Es un niño porque tiene {edad} años.");
            else if (edad >= 13 && edad <= 17) Console.WriteLine($"Es un adolescente porque tiene {edad} años.");
            else if (edad > 18) Console.WriteLine($"Es un adulto porque tiene {edad} años.");
            else Console.WriteLine("Edad incorrecta.");

        }




        // Metodo con SIN RETURN:
        static void sumaNumeros(int num1, int num2)
        {
            Console.WriteLine($"La suma de {num1} + {num2} es: {num1 + num2}");
        }
        
        // Metodo CON RETURN:
        static double divisionNumeros (double numero1, double numero2)
        {
            double resultado = numero1 / numero2;
            return resultado;
        }
        
        // Metodo CON RETURN => flecha      (se elimina el retur[aplica para una sola linea])
        static double restaNumeros(int number1, int number2) => number1 - number2;
        
        
        /* SOBRECARGA DE METODOS:
            Podemos tener dos o mas métodos con el mismo nombre, siempre y cuando:
            1) Reciban diferente tipo de datos en los parametros.   o 
            2) Reciban diferente cantidad de parametros.
        */
        
        // 1) Dif. tipo de datos en param
        static double restaNumeros(double number111, double number222) => number111 - number222;
        
        // 2) Dif cant. de parametros
        static double restaNumeros(int number11, int number22, int number33) => number11 - number22 - number33;
        
        
        
        /* PARAMETROS OPCIONALES:
            Es un metodo normal, con la particularidad de que uno de o mas de sus parametros son opcionales, 
            no es obligatorio declararlos al declarar el método.
            El parametro opcional debe ir SIEMPRE al final.
            En el ejemplo, el opcional es var3. Importante declararlo alli como 0 para que tome por defecto ese valor.
        */
        static double SumaOpcional(int var1, double var2, double var3 = 0) => var1 + var2 + var3;
        // Resultado = 10

        // Opcional con valor de 1, ya que es operacion de multiplicacion, si fuera cero, se anularia tod
        static double Multiplicacion(double var_11, double var_22, double var_33 = 1) => var_11 * var_22 * var_33;

    }
    
}
