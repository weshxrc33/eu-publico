// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCResultBannerHudRepItem // TypeDefIndex: 14099
{

	// Fields
	public const int PROP_ID_LOCSWITCH = -1019000;
	public const int PROP_ID_RESULT = -1019001;
	public const int PROP_ID_OPENSTATE = -1019002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnLocSwitchChangeEvent; // 0x18
	public Action<int> OnResultChangeEvent; // 0x20
	public Action<bool> OnOpenStateChangeEvent; // 0x28
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <Result>k__BackingField; // 0x34
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public bool LocSwitch { get; set; }
	public int Result { get; set; }
	public bool OpenState { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779884C Offset: 0x779884C VA: 0x779884C
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x7798854 Offset: 0x7798854 VA: 0x7798854
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779885C Offset: 0x779885C VA: 0x779885C
	public int get_Result() { }

	[CompilerGenerated]
	// RVA: 0x7798864 Offset: 0x7798864 VA: 0x7798864
	private void set_Result(int value) { }

	[CompilerGenerated]
	// RVA: 0x779886C Offset: 0x779886C VA: 0x779886C
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x7798874 Offset: 0x7798874 VA: 0x7798874
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779887C Offset: 0x779887C VA: 0x779887C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7798884 Offset: 0x7798884 VA: 0x7798884
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779888C Offset: 0x779888C VA: 0x779888C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7798A40 Offset: 0x7798A40 VA: 0x7798A40
	public void OnDestroy() { }

	// RVA: 0x7798B58 Offset: 0x7798B58 VA: 0x7798B58
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
