using System;
using System.Collections.Generic;

namespace EstructurasLinealesCompletas
{
    // =============================================
    // ESTRUCTURAS BÁSICAS DE NODOS
    // =============================================

    public class Node<T>
    {
        public T Data { get; set; }
        public Node<T> Next { get; set; }

        public Node(T data)
        {
            Data = data;
            Next = null;
        }
    }

    public class DoubleNode<T>
    {
        public T Data { get; set; }
        public DoubleNode<T> Next { get; set; }
        public DoubleNode<T> Previous { get; set; }

        public DoubleNode(T data)
        {
            Data = data;
            Next = null;
            Previous = null;
        }
    }

    // =============================================
    // IMPLEMENTACIONES DE ESTRUCTURAS
    // =============================================

    // PILA (STACK)
    public class LinkedStack<T>
    {
        private Node<T> top;
        private int count;

        public int Count => count;
        public bool IsEmpty => top == null;

        public void Push(T data)
        {
            Node<T> newNode = new Node<T>(data);
            newNode.Next = top;
            top = newNode;
            count++;
        }

        public T Pop()
        {
            if (IsEmpty)
                throw new InvalidOperationException("La pila está vacía");

            T data = top.Data;
            top = top.Next;
            count--;
            return data;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("La pila está vacía");

            return top.Data;
        }

        public void Clear()
        {
            top = null;
            count = 0;
        }
    }

    // COLA (QUEUE)
    public class LinkedQueue<T>
    {
        private Node<T> front;
        private Node<T> rear;
        private int count;

        public int Count => count;
        public bool IsEmpty => front == null;

        public void Enqueue(T data)
        {
            Node<T> newNode = new Node<T>(data);

            if (rear == null)
            {
                front = rear = newNode;
            }
            else
            {
                rear.Next = newNode;
                rear = newNode;
            }
            count++;
        }

        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("La cola está vacía");

            T data = front.Data;
            front = front.Next;

            if (front == null)
                rear = null;

            count--;
            return data;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("La cola está vacía");

            return front.Data;
        }

