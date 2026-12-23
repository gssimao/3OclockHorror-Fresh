using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using System;

public class GameActionTrigger : MonoBehaviour
{
    public List<GameActions> defaultAction;
    public List<GameActions> exitActions;
    public bool bAutoTrigger;
    private UniversalControls uControls;
    int playerOverlap;
    bool interactSubscribed;

    public static Action TriggerActive = delegate { };
    public static Action TriggerInactive = delegate { };

    private void Awake()
    {
        EnsureControls();
    }

    private void OnDisable()
    {
        ReleasePlayer();
        if (uControls != null)
            uControls.Disable();
    }

    private void OnEnable()
    {
        EnsureControls();
    }

    private void OnDestroy()
    {
        ReleasePlayer();
        if (uControls != null)
        {
            uControls.Disable();
            uControls.Dispose();
            uControls = null;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsPlayerCollider(collision))
            return;

        playerOverlap++;
        if (playerOverlap > 1)
            return;

        TriggerActive();
        if (bAutoTrigger)
            Execute();
        else
            SubscribeInteract();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!IsPlayerCollider(collision) || playerOverlap <= 0)
            return;

        playerOverlap--;
        if (playerOverlap > 0)
            return;

        TriggerInactive();
        UnsubscribeInteract();
        if (exitActions.Count != 0)
        {
            ExecuteExit();
        }
    }

    void EnsureControls()
    {
        if (uControls == null)
            uControls = new UniversalControls();
        uControls.Enable();
    }

    void SubscribeInteract()
    {
        EnsureControls();
        if (interactSubscribed)
            return;
        uControls.Player.Interact.started += Execute;
        interactSubscribed = true;
    }

    void UnsubscribeInteract()
    {
        if (interactSubscribed && uControls != null)
        {
            uControls.Player.Interact.started -= Execute;
            interactSubscribed = false;
        }
    }

    void ReleasePlayer()
    {
        if (playerOverlap > 0)
        {
            playerOverlap = 0;
            TriggerInactive();
        }
        UnsubscribeInteract();
    }

    static bool IsPlayerCollider(Collider2D collision)
    {
        if (collision == null)
            return false;
        if (collision.CompareTag("Player"))
            return true;
        return collision.GetComponentInParent<PlayerMovement>() != null;
    }

    private void Execute(InputAction.CallbackContext c)
    {
        StartCoroutine(nameof(TriggerAction));
    }
    public void Execute()
    {
        StartCoroutine(nameof(TriggerAction));
    }
    public void ExecuteExit()
    {
        StartCoroutine(nameof(TriggerExitAction));
    }
    IEnumerator TriggerAction()
    {
        for (int x = 0; x < defaultAction.Count; x++)
        {
            yield return new WaitForSeconds(defaultAction[x].delay);
            defaultAction[x].Action();
        }
    }
    IEnumerator TriggerExitAction()
    {
        for (int x = 0; x < exitActions.Count; x++)
        {
            yield return new WaitForSeconds(exitActions[x].delay);
            exitActions[x].Action();
        }
    }
}
