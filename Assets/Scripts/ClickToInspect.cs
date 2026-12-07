using UnityEngine;

public class ClickToInspect : MonoBehaviour
{
   public InteractionManager manager;

   private void OnMouseDown()
   {
    manager.EnterInspection();
   }
}
