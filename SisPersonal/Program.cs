using EspacioEmpleado;

Empleado[] empleado = new Empleado[3];

Console.WriteLine("Cargue los datos de los empleados");

for(int i=0; i < empleado.Length; i++)
{  

    Console.WriteLine("-------- DATOS EMPLEADO " + (i+1) + " --------");

    empleado[i] = new Empleado();

    Console.WriteLine("Ingrese el nombre: ");
    string? nombre = Console.ReadLine();

    Console.WriteLine("Ingrese el apellido: ");
    string? apellido = Console.ReadLine();

    string? fechaNacString;
    DateTime fechaNac;
    Console.WriteLine("Ingrese la fecha de nacimiento del empleado: ");
    do
    {
        
        fechaNacString = Console.ReadLine();
        if(!DateTime.TryParse(fechaNacString, out fechaNac))
        {
            Console.WriteLine("Ingrese una fecha de nacimiento valida");
        }

    }while(!DateTime.TryParse(fechaNacString, out fechaNac));

    string? fechaIngresoString;
    DateTime fechaIngreso;
    Console.WriteLine("Ingrese la fecha de ingreso del empleado: ");
    do
    {
        
        fechaIngresoString = Console.ReadLine();
        if(!DateTime.TryParse(fechaIngresoString, out fechaIngreso))
        {
            Console.WriteLine("Ingrese una fecha de ingreso valida");
        }

    }while(!DateTime.TryParse(fechaIngresoString, out fechaIngreso));

    Console.WriteLine("Ingrese el sueldo basico del empleado: ");
    string? sueldoBasicoString;
    double sueldoBasico=0;
    do
    {
        sueldoBasicoString = Console.ReadLine();
        if(!double.TryParse(sueldoBasicoString, out sueldoBasico))
        {
            Console.WriteLine("Ingrese un sueldo valido");
        }
    }while(!double.TryParse(sueldoBasicoString, out sueldoBasico));

    Console.WriteLine("Ingrese el estado civil del empleado (S/C): \nS:Soltero \n C:Casado");
    string? estadoCivilString;
    char estadoCivil;
    do
    {
        estadoCivilString = Console.ReadLine();
        if(!char.TryParse(estadoCivilString, out estadoCivil))
        {
            Console.WriteLine("Ingrese un estado civil valido (S o C)");
        }
    }while(!char.TryParse(estadoCivilString, out estadoCivil));


    Console.WriteLine("Ingrese el cargo del empleado mediante un numero entero:");
    Console.WriteLine("0: Auxiliar");
    Console.WriteLine("1: Administrativo");
    Console.WriteLine("2: Ingeniero");
    Console.WriteLine("3: Especialista");
    Console.WriteLine("4: Investigador");

    string? cargoString;
    int numCargo;
    do
    {
        cargoString = Console.ReadLine();
        if(!int.TryParse(cargoString, out numCargo))
        {
            Console.WriteLine("ingrese un cargo valido");
        }
    }while(!int.TryParse(cargoString, out numCargo));

    empleado[i].Nombre = nombre;
    empleado[i].Apellido = apellido;
    empleado[i].FechaNacimiento = fechaNac;
    empleado[i].FechaIngreso = fechaIngreso;
    empleado[i].EstadoCivil = estadoCivil;
    empleado[i].SueldoBasico = sueldoBasico;
    empleado[i].Cargo = (Cargos)numCargo;

    Console.WriteLine("-----------------------------------------");
}

double salarioTotal=0;

for(int i=0; i < empleado.Length; i++)
{
    salarioTotal+=empleado[i].CalcularSalario();
}


Console.WriteLine("Monto total gastado en concepto de salarios: $"+salarioTotal);

Console.WriteLine("\n----------- Datos del empleado mas cercano a jubilarse -----------\n");

int auxAnios = empleado[0].AniosParaJubilacion(), auxIndice=0;

for(int i = 0; i < empleado.Length; i++)
{
    if (empleado[i].AniosParaJubilacion() < auxAnios)
    {
        auxAnios = empleado[i].AniosParaJubilacion();
        auxIndice = i;
    }
}

Console.WriteLine("Empleado: " + auxIndice+1);
Console.WriteLine("Nombre: " + empleado[auxIndice].Nombre);
Console.WriteLine("Apellido: " + empleado[auxIndice].Nombre);
Console.WriteLine("Fecha de nacimiento: " + empleado[auxIndice].FechaNacimiento);
Console.WriteLine("Fecha de ingreso: " + empleado[auxIndice].FechaIngreso);
if (empleado[auxIndice].EstadoCivil == 'C')
{
    Console.WriteLine("Estado Civil: Casado");
}
else
{
    Console.WriteLine("Estado Civil: Soltero");
}
Console.WriteLine("Sueldo Basico: " + empleado[auxIndice].SueldoBasico);
Console.WriteLine("Cargo: " + empleado[auxIndice].Cargo);



