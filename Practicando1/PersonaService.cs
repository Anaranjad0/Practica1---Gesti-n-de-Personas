using System.Text.Json;
namespace Practicando1
{
    public class PersonaService
    {
        // Mantener la lista como campo estático para evitar uso de variable no inicializada
        private static List<Persona> personaList = new List<Persona>();

        public static void MenuPrincipal()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- PRACTICANDO EN CONSOLA ---");
                Console.WriteLine("\n\nQué desea hacer?");
                Console.WriteLine("1. Ingresar personas");
                Console.WriteLine("2. Mostrar personas");
                Console.WriteLine("3. Obtener detalle de una persona");
                Console.WriteLine("4. Guardar personas en archivo");
                Console.WriteLine("5. Cargar personas desde archivo");
                Console.WriteLine("6. Salir");

                if (!int.TryParse(Console.ReadLine(), out int eleccion))
                {
                    Console.WriteLine("Entrada no válida.");
                    continue;
                }

                switch (eleccion)
                {
                    case 1:
                        Console.WriteLine("Cuantas personas desea ingresar?");
                        if (!int.TryParse(Console.ReadLine(), out int cantidadPersonas) || cantidadPersonas <= 0)
                        {
                            Console.WriteLine("Cantidad no válida.");
                            Console.ReadKey();
                            break;
                        }
                        List<Persona> nuevas = IngresarPersonas(cantidadPersonas);
                        personaList.AddRange(nuevas);
                        Console.ReadKey();
                        break;

                    case 2:
                        Console.WriteLine("Se muestran las personas guardadas:");
                        if (personaList.Count > 0)
                        {
                            MostrarPersonas(personaList);
                        }
                        else
                        {
                            Console.WriteLine("No hay personas guardadas.");
                        }
                        Console.ReadKey();
                        break;

                    case 3:
                        Console.WriteLine("Ingrese el número de la persona que desea obtener detalle:");
                        if (!int.TryParse(Console.ReadLine(), out int numeroPersona))
                        {
                            Console.WriteLine("Entrada no válida.");
                            Console.ReadKey();
                            break;
                        }
                        int indice = numeroPersona - 1;
                        ObtenerDescripcion(personaList, indice);
                        Console.ReadKey();
                        break;

                    case 4:
                        if (personaList.Count > 0)
                        {
                            GuardarEnArchivo(personaList);
                            Console.WriteLine("Personas guardadas en personas.json");
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("No hay personas para guardar.");
                        }
                        Console.ReadKey();
                        break;

                    case 5:
                        Console.WriteLine("Se cargan personas desde personas.json");
                        CargarDesdeArchivo();
                        Console.WriteLine("Personas cargadas correctamente.");
                        Console.ReadKey();
                        break;

                    case 6:
                        return;

                    default:
                        Console.WriteLine("Opción no válida.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        public static List<Persona> IngresarPersonas(int cantidadPersonas)
        {
            List<Persona> personaList = new List<Persona>();
            for (int i = 0; i < cantidadPersonas; i++)
            {
                Console.Clear();
                Console.WriteLine("Ingrese un nombre:");
                string name = Console.ReadLine();
                Console.WriteLine("Ingrese la edad:");
                int age = int.Parse(Console.ReadLine());
                Persona persona = new Persona(name, age);
                personaList.Add(persona);
            }
            return personaList;
        }

        public static void MostrarPersonas(List<Persona> personaList)
        {
            Console.Clear();
            Console.WriteLine("Se muestran resultados guardados:");
            for (int i = 0; i < personaList.Count; i++)
            {
                Console.WriteLine($"\nPersona número {i + 1}:");
                Console.WriteLine($"{personaList[i].Name} tiene {personaList[i].Age} años.");
            }
        }

        public static void ObtenerDescripcion(List<Persona> personaList, int indice)
        {
            if (indice >= 0 && indice < personaList.Count)
            {
                Persona p = personaList[indice];
                Console.WriteLine($"\nDetalle de la persona número {indice + 1}:");
                Console.WriteLine($"Nombre: {p.Name}");
                if (p.Age < 18)
                {
                    Console.WriteLine("Es menor de edad.");
                }
                else
                {
                    Console.WriteLine("Es mayor de edad.");
                }
            }
            else
            {
                Console.WriteLine("Número de persona fuera de rango.");
            }
        }

        public static void GuardarEnArchivo(List<Persona> personaList) 
        {
            string jsonString = JsonSerializer.Serialize(personaList);
            File.WriteAllText("personas.json", jsonString);
        }

        public static void CargarDesdeArchivo() 
        {
            if (File.Exists("personas.json"))
            {
                string jsonString = File.ReadAllText("personas.json");
                personaList = JsonSerializer.Deserialize<List<Persona>>(jsonString) ?? new List<Persona>();
            }
        }
    }
}

