# Diagrama de clases

```mermaid
classDiagram
    class IRegistrable {
        <<interface>>
        +Registrar() void
    }

    class INotificable {
        <<interface>>
        +EnviarNotificacion(mensaje) void
    }

    class IAtendible {
        <<interface>>
        +Atender(paciente, mascota) void
    }

    class Animal {
        #_nombre string
        #_edad int
        #_especie string
        +Nombre string
        +Edad int
        +Especie string
        +EmitirSonido() string
    }

    class Paciente {
        -_id int
        -_nombre string
        -_edad int
        -_direccion string
        -_telefono string
        -_sintoma string
        -_mascotas List~Mascota~
        +Id int
        +Nombre string
        +Edad int
        +Direccion string
        +Telefono string
        +Sintoma string
        +Mascotas List~Mascota~
        +AgregarMascota(mascota) void
        +EliminarMascota(nombreMascota) bool
        +MostrarInformacion() void
        +MostrarInformacion(mostrarTelefonoCompleto) void
        +Registrar() void
    }

    class Mascota {
        -_raza string
        -_dueno Paciente
        +Raza string
        +Dueno Paciente
        +EmitirSonido() string
        +MostrarInformacion() void
        +Registrar() void
    }

    class ServicioVeterinario {
        <<abstract>>
        +NombreServicio string
        +Atender(paciente, mascota) void
    }

    class ConsultaGeneral {
        +Atender(paciente, mascota) void
    }

    class Vacunacion {
        +Atender(paciente, mascota) void
    }

    class MascotaNoEncontradaException {
        +NombreMascota string
    }

    class ErrorLogger {
        +Registrar(exception, contexto) void
    }

    IRegistrable <|.. Paciente
    IRegistrable <|.. Mascota
    INotificable <|.. Paciente
    IAtendible <|.. ServicioVeterinario
    IAtendible <|.. ConsultaGeneral
    IAtendible <|.. Vacunacion
    Animal <|-- Mascota
    Paciente "1" o-- "1..*" Mascota : tiene
    Mascota --> Paciente : dueno
    ServicioVeterinario <|-- ConsultaGeneral
    ServicioVeterinario <|-- Vacunacion
    ServicioVeterinario --> Paciente : atiende
    ServicioVeterinario --> Mascota : atiende
    MascotaNoEncontradaException --|> Exception
```
