# 📖 CUTSCENE SETUP GUIDE

## 📋 Daftar Script

1. **OpeningCutscene1.cs** - Script untuk Opening Cutscene Part 1 (dialog 1-3)
2. **OpeningCutscene2.cs** - Script untuk Opening Cutscene Part 2 (dialog 4-7)
3. **ChapterCutscene.cs** - Script untuk Chapter Cutscene (Chapter 1, 2, 3, 4)

---

## 🎬 SETUP OPENING CUTSCENE (2 SCENE)

**PENTING:** Opening Cutscene dibagi menjadi 2 scene terpisah:
- **OpeningCutscene1** → Dialog 1-3 (Nara lelah, kesal tugas, buka laptop)
- **OpeningCutscene2** → Dialog 4-7 (Lihat aplikasi aneh, klik, masuk game)

### 1. Buat Scene "OpeningCutscene1"
- File → New Scene
- Simpan sebagai: `OpeningCutscene1`

### 2. Setup UI di Scene OpeningCutscene

#### A. Buat Canvas (jika belum ada)
- Right click di Hierarchy → UI → Canvas
- Set Canvas Scaler: Scale With Screen Size
- Reference Resolution: 1920x1080 (atau sesuai resolusi game kamu)

#### B. Buat Cutscene Panel
- Right click di Canvas → UI → Panel
- Rename: `CutscenePanel`
- Set warna background sesuai kebutuhan (bisa transparan atau dengan gambar)

#### C. Buat Dialog Text
- Right click di CutscenePanel → UI → Text - TextMeshPro
- Rename: `DialogText`
- Setup:
  - Font Size: 24-32 (sesuai kebutuhan)
  - Alignment: Center, Middle
  - Color: Putih atau sesuai tema
  - RectTransform: Stretch untuk fill panel

#### D. Buat Next Button
- Right click di CutscenePanel → UI → Button - TextMeshPro
- Rename: `NextButton`
- Text: "Next" atau "Lanjut"
- Position: Bawah tengah atau kanan bawah

#### E. Buat Skip Button
- Right click di CutscenePanel → UI → Button - TextMeshPro
- Rename: `SkipButton`
- Text: "Skip" atau "Lewati"
- Position: Atas kanan atau kiri bawah

### 3. Attach Script OpeningCutscene.cs

#### A. Buat Empty GameObject
- Right click di Hierarchy → Create Empty
- Rename: `OpeningCutsceneManager`

#### B. Attach Script
- Select `OpeningCutsceneManager`
- Add Component → `OpeningCutscene`

#### C. Assign References di Inspector

**Cutscene Panel:**
- `Cutscene Panel` → Drag `CutscenePanel` dari Hierarchy

**UI Elements:**
- `Dialog Text` → Drag `DialogText` dari Hierarchy
- `Next Button` → Drag `NextButton` dari Hierarchy
- `Skip Button` → Drag `SkipButton` dari Hierarchy

**Cutscene Settings:**
- `Dialogs` → Array of strings (dialog Part 1 - 3 dialog pertama)
  - Size: 3 (default sudah ada)
  - Element 0: "Nara sedang merasa sangat lelah setelah seharian kuliah..."
  - Element 1: "Banyak sekali tugas yang harus dikerjakan, membuatnya kesal."
  - Element 2: "Nara memutuskan untuk mengerjakan tugas dan membuka laptopnya."
- `Typing Speed`: 0.05 (kecepatan typing effect)
- `Enable Typing Effect`: ✓ (centang jika ingin typing effect)

**Next Scene:**
- `Next Scene Name`: `OpeningCutscene2` (ke Opening Cutscene Part 2)

---

### 4. Buat Scene "OpeningCutscene2"
- File → New Scene
- Simpan sebagai: `OpeningCutscene2`

### 5. Setup UI di Scene OpeningCutscene2
**SAMA PERSIS dengan OpeningCutscene1:**
- Canvas
- CutscenePanel
- DialogText
- NextButton
- SkipButton

### 6. Attach Script OpeningCutscene2.cs

#### A. Buat Empty GameObject
- Right click di Hierarchy → Create Empty
- Rename: `OpeningCutscene2Manager`

