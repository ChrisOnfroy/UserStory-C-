# Diagrama de clases

```mermaid
classDiagram
    class IRegistrable {
        <<interface>>
        +Registrar() void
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

    IRegistrable <|.. Paciente
    IRegistrable <|.. Mascota
    Animal <|-- Mascota
    Paciente "1" o-- "1..*" Mascota : tiene
    Mascota --> Paciente : dueno
    ServicioVeterinario <|-- ConsultaGeneral
    ServicioVeterinario <|-- Vacunacion
    ServicioVeterinario --> Paciente : atiende
    ServicioVeterinario --> Mascota : atiende
```
