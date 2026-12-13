using TMPro;
using UnityEngine;

public class ChestPriceUI : MonoBehaviour
{
    [SerializeField] private ModifierChest chest;
    [SerializeField] private TMP_Text label;

    [Header("Look")]
    [SerializeField] private string format = "{0} coin";
    [SerializeField] private Color affordableColor = Color.white;
    [SerializeField] private Color notAffordableColor = Color.red;

    [Header("Visibility")]
    [Tooltip("0 = always visible.")]
    [SerializeField, Min(0f)] private float visibleDistance = 10f;

    private Transform player;
    private Camera cam;
    private int shownPrice;

    private void Awake()
    {
        if (chest == null) chest = GetComponentInParent<ModifierChest>();
        if (label == null) label = GetComponentInChildren<TMP_Text>();

        if (chest == null || label == null)
        {
            Debug.LogWarning("ChestPriceUI: chest or label is missing.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        shownPrice = -1;
    }

    private void LateUpdate()
    {
        if (cam == null) cam = Camera.main;

        if (player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found != null) player = found.transform;
        }

        bool visible = visibleDistance <= 0f || player == null ||
                       (player.position - chest.transform.position).sqrMagnitude <= visibleDistance * visibleDistance;
        label.enabled = visible;
        if (!visible) return;

        if (shownPrice != chest.currentNeededMoney)
        {
            shownPrice = chest.currentNeededMoney;
            label.text = string.Format(format, shownPrice);
        }

        DataManager data = DataManager.Instance;
        if (data != null)
            label.color = data.TryRemoveCoin(shownPrice) ? affordableColor : notAffordableColor;

        if (cam != null) label.transform.rotation = cam.transform.rotation;
    }
}