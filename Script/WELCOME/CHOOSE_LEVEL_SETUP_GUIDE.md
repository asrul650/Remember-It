# 🎮 CHOOSE LEVEL - SETUP GUIDE

Panduan lengkap untuk setup scene **ChooseLevel** yang memungkinkan player memilih chapter dan level.

---

## 📋 KONSEP

ChooseLevel adalah scene sederhana dengan 2 panel:
1. **Chapter Select Panel** - Menampilkan tombol Chapter 1 dan Chapter 2
2. **Level Select Panel** - Menampilkan level-level di chapter yang dipilih (muncul setelah klik chapter)

**Alur:**
- Player melihat Chapter Select Panel
- Player klik Chapter 1 → Muncul Level 1 & Level 2
- Player klik Chapter 2 → Muncul Level 3 & Level 4 (jika unlocked)
- Player klik Level → Load scene level tersebut
- Player klik Back → Kembali ke panel sebelumnya atau Main Menu

---

## 🛠️ SETUP DI UNITY EDITOR

### **Langkah 1: Buat Scene ChooseLevel**

1. Di Unity Editor, buat scene baru: `File` → `New Scene`
2. Pilih `Basic (Built-in)` template
3. Simpan scene dengan nama `ChooseLevel.unity` (misalnya di folder `Assets/Scenes/`)

---

### **Langkah 2: Setup Canvas dan UI**

1. **Buat Canvas:**
   - Klik kanan di Hierarchy → `UI` → `Canvas`
   - Canvas akan otomatis dibuat dengan `EventSystem`
   - Pastikan Canvas memiliki `Canvas Scaler` component (sudah otomatis)

2. **Buat Chapter Select Panel:**
   - Klik kanan Canvas → `UI` → `Panel` → Rename menjadi `ChapterSelectPanel`
   - **Drag** `ChapterSelectPanel` ke folder yang rapi di Hierarchy (misalnya buat parent `Panels`)

3. **Buat Level Select Panel:**
   - Klik kanan Canvas → `UI` → `Panel` → Rename menjadi `LevelSelectPanel`
   - **Drag** `LevelSelectPanel` ke parent `Panels` (atau tempat yang sama dengan ChapterSelectPanel)

---

### **Langkah 3: Buat Chapter Buttons (di ChapterSelectPanel)**

1. **Chapter 1 Button:**
   - Klik kanan `ChapterSelectPanel` → `UI` → `Button - TextMeshPro`
   - Rename menjadi `Chapter1Button`
   - Di Inspector, ubah `Text (TMP)` menjadi `"Chapter 1"`

2. **Chapter 2 Button:**
   - Klik kanan `ChapterSelectPanel` → `UI` → `Button - TextMeshPro`
   - Rename menjadi `Chapter2Button`
   - Di Inspector, ubah `Text (TMP)` menjadi `"Chapter 2"`

3. **Back to Main Menu Button:**
   - Klik kanan `ChapterSelectPanel` → `UI` → `Button - TextMeshPro`
   - Rename menjadi `BackToMainMenuButton`
   - Di Inspector, ubah `Text (TMP)` menjadi `"Back"` atau `"Kembali"`

4. **Layout Chapter Buttons (Opsional, untuk rapi):**
   - Tambahkan `Vertical Layout Group` component ke `ChapterSelectPanel`
   - Atur `Spacing` (misalnya `20`)
   - Centang `Child Force Expand` → `Width` dan `Height`
   - Atur `Padding` sesuai kebutuhan

---

### **Langkah 4: Buat Level Buttons (di LevelSelectPanel)**

1. **Level 1 Button:**
   - Klik kanan `LevelSelectPanel` → `UI` → `Button - TextMeshPro`
   - Rename menjadi `Level1Button`
   - Di Inspector, ubah `Text (TMP)` menjadi `"Level 1"`

2. **Level 2 Button:**
   - Klik kanan `LevelSelectPanel` → `UI` → `Button - TextMeshPro`
   - Rename menjadi `Level2Button`
   - Di Inspector, ubah `Text (TMP)` menjadi `"Level 2"`

3. **Level 3 Button:**
   - Klik kanan `LevelSelectPanel` → `UI` → `Button - TextMeshPro`
   - Rename menjadi `Level3Button`
   - Di Inspector, ubah `Text (TMP)` menjadi `"Level 3"`

