# Programacion asincrona y convenciones

## Que problema resuelve async/await

La programacion asincrona ayuda cuando una operacion tarda por entrada/salida: guardar datos, consultar historial, enviar notificaciones, leer archivos o esperar un servicio externo. En esos casos, `await` permite liberar el hilo mientras la operacion termina.

Un flujo sincronico espera cada paso antes de continuar. Un flujo asincrono puede iniciar una operacion, permitir que la aplicacion siga respondiendo y continuar cuando el resultado este listo.

## Ejemplos implementados

- `ClinicaAsyncService.RegistrarPacienteAsync()` simula un registro con `Task.Delay`.
- `MostrarDemoAsyncAwaitAsync()` muestra mensajes antes, durante y despues de una operacion asincrona.
- `MostrarDemoTareasClinicaAsync()` usa `Task.Run`, `Task.WhenAny` y `Task.WhenAll` para comparar una tarea que termina primero contra todas las tareas finalizadas.
- `MostrarDemoAtencionConcurrenteAsync()` simula atencion de varios pacientes en paralelo.
- `MostrarDemoRegistroMascotasAsync()` registra varias mascotas al mismo tiempo y espera a que todas finalicen.

## Breakpoints sugeridos para depurar tareas

1. `Program.cs`: antes de ejecutar las opciones `11`, `12`, `13` y `14`.
2. `ClinicaAsyncService.cs`: en `Task registroTask = RegistrarPacienteAsync(paciente);` para ver que el programa continua antes del `await`.
3. `ClinicaAsyncService.cs`: despues de `Task.WhenAny` para inspeccionar cual tarea termino primero.
4. `ClinicaAsyncService.cs`: despues de `Task.WhenAll` para confirmar que todas las tareas entregaron resultado.
5. `ClinicaAsyncService.cs`: dentro de `RegistrarMascotaAsync` para observar registros concurrentes de mascotas.

## Buenas practicas aplicadas

- Los metodos asincronos terminan en `Async`.
- Se usa `await` en lugar de `.Result` o `.Wait()` para evitar bloqueos innecesarios.
- `Task.WhenAll` se usa cuando se necesitan todos los resultados.
- `Task.WhenAny` se usa cuando basta con reaccionar al primer proceso terminado.
- Las variables y parametros usan `camelCase`.
- Clases, metodos e interfaces usan `PascalCase`.
- Los comentarios explican decisiones de diseno o comportamiento no obvio.
