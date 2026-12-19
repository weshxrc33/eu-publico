// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPhaseRepItem // TypeDefIndex: 14069
{

	// Fields
	public const int PROP_ID_PHASEINDEX = -25000;
	public const int PROP_ID_PHASESTARTTIME = -25001;
	public const int PROP_ID_PHASEENDTIME = -25002;
	public const int PROP_ID_PHASEDURATION = -25003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnPhaseIndexChangeEvent; // 0x18
	public Action<int> OnPhaseEndTimeChangeEvent; // 0x20
	[CompilerGenerated]
	private int <PhaseIndex>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <PhaseEndTime>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public int PhaseIndex { get; set; }
	public int PhaseEndTime { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777967C Offset: 0x777967C VA: 0x777967C
	public int get_PhaseIndex() { }

	[CompilerGenerated]
	// RVA: 0x7779684 Offset: 0x7779684 VA: 0x7779684
	private void set_PhaseIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x777968C Offset: 0x777968C VA: 0x777968C
	public int get_PhaseEndTime() { }

	[CompilerGenerated]
	// RVA: 0x7779694 Offset: 0x7779694 VA: 0x7779694
	private void set_PhaseEndTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x777969C Offset: 0x777969C VA: 0x777969C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77796A4 Offset: 0x77796A4 VA: 0x77796A4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77796AC Offset: 0x77796AC VA: 0x77796AC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7779830 Offset: 0x7779830 VA: 0x7779830
	public void OnDestroy() { }

	// RVA: 0x7779938 Offset: 0x7779938 VA: 0x7779938
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
