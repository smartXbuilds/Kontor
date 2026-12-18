# Manual

Kontor es una pequeña suite ofimática en el navegador. Edita documentos de texto, hojas de cálculo,
presentaciones, cuadernos, archivos Markdown y JSON, y muestra PDF. Kontor guarda todo como archivos
normales en una carpeta. No hay base de datos.

## Resumen

| Área | Función |
|---|---|
| **Archivos** | Lista de todos los documentos: crear, subir, abrir, cambiar nombre, eliminar |
| **Editor** | Edita un archivo, o dos archivos uno al lado del otro |
| **Manual** | Esta página |
| **Ajustes** | Ubicación de almacenamiento, idioma, versión y licencias de los paquetes utilizados |

El botón ☰ de arriba a la izquierda abre el menú. Al hacer clic en **Kontor** en la barra superior se vuelve
siempre a la lista de archivos.

## Tipos de archivo compatibles

| Tipo | Extensiones | Editor |
|---|---|---|
| Documento | `.docx`, `.doc`, `.rtf`, `.odt` | Procesador de textos con cinta |
| Hoja de cálculo | `.xlsx`, `.csv` | Hoja de cálculo |
| Presentación | `.pptx` | Editor de diapositivas |
| Cuaderno | `.mxnb` | Cuaderno con celdas de texto y de código |
| Markdown | `.md` | Editor de texto con vista previa en vivo |
| JSON | `.json` | Editor de texto con vista de árbol |
| PDF | `.pdf` | solo visualización |

Kontor oculta los demás archivos de la carpeta de documentos.

## Lista de archivos

### Crear un archivo

1. Haz clic en uno de los botones de colores de arriba, p. ej. **Nuevo: Documento**.
2. Escribe un nombre sin extensión. Kontor añade la extensión correcta.
3. **Crear** abre el archivo nuevo en el editor.

Si el nombre ya existe, Kontor añade un número, p. ej. `Carta (2).docx`.

### Subir archivos

**Subir** (arriba a la derecha) copia hasta 20 archivos a la vez, de 200 MB como máximo cada uno, en la
carpeta de documentos. Los tipos de archivo que Kontor no conoce se omiten con un aviso.

### Buscar, ordenar, filtrar

- Las etiquetas sobre la lista filtran por tipo de archivo; un segundo clic quita el filtro.
- El cuadro de búsqueda filtra por nombre de archivo.
- Un clic en el encabezado de una columna (Nombre, Modificado, Tamaño) ordena la lista.

### Abrir, cambiar nombre, eliminar

- **Abrir:** haz clic en una fila.
- **Cambiar nombre:** icono del lápiz al final de la fila. La extensión se mantiene.
- **Eliminar:** icono de la papelera. El archivo no se borra, sino que se mueve a la subcarpeta `.trash`
  de la carpeta de documentos (con la fecha y la hora delante del nombre). Desde allí se puede restaurar
  con un gestor de archivos.

La carpeta en la que están los archivos se muestra debajo de la lista.

## Editor

La parte superior del editor muestra el nombre del archivo y, si hay cambios sin guardar,
**Cambios sin guardar**. La flecha de la izquierda vuelve a la lista de archivos.

### Guardar

- **Documento, hoja de cálculo, presentación, cuaderno:** con el icono de guardar o el menú de archivo de
  la cinta del editor. Allí están también **Guardar como** y **Guardar una copia**; Kontor pide un nombre
  nuevo y avisa antes de sobrescribir un archivo existente.
- **Markdown y JSON:** icono de guardar en la pequeña barra de herramientas, o **Ctrl+S**.

Kontor escribe primero en un archivo temporal y luego reemplaza el antiguo. Si el guardado falla, la versión
anterior queda intacta.

Al salir del editor con cambios sin guardar, Kontor pregunta si se descartan.

### Markdown y JSON

La barra de herramientas de la derecha cambia entre tres vistas:

