using EspacioCalculadora;

Console.WriteLine("Hello, World!");

Calculadora Calculadora1 = new Calculadora();
bool realizarOtra=true;

do{
    Console.WriteLine("Ingrese que operacion desea realizar en la calculadora:");
    Console.WriteLine(" 1: Sumar ");
    Console.WriteLine(" 2: Restar ");
    Console.WriteLine(" 3: Multiplicar ");
    Console.WriteLine(" 4: Dividir ");
    Console.WriteLine(" 5: Limpiar ");
    Console.WriteLine(" 0: Salir de la calculadora ");

    string? opcion = Console.ReadLine();

    if(opcion == "0")
    {
       realizarOtra = false;

       Console.WriteLine("Saliendo de la calculadora...\n");
    }
    else if(opcion == "5")
    {
        Calculadora1.Limpiar();
        Console.WriteLine("El valor de la calculadora se reestablecio y es 0");
    }
    else
    {   
        Console.WriteLine("Ingrese un numero para realizar la operacion que seleccionó, el valor actual de la calculadora es: " + Calculadora1.Resultado);
        
        string? numLine;
        double numParaOperar=0;
        do
        {   
           numLine = Console.ReadLine();

           if(!double.TryParse(numLine, out numParaOperar))
            {
                Console.WriteLine("INGRESE UN NUMERO VALIDO PARA OPERAR");
            }
        }while(!double.TryParse(numLine, out numParaOperar));

        switch (opcion)
        {
            case "1":
                Calculadora1.Sumar(numParaOperar);
                break;
            case "2":
                Calculadora1.Restar(numParaOperar);
                break;
            case "3":
                Calculadora1.Multiplicar(numParaOperar);
                break;
            case "4":
                Calculadora1.Dividir(numParaOperar);
                break;
        }  

        Console.WriteLine("El resultado final de la calculadora es : "+Calculadora1.Resultado);
        
    }

}while(realizarOtra==true);
