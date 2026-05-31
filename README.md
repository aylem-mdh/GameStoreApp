# 🎮 GameStoreApp

GameStoreApp es una aplicación de consola desarrollada en .NET 8 con C#, usando Entity Framework Core y SQLite.  
Permite gestionar videojuegos mediante operaciones CRUD completas.

---

## 🚀 Tecnologías utilizadas

- .NET 8
- C#
- Entity Framework Core
- SQLite
- Aplicación de consola

---

## 📌 Funcionalidades

➕ Añadir videojuegos (CREATE)  
📄 Mostrar videojuegos (READ)  
✏️ Actualizar videojuegos (UPDATE)  
❌ Eliminar videojuegos (DELETE)  
🔎 Buscar videojuegos por género  

---

## 🧠 Estructura del proyecto

- Models → VideoGame  
- Data → AppDbContext (SQLite)  
- Services → GameService (lógica CRUD)  
- Program → Menú de consola  

---

## 🗄️ Base de datos

SQLite con la tabla:

- Id  
- Title  
- Genre  
- Price  
- Stock  

---

## ▶️ Cómo ejecutar

```bash
dotnet restore
dotnet ef database update
dotnet run
```

---

## 📸 Capturas del proyecto

### 🟢 Menú principal
![Menú principal](https://github.com/user-attachments/assets/0cef0922-35dd-4fcf-b6ea-86045a4e5d35)

### ➕ Añadir videojuego
![Crear juego](https://github.com/user-attachments/assets/703e90bd-a14b-46b3-b5a2-1408da46aa93)

### 📄 Listado de videojuegos
![Listado](https://github.com/user-attachments/assets/8715b1ab-fd81-40dc-9fc5-8c3e895f977c)

---

## ⚠️ Problemas comunes

❌ Error: "no such table: VideoGames"  
👉 Solución:
```bash
dotnet ef database update
```

---

## 🎯 Objetivo del proyecto

Practicar:
- CRUD en C#
- Entity Framework Core
- SQLite
- Aplicaciones de consola

---

## 👨‍💻 Autor

Proyecto de aprendizaje en .NET<img width="412" height="337" alt="03_mostrar_juegos png" src="https://github.com/user-attachments/assets/8715b1ab-fd81-40dc-9fc5-8c3e895f977c" />
<img width="475" height="517" alt="02_create_game png" src="https://github.com/user-attachments/assets/703e90bd-a14b-46b3-b5a2-1408da46aa93" />
<img width="421" height="306" alt="01_home_menu png" src="https://github.com/user-attachments/assets/0cef0922-35dd-4fcf-b6ea-86045a4e5d35" />

