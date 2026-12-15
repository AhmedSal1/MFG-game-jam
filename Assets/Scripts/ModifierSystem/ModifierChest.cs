using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public enum ModifierRarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary
}

public class ModifierChest : MonoBehaviour, IInteractable
{
    [Header("Money")]
    [Tooltip("Set by MapSpawner. The value here is used only by chests placed by hand.")]
    [Min(0)] public int currentNeededMoney = 5;

    [Header("Loot")]
    [Tooltip("Tutti gli oggetti che questa chest puo' dare.")]
    [SerializeField] private List<ItemSO> itemPool = new List<ItemSO>();
    [Min(0)] public int minItems = 1;
    [Min(0)] public int maxItems = 3;

    [Header("Look at player")]
    [SerializeField] private Transform player;
    [Tooltip("Degrees per second.")]
    [SerializeField, Min(0f)] private float turnSpeed = 360f;
    [Tooltip("Use 90, -90 or 180 if the model's front is not its Z axis.")]
    [SerializeField] private float yawOffset = 0f;

    public event Action<ModifierChest> onOpened;

    private bool opened;

    private void OnEnable()
    {
        opened = false;
        FindPlayer();
    }

    private void Update()
    {
        if (player == null)
        {
            FindPlayer();
            if (player == null) return;
        }

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion target = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, yawOffset, 0f);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
    }

    private void FindPlayer()
    {
        if (player != null) return;

        GameObject found = GameObject.FindGameObjectWithTag("Player");
        if (found != null) player = found.transform;
    }

    public void Interact()
    {
        Open();
    }

    public void Open()
    {
        if (opened) return;

        DataManager data = DataManager.Instance;
        if (data == null)
        {
            Debug.LogWarning("ModifierChest: DataManager not found in the scene.", this);
            return;
        }

        if (AddItem.instance == null)
        {
            Debug.LogWarning("ModifierChest: AddItem not found in the scene.", this);
            return;
        }

        // Prima estraggo, poi faccio pagare: se non c'e' niente da dare, non si paga
        List<ItemSO> drops = RollItems(data);
        if (drops.Count == 0) return;

        if (!data.TryRemoveCoin(currentNeededMoney))
        {
            Debug.Log($"Not enough coins: {data.coin}/{currentNeededMoney}", this);
            return;
        }

        data.RemoveCoin(currentNeededMoney);
        opened = true;

        foreach (ItemSO drop in drops)
        {
            AddItem.instance.GiveItem(drop);
            RefrenceManger.Instance.chest.gameObject.SetActive(true);
            RefrenceManger.Instance.chest.text = drop.itemName;
            RefrenceManger.Instance.chest.alpha = 0;
            RefrenceManger.Instance.chest.DOFade(1,1f).OnComplete(()=> { RefrenceManger.Instance.chest.DOFade(0,3).OnComplete(()=>{RefrenceManger.Instance.chest.gameObject.SetActive(false);}).SetUpdate(true);});
            Debug.Log($"Chest: ricevuto {drop.itemName} ({drop.rarity})");
        }

        onOpened?.Invoke(this);
        Destroy(gameObject);
    }

    // Lo stesso oggetto puo' uscire piu' volte, tanto si stacka
    private List<ItemSO> RollItems(DataManager data)
    {
        List<ItemSO> result = new List<ItemSO>();
        int count = Random.Range(minItems, maxItems + 1);

        for (int i = 0; i < count; i++)
        {
            ItemSO picked = PickWeighted(data);
            if (picked != null) result.Add(picked);
        }

        return result;
    }

    private ItemSO PickWeighted(DataManager data)
    {
        float totalWeight = 0f;
        foreach (ItemSO so in itemPool)
        {
            if (so != null) totalWeight += GetWeight(data, so.rarity);
        }

        if (totalWeight <= 0f) return null;

        float roll = Random.Range(0f, totalWeight);
        ItemSO last = null;

        foreach (ItemSO so in itemPool)
        {
            if (so == null) continue;

            float weight = GetWeight(data, so.rarity);
            if (weight <= 0f) continue;

            last = so;
            roll -= weight;
            if (roll <= 0f) return so;
        }

        return last;
    }

    private float GetWeight(DataManager data, ModifierRarity rarity)
    {
        switch (rarity)
        {
            case ModifierRarity.Common: return data.commonWeight;
            case ModifierRarity.Uncommon: return data.uncommonWeight;
            case ModifierRarity.Rare: return data.rareWeight;
            case ModifierRarity.Epic: return data.epicWeight;
            case ModifierRarity.Legendary: return data.legendaryWeight;
            default: return 0f;
        }
    }

    private void OnValidate()
    {
        if (maxItems < minItems) maxItems = minItems;
    }
}