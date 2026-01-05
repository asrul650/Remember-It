# 📖 KONSEP GAME "REMEMBER IT" - LAPORAN LENGKAP

## 🎮 VISI GAME

**Remember It** adalah game puzzle memori yang mengisahkan perjalanan seorang karakter (Nara) yang mengingat kembali kenangan masa kecilnya melalui berbagai ruangan di rumah masa kecilnya. Setiap chapter menyimpan potongan memori yang akan digabungkan menjadi foto keluarga di akhir cerita.

---

## 🗺️ STRUKTUR GAME

### **Chapter System**
- **Chapter 1**: Level 1 (Kamar) + Level 2 (Meja Belajar)
- **Chapter 2**: Level 3 (Ruang Mainan) + Level 4 (Dapur)

### **Achievement System**
- **Chapter 1 Selesai** (Point ≥ 200) → Dapat **Foto 1**
- **Chapter 2 Selesai** (Point ≥ 200) → Dapat **Foto 2**
- **Ending**: Foto 1 + Foto 2 digabung menjadi **Foto Keluarga**

---

## 🎯 ALUR GAME LENGKAP

### **1. MAIN MENU**

**Tampilan:**
- **Play** → Mulai game dari awal atau lanjutkan progress
- **Select Chapter** → Pilih chapter yang sudah terbuka
- **Settings** → Pengaturan audio, bahasa (Indonesia/English)
- **Exit** → Keluar dari game

**Logika:**
- **Pertama kali main**: Play → Opening Cutscene → Level 1
- **Sudah pernah main**: Play → Lanjut ke level terakhir yang belum selesai
- **Chapter Unlock**: 
  - Chapter 1: Otomatis terbuka
  - Chapter 2: Harus selesai Chapter 1 dengan total point ≥ 200

---

### **2. OPENING CUTSCENE**

**Cerita:**
- Nara sedang capek dan stres karena kuliah
- Mau mengerjakan tugas
- Membuka laptop → Kaget ada aplikasi "Remember It" yang tidak pernah di-install
- Klik aplikasi → Masuk ke dunia game

**Fungsi:**
- Pengenalan cerita
- Transisi ke game world

---

### **3. CHAPTER 1 - LEVEL 1 (KAMAR)**

#### **3.1. Cutscene Level 1**
- Nara kaget berada di kamar masa kecilnya
- Dialog tentang kenangan di kamar
- Typing effect untuk dialog

#### **3.2. Instruction System**
- Sistem memberi tahu: **"Cari barang yang tidak sesuai di kamar"**
- Panel instruction muncul
- User klik "Mulai"

#### **3.3. Memorization Phase**
- Waktu: **10 detik**
- Background: Background khusus untuk menghafal
- Semua objek terlihat jelas
- Timer: "Hapal: X"

#### **3.4. Game Phase**
- Waktu: **60 detik**
- Objek menjadi transparan (hint mode):
  - Barang benar (sesuai kamar): Alpha 0.25 (sangat samar)
  - Barang salah (tidak sesuai): Alpha 0.75 (lebih terlihat)
- User klik objek:
  - Klik benar (barang salah) → +10 point
  - Klik salah (barang benar) → -20 point
- Timer: "00:00"
- **Target Point: 100**

#### **3.5. End Game Panel**
**Tampilan:**
- **Point**: Skor akhir
- **Button Ulangi**: Restart level yang sama
- **Button Selanjutnya**: Lanjut ke Level 2
- **Button Setting** (garis 3, kanan atas):
  - Submenu: Setting & Exit
  - Exit: Keluar ke Main Menu (progress tersimpan)

**Logika:**
- Jika point < 100: Harus ulang (button Selanjutnya disabled atau warning)
- Jika point ≥ 100: Bisa lanjut ke Level 2

---

### **4. CHAPTER 1 - LEVEL 2 (MEJA BELAJAR)**

#### **4.1. Cutscene Level 2**
- Nara berada di meja belajar masa kecilnya
- Dialog tentang kenangan belajar
- Typing effect

#### **4.2-4.5. Sama seperti Level 1**
- Instruction → Memorization → Game → End Game
- **Target Point: 100**

#### **4.6. Chapter 1 Completion Check**
**Setelah Level 2 selesai:**
- **Total Point Chapter 1** = Point Level 1 + Point Level 2
- **Jika Total < 200**:
  - Warning: "Point belum cukup! Harus ≥ 200 untuk lanjut ke Chapter 2"
  - Button "Lanjut" disabled atau warning
  - User harus ulang Level 1 atau Level 2
