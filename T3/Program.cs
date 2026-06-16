using T3;

Grafo g = new Grafo(10);
int op;

do
{
    Console.Clear();
    Console.WriteLine("*******Uber******");
    Console.WriteLine("1 Agregar Carro");
    Console.WriteLine("2 Agregar Arista");
    Console.WriteLine("3 Asignar Ubicaciones");
    Console.WriteLine("4 Taxis Cercanos");
    Console.WriteLine("5 Distancia");
    Console.WriteLine("6 Tomar Taxi");
    Console.WriteLine("7 Modificar Tipo");
    Console.WriteLine("9 Salir");

    Console.Write("Opción: ");

    if (!int.TryParse(Console.ReadLine(), out op))
        op = 0;

    switch (op)
    {
        case 1:
            {
                Carro c = new Carro();

                Console.Write("Placa: ");
                c.Placa = Console.ReadLine();

                Console.Write("Color: ");
                c.Color = Console.ReadLine();

                Console.Write("Tipo: ");
                c.Tipo = Console.ReadLine();

                if (c.Tipo.ToLower() == "taxi")
                {
                    Console.Write("Precio/min: ");
                    double.TryParse(Console.ReadLine(), out c.PrecioMin);
                }
                else
                {
                    c.PrecioMin = 0;
                    c.Vertice = -1;
                }

                if (g.AgregarCarro(c))
                    Console.WriteLine("Carro agregado");
                else
                    Console.WriteLine("Error");
                break;
            }

        case 2:
            {
                Console.Write("Origen (0-9): ");
                if (!int.TryParse(Console.ReadLine(), out int o) || o < 0 || o >= 10)
                {
                    Console.WriteLine(" Nodo inválido");
                    break;
                }

                Console.Write("Destino (0-9): ");
                if (!int.TryParse(Console.ReadLine(), out int d) || d < 0 || d >= 10)
                {
                    Console.WriteLine(" Nodo inválido");
                    break;
                }

                Console.Write("Distancia: ");
                int.TryParse(Console.ReadLine(), out int dist);

                Console.Write("Tiempo: ");
                int.TryParse(Console.ReadLine(), out int t);

                if (g.AgregarArista(o, d, dist, t))
                    Console.WriteLine("Arista agregada");
                else
                    Console.WriteLine(" Ya existe o error");
                break;
            }

        case 3:
            g.AsignarUbicaciones();
            Console.WriteLine(" Ubicaciones asignadas");
            break;

        case 4:
            {
                Console.Write("Nodo (0-9): ");
                if (!int.TryParse(Console.ReadLine(), out int n) || n < 0 || n >= 10)
                {
                    Console.WriteLine(" Nodo inválido");
                    break;
                }

                Nodo aux = g.ObtenerLista(n).ObtenerPrimero();

                if (aux == null)
                {
                    Console.WriteLine("No hay conexiones");
                    break;
                }

                Console.WriteLine("Taxis encontrados:");

                while (aux != null)
                {
                    if (g.EsTaxiEnVertice(aux.Destino))
                        Console.WriteLine($"Taxi en nodo {aux.Destino}");

                    Nodo aux2 = g.ObtenerLista(aux.Destino).ObtenerPrimero();

                    while (aux2 != null)
                    {
                        if (g.EsTaxiEnVertice(aux2.Destino))
                            Console.WriteLine($"Taxi a 2 niveles en nodo {aux2.Destino}");

                        aux2 = aux2.Siguiente;
                    }

                    aux = aux.Siguiente;
                }

                break;
            }

        case 5:
            {
                Console.Write("Origen: ");
                int.TryParse(Console.ReadLine(), out int oi);

                Console.Write("Destino: ");
                int.TryParse(Console.ReadLine(), out int di);

                Console.WriteLine(g.ConectadoNivel3(oi, di)
                    ? " Conectados hasta nivel 3"
                    : " No conectados");

                break;
            }

        case 6:
            {
                Console.Write("Origen: ");
                int.TryParse(Console.ReadLine(), out int or);

                Console.Write("Destino: ");
                int.TryParse(Console.ReadLine(), out int de);

                if (!g.ConectadoNivel3(or, de))
                {
                    Console.WriteLine(" La ruta supera 3 niveles");
                    break;
                }

                var lista = g.ObtenerCarros();

                Console.WriteLine(" Taxis disponibles:");

                for (int i = 0; i < g.CantidadCarros(); i++)
                {
                    if (lista[i] != null &&
                        lista[i].Tipo.ToLower() == "taxi")
                    {
                        double costo = lista[i].PrecioMin * 10;

                        Console.WriteLine($"[{i}] {lista[i].Placa} → S/ {costo}");
                    }
                }

                break;
            }

        case 7:
            {
                Console.Write("Índice del carro: ");
                int.TryParse(Console.ReadLine(), out int idx);

                Console.Write("Tipo (Taxi/Particular): ");
                string tipo = Console.ReadLine();

                double precio = 0;

                if (tipo.ToLower() == "taxi")
                {
                    Console.Write("Precio: ");
                    double.TryParse(Console.ReadLine(), out precio);
                }

                g.ModificarTipo(idx, tipo, precio);

                Console.WriteLine(" Tipo actualizado");

                break;
            }
    }
    Console.ReadKey();

} while (op != 9);