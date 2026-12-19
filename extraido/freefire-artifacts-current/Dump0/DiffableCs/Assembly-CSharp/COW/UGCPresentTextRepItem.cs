// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPresentTextRepItem // TypeDefIndex: 14089
{

	// Fields
	public const int PROP_ID_TEXTKEY = -36000;
	public const int PROP_ID_COLOR = -36001;
	public const int PROP_ID_SCALE = -36002;
	public const int PROP_ID_OFFSET = -36003;
	public const int PROP_ID_FOLLOWTARGET = -36004;
	public const int PROP_ID_IGNOREDEPTH = -36005;
	public const int PROP_ID_ISBILLBOARD = -36006;
	public const int PROP_ID_ROTATOR = -36007;
	public const int PROP_ID_SCALEVECTOR = -36008;
	public const int PROP_ID_FONTSIZE = -36009;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTextKeyChangeEvent; // 0x18
	public Action<int> OnColorChangeEvent; // 0x20
	public Action<float> OnScaleChangeEvent; // 0x28
	public Action<Vector3> OnOffsetChangeEvent; // 0x30
	public Action<string> OnFollowTargetChangeEvent; // 0x38
	public Action<bool> OnIgnoreDepthChangeEvent; // 0x40
	public Action<bool> OnIsBillboardChangeEvent; // 0x48
	public Action<Vector3> OnRotatorChangeEvent; // 0x50
	public Action<Vector3> OnScaleVectorChangeEvent; // 0x58
	public Action<int> OnFontSizeChangeEvent; // 0x60
	[CompilerGenerated]
	private string <TextKey>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0x70
	[CompilerGenerated]
	private float <Scale>k__BackingField; // 0x74
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0x78
	[CompilerGenerated]
	private string <FollowTarget>k__BackingField; // 0x88
	[CompilerGenerated]
	private bool <IgnoreDepth>k__BackingField; // 0x90
	[CompilerGenerated]
	private bool <IsBillboard>k__BackingField; // 0x91
	[CompilerGenerated]
	private Vector3 <Rotator>k__BackingField; // 0x94
	[CompilerGenerated]
	private Vector3 <ScaleVector>k__BackingField; // 0xA0
	[CompilerGenerated]
	private int <FontSize>k__BackingField; // 0xAC
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xB0

	// Properties
	public string TextKey { get; set; }
	public int Color { get; set; }
	public float Scale { get; set; }
	public Vector3 Offset { get; set; }
	public string FollowTarget { get; set; }
	public bool IgnoreDepth { get; set; }
	public bool IsBillboard { get; set; }
	public Vector3 Rotator { get; set; }
	public Vector3 ScaleVector { get; set; }
	public int FontSize { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7794B60 Offset: 0x7794B60 VA: 0x7794B60
	public string get_TextKey() { }

	[CompilerGenerated]
	// RVA: 0x7794B68 Offset: 0x7794B68 VA: 0x7794B68
	private void set_TextKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x7794B70 Offset: 0x7794B70 VA: 0x7794B70
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x7794B78 Offset: 0x7794B78 VA: 0x7794B78
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x7794B80 Offset: 0x7794B80 VA: 0x7794B80
	public float get_Scale() { }

	[CompilerGenerated]
	// RVA: 0x7794B88 Offset: 0x7794B88 VA: 0x7794B88
	private void set_Scale(float value) { }

	[CompilerGenerated]
	// RVA: 0x7794B90 Offset: 0x7794B90 VA: 0x7794B90
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x7794B9C Offset: 0x7794B9C VA: 0x7794B9C
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7794BA8 Offset: 0x7794BA8 VA: 0x7794BA8
	public string get_FollowTarget() { }

	[CompilerGenerated]
	// RVA: 0x7794BB0 Offset: 0x7794BB0 VA: 0x7794BB0
	private void set_FollowTarget(string value) { }

	[CompilerGenerated]
	// RVA: 0x7794BB8 Offset: 0x7794BB8 VA: 0x7794BB8
	public bool get_IgnoreDepth() { }

	[CompilerGenerated]
	// RVA: 0x7794BC0 Offset: 0x7794BC0 VA: 0x7794BC0
	private void set_IgnoreDepth(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7794BC8 Offset: 0x7794BC8 VA: 0x7794BC8
	public bool get_IsBillboard() { }

	[CompilerGenerated]
	// RVA: 0x7794BD0 Offset: 0x7794BD0 VA: 0x7794BD0
	private void set_IsBillboard(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7794BD8 Offset: 0x7794BD8 VA: 0x7794BD8
	public Vector3 get_Rotator() { }

	[CompilerGenerated]
	// RVA: 0x7794BE4 Offset: 0x7794BE4 VA: 0x7794BE4
	private void set_Rotator(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7794BF0 Offset: 0x7794BF0 VA: 0x7794BF0
	public Vector3 get_ScaleVector() { }

	[CompilerGenerated]
	// RVA: 0x7794BFC Offset: 0x7794BFC VA: 0x7794BFC
	private void set_ScaleVector(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7794C08 Offset: 0x7794C08 VA: 0x7794C08
	public int get_FontSize() { }

	[CompilerGenerated]
	// RVA: 0x7794C10 Offset: 0x7794C10 VA: 0x7794C10
	private void set_FontSize(int value) { }

	[CompilerGenerated]
	// RVA: 0x7794C18 Offset: 0x7794C18 VA: 0x7794C18
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7794C20 Offset: 0x7794C20 VA: 0x7794C20
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7794C28 Offset: 0x7794C28 VA: 0x7794C28
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7794EF8 Offset: 0x7794EF8 VA: 0x7794EF8
	public void OnDestroy() { }

	// RVA: 0x7795080 Offset: 0x7795080 VA: 0x7795080
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
