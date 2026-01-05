# 📘 WELCOME SYSTEM - Dokumentasi Lengkap

## 🎯 OVERVIEW
Welcome System adalah Main Menu untuk game "Remember It!" yang mengatur:
- Navigasi ke Opening Cutscene dan Level
- Chapter Select dengan unlock system
- Settings (Volume Control)
- Progress Tracking

---

## 📋 FITUR-FITUR DI WELCOME.CS

### 1. **Main Menu Panel**
- **Play Button**: 
  - Jika baru pertama kali → ke `OpeningCutscene`
  - Jika sudah pernah main → lanjut ke level terakhir yang belum selesai
- **Chapter Select Button**: Buka panel Chapter Select
- **Settings Button**: Buka panel Settings
- **Exit Button**: Keluar aplikasi

### 2. **Chapter Select Panel**
- 4 tombol chapter (Chapter 1-4)
- Status text untuk setiap chapter (Unlocked/Locked)
- Back button untuk kembali ke Main Menu
- **Unlock Logic**: 
  - Chapter 1: Selalu terbuka
  - Chapter 2-4: Terbuka jika semua level di chapter sebelumnya dapat ≥100 point

### 3. **Settings Panel**
- Master Volume Slider
- Music Volume Slider
- SFX Volume Slider
- Back button (auto-save settings)

---

## 🔗 DEPENDENCIES & CONNECTIONS

### A. **PlayerPrefs Keys yang Digunakan**

#### Keys dari Welcome.cs:
```csharp
"HasPlayedBefore"              // int: 0 = belum, 1 = sudah
"LastCompletedLevel"           // int: Level terakhir yang selesai (1-8)
"HighScore_Level1"             // int: High score Level 1
"HighScore_Level2"             // int: High score Level 2
"HighScore_Level3"             // int: High score Level 3
... (sampai Level 8)
"HasSeenChapter1Cutscene"      // int: 0 = belum, 1 = sudah
"HasSeenChapter2Cutscene"      // int: 0 = belum, 1 = sudah
... (sampai Chapter 4)
"MasterVolume"                 // float: 0.0 - 1.0
"MusicVolume"                  // float: 0.0 - 1.0
"SFXVolume"                    // float: 0.0 - 1.0
```

#### Keys dari GameManager (Level 1 & 2):
```csharp
"TotalScore"                   // int: Total score (untuk passing ke level berikutnya)
```

### B. **Scene Names yang HARUS Ada**

#### Wajib diisi di Inspector:
1. **Opening Cutscene**: `openingCutsceneScene` (default: "OpeningCutscene")
2. **Chapter Cutscenes**: Array `chapterCutsceneScenes`
   - [0] = "Chapter1Cutscene"
   - [1] = "Chapter2Cutscene"
   - [2] = "Chapter3Cutscene"
   - [3] = "Chapter4Cutscene"
3. **Level Scenes**: Array `levelScenes`
   - [0] = "Level 1"
   - [1] = "Level 2"
   - [2] = "Level 3"
   - [3] = "Level 4"
   - [4] = "Level 5"
   - [5] = "Level 6"
   - [6] = "Level 7"
   - [7] = "Level 8"

⚠️ **PENTING**: Nama scene HARUS sama persis dengan nama di Unity Build Settings (case-sensitive!)

### C. **Koneksi ke GameManager (Level 1 & 2)**

#### GameManager Level 1 (`GameManager.cs`):
- **Menyimpan**: `HighScore_Level1` dan `LastCompletedLevel` (jika score ≥ 100)
- **Membaca**: `TotalScore` (untuk passing score ke level berikutnya)
- **Method yang dipanggil**: Tidak ada (hanya save/load PlayerPrefs)

#### GameManager Level 2 (`GameManagerLevel2.cs`):
- **Menyimpan**: `HighScore_Level2` dan `LastCompletedLevel` (jika score ≥ 100)
- **Membaca**: `TotalScore` (untuk passing score ke level berikutnya)
- **Method yang dipanggil**: Tidak ada (hanya save/load PlayerPrefs)

---

## ⚙️ KONFIGURASI DI INSPECTOR

### **Chapter Configuration**
```csharp
levelsPerChapter = [2, 2, 2, 2]  // Level 1-2 = Chapter 1, Level 3-4 = Chapter 2, dst.
requiredScorePerLevel = 100       // Score minimum untuk unlock chapter berikutnya
```

### **UI Elements yang Harus Di-Setup**
1. **mainMenuPanel** (GameObject)
2. **chapterSelectPanel** (GameObject)
3. **settingsPanel** (GameObject)
4. **playButton** (Button)
5. **chapterSelectButton** (Button)
6. **settingsButton** (Button)
7. **exitButton** (Button)
8. **chapterButtons** (Button[] - minimal 4 elemen)
9. **chapterStatusTexts** (TextMeshProUGUI[] - optional, untuk status text)
10. **backFromChapterSelectButton** (Button)
11. **masterVolumeSlider** (Slider)
12. **musicVolumeSlider** (Slider)
13. **sfxVolumeSlider** (Slider)
14. **backFromSettingsButton** (Button)

---

## 🔄 FLOW NAVIGASI

### **Play Button Flow**:
```
User klik Play
  ↓
Cek HasPlayedBefore
  ↓
[FALSE] → OpeningCutscene → Chapter1Cutscene → Level 1
  ↓
[TRUE] → Cek LastCompletedLevel
  ↓
  → Cek apakah ada cutscene untuk chapter level berikutnya
  ↓
  → Jika belum lihat cutscene → ke cutscene
  → Jika sudah lihat → langsung ke level
```

