# Authoring the Model

1. **Create the right eye**: Start by creating a smooth surface for the right eye, avoiding deformations. Ensure the UVs are properly set.
2. **Create the left eye**: Mirror the right eye to create the left eye. FaceToons assumes that the left eye's UVs are identical but mirrored compared to the right eye.
3. **Vertex coloring**: Paint the left eye's surface with a red vertex color channel value of 1. This tells FaceToons to unflip the iris and eye texture UVs for the left eye.