using UnityEngine.Events;

public static class FieldEvents
{
    public static UnityEvent<string, object> OnUpdateFieldValue = new UnityEvent<string, object>();
}