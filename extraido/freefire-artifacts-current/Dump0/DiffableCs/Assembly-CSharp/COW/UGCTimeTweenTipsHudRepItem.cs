// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTimeTweenTipsHudRepItem // TypeDefIndex: 14136
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1039000;
	public const int PROP_ID_LOCSWITCH = -1039001;
	public const int PROP_ID_DESCRIPTION = -1039002;
	public const int PROP_ID_COUNTDOWNBASETIMES = -1039003;
	public const int PROP_ID_DURATIONTIMES = -1039004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnLocSwitchChangeEvent; // 0x20
	public Action<string> OnDescriptionChangeEvent; // 0x28
	public Action<int> OnCountDownBaseTimeSChangeEvent; // 0x30
	public Action<int> OnDurationTimeSChangeEvent; // 0x38
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x40
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x41
	[CompilerGenerated]
	private string <Description>k__BackingField; // 0x48
	[CompilerGenerated]
	private int <CountDownBaseTimeS>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <DurationTimeS>k__BackingField; // 0x54
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x58

	// Properties
	public bool OpenState { get; set; }
	public bool LocSwitch { get; set; }
	public string Description { get; set; }
	public int CountDownBaseTimeS { get; set; }
	public int DurationTimeS { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A727C Offset: 0x77A727C VA: 0x77A727C
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77A7284 Offset: 0x77A7284 VA: 0x77A7284
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A728C Offset: 0x77A728C VA: 0x77A728C
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x77A7294 Offset: 0x77A7294 VA: 0x77A7294
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A729C Offset: 0x77A729C VA: 0x77A729C
	public string get_Description() { }

	[CompilerGenerated]
	// RVA: 0x77A72A4 Offset: 0x77A72A4 VA: 0x77A72A4
	private void set_Description(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A72AC Offset: 0x77A72AC VA: 0x77A72AC
	public int get_CountDownBaseTimeS() { }

	[CompilerGenerated]
	// RVA: 0x77A72B4 Offset: 0x77A72B4 VA: 0x77A72B4
	private void set_CountDownBaseTimeS(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A72BC Offset: 0x77A72BC VA: 0x77A72BC
	public int get_DurationTimeS() { }

	[CompilerGenerated]
	// RVA: 0x77A72C4 Offset: 0x77A72C4 VA: 0x77A72C4
	private void set_DurationTimeS(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A72CC Offset: 0x77A72CC VA: 0x77A72CC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A72D4 Offset: 0x77A72D4 VA: 0x77A72D4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A72DC Offset: 0x77A72DC VA: 0x77A72DC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A74E8 Offset: 0x77A74E8 VA: 0x77A74E8
	public void OnDestroy() { }

	// RVA: 0x77A7620 Offset: 0x77A7620 VA: 0x77A7620
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
