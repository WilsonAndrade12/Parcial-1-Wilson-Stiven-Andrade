### Sistema de Gestión de Estudiantes con Envío de Correos



##### Resumen



Esta aplicación de escritorio desarrollada en C# y Windows Forms permite registrar, visualizar, editar y almacenar información académica de estudiantes, con funcionalidades avanzadas como generación de fichas individuales y envío de correos electrónicos con adjuntos.



##### Funcionalidades principales



Registro de estudiantes con campos: nombre, edad, 3 notas, género, actividades extracurriculares.



Visualización de estudiantes en lista y tabla. Selección sincronizada.



Edición tanto vía controles específicos como directamente en la tabla.



Cálculo automático de promedio y estado (aprobado/reprobado) con representación gráfica.



Persistencia completa usando archivo CSV con serialización dentro de una DLL personalizada.



Generación y almacenamiento automático de ficha individual de estudiante en formato txt.



Envío de correo electrónico con ficha como archivo adjunto, con validación básica y control de errores.



Búsqueda rápida por nombre con retorno de resultados y mensajes.



Registro de actividades importantes y errores en un control de log visual.



##### Estructura del código



Se organiza en un formulario principal Form1 que contiene:



Métodos para manejar eventos del GUI: botones, lista, tabla.



Funciones auxiliares para conversiones, validaciones y actualizaciones.



Variable global List<string\[]> estudiantesMemoria para almacenar datos durante la ejecución.



Variables para controlar rutas de archivos y configuración.



##### Uso y pruebas



###### **Carga y guardado CSV**

Botón para cargar datos desde CSV.



Botón para guardar datos al CSV actual.



###### **Registro y edición**

Panel de ingreso con validación.



Listado sincronizado en DataGridView y ListBox.



Edición via controles y tablas.



Botón de búsqueda para localizar estudiantes.



###### **Gestión de fichas**

Genera ficha txt para estudiante seleccionado.



Visualiza mensajes de proceso y errores.



###### **Envío de correos**

Solicita datos de destinatario, asunto y contenido.



Envia correo con ficha adjunta.



Maneja errores SMTP y regista eventos.



###### **Configuración necesaria**

Archivo app.config debe contener las claves SMTP: smtpUser, smtpPass, smtpHost, smtpPort.



Imágenes (aprobado, reprobado) deben estar en Properties.Resources.



Archivo CSV predeterminado: estudiantes.csv.



##### Notas de desarrollo



Se usan prácticas recomendadas de manejo de eventos y disposables (using).



Validaciones básicas implementadas para campos requeridos y correos.



Sistema flexible para ajustes futuros (más campos, tipos, validación).



GUI sencilla para facilidad de uso y evaluación en contexto académico.



##### Nota sobre el envío de correos electrónicos



La función de envío de correos fue probada y funciona usando una cuenta personal de Gmail, configurada directamente en el código fuente, únicamente para fines de prueba y cumplimiento académico. Si desea hacer pruebas con un servidor real SMTP, simplemente configure los valores en el archivo `app.config` y adapte el código para usarlos (campos smtpUser, smtpPass, smtpHost y smtpPort).



Este enfoque fue adoptado por facilidad, para evitar problemas de permisos SMTP y asegurar la entrega y recepción de los mensajes durante la presentación/prueba del proyecto.



