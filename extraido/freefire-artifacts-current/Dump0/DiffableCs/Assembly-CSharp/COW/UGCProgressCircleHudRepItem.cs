// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCProgressCircleHudRepItem // TypeDefIndex: 14093
{

	// Fields
	public const int PROP_ID_OPENSTATE = -233000;
	public const int PROP_ID_DURATIONTIMES = -233001;
	public const int PROP_ID_ENDTIMES = -233002;
	public const int PROP_ID_OFFSET = -233003;
	public const int PROP_ID_ICON = -233004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnDurationTimeSChangeEvent; // 0x20
	public Action<int> OnEndTimeSChangeEvent; // 0x28
	public Action<Vector3> OnOffsetChangeEvent; // 0x30
	public Action<string> OnIconChangeEvent; // 0x38
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <DurationTimeS>k__BackingField; // 0x44
	[CompilerGenerated]
	private int <EndTimeS>k__BackingField; // 0x48
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0x4C
	[CompilerGenerated]
	private string <Icon>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x60

	// Properties
	public bool OpenState { get; set; }
	public int DurationTimeS { get; set; }
	public int EndTimeS { get; set; }
	public Vector3 Offset { get; set; }
	public string Icon { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779655C Offset: 0x779655C VA: 0x779655C
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x7796564 Offset: 0x7796564 VA: 0x7796564
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779656C Offset: 0x779656C VA: 0x779656C
	public int get_DurationTimeS() { }

	[CompilerGenerated]
	// RVA: 0x7796574 Offset: 0x7796574 VA: 0x7796574
	private void set_DurationTimeS(int value) { }

	[CompilerGenerated]
	// RVA: 0x779657C Offset: 0x779657C VA: 0x779657C
	public int get_EndTimeS() { }

	[CompilerGenerated]
	// RVA: 0x7796584 Offset: 0x7796584 VA: 0x7796584
	private void set_EndTimeS(int value) { }

	[CompilerGenerated]
	// RVA: 0x779658C Offset: 0x779658C VA: 0x779658C
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x7796598 Offset: 0x7796598 VA: 0x7796598
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77965A4 Offset: 0x77965A4 VA: 0x77965A4
	public string get_Icon() { }

	[CompilerGenerated]
	// RVA: 0x77965AC Offset: 0x77965AC VA: 0x77965AC
	private void set_Icon(string value) { }

	[CompilerGenerated]
	// RVA: 0x77965B4 Offset: 0x77965B4 VA: 0x77965B4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77965BC Offset: 0x77965BC VA: 0x77965BC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77965C4 Offset: 0x77965C4 VA: 0x77965C4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77967E0 Offset: 0x77967E0 VA: 0x77967E0
	public void OnDestroy() { }

	// RVA: 0x7796918 Offset: 0x7796918 VA: 0x7796918
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
