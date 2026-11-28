# ISC-103-Examen-U2-HernandezBryan

- Nombre: Bryan Alexander Hernández Posadas
- Número de cuenta: 20262100025
- Curso: Programación Orientada a Objetos (ISC-103) — Sección 1800
- Proyecto: "CalculadoraRpn.API" (.NET 10)

----Compilación-----

```
dotnet build
```

Avance del proyecto
- Fase 1
(Modelo de operadores): Implementación de IOperador, OperadorBase y los operadores:
Suma, Resta, Multiplicacion, Division y Potencia 
aplicando herencia, abstracción y polimorfismo.


- Fase 2 (RPN): Implementación de IRpnService y RpnService usando Stack<decimal>
para evaluar expresiones en notación polaca inversa e ir guardando el estado de la pila paso a paso.


- Fase 3 : Creación de las entidades OperacionEntity y PasoEntity, 
configuración de CalculadoraDbContext y OperacionService
con Entity Framework Core y SQLite, más la migración inicial.


- Fase 4 (API REST): Creación de los DTOs, CalculadoraMapper y CalculadoraController 
con los endpoints de evaluación, historial y operadores, junto con Scalar para probar la API.

Estructura de carpetas creadas y que contiene cada una
- Operators: Interfaz IOperador, clase abstracta OperadorBase y operadores aritméticos.
- Service: Lógica de evaluación RPN y servicio para guardar/consultar el historial.
- Entities: Entidades OperacionEntity y PasoEntity.
- DataBase: Contexto CalculadoraDbContext para EF Core.
- Migrations: Migraciones de la base de datos SQLite.
- Dtos: DTOs de entrada, salida y ResponseDto.
- Mappers: CalculadoraMapper para convertir entidades a DTOs.
- Controllers: CalculadoraController con las rutas de la API.

Compilación, migraciones y ejecución
Entrar a la carpeta del proyecto:
```
cd CalculadoraRpn.API
```

Compilar:
```
dotnet build
```

Crear o actualizar la base de datos SQLite:
```
dotnet ef database update
```

Correr el proyecto:
```
dotnet run
```

Probar en Scalar:
```
http://localhost:5193/scalar
```

Endpoints de la API
- POST /api/calculadora/evaluar -> Evalúa una expresión RPN y la guarda con sus pasos en SQLite.
- GET /api/calculadora/operaciones -> Devuelve el historial de operaciones evaluadas.
- GET /api/calculadora/operaciones/{id} -> Consulta el detalle y los pasos de una operación por su Guid.
- DELETE /api/calculadora/operaciones/{id} -> Elimina una operación del historial por su Guid.
- GET /api/calculadora/operadores -> Lista los operadores registrados en la API.

Ejemplo de petición (POST /api/calculadora/evaluar)
Body:
```json
{
  "expresion": "3 4 + 2 *"
}
```

Respuesta (200 OK):
```json
{
  "status": true,
  "message": "Expresión RPN evaluada correctamente.",
  "data": {
    "id": "40f1b12d-3186-4625-806a-62720f4645e5",
    "expresion": "3 4 + 2 *",
    "resultado": 14,
    "esValida": true,
    "mensajeError": null,
    "fechaCreacion": "2026-11-28T02:56:01.1664686Z",
    "pasos": [
      {
        "orden": 1,
        "token": "3",
        "pilaDespues": "[3]"
      },
      {
        "orden": 2,
        "token": "4",
        "pilaDespues": "[3, 4]"
      },
      {
        "orden": 3,
        "token": "+",
        "pilaDespues": "[7]"
      },
      {
        "orden": 4,
        "token": "2",
        "pilaDespues": "[7, 2]"
      },
      {
        "orden": 5,
        "token": "*",
        "pilaDespues": "[14]"
      }
    ]
  }
}
```