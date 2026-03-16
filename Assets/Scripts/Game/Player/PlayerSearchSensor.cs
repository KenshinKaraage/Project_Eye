using UnityEngine;
using System.Linq;
using System;

public class PlayerSearchSensor : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    private Action<ItemTrigger> sensorAction;
    private Action nonSensorAction;
    private ItemTrigger currentItem;
    public ItemTrigger CurrentItem => currentItem;

    private void Update()
    {
        RaycastHit[] raycastHits = Physics.RaycastAll(cameraTransform.position, cameraTransform.forward, 5);
        ItemTrigger[] itemTriggers = raycastHits.Select(x => x.collider.gameObject.GetComponent<ItemTrigger>()).Where(x => x != null).Where(x => x.isActive).ToArray();
        if (itemTriggers.Length > 0 && itemTriggers[0] != currentItem)
        {
            sensorAction(itemTriggers[0]);
            currentItem = itemTriggers[0];
        }
        else if (itemTriggers.Length == 0)
        {
            nonSensorAction();
            currentItem = null;
        }
    }

    public void AddSensorAction(Action<ItemTrigger> action)
    {
        sensorAction += action;
    }

    public void AddNonSensorAction(Action action)
    {
        nonSensorAction += action;
    }
}
