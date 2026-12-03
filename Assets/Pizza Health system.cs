using UnityEngine;

public class PizzaHealthsystem : MonoBehaviour
{

    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Box Lid settings")]
    public Transform lidPivot;
    public Vector3 closedLocalEuler = Vector3.zero;
    public Vector3 openLocalEuler = new Vector3(-115f, 0f, 0f);
    public float lidsnapSpeed = 16f;
    public float peekDuration = 1.5f;

    [Header("Whole Pizza Settings")]
    public GameObject pizzaRoot;
    public float pizzaLaunchForce = 6f;

    [Header("Toppings Settings")]
    public List<FlyingTopping> toppings = new List<FlyingTopping>();
    public float toppingLaunchForce = 4f;
    private float peekTimer;
    private bool isDepleted;
    private Vector3 pizzaStartLocalPos;
    private Quaternion pizzaStartLocalRot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;

        if (pizzaRoot != null)
        {
            pizzaStartLocalPos = pizzaRoot.transform.localPosition;
            pizzaStartLocalRot = pizzaRoot.transform.localRotation;
        }

        foreach (var topping in toppings)
        {
            topping.Init(pizzaRoot !=null ? pizzaRoot.transform : transform);
        }

        RefreshToppings(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (lidPivot == null) return;

        if (peekTimer > 0f)
        {
            peekTimer -= Time.deltaTime;
        }

        // Keep lid Permanently open once depleted, otherwise open during peekTimer
        bool shouldbeOpen = isDepleted || peekTimer > 0f;
        Quaternion targetRot = Quaternion.Euler(shouldBeOpen ? openLocalEuler : closedLocalEuler);

        lidPivot.localRotation = Quaternion.Slerp(lidPivot.localRotation, targetRot, Time.deltaTime * lidsnapSpeed);

    }

    public void TakeDamage(int amount)
    {
        if (isDepleted) return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
        peekTimer = peekDuration;

        if (currentHealth <= 0)
        {
            isDepleted = true;
            RefreshToppings(true);
            LaunchWholePizza();
        }
        else
        {
            RefreshToppings(true);
        }
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

        if (isDepleted && currentHealth > 0)
        {
            isDepleted = false;
            ResetWholePizza();
        }

        RefreshToppings(false);
    }

    private void RefreshToppings(bool launchWithForce)
    {
        if (toppings.Count == 0 || maxHealth <=0) return;

        float healRatio = (float)currentHealth / maxHealth;
        int activeCount = Mathf.CeilToInt(healthRatio * toppings.Count);

        for (int i = 0; i < toppings.Count; i++)
        {
            bool shouldStayOnPizza = i < activeCount;
            toppings[i].SetAttached(shouldStayOnPizza, launchWithForce, toppingLaunchForce, transform);

        }
    }

    private void ResetWholePizza()
    {
        if (pizzaRoot == null || pizzaRigidbody == null) return;

        pizzaRigidbody.isKinematic = true;
        pizzaRoot.transform.SetParent(transform);
        pizzaRoot.transform.localRotation = pizzaStartLocalPos;
        pizzaRoot.transform.localRotation = pizzaStartLocalRot;

    }

}

[System.Serializable]
public class FlyingTopping
{
    public GameObject toppingObject;
    public pizzaRigidbody rb;

    private Transform originalParent;
    private Vector3 localStartPos;
    private Quaternion localStartRot;
    private bool initialized;

    public void Init(Transform parent)
    {
        if (initialized || toppingObject == null) return;
        originalParent = parent;
        localStartPos = toppingObject.transform.localPosition;
        localStartRot = toppingObject.transform.localRotation;
        initialized = true;
    }

    public void SetAttached(bool attached, bool launch, float force, Transform boxTransform)
    {
        if (toppingObject == null) return;

        if (attached)
        {
            if (rb ! = null) rb.isKinematic = true;
            toppingObject.transform.SetParent(originalParent);
            toppingObject.transform.localPosition = localStartPos;
            toppingObject.transform.localRotation = localStartRot;
            toppingObject.SetActive(true);
        }
        else
        {
            toppingObject.transform.SetParent(null);
            rb.isKinematic = false;

            if (launch)
            {
                //Pop upward out of the box with random spread
                Vector3 ejectDir = (boxTransform.up * 1.5f + boxTransform.forward * 0.5f + Random.insideUnitSphere * 0..6f).normalized;
                rb.AddForce(ejectDir * force, ForceMode.Impulse);
                rb.AddTorque(Random.insideUnitSphere * 8f, ForceMode. Impulse);
            
            }
        }
    }
}
