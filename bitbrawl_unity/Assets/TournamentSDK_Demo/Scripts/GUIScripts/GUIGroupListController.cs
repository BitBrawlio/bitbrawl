using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GUIGroupListController<TItemType, TListItemController> : MonoBehaviour where TListItemController : GUIGroupListItemController<TItemType>
{
    private List<TListItemController> listItemControllers = new List<TListItemController>();
    private int endIndexOffset = -1;

    [SerializeField]
    private TListItemController listItemObject = default;

    public int Count { get { return this.endIndexOffset + 1; } }

    public TListItemController this[int index]
    {
        get {
            if (index < 0 || index > this.endIndexOffset)
            {
                throw new System.IndexOutOfRangeException();
            }
            return listItemControllers[index];
        }
    }

    private void Awake()
    {
        this.listItemObject.gameObject.SetActive(false);
    }

    void OnDisable()
    {
        for (int i = 0; i < this.listItemControllers.Count; i++)
        {
            Destroy(this.listItemControllers[i].gameObject);
        }
        this.listItemControllers.Clear();
    }

    public void Clean()
    {
        for (int i = 0; i < this.listItemControllers.Count; i++)
        {
            this.listItemControllers[i].gameObject.SetActive(false);
        }
    }

    public void InitializeList(TItemType[] items)
    {
        if (this.listItemControllers.Count < items.Length)
        {
            for (int i = this.listItemControllers.Count; i < items.Length; i++)
            {
                var newListItem = GameObject.Instantiate(this.listItemObject);
                newListItem.transform.SetParent(this.listItemObject.transform.parent, false);
                this.listItemControllers.Add(newListItem);
            }
        }
        for (int i = 0; i < items.Length; i++)
        {
            this.listItemControllers[i].InitializeItem(items[i]);
            this.listItemControllers[i].gameObject.SetActive(true);
        }
        for (int i = items.Length; i < this.listItemControllers.Count; i++)
        {
            this.listItemControllers[i].gameObject.SetActive(false);
        }
        this.endIndexOffset = items.Length - 1;
    }

    public void InitializeList(List<TItemType> items)
    {
        InitializeList(items, 0, items.Count);
    }

    public void InitializeList(List<TItemType> items, int start, int count)
    {
        if (count > items.Count)
        {
            count = items.Count;
        }
        if (start > count)
        {
            start = count;
        }
        if (this.listItemControllers.Count < count)
        {
            for (int i = this.listItemControllers.Count; i < count; i++)
            {
                var newListItem = GameObject.Instantiate(this.listItemObject);
                newListItem.transform.SetParent(this.listItemObject.transform.parent, false);
                this.listItemControllers.Add(newListItem);
            }
        }
        for (int i = start; i < count; i++)
        {
            this.listItemControllers[i].InitializeItem(items[i]);
            this.listItemControllers[i].gameObject.SetActive(true);
        }
        for (int i = count; i < this.listItemControllers.Count; i++)
        {
            this.listItemControllers[i].gameObject.SetActive(false);
        }
        this.endIndexOffset = count - 1;
    }

    public void RefreshList()
    {
        for (int i = 0; i < this.listItemControllers.Count; i++)
        {
            this.listItemControllers[i].RefreshItem();
        }
    }
}
