// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCameraRayCastHudRepItem // TypeDefIndex: 13943
{

	// Fields
	public const int PROP_ID_OPENSTATE = -277000;
	public const int PROP_ID_DISTANT = -277001;
	public const int PROP_ID_LAYERTYPE = -277002;
	public const int PROP_ID_CENTEROFFSET = -277003;
	public const int PROP_ID_ICONSPRITENAME = -277004;
	public const int PROP_ID_CLICKSIZE = -277005;
	public const int PROP_ID_SHOWHITPOINTEFFECT = -277006;
	public const int PROP_ID_HITPOINTEFFECT = -277007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<float> OnDistantChangeEvent; // 0x20
	public Action<int> OnLayerTypeChangeEvent; // 0x28
	public Action<Vector2> OnCenterOffsetChangeEvent; // 0x30
	public Action<string> OnIconSpriteNameChangeEvent; // 0x38
	public Action<Vector2> OnClickSizeChangeEvent; // 0x40
	public Action<bool> OnShowHitPointEffectChangeEvent; // 0x48
	public Action<string> OnHitPointEffectChangeEvent; // 0x50
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <Distant>k__BackingField; // 0x5C
	[CompilerGenerated]
	private int <LayerType>k__BackingField; // 0x60
	[CompilerGenerated]
	private Vector2 <CenterOffset>k__BackingField; // 0x64
	[CompilerGenerated]
	private string <IconSpriteName>k__BackingField; // 0x70
	[CompilerGenerated]
	private Vector2 <ClickSize>k__BackingField; // 0x78
	[CompilerGenerated]
	private bool <ShowHitPointEffect>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <HitPointEffect>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x90

	// Properties
	public bool OpenState { get; set; }
	public float Distant { get; set; }
	public int LayerType { get; set; }
	public Vector2 CenterOffset { get; set; }
	public string IconSpriteName { get; set; }
	public Vector2 ClickSize { get; set; }
	public bool ShowHitPointEffect { get; set; }
	public string HitPointEffect { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EB0B38 Offset: 0x6EB0B38 VA: 0x6EB0B38
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x6EB0B40 Offset: 0x6EB0B40 VA: 0x6EB0B40
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0B48 Offset: 0x6EB0B48 VA: 0x6EB0B48
	public float get_Distant() { }

	[CompilerGenerated]
	// RVA: 0x6EB0B50 Offset: 0x6EB0B50 VA: 0x6EB0B50
	private void set_Distant(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0B58 Offset: 0x6EB0B58 VA: 0x6EB0B58
	public int get_LayerType() { }

	[CompilerGenerated]
	// RVA: 0x6EB0B60 Offset: 0x6EB0B60 VA: 0x6EB0B60
	private void set_LayerType(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0B68 Offset: 0x6EB0B68 VA: 0x6EB0B68
	public Vector2 get_CenterOffset() { }

	[CompilerGenerated]
	// RVA: 0x6EB0B70 Offset: 0x6EB0B70 VA: 0x6EB0B70
	private void set_CenterOffset(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0B78 Offset: 0x6EB0B78 VA: 0x6EB0B78
	public string get_IconSpriteName() { }

	[CompilerGenerated]
	// RVA: 0x6EB0B80 Offset: 0x6EB0B80 VA: 0x6EB0B80
	private void set_IconSpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0B88 Offset: 0x6EB0B88 VA: 0x6EB0B88
	public Vector2 get_ClickSize() { }

	[CompilerGenerated]
	// RVA: 0x6EB0B90 Offset: 0x6EB0B90 VA: 0x6EB0B90
	private void set_ClickSize(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0B98 Offset: 0x6EB0B98 VA: 0x6EB0B98
	public bool get_ShowHitPointEffect() { }

	[CompilerGenerated]
	// RVA: 0x6EB0BA0 Offset: 0x6EB0BA0 VA: 0x6EB0BA0
	private void set_ShowHitPointEffect(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0BA8 Offset: 0x6EB0BA8 VA: 0x6EB0BA8
	public string get_HitPointEffect() { }

	[CompilerGenerated]
	// RVA: 0x6EB0BB0 Offset: 0x6EB0BB0 VA: 0x6EB0BB0
	private void set_HitPointEffect(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0BB8 Offset: 0x6EB0BB8 VA: 0x6EB0BB8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB0BC0 Offset: 0x6EB0BC0 VA: 0x6EB0BC0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB0BC8 Offset: 0x6EB0BC8 VA: 0x6EB0BC8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB0E5C Offset: 0x6EB0E5C VA: 0x6EB0E5C
	public void OnDestroy() { }

	// RVA: 0x6EB0FC4 Offset: 0x6EB0FC4 VA: 0x6EB0FC4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
