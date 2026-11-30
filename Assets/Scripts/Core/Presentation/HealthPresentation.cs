using Sirenix.OdinInspector;
using UnityEngine;

public abstract class HealthPresentation : MonoBehaviour
{
    [Title("Health Feedback")]
    [Required][SerializeField] protected AttackedShaker shaker;
    [Required][SerializeField] protected FloatingTag floatingTagPrefab;

    public abstract Vector3 FeedbackPosition { get; }

    protected virtual Vector3 PopularityRewardPosition => FeedbackPosition;
    protected virtual Vector3 MoneyRewardPosition => PopularityRewardPosition + Vector3.up * 0.5f;

    public void ShowDamage(int currentHealth, int maxHealth)
    {
        SetHealth(currentHealth, maxHealth);
        shaker.Shake();
    }

    public void ShowHealing(int currentHealth, int maxHealth)
    {
        SetHealth(currentHealth, maxHealth);
    }

    public void ShowReward(RewardResult reward, Vector3 moveDirection, Material popularityMaterial)
    {
        if (reward.Money <= 0 && reward.Popularity <= 0)
            return;

        FloatingTag floatingTag = CreateFloatingTag();
        floatingTag.ShowReward(reward, MoneyRewardPosition, PopularityRewardPosition, moveDirection, popularityMaterial);
    }

    public void ShowLastStand(GenrePassiveType passiveType, int currentHealth, int maxHealth)
    {
        SetHealth(currentHealth, maxHealth);
        shaker.Shake();
        ShowFeedback(passiveType);
    }

    public void ShowFeedback(GenrePassiveType passiveType, int amount = 0)
    {
        ShowFeedback(passiveType, FeedbackPosition, amount);
    }

    public void ShowFeedback(GenrePassiveType passiveType, Vector3 position, int amount = 0)
    {
        FloatingTag floatingTag = CreateFloatingTag();
        floatingTag.ShowFeedback(passiveType, position, amount);
    }

    protected FloatingTag CreateFloatingTag()
    {
        return Instantiate(floatingTagPrefab);
    }

    protected abstract void SetHealth(int currentHealth, int maxHealth);
}