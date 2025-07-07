# VR Training Core

## Overview

**VR Training Core** is a modular Unity package designed to provide a robust foundation for building immersive VR training and assessment experiences. It offers a flexible, extensible architecture for defining, sequencing, and managing training tasks, user feedback, and training/exam modes.

## Features

- **Task System:**
  - Abstract, event-driven task base class (`AbstractTask`) for all training steps.
  - Support for both success and failure flows, with customizable feedback and completion logic.
  - Consistent task lifecycle: start, complete, fail, reset.

- **Feedback System:**
  - `IFeedback` interface and `SimpleFeedbackManager` implementation for UI, audio, and haptic feedback.
  - Feedback is synchronized with task flow, ensuring users have time to read messages before progressing.

- **Highlighting:**
  - `Highlightable` component for visual cues (including pulsing and outline effects) to guide user attention.

- **Training/Exam Modes:**
  - `ITrainingModeProvider` and `SimpleTrainingModeProvider` for switching between training and exam logic.
  - Mode affects feedback, hints, and retry permissions.

- **Modular Structure:**
  - `IModule` and `SimpleTrainingModule` for grouping and sequencing tasks.
  - `TaskManager` for orchestrating modules, tasks, and feedback.

## Key Scripts

- **AbstractTask**: Base class for all tasks. Handles completion, failure, feedback, and highlight logic. Allows per-task customization of success/failure messages.
- **SimpleFeedbackManager**: Manages UI, audio, and haptic feedback. Ensures feedback is shown and faded out before progressing.
- **Highlightable**: Component for objects that can be visually highlighted or outlined during tasks.
- **SimpleTrainingModeProvider**: Controls current mode (training/exam), hint visibility, and retry logic.
- **SimpleTrainingModule**: Groups tasks into modules for sequential or logical progression.
- **TaskManager**: Central controller for task/module flow, feedback, and mode management.

## Usage

1. **Define Tasks:** Inherit from `AbstractTask` and implement your training steps. Set `successMessage` and `failMessage` as needed.
2. **Set Up Feedback:** Use `SimpleFeedbackManager` for user feedback. Connect it to your UI and audio/haptic systems.
3. **Highlight Objects:** Add `Highlightable` to objects that need visual cues.
4. **Configure Modes:** Use `SimpleTrainingModeProvider` to switch between training and exam logic.
5. **Organize Modules:** Group tasks with `SimpleTrainingModule` and manage flow with `TaskManager`.

## Best Practices

- Keep all core logic in the package for reusability and maintainability.
- Use the provided interfaces for extensibility.
- Synchronize feedback and task flow to ensure a smooth user experience.
- Use highlighting and feedback to guide users, especially in training mode.

## Example Structure

```
Packages/
  vr-training-core/
    Runtime/
      Tasks/
        AbstractTask.cs
      Feedback/
        IFeedback.cs
        SimpleFeedbackManager.cs
      Highlight/
        Highlightable.cs
      Modes/
        ITrainingModeProvider.cs
        SimpleTrainingModeProvider.cs
      Modules/
        IModule.cs
        SimpleTrainingModule.cs
      Managers/
        TaskManager.cs
```

## License

MIT (or your chosen license)

---
For more information, see the code comments and individual script documentation.