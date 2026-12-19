// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHintButtonHudRepItem // TypeDefIndex: 13996
{

	// Fields
	public const int PROP_ID_ICON = -253000;
	public const int PROP_ID_TEXT = -253001;
	public const int PROP_ID_EFFECTACTIVE = -253002;
	public const int PROP_ID_NORMALIZEDPOSITION = -253003;
	public const int PROP_ID_LOCSWITCH = -253004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnIconChangeEvent; // 0x18
	public Action<string> OnTextChangeEvent; // 0x20
	public Action<bool> OnEffectActiveChangeEvent; // 0x28
	public Action<Vector3> OnNormalizedPositionChangeEvent; // 0x30
	public Action<bool> OnLocSwitchChangeEvent; // 0x38
	[CompilerGenerated]
	private string <Icon>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <Text>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <EffectActive>k__BackingField; // 0x50
	[CompilerGenerated]
	private Vector3 <NormalizedPosition>k__BackingField; // 0x54
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x68

	// Properties
	public string Icon { get; set; }
	public string Text { get; set; }
	public bool EffectActive { get; set; }
	public Vector3 NormalizedPosition { get; set; }
	public bool LocSwitch { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7129D48 Offset: 0x7129D48 VA: 0x7129D48
	public string get_Icon() { }

	[CompilerGenerated]
	// RVA: 0x7129D50 Offset: 0x7129D50 VA: 0x7129D50
	private void set_Icon(string value) { }

	[CompilerGenerated]
	// RVA: 0x7129D58 Offset: 0x7129D58 VA: 0x7129D58
	public string get_Text() { }

	[CompilerGenerated]
	// RVA: 0x7129D60 Offset: 0x7129D60 VA: 0x7129D60
	private void set_Text(string value) { }

	[CompilerGenerated]
	// RVA: 0x7129D68 Offset: 0x7129D68 VA: 0x7129D68
	public bool get_EffectActive() { }

	[CompilerGenerated]
	// RVA: 0x7129D70 Offset: 0x7129D70 VA: 0x7129D70
	private void set_EffectActive(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7129D78 Offset: 0x7129D78 VA: 0x7129D78
	public Vector3 get_NormalizedPosition() { }

	[CompilerGenerated]
	// RVA: 0x7129D84 Offset: 0x7129D84 VA: 0x7129D84
	private void set_NormalizedPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7129D90 Offset: 0x7129D90 VA: 0x7129D90
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x7129D98 Offset: 0x7129D98 VA: 0x7129D98
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7129DA0 Offset: 0x7129DA0 VA: 0x7129DA0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7129DA8 Offset: 0x7129DA8 VA: 0x7129DA8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7129DB0 Offset: 0x7129DB0 VA: 0x7129DB0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7129FD0 Offset: 0x7129FD0 VA: 0x7129FD0
	public void OnDestroy() { }

	// RVA: 0x712A108 Offset: 0x712A108 VA: 0x712A108
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