        public void Clear()
        {
            front = rear = null;
            count = 0;
        }
    }

    // COLA DOBLE (DEQUE)
    public class LinkedDeque<T>
    {
        private DoubleNode<T> front;
        private DoubleNode<T> rear;
        private int count;

        public int Count => count;
        public bool IsEmpty => front == null;

        public void InsertFront(T data)
        {
            DoubleNode<T> newNode = new DoubleNode<T>(data);

            if (front == null)
            {
                front = rear = newNode;
            }
            else
            {
                newNode.Next = front;
                front.Previous = newNode;
                front = newNode;
            }
            count++;
        }

        public void InsertRear(T data)
        {
            DoubleNode<T> newNode = new DoubleNode<T>(data);

            if (rear == null)
            {
                front = rear = newNode;
            }
            else
            {
                newNode.Previous = rear;
                rear.Next = newNode;
                rear = newNode;
            }
            count++;
        }

        public T DeleteFront()
        {
            if (IsEmpty)
                throw new InvalidOperationException("El deque está vacío");

            T data = front.Data;
            front = front.Next;

            if (front == null)
                rear = null;
            else
                front.Previous = null;

            count--;
            return data;
        }

        public T DeleteRear()
        {
            if (IsEmpty)
                throw new InvalidOperationException("El deque está vacío");

            T data = rear.Data;
            rear = rear.Previous;

            if (rear == null)
                front = null;
            else
                rear.Next = null;

            count--;
            return data;
        }

        public T PeekFront()
        {
            if (IsEmpty)
                throw new InvalidOperationException("El deque está vacío");

            return front.Data;
        }

        public T PeekRear()
        {
            if (IsEmpty)
                throw new InvalidOperationException("El deque está vacío");

            return rear.Data;
        }

        public void Clear()
        {
            front = rear = null;
            count = 0;
        }
    }

    // =============================================
    // CLASES PARA LOS DATOS DE CADA EJERCICIO
    // =============================================

    // Ejercicio 1 - Pila: Acciones de Editor
    public class EditorAction
    {
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaHora { get; set; }

        public EditorAction(string tipo, string descripcion)
        {
            Tipo = tipo;
            Descripcion = descripcion;
            FechaHora = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{FechaHora:HH:mm:ss}] {Tipo}: {Descripcion}";
        }
    }

    // Ejercicio 2 - Pila: Navegación
    public class SeccionNavegacion
    {
        public string Nombre { get; set; }
        public DateTime HoraIngreso { get; set; }

        public SeccionNavegacion(string nombre)
        {
            Nombre = nombre;
            HoraIngreso = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Nombre} - Ingresó: {HoraIngreso:HH:mm:ss}";
        }
    }

    // Ejercicio 1 - Cola: Clientes
    public class Cliente
    {
        public int NumeroTurno { get; set; }
        public string Nombre { get; set; }
        public string Tramite { get; set; }

        public Cliente(int numero, string nombre, string tramite)
        {
            NumeroTurno = numero;
            Nombre = nombre;
            Tramite = tramite;
        }

        public override string ToString()
        {
            return $"Turno {NumeroTurno}: {Nombre} - {Tramite}";
        }
    }

    // Ejercicio 2 - Cola: Impresión
    public class DocumentoImpresion
    {
        public string NombreArchivo { get; set; }
        public int CantidadPaginas { get; set; }
        public string Usuario { get; set; }

        public DocumentoImpresion(string archivo, int paginas, string usuario)
        {
            NombreArchivo = archivo;
            CantidadPaginas = paginas;
            Usuario = usuario;
        }

        public override string ToString()
        {
            return $"{NombreArchivo} ({CantidadPaginas} páginas) - {Usuario}";
        }
    }

    // Ejercicio 1 - Deque: Historial Navegador
    public class PaginaWeb
    {
        public string URL { get; set; }
        public DateTime FechaVisita { get; set; }

        public PaginaWeb(string url)
        {
            URL = url;
            FechaVisita = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{URL} - {FechaVisita:HH:mm:ss}";
        }
    }

    // Ejercicio 2 - Deque: Tareas
    public class Tarea
    {
        public string Descripcion { get; set; }
        public string Prioridad { get; set; } // "Alta" o "Normal"
        public int TiempoEstimado { get; set; } // en minutos

        public Tarea(string descripcion, string prioridad, int tiempo)
        {
            Descripcion = descripcion;
            Prioridad = prioridad;
            TiempoEstimado = tiempo;
        }

        public override string ToString()
        {
            return $"[{Prioridad}] {Descripcion} ({TiempoEstimado} min)";
        }
    }

    // =============================================
    // PROGRAMA PRINCIPAL
    // =============================================

    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Sistema de Estructuras Lineales - Diego Hernández - 2500508";

            while (true)
            {
                Console.Clear();
                MostrarMenuPrincipal();
                string opcion = Console.ReadLine();
                ProcesarOpcionMenu(opcion);
            }
        }

        static void MostrarMenuPrincipal()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("    SISTEMA DE ESTRUCTURAS LINEALES DINÁMICAS");
            Console.WriteLine("         Diego Hernández - 2500508");
            Console.WriteLine("==================================================\n");

            Console.WriteLine("=== PILAS (STACKS) ===");
            Console.WriteLine("1. Ejercicio 1 - Deshacer Cambios en Editor");
            Console.WriteLine("2. Ejercicio 2 - Navegación con Retroceso\n");

            Console.WriteLine("=== COLAS (QUEUES) ===");
            Console.WriteLine("3. Ejercicio 1 - Sistema de Turnos");
            Console.WriteLine("4. Ejercicio 2 - Procesamiento de Impresión\n");

            Console.WriteLine("=== COLAS DOBLES (DEQUES) ===");
            Console.WriteLine("5. Ejercicio 1 - Historial de Navegador");
            Console.WriteLine("6. Ejercicio 2 - Gestión de Tareas\n");

            Console.WriteLine("0. Salir");
            Console.Write("\nSelecciona una opción: ");
        }

        static void ProcesarOpcionMenu(string opcion)
        {
            switch (opcion)
            {
                case "1":
                    EjercicioPilaEditor();
                    break;
                case "2":
                    EjercicioPilaNavegacion();
                    break;
                case "3":
                    EjercicioColaTurnos();
                    break;
                case "4":
                    EjercicioColaImpresion();
                    break;
                case "5":
                    EjercicioDequeNavegador();
                    break;
                case "6":
                    EjercicioDequeTareas();
                    break;
                case "0":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("\n❌ Opción no válida. Presiona cualquier tecla...");
                    Console.ReadKey();
                    break;
            }
        }

        // =============================================
        // IMPLEMENTACIÓN DE EJERCICIOS
        // =============================================

        // EJERCICIO 1 - PILA: EDITOR
        static void EjercicioPilaEditor()
        {
            Console.Clear();
            Console.WriteLine("=== EJERCICIO 1 - SISTEMA DE DESHACER CAMBIOS EN EDITOR ===\n");

            LinkedStack<EditorAction> pilaAcciones = new LinkedStack<EditorAction>();

            // Simular 5 acciones
            Console.WriteLine("📝 Simulando 5 acciones del usuario:\n");

            pilaAcciones.Push(new EditorAction("Insertar texto", "Agregó 'Hola mundo' al documento"));
            Console.WriteLine($"1. {pilaAcciones.Peek()}");

            pilaAcciones.Push(new EditorAction("Aplicar formato", "Cambió fuente a Arial, tamaño 12"));
            Console.WriteLine($"2. {pilaAcciones.Peek()}");

            pilaAcciones.Push(new EditorAction("Insertar texto", "Escribió párrafo de introducción"));
            Console.WriteLine($"3. {pilaAcciones.Peek()}");

            pilaAcciones.Push(new EditorAction("Borrar texto", "Eliminó última línea"));
            Console.WriteLine($"4. {pilaAcciones.Peek()}");

            pilaAcciones.Push(new EditorAction("Aplicar formato", "Negrita en título principal"));
            Console.WriteLine($"5. {pilaAcciones.Peek()}");

            // Mostrar última acción
            Console.WriteLine($"\n🔍 Última acción registrada (Peek): {pilaAcciones.Peek()}");

            // Deshacer 3 acciones
            Console.WriteLine("\n⏪ Ejecutando funcionalidad DESHACER (3 operaciones Pop):");
            for (int i = 1; i <= 3; i++)
            {
                EditorAction accionDeshecha = pilaAcciones.Pop();
                Console.WriteLine($"   Deshacer {i}: {accionDeshecha}");
            }

            // Mostrar acciones restantes
            Console.WriteLine($"\n📊 Acciones restantes después del deshacer: {pilaAcciones.Count}");

            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // EJERCICIO 2 - PILA: NAVEGACIÓN
        static void EjercicioPilaNavegacion()
        {
            Console.Clear();
            Console.WriteLine("=== EJERCICIO 2 - NAVEGACIÓN INTERNA CON RETROCESO ===\n");

            LinkedStack<SeccionNavegacion> pilaNavegacion = new LinkedStack<SeccionNavegacion>();

            // Simular 6 secciones visitadas
            Console.WriteLine("🧭 Simulando recorrido por 6 secciones:\n");

            string[] secciones = {
                "Inicio", "Configuración", "Perfil Usuario",
                "Reportes", "Estadísticas", "Ayuda"
            };

            foreach (string seccion in secciones)
            {
                pilaNavegacion.Push(new SeccionNavegacion(seccion));
                Console.WriteLine($"→ Navegó a: {seccion}");
            }

            // Retroceder 3 pasos
            Console.WriteLine($"\n🔄 Sección actual: {pilaNavegacion.Peek().Nombre}");
            Console.WriteLine("\n⏮️  Regresando 3 pasos:\n");

            for (int i = 1; i <= 3; i++)
            {
                SeccionNavegacion anterior = pilaNavegacion.Pop();
                Console.WriteLine($"   Retroceso {i}: {anterior.Nombre} → {pilaNavegacion.Peek().Nombre}");
                Console.WriteLine($"   Sección actual después del retroceso {i}: {pilaNavegacion.Peek().Nombre}\n");
            }

            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // EJERCICIO 1 - COLA: TURNOS
        static void EjercicioColaTurnos()
        {
            Console.Clear();
            Console.WriteLine("=== EJERCICIO 1 - SISTEMA DE TURNOS EN CENTRO DE ATENCIÓN ===\n");

            LinkedQueue<Cliente> colaClientes = new LinkedQueue<Cliente>();

            // Ingresar 5 clientes
            Console.WriteLine("👥 Ingresando 5 clientes a la cola:\n");

            colaClientes.Enqueue(new Cliente(1, "María González", "Apertura de cuenta"));
            colaClientes.Enqueue(new Cliente(2, "Carlos López", "Consulta de saldo"));
            colaClientes.Enqueue(new Cliente(3, "Ana Martínez", "Pago de servicios"));
            colaClientes.Enqueue(new Cliente(4, "Pedro Sánchez", "Transferencia bancaria"));
            colaClientes.Enqueue(new Cliente(5, "Laura Díaz", "Solicitud de tarjeta"));

            // Mostrar cola inicial
            Console.WriteLine("Cola inicial de clientes:");
            MostrarColaClientes(colaClientes);

            // Atender 2 primeros clientes
            Console.WriteLine("\n🔄 Atendiendo a los 2 primeros clientes:\n");
            for (int i = 1; i <= 2; i++)
            {
                Cliente atendido = colaClientes.Dequeue();
                Console.WriteLine($"   Atendiendo: {atendido}");
            }

            // Mostrar siguiente cliente
            Console.WriteLine($"\n🔍 Siguiente cliente por atender (Peek): {colaClientes.Peek()}");

            // Mostrar clientes restantes
            Console.WriteLine($"\n📊 Clientes restantes en la cola: {colaClientes.Count}");

            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

        static void MostrarColaClientes(LinkedQueue<Cliente> cola)
        {
            // Para mostrar sin modificar la cola, necesitamos una copia temporal
            var tempCola = new LinkedQueue<Cliente>();
            int posicion = 1;

            while (!cola.IsEmpty)
            {
                Cliente cliente = cola.Dequeue();
                Console.WriteLine($"   {posicion}. {cliente}");
                tempCola.Enqueue(cliente);
                posicion++;
            }

            // Restaurar la cola original
            while (!tempCola.IsEmpty)
            {
                cola.Enqueue(tempCola.Dequeue());
            }
        }

        // EJERCICIO 2 - COLA: IMPRESIÓN
        static void EjercicioColaImpresion()
        {
            Console.Clear();
            Console.WriteLine("=== EJERCICIO 2 - PROCESAMIENTO DE TAREAS DE IMPRESIÓN ===\n");

            LinkedQueue<DocumentoImpresion> colaImpresion = new LinkedQueue<DocumentoImpresion>();

            // Registrar 5 trabajos
            Console.WriteLine("🖨️  Registrando 5 trabajos de impresión:\n");

            colaImpresion.Enqueue(new DocumentoImpresion("Informe Mensual.pdf", 25, "maria.gonzalez"));
            colaImpresion.Enqueue(new DocumentoImpresion("Presentación.pptx", 15, "carlos.lopez"));
            colaImpresion.Enqueue(new DocumentoImpresion("Contrato Legal.doc", 8, "ana.martinez"));
            colaImpresion.Enqueue(new DocumentoImpresion("Facturas.xlsx", 5, "pedro.sanchez"));
            colaImpresion.Enqueue(new DocumentoImpresion("Manual Usuario.pdf", 42, "laura.diaz"));

            // Mostrar cola inicial
            Console.WriteLine("Cola inicial de impresión:");
            MostrarColaImpresion(colaImpresion);

            // Procesar 3 trabajos
            Console.WriteLine("\n⚙️  Procesando los primeros 3 trabajos:\n");
            for (int i = 1; i <= 3; i++)
            {
                DocumentoImpresion procesado = colaImpresion.Dequeue();
                Console.WriteLine($"   Procesado: {procesado}");
            }

            // Mostrar archivos pendientes
            Console.WriteLine($"\n📊 Archivos pendientes de impresión: {colaImpresion.Count}");

            // Mostrar próximo archivo
            Console.WriteLine($"\n🔍 Próximo archivo a imprimir: {colaImpresion.Peek()}");

            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

        static void MostrarColaImpresion(LinkedQueue<DocumentoImpresion> cola)
        {
            var tempCola = new LinkedQueue<DocumentoImpresion>();
            int posicion = 1;

            while (!cola.IsEmpty)
            {
                DocumentoImpresion doc = cola.Dequeue();
                Console.WriteLine($"   {posicion}. {doc}");
                tempCola.Enqueue(doc);
                posicion++;
            }

            while (!tempCola.IsEmpty)
            {
                cola.Enqueue(tempCola.Dequeue());
            }
        }

        // EJERCICIO 1 - DEQUE: NAVEGADOR
        static void EjercicioDequeNavegador()
        {
            Console.Clear();
            Console.WriteLine("=== EJERCICIO 1 - HISTORIAL NAVEGABLE (NAVEGADOR WEB) ===\n");

            LinkedDeque<PaginaWeb> historial = new LinkedDeque<PaginaWeb>();

            // Visitar 5 páginas
            Console.WriteLine("🌐 Visitando 5 páginas web:\n");

            string[] paginas = {
                "https://www.google.com",
                "https://www.github.com",
                "https://www.stackoverflow.com",
                "https://www.microsoft.com",
                "https://www.visualstudio.com"
            };

            foreach (string pagina in paginas)
            {
                historial.InsertRear(new PaginaWeb(pagina));
                Console.WriteLine($"   Visitó: {pagina}");
            }

            Console.WriteLine($"\n📍 Página actual: {historial.PeekRear()}");

            // Retroceder 2 veces
            Console.WriteLine("\n⏪ Retrocediendo 2 veces:\n");
            for (int i = 1; i <= 2; i++)
            {
                PaginaWeb retrocedida = historial.DeleteRear();
                Console.WriteLine($"   Retroceso {i}: {retrocedida.URL}");
                Console.WriteLine($"   Página actual: {historial.PeekRear()}\n");
            }

            // Visitar nueva página
            Console.WriteLine("➕ Visitando nueva página:");
            historial.InsertRear(new PaginaWeb("https://www.docs.microsoft.com"));
            Console.WriteLine($"   Página actual: {historial.PeekRear()}\n");

            // Avanzar (simulado - en realidad insertaríamos desde pila forward)
            Console.WriteLine("⏩ Avanzando (simulación):");
            // En un navegador real, las páginas adelante se guardan en otra pila
            Console.WriteLine("   (En implementación real: se recuperaría de pila 'forward')");
            Console.WriteLine($"   Página actual sigue siendo: {historial.PeekRear()}");

            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // EJERCICIO 2 - DEQUE: TAREAS
        static void EjercicioDequeTareas()
        {
            Console.Clear();
            Console.WriteLine("=== EJERCICIO 2 - GESTIÓN DUAL DE TAREAS ===\n");

            LinkedDeque<Tarea> dequeTareas = new LinkedDeque<Tarea>();

            // Insertar 8 tareas mezclando prioridades
            Console.WriteLine("📋 Insertando 8 tareas con diferentes prioridades:\n");

            // Tareas de prioridad Alta (se insertan al frente)
            dequeTareas.InsertFront(new Tarea("Resolver error crítico en producción", "Alta", 120));
            dequeTareas.InsertFront(new Tarea("Atender reunión urgente con cliente", "Alta", 60));
            dequeTareas.InsertFront(new Tarea("Revisar servidor caído", "Alta", 45));
            dequeTareas.InsertFront(new Tarea("Backup de emergencia", "Alta", 30));

            // Tareas de prioridad Normal (se insertan al final)
            dequeTareas.InsertRear(new Tarea("Documentar código nuevo", "Normal", 90));
            dequeTareas.InsertRear(new Tarea("Revisar correos pendientes", "Normal", 45));
            dequeTareas.InsertRear(new Tarea("Actualizar documentación", "Normal", 60));
            dequeTareas.InsertRear(new Tarea("Capacitación equipo nuevo", "Normal", 120));

            // Mostrar estado inicial
            Console.WriteLine("Estado inicial del deque:");
            MostrarDequeTareas(dequeTareas);

            // Atender 3 tareas desde el frente
            Console.WriteLine("\n⚙️  Atendiendo 3 tareas desde el frente:\n");
            for (int i = 1; i <= 3; i++)
            {
                Tarea atendida = dequeTareas.DeleteFront();
                Console.WriteLine($"   Atendida {i}: {atendida}");

                Console.WriteLine($"\n   Estado después de atender tarea {i}:");
                MostrarDequeTareas(dequeTareas);
                Console.WriteLine();
            }

            // Mostrar tareas restantes
            Console.WriteLine($"\n📊 Tareas restantes en espera: {dequeTareas.Count}");

            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

        static void MostrarDequeTareas(LinkedDeque<Tarea> deque)
        {
            if (deque.IsEmpty)
            {
                Console.WriteLine("   (No hay tareas)");
                return;
            }

            // Crear una lista temporal para mostrar sin modificar
            var tareas = new List<Tarea>();
            var tempDeque = new LinkedDeque<Tarea>();

            // Extraer todas las tareas
            while (!deque.IsEmpty)
            {
                Tarea tarea = deque.DeleteFront();
                tareas.Add(tarea);
                tempDeque.InsertRear(tarea);
            }

            // Restaurar el deque original
            while (!tempDeque.IsEmpty)
            {
                deque.InsertRear(tempDeque.DeleteFront());
            }

            // Mostrar las tareas
            for (int i = 0; i < tareas.Count; i++)
            {
                string indicador = (i == 0) ? "FRONT → " : "         ";
                Console.WriteLine($"   {indicador}{i + 1}. {tareas[i]}");
            }
        }
    }
}