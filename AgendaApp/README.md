# Agenda Telefónica - Práctico Experimental 1

Aplicación de consola desarrollada en C# (.NET) para la asignatura de Estructura de Datos de la Universidad Estatal Amazónica. El sistema gestiona una agenda telefónica de hasta 50 contactos combinando estructuras de datos estáticas (vectores unidimensionales y matrices bidimensionales), tipos por valor (struct), registros inmutables (record) y programación orientada a objetos con encapsulamiento.

---

## Arquitectura y Archivos del Proyecto

El código está dividido en cinco archivos .cs independientes dentro del espacio global del proyecto:

1. **Program.cs**
   * Muestra el encabezado institucional y despliega un menú cíclico (do-while) de 5 opciones.
   * Valida la selección del menú mediante int.TryParse() y envuelve las llamadas al gestor dentro de un bloque try-catch para capturar excepciones de validación sin detener el programa.

2. **Contacto.cs**
   * Modela cada contacto encapsulando sus 7 atributos privados (nombres, telefono, correo, categoria, edad, esFavorito, inicial).
   * Aplica reglas de negocio dentro de los bloques set de sus propiedades públicas lanzando excepciones (throw new Exception(...)) ante datos incorrectos.
   * Extrae automáticamente la primera letra del nombre en mayúscula (inicial) al asignar Nombres.
   * Implementa la interfaz IComparable<Contacto> mediante el método CompareTo() para permitir el ordenamiento alfabético por nombre sin distinguir mayúsculas de minúsculas.
   * Incluye el método Imprimir() para mostrar la ficha formateada en consola.

3. **GestorAgenda.cs**
   * Administra el almacenamiento principal mediante el vector estático Contacto[] vectorContactos = new Contacto[50] y controla la cantidad real de elementos ocupados con totalRegistrados.
   * Inicializa en su constructor el catálogo CategoriaRegistro[] catalogoCategorias con las 3 categorías disponibles.
   * Mantiene la matriz bidimensional int[,] matrizResumen = new int[3, 2] donde las filas representan las categorías (0 = Familia, 1 = Trabajo, 2 = Otro) y las columnas el estado de favorito (0 = Favorito, 1 = No Favorito).
   * Contiene los métodos operativos: RegistrarContacto(), VisualizarContactos(), ConsultarPorCategoria(), ActualizarMatriz() y MostrarReporteMatriz().

4. **CategoriaRegistro.cs**
   * Define el registro inmutable public record CategoriaRegistro(char Codigo, string Nombre); para asociar cada código de categoría con su descripción.

5. **ResumenEstadistico.cs**
   * Define la estructura por valor public struct ResumenEstadistico con propiedades de solo lectura (TotalContactos, SumaEdades) inicializadas por constructor.
   * Implementa CalcularPromedioEdad(), verificando que el total sea mayor a cero y realizando una conversión explícita (double)SumaEdades / TotalContactos para conservar decimales.

---

## Cómo Funciona el Sistema Paso a Paso

### 1. Registro y Ordenamiento Automático (Opción 1)
* Verifica que totalRegistrados sea menor a la capacidad máxima (50).
* Instancia un objeto Contacto y solicita cada dato por consola. Si algún campo incumple las reglas (teléfono distinto de 10 dígitos, correo sin @ o ., categoría distinta de F/T/O, edad fuera de 1–120 o respuesta distinta de S/N), se lanza una excepción y el contacto no se guarda.
* Si todos los datos son válidos, almacena el objeto en vectorContactos[totalRegistrados], incrementa el contador, ordena el tramo ocupado con Array.Sort(vectorContactos, 0, totalRegistrados) y recalcula la matriz resumen.

### 2. Visualización General (Opción 2)
* Recorre vectorContactos desde 0 hasta totalRegistrados - 1 mediante un ciclo for e invoca Imprimir() en cada contacto registrado.

### 3. Consulta Filtrada por Categoría (Opción 3)
* Solicita un carácter (F, T u O), recorre el vector de contactos activos y muestra únicamente aquellos cuya propiedad Categoria coincida con la búsqueda.
### 4. Reporte Matricial y Estadísticas (Opción 4)
* Recorre la matriz matrizResumen usando GetLength(0) y GetLength(1) para imprimir el conteo cruzado entre categorías y favoritos.
* Suma las edades de los contactos activos, instancia ResumenEstadistico y muestra el total de registros junto con el promedio de edad formateado a dos decimales (F2).

---

## Reglas de Validación Implementadas

| Campo | Tipo | Regla de Validación |
| :--- | :--- | :--- |
| Nombres | string | No puede estar vacío ni contener solo espacios. |
| Teléfono | string | Exactamente 10 caracteres y todos numéricos (long.TryParse). |
| Correo | string | Debe contener @ y . sin espacios vacíos. |
| Categoría | char | Un único carácter válido: F (Familia), T (Trabajo) u O (Otro). |
| Edad | int | Número entero en el rango de 1 a 120. |
| Favorito | bool | Entrada por consola S (true) o N (false). |

---

## Requisitos y Ejecución

* SDK: .NET 6.0 o superior.
* IDE: Visual Studio Code.

Para compilar y ejecutar desde la terminal integrada en la carpeta del proyecto:

dotnet run