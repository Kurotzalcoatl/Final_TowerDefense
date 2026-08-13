## Ejercicio Práctico de Corrutinas: El Cofre del Tesoro Mágico
**Contexto:**
Vamos a crear una de las mecánicas de cualquier juego de aventuras: 
abrir un cofre y ver cómo expulsa el botín (loot) de forma secuencial. 

Una corrutina es la herramienta perfecta para orquestar esta secuencia de eventos en el tiempo (animación, pausa, aparición de objetos).

### Flujo de Trabajo con Sourcetree
**1 - Actualiza tu Repositorio (Pull):** Antes de empezar, asegúrate de tener la última versión del proyecto.

- En Sourcetree, busca en el panel izquierdo (Branches) tu branch principal (main o develop).
- Haz doble clic sobre él para seleccionarlo.
- Presiona el botón Pull en la barra de herramientas superior. Confirma la acción para traer los cambios más recientes.

**2.- Crea tu Branch de Trabajo:** Trabaja siempre en tu propia rama para este ejercicio.

- Con el branch main todavía seleccionado, presiona el botón Branch en la barra de herramientas.
- En la ventana que aparece, escribe el nombre de tu nueva rama: feature/cofre-tesoro-tuNombre (ej: ``feature/cofre-tesoro-dave-gamez``).
- Asegúrate de que la opción "Create new branch" esté marcada y haz clic en Create Branch. Sourcetree creará la rama y te moverá a ella automáticamente.

**3.- ¡A Programar! (Commit):**

- Realiza el ejercicio. A medida que guardes cambios en tus archivos en Unity, estos aparecerán en Sourcetree en la sección "Unstaged files".
- Cuando quieras guardar un progreso, selecciona los archivos que modificaste y presiona Stage Selected.
- Escribe un mensaje de commit claro en el cuadro de texto de abajo (ej: "Añadida detección de clic en el cofre").
- Presiona el botón Commit.

**4.- Entrega (Push):** Cuando hayas terminado todo el ejercicio y hecho tu último commit:

- Presiona el botón Push en la barra de herramientas.
- Aparecerá una ventana. Asegúrate de que tu nueva rama (``feature/cofre-tesoro-tuNombre``) esté marcada en el panel izquierdo.
- Haz clic en Push para subir tu rama al repositorio remoto y que yo pueda revisar tu solución.

### Setup Inicial (Lo que encontrarás en el proyecto)
Al actualizar tu proyecto, encontrarás una escena llamada ``EjercicioCorrutinas`` con lo siguiente:
- Un objeto 3D simple llamado "**Cofre**" que simula ser un cofre del tesoro.
- Un Prefab llamado "Moneda" en la carpeta ``Prefabs/``. Este será el botín.
- Un script vacío llamado ``CofreDelTesoro.cs`` ya asignado al objeto "**Cofre**".

### Tu Misión: Darle Vida al Cofre
Abre el script ``CofreDelTesoro.cs`` y completa la lógica para que el cofre funcione como se espera.

**Paso 1: Detectar la Interacción del Jugador**

- Utiliza el método ``OnMouseDown()`` para detectar cuándo un jugador hace clic sobre el cofre. Toda la lógica comenzará aquí.

**Paso 2: Evitar que se Abra Múltiples Veces**

- Declara una variable booleana ``private bool yaFueAbierto = false;``.
- Dentro de ``OnMouseDown()``, comprueba si el cofre ya fue abierto. Si es true, no hagas nada y sal del método con return;.


**Paso 3: Iniciar la Secuencia de Apertura**

- Si el cofre no ha sido abierto, dentro de ``OnMouseDown()``, marca ``yaFueAbierto`` como ``true`` inmediatamente para evitar dobles clics.
- Luego, inicia la corrutina que crearemos en el siguiente paso. Llama a ``StartCoroutine(AbrirCofre());``.


**Paso 4: Crear la Corrutina ``AbrirCofre()``**

- Este es el corazón del ejercicio. Crea un método ``IEnumerator AbrirCofre()``.
- Dentro de esta corrutina, realiza la siguiente secuencia de eventos:

**1.- (Opcional) Animación de Apertura:** 
Simula que el cofre se abre. Por ejemplo, si el cofre tiene una tapa como objeto hijo, puedes rotarla lentamente.

**2.- Pausa Dramática:** 

Haz que el juego espere 1 segundo para crear expectación antes de que salga el botín. Usa ``yield return new WaitForSeconds(1.0f);``.

**3.- Expulsar el Botín:**

Crea un bucle for que se repita 5 veces (para 5 monedas).
Dentro del bucle, instancia el prefab "Moneda" en la posición del cofre. (Pista: necesitarás una variable pública public GameObject monedaPrefab; para arrastrar el prefab en el Inspector).
Para que las monedas no aparezcan todas en el mismo sitio, puedes añadirles una pequeña fuerza hacia arriba y a los lados con Rigidbody.AddForce().

Después de instanciar cada moneda, haz que la corrutina espere 0.2 segundos antes de expulsar la siguiente. Esto creará el efecto de que salen una por una.

### Reto Adicional (Para los más Valientes)
Si terminaste rápido, intenta mejorar la mecánica:

**Botín Aleatorio:** En lugar de 5 monedas fijas, haz que la cantidad de botín sea un número aleatorio entre 3 y 8 (``Random.Range``).

Efecto Visual Deslumbrante: Crea un sistema de partículas simple (polvo de estrellas, un destello de luz) y haz que se instancie y se reproduzca justo cuando el cofre se abre.

¡Sonido Satisfactorio! Añade un ``AudioSource`` al cofre y haz que reproduzca un sonido de "apertura" al inicio de la corrutina y un sonido de "caída de moneda" cada vez que se instancia una.