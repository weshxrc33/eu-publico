// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BigEventMissionData : IBigEventMissionData, IComparable<IBigEventMissionData> // TypeDefIndex: 14756
{

	// Fields
	[CompilerGenerated]
	private ClientActivityDesc <ActivityDesc>k__BackingField; // 0x10
	private ActivityClientInfo m_ActivityInfo; // 0x18
	[CompilerGenerated]
	private uint <activity_id>k__BackingField; // 0x20
	private EActivity.State m_State; // 0x24
	[CompilerGenerated]
	private uint <sort_id>k__BackingField; // 0x28
	[CompilerGenerated]
	private uint <TodayTokenGetNum>k__BackingField; // 0x2C
	[CompilerGenerated]
	private uint <TodayTokenLimitNum>k__BackingField; // 0x30

	// Properties
	public IBigEventMissionData.EMissionType type { get; }
	public ClientActivityDesc ActivityDesc { get; set; }
	public ActivityClientInfo ActivityInfo { get; }
	public uint activity_id { get; set; }
	public EActivity.State state { get; }
	public uint sort_id { get; set; }
	public uint TodayTokenGetNum { get; set; }
	public uint TodayTokenLimitNum { get; set; }
	public uint CdtValue { get; }
	public uint CurrentValue { get; }

	// Methods

	// RVA: 0x170A404 Offset: 0x170A404 VA: 0x170A404 Slot: 4
	public IBigEventMissionData.EMissionType get_type() { }

	[CompilerGenerated]
	// RVA: 0x170A45C Offset: 0x170A45C VA: 0x170A45C
	public ClientActivityDesc get_ActivityDesc() { }

	[CompilerGenerated]
	// RVA: 0x170A464 Offset: 0x170A464 VA: 0x170A464
	private void set_ActivityDesc(ClientActivityDesc value) { }

	// RVA: 0x170A46C Offset: 0x170A46C VA: 0x170A46C
	public ActivityClientInfo get_ActivityInfo() { }

	[CompilerGenerated]
	// RVA: 0x170A54C Offset: 0x170A54C VA: 0x170A54C Slot: 5
	public uint get_activity_id() { }

	[CompilerGenerated]
	// RVA: 0x170A554 Offset: 0x170A554 VA: 0x170A554
	private void set_activity_id(uint value) { }

	// RVA: 0x170A55C Offset: 0x170A55C VA: 0x170A55C Slot: 6
	public EActivity.State get_state() { }

	[CompilerGenerated]
	// RVA: 0x170A5B4 Offset: 0x170A5B4 VA: 0x170A5B4
	public uint get_sort_id() { }

	[CompilerGenerated]
	// RVA: 0x170A5BC Offset: 0x170A5BC VA: 0x170A5BC
	private void set_sort_id(uint value) { }

	[CompilerGenerated]
	// RVA: 0x170A5C4 Offset: 0x170A5C4 VA: 0x170A5C4 Slot: 8
	public uint get_TodayTokenGetNum() { }

	[CompilerGenerated]
	// RVA: 0x170A5CC Offset: 0x170A5CC VA: 0x170A5CC
	private void set_TodayTokenGetNum(uint value) { }

	[CompilerGenerated]
	// RVA: 0x170A5D4 Offset: 0x170A5D4 VA: 0x170A5D4 Slot: 9
	public uint get_TodayTokenLimitNum() { }

	[CompilerGenerated]
	// RVA: 0x170A5DC Offset: 0x170A5DC VA: 0x170A5DC
	private void set_TodayTokenLimitNum(uint value) { }

	// RVA: 0x170A5E4 Offset: 0x170A5E4 VA: 0x170A5E4
	public uint get_CdtValue() { }

	// RVA: 0x170A654 Offset: 0x170A654 VA: 0x170A654
	public uint get_CurrentValue() { }

	// RVA: 0x170A6C4 Offset: 0x170A6C4 VA: 0x170A6C4 Slot: 10
	public uint GetPercent() { }

	// RVA: 0x1709104 Offset: 0x1709104 VA: 0x1709104
	public void .ctor(ClientActivityDesc desc) { }

	// RVA: 0x170A7A8 Offset: 0x170A7A8 VA: 0x170A7A8 Slot: 7
	public void Refersh() { }

	// RVA: 0x170A8CC Offset: 0x170A8CC VA: 0x170A8CC Slot: 11
	public int CompareTo(IBigEventMissionData other) { }
}
