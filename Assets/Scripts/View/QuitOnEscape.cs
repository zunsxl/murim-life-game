using System;
using UnityEngine;
using UnityEngine.InputSystem;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Murim.View
{
    /// <summary>
    /// Exits the application (or stops Play mode in the Editor) when Escape is pressed.
    /// </summary>
    public sealed class QuitOnEscape : MonoBehaviour
    {
        private Action _quitAction = DefaultQuit;

        /// <summary>
        /// Replaces the callback invoked when Escape is pressed; passing <c>null</c> restores the default quit behavior.
        /// </summary>
        public void SetQuitAction(Action quitAction)
        {
            _quitAction = quitAction ?? DefaultQuit;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                _quitAction?.Invoke();
            }
        }

        private static void DefaultQuit()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
