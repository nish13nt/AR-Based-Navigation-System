# 🧭 AR-Based Indoor Navigation System

## 📌 Overview
The **AR-Based Indoor Navigation System** is designed to assist users in navigating complex indoor environments such as **railway stations, airports, and malls** using **Augmented Reality (AR)**.  
The system provides **step-by-step navigation guidance** through visual AR overlays and uses **QR codes** to determine and update the user's position during navigation.

Since capturing accurate dimensions of real-world public venues was not feasible, the prototype was developed and tested in a **department and flat setup**. This environment allowed controlled validation of AR navigation, positional updates, and route accuracy.

---

## ⚙️ Technologies & Tools
- **AR Engine:** Unity (AR Foundation, ARCore)
- **Algorithm:** A* (A-star) Pathfinding
- **Backend:** Firebase
- **Supporting Tools:** Flutter (UI), Visual Studio, Git, Git LFS

---

## 🚀 Features
- AR-based **step-by-step directional guidance**
- **QR code tracking** for position updates
- **Optimized path calculation** using the A* algorithm
- **Modular backend** for scalability and environment adaptability
- **Prototype tested** in controlled indoor spaces for stability and accuracy

---

## 🧩 System Architecture
1. **Path Calculation:**  
   A* algorithm computes the shortest path between source and destination nodes.

2. **AR Overlay Rendering:**  
   Unity generates directional AR cues (arrows, markers) on top of the live camera feed.

3. **Position Update:**  
   QR codes act as navigation checkpoints to update the user’s current location.

4. **Map Logic:**  
   Currently uses a hardcoded map structure; future versions will support dynamic maps.

---

## 🧠 Outcome
- Successfully demonstrated **AR-based indoor navigation** in a prototype setup.  
- Validated pathfinding accuracy and AR overlay stability.  
- Identified drift issues and initiated work on improving positional correction.  

---

## 🔮 Future Scope
- Integration with **BLE beacons** or **Wi-Fi triangulation** for higher real-world accuracy.  
- Implementation of **dynamic map generation** for flexible space mapping.  
- Addition of **voice-based guidance** and **accessibility features**.  
- **Drift correction** through sensor fusion and visual localization.  

---

## 📂 Project Status
**Current Stage:** Working prototype under optimization and testing.  
**Category:** Augmented Reality | Indoor Navigation | Pathfinding Systems  

