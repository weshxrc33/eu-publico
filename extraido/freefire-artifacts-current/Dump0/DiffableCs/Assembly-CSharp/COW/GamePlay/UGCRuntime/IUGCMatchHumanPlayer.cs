// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCMatchHumanPlayer : IBridgingEntity // TypeDefIndex: 38393
{

	// Methods

	//  Slot: 0
	public abstract IUGCUser GetUGCOwner();

	//  Slot: 1
	public abstract uint GetProtoPlayerID();

	//  Slot: 2
	public abstract uint GetHostTeamIndex();

	//  Slot: 3
	public abstract string GetNickName();

	//  Slot: 4
	public abstract void ResetExtraSafeZoneDamage();

	//  Slot: 5
	public abstract Vector3 GetPosition();

	//  Slot: 6
	public abstract Vector3 GetForward();

	//  Slot: 7
	public abstract void SetForward(Vector3 forward);

	//  Slot: 8
	public abstract int GetCurHP();

	//  Slot: 9
	public abstract void SetCurHPInternal(int v);

	//  Slot: 10
	public abstract int GetMaxHP();

	//  Slot: 11
	public abstract void SetMaxHP(int v);

	//  Slot: 12
	public abstract int GetCurEP();

	//  Slot: 13
	public abstract void SetCurEP(int v);

	//  Slot: 14
	public abstract int GetMaxEP();

	//  Slot: 15
	public abstract void SetMaxEP(int v);

	//  Slot: 16
	public abstract int GetMaxSP(uint t);

	//  Slot: 17
	public abstract void SetMaxSP(int v, uint t);

	//  Slot: 18
	public abstract int GetCurSP(uint t);

	//  Slot: 19
	public abstract void SetCurSP(int v, uint t);

	//  Slot: 20
	public abstract bool IsAI();

	//  Slot: 21
	public abstract bool IsDead();

	//  Slot: 22
	public abstract bool IsKnockDown();

	//  Slot: 23
	public abstract int GetLastSpawnOrReviveTime();

	//  Slot: 24
	public abstract bool IsGod();

	//  Slot: 25
	public abstract void SetGod(bool isGod, float godTime, bool isNeedBoradCast);

	//  Slot: 26
	public abstract void SetLastCheckPointID(int value);

	//  Slot: 27
	public abstract int GetLastCheckPointID();

	//  Slot: 28
	public abstract void SetNextCheckPointID(int value);

	//  Slot: 29
	public abstract int GetNextCheckPointID();

	//  Slot: 30
	public abstract void SetCSFactionId(int v);

	//  Slot: 31
	public abstract int GetCSFactionId();

	//  Slot: 32
	public abstract float GetUGCWeaponDamageRate();

	//  Slot: 33
	public abstract void SetUGCWeaponDamageRate(float value);

	//  Slot: 34
	public abstract int AddHP(int v, int weaponDataId, int addHpType);

	//  Slot: 35
	public abstract uint[] GetSkillIDs();

	//  Slot: 36
	public abstract void SetPlayerSkills(uint[] skills);

	//  Slot: 37
	public abstract uint[] GetPlayerRealSkills();

	//  Slot: 38
	public abstract int GetItemCountWithSameDataID(uint itemID);

	//  Slot: 39
	public abstract int RemoveItemByUGC(uint itemID, uint count);

	//  Slot: 40
	public abstract bool DestroyEquipment(uint itemType, uint slot);

	//  Slot: 41
	public abstract bool DestroyEquipmentBySlot(uint slot, int count);

	//  Slot: 42
	public abstract int GetHumanModelID();

	//  Slot: 43
	public abstract void SetHumanModelID(uint id);

	//  Slot: 44
	public abstract void SetUGCRunSpeedScale(float scale);

	//  Slot: 45
	public abstract float GetUGCRunSpeedScale();

	//  Slot: 46
	public abstract void SetUGCCrouchSpeedScale(float scale);

	//  Slot: 47
	public abstract float GetUGCCrouchSpeedScale();

	//  Slot: 48
	public abstract void SetUGCDashSpeedScale(float scale);

	//  Slot: 49
	public abstract float GetUGCDashSpeedScale();

	//  Slot: 50
	public abstract void SetUGCKnockDownSpeedScale(float scale);

	//  Slot: 51
	public abstract float GetUGCKnockDownSpeedScale();

	//  Slot: 52
	public abstract void SetUGCCreepSpeedScale(float scale);

	//  Slot: 53
	public abstract float GetUGCCreepSpeedScale();

	//  Slot: 54
	public abstract void SetUGCJumpHeightScale(float scale);

	//  Slot: 55
	public abstract float GetUGCJumpHeightScale();

	//  Slot: 56
	public abstract void SetUGCInjuredRate(float v);

	//  Slot: 57
	public abstract float GetUGCInjuredRate();

	//  Slot: 58
	public abstract void SetUGCJumpStatusJumpHeightScale(float scale);

	//  Slot: 59
	public abstract void Teleport(Vector3 pos, Vector3 forward, bool keepDashing);

	//  Slot: 60
	public abstract void SetRevivePosition(Vector3 pos);

	//  Slot: 61
	public abstract Vector3 GetRevivePosition();

	//  Slot: 62
	public abstract void UGCRevive();

	//  Slot: 63
	public abstract void SetIdentity(int v);

	//  Slot: 64
	public abstract int GetIdentity();

	//  Slot: 65
	public abstract void SetZombieLevel(int v);

	//  Slot: 66
	public abstract int GetZombieLevel();

	//  Slot: 67
	public abstract void InfectionZombieTypeChange();

	//  Slot: 68
	public abstract void UGCShopBuyItem(Dictionary<int, int> itemDic);

	//  Slot: 69
	public abstract bool IsRemoveAllEquipmentOnDeath();

	//  Slot: 70
	public abstract void SetRemoveAllEquipmentOnDeath(bool v);

	//  Slot: 71
	public abstract void ChangeCustomizeCloth(uint style, uint mainColor1, uint mainColor2, uint otherColor);

	//  Slot: 72
	public abstract void RemoveCustomizeCloth();

	//  Slot: 73
	public abstract void StopDash();

	//  Slot: 74
	public abstract void RemoveAllInventory();

	//  Slot: 75
	public abstract void SendForceSyncServerStateToPlayerWithForceType(uint forceType);

	//  Slot: 76
	public abstract void SetPlayerBonesScale(int bonesType, Vector3 scale);

	//  Slot: 77
	public abstract string GetUserUID();

	//  Slot: 78
	public abstract bool IsHitFlying();

	//  Slot: 79
	public abstract void OnUGCHitFly(Vector3 dir, float flyTime, float velocityY, float velcityXZ, bool changeFwd);

	//  Slot: 80
	public abstract void GiveMetropolisReward(int count, bool isReal, uint from, uint zoneID);

	//  Slot: 81
	public abstract void UnlockMetropolisItem(uint itemType, uint dataID, bool unlock);

	//  Slot: 82
	public abstract void UpdateMetropolisMissionProgress(int missionID, int value);

	//  Slot: 83
	public abstract void QuitMetropolisMiniGame(uint quitType, uint gameID);

	//  Slot: 84
	public abstract int GetAvatarGender();

	//  Slot: 85
	public abstract uint GetClothIDByWardrobeType(uint wardrobeType);

	//  Slot: 86
	public abstract void SetClothIDByWardrobeType(int value, uint wardrobeType);

	//  Slot: 87
	public abstract void SetClothID(int value);

	//  Slot: 88
	public abstract uint GetSummaryClothIDByWardrobeType(uint wardrobeType);

	//  Slot: 89
	public abstract int GetUGCSyncSubLevelID();

	//  Slot: 90
	public abstract int GetPlayerWeaponSkinIDByWeaponID(int weaponID);

	//  Slot: 91
	public abstract void SetPlayerWeaponSkinIDByWeaponID(int weaponID, int weaponSkinID);

	//  Slot: 92
	public abstract void SetPlayerWeaponSkinID(int skinID);

	//  Slot: 93
	public abstract uint GetEquippedWeaponSkinID(uint weaponID);

	//  Slot: 94
	public abstract uint[] GetPlayerBagRepItemAllItemGoodsType();

	//  Slot: 95
	public abstract uint[] GetPlayerBagItemGoodsType();

	//  Slot: 96
	public abstract string[] GetPlayerEquipmentsBySlot(int slot);

	//  Slot: 97
	public abstract string ToggleSpecialItemState(int itemID, bool enable);
}