#### B. Attach Script
- Select `OpeningCutscene2Manager`
- Add Component → `OpeningCutscene2`

#### C. Assign References di Inspector

**Cutscene Panel:**
- `Cutscene Panel` → Drag `CutscenePanel` dari Hierarchy

**UI Elements:**
- `Dialog Text` → Drag `DialogText` dari Hierarchy
- `Next Button` → Drag `NextButton` dari Hierarchy
- `Skip Button` → Drag `SkipButton` dari Hierarchy

**Cutscene Settings:**
- `Dialogs` → Array of strings (dialog Part 2 - 4 dialog terakhir)
  - Size: 4 (default sudah ada)
  - Element 0: "Saat membuka laptop, Nara terkejut melihat ada aplikasi yang tidak pernah dilihatnya."
  - Element 1: "Aplikasi itu terlihat aneh dan tidak pernah Nara install sebelumnya..."
  - Element 2: "Dengan penasaran, Nara mencoba mengklik aplikasi tersebut..."
  - Element 3: "Dan tiba-tiba, Nara masuk ke dalam dunia game yang misterius."
- `Typing Speed`: 0.05 (kecepatan typing effect)
- `Enable Typing Effect`: ✓ (centang jika ingin typing effect)

**Next Scene:**
- `Next Scene Name`: `Level 1` (LANGSUNG ke Level 1)

---

## 🎬 SETUP CHAPTER CUTSCENE

### 1. Buat Scene Chapter Cutscene
- File → New Scene
- Simpan sebagai: `Chapter1Cutscene`, `Chapter2Cutscene`, dst.

### 2. Setup UI di Scene Chapter Cutscene
**SAMA PERSIS dengan Opening Cutscene:**
- Canvas
- CutscenePanel
- DialogText
- NextButton
- SkipButton

### 3. Attach Script ChapterCutscene.cs

#### A. Buat Empty GameObject
- Right click di Hierarchy → Create Empty
- Rename: `ChapterCutsceneManager`

#### B. Attach Script
- Select `ChapterCutsceneManager`
- Add Component → `ChapterCutscene`

#### C. Assign References di Inspector

**Chapter Info:**
- `Chapter Number`: 
  - Untuk Chapter1Cutscene → `1`
  - Untuk Chapter2Cutscene → `2`
  - Untuk Chapter3Cutscene → `3`
  - Untuk Chapter4Cutscene → `4`

**Cutscene Panel:**
- `Cutscene Panel` → Drag `CutscenePanel` dari Hierarchy

**UI Elements:**
- `Dialog Text` → Drag `DialogText` dari Hierarchy
- `Next Button` → Drag `NextButton` dari Hierarchy
- `Skip Button` → Drag `SkipButton` dari Hierarchy

**Cutscene Settings:**
- `Dialogs` → Array of strings (isi dialog untuk chapter ini)
  - Size: Sesuai kebutuhan (minimal 1)
  - Contoh untuk Chapter 1:
    - Element 0: "Chapter 1: Ruang Belajar"
    - Element 1: "Temukan barang yang tidak sesuai..."
- `Typing Speed`: 0.05
- `Enable Typing Effect`: ✓

**Level Scenes:**
- `Level Scenes` → Array of strings
  - Size: 8
  - Element 0: "Level 1"
  - Element 1: "Level 2"
  - Element 2: "Level 3"
  - Element 3: "Level 4"
  - Element 4: "Level 5"
  - Element 5: "Level 6"
  - Element 6: "Level 7"
  - Element 7: "Level 8"

- `Levels Per Chapter` → Array of int
  - Size: 4
  - Element 0: `2` (Chapter 1 punya Level 1-2)
  - Element 1: `2` (Chapter 2 punya Level 3-4)
  - Element 2: `2` (Chapter 3 punya Level 5-6)
  - Element 3: `2` (Chapter 4 punya Level 7-8)

---

## 🔗 ALUR SCENE TRANSITION

### Flow Lengkap:

