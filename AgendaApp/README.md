Agenda Telefónica en Consola (C# / .NET)

Aplicación de consola desarrollada en C# para la gestión básica de contactos telefónicos, implementando estructuras de datos estáticas y programación orientada a objetos (sin el uso de colecciones dinámicas).

Funcionalidades principales

1. Registrar contacto: Valida nombres, teléfono de 10 dígitos, correo electrónico, categoría (F: Familia, T: Trabajo, O: Otro), edad (1–120) y estado de favorito (S/N), ordenando los registros alfabéticamente de forma automática.
2. Visualizar contactos: Muestra el listado ordenado con la inicial generada automáticamente y todos los datos del contacto.
3. Consultar por categoría: Filtra y muestra los contactos pertenecientes a una categoría específica.
4. Reporte resumen: Genera una matriz bidimensional (3x2) cruzando categorías frente a contactos favoritos/no favoritos, y calcula el total y el promedio de edad.

Estructuras y conceptos aplicados

• Tipos de datos y control de errores: Uso de char, conversiones seguras con int.TryParse y long.TryParse, conversión explícita (casting) a double y manejo de excepciones con try-catch.
• Arreglos estáticos: Vector unidimensional de tamaño fijo (Contacto[50]), ordenamiento parcial mediante IComparable y Array.Sort(), y matriz bidimensional (int[3, 2]).
• Tipos estructurados y POO: Uso de record (CategoriaRegistro), struct (ResumenEstadistico) y clases encapsuladas (Contacto, GestorAgenda, Program).

Requisitos previos

• Tener instalado el SDK de .NET.
• Un editor de código como Visual Studio Code (con la extensión C# Dev Kit) o Visual Studio.

Cómo ejecutar el proyecto


Opción 1: Desde la terminal (línea de comandos)

1. Clona este repositorio o descarga los archivos en tu computadora:bash
git clone <URL-DE-TU-REPOSITORIO>
Usa el código con precaución.
2. Abre una terminal y entra a la carpeta del proyecto donde se encuentra el archivo .csproj y Program.cs:bash
cd AgendaApp
Usa el código con precaución.
3. Ejecuta el programa con el comando:bash
dotnet run
Usa el código con precaución.

Opción 2: Desde Visual Studio Code

1. Abre la carpeta del proyecto en Visual Studio Code.
2. Abre el archivo Program.cs.
3. En el menú superior, haz clic en Run > Start Debugging (o presiona la tecla F5), o bien selecciona Run > Run Without Debugging (Ctrl + F5).
4. Interactúa con el menú escribiendo el número de la opción deseada (1 al 5) en la terminal 