- **Solo texto**
- **Texto y vista previa** uno al lado del otro; arrastra el divisor para cambiar el tamaño
- **Solo vista previa**

La vista previa se actualiza tras una breve pausa al escribir. Para JSON muestra un árbol desplegable, o un
mensaje de error si el JSON no es válido.

### Ver PDF

Los PDF se muestran, no se editan.

### Dos documentos a la vez

1. Haz clic en **Abrir un segundo documento** arriba a la derecha en el editor.
2. Elige el segundo archivo de la lista.
3. Cambia entre **Uno al lado del otro** y **Uno encima del otro** con los dos iconos de arriba a la derecha.

El divisor entre los documentos se puede arrastrar; un doble clic en el divisor horizontal vuelve a 50/50.
La ✕ del encabezado del segundo documento lo cierra.

La disposición y el segundo documento solo se pueden cambiar si no hay nada sin guardar, porque los editores
se vuelven a cargar.

## Exportar como PDF

El icono PDF del encabezado de un archivo abre el diálogo de exportación. Se exporta la versión guardada, por
eso el botón está desactivado mientras haya cambios sin guardar.

| Ajuste | Significado |
|---|---|
| Tamaño de página | A4, A5, A3, Letter o **Como en el documento** |
| Orientación | Vertical, horizontal o **Como en el documento** |
| Margen | en milímetros; vacío conserva el margen del documento |
| Encabezado y pie de página | un campo para izquierda, centro y derecha |
| Sin encabezado ni pie en la primera página | p. ej. para una portada |
| Marca de agua | texto en diagonal en cada página, p. ej. BORRADOR |

Marcadores en el encabezado y el pie de página:

| Marcador | se convierte en |
|---|---|
| `{page}` | número de página |
| `{pages}` | número de páginas |
| `{datei}` | nombre del archivo |
| `{datum}` | fecha de hoy |

El PDF se guarda como `<nombre>.pdf` junto al archivo en la carpeta de documentos. Si ya existe, Kontor
pregunta antes de sobrescribirlo. Tras la exportación, **Abrir** en el mensaje lo muestra. Kontor recuerda
los últimos ajustes; **Restablecer** vuelve a los valores predeterminados.

Notas:

- Las diapositivas conservan su tamaño; tamaño de página, orientación y margen no se aplican.
- Markdown, JSON y hojas de cálculo sin configuración de página propia reciben A4.
- JSON se imprime como bloque de código.
- Los cuadernos no tienen exportación a PDF; usa en su lugar la función de impresión del editor de cuadernos.

## Ubicación de almacenamiento

Todos los documentos son archivos normales en la **carpeta de documentos**. Por defecto es `Kontor` dentro
de la carpeta Documentos del usuario. La ruta real se muestra debajo de la lista de archivos y en los ajustes.

Kontor crea además dos subcarpetas:

| Carpeta | Contenido |
|---|---|
| `.trash` | archivos eliminados |
| `.kontor` | datos internos, p. ej. `pdf-settings.json` con los últimos ajustes de exportación |

Como son archivos normales, cualquier herramienta de copia de seguridad o sincronización puede guardarlos, y
otros programas pueden abrirlos. Kontor no muestra subcarpetas de la carpeta de documentos.

Para cambiar la carpeta, define `Kontor:DocumentsPath` en `appsettings.json` o la variable de entorno
`Kontor__DocumentsPath` y reinicia Kontor. `~` representa la carpeta personal.

## Idioma y apariencia

- **Idioma:** selector arriba a la derecha o en los ajustes (alemán, inglés, español, francés, chino,
  japonés). La página se recarga y el navegador recuerda la elección.
- **Claro/oscuro:** botón de sol/luna arriba a la derecha.

## Conviene saber

- Kontor no tiene inicio de sesión. Úsalo solo en tu propio ordenador o en una red de confianza.
- No se admite que varias personas editen el mismo archivo a la vez: gana el último guardado.
- Los editores de oficina (cinta) se muestran en inglés.
