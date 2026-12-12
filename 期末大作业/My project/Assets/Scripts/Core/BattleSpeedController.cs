using UnityEngine;

namespace SugarDefense.Core
{
    public sealed class BattleSpeedController
    {
        private float resumeScale = 1f;
        private bool paused;

        public float ResumeScale => resumeScale;
        public bool IsPaused => paused;

        public float Reset()
        {
            resumeScale = 1f;
            paused = false;
            return resumeScale;
        }

        public float TogglePause()
        {
            paused = !paused;
            return paused ? 0f : resumeScale;
        }

        public float ToggleSpeed()
        {
            resumeScale = Mathf.Approximately(resumeScale, 2f) ? 1f : 2f;
            return paused ? 0f : resumeScale;
        }
    }
}
