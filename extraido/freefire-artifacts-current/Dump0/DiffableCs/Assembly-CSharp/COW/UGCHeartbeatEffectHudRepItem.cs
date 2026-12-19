// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHeartbeatEffectHudRepItem // TypeDefIndex: 13993
{

	// Fields
	public const int PROP_ID_OPENSTATE = -254000;
	public const int PROP_ID_PLAYSPEED = -254001;
	public const int PROP_ID_COLOR = -254002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<float> OnPlaySpeedChangeEvent; // 0x20
	public Action<int> OnColorChangeEvent; // 0x28
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x30
	[CompilerGenerated]
	private float <PlaySpeed>k__BackingField; // 0x34
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public bool OpenState { get; set; }
	public float PlaySpeed { get; set; }
	public int Color { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7128D48 Offset: 0x7128D48 VA: 0x7128D48
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x7128D50 Offset: 0x7128D50 VA: 0x7128D50
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7128D58 Offset: 0x7128D58 VA: 0x7128D58
	public float get_PlaySpeed() { }

	[CompilerGenerated]
	// RVA: 0x7128D60 Offset: 0x7128D60 VA: 0x7128D60
	private void set_PlaySpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x7128D68 Offset: 0x7128D68 VA: 0x7128D68
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x7128D70 Offset: 0x7128D70 VA: 0x7128D70
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x7128D78 Offset: 0x7128D78 VA: 0x7128D78
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7128D80 Offset: 0x7128D80 VA: 0x7128D80
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7128D88 Offset: 0x7128D88 VA: 0x7128D88
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7128F3C Offset: 0x7128F3C VA: 0x7128F3C
	public void OnDestroy() { }

	// RVA: 0x7129054 Offset: 0x7129054 VA: 0x7129054
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
