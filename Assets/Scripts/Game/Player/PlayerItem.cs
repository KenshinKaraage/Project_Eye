using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

public class PlayerItem : MonoBehaviour
{
    public class Flag
    {
        public readonly string flagName;
        public bool isOn;

        public Flag(string name, bool isOn)
        {
            flagName = name;
            this.isOn = isOn;
        }
    }

    private List<Flag> flags = new();
    private List<ItemData> items = new();

    private Action<ItemData[]> itemsChangeAction;
    private Action<Flag> flagAction;

    public void AddItem(ItemData item)
    {
        items.Add(item);
        itemsChangeAction(items.ToArray());
    }

    public void RemoveItem(ItemData item)
    {
        items.Remove(item);
        itemsChangeAction(items.ToArray());
    }

    public bool HasItem(ItemData item)
    {
        return items.Contains(item);
    }

    public void SetFlag(string name, bool isOn = true)
    {
        Flag flag = null;
        if (!flags.Any(x => x.flagName == name))
        {
            flag = new Flag(name, isOn);
            flags.Add(flag);
        }
        else
        {
            flag = flags.Where(x => x.flagName == name).First();
            flag.isOn = isOn;
        }

        if (flagAction != null) flagAction(flag);
    }

    public bool GetFlag(string name)
    {
        if (!flags.Any(x => x.flagName == name)) return false;

        return flags.Where(x => x.flagName == name).First().isOn;
    }

    public void AddItemsChangeAction(Action<ItemData[]> action)
    {
        itemsChangeAction += action;
        action(items.ToArray());
    }

    public void AddFlagAction(Action<Flag> action)
    {
        flagAction += action;
    }
}

