# HANTAM LETUP — Classic Arcade Fighting Game (Unity + GGPO Rollback)

Game fighting 2D deterministik berbasis **Unity 6 (`6000.7.0f1`)** dengan **UnityGGPO** rollback netcode.

## Fitur Utama
- **Classic Main Menu (`MainMenuScene.unity`):** Latar sekolah SMA senja, bendera Merah Putih berkibar real-time, bara api & efek cahaya, serta logo **HANTAM LETUP** 2D-tampak-3D yang interaktif (bisa di-hover, klik, dan drag/goyang-goyang).
- **Character & Mode Select (`FightScene.unity`):** 4 karakter unik (**RYUJIN**, **KAZE**, **TITAN**, **VOLT**), 4 mode (**1P vs CPU**, **Local 2P**, **Rollback SyncTest**, **GGPO Online P2P**).
- **Simulasi Deterministik 60 FPS:** Fixed-point integer physics, motion input buffer 16-frame (`↓↘→` Fireball, `→↓↘` Invincible Uppercut, `↓↘→↓↘→` Super Art), combo cancel chain (`Light → Heavy → Special → Super`), Heavy Attack hard knockdown (`Ground Impact → Knocked Down → Getting Up → Idle`), dan animasi **Knockout**.
- **Rollback Netcode (`unityggpo.plugin`):** Terintegrasi langsung dengan `UnityGGPO.GGPO.Session` dan diverifikasi 0 desync via Rollback SyncTest.

## Kontrol
- **Player 1:** `W A S D` (gerak/lompat/jongkok), `J` (Light), `K` (Heavy), `L` (Fireball), `W + L` / `→↓↘` (Uppercut), `K + L` / `↓↘→↓↘→` (Super Art saat meter 100%).
- **Player 2 (Local 2P):** `Arrow Keys`, `U / I / O` (atau `Numpad 1 / 2 / 3`).
- **Block:** Tahan arah mundur menjauhi lawan.