4. **Level 4 Button:**
   - Klik kanan `LevelSelectPanel` → `UI` → `Button - TextMeshPro`
   - Rename menjadi `Level4Button`
   - Di Inspector, ubah `Text (TMP)` menjadi `"Level 4"`

5. **Back to Chapter Select Button:**
   - Klik kanan `LevelSelectPanel` → `UI` → `Button - TextMeshPro`
   - Rename menjadi `BackToChapterSelectButton`
   - Di Inspector, ubah `Text (TMP)` menjadi `"Back"` atau `"Kembali"`

6. **Layout Level Buttons (Opsional, untuk rapi):**
   - Tambahkan `Vertical Layout Group` component ke `LevelSelectPanel`
   - Atur `Spacing` (misalnya `20`)
   - Centang `Child Force Expand` → `Width` dan `Height`
   - Atur `Padding` sesuai kebutuhan

---

### **Langkah 5: Attach Script ChooseLevel.cs**

1. **Buat Empty GameObject untuk Script:**
   - Klik kanan di Hierarchy (bukan di Canvas) → `Create Empty`
   - Rename menjadi `ChooseLevelManager`

2. **Attach Script:**
   - Pilih `ChooseLevelManager`
   - Di Inspector, klik `Add Component`
   - Cari `ChooseLevel` → Klik untuk menambahkan

3. **Assign UI Elements ke Script:**
   - **Chapter Select Panel:** Drag `ChapterSelectPanel` dari Hierarchy
   - **Level Select Panel:** Drag `LevelSelectPanel` dari Hierarchy
   - **Chapter 1 Button:** Drag `Chapter1Button` dari Hierarchy
   - **Chapter 2 Button:** Drag `Chapter2Button` dari Hierarchy
   - **Level 1 Button:** Drag `Level1Button` dari Hierarchy
   - **Level 2 Button:** Drag `Level2Button` dari Hierarchy
   - **Level 3 Button:** Drag `Level3Button` dari Hierarchy
   - **Level 4 Button:** Drag `Level4Button` dari Hierarchy
   - **Back To Main Menu Button:** Drag `BackToMainMenuButton` dari Hierarchy
   - **Back To Chapter Select Button:** Drag `BackToChapterSelectButton` dari Hierarchy

4. **Assign Scene Names (di Inspector):**
   - **Main Menu Scene:** `Welcome` (atau nama scene Main Menu Anda)
   - **Level Scenes:** 
     - Element 0: `Level 1`
     - Element 1: `Level 2`
     - Element 2: `Level 3`
     - Element 3: `Level 4`

5. **Chapter Configuration:**
   - **Required Total Score Chapter 1:** `200` (default, sesuai dengan sistem chapter unlock)

---

### **Langkah 6: Tambahkan Scene ke Build Settings**

**PENTING:** Scene `ChooseLevel` harus ditambahkan ke Build Settings agar bisa di-load!

1. Buka `File` → `Build Settings...` (atau tekan `Ctrl+Shift+B` / `Cmd+Shift+B`)
2. Buka scene `ChooseLevel` di Unity Editor
3. Di jendela Build Settings, klik `Add Open Scenes`
4. Pastikan scene `ChooseLevel` muncul di daftar "Scenes In Build" dan checkbox-nya tercentang
5. Tutup Build Settings

---

## ✅ CHECKLIST SETUP

Gunakan checklist ini untuk memastikan semua sudah benar:

### **Scene Structure:**
- [ ] Scene `ChooseLevel.unity` sudah dibuat dan disimpan
- [ ] Canvas sudah dibuat
- [ ] EventSystem sudah ada (otomatis dengan Canvas)

### **Chapter Select Panel:**
- [ ] `ChapterSelectPanel` sudah dibuat
- [ ] `Chapter1Button` sudah dibuat dan di-assign
- [ ] `Chapter2Button` sudah dibuat dan di-assign
- [ ] `BackToMainMenuButton` sudah dibuat dan di-assign

### **Level Select Panel:**
- [ ] `LevelSelectPanel` sudah dibuat
- [ ] `Level1Button` sudah dibuat dan di-assign
- [ ] `Level2Button` sudah dibuat dan di-assign
- [ ] `Level3Button` sudah dibuat dan di-assign
- [ ] `Level4Button` sudah dibuat dan di-assign
- [ ] `BackToChapterSelectButton` sudah dibuat dan di-assign

