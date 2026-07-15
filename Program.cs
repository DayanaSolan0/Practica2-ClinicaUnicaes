// Práctica #2 - Clínica Médica UNICAES
// Estudiante: Dayana Abigail Solano Rodriguez
// Paso 1: Menú principal
// Paso 2: Módulo de Pacientes
// Paso 3: Módulo de Médicos
// Paso 4: Módulo de Consultorios
// Paso 5: Módulo de Citas
// Paso 6: Módulo de Especialidades

const int MAX_PACIENTES = 50;
const int MAX_MEDICOS = 50;
const int MAX_CONSULTORIOS = 50;
const int MAX_CITAS = 50;
const int MAX_ESPECIALIDADES = 50;

string[] expedientes = new string[MAX_PACIENTES];
string[] nombres = new string[MAX_PACIENTES];
int[] edades = new int[MAX_PACIENTES];
string[] sexos = new string[MAX_PACIENTES];
string[] tiposSangre = new string[MAX_PACIENTES];
string[] telefonos = new string[MAX_PACIENTES];
int totalPacientes = 0;

string[] codigosMedico = new string[MAX_MEDICOS];
string[] nombresMedico = new string[MAX_MEDICOS];
string[] especialidadesMedico = new string[MAX_MEDICOS];
int[] aniosExperiencia = new int[MAX_MEDICOS];
string[] horariosMedico = new string[MAX_MEDICOS];
int totalMedicos = 0;

string[] numerosConsultorio = new string[MAX_CONSULTORIOS];
int[] pisosConsultorio = new int[MAX_CONSULTORIOS];
int[] capacidadesEspera = new int[MAX_CONSULTORIOS];
int[] pacientesEsperando = new int[MAX_CONSULTORIOS];
string[] disponiblesConsultorio = new string[MAX_CONSULTORIOS];
int totalConsultorios = 0;

string[] numerosCita = new string[MAX_CITAS];
string[] nombresPacienteCita = new string[MAX_CITAS];
string[] nombresMedicoCita = new string[MAX_CITAS];
string[] fechasCita = new string[MAX_CITAS];
string[] horasCita = new string[MAX_CITAS];
string[] tiposConsulta = new string[MAX_CITAS];
int totalCitas = 0;

string[] nombresEspecialidad = new string[MAX_ESPECIALIDADES];
int[] medicosAsignados = new int[MAX_ESPECIALIDADES];
int[] consultoriosDisponiblesEsp = new int[MAX_ESPECIALIDADES];
string[] responsablesArea = new string[MAX_ESPECIALIDADES];
int totalEspecialidades = 0;

int opcion = 0;

