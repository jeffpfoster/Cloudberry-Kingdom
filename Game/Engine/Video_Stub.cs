using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Media;

namespace CloudberryKingdom
{
    class XnaVideo
    {
        public static bool IsPlaying { get { return false; } }
        public static void Pause() { }
        public static void Resume() { }
        public static bool Playing = false;
        public static void StartVideo_CanSkipIfWatched(string MovieName) { }
        public static void StartVideo_CanSkipIfWatched_OrCanSkipAfterXseconds(string MovieName, float LengthUntilCanSkip) { }
        public static void StartVideo(string MovieName, bool CanSkipVideo, float LengthUntilCanSkip) { }
        public static bool Draw() { return false; }
        public static void Finish() { }
    }
}
