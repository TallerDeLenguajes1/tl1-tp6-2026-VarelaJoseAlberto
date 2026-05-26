### 1. ¿`String` es un tipo por valor o un tipo por referencia?
El tipo `string` (o `System.String`) es un **tipo por referencia**. 

Sin embargo, tiene un comportamiento especial que lo hace actuar de forma similar a un tipo por valor debido a dos características clave:
* **Inmutabilidad:** Una vez que se crea un objeto `string`, no se puede modificar. Cualquier operación que parece cambiar la cadena (como concatenar o reemplazar) en realidad crea un nuevo objeto `string` en la memoria *heap*.
* **Sobrecarga de operadores:** Los operadores de igualdad (`==` y `!=`) están sobrecargados para comparar el **contenido** de las cadenas (sus valores) y no sus referencias en memoria.

---

### 2. ¿Qué secuencias de escape tiene el tipo `string`?
Las secuencias de escape se utilizan para introducir caracteres especiales que de otro modo serían difíciles de incluir en una cadena. Comienzan con una barra diagonal inversa (`\`). Las principales son:

| Secuencia de escape | Caracter que representa |
| :--- | :--- |
| `\'` | Comilla simple |
| `\"` | Comilla doble |
| `\\` | Barra diagonal inversa (Backslash) |
| `\0` | Carácter nulo |
| `\n` | Nueva línea (Salto de línea) |
| `\r` | Retorno de carro |
| `\t` | Tabulación horizontal |
| `\uXXXX` | Carácter Unicode usando formato hexadecimal (ej. `\u00C6`) |

---

### 3. ¿Qué sucede cuando se utiliza el carácter `@` y `$` antes de una cadena de texto?

Estos símbolos son prefijos que cambian la forma en que el compilador interpreta la cadena:

#### El carácter `@` (Cadenas textuales o *Verbatim Strings*)
Hace que la cadena se interprete de forma **literal**. Esto significa que:
* **Ignora las secuencias de escape:** Un texto como `"C:\\Users\\Nombre"` se puede escribir simplemente como `@"C:\Users\Nombre"`.
* **Permite multilíneas:** Puedes hacer saltos de línea reales dentro del código y se mantendrán en la cadena.
* *Nota:* Para incluir una comilla doble dentro de una cadena *verbatim*, se deben colocar dos comillas dobles (`""`).

#### El carácter `$` (Interpolación de cadenas)
Permite la **interpolación de cadenas**, lo que facilita la construcción de textos dinámicos. 
* Permite incluir expresiones o variables de C# directamente dentro de la cadena utilizando llaves `{ }`.
* *Ejemplo:* `$"Hola, {nombre}, tienes {edad} años."`