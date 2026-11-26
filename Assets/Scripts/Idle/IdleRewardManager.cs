using System;

public class IdleRewardManager
{
    private const long SecondsPerHour = 3600L;
    private const long MaxOfflineSeconds = 12L * SecondsPerHour;
    private const int OfflineRewardPercent = 60;

    private readonly GameData data;
    private readonly CurrencyManager currency;
    private readonly MonsterCatalog monsterCatalog;

    public IdleRewardManager(
        GameData data,
        CurrencyManager currency,
        MonsterCatalog monsterCatalog)
    {
        this.data = data;
        this.currency = currency;
        this.monsterCatalog = monsterCatalog;
    }

    public long ClaimOfflineGold()
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long lastSaved = data.lastSavedUnixSeconds;

        // 첫 실행이면 보상을 계산할 기준 시각만 기록한다.
        if (lastSaved <= 0)
        {
            data.lastSavedUnixSeconds = now;
            return 0;
        }

        if (now <= lastSaved)
            return 0;

        // 전투에서 사용하는 것과 같은 규칙으로 현재 스테이지 데이터를 가져온다.
        StageDefinition stage = monsterCatalog.GetStageDefinition(data.currentStage);
        if (stage == null)
            return 0;

        long offlineSeconds = Math.Min(now - lastSaved, MaxOfflineSeconds);
        long onlineGoldPerHour = Math.Max(0, stage.onlineGoldPerHour);

        // 정수 나눗셈은 마지막에 한 번만 해서 짧은 접속 종료 시간도 반영한다.
        // 약 3.5조(3.5 × 10^12)를 넘어가면 오버플로우
        // long reward = offlineSeconds * onlineGoldPerHour * OfflineRewardPercent / (SecondsPerHour * 100L);

        // 오버플로우를 방지하는 안전한 연산 방식
        double ratio = (double)offlineSeconds / SecondsPerHour;
        long reward = (long)(onlineGoldPerHour * ratio * (OfflineRewardPercent / 100.0));

        // 골드 변경 이벤트가 발생하기 전에 이번 보상 구간을 정산 처리한다.
        data.lastSavedUnixSeconds = now;

        if (reward > 0)
            currency.AddGold(reward);

        return reward;
    }
}