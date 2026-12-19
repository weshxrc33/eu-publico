// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCProgressbarHudRepItem // TypeDefIndex: 14092
{

	// Fields
	public const int PROP_ID_OPENSTATE = -120000;
	public const int PROP_ID_FOLLOWTARGET = -120001;
	public const int PROP_ID_COLOR = -120002;
	public const int PROP_ID_HUDLENGTH = -120003;
	public const int PROP_ID_CURRENTVALUE = -120004;
	public const int PROP_ID_OFFSET = -120005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<string> OnFollowTargetChangeEvent; // 0x20
	public Action<int> OnColorChangeEvent; // 0x28
	public Action<int> OnHUDLengthChangeEvent; // 0x30
	public Action<float> OnCurrentValueChangeEvent; // 0x38
	public Action<Vector3> OnOffsetChangeEvent; // 0x40
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <FollowTarget>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <HUDLength>k__BackingField; // 0x5C
	[CompilerGenerated]
	private float <CurrentValue>k__BackingField; // 0x60
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0x64
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x70

	// Properties
	public bool OpenState { get; set; }
	public string FollowTarget { get; set; }
	public int Color { get; set; }
	public int HUDLength { get; set; }
	public float CurrentValue { get; set; }
	public Vector3 Offset { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7795F44 Offset: 0x7795F44 VA: 0x7795F44
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x7795F4C Offset: 0x7795F4C VA: 0x7795F4C
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7795F54 Offset: 0x7795F54 VA: 0x7795F54
	public string get_FollowTarget() { }

	[CompilerGenerated]
	// RVA: 0x7795F5C Offset: 0x7795F5C VA: 0x7795F5C
	private void set_FollowTarget(string value) { }

	[CompilerGenerated]
	// RVA: 0x7795F64 Offset: 0x7795F64 VA: 0x7795F64
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x7795F6C Offset: 0x7795F6C VA: 0x7795F6C
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x7795F74 Offset: 0x7795F74 VA: 0x7795F74
	public int get_HUDLength() { }

	[CompilerGenerated]
	// RVA: 0x7795F7C Offset: 0x7795F7C VA: 0x7795F7C
	private void set_HUDLength(int value) { }

	[CompilerGenerated]
	// RVA: 0x7795F84 Offset: 0x7795F84 VA: 0x7795F84
	public float get_CurrentValue() { }

	[CompilerGenerated]
	// RVA: 0x7795F8C Offset: 0x7795F8C VA: 0x7795F8C
	private void set_CurrentValue(float value) { }

	[CompilerGenerated]
	// RVA: 0x7795F94 Offset: 0x7795F94 VA: 0x7795F94
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x7795FA0 Offset: 0x7795FA0 VA: 0x7795FA0
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7795FAC Offset: 0x7795FAC VA: 0x7795FAC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7795FB4 Offset: 0x7795FB4 VA: 0x7795FB4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7795FBC Offset: 0x7795FBC VA: 0x7795FBC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77961F0 Offset: 0x77961F0 VA: 0x77961F0
	public void OnDestroy() { }

	// RVA: 0x7796338 Offset: 0x7796338 VA: 0x7796338
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
