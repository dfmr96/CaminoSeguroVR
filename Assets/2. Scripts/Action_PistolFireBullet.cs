using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Action_PistolFireBullet : MonoBehaviour
{
    #region Variables to use: 

    [Header("Bullet References: ")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private float bulletSpeed = 15.0f;

    #endregion

    private void Awake()
    {
        XRGrabInteractable grabbable = GetComponent<XRGrabInteractable>();
        grabbable.activated.AddListener(FireBullet);
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        
    }

    private void LateUpdate()
    {
        
    }

    #region Methods in use: 

    private void FireBullet(ActivateEventArgs eventArgs)
    {
        GameObject spawnedBullet = Instantiate(bulletPrefab);

        spawnedBullet.transform.position = bulletSpawnPoint.position;
        spawnedBullet.GetComponent<Rigidbody>().velocity = bulletSpawnPoint.forward * bulletSpeed;

        Destroy(spawnedBullet, 5);
    }

    #endregion
}
