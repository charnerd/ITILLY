using System;
using UnityEngine;

// Shared start/finish logic for minigames (photo, salsa, and anything you add later).
// A minigame locks player movement, runs its own UI, then reports how much attraction it earned.
public abstract class MinigameBase : MonoBehaviour
{
    public static bool AnyRunning { get; private set; }   // LevelManager pauses the level timer while true

    public bool IsRunning { get; private set; }

    private Action<int> onFinished;
    private PlayerMovement playerMovement;
    protected int startFrame;

    public void Begin(Action<int> onComplete = null)
    {
        if (IsRunning || AnyRunning) return;

        onFinished = onComplete;
        IsRunning = true;
        AnyRunning = true;
        startFrame = Time.frameCount;

        playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (playerMovement != null) playerMovement.DisableMovement();

        OnBegin();
    }

    // Set up UI and start the game here.
    protected abstract void OnBegin();

    // Call this from the minigame when it's over.
    protected void Finish(int attractionEarned)
    {
        if (!IsRunning) return;

        IsRunning = false;
        AnyRunning = false;
        if (playerMovement != null) playerMovement.EnableMovement();

        AttractionMeter.Change(attractionEarned, GetType().Name);
        onFinished?.Invoke(attractionEarned);
        onFinished = null;
    }

    // True for one frame after the minigame opened, so the E press that started it is ignored.
    protected bool IsFirstFrame()
    {
        return Time.frameCount == startFrame;
    }

    protected virtual void OnDisable()
    {
        // Safety: if the scene unloads mid-game, don't leave the static flag stuck on.
        if (IsRunning) AnyRunning = false;
    }
}
