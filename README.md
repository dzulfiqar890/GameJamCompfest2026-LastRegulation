# 🎮 LAST REGULATION

> *"Every Rule Has a Consequence."*

**LAST REGULATION** adalah game **3D Psychological Horror (First-Person)** yang dibuat menggunakan **Unity** untuk **COMPFEST 18** dengan tema **"Order in Disorder"**.

---

## 📖 Sinopsis

Seorang siswa terjebak di sebuah sekolah kosong.  
Tidak ada murid. Tidak ada guru. Tidak ada suara kehidupan.  
Yang ada hanyalah sebuah koridor panjang dan seperangkat aturan yang harus dipatuhi.

Setiap keputusan yang benar membuat waktu terus berjalan. Namun semakin lama, pemain mulai menyadari bahwa aturan yang selama ini diikuti belum tentu merupakan jalan keluar.

> *"Sometimes we survive by following rules. Sometimes we live by letting them go."*

---

## 🎯 Informasi Proyek

| Atribut | Detail |
| :--- | :--- |
| **Genre** | 3D Psychological Horror, First-Person |
| **Durasi** | 15–20 menit |
| **Tema** | Order in Disorder (COMPFEST 18) |
| **Engine** | Unity `2022.3.32f1` |
| **3D Modeling** | Blender |

---

## 🔄 Gameplay Loop

1. **Spawn** di awal koridor
2. **Lihat Jam Analog** (penunjuk progres tanpa HUD: `09.00` → `16.00`)
3. **Baca Rule** yang berlaku pada jam tersebut
4. **Masuk Koridor & Observasi** area koridor serta *Open Classroom*
5. **Ambil Keputusan** (Maju atau Kembali berdasarkan rule & ada/tidaknya anomali)
6. **Masuk Pintu Transisi**
   - **Benar** → Jam bertambah (+1 jam)
   - **Salah** → Reset kembali ke `09.00`

### Aturan Dasar
- **09.00 – 11.00**: Jika menemukan anomali → **KEMBALI**
- **12.00 – 14.00**: Jika menemukan anomali → **MAJU**
- **15.00 – 16.00**: Tidak semua aturan dapat dipercaya.

---

## 🛠️ Cara Menjalankan Proyek

1. Pastikan **Unity Hub** dan **Unity Editor `2022.3.32f1`** sudah terinstal.
2. Clone repository ini:
   ```bash
   git clone <url-repository-anda>
   ```
3. Buka **Unity Hub** → **Add** → pilih folder `Last Regulation`.
4. Buka proyek di Unity `2022.3.32f1` dan tunggu proses import asset selesai.
5. Buka scene utama di folder `Assets/` dan tekan **Play**.

---

## 🎨 Referensi Aset 3D (Sketchfab)

- **Lamp**: [Low Poly Lamp](https://sketchfab.com/3d-models/low-poly-lamp-add1dd3e44fb46d994f88f0f4a34c792)
- **Kursi / Meja**: [Anime School Desk](https://sketchfab.com/3d-models/anime-school-desk-2d80e4463eb345e9829f66d01a1ac707)
- **Jendela**: [Window](https://sketchfab.com/3d-models/window-2811eb28fa7a49b4adb86b948f75ff37)
- **Jam**: [Pendulum Clock](https://sketchfab.com/3d-models/animal-crossing-new-horizons-pendulum-clock-5cbba5a39b3e476f8b9b7939a999d9f3)
- **Pintu**: [Doors Stylish Glass Door](https://sketchfab.com/3d-models/doors-stylish-glass-door-5bb73d638383406d81776695b793b4ef)

---

## 📄 Lisensi

Proyek ini menggunakan lisensi [MIT](LICENSE).
