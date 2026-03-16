using UnityEngine;

public abstract class ItemTrigger : MonoBehaviour
{
    public abstract string GetItemName { get;}
    public enum ItemType
    {
        GET,
        INVESTIGATE,
        DOOR,
        HEADGEAR,
        EYEWALL,
    }
    public abstract ItemType GetItemType { get; }
    public abstract bool isActive { get; }
    public abstract void SearchAction();
    public virtual void SubmitAction() { }
    public virtual void CancelAction() { }
}
