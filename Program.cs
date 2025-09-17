// See https://aka.ms/new-console-template for more information
using EspacioAccesoDatos;
using EspacioCadeteria;

Console.WriteLine("Seleccione el tipo de fuente de datos:");
        Console.WriteLine("1 - CSV");
        Console.WriteLine("2 - JSON");
        string opcion = Console.ReadLine();

        IAccesoADatos accesoDatos;

        if (opcion == "1")
        {
            accesoDatos = new AccesoADatosCSV();
            var cadeteria = accesoDatos.LeerCadeteria("Cadeteria.csv", "Cadetes.csv");
            Console.WriteLine($"Cadeteria cargada desde CSV: {cadeteria.Nombre}");
        }
        else
        {
            accesoDatos = new AccesoADatosJSON();
            var cadeteria = accesoDatos.LeerCadeteria("Cadeteria.json", ""); // segundo param no necesario en JSON
            Console.WriteLine($"Cadeteria cargada desde JSON: {cadeteria.Nombre}");
        }