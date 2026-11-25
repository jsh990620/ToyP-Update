using System;
using System.Collections.Generic;

[Serializable]
public class EquipmentInstance
{
    public string instanceId;
    public string definitionId;
    public int bonusAttack;
    public int bonusHp;
    public bool isEquipped;
    public bool isLocked;
}

// JSON으로 저장되는 런타임 데이터. ScriptableObject를 여기에 저장하지 않는다.
[Serializable]
public class GameData
{
    public int level = 1;
    public long exp;
    public long gold;
    public int lamps = 10;

    public int attackUpgradeLevel;
    public int hpUpgradeLevel;
    public int attackSpeedUpgradeLevel;
    public int critChanceUpgradeLevel; 
    public int critDamageUpgradeLevel; 

    public int currentStage = 1;
    public int stageKillCount;
    public bool bossUnlocked;
    public bool bossChallengeRequested;

    public long lastSavedUnixSeconds;
    public List<EquipmentInstance> inventory = new List<EquipmentInstance>();
}
