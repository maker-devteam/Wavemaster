<div align="center">
  <h1 align="center">Wavemaster</h1>
  <p align="center">
    <strong>A Modern Windows Desktop Application for Audio & Video Recording and Editing</strong>
  </p>
  <p align="center">
    <a href="#-features">Features</a> •
    <a href="#-modes">Modes</a> •
    <a href="#-download--installation">Download</a> •
    <a href="#-localization">Languages</a> •
    <a href="#-license">License</a>
  </p>
  <p align="center">
    <img src="https://img.shields.io/badge/Platform-Windows%2010%2F11-blue?style=flat-square" alt="Platform">
    <img src="https://img.shields.io/badge/.NET-8.0-purple?style=flat-square" alt=".NET">
    <img src="https://img.shields.io/badge/License-MIT-green?style=flat-square" alt="License">
  </p>
</div>

---

## 🌟 Overview

**Wavemaster** is a feature-rich, lightweight, and modern Windows desktop application designed for seamless audio recording, screen video capturing, and precise audio editing. Built with a bright, clean modern UI, it caters to both casual users who need quick recording tools and power users who require waveform editing capabilities.

---

## 🚀 Features

- **Audio Recording**: Capture microphone input or system audio (loopback) with support for multiple formats:
  - **FLAC** (Lossless high quality)
  - **WAV** (Uncompressed linear PCM)
  - **MP3** (Standard compressed audio)
- **Video Screen Capture**: Record your desktop activity smoothly in **MP4** format.
- **Dual Mode Interface**: Easily switch between a clean **Normal Mode** for fast recording and an **Advanced Mode** for deep editing.
- **Multilingual Support**: Fully localized in **English** and **Japanese** (日本語).
- **Flexible Distribution**: Available as both an **Installer version** and a **Portable ZIP version**.

---

## 📱 Modes

### 1. Normal Mode (通常モード)
Designed for simplicity and speed. With a single click, you can start or stop audio recording (with your choice of FLAC, WAV, or MP3) or trigger an MP4 screen video capture instantly.

### 2. Advanced Mode (高度モード - Edit)
Inspired by professional audio editors like Audacity:
- Import audio files (`.flac`, `.wav`, `.mp3`)
- Interactive waveform visualizer
- Play, Pause, and precise Range Cutting (Edit)
- Export edited audio to various formats

---

## 📥 Download & Installation

You can download the latest release directly from the [GitHub Releases](../../releases) page.

- **Installer Version**: Run `Wavemaster_Setup_vX.X.X.exe` to install the app onto your system with automatic desktop shortcuts.
- **Portable Version**: Extract `Wavemaster-Portable-vX.X.X.zip` anywhere on your PC and run `Wavemaster.exe` instantly (includes `ffmpeg.exe`).

---

## 🌐 Localization (多言語対応)

Wavemaster supports dynamic language switching based on your system preferences or settings:
- 🇺🇸 **English** (Default)
- 🇯🇵 **Japanese** (日本語)

---

## 🛠️ Tech Stack

- **Framework**: C# / .NET 8.0 (WPF)
- **Multimedia Engine**: NAudio, FFmpeg (for MP4 capture & advanced encoding)
- **UI Design**: Modern Light Theme (Tailwind-inspired aesthetics)

---

## 📄 License

This project is open-source and available under the [MIT License](LICENSE).
