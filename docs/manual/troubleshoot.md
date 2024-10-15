---
_layout: landing
---
# Troubleshooting
### Interactable does not show up when looked at
- Ensure the GameObject has a component which inherits `IInteractable`
- Check that the GameObject is on `Interactable` layer (as setup on your Interacta instance) and contains a collider
- Check in editor for occluder colliders. Those are visible in the debug section of Interacta component and are visualized in gizmos.
- If Interacta component shows the Interactable in its fields, check that `InteractaUI` is set up properly.

### Interact Reticle Position is wrong / does not show up
- Make sure the `RectTransform` is setup with align on center (double check with demo scene)

### There are no interacta components available in editor

- Import the Sample Demo Scene or Create concrete implementation.