// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelInGameRadar : BaseLevelObject // TypeDefIndex: 35577
{

	// Fields
	public GameObject RotatePart; // 0x138
	public uint RadarID; // 0x140
	public Dictionary<uint, uint> TeamScanCostDic; // 0x148
	public Dictionary<uint, uint> TeamRefreshCostDic; // 0x150
	public float ScanStopTime; // 0x158
	public float CDFinishTime; // 0x15C
	public float UnWorkTime; // 0x160
	public uint ScanRadius; // 0x164
	public Vector3 CenterPos; // 0x168
	public List<Vector3> PlayerPositions; // 0x178
	public OGILBIOFHHB CurRadarState; // 0x180
	public bool InScan; // 0x184
	private bool FIMFCHAIMCA; // 0x185
	private GameObject JJEIDDCKKKO; // 0x188

	// Methods

	// RVA: 0x63F4B50 Offset: 0x63F4B50 VA: 0x63F4B50
	public void SetEnityInfo(uint DKEBKBBOKPJ) { }

	// RVA: 0x63F4BB8 Offset: 0x63F4BB8 VA: 0x63F4BB8 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x63F4C40 Offset: 0x63F4C40 VA: 0x63F4C40 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x63F4CB0 Offset: 0x63F4CB0 VA: 0x63F4CB0 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x63F5198 Offset: 0x63F5198 VA: 0x63F5198 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x63F5268 Offset: 0x63F5268 VA: 0x63F5268 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x63F537C Offset: 0x63F537C VA: 0x63F537C Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x63F53FC Offset: 0x63F53FC VA: 0x63F53FC Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x63F5554 Offset: 0x63F5554 VA: 0x63F5554 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x63F4DE8 Offset: 0x63F4DE8 VA: 0x63F4DE8
	private void OAOIICFGJCP(bool EFOAPKBHKGO) { }

	// RVA: 0x63F571C Offset: 0x63F571C VA: 0x63F571C
	public void OnRadarRefreshInfo(float JFCPGJALEPA, float MNMDLAPJACB, uint DHBNMEOBAKB, float DHBEDOMDKDN, uint OOKLDKKICIE, uint FOJGBPIKPAM, uint CGCEGEGGCFM, bool PDLBFNCBFIC) { }

	// RVA: 0x63F5B64 Offset: 0x63F5B64 VA: 0x63F5B64
	public void OnRadarUpdatePlayerPos(Vector3 ELCOHLPCNJB) { }

	// RVA: 0x63F5C58 Offset: 0x63F5C58 VA: 0x63F5C58
	public bool IsInCD() { }

	// RVA: 0x63F5CC0 Offset: 0x63F5CC0 VA: 0x63F5CC0
	public float GetLeftCD() { }

	// RVA: 0x63F5D70 Offset: 0x63F5D70 VA: 0x63F5D70
	public void GetScanCost(uint BKOMAONGAAD, out uint EMLCJPDJAOM) { }

	// RVA: 0x63F5E24 Offset: 0x63F5E24 VA: 0x63F5E24
	public void GetRefreshCost(uint BKOMAONGAAD, out uint EMLCJPDJAOM) { }

	// RVA: 0x63F5ED8 Offset: 0x63F5ED8 VA: 0x63F5ED8 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x63F5FE0 Offset: 0x63F5FE0 VA: 0x63F5FE0
	public void .ctor() { }

	// RVA: 0x63F60EC Offset: 0x63F60EC VA: 0x63F60EC
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x63F60F4 Offset: 0x63F60F4 VA: 0x63F60F4
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x63F60FC Offset: 0x63F60FC VA: 0x63F60FC
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x63F6104 Offset: 0x63F6104 VA: 0x63F6104
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x63F610C Offset: 0x63F610C VA: 0x63F610C
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x63F6114 Offset: 0x63F6114 VA: 0x63F6114
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x63F611C Offset: 0x63F611C VA: 0x63F611C
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x63F6124 Offset: 0x63F6124 VA: 0x63F6124
	public void <>iFixBaseProxy_RecycleForInGameReload() { }
}
