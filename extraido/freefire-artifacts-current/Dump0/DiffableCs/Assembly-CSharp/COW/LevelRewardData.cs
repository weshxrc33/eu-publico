// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LevelRewardData : CSVBaseData // TypeDefIndex: 11627
{

	// Fields
	public List<AwardDesc> m_AwardList; // 0x10
	public uint m_AwardMaxNum1; // 0x18
	public uint m_AwardTime1; // 0x1C
	public uint m_AwardTime3; // 0x20
	public uint m_AwardMaxNum3; // 0x24
	public uint m_AwardNum3; // 0x28
	public uint m_AwardID3; // 0x2C
	public uint m_AwardType3; // 0x30
	public uint m_AwardType2; // 0x34
	public uint m_AwardTime2; // 0x38
	public uint m_AwardMaxNum2; // 0x3C
	public uint m_AwardNum2; // 0x40
	public uint m_AwardType1; // 0x44
	public uint m_AwardID2; // 0x48
	public uint m_AwardID1; // 0x4C
	public uint m_AwardNum1; // 0x50
	public uint m_TargetLevel; // 0x54
	public bool m_IsAward1Special; // 0x58
	public bool m_IsAward3Special; // 0x59
	public bool m_IsAward2Special; // 0x5A

	// Methods

	// RVA: 0x4CADEA0 Offset: 0x4CADEA0 VA: 0x4CADEA0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CADEFC Offset: 0x4CADEFC VA: 0x4CADEFC
	private void BuildRewardList() { }

	// RVA: 0x4CAE1BC Offset: 0x4CAE1BC VA: 0x4CAE1BC
	public bool CheckItemIsSpecialReward(uint itemId) { }

	// RVA: 0x4CAE280 Offset: 0x4CAE280 VA: 0x4CAE280 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CAE55C Offset: 0x4CAE55C VA: 0x4CAE55C
	public void .ctor() { }

	// RVA: 0x4CAE614 Offset: 0x4CAE614 VA: 0x4CAE614
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CAE660 Offset: 0x4CAE660 VA: 0x4CAE660
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
