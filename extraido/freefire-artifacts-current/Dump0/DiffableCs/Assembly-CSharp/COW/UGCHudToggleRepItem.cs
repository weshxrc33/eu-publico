// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudToggleRepItem // TypeDefIndex: 14015
{

	// Fields
	public const int PROP_ID_ALPHA = -352000;
	public const int PROP_ID_UNSELECTEDSPRITE = -352001;
	public const int PROP_ID_UNSELECTEDTYPE = -352002;
	public const int PROP_ID_UNSELECTEDCOLOR = -352003;
	public const int PROP_ID_SELECTEDSPRITE = -352004;
	public const int PROP_ID_SELECTEDTYPE = -352005;
	public const int PROP_ID_SELECTEDCOLOR = -352006;
	public const int PROP_ID_DISABLECOLLIDER = -352007;
	public const int PROP_ID_VALUE = -352008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnAlphaChangeEvent; // 0x18
	public Action<string> OnUnSelectedSpriteChangeEvent; // 0x20
	public Action<int> OnUnSelectedTypeChangeEvent; // 0x28
	public Action<int> OnUnSelectedColorChangeEvent; // 0x30
	public Action<string> OnSelectedSpriteChangeEvent; // 0x38
	public Action<int> OnSelectedTypeChangeEvent; // 0x40
	public Action<int> OnSelectedColorChangeEvent; // 0x48
	public Action<bool> OnDisableColliderChangeEvent; // 0x50
	public Action<bool> OnValueChangeEvent; // 0x58
	[CompilerGenerated]
	private float <Alpha>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <UnSelectedSprite>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <UnSelectedType>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <UnSelectedColor>k__BackingField; // 0x74
	[CompilerGenerated]
	private string <SelectedSprite>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <SelectedType>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <SelectedColor>k__BackingField; // 0x84
	[CompilerGenerated]
	private bool <DisableCollider>k__BackingField; // 0x88
	[CompilerGenerated]
	private bool <Value>k__BackingField; // 0x89
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x90

	// Properties
	public float Alpha { get; set; }
	public string UnSelectedSprite { get; set; }
	public int UnSelectedType { get; set; }
	public int UnSelectedColor { get; set; }
	public string SelectedSprite { get; set; }
	public int SelectedType { get; set; }
	public int SelectedColor { get; set; }
	public bool DisableCollider { get; set; }
	public bool Value { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724BE34 Offset: 0x724BE34 VA: 0x724BE34
	public float get_Alpha() { }

	[CompilerGenerated]
	// RVA: 0x724BE3C Offset: 0x724BE3C VA: 0x724BE3C
	private void set_Alpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x724BE44 Offset: 0x724BE44 VA: 0x724BE44
	public string get_UnSelectedSprite() { }

	[CompilerGenerated]
	// RVA: 0x724BE4C Offset: 0x724BE4C VA: 0x724BE4C
	private void set_UnSelectedSprite(string value) { }

	[CompilerGenerated]
	// RVA: 0x724BE54 Offset: 0x724BE54 VA: 0x724BE54
	public int get_UnSelectedType() { }

	[CompilerGenerated]
	// RVA: 0x724BE5C Offset: 0x724BE5C VA: 0x724BE5C
	private void set_UnSelectedType(int value) { }

	[CompilerGenerated]
	// RVA: 0x724BE64 Offset: 0x724BE64 VA: 0x724BE64
	public int get_UnSelectedColor() { }

	[CompilerGenerated]
	// RVA: 0x724BE6C Offset: 0x724BE6C VA: 0x724BE6C
	private void set_UnSelectedColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x724BE74 Offset: 0x724BE74 VA: 0x724BE74
	public string get_SelectedSprite() { }

	[CompilerGenerated]
	// RVA: 0x724BE7C Offset: 0x724BE7C VA: 0x724BE7C
	private void set_SelectedSprite(string value) { }

	[CompilerGenerated]
	// RVA: 0x724BE84 Offset: 0x724BE84 VA: 0x724BE84
	public int get_SelectedType() { }

	[CompilerGenerated]
	// RVA: 0x724BE8C Offset: 0x724BE8C VA: 0x724BE8C
	private void set_SelectedType(int value) { }

	[CompilerGenerated]
	// RVA: 0x724BE94 Offset: 0x724BE94 VA: 0x724BE94
	public int get_SelectedColor() { }

	[CompilerGenerated]
	// RVA: 0x724BE9C Offset: 0x724BE9C VA: 0x724BE9C
	private void set_SelectedColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x724BEA4 Offset: 0x724BEA4 VA: 0x724BEA4
	public bool get_DisableCollider() { }

	[CompilerGenerated]
	// RVA: 0x724BEAC Offset: 0x724BEAC VA: 0x724BEAC
	private void set_DisableCollider(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724BEB4 Offset: 0x724BEB4 VA: 0x724BEB4
	public bool get_Value() { }

	[CompilerGenerated]
	// RVA: 0x724BEBC Offset: 0x724BEBC VA: 0x724BEBC
	private void set_Value(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724BEC4 Offset: 0x724BEC4 VA: 0x724BEC4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724BECC Offset: 0x724BECC VA: 0x724BECC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724BED4 Offset: 0x724BED4 VA: 0x724BED4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724C180 Offset: 0x724C180 VA: 0x724C180
	public void OnDestroy() { }

	// RVA: 0x724C2F8 Offset: 0x724C2F8 VA: 0x724C2F8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