- **Jika Total ≥ 200**:
  - **Achievement Unlocked**: Dapat **Foto 1**
  - Notification: "Selamat! Anda mendapatkan Foto 1!"
  - Button "Lanjut" enabled → Lanjut ke Chapter 2
  - Progress tersimpan: Chapter 2 terbuka

---

### **5. CHAPTER 2 - LEVEL 3 (RUANG MAINAN)**

#### **5.1. Cutscene Level 3**
- Nara berada di ruang mainan masa kecilnya
- Dialog tentang kenangan bermain
- Typing effect

#### **5.2-5.5. Sama seperti Level 1 & 2**
- Instruction → Memorization → Game → End Game
- **Target Point: 100**

---

### **6. CHAPTER 2 - LEVEL 4 (DAPUR)**

#### **6.1. Cutscene Level 4**
- Nara melihat dapur dengan kenangan memasak bersama keluarga
- Dialog tentang kenangan keluarga
- Typing effect

#### **6.2-6.5. Sama seperti level sebelumnya**
- Instruction → Memorization → Game → End Game
- **Target Point: 100**

#### **6.6. Chapter 2 Completion Check**
**Setelah Level 4 selesai:**
- **Total Point Chapter 2** = Point Level 3 + Point Level 4
- **Jika Total < 200**:
  - Warning: "Point belum cukup! Harus ≥ 200 untuk menyelesaikan game"
  - User harus ulang Level 3 atau Level 4
- **Jika Total ≥ 200**:
  - **Achievement Unlocked**: Dapat **Foto 2**
  - Notification: "Selamat! Anda mendapatkan Foto 2!"
  - Button "Selanjutnya" → **ENDING CUTSCENE**

---

### **7. ENDING CUTSCENE**

#### **7.1. Scene Ending**
- Background: Ruangan khusus untuk ending
- **Foto 1** muncul (dari Chapter 1)
- **Foto 2** muncul (dari Chapter 2)
- Animasi: Foto 1 + Foto 2 digabung menjadi **Foto Keluarga**

#### **7.2. Dialog Ending**
- Dialog mengharukan tentang kenangan keluarga
- Typing effect
- Pesan tentang pentingnya mengingat masa lalu

#### **7.3. Credits/Thank You**
- Thank you message
- Button "Kembali ke Main Menu"

---

## 🎮 MECHANICS & FEATURES

### **1. Scoring System**
- **Correct Click** (barang tidak sesuai): +10 point
- **Wrong Click** (barang sesuai): -20 point
- **Bonus Complete**: +100 point (jika semua target ditemukan sebelum waktu habis)
- **Target per Level**: 100 point
- **Target per Chapter**: 200 point (100 + 100)

### **2. Hint System**
- **Memorization Phase**: Semua objek terlihat jelas (alpha 1.0)
- **Game Phase**: 
  - Barang benar: Alpha 0.25 (sangat samar)
  - Barang salah: Alpha 0.75 (lebih terlihat)
- **Hover Effect**: Objek lebih terang dan sedikit membesar saat hover

### **3. Time Management**
- **Memorization**: 10 detik (fixed)
- **Game**: 60 detik (fixed)
- Timer countdown dengan format "00:00"

### **4. Progress System**
- **PlayerPrefs Keys**:
  - `HighScore_Level1`, `HighScore_Level2`, `HighScore_Level3`, `HighScore_Level4`
  - `LastCompletedLevel`
  - `Chapter1Completed` (boolean)
  - `Chapter2Completed` (boolean)
  - `HasPhoto1` (boolean)
  - `HasPhoto2` (boolean)
  - `TotalScore_Chapter1`
  - `TotalScore_Chapter2`

### **5. Achievement System**
- **Foto 1**: Unlock saat Chapter 1 selesai (Total Point ≥ 200)
- **Foto 2**: Unlock saat Chapter 2 selesai (Total Point ≥ 200)
- **Foto Keluarga**: Unlock di ending (gabungan Foto 1 + Foto 2)

---

## 🖼️ UI/UX ELEMENTS

### **Main Menu**
- Background sesuai tema
- 4 tombol utama (Play, Select Chapter, Settings, Exit)
- Logo game

### **In-Game UI**
- **Timer Display**: 
  - Memorization: "Hapal: X"
  - Game: "00:00"
- **Button Setting** (kanan atas, garis 3):
  - Icon: ☰ (hamburger menu)
  - Submenu: Settings & Exit
- **End Game Panel**:
  - Final Score
  - Button Ulangi
  - Button Selanjutnya
  - Button Setting (garis 3)

### **Cutscene UI**
- **Dialog Box**: 
  - Background semi-transparent
  - Text dengan typing effect
  - Button Next/Lanjut
- **Character Image**: (Optional) Image karakter Nara

