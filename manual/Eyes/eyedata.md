# Frames/Collection Assets     

The Eye shader consists of three layers: the Iris, the Emblem and Cover. Each one requires its own Frame Asset file which links to the texture. For info about [Frames](../../Getting%20Started/concepts.md#frame), [Collections]((../../Getting%20Started/concepts.md#Collection)) and [Sets]((../../Getting%20Started/concepts.md#Set)) see the [Basic Concepts of FaceToons]((../../Getting%20Started/concepts.md)) page.


![Diagram](../../images/DiagramLayering.png)

## Eye Iris Frame Asset
Contains a single texture for the eye iris.


## Eye Emblem Frame Asset
Contains a single texture placed on top of iris.

## Eye Cover Frame Asset
Contains a single texture which will be placed on top of the eye. Commonly used for Eyelids.

## Eye Cover Collection
Contains a list of Eye Cover Frames. Frame 0 should be most open and last frame should be most closed eye frame.