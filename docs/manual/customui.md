---
_layout: landing
---

# (Optional) Implementing Custom UI
### Option 1: Use InteractaUICore as base
1) Inherit from `InteractaUICore`

```csharp
public class InteractaUI : InteractaUICore<FirstPersonController>
{

}
```

2) In Editor, assign exposed references:

![Package Manager](../images/Screens/UI.png)

- `Reticle` - Dot which will hover above selected interactable objects.
- `Description` - TextMeshPro which will be used to show Interact hints.
- `Interacta` - Interacta instance to be used.
- `Player` - Player to be used.

3) Important: Ensure your reticle `RectTransform` is setup to anchor to screen center

### Option 2: Make your own UI from scratch
Note that InteractaCore functions independently, so you're not required to use our UI code. However, it's recommended to review our UI code for insights on translating world coordinates to screen space and utilizing all features Interacta has to offer.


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