### **Instruction UI**
- **Panel Instruction**:
  - Background semi-transparent
  - Text: "Cari barang yang tidak sesuai di [ruangan]"
  - Button "Mulai"

### **Achievement UI**
- **Notification Popup**:
  - "Selamat! Anda mendapatkan Foto 1!"
  - "Selamat! Anda mendapatkan Foto 2!"
- **Photo Display**: (di ending cutscene)

---

## 📊 FLOWCHART GAME

```
START
  ↓
Main Menu
  ↓
[Play] → Opening Cutscene → Level 1 (Kamar)
  ↓
Cutscene Level 1 → Instruction → Memorization (10s) → Game (60s)
  ↓
End Game Panel
  ├─ Point < 100 → Button Ulangi (harus ulang)
  └─ Point ≥ 100 → Button Selanjutnya → Level 2
  ↓
Cutscene Level 2 → Instruction → Memorization (10s) → Game (60s)
  ↓
End Game Panel
  ├─ Total Chapter 1 < 200 → Warning (harus ulang level)
  └─ Total Chapter 1 ≥ 200 → Achievement Foto 1 → Chapter 2 Unlock
  ↓
Level 3 (Ruang Mainan) → [Sama seperti Level 1 & 2]
  ↓
Level 4 (Dapur) → [Sama seperti Level 1 & 2]
  ↓
End Game Panel
  ├─ Total Chapter 2 < 200 → Warning (harus ulang level)
  └─ Total Chapter 2 ≥ 200 → Achievement Foto 2 → Ending Cutscene
  ↓
Ending Cutscene
  ├─ Foto 1 muncul
  ├─ Foto 2 muncul
  ├─ Animasi: Foto 1 + Foto 2 → Foto Keluarga
  ├─ Dialog mengharukan
  └─ Button "Kembali ke Main Menu"
  ↓
END
```

---

## 🔧 TECHNICAL IMPLEMENTATION

### **Scripts yang Dibutuhkan**

1. **Welcome.cs** (Main Menu) - ✅ Sudah ada
2. **GameManagerLevel1.cs** (Level 1 - Kamar) - ✅ Sudah ada
3. **GameManagerLevel2.cs** (Level 2 - Meja Belajar) - ✅ Sudah ada
4. **GameManagerLevel3.cs** (Level 3 - Ruang Mainan) - ⏳ Perlu dibuat
5. **GameManagerLevel4.cs** (Level 4 - Dapur) - ✅ Sudah ada
6. **BedroomObject.cs** (Item Level 1) - ✅ Sudah ada
7. **StudyDeskObject.cs** (Item Level 2) - ✅ Sudah ada
8. **ToyRoomObject.cs** (Item Level 3) - ⏳ Perlu dibuat
9. **KitchenObject.cs** (Item Level 4) - ✅ Sudah ada
10. **AchievementManager.cs** - ⏳ Perlu dibuat (untuk manage foto)
11. **EndingManager.cs** - ⏳ Perlu dibuat (untuk ending cutscene)

### **PlayerPrefs Keys**

```csharp
// Progress
"LastCompletedLevel" // 1, 2, 3, atau 4
"HighScore_Level1" // High score per level
"HighScore_Level2"
"HighScore_Level3"
"HighScore_Level4"

// Chapter Completion
"Chapter1Completed" // 1 = true, 0 = false
"Chapter2Completed" // 1 = true, 0 = false
"TotalScore_Chapter1" // Total point Chapter 1
"TotalScore_Chapter2" // Total point Chapter 2

// Achievement
"HasPhoto1" // 1 = true, 0 = false
"HasPhoto2" // 1 = true, 0 = false

// Settings
"MasterVolume"
"MusicVolume"
"SFXVolume"
"Language" // "ID" atau "EN"
```

---

## 🎯 REQUIREMENTS PER LEVEL

### **Level 1 (Kamar)**
- **Target Point**: 100
- **Time**: 10s memorization + 60s game
- **Theme**: Kamar tidur
- **Target Items**: Barang yang tidak sesuai di kamar

### **Level 2 (Meja Belajar)**
- **Target Point**: 100
- **Time**: 10s memorization + 60s game
- **Theme**: Meja belajar
- **Target Items**: Barang yang tidak sesuai di meja belajar

### **Level 3 (Ruang Mainan)**
- **Target Point**: 100
- **Time**: 10s memorization + 60s game
- **Theme**: Ruang mainan
- **Target Items**: Barang yang tidak sesuai di ruang mainan

### **Level 4 (Dapur)**
- **Target Point**: 100
- **Time**: 10s memorization + 60s game
- **Theme**: Dapur
- **Target Items**: Barang yang tidak sesuai di dapur

---

## 🏆 ACHIEVEMENT SYSTEM DETAIL

