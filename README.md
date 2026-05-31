# 🎮 GameStoreApp

GameStoreApp es una aplicación de consola desarrollada en .NET 8 con C#, usando Entity Framework Core y SQLite.  
Permite gestionar videojuegos con operaciones CRUD completas.

---

## 🚀 Tecnologías utilizadas

- .NET 8
- C#
- Entity Framework Core
- SQLite
- Consola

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
- Data → DbContext (SQLite)  
- Services → Lógica del CRUD  
- Program → Menú de consola  

---

## 🗄️ Base de datos

SQLite local con la tabla:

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
![menu](01_menu_principal.png)

### ➕ Añadir videojuego
![create](02_crear_juego.png)<img width="412" height="337" alt="03_mostrar_juegos png" src="https://github.com/user-attachments/assets/d95fe14a-343c-40e1-be22-f6c9df4f4c9a" />
<img width="475" height="517" alt="02_create_game png" src="https://github.com/user-attachments/assets/1215876a-0409-43cd-9300-9171d431016d" />
<img width="421" height="306" alt="01_home_menu png" src="https://github.com/user-attachments/assets/fbfa0495-09bb-4994-ae97-51b08a582f7d" />


### 📄 Listado de videojuegos
![list](03_listado_juegos.png)

---

## ⚠️ Problemas comunes

❌ Error "no such table: VideoGames"  
👉 Solución:
```bash
dotnet ef database update
```

---

## 🎯 Objetivo

Practicar:
- CRUD en C#
- Entity Framework Core
- SQLite
- Aplicaciones de consola

---

## 👨‍💻 Autor

Proyecto de aprendizaje en .NET
