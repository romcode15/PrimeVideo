# Capturas para completar el informe

El examen pide: propósito breve; desarrollo en los apartados 2.1 a 2.6; código relevante como texto; figuras con títulos y descripciones; resultados y dificultades. No se incluyen las funcionalidades adicionales no implementadas. La entrega final del informe es **PDF**, aunque se prepara y completa en Word.

El Word contiene diez espacios numerados. Sustituir el recuadro de cada figura por una captura real, conservar el título y retirar las instrucciones de pegado. Ajustar el documento a la plantilla institucional de la ESPE; esa plantilla no se proporcionó con el proyecto.

## Cómo capturar y pegar

1. Mostrar el resultado solicitado en la aplicación, pgAdmin o el explorador del proyecto.
2. Pulsar **Windows + Mayús + S**, seleccionar un recorte rectangular y marcar solo el área relevante.
3. En Word, seleccionar y eliminar la tabla de una celda que sirve de espacio reservado. Pegar con **Ctrl + V** o usar **Insertar > Imágenes > Este dispositivo**.
4. En **Opciones de diseño**, elegir **En línea con el texto**. Mantener la proporción y un ancho máximo aproximado de 16 cm.
5. Mantener el pie de figura y revisar que se lean los datos. No capturar el código fuente: ya está incluido como texto.

## Figura 1. Tablas comerciales y relaciones

En pgAdmin, abrir `primevideodb > Schemas > public > Tables`. Seleccionar las siete tablas `content`, `person`, `genre`, `country`, `content_person`, `content_genre` y `content_country`. Usar la herramienta ERD de la versión instalada o generar el diagrama de la base y dejar visibles esas tablas y sus relaciones. Capturar el diagrama con nombres y claves legibles.

## Figura 2. Catálogo filtrado y paginación

Iniciar sesión y abrir `/Catalogo`. Escribir `a` en título y seleccionar **Película**. Pulsar **Filtrar** y luego avanzar a la página 2. Capturar los filtros, parte de las filas, el contador y el paginador. En el pie, indicar los filtros efectivamente utilizados; no inventar el número de resultados.

## Figuras 3 y 4. Reportes A y B

Entrar con una cuenta **Administrador**, abrir `/Reportes` y capturar por separado cada tabla. Figura 3: distribución con 325 películas y 175 series. Figura 4: cinco años con mayor cantidad, en orden descendente. Mantener visible la navegación que muestra **Usuarios y roles** para apoyar la evidencia del acceso autorizado.

## Figura 5. Tablas de Identity

En pgAdmin expandir `public > Tables` y mostrar las tablas `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens` y `AspNetRoleClaims`. Se puede añadir al mismo recorte el resultado de `SELECT "Name" FROM "AspNetRoles";`. No mostrar hashes, tokens ni contraseñas.

## Figura 6. Páginas de Identity generadas

En el explorador del IDE, expandir `Areas/Identity/Pages/Account` y `Manage`. Mostrar archivos `.cshtml` y `.cshtml.cs`, en particular `Register`, `Login`, `LoginWith2fa` y `EnableAuthenticator`. Capturar el árbol de archivos, no el editor del código.

## Figura 7. Acceso denegado a Consulta

Registrar una cuenta normal y comprobar en **Usuarios y roles**, desde el administrador, que tiene `Consulta`. En otra sesión del navegador, iniciar sesión como Consulta e introducir directamente `https://localhost:7019/Reportes`. Capturar la página de acceso denegado y la barra de direcciones. No basta con mostrar que el menú de reportes está oculto.

## Figura 8. Solicitud del segundo factor

En tu cuenta abrir **Seguridad MFA > Configurar MFA**, vincular la aplicación con QR o clave y verificar el código. Guardar los códigos de recuperación en privado. Cerrar sesión y entrar otra vez con correo y contraseña. Capturar la pantalla que solicita el código de la aplicación **con el campo vacío**. Después introducir el código correcto para comprobar el acceso, sin incluirlo en la captura.

## Figura 9. MFA activado

Tras completar el segundo factor, abrir **Seguridad MFA** y capturar el estado **Activada** y el número de códigos disponibles. No abrir **Ver configuración**, la clave manual ni los propios códigos durante esta captura. La captura anterior y esta muestran la solicitud del segundo factor y el estado habilitado.

## Figura 10. Favoritos y migración registrada

En Query Tool de pgAdmin, ejecutar y capturar los resultados:

```sql
SELECT column_name, data_type, is_nullable
FROM information_schema.columns
WHERE table_schema = 'public' AND table_name = 'Favoritos'
ORDER BY ordinal_position;

SELECT "MigrationId", "ProductVersion"
FROM "__EFMigrationsHistory";
```

Debe verse `Id`, `UsuarioId`, `ContenidoId`, `FechaRegistro` y la migración `20261218123757_IdentityYFavoritos`. El informe explica que el esquema ya existía y sus archivos se reconstruyeron; no presentar esta verificación como una creación nueva de la tabla.

## Antes de entregar

- Completar nombre del estudiante y NRC en la portada; se usó la fecha proporcionada, 30/11/2026.
- Ajustar portada y estilos a la plantilla institucional oficial, si corresponde.
- Sustituir los diez espacios reservados por capturas reales y retirar los textos de instrucciones.
- Conservar los seis fragmentos principales como texto con resaltado, junto con su archivo y explicación.
- Revisar todas las páginas en Word y usar **Archivo > Exportar > Crear documento PDF/XPS**.
- Entregar el PDF junto al ZIP (máximo 20 MB) y el enlace al repositorio.
- Si modificas el código después de esta entrega preparada, actualizar también el repositorio y regenerar el ZIP para que coincidan.
