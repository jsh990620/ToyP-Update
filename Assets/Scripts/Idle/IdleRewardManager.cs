using System;

public class IdleRewardManager
{
    private const long MaxOfflineSeconds = 12 * 60 * 60;
    private readonly GameData data;
    private readonly CurrencyManager currency;

    public IdleRewardManager(GameData data, CurrencyManager currency)
    {
        this.data = data;
        this.currency = currency;
    }

    // 마지막 저장 시각 기준으로 1회만 지급. 서버 검증은 없는 로컬 MVP 방식.
    public long ClaimOfflineGold()
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (data.lastSavedUnixSeconds <= 0)
        {
            data.lastSavedUnixSeconds = now;
            return 0;
        }

        long seconds = Math.Min(MaxOfflineSeconds,
            Math.Max(0L, now - data.lastSavedUnixSeconds));
        long goldPerSecond = Math.Max(1, data.currentStage);
        long reward = seconds * goldPerSecond;

        if (reward > 0) currency.AddGold(reward);
        data.lastSavedUnixSeconds = now; // 중복 지급 방지
        return reward;
    }
}
