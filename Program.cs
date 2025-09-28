using EjercicioPreParcialHospital;

namespace EjercicioPreParcialHospital
{

    public enum Especialidades
    {
        Pediatria,
        Cardiologia,
        Traumatologia,
        Clinica,
    }
    public enum TurnoLaboral
    {
        Jornada8Horas,
        Guardia24Horas,
    }

    public abstract class Empleado  //clase base abstracta, todos heredan de esta clase
    {
        public int Legajo { get; set; }  //atributos encapsulados 
        public string Nombre { get; set; }
        public string Apellido { get; set; }

        public Empleado(int legajo, string nombre, string apellido)  //constructor base para inicializar Legajo, Nombre y Apellido
        {
            this.Legajo = legajo;
            this.Nombre = nombre;
            this.Apellido = apellido;

        }
        public abstract void mostrarInfo(); //metodo abstracto cada subclase lo implementa a su manera
    }

    public class Administrativo : Empleado
    {
        public string Sector { get; set; }
        public string Cargo { get; set; }
        public Administrativo(int legajo, string nombre, string apellido, string sector, string cargo) : base(legajo, nombre, apellido)
        {
            this.Sector = sector;
            this.Cargo = cargo;
        }
        public override void mostrarInfo()
        {
            Console.WriteLine($"[Administrativo] {Legajo} {Nombre} {Apellido}, Sector: {Sector}, Cargo: {Cargo}");
        }
    }

    public class Medico : Empleado
    {
        public Especialidades Especialidad { get; set; }
        public int Matricula { get; set; }
        public TurnoLaboral TurnoLaboral { get; set; }
        public Medico(int legajo, string nombre, string apellido, Especialidades  especialidad, int matricula, TurnoLaboral turnoLaboral) : base(legajo, nombre, apellido)
        {
            this.Especialidad = especialidad;
            this.Matricula = matricula;
            this.TurnoLaboral = turnoLaboral;
        }
        public override void mostrarInfo()
        {
            Console.WriteLine($"[Medico] {Legajo} {Nombre} {Apellido}, Especialidad: {Especialidad}, Matricula: {Matricula}, TurnoLaboral{TurnoLaboral}");
        }
    }
    public class Director : Empleado  //clase director 
    {
        public int AniosExperiencia { get; set; }
        public int DepartamentoACargo { get; set; }
        public Director(int legajo, string nombre, string apellido, int aniosExp, int dptos) : base(legajo, nombre, apellido)
        {
            this.AniosExperiencia = aniosExp;
            this.DepartamentoACargo = dptos;
        }
        public override void mostrarInfo()
        {
            Console.WriteLine($"[Director] {Legajo} {Nombre} {Apellido}, AniosExperiencia: {AniosExperiencia}, DepartamentoACargo: {DepartamentoACargo}");
        }
    }
    public class Enfermero : Empleado
    {
        public TurnoLaboral TurnoLaboral { get; set; }
        public Enfermero(int legajo, string nombre, string apellido, TurnoLaboral turnoLaboral) : base(legajo, nombre, apellido)
        {
            this.TurnoLaboral = turnoLaboral;
        }
        public override void mostrarInfo()
        {
            Console.WriteLine($"[Enfermero] {Legajo} {Nombre} {Apellido}, TurnoLaboral: {TurnoLaboral}");
        }
    }
    public class Hospital
    {
        public List<Empleado> empleados = new List<Empleado>();

