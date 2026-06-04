using System;

namespace POO
{
    public class Vehiculos
    {
        public string marca;
        public string modelo;
        public bool tieneLuces;
        public int maxVelocity;

        private bool estado;

        public bool encender()
        {
            estado = true;
            return estado;
        }

        public bool apagar()
        {
            estado = false;
            return estado;
        }

        public bool estaEncendido()
        {
            return estado;
        }

        public string getEstado()
        {
            return estado ? "Encendido" : "Apagado";
        }
    }

    public class Automovil : Vehiculos
    {
        private string nombre;
        private int fila;
        private int columna;
        private int velocidadActual;
        private bool lucesEncendidas;
        private bool automatico;
        private char direccion;

        public Automovil(string name)
        {
            nombre = name;
            fila = 10;
            columna = 10;
            velocidadActual = 0;
            lucesEncendidas = false;
            automatico = false;
            direccion = 'D';
        }

        public void moverArriba()
        {
            fila--;
            direccion = 'W';
        }

        public void moverAbajo()
        {
            fila++;
            direccion = 'S';
        }

        public void moverIzquierda()
        {
            columna--;
            direccion = 'A';
        }

        public void moverDerecha()
        {
            columna++;
            direccion = 'D';
        }

        public void acelerar()
        {
            if (estaEncendido())
            {
                velocidadActual += 10;

                if (velocidadActual > maxVelocity)
                {
                    velocidadActual = maxVelocity;
                }

                automatico = true;
            }
        }

        public void frenar()
        {
            velocidadActual = 0;
            automatico = false;
        }

        public void encenderOApagarLuces()
        {
            if (tieneLuces)
            {
                lucesEncendidas = !lucesEncendidas;
            }
        }

        public void correrAutomatico()
        {
            if (automatico && velocidadActual > 0)
            {
                if (direccion == 'W')
                    fila--;

                else if (direccion == 'S')
                    fila++;

                else if (direccion == 'A')
                    columna--;

                else if (direccion == 'D')
                    columna++;
            }
        }

        public void limitarPantalla()
        {
            if (fila < 0) fila = 0;
            if (fila > 20) fila = 20;
            if (columna < 0) columna = 0;
            if (columna > 60) columna = 60;
        }

        public void dibujarCarro()
        {
            Console.Clear();

            Console.WriteLine("CRRO EN CONSOLA");
            Console.WriteLine("W = Arriba");
            Console.WriteLine("S = Abajo");
            Console.WriteLine("A = Izquierda");
            Console.WriteLine("D = Derecha");
            Console.WriteLine("R = Correr automatico");
            Console.WriteLine("G = Frenar");
            Console.WriteLine("T = Luces");
            Console.WriteLine("Q = Salir");
            Console.WriteLine();

            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Marca: " + marca);
            Console.WriteLine("Modelo: " + modelo);
            Console.WriteLine("Estado: " + getEstado());
            Console.WriteLine("Velocidad: " + velocidadActual + " km/h");
            Console.WriteLine("Automatico: " + (automatico ? "Si" : "No"));
            Console.WriteLine("Luces: " + (lucesEncendidas ? "Encendidas" : "Apagadas"));
            Console.WriteLine();

            for (int i = 0; i < fila; i++)
            {
                Console.WriteLine();
            }

            string espacio = new string(' ', columna);

            if (lucesEncendidas)
            {
                Console.WriteLine(espacio + "   --   --");
            }

            Console.WriteLine(espacio + "   ______");
            Console.WriteLine(espacio + " _/|_||_|\\_");
            Console.WriteLine(espacio + "(   _    _ )");
            Console.WriteLine(espacio + " '-_)--(_)-'");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Automovil carro = new Automovil("El Rayo");

            carro.marca = "Toyota";
            carro.modelo = "Corolla";
            carro.maxVelocity = 180;
            carro.tieneLuces = true;

            carro.encender();

            ConsoleKey tecla;

            do
            {
                carro.dibujarCarro();

                tecla = Console.ReadKey(true).Key;

                if (tecla == ConsoleKey.W)
                {
                    carro.moverArriba();
                }
                else if (tecla == ConsoleKey.S)
                {
                    carro.moverAbajo();
                }
                else if (tecla == ConsoleKey.A)
                {
                    carro.moverIzquierda();
                }
                else if (tecla == ConsoleKey.D)
                {
                    carro.moverDerecha();
                }
                else if (tecla == ConsoleKey.R)
                {
                    carro.acelerar();
                }
                else if (tecla == ConsoleKey.G)
                {
                    carro.frenar();
                }
                else if (tecla == ConsoleKey.T)
                {
                    carro.encenderOApagarLuces();
                }

                carro.correrAutomatico();
                carro.limitarPantalla();

            } while (tecla != ConsoleKey.Q);

            carro.apagar();
            Console.Clear();
            Console.WriteLine("El automovil se apago.");
        }
    }
}