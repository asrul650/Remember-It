# 🎨 WELCOME UI DESIGN GUIDE

## 📖 TEMA & MOOD
**Tema**: Misterius, Nostalgic, Clean, Minimalist  
**Mood**: Tenang, Reflektif, Sedikit Melankolis  
**Inspirasi**: Aplikasi yang muncul secara misterius, memori yang mulai hilang, nostalgia masa lalu

---

## 🎨 COLOR SCHEME (Palet Warna)

### **Primary Colors**:
- **Background**: Dark Blue/Navy (`#1a1f3a` atau `#0d1117`) - seperti layar laptop di malam hari
- **Accent**: Soft Blue (`#4a90e2` atau `#5b9bd5`) - seperti cahaya aplikasi Remember It!
- **Text Primary**: Off-White (`#f5f5f5` atau `#e8e8e8`)
- **Text Secondary**: Light Gray (`#b0b0b0`)

### **Button Colors**:
- **Normal**: Soft Blue (`#4a90e2`)
- **Hover**: Bright Blue (`#6ba3f0`)
- **Pressed**: Dark Blue (`#3a7bc8`)
- **Disabled/Locked**: Dark Gray (`#3a3a3a`)

### **Panel Colors**:
- **Main Panel**: Semi-transparent Dark (`rgba(26, 31, 58, 0.9)`)
- **Chapter Panel**: Slightly lighter (`rgba(30, 35, 62, 0.95)`)

---

## 📐 LAYOUT STRUCTURE

### **Main Menu Layout**:
```
┌─────────────────────────────────────┐
│         [Background Image]          │
│                                     │
│    ┌─────────────────────────┐      │
│    │   [Logo/Title Area]    │      │
│    │   "Remember It!"        │      │
│    └─────────────────────────┘      │
│                                     │
│    ┌─────────────────────────┐      │
│    │   [Button Container]    │      │
│    │   [Play Button]        │      │
│    │   [Chapter Select]     │      │
│    │   [Settings]            │      │
│    │   [Exit]                │      │
│    └─────────────────────────┘      │
│                                     │
│    [Optional: Subtle Animation]     │
└─────────────────────────────────────┘
```

### **Chapter Select Layout**:
```
┌─────────────────────────────────────┐
│    [Back Button] ←                  │
│                                     │
│    ┌─────────────────────────┐      │
│    │   Chapter Select        │      │
│    └─────────────────────────┘      │
│                                     │
│    ┌──────┐  ┌──────┐              │
│    │ Ch.1 │  │ Ch.2 │              │
│    │[OPEN]│  │[LOCK]│              │
│    └──────┘  └──────┘              │
│                                     │
│    ┌──────┐  ┌──────┐              │
│    │ Ch.3 │  │ Ch.4 │              │
│    │[LOCK]│  │[LOCK]│              │
│    └──────┘  └──────┘              │
└─────────────────────────────────────┘
```

---

## 🖼️ UI ELEMENTS YANG PERLU DIBUAT

### **1. Background**
**Opsi A - Static Image**:
- Gambar kamar Nara yang redup (laptop menyala, suasana malam)
- Atau gradient dark blue ke black

**Opsi B - Animated Background**:
- Particle effect halus (seperti debu atau cahaya kecil)
- Subtle glow effect

**Opsi C - Simple Gradient**:
- Dark blue gradient (dari atas ke bawah lebih gelap)
- Minimalist, fokus ke UI

### **2. Logo/Title**
- **Text**: "Remember It!" 
- **Font**: Modern, Clean (bisa pakai font default Unity atau import font khusus)
- **Size**: Large (60-80pt)
- **Color**: Soft Blue (`#4a90e2`) dengan glow effect
- **Position**: Center-top atau center
- **Effect**: Subtle fade-in animation saat scene load

### **3. Buttons (Main Menu)**

#### **Play Button**:
- **Size**: Large (Width: 300-400px, Height: 60-80px)
- **Style**: Rounded rectangle dengan shadow
- **Text**: "PLAY" (bold, 24-28pt)
- **Icon**: Optional - play icon di kiri
- **Hover Effect**: 
  - Scale up sedikit (1.05x)
  - Brightness increase
  - Glow effect

#### **Chapter Select Button**:
- **Size**: Medium (Width: 300-400px, Height: 50-60px)
- **Text**: "CHAPTER SELECT"
- **Icon**: Optional - book/scroll icon

#### **Settings Button**:
- **Size**: Medium (Width: 300-400px, Height: 50-60px)
- **Text**: "SETTINGS"
- **Icon**: Optional - gear icon

#### **Exit Button**:
- **Size**: Small (Width: 150-200px, Height: 40-50px)
- **Text**: "EXIT"
- **Position**: Bottom-right atau di bawah button lain

### **4. Chapter Buttons (Chapter Select Panel)**
- **Layout**: Grid 2x2
- **Size**: Large square (200x200px atau 250x250px)
- **Style**: 
  - Unlocked: Soft Blue dengan border glow
  - Locked: Dark Gray dengan lock icon overlay
- **Content**:
  - Chapter number (besar, center)
  - Chapter title (kecil, bawah)
  - Status text (Unlocked/Locked)

### **5. Settings Panel**
- **Background**: Semi-transparent dark panel
- **Title**: "SETTINGS" (center-top)
- **Sliders**: 
  - Label: "Master Volume", "Music Volume", "SFX Volume"
  - Slider style: Modern, dengan fill color soft blue
- **Back Button**: Top-left atau bottom

---

## ✨ ANIMATIONS & EFFECTS

### **1. Button Hover Effects**:
- Scale: 1.05x - 1.1x
- Brightness: +20%
- Glow: Soft blue glow outline
- Transition: Smooth (0.2-0.3s)

