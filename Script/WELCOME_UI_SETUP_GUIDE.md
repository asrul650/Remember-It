# 🛠️ WELCOME UI SETUP GUIDE - Main Menu Buttons & Chapter Select

## 📋 STEP-BY-STEP SETUP

### **PART 1: MAIN MENU BUTTONS (4 Tombol)**

#### **Step 1: Buat Button Container**
1. Di Canvas, buat Empty GameObject: `MainMenuButtons`
2. Position: Center (atau sesuai layout)
3. Add **Vertical Layout Group** component:
   - Spacing: 20
   - Child Alignment: Middle Center
   - Control Child Size: Width & Height
   - Child Force Expand: Width (true), Height (false)

#### **Step 2: Buat Play Button**
1. UI → Button - TextMeshPro (atau Button saja)
2. Rename: `PlayButton`
3. Set sebagai child dari `MainMenuButtons`
4. **RectTransform**:
   - Width: 350          
   - Height: 70
5. **Button Component**:
   - Color: `#4a90e2` (Soft Blue)
   - Transition: Color Tint
6. **Text (Child)**:
   - Text: "PLAY"
   - Font Size: 28
   - Font Style: Bold
   - Color: White
   - Alignment: Center
7. **Add Script**: `ButtonHoverEffect.cs`
   - Hover Scale: 1.1
   - Hover Brightness: 1.2
   - Transition Speed: 0.2

#### **Step 3: Buat Chapter Select Button**
1. Duplicate Play Button
2. Rename: `ChapterSelectButton`
3. **Text**: "CHAPTER SELECT"
4. **RectTransform**:
   - Width: 350
   - Height: 60
5. **Add Script**: `ButtonHoverEffect.cs` (sama seperti Play Button)

#### **Step 4: Buat Settings Button**
1. Duplicate Chapter Select Button
2. Rename: `SettingsButton`
3. **Text**: "SETTINGS"
4. **Add Script**: `ButtonHoverEffect.cs`

#### **Step 5: Buat Exit Button**
1. Duplicate Settings Button
2. Rename: `ExitButton`
3. **Text**: "EXIT"
4. **RectTransform**:
   - Width: 200
   - Height: 50
5. **Add Script**: `ButtonHoverEffect.cs`

#### **Step 6: Assign ke Welcome.cs**
1. Select GameObject dengan `Welcome.cs`
2. Di Inspector, drag:
   - `PlayButton` → `playButton`
   - `ChapterSelectButton` → `chapterSelectButton`
   - `SettingsButton` → `settingsButton`
   - `ExitButton` → `exitButton`

---

### **PART 2: CHAPTER SELECT PANEL**

#### **Step 1: Buat Chapter Select Panel**
1. Di Canvas, buat Empty GameObject: `ChapterSelectPanel`
2. Add **Image** component:
   - Color: `rgba(30, 35, 62, 0.95)` (Semi-transparent dark)
3. Add **PanelTransition.cs** script:
   - Fade Duration: 0.3
   - Slide From Right: true
   - Slide Distance: 100
4. **RectTransform**: Stretch ke full screen (Anchor: stretch-stretch)

#### **Step 2: Buat Title**
1. Di dalam `ChapterSelectPanel`, buat TextMeshPro: `ChapterSelectTitle`
2. **Text**: "CHAPTER SELECT"
3. **Font Size**: 40
4. **Font Style**: Bold
5. **Color**: White
6. **Position**: Top-center (Anchor: Top, Y: -50)

#### **Step 3: Buat Back Button**
1. Di dalam `ChapterSelectPanel`, buat Button: `BackFromChapterSelectButton`
2. **Text**: "← BACK"
3. **Position**: Top-left (Anchor: Top-Left, X: 20, Y: -20)
4. **Size**: 150 x 40
5. **Add Script**: `ButtonHoverEffect.cs`       

#### **Step 4: Buat Chapter Buttons Container**
1. Di dalam `ChapterSelectPanel`, buat Empty GameObject: `ChapterButtonsContainer`
2. **Position**: Center
3. Add **Grid Layout Group** component:
   - Cell Size: X: 250, Y: 250
   - Spacing: X: 30, Y: 30
   - Start Corner: Upper Left
   - Start Axis: Horizontal
   - Child Alignment: Middle Center
   - Constraint: Fixed Column Count = 2

#### **Step 5: Buat Chapter 1 Button**
1. UI → Button: `Chapter1Button`
2. Set sebagai child dari `ChapterButtonsContainer`
3. **Button Component**:
   - Color: `#4a90e2` (Soft Blue)
4. **Add Script**: `ChapterButton.cs`
   - Chapter Number: 1
   - Chapter Title: "Kamar" (atau sesuai cerita)
   - Unlocked Color: `#4a90e2`
   - Locked Color: `#3a3a3a`
