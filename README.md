# Sistema Aseguradora

Trabajo de la Unidad 2 del ramo Programación en C# de la carrera técnica en TecMayor (Universidad Mayor).

Aplicación de escritorio en Windows Forms que simula la gestión de pólizas de una aseguradora: permite registrar clientes, pólizas (productos), cotizar y adquirir pólizas, consultar por cliente y listar todo de forma integrada.

## Modelo de clases

Tres entidades colaboran entre sí mediante claves de referencia (rut del cliente, código de póliza):

- **Cliente** (rut, nombre, apellido, fono)
- **Poliza** (codigo, tipo, vigencia, valor en UF, cobertura en UF)
- **Adquisicion** (rutCliente, codigoPoliza, fecha)

Cada entidad se guarda en su propio `ArrayList` público y estático, para que los formularios puedan leerlos entre sí.

## Módulos del menú

1. Agregar Clientes
2. Agregar Pólizas
3. Consultar Clientes y Pólizas Asociadas
4. Adquirir Póliza (con botones Cotizar y Adquirir: el primero valida y muestra la conversión UF → CLP, el segundo confirma y guarda la adquisición)
5. Listado Clientes y Pólizas Asociadas
6. Salir

## Tecnologías

- C#
- .NET Framework 4.8
- Windows Forms
- Visual Studio 2022

## Cómo ejecutar

1. Abrir `WinFormAseguradora.sln` con Visual Studio.
2. Compilar (`Ctrl + Shift + B`).
3. Correr (`F5`).

## Notas

- El valor de la UF está como constante en `FrmAdquirir.cs` (`const double UF = 39500`) con fines de simulación.
- El orden de uso recomendado es: primero registrar clientes, luego pólizas (productos), después adquirir y por último consultar o listar.
