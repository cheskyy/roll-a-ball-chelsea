# Roll-a-Ball · Lintasan Orbit

Proyek Unity oleh Chelsea berdasarkan [tutorial Unity Learn Roll-a-Ball](https://learn.unity.com/course/roll-a-ball). Kumpulkan 12 kristal di arena sebelum drone menyentuh bola.

## Cara bermain

| Kontrol | Aksi |
| --- | --- |
| WASD, tombol panah, atau stik kiri | Gerakkan bola |
| R atau tombol Menu pada gamepad | Ulangi permainan |

**Pad Akselerasi** adalah modifikasi permainan. Saat bola melintasi salah satu pad hijau, pad mendorong bola searah panah dan menaikkan batas kecepatannya selama 1,25 detik. Pad bisa dipakai kembali 2 detik setelah aktivasi terakhir. Statusnya terlihat di kanan bawah layar.

## Membuka proyek

1. Klon repositori ini atau unduh ZIP dari menu **Code**.
2. Buka folder yang berisi `Assets`, `Packages`, dan `ProjectSettings` melalui Unity Hub dengan Unity **6000.6.0f1**.
3. Setelah paket selesai diimpor, buka `Assets/Scenes/Lintasan Orbit.unity` dan tekan **Play**.

Scene mencakup kontrol Rigidbody dan Input System, kamera pengikut, prefab kristal dan peti, penghitungan skor dengan TextMeshPro, serta drone dengan NavMesh yang sudah di-bake.

## Tangkapan layar

- [Arena saat permainan dimulai](Screenshots/01-arena.png)
- [Pad Akselerasi aktif saat dimainkan](Screenshots/02-pad-akselerasi.png)
