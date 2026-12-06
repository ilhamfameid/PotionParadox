# Mini Game Design Document: Potion Paradox

## 1. Executive Summary

- **Genre:** Cooperative Cooking/Management + Time-Loop.
- **Target Audiens:** Pemain PC yang menyukai game cooperative, cooking/management, time-loop, puzzle, dan manajemen waktu.
- **High Concept:** Pemain adalah peracik potion yang terjebak dalam siklus waktu berulang dan harus menyelesaikan pesanan sebelum waktu habis, sambil menggunakan pengetahuan dari setiap loop untuk bekerja semakin efisien.
- **Unique Selling Point (USP):** Pemain dapat memanipulasi dan mengulang siklus waktu untuk memperbaiki kesalahan dalam proses pembuatan potion, sehingga setiap kegagalan menjadi informasi yang dapat digunakan untuk menyusun strategi pada loop berikutnya.

## 2. Gameplay & Mechanics

- **Core Loop:** Jalankan proses peracikan → Amati kesalahan dan pola waktu → Ulangi siklus waktu → Terapkan strategi yang lebih efisien → Selesaikan lebih banyak pesanan.
- **Player Verbs Utama:** Gather, Process, Brew, Observe, Rewind, Optimize.
- **Rincian Mekanik:**

  **1. Peracikan Potion**
  - **Player Verbs:** Gather, Process, Brew.
  - **Core Loop:** Ambil bahan → Olah bahan sesuai resep → Masukkan bahan ke cauldron → Dapatkan potion → Selesaikan pesanan.
  - **Aturan Sistem:** Setiap resep membutuhkan urutan dan jumlah bahan tertentu, sedangkan kesalahan dalam proses peracikan dapat mengurangi kualitas potion dan waktu yang tersedia untuk menyelesaikan pesanan.

  **2. Manipulasi Siklus Waktu**
  - **Player Verbs:** Observe, Rewind, Optimize.
  - **Core Loop:** Jalankan proses peracikan → Amati kesalahan dan pola waktu → Ulangi siklus waktu → Terapkan strategi yang lebih efisien → Selesaikan lebih banyak pesanan.
  - **Aturan Sistem:** Pemain dapat mengulang siklus waktu ketika melakukan kesalahan atau ingin mengoptimalkan proses, tetapi jumlah pengulangan dalam satu sesi terbatas sehingga pemain harus menentukan waktu yang tepat untuk melakukan reset.

- **Win / Lose Condition:**
  - **Win Condition:** Pemain menang dengan menyelesaikan seluruh pesanan yang ditentukan sebelum batas akhir siklus waktu.
  - **Lose Condition:** Pemain kalah apabila gagal memenuhi pesanan atau kehabisan kesempatan melakukan rewind sebelum tujuan tercapai.

## 3. World & Entities

- **Latar Belakang Cerita:** Para peracik potion bekerja di sebuah laboratorium sihir yang mengalami kecelakaan akibat eksperimen manipulasi waktu. Akibat kecelakaan tersebut, laboratorium terjebak dalam siklus waktu yang terus berulang. Pemain harus menjalankan kembali proses pembuatan potion pada setiap siklus, mempelajari kesalahan sebelumnya, dan mencari cara untuk menstabilkan waktu dengan menyelesaikan seluruh pesanan.

- **Profil Entitas & Karakter:**

  **Derick**
  - **Peran:** NPC Pendamping.
  - **Stat Utama:** Kecepatan Mengolah Bahan (Tinggi), Efisiensi Waktu (Tinggi).
  - **Kemampuan Khusus:** Membantu pemain mengolah bahan secara otomatis dan memberikan tambahan waktu singkat ketika siklus waktu hampir berakhir.

  **Chronomancer Cauldron**
  - **Peran:** Musuh Utama / Boss Area.
  - **Stat Utama:** Stabilitas Waktu (Sangat Tinggi), Gangguan Potion (Tinggi).
  - **Kemampuan Khusus:** Mengacaukan urutan siklus waktu sehingga beberapa bahan dapat kembali ke kondisi sebelumnya dan menyebabkan proses pembuatan potion harus diulang.

## 4. Technical Scope & Engine Recommendation

- **Platform Utama:** PC.
- **Rekomendasi Game Engine (Godot 4 / Unity):** **Unity**, karena sesuai untuk pengembangan game PC cooperative dengan banyak objek interaktif, sistem manajemen waktu, dan mekanik gameplay yang kompleks. Unity juga menyediakan ekosistem pengembangan yang luas untuk mendukung proses produksi game.

---

**Catatan pengembangan prototipe:** Dokumen ini merupakan Mini GDD konseptual. Untuk prototipe awal di Unity, fitur dapat disederhanakan menjadi satu pemain dalam satu ruangan dengan sistem pengambilan bahan, peracikan potion, pengiriman pesanan, timer, dan rewind terbatas. Multiplayer dan fitur lanjutan dapat dikembangkan kemudian.
