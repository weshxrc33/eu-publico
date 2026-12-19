// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPhaseCountDownHudRepItem // TypeDefIndex: 14068
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1021000;
	public const int PROP_ID_BASETIMES = -1021001;
	public const int PROP_ID_DURATIONTIMES = -1021002;
	public const int PROP_ID_OFFSET = -1021003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnBaseTimeSChangeEvent; // 0x20
	public Action<int> OnDurationTimeSChangeEvent; // 0x28
	public Action<Vector3> OnOffsetChangeEvent; // 0x30
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <BaseTimeS>k__BackingField; // 0x3C
	[CompilerGenerated]
	private int <DurationTimeS>k__BackingField; // 0x40
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0x44
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x50

	// Properties
	public bool OpenState { get; set; }
	public int BaseTimeS { get; set; }
	public int DurationTimeS { get; set; }
	public Vector3 Offset { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7779198 Offset: 0x7779198 VA: 0x7779198
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77791A0 Offset: 0x77791A0 VA: 0x77791A0
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77791A8 Offset: 0x77791A8 VA: 0x77791A8
	public int get_BaseTimeS() { }

	[CompilerGenerated]
	// RVA: 0x77791B0 Offset: 0x77791B0 VA: 0x77791B0
	private void set_BaseTimeS(int value) { }

	[CompilerGenerated]
	// RVA: 0x77791B8 Offset: 0x77791B8 VA: 0x77791B8
	public int get_DurationTimeS() { }

	[CompilerGenerated]
	// RVA: 0x77791C0 Offset: 0x77791C0 VA: 0x77791C0
	private void set_DurationTimeS(int value) { }

	[CompilerGenerated]
	// RVA: 0x77791C8 Offset: 0x77791C8 VA: 0x77791C8
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x77791D4 Offset: 0x77791D4 VA: 0x77791D4
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77791E0 Offset: 0x77791E0 VA: 0x77791E0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77791E8 Offset: 0x77791E8 VA: 0x77791E8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77791F0 Offset: 0x77791F0 VA: 0x77791F0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77793CC Offset: 0x77793CC VA: 0x77793CC
	public void OnDestroy() { }

	// RVA: 0x77794F4 Offset: 0x77794F4 VA: 0x77794F4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
