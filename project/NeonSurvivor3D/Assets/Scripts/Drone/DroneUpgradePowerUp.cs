using UnityEngine;

public class DroneUpgradePowerUp : MonoBehaviour
{
    public enum UpgradeType
    {
        Damage,
        FireRate,
        Range
    }

    public UpgradeType upgradeType;

    private void OnTriggerEnter(Collider other)
    {
        DroneShooting drone =
            FindFirstObjectByType<DroneShooting>();

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player == null || drone == null)
            return;

        switch (upgradeType)
        {
            case UpgradeType.Damage:
                drone.UpgradeDamage();
                break;

            case UpgradeType.FireRate:
                drone.UpgradeFireRate();
                break;

            case UpgradeType.Range:
                drone.UpgradeRange();
                break;
        }

        Debug.Log("DRONE UPGRADE COLLECTED: " + upgradeType);

        Destroy(gameObject);
    }
}