### **Script Setup:**
- [ ] `ChooseLevelManager` GameObject sudah dibuat
- [ ] Script `ChooseLevel.cs` sudah di-attach
- [ ] Semua UI elements sudah di-assign di Inspector
- [ ] Scene names sudah di-assign dengan benar
- [ ] `Required Total Score Chapter 1` sudah di-set (default: 200)

### **Build Settings:**
- [ ] Scene `ChooseLevel` sudah ditambahkan ke Build Settings
- [ ] Checkbox scene `ChooseLevel` tercentang di Build Settings

---

## 🎨 TIPS STYLING (OPSIONAL)

1. **Background:**
   - Tambahkan `Image` component ke Canvas (atau buat Panel sebagai background)
   - Set warna atau sprite sesuai tema game

2. **Button Styling:**
   - Pilih semua buttons → Duplicate warna/style yang konsisten
   - Atau buat custom button prefab

3. **Text Styling:**
   - Gunakan font yang sama dengan Main Menu
   - Atur ukuran font yang readable

4. **Layout:**
   - Gunakan `Vertical Layout Group` atau `Horizontal Layout Group` untuk alignment yang rapi
   - Atur `Spacing` dan `Padding` untuk spacing yang konsisten

---

## 🐛 TROUBLESHOOTING

### **Error: "Scene 'ChooseLevel' couldn't be loaded"**
- **Solusi:** Tambahkan scene `ChooseLevel` ke Build Settings (lihat Langkah 6)

### **Button tidak bekerja (tidak load scene)**
- **Solusi:** 
  - Pastikan semua buttons sudah di-assign di Inspector
  - Pastikan EventSystem ada di scene
  - Cek Console untuk error messages

### **Level Select Panel tidak muncul setelah klik Chapter**
- **Solusi:** 
  - Pastikan `LevelSelectPanel` sudah di-assign di Inspector
  - Pastikan `LevelSelectPanel` ada di Hierarchy (tidak di-delete)

### **Chapter 2 selalu terkunci meskipun sudah dapat score**
- **Solusi:** 
  - Pastikan score di-save dengan benar di Level 1 dan Level 2
  - Pastikan key PlayerPrefs benar: `TotalScore_Level1` dan `TotalScore_Level2`
  - Cek `Required Total Score Chapter 1` di Inspector (harus <= total score player)

---

## 🚀 TESTING

Setelah setup selesai, test alur berikut:

1. **Test dari Main Menu:**
   - Klik "Choose Level" button di Main Menu
   - Pastikan scene `ChooseLevel` terbuka

2. **Test Chapter Select:**
   - Pastikan Chapter 1 dan Chapter 2 terlihat
   - Pastikan Chapter 2 locked jika score < 200

3. **Test Level Select (Chapter 1):**
   - Klik Chapter 1
   - Pastikan Level 1 dan Level 2 muncul
   - Pastikan Level 3 dan Level 4 tidak muncul
   - Klik Level 1 → Pastikan scene `Level 1` terbuka
   - Klik Level 2 → Pastikan scene `Level 2` terbuka

4. **Test Level Select (Chapter 2):**
   - Jika Chapter 2 unlocked, klik Chapter 2
   - Pastikan Level 3 dan Level 4 muncul
   - Pastikan Level 1 dan Level 2 tidak muncul
   - Klik Level 3 → Pastikan scene `Level 3` terbuka
   - Klik Level 4 → Pastikan scene `Level 4` terbuka

5. **Test Back Buttons:**
   - Dari Level Select, klik "Back" → Pastikan kembali ke Chapter Select
   - Dari Chapter Select, klik "Back" → Pastikan kembali ke Main Menu

---

## 📝 NOTES

- Script ini menggunakan PlayerPrefs untuk cek unlock status Chapter 2
- Key PlayerPrefs yang digunakan:
  - `TotalScore_Level1`: Score dari Level 1
  - `TotalScore_Level2`: Score dari Level 2
- Chapter 2 unlock jika: `TotalScore_Level1 + TotalScore_Level2 >= 200`
- Semua scene names harus **sama persis** dengan nama scene di Build Settings (case-sensitive)

---

**Selamat setup! 🎉**

