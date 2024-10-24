namespace Gasimo.FaceToons.Mouth.Rhubarb
{
    /// <summary>
    /// Rhubarb Keyframe data container.
    /// </summary>
    /// <remarks>
    /// Credit: <see cref="https://github.com/gilescoope/rhubarb-timeline"/>
    /// Licensed under MIT License.
    /// </remarks>
    public class RhubarbKeyframe
    {
        public int frame;
        public RhubarbMouthShapes phoneme;

        public bool Deserialize(string text)
        {
            string[] parts = text.Split("\t"[0]);
            if (parts.Length == 2)
            {
                frame = Rhubarb.StringToFrame(parts[0]);
                phoneme = Rhubarb.GetPhonemeType(parts[1]);
                return true;
            }

            return false;
        }

        public string Serialize()
        {
            return Rhubarb.FrameToString(frame) + "\t" + Rhubarb.GetPhonemeName(phoneme);
        }
    }
}