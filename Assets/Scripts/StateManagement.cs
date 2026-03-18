using System;
using UnityEngine;
using Cysharp.Threading.Tasks;
using UnityEngine.InputSystem;
using System.Threading;
using UnityEngine.EventSystems;

enum States
{
    IDLE,
    WAITING_FOR_DOUBLE_CLICK,
    WAITING_LONG_CLICK
}

public class StateManagement : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private float timeClicked = 0;
    private int clickCounter = 0;
    private States state = States.IDLE;
    private CancellationTokenSource cancellationTokenSource;

    [SerializeField] 
    private float doubleClickTime = 0.5f;

    [SerializeField] 
    private float longClickTime = 1f;

    public async void OnPointerDown(PointerEventData eventData)
    {
        CancellAll();
        
        clickCounter++;
        state = States.WAITING_LONG_CLICK;

        try
        {
            if(state == States.WAITING_LONG_CLICK)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(longClickTime), cancellationToken: cancellationTokenSource.Token);
                Debug.Log("Caso B: Pulsacion larga.");
                ResetState();
            }
        }   
        catch (OperationCanceledException)
        {

        }

    }

    public async void OnPointerUp(PointerEventData eventData)
    {
        if (state == States.IDLE)
        {
            return;
        }

        CancellAll();
        state = States.WAITING_FOR_DOUBLE_CLICK;

        try
        {
            await UniTask.Delay(TimeSpan.FromSeconds(doubleClickTime), cancellationToken: cancellationTokenSource.Token);
            if(state == States.WAITING_FOR_DOUBLE_CLICK)
            {
                if (clickCounter == 2)
                {
                    Debug.Log("Caso C: Doble Click.");
                    ResetState();
                }
                else if (clickCounter > 2)
                {
                    ResetState();
                }
                else
                {
                    Debug.Log("Caso A: Un click solo.");
                    ResetState();
                }
                clickCounter = 0;
                state = States.IDLE;
            }
        }
        catch (OperationCanceledException)
        {

        }
    }

   private void CancellAll()
   {
        cancellationTokenSource?.Cancel();
        cancellationTokenSource = new CancellationTokenSource();
   }

   private void ResetState()
   {
        CancellAll();
        clickCounter = 0;
        state = States.IDLE;
   }
}
