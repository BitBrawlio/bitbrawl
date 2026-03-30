using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GUIGroupListItemController<T> : MonoBehaviour
{
    private T item;

    public T ListItem { get { return this.item; } }

    public void InitializeItem(T item)
    {
        this.item = item;
        OnInitializeItem(item);
    }

    public void RefreshItem()
    {
        OnRefreshItem(this.item);
    }

    protected abstract void OnInitializeItem(T item);
    protected abstract void OnRefreshItem(T item);
}