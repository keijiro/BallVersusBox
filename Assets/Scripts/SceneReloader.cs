using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

sealed class SceneReloader : MonoBehaviour
{
    async Awaitable Start()
    {
        while (!Mouse.current.leftButton.wasReleasedThisFrame)
            await Awaitable.NextFrameAsync();

        await Awaitable.NextFrameAsync();
        SceneManager.LoadScene(0);
    }
}
