// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMiniMapRepItem // TypeDefIndex: 14051
{

	// Fields
	public const int PROP_ID_CENTER = -273000;
	public const int PROP_ID_MAPSIZE = -273001;
	public const int PROP_ID_USEDEPTHMAP = -273002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<Vector3> OnCenterChangeEvent; // 0x18
	public Action<int> OnMapSizeChangeEvent; // 0x20
	public Action<bool> OnUseDepthMapChangeEvent; // 0x28
	[CompilerGenerated]
	private Vector3 <Center>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <MapSize>k__BackingField; // 0x3C
	[CompilerGenerated]
	private bool <UseDepthMap>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x48

	// Properties
	public Vector3 Center { get; set; }
	public int MapSize { get; set; }
	public bool UseDepthMap { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7256ABC Offset: 0x7256ABC VA: 0x7256ABC
	public Vector3 get_Center() { }

	[CompilerGenerated]
	// RVA: 0x7256AC8 Offset: 0x7256AC8 VA: 0x7256AC8
	private void set_Center(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7256AD4 Offset: 0x7256AD4 VA: 0x7256AD4
	public int get_MapSize() { }

	[CompilerGenerated]
	// RVA: 0x7256ADC Offset: 0x7256ADC VA: 0x7256ADC
	private void set_MapSize(int value) { }

	[CompilerGenerated]
	// RVA: 0x7256AE4 Offset: 0x7256AE4 VA: 0x7256AE4
	public bool get_UseDepthMap() { }

	[CompilerGenerated]
	// RVA: 0x7256AEC Offset: 0x7256AEC VA: 0x7256AEC
	private void set_UseDepthMap(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7256AF4 Offset: 0x7256AF4 VA: 0x7256AF4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7256AFC Offset: 0x7256AFC VA: 0x7256AFC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7256B04 Offset: 0x7256B04 VA: 0x7256B04
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7256CBC Offset: 0x7256CBC VA: 0x7256CBC
	public void OnDestroy() { }

	// RVA: 0x7256DD4 Offset: 0x7256DD4 VA: 0x7256DD4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
