# Changelog
All notable changes to this package will be documented in this file.

## [0.3.2] - 18/07/2025

**Added**
### new Label Filter system 
- Eye and Mouth clips now both feature quick expression pickers with previews for quick selection instead of having to select the appropriate Asset manually through native Asset Selection Window.
- MouthAnimator and EyeAnimator now must provide a Asset Label for filtering which assets should be useable with this character.
- New attribute AssetPicker to denote the above for FaceToons Editors.

**QOL**
- Consolidating UI and Custom Editors for various clip types.

**Bugfixes**
- Eye/Mouth Animator state is now properly reset when you stop editing/exit the timeline. No changes should linger from played sessions in the editor.
- Fix exceptions caused by empty binding in the timeline
- Scene no longer gets dirty due to timeline changes


## [0.3.1] - 02/03/2025
**Added**
- Multi-Camera and Split-Screen support for MouthAnimatorDouble both in-editor and in-game for SRP-enabled projects.
- Mouth Shader Emission Control

## [0.3.0] - 07/02/2025
**Added**
- New Expression Picker feature for Mouth clips
- Eye Covers now use 0-1 float range instead of int indexing, allowing you to reuse animations between characters with arbitrary amount of cover frames.
- Timeline Clips now contain icons and better coloring for visibility and navigation
- EyeStates updated to reflect new EyeCover 0-1 mapping
- EyeAnimators API updated to reflect new EyeCover 0-1 mapping
- New required API for MouthAnimatorBase implementations

**QOL**
- Shader default sampling method removed for iris to allow for custom filtering (such as point filtering). This is more flexible as long as user does not modify wrap/clamp settings by accident.
- Samples updated
- Eye Cover value in Timeline clips are now 0-1 sliders. Override options have been changed to a tickbox instead of having to manually input '-1'

**Bugfixes**
- Minor Timeline bugfixes


## [0.2.3] - 14/01/2025
**Added**
- New Sample EyeCover Frames
- Added the ability to remove already generated TextureArrays from FrameCollections

**Bugfixes**
- EyeCoverFrame assets generated using batch context menu tool now have properly referenced textures.

## [0.2.2] - 08/12/2024
**Added**
- Shader now supports iris tint, allowing you to tint iris separately from the inner eye color (below iris).

**QOL**
- Added docs links to eye frames
- Shader constants moved into static class
- Initial EyeAnimator Sets are applied on awake.
- Iris sampling no longer happens inside the subgraph to allow for more creative control when authoring custom eye shaders.

**Bugfixes**
- Eye shader skin color now does not tint the iris


## [0.2.1] - 01/12/2024
**Bugfixes**
- Fixed texture to frame context menu which always created base class assets instead of desired type.

**Added**
- New state type which allows simple repeating keyframe animations for both gameplay and timeline clips.
- Sample assets for the new state in the Sample folder.

## [0.2.0] - 20/11/2024
**Performance Improvements**
- EyeAnimator now has no code running in Update. Updates are on-demand. (Reduces 0.8ms when running 350+ instacnes).
- MouthAnimatorDouble refresh in edit-mode is now opt-in. You can enable it in the component inspector. 
- When MouthAnimatorDouble editor update is disabled, it is only updated when gizmosSelected or during timeline updates. 
- Added ForceUpdate() to MouthAnimatorBase. When called, this method should force update of the MouthAnimator properties. For MouthAnimatorDouble, this updates and applies camera-relative logic for the current frame.

**QOL**
- Frames can now be batch-created directly from textures by right-clicking textures and going to 'Create/Gasimo/FaceToons/Convert Selected Textures to Frames/...' (Option is grayed out when no textures are selected)
- Scripts now organized under Gasimo/FaceToons component menu.
- Scripts now have documentation links available from inspector.

**EyeStateRandom Changes**
- Added BlinkAnimationSpeed, ClosedEyeHoldTime to control blink animation timing.
- Added BlinkType to control frame timing/which frames are transitioned:
    1) Smooth: Linearly transitions by going over each frame from open to close.
    2) Cartoony: Uses only first 2 and last 2 frames, skipping all other inbetweens. This is often used in 2D animation.
    3) No Transition: Uses only open and close frames. No inbetweens are used.

**Shader**
- Moved eye shader layering code to a subgraph to be easily reused in custom shaders without copying/modifying source.

**Fixed**
- Fixed MouthAnimatorDouble throwing exceptions when created without IMouthRenderer.


## [0.1.0] - 24/10/2024
**Major Timeline changes**
- Changed mixing and blending behaviour, allowing to blend more properties when intersecting clips
- Improved importance and weight sampling for layered tracks
- Added/Improved 'ignore' values for timeline clips which are now properly ignored in Timeline weights calculation.
- Shader fix: Left eye UV clamping, Iris rotation
- Some Gizmos and editor scripts changed
- LipSync is now part of Editor Preferences and can be spawned from LipSync clip.


## [0.0.1] - 08/10/2024
- Init