### **Foto 1 (Chapter 1)**
- **Unlock Condition**: 
  - Level 1 point ≥ 100
  - Level 2 point ≥ 100
  - Total Chapter 1 ≥ 200
- **Storage**: PlayerPrefs "HasPhoto1" = 1
- **Display**: Di ending cutscene

### **Foto 2 (Chapter 2)**
- **Unlock Condition**:
  - Level 3 point ≥ 100
  - Level 4 point ≥ 100
  - Total Chapter 2 ≥ 200
- **Storage**: PlayerPrefs "HasPhoto2" = 1
- **Display**: Di ending cutscene

### **Foto Keluarga (Ending)**
- **Unlock Condition**:
  - HasPhoto1 = true
  - HasPhoto2 = true
- **Display**: Animasi gabungan Foto 1 + Foto 2
- **Effect**: Fade in, kemudian gabung menjadi satu foto

---

## 🎬 CUTSCENE SYSTEM

### **Cutscene Types**
1. **Opening Cutscene**: Di main menu (Play pertama kali)
2. **Level Cutscene**: Setiap level punya cutscene sendiri
3. **Chapter Cutscene**: (Optional) Transisi antar chapter
4. **Ending Cutscene**: Final cutscene dengan foto keluarga

### **Cutscene Features**
- **Typing Effect**: Dialog muncul dengan efek mengetik
- **Character Display**: (Optional) Image karakter Nara
- **Background**: Background sesuai tema level/chapter
- **Skip Option**: (Optional) Bisa skip cutscene

---

## 🎨 VISUAL DESIGN

### **Color Palette**
- **Warm Tones**: Untuk kenangan masa lalu
- **Soft Colors**: Untuk suasana nostalgia
- **Contrast**: Untuk hint system (barang benar vs salah)

### **UI Style**
- **Minimalist**: Clean dan tidak mengganggu gameplay
- **Nostalgic**: Sesuai tema kenangan masa lalu
- **Accessible**: Mudah dibaca dan digunakan

---

## 📝 NOTES & CONSIDERATIONS

### **Progress Saving**
- Progress tersimpan otomatis setelah setiap level
- User bisa keluar kapan saja (via Setting → Exit)
- Progress tidak hilang saat keluar

### **Chapter Unlock Logic**
- Chapter 1: Otomatis terbuka
- Chapter 2: Harus selesai Chapter 1 dengan total ≥ 200
- Select Chapter: Hanya chapter yang sudah terbuka bisa dipilih

### **Retry System**
- User bisa retry level kapan saja
- Point terbaru akan menggantikan point lama jika lebih tinggi
- High score tersimpan per level

### **Ending Requirements**
- Harus selesai semua level (1-4)
- Harus dapat Foto 1 dan Foto 2
- Total point Chapter 1 ≥ 200
- Total point Chapter 2 ≥ 200

---

## ✅ CHECKLIST IMPLEMENTATION

### **Sudah Selesai** ✅
- [x] Main Menu (Welcome.cs)
- [x] Level 1 System (GameManagerLevel1, BedroomObject)
- [x] Level 2 System (GameManagerLevel2, StudyDeskObject)
- [x] Level 4 System (GameManagerLevel4, KitchenObject)
- [x] Cutscene System (dengan typing effect)
- [x] Instruction System
- [x] Memorization Phase
- [x] Game Phase dengan hint system
- [x] Scoring System
- [x] Progress Saving (PlayerPrefs)

### **Perlu Dibuat** ⏳
- [ ] Level 3 System (GameManagerLevel3, ToyRoomObject)
- [ ] Achievement System (AchievementManager.cs)
- [ ] Chapter Completion Check
- [ ] Photo Unlock System
- [ ] Ending Cutscene (EndingManager.cs)
- [ ] Photo Merge Animation
- [ ] Button Setting (garis 3) di in-game
- [ ] Warning System (point tidak cukup)
- [ ] Notification System (achievement unlock)

---

## 🎯 PRIORITY IMPLEMENTATION

### **Phase 1: Core Game** (Sudah Selesai)
1. Main Menu ✅
2. Level 1 & 2 ✅
3. Level 4 ✅
4. Cutscene System ✅

### **Phase 2: Completion System** (Perlu Dibuat)
1. Chapter Completion Check
2. Achievement System
3. Photo Unlock
4. Warning System

### **Phase 3: Ending** (Perlu Dibuat)
1. Level 3 System
2. Ending Cutscene
3. Photo Merge Animation
4. Final Dialog

---

**Dokumen ini adalah blueprint lengkap untuk game "Remember It". Semua fitur, alur, dan mekanik sudah didokumentasikan dengan jelas untuk memudahkan implementasi selanjutnya.** 🎮✨

