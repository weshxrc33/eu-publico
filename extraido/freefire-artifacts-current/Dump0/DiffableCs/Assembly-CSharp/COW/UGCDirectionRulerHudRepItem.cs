// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCDirectionRulerHudRepItem // TypeDefIndex: 13965
{

	// Fields
	public const int PROP_ID_OPENSTATE = -367000;
	public const int PROP_ID_SHOWTAG = -367001;
	public const int PROP_ID_TARGETICONS = -367002;
	public const int PROP_ID_TARGETICONCOLORS = -367003;
	public const int PROP_ID_STATICICONS = -367004;
	public const int PROP_ID_STATICICONCOLORS = -367005;
	public const int PROP_ID_ICONISALWAYSSHOWN = -367006;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnShowTagChangeEvent; // 0x20
	public Action<Dictionary<object, object>> OnTargetIconsChangeEvent; // 0x28
	public Action<Dictionary<object, object>> OnTargetIconColorsChangeEvent; // 0x30
	public Action<Dictionary<object, object>> OnStaticIconsChangeEvent; // 0x38
	public Action<Dictionary<object, object>> OnStaticIconColorsChangeEvent; // 0x40
	public Action<bool> OnIconIsAlwaysShownChangeEvent; // 0x48
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <ShowTag>k__BackingField; // 0x51
	[CompilerGenerated]
	private Dictionary<object, object> <TargetIcons>k__BackingField; // 0x58
	[CompilerGenerated]
	private Dictionary<object, object> <TargetIconColors>k__BackingField; // 0x60
	[CompilerGenerated]
	private Dictionary<object, object> <StaticIcons>k__BackingField; // 0x68
	[CompilerGenerated]
	private Dictionary<object, object> <StaticIconColors>k__BackingField; // 0x70
	[CompilerGenerated]
	private bool <IconIsAlwaysShown>k__BackingField; // 0x78
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x80

	// Properties
	public bool OpenState { get; set; }
	public bool ShowTag { get; set; }
	public Dictionary<object, object> TargetIcons { get; set; }
	public Dictionary<object, object> TargetIconColors { get; set; }
	public Dictionary<object, object> StaticIcons { get; set; }
	public Dictionary<object, object> StaticIconColors { get; set; }
	public bool IconIsAlwaysShown { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FC7E3C Offset: 0x6FC7E3C VA: 0x6FC7E3C
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x6FC7E44 Offset: 0x6FC7E44 VA: 0x6FC7E44
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC7E4C Offset: 0x6FC7E4C VA: 0x6FC7E4C
	public bool get_ShowTag() { }

	[CompilerGenerated]
	// RVA: 0x6FC7E54 Offset: 0x6FC7E54 VA: 0x6FC7E54
	private void set_ShowTag(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC7E5C Offset: 0x6FC7E5C VA: 0x6FC7E5C
	public Dictionary<object, object> get_TargetIcons() { }

	[CompilerGenerated]
	// RVA: 0x6FC7E64 Offset: 0x6FC7E64 VA: 0x6FC7E64
	private void set_TargetIcons(Dictionary<object, object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FC7E6C Offset: 0x6FC7E6C VA: 0x6FC7E6C
	public Dictionary<object, object> get_TargetIconColors() { }

	[CompilerGenerated]
	// RVA: 0x6FC7E74 Offset: 0x6FC7E74 VA: 0x6FC7E74
	private void set_TargetIconColors(Dictionary<object, object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FC7E7C Offset: 0x6FC7E7C VA: 0x6FC7E7C
	public Dictionary<object, object> get_StaticIcons() { }

	[CompilerGenerated]
	// RVA: 0x6FC7E84 Offset: 0x6FC7E84 VA: 0x6FC7E84
	private void set_StaticIcons(Dictionary<object, object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FC7E8C Offset: 0x6FC7E8C VA: 0x6FC7E8C
	public Dictionary<object, object> get_StaticIconColors() { }

	[CompilerGenerated]
	// RVA: 0x6FC7E94 Offset: 0x6FC7E94 VA: 0x6FC7E94
	private void set_StaticIconColors(Dictionary<object, object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FC7E9C Offset: 0x6FC7E9C VA: 0x6FC7E9C
	public bool get_IconIsAlwaysShown() { }

	[CompilerGenerated]
	// RVA: 0x6FC7EA4 Offset: 0x6FC7EA4 VA: 0x6FC7EA4
	private void set_IconIsAlwaysShown(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC7EAC Offset: 0x6FC7EAC VA: 0x6FC7EAC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC7EB4 Offset: 0x6FC7EB4 VA: 0x6FC7EB4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC7EBC Offset: 0x6FC7EBC VA: 0x6FC7EBC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC8140 Offset: 0x6FC8140 VA: 0x6FC8140
	public void OnDestroy() { }

	// RVA: 0x6FC8298 Offset: 0x6FC8298 VA: 0x6FC8298
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
