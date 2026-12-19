// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudProfileInfoRepItem // TypeDefIndex: 14011
{

	// Fields
	public const int PROP_ID_SCALE = -323000;
	public const int PROP_ID_ACCOUNTID = -323001;
	public const int PROP_ID_PROFILEINFO = -323002;
	public const int PROP_ID_SHOWTYPE = -323003;
	public const int PROP_ID_SHOWRANK = -323004;
	public const int PROP_ID_SHOWPIN = -323005;
	public const int PROP_ID_SHOWNAME = -323006;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<Vector3> OnScaleChangeEvent; // 0x18
	public Action<string> OnAccountIDChangeEvent; // 0x20
	public Action<string> OnProfileInfoChangeEvent; // 0x28
	public Action<int> OnShowTypeChangeEvent; // 0x30
	public Action<int> OnShowRankChangeEvent; // 0x38
	public Action<bool> OnShowPinChangeEvent; // 0x40
	public Action<bool> OnShowNameChangeEvent; // 0x48
	[CompilerGenerated]
	private Vector3 <Scale>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <AccountID>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <ProfileInfo>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <ShowType>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <ShowRank>k__BackingField; // 0x74
	[CompilerGenerated]
	private bool <ShowPin>k__BackingField; // 0x78
	[CompilerGenerated]
	private bool <ShowName>k__BackingField; // 0x79
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x80

	// Properties
	public Vector3 Scale { get; set; }
	public string AccountID { get; set; }
	public string ProfileInfo { get; set; }
	public int ShowType { get; set; }
	public int ShowRank { get; set; }
	public bool ShowPin { get; set; }
	public bool ShowName { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7131568 Offset: 0x7131568 VA: 0x7131568
	public Vector3 get_Scale() { }

	[CompilerGenerated]
	// RVA: 0x7131574 Offset: 0x7131574 VA: 0x7131574
	private void set_Scale(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7131580 Offset: 0x7131580 VA: 0x7131580
	public string get_AccountID() { }

	[CompilerGenerated]
	// RVA: 0x7131588 Offset: 0x7131588 VA: 0x7131588
	private void set_AccountID(string value) { }

	[CompilerGenerated]
	// RVA: 0x7131590 Offset: 0x7131590 VA: 0x7131590
	public string get_ProfileInfo() { }

	[CompilerGenerated]
	// RVA: 0x7131598 Offset: 0x7131598 VA: 0x7131598
	private void set_ProfileInfo(string value) { }

	[CompilerGenerated]
	// RVA: 0x71315A0 Offset: 0x71315A0 VA: 0x71315A0
	public int get_ShowType() { }

	[CompilerGenerated]
	// RVA: 0x71315A8 Offset: 0x71315A8 VA: 0x71315A8
	private void set_ShowType(int value) { }

	[CompilerGenerated]
	// RVA: 0x71315B0 Offset: 0x71315B0 VA: 0x71315B0
	public int get_ShowRank() { }

	[CompilerGenerated]
	// RVA: 0x71315B8 Offset: 0x71315B8 VA: 0x71315B8
	private void set_ShowRank(int value) { }

	[CompilerGenerated]
	// RVA: 0x71315C0 Offset: 0x71315C0 VA: 0x71315C0
	public bool get_ShowPin() { }

	[CompilerGenerated]
	// RVA: 0x71315C8 Offset: 0x71315C8 VA: 0x71315C8
	private void set_ShowPin(bool value) { }

	[CompilerGenerated]
	// RVA: 0x71315D0 Offset: 0x71315D0 VA: 0x71315D0
	public bool get_ShowName() { }

	[CompilerGenerated]
	// RVA: 0x71315D8 Offset: 0x71315D8 VA: 0x71315D8
	private void set_ShowName(bool value) { }

	[CompilerGenerated]
	// RVA: 0x71315E0 Offset: 0x71315E0 VA: 0x71315E0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x71315E8 Offset: 0x71315E8 VA: 0x71315E8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x71315F0 Offset: 0x71315F0 VA: 0x71315F0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7131858 Offset: 0x7131858 VA: 0x7131858
	public void OnDestroy() { }

	// RVA: 0x71319B0 Offset: 0x71319B0 VA: 0x71319B0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
