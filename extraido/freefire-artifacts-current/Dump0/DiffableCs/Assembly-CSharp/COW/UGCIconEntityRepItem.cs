// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCIconEntityRepItem // TypeDefIndex: 14020
{

	// Fields
	public const int PROP_ID_ICONTYPE = -245000;
	public const int PROP_ID_COLOR = -245001;
	public const int PROP_ID_FOLLOWTARGET = -245002;
	public const int PROP_ID_IGNOREDEPTH = -245003;
	public const int PROP_ID_ALWAYSINSCREEN = -245004;
	public const int PROP_ID_ISBILLBOARD = -245005;
	public const int PROP_ID_RENDERTYPE = -245006;
	public const int PROP_ID_WIDTH = -245007;
	public const int PROP_ID_HEIGHT = -245008;
	public const int PROP_ID_OFFSET = -245009;
	public const int PROP_ID_VISIBLEPLAYERS = -245010;
	public const int PROP_ID_DEPTH = -245011;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnIconTypeChangeEvent; // 0x18
	public Action<int> OnColorChangeEvent; // 0x20
	public Action<string> OnFollowTargetChangeEvent; // 0x28
	public Action<bool> OnIgnoreDepthChangeEvent; // 0x30
	public Action<bool> OnAlwaysInScreenChangeEvent; // 0x38
	public Action<bool> OnIsBillboardChangeEvent; // 0x40
	public Action<int> OnRenderTypeChangeEvent; // 0x48
	public Action<int> OnWidthChangeEvent; // 0x50
	public Action<int> OnHeightChangeEvent; // 0x58
	public Action<Vector3> OnOffsetChangeEvent; // 0x60
	public Action<List<object>> OnVisiblePlayersChangeEvent; // 0x68
	public Action<int> OnDepthChangeEvent; // 0x70
	[CompilerGenerated]
	private string <IconType>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <FollowTarget>k__BackingField; // 0x88
	[CompilerGenerated]
	private bool <IgnoreDepth>k__BackingField; // 0x90
	[CompilerGenerated]
	private bool <AlwaysInScreen>k__BackingField; // 0x91
	[CompilerGenerated]
	private bool <IsBillboard>k__BackingField; // 0x92
	[CompilerGenerated]
	private int <RenderType>k__BackingField; // 0x94
	[CompilerGenerated]
	private int <Width>k__BackingField; // 0x98
	[CompilerGenerated]
	private int <Height>k__BackingField; // 0x9C
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0xA0
	[CompilerGenerated]
	private List<object> <VisiblePlayers>k__BackingField; // 0xB0
	[CompilerGenerated]
	private int <Depth>k__BackingField; // 0xB8
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xC0

	// Properties
	public string IconType { get; set; }
	public int Color { get; set; }
	public string FollowTarget { get; set; }
	public bool IgnoreDepth { get; set; }
	public bool AlwaysInScreen { get; set; }
	public bool IsBillboard { get; set; }
	public int RenderType { get; set; }
	public int Width { get; set; }
	public int Height { get; set; }
	public Vector3 Offset { get; set; }
	public List<object> VisiblePlayers { get; set; }
	public int Depth { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724DE1C Offset: 0x724DE1C VA: 0x724DE1C
	public string get_IconType() { }

	[CompilerGenerated]
	// RVA: 0x724DE24 Offset: 0x724DE24 VA: 0x724DE24
	private void set_IconType(string value) { }

	[CompilerGenerated]
	// RVA: 0x724DE2C Offset: 0x724DE2C VA: 0x724DE2C
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x724DE34 Offset: 0x724DE34 VA: 0x724DE34
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x724DE3C Offset: 0x724DE3C VA: 0x724DE3C
	public string get_FollowTarget() { }

	[CompilerGenerated]
	// RVA: 0x724DE44 Offset: 0x724DE44 VA: 0x724DE44
	private void set_FollowTarget(string value) { }

	[CompilerGenerated]
	// RVA: 0x724DE4C Offset: 0x724DE4C VA: 0x724DE4C
	public bool get_IgnoreDepth() { }

	[CompilerGenerated]
	// RVA: 0x724DE54 Offset: 0x724DE54 VA: 0x724DE54
	private void set_IgnoreDepth(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724DE5C Offset: 0x724DE5C VA: 0x724DE5C
	public bool get_AlwaysInScreen() { }

	[CompilerGenerated]
	// RVA: 0x724DE64 Offset: 0x724DE64 VA: 0x724DE64
	private void set_AlwaysInScreen(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724DE6C Offset: 0x724DE6C VA: 0x724DE6C
	public bool get_IsBillboard() { }

	[CompilerGenerated]
	// RVA: 0x724DE74 Offset: 0x724DE74 VA: 0x724DE74
	private void set_IsBillboard(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724DE7C Offset: 0x724DE7C VA: 0x724DE7C
	public int get_RenderType() { }

	[CompilerGenerated]
	// RVA: 0x724DE84 Offset: 0x724DE84 VA: 0x724DE84
	private void set_RenderType(int value) { }

	[CompilerGenerated]
	// RVA: 0x724DE8C Offset: 0x724DE8C VA: 0x724DE8C
	public int get_Width() { }

	[CompilerGenerated]
	// RVA: 0x724DE94 Offset: 0x724DE94 VA: 0x724DE94
	private void set_Width(int value) { }

	[CompilerGenerated]
	// RVA: 0x724DE9C Offset: 0x724DE9C VA: 0x724DE9C
	public int get_Height() { }

	[CompilerGenerated]
	// RVA: 0x724DEA4 Offset: 0x724DEA4 VA: 0x724DEA4
	private void set_Height(int value) { }

	[CompilerGenerated]
	// RVA: 0x724DEAC Offset: 0x724DEAC VA: 0x724DEAC
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x724DEB8 Offset: 0x724DEB8 VA: 0x724DEB8
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x724DEC4 Offset: 0x724DEC4 VA: 0x724DEC4
	public List<object> get_VisiblePlayers() { }

	[CompilerGenerated]
	// RVA: 0x724DECC Offset: 0x724DECC VA: 0x724DECC
	private void set_VisiblePlayers(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x724DED4 Offset: 0x724DED4 VA: 0x724DED4
	public int get_Depth() { }

	[CompilerGenerated]
	// RVA: 0x724DEDC Offset: 0x724DEDC VA: 0x724DEDC
	private void set_Depth(int value) { }

	[CompilerGenerated]
	// RVA: 0x724DEE4 Offset: 0x724DEE4 VA: 0x724DEE4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724DEEC Offset: 0x724DEEC VA: 0x724DEEC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724DEF4 Offset: 0x724DEF4 VA: 0x724DEF4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724E220 Offset: 0x724E220 VA: 0x724E220
	public void OnDestroy() { }

	// RVA: 0x724E3C8 Offset: 0x724E3C8 VA: 0x724E3C8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
