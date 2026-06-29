# 🧟 Zombie Controller Prototype

Este es un proyecto básico desarrollado en Unity donde se implementa el control de un personaje tipo zombie utilizando `CharacterController` y animaciones importadas desde Mixamo.

## 🎮 Descripción

El jugador controla un zombie en 3D con movimiento simple basado en teclado, junto con un sistema básico de animaciones (Idle y Walk).

Este proyecto fue creado como práctica para aprender:
- Movimiento con `CharacterController`
- Integración de modelos de Mixamo
- Sistema de animaciones en Unity
- Manejo de input con teclado

## 🕹️ Controles

- ➡️ Flecha derecha: avanzar
- ⬅️ Flecha izquierda: retroceder
- ⬆️ / ⬇️: sin acción (configuración personalizada)

## 🧩 Características

- Modelo 3D de zombie (Mixamo)
- Animaciones Idle y Walk
- Movimiento con `CharacterController`
- Sistema básico de gravedad
- Transición de animaciones con parámetro `estaCaminando`

## 🛠️ Tecnologías

- Unity
- C#
- Mixamo (modelos y animaciones)

## 📁 Estructura básica

Assets/
├── Scripts/
│ └── PlayerController.cs
├── Animations/
├── Models/
└── Scenes/

## 🚀 Cómo ejecutar

1. Abrir el proyecto en Unity (versión recomendada: 2021+ o superior)
2. Abrir la escena principal
3. Presionar Play ▶️
4. Usar las flechas del teclado para controlar el zombie

## 📌 Notas

- El sistema de input usa `Input.GetAxisRaw` / `Input.GetKey`
- Asegúrate de que el Animator tenga correctamente configurado el parámetro `estaCaminando`
- Root Motion debe estar desactivado

---

👨‍💻 Proyecto creado como práctica de aprendizaje en Unity.