### **Chapter Select Flow**:
```
User klik Chapter Select
  ↓
Tampilkan panel Chapter Select
  ↓
Update button status (unlocked/locked)
  ↓
User klik Chapter button
  ↓
Cek IsChapterUnlocked()
  ↓
[TRUE] → Load Chapter Cutscene
[FALSE] → Debug.Log (locked message)
```

### **Unlock System Flow**:
```
User selesai Level 1 dengan score ≥ 100
  ↓
GameManager Level 1 save: HighScore_Level1 = score
  ↓
User selesai Level 2 dengan score ≥ 100
  ↓
GameManager Level 2 save: HighScore_Level2 = score
  ↓
Welcome.cs cek: IsChapterUnlocked(2)
  ↓
Cek: HighScore_Level1 ≥ 100 && HighScore_Level2 ≥ 100
  ↓
[TRUE] → Chapter 2 unlocked
[FALSE] → Chapter 2 tetap locked
```

---

## ⚠️ POTENSI ERROR & SOLUSI

### 1. **Scene Not Found Error**
**Error**: `Scene 'Level 1' couldn't be loaded because it has not been added to the build settings or the AssetBundle has not been loaded.`

**Solusi**:
- Pastikan semua scene sudah ditambahkan ke **File → Build Settings → Scenes in Build**
- Pastikan nama scene di Inspector sama persis dengan nama di Build Settings
- Case-sensitive! "Level 1" ≠ "level 1"

### 2. **NullReferenceException di UI Elements**
**Error**: `NullReferenceException: Object reference not set to an instance of an object`

**Solusi**:
- Pastikan semua UI elements di Inspector sudah di-assign
- Cek apakah GameObject panel sudah dibuat dan aktif
- Pastikan Button/Slider components sudah ada di GameObject

### 3. **Chapter Tidak Terbuka**
**Error**: Chapter 2-4 tetap locked padahal sudah dapat 100 point

**Solusi**:
- Cek PlayerPrefs: `HighScore_Level1`, `HighScore_Level2`, dst.
- Pastikan GameManager menyimpan score dengan key yang benar
- Pastikan `requiredScorePerLevel = 100` di Inspector
- Pastikan `levelsPerChapter` array sudah benar

### 4. **Play Button Tidak Bekerja**
**Error**: Klik Play tapi tidak terjadi apa-apa

**Solusi**:
- Cek apakah `openingCutsceneScene` sudah diisi
- Cek apakah scene "OpeningCutscene" ada di Build Settings
- Cek Console untuk error message

### 5. **Settings Tidak Tersimpan**
**Error**: Volume kembali ke default setelah restart

**Solusi**:
- Pastikan `SaveSettings()` dipanggil saat back dari Settings
- Cek apakah `PlayerPrefs.Save()` dipanggil
- Pastikan slider value tidak null

---

## ✅ CHECKLIST SETUP

### **Pre-Setup**:
- [ ] Semua scene sudah dibuat (Welcome, OpeningCutscene, Chapter1-4Cutscene, Level 1-8)
- [ ] Semua scene sudah ditambahkan ke Build Settings
- [ ] Nama scene sudah konsisten (case-sensitive)

### **Welcome Scene Setup**:
- [ ] GameObject dengan Welcome.cs script sudah dibuat
- [ ] Canvas sudah dibuat untuk UI
- [ ] Main Menu Panel sudah dibuat
- [ ] Chapter Select Panel sudah dibuat
- [ ] Settings Panel sudah dibuat
- [ ] Semua button sudah dibuat dan di-assign
- [ ] Semua slider sudah dibuat dan di-assign
- [ ] Scene names array sudah diisi di Inspector
- [ ] Chapter configuration sudah diisi di Inspector

### **Testing**:
- [ ] Play button bekerja (ke OpeningCutscene atau level terakhir)
- [ ] Chapter Select menampilkan chapter yang benar
- [ ] Chapter unlock system bekerja (test dengan PlayerPrefs)
- [ ] Settings volume slider bekerja
- [ ] Exit button bekerja
- [ ] Back buttons bekerja

---

## 📝 CATATAN PENTING

1. **PlayerPrefs Keys**: Jangan ubah nama key tanpa update semua script yang menggunakan key tersebut
2. **Scene Names**: Pastikan konsisten di semua tempat (Welcome.cs, GameManager, Build Settings)
3. **Chapter Configuration**: Jika struktur level berubah, update `levelsPerChapter` array
4. **Unlock Logic**: Chapter unlock berdasarkan score ≥ 100, bukan completion status
5. **First Time Play**: `HasPlayedBefore` hanya di-set sekali saat pertama kali klik Play

---

## 🔧 MAINTENANCE

### **Jika Menambah Level Baru**:
1. Tambahkan scene name ke `levelScenes` array
2. Update `levelsPerChapter` jika perlu
3. Buat GameManager untuk level baru (Level 3, 4, dst.)
4. Pastikan GameManager menyimpan `HighScore_LevelX`

### **Jika Mengubah Unlock Requirement**:
1. Ubah `requiredScorePerLevel` di Inspector
2. Atau ubah logic di `IsChapterUnlocked()` method

### **Jika Menambah Chapter Baru**:
1. Tambahkan cutscene scene name ke `chapterCutsceneScenes` array
2. Tambahkan button ke `chapterButtons` array
3. Update `levelsPerChapter` array
4. Pastikan total level = jumlah semua elemen di `levelsPerChapter`

---

## 📞 TROUBLESHOOTING

Jika ada masalah, cek:
1. Console untuk error messages
2. PlayerPrefs dengan `PlayerPrefs.GetInt("KeyName")` di Console
3. Scene names di Build Settings
4. UI elements di Inspector (apakah null?)
5. Button listeners sudah di-setup di `SetupButtons()`

---

**Last Updated**: 2025-01-21
**Version**: 1.0

