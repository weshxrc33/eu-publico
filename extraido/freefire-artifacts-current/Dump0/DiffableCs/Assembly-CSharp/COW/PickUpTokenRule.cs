// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PickUpTokenRule : CSVBaseData, IGetId // TypeDefIndex: 11785
{

	// Fields
	private long m_StartTime; // 0x10
	private long m_StopTime; // 0x18
	public uint ID; // 0x20
	public uint DropID; // 0x24
	public uint TokenID; // 0x28
	public string NoShowRegion; // 0x30
	public string StringStartTime; // 0x38
	public string StringStopTime; // 0x40

	// Properties
	public long StartTime { get; set; }
	public long StopTime { get; set; }

	// Methods

	// RVA: 0x4F293F0 Offset: 0x4F293F0 VA: 0x4F293F0
	public long get_StartTime() { }

	// RVA: 0x4F294AC Offset: 0x4F294AC VA: 0x4F294AC
	public void set_StartTime(long value) { }

	// RVA: 0x4F2950C Offset: 0x4F2950C VA: 0x4F2950C
	public long get_StopTime() { }

	// RVA: 0x4F295C8 Offset: 0x4F295C8 VA: 0x4F295C8
	public void set_StopTime(long value) { }

	// RVA: 0x4F29628 Offset: 0x4F29628 VA: 0x4F29628 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F29684 Offset: 0x4F29684 VA: 0x4F29684 Slot: 14
	public uint GetId() { }

	// RVA: 0x4F296DC Offset: 0x4F296DC VA: 0x4F296DC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F2981C Offset: 0x4F2981C VA: 0x4F2981C
	public void .ctor() { }

	// RVA: 0x4F298A4 Offset: 0x4F298A4 VA: 0x4F298A4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F298F0 Offset: 0x4F298F0 VA: 0x4F298F0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