#### **A. Button Play (Main Menu)**
```
Welcome Scene (Main Menu)
  ↓ [Klik Play]
OpeningCutscene (Cerita Nara)
  - Dialog 1: "Nara sedang merasa sangat lelah setelah seharian kuliah..."
  - Dialog 2: "Banyak sekali tugas yang harus dikerjakan, membuatnya kesal."
  - Dialog 3: "Nara memutuskan untuk mengerjakan tugas dan membuka laptopnya."
  - Dialog 4: "Saat membuka laptop, Nara terkejut melihat ada aplikasi yang tidak pernah dilihatnya."
  - Dialog 5: "Aplikasi itu terlihat aneh dan tidak pernah Nara install sebelumnya..."
  - Dialog 6: "Dengan penasaran, Nara mencoba mengklik aplikasi tersebut..."
  - Dialog 7: "Dan tiba-tiba, Nara masuk ke dalam dunia game yang misterius."
  ↓ [Selesai/Skip]
Level 1 (LANGSUNG, tanpa Chapter 1 Cutscene)
  ↓ [Selesai]
Level 2
  ↓ [Selesai - Total >= 200]
Chapter2Cutscene (jika unlock)
  ↓ [Selesai/Skip]
Level 3
  ↓ [Selesai]
Level 4
```

#### **B. Button Chapter Select (Main Menu)**
```
Welcome Scene (Main Menu)
  ↓ [Klik Chapter Select]
Chapter Select Panel
  ↓ [Klik Chapter 1 Button]
Chapter1Cutscene
  ↓ [Selesai/Skip]
Level 1
  ↓ [Selesai]
Level 2

  ↓ [Klik Chapter 2 Button - Jika Unlocked]
Chapter2Cutscene
  ↓ [Selesai/Skip]
Level 3
  ↓ [Selesai]
Level 4
```

**CATATAN PENTING:**
- **Button Play** → Selalu ke Opening Cutscene → Langsung ke Level 1
- **Button Chapter Select** → Bisa pilih chapter → Chapter Cutscene → Level pertama di chapter tersebut

---

## ✅ CHECKLIST SETUP

### Opening Cutscene:
- [ ] Scene "OpeningCutscene" sudah dibuat
- [ ] UI (Canvas, Panel, Text, Buttons) sudah dibuat
- [ ] Script `OpeningCutscene.cs` sudah di-attach
- [ ] Semua references sudah di-assign di Inspector
- [ ] Dialog sudah diisi
- [ ] `Next Scene Name` = "Level 1" (LANGSUNG ke Level 1, bukan Chapter1Cutscene)

### Chapter 1 Cutscene:
- [ ] Scene "Chapter1Cutscene" sudah dibuat
- [ ] UI (Canvas, Panel, Text, Buttons) sudah dibuat
- [ ] Script `ChapterCutscene.cs` sudah di-attach
- [ ] `Chapter Number` = 1
- [ ] Semua references sudah di-assign
- [ ] Dialog sudah diisi
- [ ] `Level Scenes` array sudah diisi dengan benar
- [ ] `Levels Per Chapter` array sudah diisi dengan benar

### Chapter 2 Cutscene:
- [ ] Scene "Chapter2Cutscene" sudah dibuat
- [ ] UI sudah dibuat
- [ ] Script `ChapterCutscene.cs` sudah di-attach
- [ ] `Chapter Number` = 2
- [ ] Semua setup sama seperti Chapter 1

### Chapter 3 & 4 Cutscene:
- [ ] Setup sama seperti Chapter 1 & 2
- [ ] `Chapter Number` disesuaikan (3 atau 4)

---

## 🎨 TIPS DESAIN UI

1. **Background Cutscene:**
   - Bisa menggunakan Image dengan sprite background
   - Atau Panel dengan warna solid + opacity

2. **Dialog Text:**
   - Gunakan font yang mudah dibaca
   - Ukuran font minimal 24px
   - Warna kontras dengan background

3. **Button Style:**
   - Konsisten dengan style game
   - Hover effect bisa ditambahkan dengan `ButtonHoverEffect.cs` (jika ada)

4. **Animasi (Opsional):**
   - Bisa tambahkan fade in/out untuk panel
   - Bisa tambahkan animasi untuk text muncul

