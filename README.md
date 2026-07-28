# Cybersecurity VR Game (Scripts)

> C# script collection for PASCL Lab's VR cybersecurity-training game, including XR movement, interactables, and an in-VR ChatGPT tutor.

## Overview

This repository holds the C# `Scripts/` portion of PASCL Lab's Cybersecurity VR Game, a Unity XR project that teaches cybersecurity concepts inside an immersive virtual environment. The scripts cover VR locomotion, XR Interaction Toolkit interactables (doors, phone, generic interactors), procedural room construction, and an in-VR chat interface backed by the OpenAI Chat Completions API for a conversational tutor experience. This repo is intentionally a script-only snapshot of the larger Unity project; the scenes, prefabs, and binary assets live elsewhere and are required to actually run the game.

## Features

- VR locomotion via `VRMovement` (XR Input thumbstick move + snap/smooth turn, gravity)
- XR Interaction Toolkit-based interactables: `DoorController`, `PhoneInteractable`, `CombinedInteractor`, and the `IInteractable` interface
- Procedural room walls via `AutoWallBuilder` editor utility
- In-VR chat UI (`ChatUIManager`) with TextMeshPro, spatial keyboard, and scrollable message history
- OpenAI Chat Completions integration (`ChatService`, `ChatRequest`, `ChatResponse`, `ChatHistory`, `ChatMessage`, `PromptConfig`)

## Tech Stack

- Unity (XR project) with C#
- XR Interaction Toolkit (including the Spatial Keyboard sample)
- Unity XR Input (`UnityEngine.XR`)
- TextMeshPro for UI
- UnityWebRequest for HTTP calls
- OpenAI Chat Completions API

## Getting Started

### Prerequisites

- A full Unity project (scenes, prefabs, XR rig) that consumes these scripts; this repository contains the `Scripts/` folder only
- Unity with the XR Interaction Toolkit package and the Spatial Keyboard sample installed
- An OpenAI API key for the in-VR chat tutor
- VR hardware compatible with Unity XR (Meta Quest, Valve Index, etc.)

### Installation

```bash
git clone https://github.com/PASCL-Lab/Cybersecurity--VR-game.git
```

Copy or symlink the `Scripts/` directory into your Unity project's `Assets/` folder (for example, `Assets/Scripts/`). Open the host Unity project in Unity Hub; the scripts will be compiled by the Editor on import. Wire the script components onto your XR rig, doors, phone, and chat-UI GameObjects in the Inspector.

### Configuration

Set the OpenAI API key on the `ChatService` component (`apiKey` field) in the Inspector, or load it from a secure source at runtime. The default endpoint is `https://api.openai.com/v1/chat/completions`.

### Running / Usage

Because this repository ships only scripts, there is no standalone build command. Open the host Unity VR project, enter Play mode with a connected headset (or use XR Device Simulator), point at the phone interactable to open the chat panel, and type a message via the spatial keyboard to converse with the tutor.

## Project Structure

```
.
└── Scripts/
    ├── VRMovement.cs            # XR thumbstick locomotion + turning + gravity
    ├── DoorController.cs        # Door open/close interactable
    ├── PhoneInteractable.cs     # XR interactable that opens the chat UI
    ├── CombinedInteractor.cs    # Combined ray/direct XR interactor helper
    ├── IInteractable.cs         # Shared interactable interface
    ├── AutoWallBuilder.cs       # Editor utility for procedurally building room walls
    ├── ChatUIManager.cs         # In-VR chat panel, input field, and scroll handling
    └── Chat_Scripts/            # OpenAI chat client (Service, Request, Response, History, Message, PromptConfig)
```

## License

This project is the intellectual property of **PASCL Lab**. All rights reserved.

Unauthorized copying, distribution, modification, or use of this codebase, in whole or in part, is strictly prohibited without prior written permission from PASCL Lab.

© 2026 PASCL Lab. All rights reserved.
