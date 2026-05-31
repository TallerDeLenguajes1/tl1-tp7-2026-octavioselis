using System;
namespace EspacioEmpleado
{
    public enum Cargos
    {
        Auxiliar,
        Administrativo,
        Ingeniero,
        Especialista,
        Investigador
    }
    public class Empleado
    {
        private string nombre;//
        private string apellido;//
        private DateTime fechaNac;//
        private DateTime fechaIngreso;//
        private char estadoCivil;//
        private double sueldoBasico;//
        private Cargos cargo;

        public string Nombre
        {
            get => nombre;
            set => nombre = value;
        }
        public string Apellido
        {
            get => apellido;
            set => apellido = value;
        }
        public DateTime FechaNacimiento
        {
            get => fechaNac;
            set => fechaNac = value;
        }
        public DateTime FechaIngreso
        {
            get => fechaIngreso;
            set => fechaIngreso = value;
        }
        public char EstadoCivil
        {
            get => estadoCivil;
            set => estadoCivil = value;
        }
        public double SueldoBasico
        {
            get => sueldoBasico;
            set => sueldoBasico = value;
        }
        public Cargos Cargo
        {
            get => cargo;
            set => cargo = value;
        }
        
        public int AntiguedadEmpleado()
        {
            DateTime hoy = DateTime.Now;

            int antiguedad = hoy.Year - fechaIngreso.Year;

            if (hoy.Month < fechaIngreso.Month || (hoy.Month == fechaIngreso.Month && hoy.Day < fechaIngreso.Day))
            {
                antiguedad--;
            }
            return antiguedad;
        }
        public int EdadEmpleado()
        {
            DateTime hoy = DateTime.Now;
            int edad = hoy.Year - fechaNac.Year;
            if((hoy.Month < fechaNac.Month) || (hoy.Month == fechaNac.Month && hoy.Day < fechaNac.Day))
            {
                edad--;
            }
            return edad;
        }

        public int AniosParaJubilacion()
        {
            int edadJubilo = 65;
            if(edadJubilo - EdadEmpleado() < 0)
            {
                return 0;
            }
            else
            {
                return edadJubilo - EdadEmpleado();
            }
        }

        public double CalcularSalario()
        {
            double adicional=0;
            int antiguedad = AntiguedadEmpleado();

            if ( antiguedad <= 20)
            {
                adicional += (sueldoBasico * antiguedad) / 100;
            }
            else
            {
                adicional += (sueldoBasico * 25) / 100;
            }

            if(cargo == Cargos.Ingeniero || cargo == Cargos.Especialista)
            {
                adicional *= 1.5;
            }
            if(estadoCivil == 'C')
            {
                adicional+=150000;
            }
            return sueldoBasico + adicional;
        }

    }
}