---

## 🐛 TROUBLESHOOTING

### Problem: Scene tidak pindah setelah cutscene selesai
**Solusi:**
- Cek `Next Scene Name` sudah benar di Inspector
- Pastikan nama scene sama persis dengan nama file scene (tanpa .unity)
- Cek Build Settings → pastikan scene sudah ditambahkan ke Build

### Problem: Dialog tidak muncul
**Solusi:**
- Cek `Dialog Text` reference sudah di-assign
- Cek `Dialogs` array sudah diisi
- Cek `Cutscene Panel` sudah aktif di Start

### Problem: Button tidak berfungsi
**Solusi:**
- Cek button references sudah di-assign
- Cek EventSystem ada di scene (UI membutuhkan EventSystem)
- Cek button tidak di-block oleh panel lain

### Problem: Typing effect tidak bekerja
**Solusi:**
- Cek `Enable Typing Effect` sudah di-centang
- Cek `Typing Speed` tidak 0
- Cek `Dialog Text` reference sudah benar

---

## 📝 CATATAN PENTING

1. **Nama Scene HARUS SAMA PERSIS:**
   - "OpeningCutscene" (tanpa spasi)
   - "Chapter1Cutscene" (tanpa spasi)
   - "Chapter2Cutscene" (tanpa spasi)
   - "Level 1" (dengan spasi, sesuai nama scene level)

2. **PlayerPrefs Keys:**
   - `HasSeenChapter1Cutscene` → otomatis dibuat saat Chapter 1 Cutscene dilihat
   - `HasSeenChapter2Cutscene` → otomatis dibuat saat Chapter 2 Cutscene dilihat
   - dst.

3. **Scene harus ditambahkan ke Build Settings:**
   - File → Build Settings
   - Add Open Scenes atau drag scene ke Build Settings
   - Urutan scene tidak penting, tapi lebih baik urutkan sesuai flow

---

## 🎯 CONTOH SETUP LENGKAP

### OpeningCutscene Scene:
```
OpeningCutscene (Scene)
├── Canvas
│   └── CutscenePanel
│       ├── DialogText (TextMeshProUGUI)
│       ├── NextButton (Button)
│       └── SkipButton (Button)
└── OpeningCutsceneManager (GameObject)
    └── OpeningCutscene (Script)
        ├── Cutscene Panel → CutscenePanel
        ├── Dialog Text → DialogText
        ├── Next Button → NextButton
        ├── Skip Button → SkipButton
        ├── Dialogs → [
        │     "Nara sedang merasa sangat lelah setelah seharian kuliah...",
        │     "Banyak sekali tugas yang harus dikerjakan, membuatnya kesal.",
        │     "Nara memutuskan untuk mengerjakan tugas dan membuka laptopnya.",
        │     "Saat membuka laptop, Nara terkejut melihat ada aplikasi yang tidak pernah dilihatnya.",
        │     "Aplikasi itu terlihat aneh dan tidak pernah Nara install sebelumnya...",
        │     "Dengan penasaran, Nara mencoba mengklik aplikasi tersebut...",
        │     "Dan tiba-tiba, Nara masuk ke dalam dunia game yang misterius."
        │   ]
        └── Next Scene Name → "Level 1" (LANGSUNG ke Level 1)
```

### Chapter1Cutscene Scene:
```
Chapter1Cutscene (Scene)
├── Canvas
│   └── CutscenePanel
│       ├── DialogText (TextMeshProUGUI)
│       ├── NextButton (Button)
│       └── SkipButton (Button)
└── ChapterCutsceneManager (GameObject)
    └── ChapterCutscene (Script)
        ├── Chapter Number → 1
        ├── Cutscene Panel → CutscenePanel
        ├── Dialog Text → DialogText
        ├── Next Button → NextButton
        ├── Skip Button → SkipButton
        ├── Dialogs → ["Chapter 1 Dialog 1", "Chapter 1 Dialog 2"]
        ├── Level Scenes → ["Level 1", "Level 2", ...]
        └── Levels Per Chapter → [2, 2, 2, 2]
```

---

**Selamat setup! 🎉**

