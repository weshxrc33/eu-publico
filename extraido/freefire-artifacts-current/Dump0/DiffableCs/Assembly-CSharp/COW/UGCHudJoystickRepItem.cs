// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudJoystickRepItem // TypeDefIndex: 14007
{

	// Fields
	public const int PROP_ID_OFFSET = -389000;
	public const int PROP_ID_BACKGROUNDIMAGE = -389001;
	public const int PROP_ID_BACKGROUNDRADIUS = -389002;
	public const int PROP_ID_JOYSTICKCAPIMAGE = -389003;
	public const int PROP_ID_JOYSTICKCAPRADIUS = -389004;
	public const int PROP_ID_JOYSTICKCAPDRAGRADIUS = -389005;
	public const int PROP_ID_ARROWIMAGE = -389006;
	public const int PROP_ID_ARROWSIZE = -389007;
	public const int PROP_ID_ARROWOFFSET = -389008;
	public const int PROP_ID_ACTIVATEDALPHA = -389009;
	public const int PROP_ID_INACTIVATEDALPHA = -389010;
	public const int PROP_ID_DISABLECOLLIDER = -389011;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<Vector2> OnOffsetChangeEvent; // 0x18
	public Action<string> OnBackGroundImageChangeEvent; // 0x20
	public Action<int> OnBackGroundRadiusChangeEvent; // 0x28
	public Action<string> OnJoystickCapImageChangeEvent; // 0x30
	public Action<int> OnJoystickCapRadiusChangeEvent; // 0x38
	public Action<int> OnJoystickCapDragRadiusChangeEvent; // 0x40
	public Action<string> OnArrowImageChangeEvent; // 0x48
	public Action<Vector2> OnArrowSizeChangeEvent; // 0x50
	public Action<int> OnArrowOffsetChangeEvent; // 0x58
	public Action<float> OnActivatedAlphaChangeEvent; // 0x60
	public Action<float> OnInactivatedAlphaChangeEvent; // 0x68
	public Action<bool> OnDisableColliderChangeEvent; // 0x70
	[CompilerGenerated]
	private Vector2 <Offset>k__BackingField; // 0x78
	[CompilerGenerated]
	private string <BackGroundImage>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <BackGroundRadius>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <JoystickCapImage>k__BackingField; // 0x90
	[CompilerGenerated]
	private int <JoystickCapRadius>k__BackingField; // 0x98
	[CompilerGenerated]
	private int <JoystickCapDragRadius>k__BackingField; // 0x9C
	[CompilerGenerated]
	private string <ArrowImage>k__BackingField; // 0xA0
	[CompilerGenerated]
	private Vector2 <ArrowSize>k__BackingField; // 0xA8
	[CompilerGenerated]
	private int <ArrowOffset>k__BackingField; // 0xB0
	[CompilerGenerated]
	private float <ActivatedAlpha>k__BackingField; // 0xB4
	[CompilerGenerated]
	private float <InactivatedAlpha>k__BackingField; // 0xB8
	[CompilerGenerated]
	private bool <DisableCollider>k__BackingField; // 0xBC
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xC0

	// Properties
	public Vector2 Offset { get; set; }
	public string BackGroundImage { get; set; }
	public int BackGroundRadius { get; set; }
	public string JoystickCapImage { get; set; }
	public int JoystickCapRadius { get; set; }
	public int JoystickCapDragRadius { get; set; }
	public string ArrowImage { get; set; }
	public Vector2 ArrowSize { get; set; }
	public int ArrowOffset { get; set; }
	public float ActivatedAlpha { get; set; }
	public float InactivatedAlpha { get; set; }
	public bool DisableCollider { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x712EE3C Offset: 0x712EE3C VA: 0x712EE3C
	public Vector2 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x712EE44 Offset: 0x712EE44 VA: 0x712EE44
	private void set_Offset(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x712EE4C Offset: 0x712EE4C VA: 0x712EE4C
	public string get_BackGroundImage() { }

	[CompilerGenerated]
	// RVA: 0x712EE54 Offset: 0x712EE54 VA: 0x712EE54
	private void set_BackGroundImage(string value) { }

	[CompilerGenerated]
	// RVA: 0x712EE5C Offset: 0x712EE5C VA: 0x712EE5C
	public int get_BackGroundRadius() { }

	[CompilerGenerated]
	// RVA: 0x712EE64 Offset: 0x712EE64 VA: 0x712EE64
	private void set_BackGroundRadius(int value) { }

	[CompilerGenerated]
	// RVA: 0x712EE6C Offset: 0x712EE6C VA: 0x712EE6C
	public string get_JoystickCapImage() { }

	[CompilerGenerated]
	// RVA: 0x712EE74 Offset: 0x712EE74 VA: 0x712EE74
	private void set_JoystickCapImage(string value) { }

	[CompilerGenerated]
	// RVA: 0x712EE7C Offset: 0x712EE7C VA: 0x712EE7C
	public int get_JoystickCapRadius() { }

	[CompilerGenerated]
	// RVA: 0x712EE84 Offset: 0x712EE84 VA: 0x712EE84
	private void set_JoystickCapRadius(int value) { }

	[CompilerGenerated]
	// RVA: 0x712EE8C Offset: 0x712EE8C VA: 0x712EE8C
	public int get_JoystickCapDragRadius() { }

	[CompilerGenerated]
	// RVA: 0x712EE94 Offset: 0x712EE94 VA: 0x712EE94
	private void set_JoystickCapDragRadius(int value) { }

	[CompilerGenerated]
	// RVA: 0x712EE9C Offset: 0x712EE9C VA: 0x712EE9C
	public string get_ArrowImage() { }

	[CompilerGenerated]
	// RVA: 0x712EEA4 Offset: 0x712EEA4 VA: 0x712EEA4
	private void set_ArrowImage(string value) { }

	[CompilerGenerated]
	// RVA: 0x712EEAC Offset: 0x712EEAC VA: 0x712EEAC
	public Vector2 get_ArrowSize() { }

	[CompilerGenerated]
	// RVA: 0x712EEB4 Offset: 0x712EEB4 VA: 0x712EEB4
	private void set_ArrowSize(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x712EEBC Offset: 0x712EEBC VA: 0x712EEBC
	public int get_ArrowOffset() { }

	[CompilerGenerated]
	// RVA: 0x712EEC4 Offset: 0x712EEC4 VA: 0x712EEC4
	private void set_ArrowOffset(int value) { }

	[CompilerGenerated]
	// RVA: 0x712EECC Offset: 0x712EECC VA: 0x712EECC
	public float get_ActivatedAlpha() { }

	[CompilerGenerated]
	// RVA: 0x712EED4 Offset: 0x712EED4 VA: 0x712EED4
	private void set_ActivatedAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712EEDC Offset: 0x712EEDC VA: 0x712EEDC
	public float get_InactivatedAlpha() { }

	[CompilerGenerated]
	// RVA: 0x712EEE4 Offset: 0x712EEE4 VA: 0x712EEE4
	private void set_InactivatedAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712EEEC Offset: 0x712EEEC VA: 0x712EEEC
	public bool get_DisableCollider() { }

	[CompilerGenerated]
	// RVA: 0x712EEF4 Offset: 0x712EEF4 VA: 0x712EEF4
	private void set_DisableCollider(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712EEFC Offset: 0x712EEFC VA: 0x712EEFC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x712EF04 Offset: 0x712EF04 VA: 0x712EF04
	private void set_UGCEntityID(string value) { }

	// RVA: 0x712EF0C Offset: 0x712EF0C VA: 0x712EF0C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x712F234 Offset: 0x712F234 VA: 0x712F234
	public void OnDestroy() { }

	// RVA: 0x712F3DC Offset: 0x712F3DC VA: 0x712F3DC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
