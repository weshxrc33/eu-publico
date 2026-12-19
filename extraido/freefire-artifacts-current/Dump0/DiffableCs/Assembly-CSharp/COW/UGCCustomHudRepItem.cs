// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCustomHudRepItem // TypeDefIndex: 13963
{

	// Fields
	public const int PROP_ID_OPENSTATE = -22000;
	public const int PROP_ID_PREFABID = -22001;
	public const int PROP_ID_MAXWIDGETID = -22002;
	public const int PROP_ID_DEPTH = -22003;
	public const int PROP_ID_OPENPLAYERVIEW = -22004;
	public const int PROP_ID_WORLDPOSITION = -22005;
	public const int PROP_ID_INSCENE = -22006;
	public const int PROP_ID_ROTATION = -22007;
	public const int PROP_ID_SCALE = -22008;
	public const int PROP_ID_HUDASSETID = -22009;
	public const int PROP_ID_SCENEUIISBILLBOARD = -22010;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnPrefabIDChangeEvent; // 0x20
	public Action<int> OnMaxWidgetIDChangeEvent; // 0x28
	public Action<int> OnDepthChangeEvent; // 0x30
	public Action<bool> OnOpenPlayerViewChangeEvent; // 0x38
	public Action<Vector3> OnWorldPositionChangeEvent; // 0x40
	public Action<bool> OnInSceneChangeEvent; // 0x48
	public Action<Vector3> OnRotationChangeEvent; // 0x50
	public Action<Vector3> OnScaleChangeEvent; // 0x58
	public Action<string> OnHudAssetIDChangeEvent; // 0x60
	public Action<bool> OnSceneUIIsBillboardChangeEvent; // 0x68
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <PrefabID>k__BackingField; // 0x74
	[CompilerGenerated]
	private int <MaxWidgetID>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <Depth>k__BackingField; // 0x7C
	[CompilerGenerated]
	private bool <OpenPlayerView>k__BackingField; // 0x80
	[CompilerGenerated]
	private Vector3 <WorldPosition>k__BackingField; // 0x84
	[CompilerGenerated]
	private bool <InScene>k__BackingField; // 0x90
	[CompilerGenerated]
	private Vector3 <Rotation>k__BackingField; // 0x94
	[CompilerGenerated]
	private Vector3 <Scale>k__BackingField; // 0xA0
	[CompilerGenerated]
	private string <HudAssetID>k__BackingField; // 0xB0
	[CompilerGenerated]
	private bool <SceneUIIsBillboard>k__BackingField; // 0xB8
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xC0

	// Properties
	public bool OpenState { get; set; }
	public int PrefabID { get; set; }
	public int MaxWidgetID { get; set; }
	public int Depth { get; set; }
	public bool OpenPlayerView { get; set; }
	public Vector3 WorldPosition { get; set; }
	public bool InScene { get; set; }
	public Vector3 Rotation { get; set; }
	public Vector3 Scale { get; set; }
	public string HudAssetID { get; set; }
	public bool SceneUIIsBillboard { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FC6F1C Offset: 0x6FC6F1C VA: 0x6FC6F1C
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x6FC6F24 Offset: 0x6FC6F24 VA: 0x6FC6F24
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6F2C Offset: 0x6FC6F2C VA: 0x6FC6F2C
	public int get_PrefabID() { }

	[CompilerGenerated]
	// RVA: 0x6FC6F34 Offset: 0x6FC6F34 VA: 0x6FC6F34
	private void set_PrefabID(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6F3C Offset: 0x6FC6F3C VA: 0x6FC6F3C
	public int get_MaxWidgetID() { }

	[CompilerGenerated]
	// RVA: 0x6FC6F44 Offset: 0x6FC6F44 VA: 0x6FC6F44
	private void set_MaxWidgetID(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6F4C Offset: 0x6FC6F4C VA: 0x6FC6F4C
	public int get_Depth() { }

	[CompilerGenerated]
	// RVA: 0x6FC6F54 Offset: 0x6FC6F54 VA: 0x6FC6F54
	private void set_Depth(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6F5C Offset: 0x6FC6F5C VA: 0x6FC6F5C
	public bool get_OpenPlayerView() { }

	[CompilerGenerated]
	// RVA: 0x6FC6F64 Offset: 0x6FC6F64 VA: 0x6FC6F64
	private void set_OpenPlayerView(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6F6C Offset: 0x6FC6F6C VA: 0x6FC6F6C
	public Vector3 get_WorldPosition() { }

	[CompilerGenerated]
	// RVA: 0x6FC6F78 Offset: 0x6FC6F78 VA: 0x6FC6F78
	private void set_WorldPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6F84 Offset: 0x6FC6F84 VA: 0x6FC6F84
	public bool get_InScene() { }

	[CompilerGenerated]
	// RVA: 0x6FC6F8C Offset: 0x6FC6F8C VA: 0x6FC6F8C
	private void set_InScene(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6F94 Offset: 0x6FC6F94 VA: 0x6FC6F94
	public Vector3 get_Rotation() { }

	[CompilerGenerated]
	// RVA: 0x6FC6FA0 Offset: 0x6FC6FA0 VA: 0x6FC6FA0
	private void set_Rotation(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6FAC Offset: 0x6FC6FAC VA: 0x6FC6FAC
	public Vector3 get_Scale() { }

	[CompilerGenerated]
	// RVA: 0x6FC6FB8 Offset: 0x6FC6FB8 VA: 0x6FC6FB8
	private void set_Scale(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6FC4 Offset: 0x6FC6FC4 VA: 0x6FC6FC4
	public string get_HudAssetID() { }

	[CompilerGenerated]
	// RVA: 0x6FC6FCC Offset: 0x6FC6FCC VA: 0x6FC6FCC
	private void set_HudAssetID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6FD4 Offset: 0x6FC6FD4 VA: 0x6FC6FD4
	public bool get_SceneUIIsBillboard() { }

	[CompilerGenerated]
	// RVA: 0x6FC6FDC Offset: 0x6FC6FDC VA: 0x6FC6FDC
	private void set_SceneUIIsBillboard(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6FE4 Offset: 0x6FC6FE4 VA: 0x6FC6FE4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC6FEC Offset: 0x6FC6FEC VA: 0x6FC6FEC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC6FF4 Offset: 0x6FC6FF4 VA: 0x6FC6FF4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC72D8 Offset: 0x6FC72D8 VA: 0x6FC72D8
	public void OnDestroy() { }

	// RVA: 0x6FC7470 Offset: 0x6FC7470 VA: 0x6FC7470
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
