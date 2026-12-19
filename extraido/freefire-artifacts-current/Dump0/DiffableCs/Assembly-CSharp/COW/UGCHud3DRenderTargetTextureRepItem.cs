// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHud3DRenderTargetTextureRepItem // TypeDefIndex: 14000
{

	// Fields
	public const int PROP_ID_RESOURCEID = -506000;
	public const int PROP_ID_PREFABENTITY = -506001;
	public const int PROP_ID_SCALE = -506002;
	public const int PROP_ID_ROTATION = -506003;
	public const int PROP_ID_POSITION = -506004;
	public const int PROP_ID_REALTIMERENDER = -506005;
	public const int PROP_ID_RESOLUTION = -506006;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnResourceIDChangeEvent; // 0x18
	public Action<string> OnPrefabEntityChangeEvent; // 0x20
	public Action<Vector3> OnScaleChangeEvent; // 0x28
	public Action<Vector3> OnRotationChangeEvent; // 0x30
	public Action<Vector3> OnPositionChangeEvent; // 0x38
	public Action<bool> OnRealtimeRenderChangeEvent; // 0x40
	public Action<Vector2> OnResolutionChangeEvent; // 0x48
	[CompilerGenerated]
	private string <ResourceID>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <PrefabEntity>k__BackingField; // 0x58
	[CompilerGenerated]
	private Vector3 <Scale>k__BackingField; // 0x60
	[CompilerGenerated]
	private Vector3 <Rotation>k__BackingField; // 0x6C
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; // 0x78
	[CompilerGenerated]
	private bool <RealtimeRender>k__BackingField; // 0x84
	[CompilerGenerated]
	private Vector2 <Resolution>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x90

	// Properties
	public string ResourceID { get; set; }
	public string PrefabEntity { get; set; }
	public Vector3 Scale { get; set; }
	public Vector3 Rotation { get; set; }
	public Vector3 Position { get; set; }
	public bool RealtimeRender { get; set; }
	public Vector2 Resolution { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x712B388 Offset: 0x712B388 VA: 0x712B388
	public string get_ResourceID() { }

	[CompilerGenerated]
	// RVA: 0x712B390 Offset: 0x712B390 VA: 0x712B390
	private void set_ResourceID(string value) { }

	[CompilerGenerated]
	// RVA: 0x712B398 Offset: 0x712B398 VA: 0x712B398
	public string get_PrefabEntity() { }

	[CompilerGenerated]
	// RVA: 0x712B3A0 Offset: 0x712B3A0 VA: 0x712B3A0
	private void set_PrefabEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x712B3A8 Offset: 0x712B3A8 VA: 0x712B3A8
	public Vector3 get_Scale() { }

	[CompilerGenerated]
	// RVA: 0x712B3B4 Offset: 0x712B3B4 VA: 0x712B3B4
	private void set_Scale(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x712B3C0 Offset: 0x712B3C0 VA: 0x712B3C0
	public Vector3 get_Rotation() { }

	[CompilerGenerated]
	// RVA: 0x712B3CC Offset: 0x712B3CC VA: 0x712B3CC
	private void set_Rotation(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x712B3D8 Offset: 0x712B3D8 VA: 0x712B3D8
	public Vector3 get_Position() { }

	[CompilerGenerated]
	// RVA: 0x712B3E4 Offset: 0x712B3E4 VA: 0x712B3E4
	private void set_Position(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x712B3F0 Offset: 0x712B3F0 VA: 0x712B3F0
	public bool get_RealtimeRender() { }

	[CompilerGenerated]
	// RVA: 0x712B3F8 Offset: 0x712B3F8 VA: 0x712B3F8
	private void set_RealtimeRender(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712B400 Offset: 0x712B400 VA: 0x712B400
	public Vector2 get_Resolution() { }

	[CompilerGenerated]
	// RVA: 0x712B408 Offset: 0x712B408 VA: 0x712B408
	private void set_Resolution(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x712B410 Offset: 0x712B410 VA: 0x712B410
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x712B418 Offset: 0x712B418 VA: 0x712B418
	private void set_UGCEntityID(string value) { }

	// RVA: 0x712B420 Offset: 0x712B420 VA: 0x712B420
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x712B690 Offset: 0x712B690 VA: 0x712B690
	public void OnDestroy() { }

	// RVA: 0x712B7E8 Offset: 0x712B7E8 VA: 0x712B7E8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
