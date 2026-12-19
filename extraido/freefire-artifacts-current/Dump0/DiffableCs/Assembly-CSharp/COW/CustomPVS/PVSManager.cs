// Dll : Assembly-CSharp.dll
// Namespace: COW.CustomPVS
public class PVSManager : MonoSingleton<PVSManager> // TypeDefIndex: 32176
{

	// Fields
	public static bool EnableInABMapPatch; // 0x0
	private PVSIndexer m_Indexer; // 0x20
	private PVSDeserializer m_Deserializer; // 0x28
	private Dictionary<ushort, LPVSItemAttacher> m_PVSItems; // 0x30
	private Dictionary<int, LPVSItemAttacher> m_DynamicPVSItems; // 0x38
	private Queue<LPVSItemAttacher> m_CachePool; // 0x40
	private bool m_IsValid; // 0x48
	private bool m_IsInited; // 0x49
	private Camera m_MainCamera; // 0x50
	private int m_CurTileIndex; // 0x58
	private int m_CurPortalIndex; // 0x5C
	private Vector3 m_LastCameraPos; // 0x60
	private bool m_InternalIsRunning; // 0x6C
	private bool m_InternalRefreshVisibleDirty; // 0x6D

	// Methods

	// RVA: 0x55434D4 Offset: 0x55434D4 VA: 0x55434D4
	public static bool EnablePVS(string sceneName) { }

	// RVA: 0x55436A8 Offset: 0x55436A8 VA: 0x55436A8
	public bool InitData(string sceneName) { }

	// RVA: 0x5543B28 Offset: 0x5543B28 VA: 0x5543B28
	public string CheckInGameSplitSceneReplace(string sceneName) { }

	// RVA: 0x5543D4C Offset: 0x5543D4C VA: 0x5543D4C
	public bool CheckMapGameVar(string sceneName) { }

	// RVA: 0x554461C Offset: 0x554461C VA: 0x554461C Slot: 6
	protected override void OnDestroy() { }

	// RVA: 0x5544718 Offset: 0x5544718 VA: 0x5544718
	public void Clear() { }

	// RVA: 0x5544040 Offset: 0x5544040 VA: 0x5544040
	public void GatherExistingPVSItems() { }

	// RVA: 0x5544820 Offset: 0x5544820 VA: 0x5544820
	private void InternalFindPVSItemsInChildren(GameObject go, ref List<MeshRenderer> rs, ref HashSet<int> instanceIDsHash) { }

	// RVA: 0x554531C Offset: 0x554531C VA: 0x554531C
	private Transform GetStreamerRoot(Transform trans) { }

	// RVA: 0x5544ED4 Offset: 0x5544ED4 VA: 0x5544ED4
	public LPVSItemAttacher GetLPVSItemAttacherFromPool() { }

	// RVA: 0x55454E4 Offset: 0x55454E4 VA: 0x55454E4
	public void RecyleLPVSItemAttacherToPool(LPVSItemAttacher item) { }

	// RVA: 0x5545658 Offset: 0x5545658 VA: 0x5545658
	public void SetValid(bool valid) { }

	// RVA: 0x5545770 Offset: 0x5545770 VA: 0x5545770
	public bool GetValid() { }

	// RVA: 0x554518C Offset: 0x554518C VA: 0x554518C
	public void AddGO(Vector3 position, GameObject go) { }

	// RVA: 0x55457D0 Offset: 0x55457D0 VA: 0x55457D0
	public void RemoveGO(Vector3 position) { }

	// RVA: 0x553BDF4 Offset: 0x553BDF4 VA: 0x553BDF4
	public void AddPVSItem(ushort id, LPVSItemAttacher item) { }

	// RVA: 0x553C008 Offset: 0x553C008 VA: 0x553C008
	public void RemovePVSItem(ushort id) { }

	// RVA: 0x5545010 Offset: 0x5545010 VA: 0x5545010
	public void AddDynamicPVSItem(int instanceID, LPVSItemAttacher item) { }

	// RVA: 0x55458F0 Offset: 0x55458F0 VA: 0x55458F0
	public LPVSItemAttacher GetDynamicPVSItem(int instanceID) { }

	// RVA: 0x55459DC Offset: 0x55459DC VA: 0x55459DC
	public bool HasPositionID() { }

	// RVA: 0x5544D9C Offset: 0x5544D9C VA: 0x5544D9C
	public bool GetPositionID(Vector3 position, out ushort id) { }

	// RVA: 0x5545A80 Offset: 0x5545A80 VA: 0x5545A80
	public bool GetCurTileAndPortal(out int tileIndex, out int portalIndex) { }

	// RVA: 0x5545B10 Offset: 0x5545B10 VA: 0x5545B10
	private void Update() { }

	// RVA: 0x55461F8 Offset: 0x55461F8 VA: 0x55461F8
	private void DelegateCheckTileDataFinish(bool isSuccess, Vector3Int portalCount, int portalHeight) { }

	// RVA: 0x55456D4 Offset: 0x55456D4 VA: 0x55456D4
	private void InternalResetVisible() { }

	// RVA: 0x5546194 Offset: 0x5546194 VA: 0x5546194
	private void InternalRefreshVisible() { }

	// RVA: 0x5545F48 Offset: 0x5545F48 VA: 0x5545F48
	private void InternalFinalRefreshVisible() { }

	// RVA: 0x55463D0 Offset: 0x55463D0 VA: 0x55463D0
	public void .ctor() { }

	// RVA: 0x5546430 Offset: 0x5546430 VA: 0x5546430
	private static void .cctor() { }

	// RVA: 0x5546480 Offset: 0x5546480 VA: 0x5546480
	public void <>iFixBaseProxy_OnDestroy() { }
}
