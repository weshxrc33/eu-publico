// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BigEventSpecialMissionData : IBigEventMissionData, IComparable<IBigEventMissionData> // TypeDefIndex: 14757
{

	// Fields
	[CompilerGenerated]
	private IBigEventMissionData.EMissionType <type>k__BackingField; // 0x10
	[CompilerGenerated]
	private uint <activity_id>k__BackingField; // 0x14
	[CompilerGenerated]
	private EActivity.State <state>k__BackingField; // 0x18
	[CompilerGenerated]
	private uint <TodayTokenGetNum>k__BackingField; // 0x1C
	[CompilerGenerated]
	private uint <TodayTokenLimitNum>k__BackingField; // 0x20
	[CompilerGenerated]
	private uint <TokenId>k__BackingField; // 0x24
	[CompilerGenerated]
	private uint <GoPos>k__BackingField; // 0x28
	[CompilerGenerated]
	private string <SubGoPos>k__BackingField; // 0x30
	private uint m_GameMode; // 0x38

	// Properties
	public IBigEventMissionData.EMissionType type { get; set; }
	public uint activity_id { get; set; }
	public EActivity.State state { get; set; }
	public uint TodayTokenGetNum { get; set; }
	public uint TodayTokenLimitNum { get; set; }
	public uint TokenId { get; set; }
	public uint GoPos { get; set; }
	public string SubGoPos { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x170AC80 Offset: 0x170AC80 VA: 0x170AC80 Slot: 4
	public IBigEventMissionData.EMissionType get_type() { }

	[CompilerGenerated]
	// RVA: 0x170AC88 Offset: 0x170AC88 VA: 0x170AC88
	private void set_type(IBigEventMissionData.EMissionType value) { }

	[CompilerGenerated]
	// RVA: 0x170AC90 Offset: 0x170AC90 VA: 0x170AC90 Slot: 5
	public uint get_activity_id() { }

	[CompilerGenerated]
	// RVA: 0x170AC98 Offset: 0x170AC98 VA: 0x170AC98
	private void set_activity_id(uint value) { }

	[CompilerGenerated]
	// RVA: 0x170ACA0 Offset: 0x170ACA0 VA: 0x170ACA0 Slot: 6
	public EActivity.State get_state() { }

	[CompilerGenerated]
	// RVA: 0x170ACA8 Offset: 0x170ACA8 VA: 0x170ACA8
	private void set_state(EActivity.State value) { }

	[CompilerGenerated]
	// RVA: 0x170ACB0 Offset: 0x170ACB0 VA: 0x170ACB0 Slot: 8
	public uint get_TodayTokenGetNum() { }

	[CompilerGenerated]
	// RVA: 0x170ACB8 Offset: 0x170ACB8 VA: 0x170ACB8
	private void set_TodayTokenGetNum(uint value) { }

	[CompilerGenerated]
	// RVA: 0x170ACC0 Offset: 0x170ACC0 VA: 0x170ACC0 Slot: 9
	public uint get_TodayTokenLimitNum() { }

	[CompilerGenerated]
	// RVA: 0x170ACC8 Offset: 0x170ACC8 VA: 0x170ACC8
	private void set_TodayTokenLimitNum(uint value) { }

	[CompilerGenerated]
	// RVA: 0x170ACD0 Offset: 0x170ACD0 VA: 0x170ACD0
	public uint get_TokenId() { }

	[CompilerGenerated]
	// RVA: 0x170ACD8 Offset: 0x170ACD8 VA: 0x170ACD8
	private void set_TokenId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x170ACE0 Offset: 0x170ACE0 VA: 0x170ACE0
	public uint get_GoPos() { }

	[CompilerGenerated]
	// RVA: 0x170ACE8 Offset: 0x170ACE8 VA: 0x170ACE8
	private void set_GoPos(uint value) { }

	[CompilerGenerated]
	// RVA: 0x170ACF0 Offset: 0x170ACF0 VA: 0x170ACF0
	public string get_SubGoPos() { }

	[CompilerGenerated]
	// RVA: 0x170ACF8 Offset: 0x170ACF8 VA: 0x170ACF8
	private void set_SubGoPos(string value) { }

	// RVA: 0x1709210 Offset: 0x1709210 VA: 0x1709210
	public void .ctor(IBigEventMissionData.EMissionType type, uint tokenId) { }

	// RVA: 0x1709268 Offset: 0x1709268 VA: 0x1709268
	public bool Init() { }

	// RVA: 0x170AD00 Offset: 0x170AD00 VA: 0x170AD00 Slot: 7
	public void Refersh() { }

	// RVA: 0x170ADF0 Offset: 0x170ADF0 VA: 0x170ADF0 Slot: 10
	public uint GetPercent() { }

	// RVA: 0x170AE88 Offset: 0x170AE88 VA: 0x170AE88 Slot: 11
	public int CompareTo(IBigEventMissionData other) { }
}
