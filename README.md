# WPF Overlay Glow Demo

A lightweight WPF (.NET 8) desktop application that displays a transparent, always-on-top overlay window containing a microphone icon with a looping glowing animation using Lottie (WebView2).

The overlay is frameless, draggable by mouse, and designed to run as a standalone application without external runtime dependencies.

---

##  Features

- Always-on-top transparent overlay window
- Frameless UI with no taskbar icon
- Smooth Lottie glow animation rendered using WebView2
- SVG microphone icon centered in the overlay
- Mouse drag support (click and drag anywhere on the overlay)
- Optional edge snap behavior
- Local asset loading (no CDN or external internet dependency)
- Built using modern .NET 8 and C# 12

---

## 🛠️ Tech Stack

- .NET 8 (WPF)
- C# 12
- Microsoft WebView2
- Lottie-web (local JavaScript)
- HTML / CSS / JavaScript

---

##  How to Build and Run

### Prerequisites
- Windows 10 / 11
- Visual Studio 2022 or later
- .NET 8 SDK
- Microsoft Edge WebView2 Runtime (usually preinstalled on Windows)

### Steps
1. Open the solution in Visual Studio.
2. Restore NuGet packages.
3. Build the solution.
4. Run the project.

The overlay window will appear on the screen automatically.

---

##  Usage

- Drag the overlay using the mouse to reposition it.
- The glow animation plays automatically on startup.
- (Optional) Animation can be controlled programmatically if required.

---

##  Project Structure

/Assets
index.html
lottie.min.js
overlay-glow.json
mic-icon.svg

/MainWindow.xaml
/MainWindow.xaml.cs
/OverlayGlow.csproj



##  Packaging

- All assets are copied locally to the output folder.
- No external CDN or internet connection is required.
- Application can be distributed as a standalone executable.


