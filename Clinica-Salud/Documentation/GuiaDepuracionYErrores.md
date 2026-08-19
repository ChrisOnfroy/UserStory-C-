# Guia de depuracion y manejo de errores

## Breakpoints sugeridos

1. `ConsoleApp/Program.cs`: dentro del `switch`, antes de ejecutar las opciones `9` y `10`.
2. `ConsoleApp/Services/PacienteService.cs`: en `BuscarMascotaEnPaciente`, antes de llamar a `BuscarMascotaPorNombre`.
3. `ConsoleApp/Services/PacienteService.cs`: en el `catch (MascotaNoEncontradaException exception)`.
4. `ConsoleApp/Services/PacienteService.cs`: en `MostrarDemoExcepcionesYDebug`, antes de llamar a `ProvocarDivisionEntreCero`.
5. `ConsoleApp/Services/PacienteService.cs`: en el `catch (DivideByZeroException exception)`.
6. `ConsoleApp/Services/PacienteService.cs`: en el bloque `finally` de `MostrarDemoExcepcionesYDebug`.

## Que inspeccionar

- En la opcion `9`, inspeccionar `id`, `nombreMascota`, `paciente` y la lista `paciente.Mascotas`.
- En la opcion `10`, inspeccionar `numerador` y `denominador` antes de la division forzada.
- En los `catch`, revisar el tipo concreto de excepcion y el mensaje que se envia a `ErrorLogger`.

## Decisiones de diseno

- `IRegistrable` modela una capacidad comun: registrar entidades del sistema. La implementan `Paciente` y `Mascota`.
- `INotificable` modela una capacidad opcional. Solo `Paciente` la implementa porque el recordatorio se envia al dueno.
- `IAtendible` permite tratar servicios diferentes de forma uniforme. `ConsultaGeneral` y `Vacunacion` pueden ejecutarse desde una misma lista.
- `ServicioVeterinario` sigue siendo clase abstracta porque comparte estado comun (`NombreServicio`) y obliga a sobrescribir `Atender`.
- `MascotaNoEncontradaException` representa un error del dominio, mas claro que lanzar una excepcion generica.

## Logging

Los errores se registran en `errores-clinica.log` mediante `ErrorLogger`. En un entorno real, este archivo ayuda a soporte tecnico a revisar fecha, contexto, tipo de excepcion y mensaje sin depender solo de lo que el usuario recuerde haber visto en pantalla.
