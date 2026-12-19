// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class EPDailyChallengeData : EPChallengeData // TypeDefIndex: 11449
{

	// Fields
	public uint ChallengeDate; // 0x64
	public EInventory.AwardType AwardType2; // 0x68
	public uint AwardID2; // 0x6C
	public uint AwardNum2; // 0x70
	public uint AwardTime2; // 0x74

	// Methods

	// RVA: 0x48819B0 Offset: 0x48819B0 VA: 0x48819B0
	public void .ctor(ChallengeDesc challengeDesc) { }

	// RVA: 0x4881B48 Offset: 0x4881B48 VA: 0x4881B48 Slot: 4
	protected override void DoCreateRewardList() { }

	// RVA: 0x4881D84 Offset: 0x4881D84 VA: 0x4881D84
	protected BaseItemInfo CreateAwardInfo2() { }

	// RVA: 0x4881E70 Offset: 0x4881E70 VA: 0x4881E70
	public BaseItemInfo[] GetDailyRewardLst() { }

	// RVA: 0x4881EF4 Offset: 0x4881EF4 VA: 0x4881EF4
	public void <>iFixBaseProxy_DoCreateRewardList() { }
}