        public void AgregarEmpleado(Empleado e) //agregar empleado a hospital
        {
            empleados.Add(e);
        }
        public void EliminarEmpleado(Empleado e)  //elimina empleado del hospital
        {
            empleados.Remove(e);
        }
        public Empleado BuscarEmpleadoPorLegajo(int legajo)
        {
            foreach (var e in empleados)
            {
                if (e.Legajo == legajo)
                {
                    e.mostrarInfo();
                    return e;
                }
            }
            
            return null;  // empleado no encontrado
            

        }
        public void MostrarEmpleados()
        {
            foreach (var e in empleados)
            {
                e.mostrarInfo();
            }
        }
        public void MostrarMedicosPorEspecialidad()
        {
            int Pediatria = 0;
            int Cardiologia = 0;
            int Traumatologia = 0;
            int Clinica = 0;
        

            foreach (var e in empleados)
            {
                if (e is Medico m)
                {
                    switch (m.Especialidad)
                    {
                        case Especialidades.Pediatria: Pediatria++; break;
                        case Especialidades.Cardiologia: Cardiologia++; break;
                        case Especialidades.Traumatologia:Traumatologia++; break;
                        case Especialidades.Clinica: Clinica++; break;
                    }
                }
            }
            Console.WriteLine("------ Cantidad de Medicos por Especialidad ----");
            Console.WriteLine($"Pediatria: {Pediatria}");
            Console.WriteLine($"Cardiologia: {Cardiologia}");
            Console.WriteLine($"Traumatologia: {Traumatologia}");
            Console.WriteLine($"Clinica: {Clinica}");

            }
       }
}
internal class Program
{
    static void Main(string[] args)
    {

        Hospital hospital = new Hospital();
        Empleado emp1 = new Administrativo(1, "Juan", "Perez", "Administracion", "Secretaria");
        Empleado emp2 = new Administrativo(2, "Maria", "Gomez", "HistoriasClinicas", "DataEntry");
        Empleado emp3 = new Administrativo(3, "Carlos", "Lopez", "Mantenimiento", "tecnico");
        Empleado emp4 = new Medico(4, "Ana", "Martinez", Especialidades.Pediatria, 123459876, TurnoLaboral. Guardia24Horas);
        Empleado emp5 = new Medico(5, "Luis", "Garcia", Especialidades.Traumatologia, 11559922, TurnoLaboral. Jornada8Horas);
        Empleado emp6 = new Medico(6, "Sofia", "Rodriguez", Especialidades.Cardiologia, 225544779, TurnoLaboral. Jornada8Horas);
        Empleado emp7 = new Medico(7, "Diego", "Fernandez", Especialidades.Clinica, 01245896, TurnoLaboral. Jornada8Horas);
        Empleado emp8 = new Medico(8, "Elena", "Sanchez", Especialidades.Clinica, 124578963, TurnoLaboral. Guardia24Horas);
        Empleado emp9 = new Director(9, "Javier", "Ramirez", 10, 4);
        Empleado emp10 = new Director(10, "Laura", "Torres", 8, 3);
        Empleado emp11 = new Enfermero(11, "Marta", "Flores", TurnoLaboral. Jornada8Horas);
        Empleado emp12 = new Enfermero(12, "Pedro", "Vega", TurnoLaboral. Guardia24Horas);
        Empleado emp13 = new Enfermero(13, "Lucia", "Cruz", TurnoLaboral. Jornada8Horas);


        hospital.AgregarEmpleado(emp1);
        hospital.AgregarEmpleado(emp2);
        hospital.AgregarEmpleado(emp3);
        hospital.AgregarEmpleado(emp4);
        hospital.AgregarEmpleado(emp5);
        hospital.AgregarEmpleado(emp6);
        hospital.AgregarEmpleado(emp7);
        hospital.AgregarEmpleado(emp8);
        hospital.AgregarEmpleado(emp9);
        hospital.AgregarEmpleado(emp10);
        hospital.AgregarEmpleado(emp11);
        hospital.AgregarEmpleado(emp12);
        hospital.AgregarEmpleado(emp13);


        hospital.MostrarEmpleados();
        Console.WriteLine("--------------------------------------------------");
        hospital.MostrarMedicosPorEspecialidad();   
        Console.WriteLine("--------------------------------------------------");    
        hospital.BuscarEmpleadoPorLegajo(13);
        Console.WriteLine("--------------------------------------------------");
        
            


    }
}