5. **Buat Child Objects**:
   - TextMeshPro: `ChapterNumberText`
     - Text: "Chapter 1"
     - Font Size: 36
     - Font Style: Bold
     - Position: Center-top
   - TextMeshPro: `ChapterTitleText`
     - Text: "Kamar"
     - Font Size: 20
     - Position: Center
   - TextMeshPro: `StatusText`
     - Text: "Unlocked"
     - Font Size: 16
     - Position: Bottom
   - (Optional) Image: `LockIcon` - icon kunci untuk locked state
6. **Assign di ChapterButton.cs**:
   - Button Image: drag button Image component
   - Chapter Number Text: drag `ChapterNumberText`
   - Chapter Title Text: drag `ChapterTitleText`
   - Status Text: drag `StatusText`
   - Lock Icon: drag `LockIcon` (jika ada)
7. **Add Script**: `ButtonHoverEffect.cs`

#### **Step 6: Buat Chapter 2, 3, 4 Buttons**
1. Duplicate `Chapter1Button` 3x
2. Rename: `Chapter2Button`, `Chapter3Button`, `Chapter4Button`
3. Untuk setiap button:
   - Update `ChapterButton.cs`:
     - Chapter Number: 2, 3, 4
     - Chapter Title: sesuai cerita
   - Update `ChapterNumberText`: "Chapter 2", "Chapter 3", "Chapter 4"
   - Update `ChapterTitleText`: sesuai chapter

#### **Step 7: Assign ke Welcome.cs**
1. Select GameObject dengan `Welcome.cs`
2. Di Inspector:
   - `ChapterSelectPanel` → `chapterSelectPanel`
   - `BackFromChapterSelectButton` → `backFromChapterSelectButton`
   - `ChapterButtonsContainer` → buat array `chapterButtons`:
     - Size: 4
     - Element 0: `Chapter1Button`
     - Element 1: `Chapter2Button`
     - Element 2: `Chapter3Button`
     - Element 3: `Chapter4Button`
   - (Optional) Buat array `chapterStatusTexts`:
     - Size: 4
     - Element 0-3: drag `StatusText` dari masing-masing chapter button

---

## 🎨 STYLING TIPS

### **Button Colors (Hex to RGB)**:
```
Soft Blue (#4a90e2): R: 74, G: 144, B: 226
Dark Gray (#3a3a3a): R: 58, G: 58, B: 58
White: R: 255, G: 255, B: 255
Light Gray (#b0b0b0): R: 176, G: 176, B: 176
```

### **Button Hover Effect Settings**:
- **Hover Scale**: 1.1 (10% lebih besar)
- **Hover Brightness**: 1.2 (20% lebih terang)
- **Transition Speed**: 0.2 (smooth, tidak terlalu cepat)

### **Chapter Button Layout**:
- **Grid**: 2 columns, 2 rows
- **Button Size**: 250x250px (cukup besar untuk klik)
- **Spacing**: 30px (tidak terlalu rapat)

---

## ✅ CHECKLIST

### **Main Menu Buttons**:
- [ ] 4 buttons sudah dibuat (Play, Chapter Select, Settings, Exit)
- [ ] Semua buttons sudah di-assign ke Welcome.cs
- [ ] ButtonHoverEffect.cs sudah di-attach ke semua buttons
- [ ] Text sudah sesuai dan readable
- [ ] Colors sudah sesuai theme

### **Chapter Select Panel**:
- [ ] Panel sudah dibuat dengan background
- [ ] PanelTransition.cs sudah di-attach
- [ ] Title dan Back button sudah ada
- [ ] 4 Chapter buttons sudah dibuat dalam Grid
- [ ] ChapterButton.cs sudah di-attach ke semua chapter buttons
- [ ] Semua UI elements sudah di-assign di ChapterButton.cs
- [ ] Panel dan buttons sudah di-assign ke Welcome.cs

### **Testing**:
- [ ] Main menu buttons bisa diklik
- [ ] Hover effect bekerja (scale & brightness)
- [ ] Chapter Select panel muncul saat klik button
- [ ] Chapter buttons locked/unlocked status benar
- [ ] Back button kembali ke main menu

---

## 🐛 TROUBLESHOOTING

### **Button tidak ada hover effect**:
- Pastikan `ButtonHoverEffect.cs` sudah di-attach
- Pastikan button memiliki Image component
- Cek Console untuk error

### **Chapter buttons tidak locked/unlocked**:
- Pastikan `ChapterButton.cs` sudah di-attach
- Pastikan semua UI references sudah di-assign
- Cek `Welcome.cs` → `UpdateChapterButtons()` dipanggil

### **Panel tidak muncul**:
- Pastikan `PanelTransition.cs` sudah di-attach
- Pastikan panel GameObject aktif
- Cek `Welcome.cs` → panel di-set active di `OnChapterSelectClicked()`

---

**Last Updated**: 2025-01-21

