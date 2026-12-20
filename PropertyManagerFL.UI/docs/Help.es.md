# Manual de usuario — Property Manager

> Guía práctica de la aplicación **Property Manager**: inmuebles, unidades, inquilinos, contratos de arrendamiento, rentas, pagos, gastos, documentos, mensajes, agenda y administración.
>
> Destinado al único usuario de la aplicación. No se necesitan conocimientos de programación.
>
> 💡 Este manual está disponible **dentro de la aplicación**: haga clic en el botón `?` de la **barra superior** para abrirlo en un diálogo sin abandonar la página en la que se encuentra.
>
> 💡 El botón con el **icono de libro**, junto a `?`, abre la **Guía de operaciones**: un complemento más corto, centrado en rentas impagadas o parciales y en el funcionamiento de los avisos.

---

## Índice

- [Ámbito y límites (Portugal)](#ámbito-y-límites-portugal)
- [1. Primeros pasos](#1-primeros-pasos)
- [2. Visión general y navegación](#2-visión-general-y-navegación)
- [3. Panel de control](#3-panel-de-control)
- [4. Inmuebles](#4-inmuebles)
- [5. Unidades](#5-unidades)
- [6. Inquilinos](#6-inquilinos)
- [7. Arrendamientos](#7-arrendamientos)
  - [7.6 Litigios (expediente)](#76-litigios-expediente)
- [8. Rentas y pagos](#8-rentas-y-pagos)
- [9. Gastos](#9-gastos)
- [10. Contactos, propietario y documentos](#10-contactos-propietario-y-documentos)
- [11. Mensajes, notificaciones y agenda](#11-mensajes-notificaciones-y-agenda)
- [12. Plantillas de cartas](#12-plantillas-de-cartas)
- [13. Calculadoras y mapas](#13-calculadoras-y-mapas)
- [14. Administración](#14-administración)
- [15. Resolución de problemas](#15-resolución-de-problemas)
- [16. Preguntas frecuentes](#16-preguntas-frecuentes)
- [Apéndice A — Rutas principales](#apéndice-a--rutas-principales)

---

## Ámbito y límites (Portugal)

> **Esta aplicación está pensada para Portugal.** La interfaz y las plantillas existen en cuatro idiomas, pero las reglas fiscales, registrales y los coeficientes son portugueses. Traducir la interfaz o una plantilla no cambia la jurisdicción.

- **No sustituye el asesoramiento profesional.** Confirme valores, plazos y obligaciones con un contable, abogado, la Autoridad Tributaria portuguesa, el ayuntamiento o el registro de la propiedad.
- **Moneda.** Los importes son siempre en euros, independientemente del idioma: el símbolo es `€` y los separadores/orden siguen la cultura activa.
- **IMI y VPT son estimaciones.** El VPT oficial figura en la Caderneta Predial; el IMI depende del coeficiente municipal y puede incluir exenciones/reducciones que la aplicación no aplica. El coeficiente se actualiza manualmente.
- **IRS e ingresos.** El tipo es configurable y no distingue residentes de no residentes; no sustituye las declaraciones fiscales. Los límites mínimos de ingresos anuales y mensuales a efectos del IRS (impuesto portugués sobre la renta de las personas físicas) usados por la aplicación son configurables por la instalación, deben revisarse anualmente y no son valores legales permanentes.
- **Coeficientes de renta y cartas.** El coeficiente anual se introduce manualmente; los plazos de las cartas y las reglas de renovación/revocación son configurables pero no validan jurídicamente el acto.
- **Datos portugueses.** Se validan los NIF portugueses; un identificador fiscal extranjero puede rechazarse. Caderneta Predial/Matriz, certificado energético, inspección de gas, licencia y seguro son registros informativos: confirme su validez legal.
- **Lo que la aplicación no hace.** No emite facturas certificadas/recibos electrónicos/e-fatura/SAF-T, no comunica contratos a la Autoridad Tributaria, no presenta IMI/IRS y no gestiona cobros coercitivos ni desahucios. Los cobros son registros internos.
- **Datos personales.** La aplicación guarda NIF, identificación, ingresos y documentos; las copias de seguridad contienen datos personales. Restrinja el acceso, defina retención y recuerde que archivar no elimina.

> Estas limitaciones se aplican en especial a las secciones 5 (unidades), 6 (inquilinos), 7 (arrendamientos), 12 (plantillas de cartas), 13 (calculadoras) y 14.2 (copias de seguridad).

---

## 1. Primeros pasos

### 1.1 Iniciar sesión

1. Abra la dirección de la aplicación en el navegador.
2. Introduzca su **correo electrónico** y su **contraseña**.
3. Haga clic en **Iniciar sesión**.
4. Si todavía no tiene cuenta, use el enlace de **registro** en la pantalla de autenticación (en algunas instalaciones la cuenta la crea el administrador).

### 1.2 Elegir el idioma

1. En la barra superior, utilice el **selector de idioma**.
2. Elija entre **Portugués**, **Inglés**, **Español** y **Francés**.
3. La elección se guarda en la configuración de la aplicación y recarga la interfaz.

> 💡 El contenido que introduce (nombres, direcciones, descripciones) **no se traduce**: solo se traduce la interfaz. Puede tener la interfaz en español y sus datos en portugués.
>
> 📄 **Idioma de la interfaz ≠ idioma de los documentos.** Los contratos y cartas emitidos son siempre en **portugués**, que es la versión que prevalece. El idioma de la interfaz solo cambia los menús y los textos de pantalla. En **Plantillas de cartas** puede consultar cada plantilla en PT/EN/ES/FR; las versiones traducidas aparecen marcadas como **traducción de cortesía** (marca de agua y pie de página) y no sustituyen a la versión portuguesa.

### 1.3 Configurar el Propietario (arrendador)

El **Propietario** es el arrendador único: el usuario real de la aplicación. Es la persona propietaria de los inmuebles, el **remitente** de todas las cartas y el **primer otorgante** de los contratos. En una instalación nueva, empiece por aquí: mientras falten el nombre, la dirección o el código postal, la creación de arrendamientos queda bloqueada.

1. En el menú lateral, abra **Propietario** (`/ProprietarioPage`).
2. Rellene los datos personales: **Nombre**, **Dirección**, **Código postal** (texto libre, p. ej. `2870-348 Montijo`), **Naturalidad**, **Fecha de nacimiento**, **Estado Civil**, **Documentación**, **Caducidad**, **NIF** y, si procede, **IBAN**, **Contactos** y **email**.
3. Haga clic en **Guardar**. Si los campos son válidos, se pide la confirmación de los datos (creación/modificación); **Sí** guarda, **No** vuelve al formulario.
4. Si falta algún campo o no es válido, aparece una ventana de validación con los errores; corrija los campos indicados y vuelva a guardar.
5. Cuando la grabación termina correctamente, vuelve a **Ajustes** (`/admin/appsettings`).

> 💡 Existe un solo registro de Propietario. No cree un segundo: estos datos son el remitente de todas las cartas (`NomeSenhorio`, `MoradaSenhorio`, `CodigoPostalSenhorio`) y el otorgante del contrato.

### 1.4 Crear el primer inmueble

1. En el menú lateral, abra **Inmuebles** (`/imoveis`).
2. Haga clic en **Nuevo** (el botón verde con `+`).
3. Rellene los datos de identificación y la **dirección** del inmueble.
4. Haga clic en **Guardar**.

### 1.5 Crear la primera unidad

1. Abra **Inmuebles** y seleccione el inmueble deseado.
2. Añada una **unidad**, por ejemplo un apartamento o un local.
3. Rellene la identificación de la unidad, la **renta**, el **tipo** y la **situación**.
4. Puede cargar **imágenes** de la unidad en el gestor de imágenes (`/fracoes/imagesmanager`).

### 1.6 Crear el primer inquilino

1. En el menú lateral, abra **Inquilinos** (`/inquilinos`).
2. Haga clic en **Nuevo** y rellene los datos personales y de contacto.
3. Si procede, asocie un **garante**.
4. Guarde.

### 1.7 Crear el primer arrendamiento

1. Abra **Arrendamientos** (`/arrendamentos`).
2. Haga clic en **Nuevo**.
3. Asocie la **unidad** y el **inquilino**, e indique la fecha de inicio, el plazo y el importe de la renta.
4. Guarde. A partir de aquí podrá generar el contrato y las cartas relacionadas.

### 1.8 Tabla «quiero hacer X → voy a Y»

| Quiero… | Voy a… | Ruta |
|---|---|---|
| Ver el resumen general | Inicio | `/` |
| Configurar los datos del arrendador | Propietario | `/ProprietarioPage` |
| Gestionar inmuebles | Inmuebles | `/imoveis` |
| Gestionar unidades e imágenes | Inmuebles → unidad | `/fracoes/viewunits` |
| Gestionar inquilinos | Inquilinos | `/inquilinos` |
| Gestionar contratos | Arrendamientos | `/arrendamentos` |
| Procesar las rentas mensuales | Pagos → Procesar rentas | `/monthlyrentprocessing` |
| Registrar pagos | Pagos → Mantenimiento | `/recebimentos/manutencao` |
| Gestionar gastos | Gastos → Mantenimiento | `/despesas/manutencao` |
| Editar cartas | Administración → Plantillas de cartas | `/LetterTemplates` |
| Ver notificaciones | Campana en la barra superior | `/notifications` |
| Abrir la agenda | Agenda | `/scheduler` |
| Ajustes y copias de seguridad | Mantenimiento | `/admin/appsettings` |

---

## 2. Visión general y navegación

### 2.1 Barra superior

Contiene:

- El botón para **abrir/cerrar el menú lateral**.
- El nombre de la aplicación.
- El botón de **ayuda** (`?`) — abre este manual sin salir de la página.
- El botón con **icono de libro** — abre la **Guía de operaciones** (rentas impagadas, pagos parciales y avisos).
- La **campana de notificaciones**.
- El **selector de idioma**.
- El **nombre de usuario** (enlace para gestionar la cuenta).
- El botón de **tema claro/oscuro**.
- La opción de **cerrar sesión**.

### 2.2 Menú lateral

El menú está organizado en grupos:

- **General** — Inicio, Inmuebles, Inquilinos, Arrendamientos, Gastos, Pagos, Calculadoras, Contactos, Documentos, Mensajes y Agenda.
- **Administración / mantenimiento** — Registros, Ajustes, Copia de seguridad de la base de datos y Copia de seguridad de archivos.

Los grupos con subelementos se expanden o contraen al hacer clic. El elemento activo aparece resaltado.

### 2.3 Rejillas

Casi todas las listas usan una rejilla con barra de herramientas. Las operaciones más habituales son:

| Acción | Cómo |
|---|---|
| Buscar | Cuadro de búsqueda en la barra de la rejilla |
| Ordenar | Hacer clic en el encabezado de una columna |
| Exportar | `PdfExport` o `ExcelExport` en la barra de herramientas |
| Expandir/contraer filas | Botones de expandir/contraer en la barra |
| Crear | Botón **Nuevo** |
| Editar / eliminar | Botones en la fila o menú contextual |

> 💡 En algunas rejillas, el clic derecho abre un **menú contextual** con acciones rápidas (cartas de retraso, actualización de rentas, etc.).

---

## 3. Panel de control

La página de inicio (`/`) presenta los indicadores generales: resumen de inmuebles, inquilinos, arrendamientos, rentas y gastos, además de alertas y actividad reciente.

- Use las tarjetas para saltar al área correspondiente.
- Si una cifra está desactualizada, recargue la página (F5).
- Las **alertas** del panel son las mismas que muestra la campana de notificaciones: no son avisos distintos por página.

---

## 4. Inmuebles

Página: **Inmuebles** (`/imoveis`). También existe una vista alternativa en `/properties`.

### 4.1 Qué es un inmueble

El **inmueble** es el nivel superior: un edificio, una casa o un conjunto. Dentro de él se encuentran las **unidades**.

### 4.2 Crear y editar

1. Haga clic en **Nuevo**.
2. Rellene la identificación y la dirección.
3. Guarde.
4. Para modificarlo, use el botón de edición en la fila de la rejilla.

### 4.3 Exportar y buscar

La rejilla permite buscar, ordenar y exportar a PDF. Al seleccionar un inmueble, **Exportar PDF** genera el **Resumen del Inmueble**: la cabecera con la fotografía y los datos del inmueble, seguida de una ficha por unidad actual (no enajenada) con tipo, tipología, planta/lado, renta, superficies, baños, comodidades marcadas, certificación energética, conservación, artículo de matriz, licencia de habitabilidad y observaciones. Las unidades enajenadas no se incluyen.

---

## 5. Unidades

Páginas: **Unidades** (`/fracoes/viewunits`) y **Gestor de imágenes** (`/fracoes/imagesmanager`).

### 5.1 Qué es una unidad

Una **unidad** es una división dentro del inmueble, por ejemplo un apartamento, un local o un garaje. El **arrendamiento** y la **renta** se asocian a la unidad.

### 5.2 Datos principales

- Identificación y descripción.
- **Tipo de unidad** y **situación** (por ejemplo, disponible o arrendada).
- **Renta** y valor del **impuesto municipal sobre inmuebles (IMI)**.
- **Seguro** asociado.
- **Activa / inactiva**.

> 💡 Al desmarcar **Activa**, el **estado** pasa automáticamente a **Reservada**: una unidad inactiva no puede seguir «Alquilada». Al reactivarla, el estado pasa a **Libre**.

### 5.3 Imágenes

1. Abra el gestor de imágenes (`/fracoes/imagesmanager`).
2. Seleccione la unidad.
3. Cargue una o más imágenes.
4. Confirme la carga; las imágenes estarán disponibles en la vista de la unidad.

> 💡 Si la carga falla con `Access to the path ... is denied`, la carpeta de carga del servidor no tiene permisos de escritura: pida al administrador que corrija los permisos en IIS.

---

## 6. Inquilinos

Página: **Inquilinos** (`/inquilinos`).

### 6.1 Crear un inquilino

1. Haga clic en **Nuevo**.
2. Rellene el **nombre**, los **contactos** y los datos de identificación.
3. Si procede, asocie un **garante**.
4. Guarde.

### 6.2 La ficha del inquilino

La ficha reúne:

- Datos personales y de contacto.
- **Documentos** cargados (`DocumentosInquilino`).
- **Saldo corriente** (`SaldoCorrenteInquilino`): lo que se debe o lo que hay a favor.
- Contratos asociados.

### 6.3 Actualizar el importe de la renta

Hay dos formas:

- **Manualmente**: en **Arrendamientos**, seleccione el contrato y elija **Actualizar importe de la renta** en la barra de herramientas (abre `/updaterentvalue/{id}` para el inquilino del contrato). En el diálogo puede elegir el **año del coeficiente**; el nuevo importe es `renta × coeficiente`, redondeado al céntimo.
- **Mediante carta**: en **Arrendamientos → Actualización de rentas** (`/updaterentsletter`).

> ℹ️ La carta de actualización de rentas generada desde **Arrendamientos** usa la subida manual más reciente del inquilino y el coeficiente de su **año de referencia**. El plazo válido va de `Data_Fim - PrazoEnvioCartaAumento` hasta `Data_Fim` (inclusive); fuera de él se muestra un aviso no bloqueante. Un plazo de `0` desactiva el aviso.

### 6.4 Cartas rápidas

El menú contextual del inquilino permite generar directamente:

- **Carta de retraso en el pago**.
- **Carta de revocación / oposición al contrato**.
- **Carta de actualización de rentas**.

> ⚠️ Antes de generar una carta, compruebe que los datos del contrato y del inquilino son correctos: la carta usa los valores guardados.

> ℹ️ El contrato generado usa el **IBAN** del propietario, la **fianza** definida en Ajustes (renta × meses) y la **validez del certificado energético** (fecha de emisión de la unidad + años configurados).

> ℹ️ Los documentos emitidos son siempre en **portugués** y usan la plantilla `_Portugues`; los importes son siempre en **euros**. El idioma predeterminado en **Administración → Ajustes** solo afecta a la interfaz. Para leer una plantilla en otro idioma, use **Plantillas de cartas → Idioma del documento**: las versiones EN/ES/FR son traducciones de cortesía, señaladas con marca de agua y pie de página, y prevalece la versión portuguesa. No es necesario cambiar el idioma de la aplicación para emitir documentos en portugués.

### 6.5 Archivar inquilino o garante

- El botón de la rejilla con el icono de caja cambió de **Eliminar** a **Archivar**. La operación marca `Ativo=0` y añade una nota con la fecha de la decisión; no elimina registros.
- Los contratos, recibos, documentos, historial y notificaciones siguen disponibles, incluidos los contratos antiguos.
- No se puede archivar un inquilino o garante con contrato activo: termine primero el contrato. El registro permanece en la rejilla con el campo **Activo** desmarcado.
- La lista de **Inquilinos** muestra solo los **Activos** de forma predeterminada; use **Todos** para ver los archivados y **Reactivar** (icono de flecha) para devolverlos al estado activo. Archivar un registro ya archivado solo muestra un aviso y no cambia nada.

### 6.6 Retirar una fracción del patrimonio

En **Inmuebles**, use **Retirar del patrimonio** en la fracción. La fracción pasa a historial, solo lectura; no se elimina nada. Contratos, inquilinos, pagos, gastos y documentos se mantienen, y las rentas recibidas siguen contando en las estadísticas. Solo se permite sin contrato activo, deuda o lote pendiente. Es definitivo y no se puede revertir. La cuadrícula de Inmuebles muestra todos los inmuebles e indica si están **Activos** o en **Histórico** (patrimonio); la ocupación se indica a nivel de la fracción. Las fracciones fuera del patrimonio quedan solo de lectura.

---

## 7. Arrendamientos

Página: **Arrendamientos** (`/arrendamentos`).

### 7.1 Qué es un arrendamiento

Un arrendamiento vincula un **inquilino** a una **unidad**, con fecha de inicio, plazo e importe de la renta. La aplicación avisa cuando un contrato está próximo a terminar o cuando hay rentas atrasadas.

### 7.2 Crear un contrato

Hay dos botones, según si el contrato ya existe o no:

| Botón | Cuándo usar | Qué hace la aplicación al guardar |
|---|---|---|
| **Nuevo** | Contrato que empieza ahora y aún no tiene historial en la aplicación. | Crea el arrendamiento y genera automáticamente la primera renta y la fianza. El saldo corriente del inquilino se actualiza con los pagos iniciales. El plazo, la renovación automática, los comprobantes y la fianza siguen **Administración → Ajustes**. |
| **Existente** | Contrato ya firmado o en curso cuyo historial no está registrado en la aplicación. | No genera la renta ni la fianza iniciales. Pide la **fecha del último pago**, calcula el importe ya debido y permite marcar **Pagos al día** o indicar el importe **En falta**; ese importe queda registrado en la cuenta corriente del inquilino como saldo a la fecha. |

**Nuevo**

1. Haga clic en **Nuevo**.
2. Seleccione la **unidad** y el **inquilino**.
3. Introduzca la **fecha de inicio**, el **plazo** y el **importe de la renta**.
4. Guarde.

**Existente**

1. Haga clic en **Existente**.
2. Seleccione la **unidad** y el **inquilino** e introduzca la **fecha de inicio** real del contrato.
3. Introduzca la **fecha del último pago** (debe ser reciente: desde el día 1 del mes de hace dos meses).
4. Si los pagos están al día, marque **Pagos al día**; en caso contrario, confirme el importe **En falta**.
5. Guarde.

> ℹ️ Al final, en ambos casos, la aplicación pregunta si desea **Emitir contrato**. En el flujo **Existente** sirve para registrar el documento ya firmado; el contrato queda registrado aunque no lo emita.

> ⚠️ La unidad no puede tener otro arrendamiento activo registrado. **Existente** no sustituye a **Nuevo** para contratos nuevos: no crea la renta ni la fianza iniciales.

> ⚠️ Para crear o guardar un arrendamiento es necesario registrar propietario, inmueble, unidad e inquilino. Mientras no existan, los botones **Nuevo**, **Existente** y **Guardar** permanecen desactivados y se muestra un aviso.

### 7.3 Acciones en la rejilla

La barra de herramientas y el menú contextual permiten:

- **Emitir contrato** — en contratos activos, genera el contrato y registra el documento; también permite regenerarlo cuando el contrato está marcado como emitido pero no tiene documento registrado.
- **Ver el contrato** (`Ver contrato`).

> ℹ️ La emisión exige un propietario, una unidad y un inquilino válidos. Si el contrato tiene fiador, los datos del fiador también deben ser válidos; si falta algún dato obligatorio, la aplicación muestra un error y deja el contrato como está. Si el contrato no tiene fiador, el bloque del tercero queda omitido en el documento generado; cuando existe, se rellena el NIF del fiador.

> ℹ️ Mientras se genera el contrato, la aplicación bloquea las acciones e indica la fase en curso. Al terminar muestra siempre el resultado: contrato emitido o error. En caso de error, el mensaje incluye una referencia (Ref.) para localizar el registro en **Administración → Logs**.
- **Ampliar el plazo del contrato**.
- **Actualizar el importe de la renta** (cambia la renta de la unidad, usada en el procesamiento mensual).
- **Actualizar rentas** y generar la carta correspondiente.
- Consultar el **saldo corriente del inquilino** en la ficha del inquilino.

> En **Histórico** solo está disponible **Ver el contrato**, y solo si el contrato fue emitido; las acciones que modifican el contrato requieren un contrato activo.

### 7.4 Terminar un contrato (archivado)

1. En la vista **Activos** (predeterminada), seleccione un contrato activo.
2. Haga clic en **Terminar contrato** en la barra de herramientas: solo está habilitado con un contrato activo seleccionado.
3. Indique la **fecha de salida**, el **motivo** y, si lo desea, las **notas**; confirme.
4. El contrato pasa a **Histórico**. En **Todos**, la columna **Estado** muestra qué contratos están activos y cuáles son históricos.

Terminar es una operación **transaccional**: establece la fecha de salida, libera la unidad, guarda el historial y añade `Contrato já não está ativo; decisão tomada em <data>` a las notas del contrato, del inquilino y del fiador que cumpla los requisitos. No se elimina nada: inquilinos, fiadores y contratos siguen siendo consultables. El inquilino se archiva; el fiador solo se archiva si no tiene otro contrato activo.

> ⚠️ Tener rentas pendientes **no impide** terminar el contrato, pero genera una alerta de aviso con una sugerencia para regularizar la deuda.

> ℹ️ El diálogo también avisa, sin bloquear, sobre la **carta de revocación**: usa los plazos configurados de envío y respuesta y pide confirmación si no hay constancia de envío, la respuesta está atrasada o la carta se envió con poca antelación. La fecha del contrato nunca se cambia automáticamente.

> 💡 `Data_Fim` no es editable. La **renovación automática** solo genera una alerta para confirmar el plazo; nunca cambia la fecha silenciosamente. Para actualizar el plazo, seleccione el contrato en **Arrendamientos** y use **Ampliar el plazo del contrato** en la barra de herramientas. Cada acción suma el plazo del contrato a la `Data_Fim` actual; si el plazo venció hace años, pueden ser necesarias varias acciones.

### 7.5 Coeficientes de actualización

En **Arrendamientos → Coeficientes** (`/updatecoefficients`) puede gestionar los coeficientes utilizados en el cálculo de las actualizaciones anuales de la renta.

> ℹ️ El **año** tiene 4 dígitos y el coeficiente debe estar entre 0 y 10 (hasta 5 decimales); se aceptan `.` y `,` como separador decimal. Si el guardado falla, el aviso muestra el motivo y un ID de correlación: busque ese mismo ID en los registros de la aplicación.

> ℹ️ En **Actualizar importe de la renta** puede elegir el **año del coeficiente** (por omisión, el año en curso). El importe propuesto es `renta × coeficiente`, redondeado al céntimo (p. ej. 400 € × 1,0256 = 410,24 €). El aviso "ya actualizado" se comprueba por el año de referencia elegido.

> 💡 Según la configuración de la instalación, el menú *Arrendamientos* puede aparecer con submenús (Mantenimiento y Actualización de rentas) en lugar de un único elemento.

### 7.6 Litigios (expediente)

Página: **Litigios** (`/litigios`).

El litigio es un **expediente por fracción + inquilino** — no por contrato. Un expediente existente no desaparece cuando el contrato pasa a **Historial**: permanece en **Litigios** para consulta (y para edición, si sigue abierto). **No se puede crear un expediente nuevo a partir de un contrato en Historial** — **Nuevo litigio** exige una fracción alquilada con contrato activo. Cada expediente tiene una referencia automática `LIT-AAAA-NNN`, categoría, motivo, fecha de inicio, estado y notas.

Abra un litigio solo cuando la situación no se resuelve de forma amistosa — por ejemplo, rentas impagadas sin acuerdo, incumplimiento de obras o negativa a liberar la fracción al final del contrato tras la carta de revocación. Un acuerdo de pago a plazos puede seguirse en **Pagos → Mantenimiento** con pagos parciales, sin expediente. Si se abre el expediente y después se llega a un acuerdo, ciérrelo como **Resuelto — Se mantiene alquilada**. La aplicación no registra quién ganó o perdió: use el **motivo** y las **notas** para el desenlace. La carta de revocación y las alertas **no abren expedientes automáticamente**.

1. En **Litigios**, haga clic en **Nuevo litigio**.
2. Elija la **propiedad** (solo propiedades activas con fracciones alquiladas) y después la **fracción alquilada** de esa propiedad; el **inquilino** es solo informativo y se rellena con el contrato activo de la fracción.
3. Elija la **categoría** (la lista se gestiona en **Categorías**), indique el **motivo** y la **fecha de inicio** (no puede ser futura).
4. Guarde.

Reglas:

- Solo puede haber **un expediente abierto por fracción + inquilino**; varios motivos viven en el mismo expediente. Los expedientes de otros inquilinos, de inquilinos anteriores o ya cerrados pueden coexistir.
- La creación de un **nuevo litigio** está limitada a **fracciones alquiladas** (con contrato activo); las situaciones posteriores al fin del contrato no se tratan en esta aplicación. Los expedientes existentes siguen disponibles para consulta/edición, incluso después de que el contrato pase a **Historial**.
- Mientras exista un expediente abierto del **inquilino/contrato actual**, la fracción queda bloqueada para edición y eliminación (**En litigio**); las rentas, pagos y recibos siguen funcionando. Un expediente de un inquilino anterior **no** bloquea la fracción.
- **Estados**: **Abierto**, **En negociación**, **En tramitación**, **En fase judicial** (abiertos) y **Resuelto** / **Sin resolución** (cerrados). Entre los estados abiertos puede moverse libremente.
- El cierre se hace con **Resolver litigio**: elija el estado (**Resuelto** o **Sin resolución**), la fecha de cierre (entre el inicio, el último acontecimiento no anulado y hoy) y, si procede, el **resultado**: **Se mantiene alquilada** o **La fracción quedó libre** — esta última termina el contrato mediante el flujo normal de fin de contrato. El resultado describe el destino de la fracción, no quién ganó: **Se mantiene alquilada** incluye el acuerdo con el inquilino y **La fracción quedó libre** no exige decisión judicial. Puede escribir **notas de cierre**. Un expediente cerrado **no se reabre** y queda solo de lectura.
- **Acontecimientos** (en el expediente): tipo **Nota**, **Comunicación**, **Tribunal**, **Pago** u **Otro**, con fecha (nunca anterior al inicio del expediente) y descripción. Pueden editarse mientras el expediente está abierto, pero **no se eliminan**: use **Anular acontecimiento** e indique el motivo; el acontecimiento queda registrado como anulado.
- **Acciones**: tareas del expediente (p. ej. "enviar carta certificada"), con descripción, fecha límite opcional y, opcionalmente, **Acontecimiento asociado**. Esa lista muestra los acontecimientos del propio expediente aún no anulados (formato `fecha - descripción`); si el expediente aún no tiene acontecimientos, la lista muestra solo **Sin acontecimiento asociado** y una indicación para crear primero un acontecimiento en **Acontecimientos**. Elija **Sin acontecimiento asociado** para quitar el vínculo. Si el acontecimiento asociado se anula, sigue visible en la lista marcado como **(anulado)**. Las acciones permanecen **Pendientes** hasta marcarlas como **Completadas** o **Canceladas**; las pendientes con fecha límite vencida aparecen **en atraso** y no se puede cerrar el expediente mientras haya acciones pendientes.
- **Documentos**: haga clic en **Adjuntar documento**, indique una descripción (opcional) y elija el archivo hasta **20 MB** (PDF, Word, Excel, texto, imágenes, correo `.msg`/`.eml` y `.zip`); el envío es inmediato. No se puede repetir el nombre del archivo en el mismo expediente. Los PDF se abren en el visor de la aplicación; al eliminar un documento se borran el registro y el archivo.
- **Categorías**: se gestionan en **Categorías**; una categoría inactiva deja de aparecer en nuevos expedientes pero se mantiene en los existentes y no puede desactivarse mientras esté en uso.
- **Cartas del arrendamiento**: el detalle del expediente muestra las cartas de impago de renta y de revocación (envío y respuesta) registradas en el contrato; el aviso en la parte superior de la página recuerda que forman parte del proceso.
- En expedientes existentes, **Editar litigio** permite cambiar categoría, motivo, notas, estado, fracción y arrendamiento (el arrendamiento debe pertenecer a la fracción elegida).
- Tras el cierre, datos, acontecimientos, acciones y documentos quedan **solo de lectura**.
- El **panel** superior muestra el número de expedientes por estado y las acciones pendientes/en atraso.
- **Exportar PDF**: en el detalle del expediente, el botón **Exportar PDF** genera el expediente completo en PDF (identificación, acciones, acontecimientos, documentos y cartas del arrendamiento), en el idioma de la interfaz, con vista previa para descargar o imprimir. Los documentos se listan; los archivos no se incorporan al PDF.
- Desde el historial del **inquilino** (rejilla de inquilinos, pestaña **Litigios**) y desde la **fracción** (botón con martillo **En litigio** en la rejilla de fracciones) se abre la lista ya filtrada; use **Mostrar todos** para quitar el filtro.

**Flujo completo (de la apertura al cierre):**

1. **Abrir el expediente** con **Nuevo litigio** (propiedad → fracción alquilada → categoría, motivo y fecha de inicio).
2. **Registrar acontecimientos** en **Acontecimientos** (Nota, Comunicación, Tribunal, Pago u Otro), con fecha y descripción; use **Anular** con motivo para corregir un registro (nunca se elimina).
3. **Crear acciones** en **Acciones** (tareas/plazos), opcionalmente vinculando cada una a un acontecimiento; márquelas como **Completadas** o **Canceladas** al terminar.
4. **Adjuntar documentos** en **Adjuntar documento** (hasta 20 MB por archivo); los PDF se abren en el visor de la aplicación y eliminar un documento borra el registro y el archivo.
5. **Actualizar el estado** entre **Abierto**, **En negociación**, **En tramitación** y **En fase judicial** según el avance.
6. **Resolver litigio** al terminar: elija **Resuelto** (con resultado **Se mantiene alquilada** o **La fracción quedó libre**) o **Sin resolución**, indique la fecha de cierre (no anterior al inicio ni al último acontecimiento no anulado, ni futura) y las notas de cierre. Si elige **La fracción quedó libre**, el contrato se termina en el mismo paso.
7. **Exportar PDF** en cualquier momento (abierto o cerrado) para obtener el expediente completo; tras el cierre, el expediente queda solo de lectura.

---

## 8. Rentas y pagos

Páginas: **Pagos → Mantenimiento** (`/recebimentos/manutencao`), **Procesar rentas** (`/monthlyrentprocessing`) y **Panel de pagos** (`/payments/dashboard`).

### 8.1 Registrar un pago

1. Abra **Pagos → Mantenimiento**.
2. Haga clic en **Nuevo** (o equivalente).
3. Seleccione el **inquilino**, el **concepto**, el **importe** y la **fecha**.
4. Guarde.

La rejilla permite buscar, ordenar y exportar a Excel.

### 8.2 Procesamiento mensual de rentas

1. Abra **Pagos → Procesar rentas** (`/monthlyrentprocessing`).
2. Confirme el **mes/año** y los criterios.
3. Revise la vista previa de las rentas que se van a procesar.
4. Confirme el procesamiento.

> ⚠️ El lote se crea con **todas las rentas marcadas como pagadas** (`ValorRecebido` = renta,
> `ValorEmFalta` = 0). Use la pantalla de confirmación para corregir quién no pagó o pagó solo una
> parte: indique el importe recibido (0 para «no pagó», un valor intermedio para pago parcial).

> ⚠️ El procesamiento por lotes crea varios registros a la vez. Revise siempre la lista antes de confirmar.
>
> 💡 El paso a paso de «pagó todo / pagó parte / no pagó / pagó después» está en la **Guía de
> operaciones** (botón con icono de libro, junto a `?`).

> ⚠️ Solo los contratos **activos** y dentro del plazo generan rentas. Los contratos terminados permanecen en el historial y no producen nuevos movimientos.

> ℹ️ Los contratos empiezan el **día 1 del mes**; el mes de inicio entra en el procesamiento de ese
> mes, siempre que el contrato esté activo y la renta de la unidad esté rellenada.

> ℹ️ Si no hay arrendamientos o unidades registradas, el botón **Nuevo** queda desactivado y se muestra el motivo. La página ya no se queda en "Preparando datos".

> ℹ️ Al generar las rentas para el mes/año elegido, la aplicación distingue tres situaciones: **sin contratos activos**, **contratos activos sin rentas elegibles para el período** (por ejemplo, contratos con fecha de fin o salida anterior a ese mes) y **un error al generar los pagos**. Cada situación muestra su propio mensaje; si es un error, revise los registros.

### 8.3 Panel de pagos

El panel (`/payments/dashboard`) resume los pagos por período y permite seguir lo que se ha pagado y lo que está pendiente.

Si no hay pagos registrados, el panel muestra **No hay datos para mostrar** en lugar de tarjetas a cero y rejillas vacías.

El panel muestra también **Importe neto** e **IRS retenido** (impuesto portugués sobre la renta) para el año actual y el anterior. La tasa vigente al procesar cada mes queda guardada en ese procesamiento; los procesamientos anteriores a la migración usan `25 %` como valor de backfill.

### 8.4 Liquidar pagos y pagos parciales

En la rejilla de **Pagos → Mantenimiento**, cada pago tiene dos acciones:

- **Liquidar** (✓) — liquida de una sola vez el **importe total pendiente**. Solo está disponible
  para rentas **atrasadas** o **pagadas parcialmente**; una renta ya pagada no tiene nada que
  liquidar.
- **Editar** (✏️) — permite registrar un **importe pagado parcial**. "Pendiente" pasa a mostrar lo que queda y el registro queda como **pagado parcialmente**. Para "pagar como se pueda", edite el pago e indique el **total pagado hasta la fecha** (suma de las cuotas); al alcanzar el importe previsto, el registro queda **Pagado**.

En una **renta**, el **icono de la papelera** no borra el historial: abre **«Marcar renta como no
pagada»**. La fila se mantiene, con `ValorRecebido = 0` y `ValorEmFalta` igual al importe previsto,
y la deuda se registra en la cuenta corriente del inquilino. Úselo cuando el inquilino no pagó; use
**Liquidar** cuando reciba después el importe que falta.

> 💡 La **Guía de operaciones** (icono de libro en la barra superior) describe los cuatro escenarios
> del mes de rentas y las limitaciones del procesamiento.

---

## 9. Gastos

Páginas: **Gastos → Mantenimiento** (`/despesas/manutencao`), **Tipos de gasto** (`/despesas/tipodespesas`) y **Panel de gastos** (`/expenses/dashboard`).

### 9.1 Registrar un gasto

1. Abra **Gastos → Mantenimiento**.
2. Haga clic en **Nuevo**.
3. Rellene la **descripción**, el **importe**, la **fecha** y el **tipo de gasto**.
4. Guarde.

### 9.2 Tipos de gasto

En **Tipos de gasto** puede crear, editar y organizar las categorías usadas al registrar gastos.

### 9.3 Gráficos

El panel muestra gráficos de gastos por tipo y a lo largo del tiempo (líneas y sectores). Pase el cursor sobre un punto para ver el valor exacto.

> ℹ️ El cálculo del IRS usa la **tasa del IRS (%)** definida en Ajustes (25 % por defecto). Las bases antiguas que guardaban la tasa como fracción (`0,25`) se convierten automáticamente a `25`.

---

## 10. Contactos, propietario y documentos

### 10.1 Contactos

Página: `/contactos`. Guarda contactos útiles (administradores, comunidades, proveedores, etc.).

### 10.2 Propietario

Página: **Propietario** (`/ProprietarioPage`; la ruta antigua `/Proprietario` redirige allí). Reúne los datos del **arrendador único** — el usuario real de la aplicación y propietario de los inmuebles.

- **Remitente y otorgante:** con estos datos la aplicación rellena el bloque del remitente de todas las cartas (`NomeSenhorio`, `MoradaSenhorio`, `CodigoPostalSenhorio`) y el primer otorgante de los contratos. Configúrelos antes de crear inmuebles, unidades e inquilinos; sin **nombre**, **dirección** y **código postal** no es posible crear arrendamientos.
- **Campos obligatorios:** **Nombre** (5 a 60 caracteres), **Dirección** (hasta 60), **Código postal** (texto libre; puede incluir la localidad, p. ej. `2870-348 Montijo`; el formato no se valida), **Naturalidad** (hasta 50), **Fecha de nacimiento** (anterior a hoy), **Estado Civil**, **Documentación** (hasta 75), **Caducidad** y **NIF** (9 dígitos válidos). **Contactos** (hasta 20), **email** (hasta 128) e **IBAN** son opcionales; si rellena el IBAN, se valida (formato y dígito de control). El código postal se usa en las cartas y contratos tal como se escriba (incluida la localidad); el riesgo del formato lo asume el usuario.
- **Guardar:** el botón **Guardar** valida los campos y muestra los errores en una ventana propia; si algo falta o no es válido, no se guarda nada. Si son válidos, se pide confirmar el resumen de los datos a crear/modificar; solo guarda tras **Sí** y, si tiene éxito, vuelve a **Ajustes** (`/admin/appsettings`).
- **Un solo registro:** la aplicación asume el primer registro de `Proprietarios`; nunca cree un segundo. Si existen duplicados en la base de datos, no los elimine sin confirmar antes.

### 10.3 Documentos

Página: **Documentos** (`/documentos`). Es la **biblioteca de referencia del propietario**: un único lugar para guardar y consultar portarias, reglas de actualización de rentas, cambios de IRS/IMI, modelos de cartas y registros de inmuebles — la versión antigua, su evolución y la actual — sin buscar en cada ficha de inmueble o inquilino. Para documentos concretos de un inquilino, use su ficha.

- **Crear:** **Nuevo** → elija la **Categoría** (Inmuebles, Unidades, Inquilinos, Contratos, Pagos, Otros) y el **Tipo** correspondiente (por ejemplo, *Normas y regulaciones*, *Registros de inmuebles*, modelos y cartas) → rellene **Título** y **Sinopsis** → cargue un PDF o pegue la URL de la página en el campo **URL**. La categoría resulta del tipo elegido.
- **Consultar:** al pulsar el icono de PDF, un **enlace externo** (`http://` o `https://`) abre la página en una pestaña nueva; un **PDF cargado** se muestra en el visor de la aplicación. Así, el enlace copiado o el archivo guardado están siempre a mano.
- **Organizar:** la rejilla permite filtrar, agrupar, ordenar y buscar; la exportación genera un PDF con la lista.
- **Evolución:** para seguir los cambios (por ejemplo, una norma de 2024 y otra de 2027), cree una entrada por versión y identifíquela en el título/sinopsis y por la fecha. La aplicación no tiene un campo "vigente": las versiones antiguas y la actual conviven en la lista.

Ejemplo: encontró una página sobre la nueva ley de alquiler de 2027 — copie la URL, cree una entrada en **Otros → Normas y regulaciones**, pegue el enlace y escriba en la sinopsis por qué es relevante. A partir de ahí, el icono de PDF abre la página directamente.

### 10.4 Informes y exportación contable

El menú **Informes** reúne cuatro pantallas y el bloque **Resumen de la cartera** en Inicio. Sirven para seguir la cartera, cerrar el mes con el contable sin reintroducir datos y guardar la evolución del valor de las fracciones; no crean apuntes ni sustituyen a la contabilidad. La guía detallada está en `docs/RELATORIOS.md`.

- **Exportación para contabilidad** (`/relatorios/exportacao-contabilidade`)
  - **Objetivo y situaciones:** entregar mensualmente al contable rentas/cobros y gastos ya mapeados a cuentas de destino; cuadrar totales antes de exportar; guardar historial de lotes. Los gastos son globales (sin centro de coste por fracción) y la aplicación no emite facturación certificada, e-fatura/SAF-T ni sustituye a la contabilidad.
  - **Cómo usar:** elija o cree un perfil y rellene los campos obligatorios (nombre, formato CSV/XLSX, separador, decimal, codificación, formato de fecha); en el **mapeo contable** asocie rentas, tipos de cobro y categorías/tipos de gasto a una cuenta de destino (el tipo de gasto tiene prioridad sobre la categoría) y **guarde el perfil**. Defina el período e incluya rentas y/o gastos; **Previsualizar** valida orígenes sin mapeo, muestra totales del archivo frente a la aplicación, el cierre y las primeras filas; solo entonces **Exportar CSV/XLSX**. Cambiar el perfil o el período limpia la vista previa y obliga a previsualizar de nuevo; reexportar el mismo perfil/período pide confirmación. El historial registra cada lote.
  - **Archivos:** CSV de detalle con separador/decimal/codificación/formato de fecha del perfil (BOM por omisión; elija `utf-8` sin BOM); XLSX con hojas **Movimentos** y **Resumo**. Solo se exportan movimientos con importe distinto de cero; los textos que empiezan por `=`, `+`, `-` o `@` se neutralizan en CSV.
- **Rent roll** (`/relatorios/rent-roll`): **Objetivo:** listar los contratos activos para revisar condiciones, renovaciones, traspasos o conferir con el contable. **Cómo usar:** consulte la rejilla (fracción, ubicación, inquilino, NIF, contacto, renta, fianza, fechas, estado del pago, último aumento) y exporte CSV, Excel o PDF; arriba se muestra el nº de contratos y la renta mensual total.
- **Mapa anual** (`/relatorios/mapa-anual`): **Objetivo:** visión anual mes a mes para el cierre del año y la conferencia con el contable. **Cómo usar:** elija el año; consulte rendimientos por fracción, gastos por categoría y totales por mes; exporte CSV (todo en un archivo) o Excel/PDF por rejilla. Incluye todas las fracciones con cobros en el año (también inactivas/fuera del patrimonio) y gastos globales; no es un resultado por fracción.
- **Valoraciones** (`/relatorios/avaliacoes`): **Objetivo:** historial de valores por fracción para seguir la valoración y actualizar el valor actual usado en IMI/VPT y seguros. **Cómo usar:** filtre por fracción (todas se muestran con `(Inactiva)`/`(Fuera del patrimonio)`), use **Nueva valoración** (solo fracciones activas en el patrimonio) o editar/eliminar en la columna **Acciones**; exporte CSV, Excel o PDF. Fecha y valor (> 0) son obligatorios; valorador y notas son opcionales. Una valoración más reciente actualiza el valor actual de la fracción; editar/eliminar la que definía el valor aplica la anterior, si existe.

En **Inicio**, el bloque **Resumen de la cartera** da una lectura rápida de la cartera en el año seleccionado: ocupación (fracciones activas y en el patrimonio con contrato activo), antigüedad de la deuda (0–30, 31–60, 61–90 y más de 90 días), mayores deudas por inquilino, próximos vencimientos (10 días), contratos a finalizar (90 días) y flujo mensual cobrado frente a gastos.

---

## 11. Mensajes, notificaciones y agenda

### 11.1 Notificaciones

La **campana** de la barra superior abre el centro de notificaciones. También puede abrir la página completa en `/notifications`.

- Las notificaciones incluyen avisos operativos (citas, rentas, cartas, contratos).
- Cada aviso puede incluir una **acción sugerida** — por ejemplo, abrir la ficha del inquilino, registrar un pago o generar la carta correspondiente. La sugerencia es una indicación del próximo paso, no una explicación completa.
- Los avisos incluyen: rentas atrasadas, falta de carta de aviso, rentas próximas a vencer, actualización de renta próxima (aniversario del contrato), carta de revocación sin respuesta, contrato marcado como emitido sin documento generado y contrato finalizado con rentas pendientes. Los mensajes de los avisos se muestran en el idioma de la interfaz.
- Los mensajes sin leer aparecen destacados.
- Cada aviso funciona como una tarea: use **Marcar como hecho** para concluirlo y **Reabrir** para devolverlo a pendiente. Abrir el aviso solo navega a la página sugerida; no lo concluye.
- **Marcar como hecho no resuelve el problema**: solo archiva el aviso. Corregir la deuda o emitir la carta **no cierra el aviso automáticamente**; después de resolverlo, haga clic en **Marcar como hecho**. Si lo concluyó por error, use **Reabrir**.
- La aplicación es de **usuario único** (el arrendador): existe una sola bandeja de notificaciones.
- La alerta **carta de revocación sin respuesta** se cierra al registrar la respuesta del inquilino: en la edición del contrato, el botón **Registrar respuesta del inquilino** guarda la fecha de respuesta.
- La pestaña **Todas** muestra pendientes y hechos; la pestaña **Pendientes** muestra solo los pendientes. El contador de la campana cuenta los pendientes.
- El pie del panel tiene **Marcar todas como hechas** (pide confirmación); el icono del encabezado abre la lista completa en `/notifications`, que tiene un botón para cerrarla.
- Los avisos pendientes se generan automáticamente al arrancar la API, incluso en una base nueva; abrir la campana no los duplica.

> 💡 La tabla «aviso → cuándo aparece → qué hacer → cómo se cierra» está en la **Guía de
> operaciones** (icono de libro en la barra superior).

### 11.2 Mensajes

Página: **Mensajes** (`/messages-modern`; la versión anterior está en `/messages`). Permite enviar y consultar mensajes.

### 11.3 Agenda

Página: **Agenda** (`/scheduler`). Permite registrar citas y consultarlas en un calendario, con búsqueda de eventos (`/scheduler/search-events`).

Además de las citas que cree, la agenda recibe automáticamente **recordatorios `[PMFL]`** (eventos con hora, a partir de las 09:00), calculados a partir de los plazos definidos en **Admin → Definiciones → General → Plazos y valores**:

- envío de la carta de actualización de renta (aniversario del contrato menos el plazo de envío);
- fecha efectiva de la actualización de renta;
- revisión del término del contrato (fecha-fin menos el plazo de envío de la comunicación);
- plazos de respuesta de cartas efectivamente enviadas (revocación y atraso), con un nuevo aviso cuando la respuesta no llega;
- renta próxima a vencer en los próximos 10 días.

Los recordatorios se crean al arrancar la API y al abrir la campana/notificaciones; no se duplican y no se eliminan automáticamente (puede eliminarlos en la agenda como cualquier evento).

---

## 12. Plantillas de cartas

Página: **Plantillas de cartas** (`/LetterTemplates`).

### 12.1 Qué son las plantillas

Son archivos `.dotx` usados para generar automáticamente cartas y contratos (avisos de retraso, actualizaciones de renta, revocaciones, contratos de arrendamiento, etc.).

### 12.2 Editar una plantilla

1. Abra **Plantillas de cartas**.
2. Seleccione la plantilla en la lista.
3. Edite el documento en el editor de texto.
4. Para ver el resultado con valores de ejemplo, use **Vista previa**.
5. **Guarde** solo cuando esté satisfecho.

### 12.3 Campos de combinación

Las plantillas contienen **campos de combinación** (por ejemplo `«NomeInquilino»`) que se rellenan con los datos del contrato o del inquilino al generar la carta. El bloque del remitente usa `«NomeSenhorio»`, `«MoradaSenhorio»` y `«CodigoPostalSenhorio»`, rellenados a partir de la ficha del **Propietario**. No elimine estos campos sin necesidad.

> ⚠️ Eliminar una plantilla es permanente. Confirme siempre antes de borrar.

---

## 13. Calculadoras y mapas

### 13.1 Calculadoras

El menú **Calculadoras** incluye:

- **Impuesto municipal sobre inmuebles (IMI)** (`/CalculadoraIMI`) — cálculo del impuesto municipal portugués sobre inmuebles.
- **Valor patrimonial tributario (VPT)** (`/CalculadoraVPT`) — calculadora del valor patrimonial tributario (VPT).
  El VPT es el valor patrimonial tributario usado como base del IMI. No es el valor catastral español; suele ser inferior al valor de mercado y la calculadora solo produce una estimación. El valor oficial figura en la Caderneta Predial (documento fiscal portugués).
  La fórmula es `Vt = Vc × A × Ca × Cl × Cq × Cv`; los campos `A` y `Cv` se rellenan automáticamente a partir de la unidad y del inmueble.
- **Gestión de coeficientes del impuesto municipal (IMI)** (`/ManutencaoCoeficientesIMI`).

> ℹ️ Las calculadoras del impuesto municipal (IMI) y VPT necesitan inmuebles y unidades registradas. Sin datos, los selector quedan desactivados, se muestra un aviso y el botón **Calcular** queda desactivado. En IMI, confirme el VPT y el coeficiente; en VPT, confirme los datos de la unidad y los coeficientes.

### 13.2 Mapas

Las páginas `/maps` y `/gmap` muestran la ubicación de los inmuebles en un mapa.

---

## 14. Administración

### 14.1 Ajustes

Página: **Ajustes** (`/admin/appsettings`). Permite configurar parámetros generales como el idioma predeterminado y el ajuste automático de rentas.

Incluye también la **tasa del IRS (%)** (un porcentaje; 25 por defecto), usada para el importe neto de las rentas procesadas y en los paneles. Cambiar el idioma predeterminado aquí solo cambia la interfaz; las cartas/contratos emitidos siguen en portugués.

El **Perfil de mercado** (PT/ES/FR/EN) define el mercado de la aplicación: fuera de `PT`, las calculadoras **IMI/VPT** — específicas de Portugal — se ocultan del menú.

### 14.2 Copias de seguridad

- **Base de datos** (`/BackupDatabase`) — crea una copia de la base de datos.
- **Archivos / cargas** (`/backupuploads/1`) — crea copias de las carpetas de archivos cargados.

> 💡 Haga copias de seguridad con regularidad y guárdelas en un lugar distinto del servidor.

### 14.3 Registros

- **Registros de la aplicación** (`/admin/viewapplogs`) — errores, avisos y eventos.
- **Información de inicios de sesión** (`/admin/logininfo`) — registros de acceso a la aplicación.

### 14.4 Tablas y paneles

- **Panel de administración** (`/admin/adminpanel`) y **configuración de tablas** (`/admin/configapptables`).
- **Panel de resumen** (`/summarydashboard`).

---

## 15. Resolución de problemas

| Síntoma | Causa probable | Qué hacer |
|---|---|---|
| «Acceso denegado a la ruta…» al cargar archivos | La carpeta de carga del servidor no tiene permisos de escritura | Pida al administrador que corrija los permisos en IIS |
| Al guardar el Propietario aparece una ventana de validación | Faltan campos obligatorios (nombre, dirección, código postal, naturalidad, NIF, identificación, caducidad, estado civil) o hay valores no válidos (NIF, IBAN, email) | Corrija los campos indicados en la ventana y vuelva a guardar |
| La rejilla no carga | API no disponible o error de conexión con la base de datos | Revise los registros (`/admin/viewapplogs`) e inténtelo de nuevo |
| El manual no se abre | Falta el archivo `docs/Help*.md` en el servidor | Compruebe que la carpeta `docs` se publicó con la aplicación |
| Los datos «desaparecieron» | Filtro activo en la rejilla o usuario diferente | Limpie los filtros y confirme con qué cuenta inició sesión |
| Los botones no responden | La página se cargó antes de que la conexión Blazor estuviera lista | Espere un segundo e inténtelo de nuevo; recargue si persiste |

---

## 16. Preguntas frecuentes

**¿Necesito saber programar para usar la aplicación?**
No. Todo se hace mediante formularios y rejillas.

**¿Puedo usar la aplicación en otro idioma?**
Sí. Portugués, inglés, español y francés. Elija el idioma en el selector de la barra superior.

**¿Se borran mis datos al cambiar de idioma?**
No. Solo cambia la interfaz.

**¿Qué ocurre si elimino un inquilino con contratos?**
Los inquilinos no se eliminan: se **archivan**. El botón de archivo marca `Ativo=0` y conserva el
historial. No es posible archivar un inquilino con un contrato activo; termine primero el contrato.

**¿Cómo sé si una renta está pagada?**
Abra **Pagos → Mantenimiento** y consulte **Importe recibido**, **Pendiente** y **Estado** (filtre
por inquilino si es necesario). El **panel de pagos** ofrece la visión agregada. La página antigua
de saldo corriente no es fiable en esta versión.

**¿Qué hago si el inquilino no pagó o pagó solo una parte?**
Indique el importe recibido en la confirmación del lote (0 para «no pagó») o edite la fila en
**Pagos → Mantenimiento**. El paso a paso está en la **Guía de operaciones** (icono de libro).

**¿El manual se actualiza sin reiniciar la aplicación?**
Sí. El archivo se lee del disco cada vez que abre el diálogo.

---

## Apéndice A — Rutas principales

| Área | Ruta |
|---|---|
| Inicio | `/` |
| Inmuebles | `/imoveis`, `/properties` |
| Unidades | `/fracoes/viewunits`, `/fracoes/imagesmanager` |
| Inquilinos | `/inquilinos`, `/Inquilinos/Detalhe` |
| Arrendamientos | `/arrendamentos`, `/updaterentsletter`, `/updatecoefficients` |
| Litigios | `/litigios` |
| Rentas | `/monthlyrentprocessing` |
| Pagos | `/recebimentos/manutencao`, `/payments/dashboard` |
| Gastos | `/despesas/manutencao`, `/despesas/tipodespesas`, `/expenses/dashboard` |
| Contactos | `/contactos` |
| Propietario | `/ProprietarioPage` (la ruta antigua `/Proprietario` redirige) |
| Documentos | `/documentos` |
| Mensajes | `/messages-modern`, `/messages` |
| Notificaciones | `/notifications` |
| Agenda | `/scheduler` |
| Plantillas de cartas | `/LetterTemplates` |
| Calculadoras | `/CalculadoraIMI`, `/CalculadoraVPT`, `/ManutencaoCoeficientesIMI` |
| Mapas | `/maps`, `/gmap` |
| Ajustes | `/admin/appsettings` |
| Copias de seguridad | `/BackupDatabase`, `/backupuploads/1` |
| Registros | `/admin/viewapplogs`, `/admin/logininfo` |