### **2. Panel Transitions**:
- Fade in/out: Alpha 0 → 1 (0.3s)
- Slide: Slight slide dari kanan/kiri
- Scale: Slight scale up (0.95 → 1.0)

### **3. Background Effects** (Optional):
- Subtle particle system (cahaya kecil yang bergerak perlahan)
- Gradient animation (perlahan bergeser)
- Glitch effect halus (sesuai tema misterius)

### **4. Logo Animation**:
- Fade in saat scene load
- Subtle pulse/glow effect
- Optional: Typewriter effect untuk text

---

## 📝 TYPOGRAPHY

### **Font Recommendations**:
1. **Title/Logo**: 
   - Modern Sans-serif (Arial, Roboto, atau custom font)
   - Bold, Clean
   - Size: 60-80pt

2. **Buttons**:
   - Same font family
   - Semi-bold atau Bold
   - Size: 24-28pt

3. **Body Text**:
   - Regular weight
   - Size: 14-16pt
   - Line height: 1.5

### **Text Colors**:
- Primary: Off-white (`#f5f5f5`)
- Secondary: Light gray (`#b0b0b0`)
- Accent: Soft blue (`#4a90e2`)

---

## 🎯 STEP-BY-STEP SETUP DI UNITY

### **Step 1: Setup Canvas**
1. Buat Canvas baru (UI → Canvas)
2. Set Canvas Scaler:
   - UI Scale Mode: Scale With Screen Size
   - Reference Resolution: 1920x1080
   - Match: 0.5 (width/height)

### **Step 2: Background**
1. Buat Image GameObject sebagai child Canvas
2. Set Image:
   - Color: Dark blue (`#1a1f3a`)
   - Atau assign background sprite/image
3. Stretch ke full screen (Anchor: stretch-stretch)

### **Step 3: Main Menu Panel**
1. Buat Empty GameObject: "MainMenuPanel"
2. Add Image component (optional, untuk background panel)
3. Buat child objects:
   - Logo/Title (TextMeshPro)
   - Play Button
   - Chapter Select Button
   - Settings Button
   - Exit Button

### **Step 4: Buttons**
1. Untuk setiap button:
   - UI → Button
   - Set Color: Soft Blue (`#4a90e2`)
   - Add Text child: Button text
   - Add hover effect (bisa pakai script atau animator)

### **Step 5: Chapter Select Panel**
1. Buat Empty GameObject: "ChapterSelectPanel"
2. Add Image component (semi-transparent background)
3. Buat 4 Chapter Buttons dalam Grid Layout:
   - UI → Button (4x)
   - Arrange dengan Grid Layout Group
   - Set size: 200x200px atau 250x250px

### **Step 6: Settings Panel**
1. Buat Empty GameObject: "SettingsPanel"
2. Add Image component
3. Buat child:
   - Title text
   - 3 Sliders (Master, Music, SFX)
   - Back button

### **Step 7: Assign di Welcome.cs**
1. Select GameObject dengan Welcome.cs
2. Di Inspector, drag semua UI elements ke field yang sesuai:
   - mainMenuPanel
   - chapterSelectPanel
   - settingsPanel
   - Semua buttons
   - Semua sliders

---

## 🎨 VISUAL REFERENCES

### **Style Inspiration**:
- **Oxenfree** - Clean, minimalist menu dengan dark theme
- **Firewatch** - Warm but mysterious
- **Night in the Woods** - Nostalgic, hand-drawn feel
- **Celeste** - Simple, clean, modern

### **Key Visual Elements**:
- Soft glows (seperti cahaya aplikasi)
- Subtle shadows
- Clean lines
- Not too busy (fokus ke konten)

---

## ✅ CHECKLIST

### **Visual Elements**:
- [ ] Background (gradient atau image)
- [ ] Logo/Title "Remember It!"
- [ ] 4 Main buttons (Play, Chapter Select, Settings, Exit)
- [ ] Chapter Select panel dengan 4 chapter buttons
- [ ] Settings panel dengan 3 volume sliders
- [ ] Status text untuk chapter (optional)

### **Styling**:
- [ ] Color scheme sudah sesuai (dark blue theme)
- [ ] Font sudah dipilih dan konsisten
- [ ] Button hover effects sudah ada
- [ ] Panel transitions sudah smooth
- [ ] Locked chapter buttons sudah berbeda style

### **Functionality**:
- [ ] Semua UI elements sudah di-assign di Welcome.cs
- [ ] Buttons sudah connected dan bekerja
- [ ] Sliders sudah connected dan bekerja
- [ ] Panel show/hide sudah bekerja

---

## 💡 TIPS & TRICKS

1. **Konsistensi**: Gunakan color palette yang sama di semua UI
2. **Spacing**: Beri cukup spacing antar elemen (tidak terlalu rapat)
3. **Hierarchy**: Elemen penting (Play button) lebih besar dan menonjol
4. **Feedback**: Pastikan ada visual feedback saat hover/click
5. **Performance**: Jangan terlalu banyak particle/effect yang berat
6. **Accessibility**: Pastikan text readable (contrast cukup)

---

## 🚀 QUICK START TEMPLATE

Jika ingin cepat, bisa pakai template ini:

1. **Background**: Solid color dark blue (`#1a1f3a`)
2. **Title**: TextMeshPro "Remember It!" center, size 72, color soft blue
3. **Buttons**: 4 buttons vertikal, center, spacing 20px
4. **Style**: Rounded rectangle, soft blue fill, white text
5. **Hover**: Scale 1.1x, brightness +30%

Ini akan memberikan base yang bagus dan bisa di-refine lebih lanjut!

---

**Last Updated**: 2025-01-21

