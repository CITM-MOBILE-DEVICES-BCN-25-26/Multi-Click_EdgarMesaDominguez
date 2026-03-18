////////////////////////////////////
/////// Edgar Mesa Domínguez ///////
////////////////////////////////////

La escena a probar se llama SampleScene y se puede encontrar en la carpeta de Scenes. Así mismo, el scritp que maneja todo se encuentra dentro de la carpeta scripts, llamado StateManagement.cs.

El script StateManagement.cs maneja los siguientes estados:

- IDLE: Estado inicial.
- WAITING_FOR_DOUBLE_CLICK: Espera por un doble click.
- WAITING_LONG_CLICK: Espera por una pulsación larga.

Los thresholds configurados son:
- DubleClickTime: 0.5 segundos.
- longClickTime: 1 segundo.

Los dos se pueden modificar desde el inspector, en el objeto Button.

Gracias a la interfaz IPointerDownHandler (vista en la documentación de Unity aquí: https://docs.unity3d.com/2018.2/Documentation/ScriptReference/EventSystems.IPointerDownHandler.html) he definido dos métodos que representan el estado del botón.

OnPointerDown: Se ejecuta cuando el usuario presiona el botón.
- Primero ejecuta el CancellAll() para cancelar cualquier UniTask que se esté ejecutando. Además crea uno nuevo.
- Se incrementa el contador de clicks.
- Se cambia al estado WAITING_LONG_CLICK.
- Se inicia un UniTask que espera por el tiempo configurado en longClickTime. Si el tiempo termina sin ser cancelado, se ejecuta el código que imprime "Pulsación larga". Si se cancela, va al catch que no hace nada.

OnPointerUp: Se ejecuta cuando el usuario suelta el botón.
- Si el estado está en IDLE, no hace nada. Esto ayuda a evitar pulsaciones indeseadas, como por ejemplo que después de una pulsación larga, printee "Un click solo".
- Se cancela el UniTask que espera por el tiempo configurado en longClickTime.
- Se cambia al estado WAITING_FOR_DOUBLE_CLICK.
- Se inicia un UniTask que espera por el tiempo configurado en doubleClickTime.
- Si el UniTask termina sin ser cancelado, si clickCounter es 2, printea "Doble Click", si es mayor a 2, reinicia el estado y el contador, si es 1, printea "Un click solo" y reinicia el estado y el contador. Si se cancela, va al catch que no hace nada también.

La función CancellAll() (explicado anteriormente) se encarga de cancelar cualquier UniTask que se esté ejecutando y crea uno nuevo. Esto es necesario para evitar que los UniTasks se ejecuten al mismo tiempo.

La función ResetState() ejecuta un CancellAll() y resetea el contador de clicks a 0 y el estado a IDLE.

Otra documentación visualizada para el ejercicio:
- CancellationTokenSource: https://learn.microsoft.com/es-es/dotnet/api/system.threading.cancellationtokensource?view=net-8.0
- TimeSpan: https://learn.microsoft.com/es-es/dotnet/api/system.timespan?view=net-8.0