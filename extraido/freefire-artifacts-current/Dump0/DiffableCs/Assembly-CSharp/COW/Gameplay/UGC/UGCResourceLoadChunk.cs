// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResourceLoadChunk // TypeDefIndex: 33353
{

	// Fields
	private bool m_isLoaded; // 0x10
	private List<UGCResourceLoadChunk.PckFileItem> m_pckFileList; // 0x18
	[CompilerGenerated]
	private MFGBDNOGGJB <PolicyData>k__BackingField; // 0x20

	// Properties
	public MFGBDNOGGJB PolicyData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5916270 Offset: 0x5916270 VA: 0x5916270
	public MFGBDNOGGJB get_PolicyData() { }

	[CompilerGenerated]
	// RVA: 0x5916278 Offset: 0x5916278 VA: 0x5916278
	public void set_PolicyData(MFGBDNOGGJB value) { }

	// RVA: 0x5916280 Offset: 0x5916280 VA: 0x5916280
	public void Init(MFGBDNOGGJB policyData) { }

	// RVA: 0x59164D0 Offset: 0x59164D0 VA: 0x59164D0
	private Vector3 ToVector3(LDPLKBOAPJG vec) { }

	// RVA: 0x5916544 Offset: 0x5916544 VA: 0x5916544
	private bool IsInArea(Vector3 playerPos, LDPLKBOAPJG start, LDPLKBOAPJG end) { }

	// RVA: 0x5916644 Offset: 0x5916644 VA: 0x5916644
	public bool Load() { }

	// RVA: 0x5916918 Offset: 0x5916918 VA: 0x5916918
	public bool Unload() { }

	// RVA: 0x5916730 Offset: 0x5916730 VA: 0x5916730
	private void LoadPck(UGCResourceLoadChunk.PckFileItem pckInfo) { }

	// RVA: 0x5916A04 Offset: 0x5916A04 VA: 0x5916A04
	private void UnloadPck(UGCResourceLoadChunk.PckFileItem pckInfo) { }

	// RVA: 0x5916B98 Offset: 0x5916B98 VA: 0x5916B98
	private bool LoadFileFromLocal(string localPath, out byte[] content) { }

	// RVA: 0x5916D20 Offset: 0x5916D20 VA: 0x5916D20
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PckFileItem // TypeDefIndex: 33352
{

	// Fields
	public string m_pckUUID; // 0x10
	public bool m_isLoaded; // 0x18

	// Methods

	// RVA: 0x59164C8 Offset: 0x59164C8 VA: 0x59164C8
	public void .ctor() { }
}
