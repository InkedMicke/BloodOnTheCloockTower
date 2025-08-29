
using UnityEngine;

namespace BOTC.Grimoire
{
    public class ForceLandscape : MonoBehaviour
    {
        void Start()
        {
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Application.targetFrameRate = 60;
        }
    }
}