while (opcion != 6)
{
    Console.Clear();
    Console.WriteLine("=======================================");
    Console.WriteLine("CLÍNICA MÉDICA UNICAES");
    Console.WriteLine("Sistema Administrativo");
    Console.WriteLine("=======================================");
    Console.WriteLine("1. Administración de Pacientes");
    Console.WriteLine("2. Administración de Médicos");
    Console.WriteLine("3. Administración de Consultorios");
    Console.WriteLine("4. Administración de Citas");
    Console.WriteLine("5. Administración de Especialidades");
    Console.WriteLine("6. Salir");
    Console.Write("Opción: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
        opcion = 0;

    switch (opcion)
    {
        case 1:
            MenuPacientes();
            continue;
        case 2:
            MenuMedicos();
            continue;
        case 3:
            MenuConsultorios();
            continue;
        case 4:
            MenuCitas();
            continue;
        case 5:
            MenuEspecialidades();
            continue;
        case 6:
            Console.WriteLine("\nSaliendo del sistema...");
            break;
        default:
            Console.WriteLine("\nOpción no válida.");
            break;
    }

    if (opcion != 6)
    {
        Console.WriteLine("\nPresione Enter para continuar...");
        Console.ReadLine();
    }
}

// ---------- MÓDULO PACIENTES ----------
void MenuPacientes()
{
    int op = 0;

    while (op != 4)
    {
        Console.Clear();
        Console.WriteLine("=== ADMINISTRACIÓN DE PACIENTES ===");
        Console.WriteLine("1. Registrar paciente");
        Console.WriteLine("2. Consultar paciente");
        Console.WriteLine("3. Mostrar información registrada");
        Console.WriteLine("4. Regresar");
        Console.Write("Opción: ");

        if (!int.TryParse(Console.ReadLine(), out op))
            op = 0;

        switch (op)
        {
            case 1:
                RegistrarPaciente();
                break;
            case 2:
                ConsultarPaciente();
                break;
            case 3:
                MostrarPacientes();
                break;
            case 4:
                break;
            default:
                Console.WriteLine("Opción no válida.");
                Pausa();
                break;
        }
    }
}

void RegistrarPaciente()
{
    if (totalPacientes >= MAX_PACIENTES)
    {
        Console.WriteLine("No se pueden registrar más pacientes.");
        Pausa();
        return;
    }

    Console.Write("Número de expediente: ");
    string expediente = Console.ReadLine() ?? "";

    if (expediente == "")
    {
        Console.WriteLine("El expediente no puede estar vacío.");
        Pausa();
        return;
    }

    Console.Write("Nombre completo: ");
    string nombre = Console.ReadLine() ?? "";

    Console.Write("Edad: ");
    if (!int.TryParse(Console.ReadLine(), out int edad) || edad <= 0)
    {
        Console.WriteLine("Edad no válida.");
        Pausa();
        return;
    }

    Console.Write("Sexo: ");
    string sexo = Console.ReadLine() ?? "";

    Console.Write("Tipo de sangre: ");
    string sangre = Console.ReadLine() ?? "";

    Console.Write("Número de teléfono: ");
    string telefono = Console.ReadLine() ?? "";

    expedientes[totalPacientes] = expediente;
    nombres[totalPacientes] = nombre;
    edades[totalPacientes] = edad;
    sexos[totalPacientes] = sexo;
    tiposSangre[totalPacientes] = sangre;
    telefonos[totalPacientes] = telefono;
    totalPacientes++;

    Console.WriteLine("\nPaciente registrado con éxito.");
    Pausa();
}

void ConsultarPaciente()
{
    if (totalPacientes == 0)
    {
        Console.WriteLine("No hay pacientes registrados.");
        Pausa();
        return;
    }

    Console.Write("Ingrese número de expediente: ");
    string buscar = Console.ReadLine() ?? "";
    bool encontrado = false;

    for (int i = 0; i < totalPacientes; i++)
    {
        if (expedientes[i] == buscar)
        {
            Console.WriteLine("\n--- PACIENTE ENCONTRADO ---");
            Console.WriteLine("Expediente: " + expedientes[i]);
            Console.WriteLine("Nombre: " + nombres[i]);
            Console.WriteLine("Edad: " + edades[i]);
            Console.WriteLine("Sexo: " + sexos[i]);
            Console.WriteLine("Tipo de sangre: " + tiposSangre[i]);
            Console.WriteLine("Teléfono: " + telefonos[i]);
            encontrado = true;
            break;
        }
    }

    if (!encontrado)
        Console.WriteLine("Paciente no encontrado.");

    Pausa();
}

void MostrarPacientes()
{
    if (totalPacientes == 0)
    {
        Console.WriteLine("No hay pacientes registrados.");
        Pausa();
        return;
    }

    Console.WriteLine("\n=== LISTA DE PACIENTES ===");
    for (int i = 0; i < totalPacientes; i++)
    {
        Console.WriteLine("---------------------------");
        Console.WriteLine("Expediente: " + expedientes[i]);
        Console.WriteLine("Nombre: " + nombres[i]);
        Console.WriteLine("Edad: " + edades[i]);
        Console.WriteLine("Sexo: " + sexos[i]);
        Console.WriteLine("Tipo de sangre: " + tiposSangre[i]);
        Console.WriteLine("Teléfono: " + telefonos[i]);
    }

    Pausa();
}

// ---------- MÓDULO MÉDICOS ----------
void MenuMedicos()
{
    int op = 0;

    while (op != 4)
    {
        Console.Clear();
        Console.WriteLine("=== ADMINISTRACIÓN DE MÉDICOS ===");
        Console.WriteLine("1. Registrar médico");
        Console.WriteLine("2. Consultar médico");
        Console.WriteLine("3. Mostrar información registrada");
        Console.WriteLine("4. Regresar");
        Console.Write("Opción: ");

        if (!int.TryParse(Console.ReadLine(), out op))
            op = 0;

        switch (op)
        {
            case 1:
                RegistrarMedico();
                break;
            case 2:
                ConsultarMedico();
                break;
            case 3:
                MostrarMedicos();
                break;
            case 4:
                break;
            default:
                Console.WriteLine("Opción no válida.");
                Pausa();
                break;
        }
    }
}

void RegistrarMedico()
{
    if (totalMedicos >= MAX_MEDICOS)
    {
        Console.WriteLine("No se pueden registrar más médicos.");
        Pausa();
        return;
    }

    Console.Write("Código del médico: ");
    string codigo = Console.ReadLine() ?? "";

    if (codigo == "")
    {
        Console.WriteLine("El código no puede estar vacío.");
        Pausa();
        return;
    }

    Console.Write("Nombre completo: ");
    string nombre = Console.ReadLine() ?? "";

    Console.Write("Especialidad: ");
    string especialidad = Console.ReadLine() ?? "";

    Console.Write("Años de experiencia: ");
    if (!int.TryParse(Console.ReadLine(), out int anios) || anios < 0)
    {
        Console.WriteLine("Años de experiencia no válidos.");
        Pausa();
        return;
    }

    Console.Write("Horario de atención: ");
    string horario = Console.ReadLine() ?? "";

    codigosMedico[totalMedicos] = codigo;
    nombresMedico[totalMedicos] = nombre;
    especialidadesMedico[totalMedicos] = especialidad;
    aniosExperiencia[totalMedicos] = anios;
    horariosMedico[totalMedicos] = horario;
    totalMedicos++;

    Console.WriteLine("\nMédico registrado con éxito.");
    Pausa();
}

void ConsultarMedico()
{
    if (totalMedicos == 0)
    {
        Console.WriteLine("No hay médicos registrados.");
        Pausa();
        return;
    }

    Console.Write("Ingrese código del médico: ");
    string buscar = Console.ReadLine() ?? "";
    bool encontrado = false;

    for (int i = 0; i < totalMedicos; i++)
    {
        if (codigosMedico[i] == buscar)
        {
            Console.WriteLine("\n--- MÉDICO ENCONTRADO ---");
            Console.WriteLine("Código: " + codigosMedico[i]);
            Console.WriteLine("Nombre: " + nombresMedico[i]);
            Console.WriteLine("Especialidad: " + especialidadesMedico[i]);
            Console.WriteLine("Años de experiencia: " + aniosExperiencia[i]);
            Console.WriteLine("Horario: " + horariosMedico[i]);
            encontrado = true;
            break;
        }
    }

    if (!encontrado)
        Console.WriteLine("Médico no encontrado.");

    Pausa();
}

void MostrarMedicos()
{
    if (totalMedicos == 0)
    {
        Console.WriteLine("No hay médicos registrados.");
        Pausa();
        return;
    }

    Console.WriteLine("\n=== LISTA DE MÉDICOS ===");
    for (int i = 0; i < totalMedicos; i++)
    {
        Console.WriteLine("---------------------------");
        Console.WriteLine("Código: " + codigosMedico[i]);
        Console.WriteLine("Nombre: " + nombresMedico[i]);
        Console.WriteLine("Especialidad: " + especialidadesMedico[i]);
        Console.WriteLine("Años de experiencia: " + aniosExperiencia[i]);
        Console.WriteLine("Horario: " + horariosMedico[i]);
    }

    Pausa();
}

// ---------- MÓDULO CONSULTORIOS ----------
void MenuConsultorios()
{
    int op = 0;

    while (op != 4)
    {
        Console.Clear();
        Console.WriteLine("=== ADMINISTRACIÓN DE CONSULTORIOS ===");
        Console.WriteLine("1. Registrar consultorio");
        Console.WriteLine("2. Consultar consultorio");
        Console.WriteLine("3. Mostrar información registrada");
        Console.WriteLine("4. Regresar");
        Console.Write("Opción: ");

        if (!int.TryParse(Console.ReadLine(), out op))
            op = 0;

        switch (op)
        {
            case 1:
                RegistrarConsultorio();
                break;
            case 2:
                ConsultarConsultorio();
                break;
            case 3:
                MostrarConsultorios();
                break;
            case 4:
                break;
            default:
                Console.WriteLine("Opción no válida.");
                Pausa();
                break;
        }
    }
}

void RegistrarConsultorio()
{
    if (totalConsultorios >= MAX_CONSULTORIOS)
    {
        Console.WriteLine("No se pueden registrar más consultorios.");
        Pausa();
        return;
    }

    Console.Write("Número de consultorio (ej. C44): ");
    string numero = Console.ReadLine() ?? "";

    if (numero == "")
    {
        Console.WriteLine("El número no puede estar vacío.");
        Pausa();
        return;
    }

    Console.Write("Piso (1-4): ");
    if (!int.TryParse(Console.ReadLine(), out int piso) || piso < 1 || piso > 4)
    {
        Console.WriteLine("Piso no válido.");
        Pausa();
        return;
    }

    Console.Write("Capacidad de pacientes en espera: ");
    if (!int.TryParse(Console.ReadLine(), out int capacidad) || capacidad < 0)
    {
        Console.WriteLine("Capacidad no válida.");
        Pausa();
        return;
    }

    Console.Write("Cantidad de pacientes esperando: ");
    if (!int.TryParse(Console.ReadLine(), out int esperando) || esperando < 0)
    {
        Console.WriteLine("Cantidad no válida.");
        Pausa();
        return;
    }

    Console.Write("Consultorio disponible (Si/No): ");
    string disponible = Console.ReadLine() ?? "";

    // Cálculo que pide la guía
    int espaciosDisponibles = capacidad - esperando;

    Console.WriteLine("\nEspacios disponibles en sala de espera: " + espaciosDisponibles);

    if (esperando > capacidad)
        Console.WriteLine("ADVERTENCIA: La cantidad de pacientes supera la capacidad.");

    numerosConsultorio[totalConsultorios] = numero;
    pisosConsultorio[totalConsultorios] = piso;
    capacidadesEspera[totalConsultorios] = capacidad;
    pacientesEsperando[totalConsultorios] = esperando;
    disponiblesConsultorio[totalConsultorios] = disponible;
    totalConsultorios++;

    Console.WriteLine("Consultorio registrado con éxito.");
    Pausa();
}

void ConsultarConsultorio()
{
    if (totalConsultorios == 0)
    {
        Console.WriteLine("No hay consultorios registrados.");
        Pausa();
        return;
    }

    Console.Write("Ingrese número de consultorio: ");
    string buscar = Console.ReadLine() ?? "";
    bool encontrado = false;

    for (int i = 0; i < totalConsultorios; i++)
    {
        if (numerosConsultorio[i] == buscar)
        {
            int espacios = capacidadesEspera[i] - pacientesEsperando[i];

            Console.WriteLine("\n--- CONSULTORIO ENCONTRADO ---");
            Console.WriteLine("Número: " + numerosConsultorio[i]);
            Console.WriteLine("Piso: " + pisosConsultorio[i]);
            Console.WriteLine("Capacidad de espera: " + capacidadesEspera[i]);
            Console.WriteLine("Pacientes esperando: " + pacientesEsperando[i]);
            Console.WriteLine("Espacios disponibles: " + espacios);
            Console.WriteLine("Disponible: " + disponiblesConsultorio[i]);

            if (pacientesEsperando[i] > capacidadesEspera[i])
                Console.WriteLine("ADVERTENCIA: La cantidad de pacientes supera la capacidad.");

            encontrado = true;
            break;
        }
    }

    if (!encontrado)
        Console.WriteLine("Consultorio no encontrado.");

    Pausa();
}

void MostrarConsultorios()
{
    if (totalConsultorios == 0)
    {
        Console.WriteLine("No hay consultorios registrados.");
        Pausa();
        return;
    }

    Console.WriteLine("\n=== LISTA DE CONSULTORIOS ===");
    for (int i = 0; i < totalConsultorios; i++)
    {
        int espacios = capacidadesEspera[i] - pacientesEsperando[i];

        Console.WriteLine("---------------------------");
        Console.WriteLine("Número: " + numerosConsultorio[i]);
        Console.WriteLine("Piso: " + pisosConsultorio[i]);
        Console.WriteLine("Capacidad de espera: " + capacidadesEspera[i]);
        Console.WriteLine("Pacientes esperando: " + pacientesEsperando[i]);
        Console.WriteLine("Espacios disponibles: " + espacios);
        Console.WriteLine("Disponible: " + disponiblesConsultorio[i]);

        if (pacientesEsperando[i] > capacidadesEspera[i])
            Console.WriteLine("ADVERTENCIA: supera la capacidad.");
    }

    Pausa();
}

// ---------- MÓDULO CITAS ----------
void MenuCitas()
{
    int op = 0;

    while (op != 4)
    {
        Console.Clear();
        Console.WriteLine("=== ADMINISTRACIÓN DE CITAS ===");
        Console.WriteLine("1. Registrar cita");
        Console.WriteLine("2. Consultar cita");
        Console.WriteLine("3. Mostrar información registrada");
        Console.WriteLine("4. Regresar");
        Console.Write("Opción: ");

        if (!int.TryParse(Console.ReadLine(), out op))
            op = 0;

        switch (op)
        {
            case 1:
                RegistrarCita();
                break;
            case 2:
                ConsultarCita();
                break;
            case 3:
                MostrarCitas();
                break;
            case 4:
                break;
            default:
                Console.WriteLine("Opción no válida.");
                Pausa();
                break;
        }
    }
}

void RegistrarCita()
{
    if (totalCitas >= MAX_CITAS)
    {
        Console.WriteLine("No se pueden registrar más citas.");
        Pausa();
        return;
    }

    Console.Write("Número de cita: ");
    string numero = Console.ReadLine() ?? "";

    if (numero == "")
    {
        Console.WriteLine("El número de cita no puede estar vacío.");
        Pausa();
        return;
    }

    Console.Write("Nombre del paciente: ");
    string paciente = Console.ReadLine() ?? "";

    Console.Write("Nombre del médico: ");
    string medico = Console.ReadLine() ?? "";

    Console.Write("Fecha: ");
    string fecha = Console.ReadLine() ?? "";

    Console.Write("Hora: ");
    string hora = Console.ReadLine() ?? "";

    Console.WriteLine("Tipo de consulta:");
    Console.WriteLine("1. General");
    Console.WriteLine("2. Especializada");
    Console.Write("Opción: ");

    if (!int.TryParse(Console.ReadLine(), out int tipoOp) || (tipoOp != 1 && tipoOp != 2))
    {
        Console.WriteLine("Tipo de consulta no válido.");
        Pausa();
        return;
    }

    string tipo = tipoOp == 1 ? "General" : "Especializada";

    numerosCita[totalCitas] = numero;
    nombresPacienteCita[totalCitas] = paciente;
    nombresMedicoCita[totalCitas] = medico;
    fechasCita[totalCitas] = fecha;
    horasCita[totalCitas] = hora;
    tiposConsulta[totalCitas] = tipo;
    totalCitas++;

    Console.WriteLine("\nCita registrada correctamente.");
    Console.WriteLine("---------------------------");
    Console.WriteLine("Número de cita: " + numero);
    Console.WriteLine("Paciente: " + paciente);
    Console.WriteLine("Médico: " + medico);
    Console.WriteLine("Fecha: " + fecha);
    Console.WriteLine("Hora: " + hora);
    Console.WriteLine("Tipo de consulta: " + tipo);
    Pausa();
}

void ConsultarCita()
{
    if (totalCitas == 0)
    {
        Console.WriteLine("No hay citas registradas.");
        Pausa();
        return;
    }

    Console.Write("Ingrese número de cita: ");
    string buscar = Console.ReadLine() ?? "";
    bool encontrado = false;

    for (int i = 0; i < totalCitas; i++)
    {
        if (numerosCita[i] == buscar)
        {
            Console.WriteLine("\n--- CITA ENCONTRADA ---");
            Console.WriteLine("Número de cita: " + numerosCita[i]);
            Console.WriteLine("Paciente: " + nombresPacienteCita[i]);
            Console.WriteLine("Médico: " + nombresMedicoCita[i]);
            Console.WriteLine("Fecha: " + fechasCita[i]);
            Console.WriteLine("Hora: " + horasCita[i]);
            Console.WriteLine("Tipo de consulta: " + tiposConsulta[i]);
            encontrado = true;
            break;
        }
    }

    if (!encontrado)
        Console.WriteLine("Cita no encontrada.");

    Pausa();
}

void MostrarCitas()
{
    if (totalCitas == 0)
    {
        Console.WriteLine("No hay citas registradas.");
        Pausa();
        return;
    }

    Console.WriteLine("\n=== LISTA DE CITAS ===");
    for (int i = 0; i < totalCitas; i++)
    {
        Console.WriteLine("---------------------------");
        Console.WriteLine("Número de cita: " + numerosCita[i]);
        Console.WriteLine("Paciente: " + nombresPacienteCita[i]);
        Console.WriteLine("Médico: " + nombresMedicoCita[i]);
        Console.WriteLine("Fecha: " + fechasCita[i]);
        Console.WriteLine("Hora: " + horasCita[i]);
        Console.WriteLine("Tipo de consulta: " + tiposConsulta[i]);
    }

    Pausa();
}

// ---------- MÓDULO ESPECIALIDADES ----------
void MenuEspecialidades()
{
    int op = 0;

    while (op != 3)
    {
        Console.Clear();
        Console.WriteLine("=== ADMINISTRACIÓN DE ESPECIALIDADES ===");
        Console.WriteLine("1. Registrar especialidad");
        Console.WriteLine("2. Mostrar información registrada");
        Console.WriteLine("3. Regresar");
        Console.Write("Opción: ");

        if (!int.TryParse(Console.ReadLine(), out op))
            op = 0;

        switch (op)
        {
            case 1:
                RegistrarEspecialidad();
                break;
            case 2:
                MostrarEspecialidades();
                break;
            case 3:
                break;
            default:
                Console.WriteLine("Opción no válida.");
                Pausa();
                break;
        }
    }
}

void RegistrarEspecialidad()
{
    if (totalEspecialidades >= MAX_ESPECIALIDADES)
    {
        Console.WriteLine("No se pueden registrar más especialidades.");
        Pausa();
        return;
    }

    Console.Write("Nombre de la especialidad: ");
    string nombre = Console.ReadLine() ?? "";

    if (nombre == "")
    {
        Console.WriteLine("El nombre no puede estar vacío.");
        Pausa();
        return;
    }

    Console.Write("Cantidad de médicos asignados: ");
    if (!int.TryParse(Console.ReadLine(), out int medicos) || medicos < 0)
    {
        Console.WriteLine("Cantidad no válida.");
        Pausa();
        return;
    }

    Console.Write("Cantidad de consultorios disponibles: ");
    if (!int.TryParse(Console.ReadLine(), out int consultorios) || consultorios < 0)
    {
        Console.WriteLine("Cantidad no válida.");
        Pausa();
        return;
    }

    Console.Write("Responsable del área: ");
    string responsable = Console.ReadLine() ?? "";

    nombresEspecialidad[totalEspecialidades] = nombre;
    medicosAsignados[totalEspecialidades] = medicos;
    consultoriosDisponiblesEsp[totalEspecialidades] = consultorios;
    responsablesArea[totalEspecialidades] = responsable;
    totalEspecialidades++;

    Console.WriteLine("\nEspecialidad registrada con éxito.");
    Pausa();
}

void MostrarEspecialidades()
{
    if (totalEspecialidades == 0)
    {
        Console.WriteLine("No hay especialidades registradas.");
        Pausa();
        return;
    }

    Console.WriteLine("\n=== LISTA DE ESPECIALIDADES ===");
    for (int i = 0; i < totalEspecialidades; i++)
    {
        Console.WriteLine("---------------------------");
        Console.WriteLine("Especialidad: " + nombresEspecialidad[i]);
        Console.WriteLine("Médicos asignados: " + medicosAsignados[i]);
        Console.WriteLine("Consultorios disponibles: " + consultoriosDisponiblesEsp[i]);
        Console.WriteLine("Responsable del área: " + responsablesArea[i]);
    }

    Pausa();
}

void Pausa()
{
    Console.WriteLine("\nPresione Enter para continuar...");
    Console.ReadLine();
}
