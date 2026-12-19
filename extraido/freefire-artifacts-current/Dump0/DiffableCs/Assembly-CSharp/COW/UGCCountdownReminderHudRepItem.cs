// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCountdownReminderHudRepItem // TypeDefIndex: 13959
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1031000;
	public const int PROP_ID_DURATIONTIMES = -1031001;
	public const int PROP_ID_DESCRIPTION = -1031002;
	public const int PROP_ID_COUNTDOWNBASETIMES = -1031003;
	public const int PROP_ID_DESCRIPTIONPARAMS = -1031004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnDurationTimeSChangeEvent; // 0x20
	public Action<string> OnDescriptionChangeEvent; // 0x28
	public Action<int> OnCountDownBaseTimeSChangeEvent; // 0x30
	public Action<List<object>> OnDescriptionParamsChangeEvent; // 0x38
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <DurationTimeS>k__BackingField; // 0x44
	[CompilerGenerated]
	private string <Description>k__BackingField; // 0x48
	[CompilerGenerated]
	private int <CountDownBaseTimeS>k__BackingField; // 0x50
	[CompilerGenerated]
	private List<object> <DescriptionParams>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x60

	// Properties
	public bool OpenState { get; set; }
	public int DurationTimeS { get; set; }
	public string Description { get; set; }
	public int CountDownBaseTimeS { get; set; }
	public List<object> DescriptionParams { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FC59E8 Offset: 0x6FC59E8 VA: 0x6FC59E8
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x6FC59F0 Offset: 0x6FC59F0 VA: 0x6FC59F0
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC59F8 Offset: 0x6FC59F8 VA: 0x6FC59F8
	public int get_DurationTimeS() { }

	[CompilerGenerated]
	// RVA: 0x6FC5A00 Offset: 0x6FC5A00 VA: 0x6FC5A00
	private void set_DurationTimeS(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC5A08 Offset: 0x6FC5A08 VA: 0x6FC5A08
	public string get_Description() { }

	[CompilerGenerated]
	// RVA: 0x6FC5A10 Offset: 0x6FC5A10 VA: 0x6FC5A10
	private void set_Description(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FC5A18 Offset: 0x6FC5A18 VA: 0x6FC5A18
	public int get_CountDownBaseTimeS() { }

	[CompilerGenerated]
	// RVA: 0x6FC5A20 Offset: 0x6FC5A20 VA: 0x6FC5A20
	private void set_CountDownBaseTimeS(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC5A28 Offset: 0x6FC5A28 VA: 0x6FC5A28
	public List<object> get_DescriptionParams() { }

	[CompilerGenerated]
	// RVA: 0x6FC5A30 Offset: 0x6FC5A30 VA: 0x6FC5A30
	private void set_DescriptionParams(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FC5A38 Offset: 0x6FC5A38 VA: 0x6FC5A38
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC5A40 Offset: 0x6FC5A40 VA: 0x6FC5A40
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC5A48 Offset: 0x6FC5A48 VA: 0x6FC5A48
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC5C70 Offset: 0x6FC5C70 VA: 0x6FC5C70
	public void OnDestroy() { }

	// RVA: 0x6FC5DA8 Offset: 0x6FC5DA8 VA: 0x6FC5DA8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
