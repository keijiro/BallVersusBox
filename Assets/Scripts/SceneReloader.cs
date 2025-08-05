using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

sealed class SceneReloader : MonoBehaviour
{
    async Awaitable Start()
    {
        Application.targetFrameRate = 60;

        while (!Pointer.current.press.wasReleasedThisFrame)
            await Awaitable.NextFrameAsync();

        await Awaitable.NextFrameAsync();

        SceneManager.LoadScene(0);
    }
}
