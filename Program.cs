using System;

class Program
{
    static void Main()
    {
        // DATOS INICIALES
        int pinSecreto = 1234;
        double saldo = 1000.0;
        int intentosMaximos = 3;
        int intentos = 0;
        bool accesoCorrecto = false;

        // 1. CONTROL DE ACCESO
        while (intentos < intentosMaximos && !accesoCorrecto)
        {
            Console.Write("Introduce tu PIN: ");
            int pinIntroducido = Convert.ToInt32(Console.ReadLine());

            if (pinIntroducido == pinSecreto)
            {
                Console.WriteLine("Bienvenido al cajero.");
                accesoCorrecto = true;
            }
            else
            {
                intentos++;
                Console.WriteLine("PIN incorrecto. Te quedan "
                    + (intentosMaximos - intentos) + " intentos.");
            }
        }

        // BLOQUEO DE TARJETA
        if (!accesoCorrecto)
        {
            Console.WriteLine("Tarjeta bloqueada. Contacte con su banco.");
            return;
        }

        // 2. MENU PRINCIPAL
        int opcion;

        do
        {
            Console.WriteLine("\n=== CAJERO AUTOMATICO ===");
            Console.WriteLine("1. Consultar saldo");
            Console.WriteLine("2. Ingresar dinero");
            Console.WriteLine("3. Retirar dinero");
            Console.WriteLine("4. Simular ahorro mensual");
            Console.WriteLine("5. Salir");

            Console.Write("Elige una opcion: ");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                // 3. CONSULTAR SALDO
                case 1:
                    Console.WriteLine("Tu saldo actual es: " + saldo + " €");
                    break;

                // 3. INGRESAR DINERO
                case 2:
                    Console.Write("Introduce la cantidad a ingresar: ");
                    double ingreso = Convert.ToDouble(Console.ReadLine());

                    if (ingreso <= 0)
                    {
                        Console.WriteLine("Error: la cantidad debe ser mayor que 0.");
                    }
                    else
                    {
                        saldo = saldo + ingreso;
                        Console.WriteLine("Ingreso realizado correctamente.");
                        Console.WriteLine("Nuevo saldo: " + saldo + " €");
                    }
                    break;

                // 3. RETIRAR DINERO
                case 3:
                    Console.Write("Introduce la cantidad a retirar: ");
                    double retirada = Convert.ToDouble(Console.ReadLine());

                    if (retirada <= 0)
                    {
                        Console.WriteLine("Error: la cantidad debe ser mayor que 0.");
                    }
                    else if (retirada > saldo)
                    {
                        Console.WriteLine("Error: saldo insuficiente.");
                    }
                    else
                    {
                        saldo = saldo - retirada;
                        Console.WriteLine("Retirada realizada correctamente.");
                        Console.WriteLine("Nuevo saldo: " + saldo + " €");
                    }
                    break;

                // 4. SIMULAR AHORRO MENSUAL
                case 4:
                    Console.WriteLine("\n--- Simulacion de ahorro ---");

                    Console.Write("Cuantos meses quieres simular? ");
                    int meses = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Cuanto dinero aportarás cada mes? ");
                    double aportacion = Convert.ToDouble(Console.ReadLine());

                    if (meses <= 0)
                    {
                        Console.WriteLine("El numero de meses debe ser mayor que 0.");
                    }
                    else
                    {
                        double saldoSimulado = saldo;

                        for (int i = 1; i <= meses; i++)
                        {
                            saldoSimulado = saldoSimulado + aportacion;

                            Console.WriteLine("Mes " + i + ": "
                                + saldoSimulado + " €");
                        }

                        Console.WriteLine("Simulacion finalizada.");
                        Console.WriteLine("Tu saldo real sigue siendo: "
                            + saldo + " €");
                    }
                    break;

                // 5. SALIR
                case 5:
                    Console.WriteLine("Gracias por utilizar nuestro cajero.");
                    break;

                // OPCION NO VALIDA
                default:
                    Console.WriteLine("Opcion no valida. Intentalo de nuevo.");
                    break;
            }

        } while (opcion != 5);
    }
}

