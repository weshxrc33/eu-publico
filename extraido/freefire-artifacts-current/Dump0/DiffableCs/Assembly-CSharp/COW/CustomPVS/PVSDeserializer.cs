// Dll : Assembly-CSharp.dll
// Namespace: COW.CustomPVS
public class PVSDeserializer // TypeDefIndex: 32174
{

	// Fields
	private byte[] m_CurTileBytes; // 0x10
	private TextAsset m_CurTileTextAsset; // 0x18
	private NativeArray<byte> m_CurTileNativeArray; // 0x20
	private List<int> m_PortalIndexs; // 0x30
	private List<short> m_PortalGroundHeights; // 0x38
	private HashSet<ushort> m_PortalIDs; // 0x40
	private Dictionary<int, ushort> m_PositionIDRemapper; // 0x48
	private List<KeyValuePair<Bounds, List<int>>> m_CustomTileGroups; // 0x50
	private Dictionary<int, Bounds> m_CustomTileBounds; // 0x58
	private int m_RelatedIDCount; // 0x60
	private int m_RelatedIDPC; // 0x64
	private int m_PortalBufferCount; // 0x68
	private int m_PortalBufferPC; // 0x6C
	private Queue<KeyValuePair<int, byte[]>> m_BinaryCache; // 0x70
	private Queue<KeyValuePair<int, TextAsset>> m_NativeBinaryCache; // 0x78
	private Queue<KeyValuePair<int, ResourceID>> m_ResIDCache; // 0x80
	private const int strip_int = 32;
	private const int step_ushort = 2;
	private const int step_int = 4;
	private const int step_float = 4;
	private const string BINARY_VERSION = "version";
	private const string BINARY_SCENE_CONFIG = "-1";
	private const string BINARY_REMAPPER = "-2";
	private const string BINARY_CUSTOM_TILE_CONFIG = "-3";
	private int m_CurTileIndex; // 0x88
	private int m_CurPortalIndex; // 0x8C
	private int m_CurPortalHeight; // 0x90
	private Vector3Int m_CurPortalCount; // 0x94
	private string m_SceneName; // 0xA0
	private uint m_AsyncLoadingTicket; // 0xA8
	private int m_AsyncLoadingTileID; // 0xAC
	private Action<bool, Vector3Int, int> m_OnCheckTileDataHandle; // 0xB0
	private AssetBundleRequest m_AsyncABRequest; // 0xB8
	private AssetBundle m_AB; // 0xC0

	// Methods

	// RVA: 0x553C784 Offset: 0x553C784 VA: 0x553C784
	public bool Init(string sceneName) { }

	// RVA: 0x553D32C Offset: 0x553D32C VA: 0x553D32C
	public static bool UseNativeArray() { }

	// RVA: 0x553D36C Offset: 0x553D36C VA: 0x553D36C
	public void Clear() { }

	// RVA: 0x553CB58 Offset: 0x553CB58 VA: 0x553CB58
	private string GetABName(string sceneName) { }

	// RVA: 0x553DA80 Offset: 0x553DA80 VA: 0x553DA80
	public bool InitSceneConfig(out Bounds bounds, out Vector3Int tileCount) { }

	// RVA: 0x553E1A8 Offset: 0x553E1A8 VA: 0x553E1A8
	public bool InitPositionIDRemapper() { }

	// RVA: 0x553E454 Offset: 0x553E454 VA: 0x553E454
	public Dictionary<int, ushort> GetPositionIDRemapper() { }

	// RVA: 0x553E4B4 Offset: 0x553E4B4 VA: 0x553E4B4
	public bool InitCustomTileConfig() { }

	// RVA: 0x553F018 Offset: 0x553F018 VA: 0x553F018
	public List<KeyValuePair<Bounds, List<int>>> GetCustomTileGroups() { }

	// RVA: 0x553F070 Offset: 0x553F070 VA: 0x553F070
	public Dictionary<int, Bounds> GetCustomTileBounds() { }

	// RVA: 0x553CCA0 Offset: 0x553CCA0 VA: 0x553CCA0
	private byte[] LoadBytesFromAB(string assetName) { }

	// RVA: 0x553F0C8 Offset: 0x553F0C8 VA: 0x553F0C8
	private TextAsset LoadTextAssetFromAB(string assetName) { }

	[IDTag(0)]
	// RVA: 0x553CEA4 Offset: 0x553CEA4 VA: 0x553CEA4
	private ResourceID GetResourceID(string key) { }

	[IDTag(1)]
	// RVA: 0x553D734 Offset: 0x553D734 VA: 0x553D734
	private ResourceID GetResourceID(int key) { }

	// RVA: 0x553D230 Offset: 0x553D230 VA: 0x553D230
	private void ReleaseBytes(ResourceID resId) { }

	// RVA: 0x553CFDC Offset: 0x553CFDC VA: 0x553CFDC
	private byte[] LoadBytes(ResourceID resId) { }

	// RVA: 0x553F21C Offset: 0x553F21C VA: 0x553F21C
	private TextAsset LoadTextAsset(ResourceID resId) { }

	// RVA: 0x553F3E4 Offset: 0x553F3E4 VA: 0x553F3E4
	private void LoadTileBytes(int id) { }

	// RVA: 0x5540D00 Offset: 0x5540D00 VA: 0x5540D00
	private void DelegateAsyncLoadABBinary(AsyncOperation asyncOp) { }

	// RVA: 0x5540F8C Offset: 0x5540F8C VA: 0x5540F8C
	private void DelegateAsyncLoadBinary(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x5540DB0 Offset: 0x5540DB0 VA: 0x5540DB0
	private void HandleTileBinaryAssetLoaded(Object obj) { }

	// RVA: 0x55407A8 Offset: 0x55407A8 VA: 0x55407A8
	private void OnReadBinaryFinish(byte[] bytes, bool fromCache = false) { }

	// RVA: 0x553FE08 Offset: 0x553FE08 VA: 0x553FE08
	private void OnReadBinaryFinishByNativeData(TextAsset textAsset, bool release = true) { }

	// RVA: 0x5541380 Offset: 0x5541380 VA: 0x5541380
	public void CheckTileData(int tileIndex, Action<bool, Vector3Int, int> callBack) { }

	// RVA: 0x5540C58 Offset: 0x5540C58 VA: 0x5540C58
	private void InvokeOnCheckTileDataHandle(bool isSuccess) { }

	// RVA: 0x5541554 Offset: 0x5541554 VA: 0x5541554
	private ushort GetRelatedID(int i) { }

	// RVA: 0x5541764 Offset: 0x5541764 VA: 0x5541764
	private int GetPortalBufferData(int i) { }

	// RVA: 0x5541974 Offset: 0x5541974 VA: 0x5541974
	public bool IsInPortal(int portalIndex, ushort id) { }

	// RVA: 0x5541C88 Offset: 0x5541C88 VA: 0x5541C88
	public List<short> GetPortalGroundHeights() { }

	// RVA: 0x5541A24 Offset: 0x5541A24 VA: 0x5541A24
	public HashSet<ushort> GetPortalData(int portalIndex) { }

	// RVA: 0x5541CE8 Offset: 0x5541CE8 VA: 0x5541CE8
	public bool HasPositionIDRemapper() { }

	// RVA: 0x5541D48 Offset: 0x5541D48 VA: 0x5541D48
	public int CalculateHash(Vector3 position) { }

	// RVA: 0x5541F00 Offset: 0x5541F00 VA: 0x5541F00
	public ushort GetPositionID(Vector3 position) { }

	// RVA: 0x5542010 Offset: 0x5542010 VA: 0x5542010
	public void .ctor() { }
}
