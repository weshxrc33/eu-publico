// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelRailStrop : LevelStrop // TypeDefIndex: 35796
{

	// Fields
	public LineRenderer m_SecondStropLine; // 0x178
	public Transform m_NodeRoot; // 0x180
	public List<RailStropHookPoint> NodePoints; // 0x188
	public Transform m_StartTrigger; // 0x190
	public Transform m_EndTrigger; // 0x198
	private List<Vector3> FEGACEGAKBM; // 0x1A0
	private List<Vector3> AKNJJFCJAGN; // 0x1A8
	private Dictionary<int, float> JIIJFBMFICC; // 0x1B0
	private Dictionary<int, float> KFBKMPLCJFH; // 0x1B8
	private Dictionary<int, Vector3> OFFOLDEEHNE; // 0x1C0
	private Dictionary<int, Vector3> LNMHEBJPJCN; // 0x1C8
	private int NKKBBDFEPFC; // 0x1D0

	// Properties
	private bool KECBLBBFKOH { get; }
	public override int LMBNLJIDMCH { get; }

	// Methods

	// RVA: 0x6525BE0 Offset: 0x6525BE0 VA: 0x6525BE0 Slot: 92
	public override LevelStropShelf GetStartShelf() { }

	// RVA: 0x6525C40 Offset: 0x6525C40 VA: 0x6525C40 Slot: 93
	public override LevelStropShelf GetEndShelf() { }

	// RVA: 0x6525CA0 Offset: 0x6525CA0 VA: 0x6525CA0 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6525D28 Offset: 0x6525D28 VA: 0x6525D28 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x6525E7C Offset: 0x6525E7C VA: 0x6525E7C
	public List<Vector3> GetAnchorNodePoints() { }

	// RVA: 0x6525F64 Offset: 0x6525F64 VA: 0x6525F64
	public List<Vector3> GetLeftNodePoints() { }

	// RVA: 0x6525F04 Offset: 0x6525F04 VA: 0x6525F04
	public List<Vector3> GetRightNodePoints() { }

	// RVA: 0x6525FC4 Offset: 0x6525FC4 VA: 0x6525FC4 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x6526024 Offset: 0x6526024 VA: 0x6526024
	private bool MNDEGHIGKEL() { }

	// RVA: 0x6526138 Offset: 0x6526138 VA: 0x6526138 Slot: 89
	public override int get_NodeCount() { }

	// RVA: 0x6526198 Offset: 0x6526198 VA: 0x6526198 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x65269FC Offset: 0x65269FC VA: 0x65269FC Slot: 20
	protected override void OnStart() { }

	// RVA: 0x6526C54 Offset: 0x6526C54 VA: 0x6526C54
	private void KCHINLDCLBB() { }

	// RVA: 0x6526E20 Offset: 0x6526E20 VA: 0x6526E20
	private bool ICMLDCHKJAE(int JCJINEBJOCL) { }

	// RVA: 0x652707C Offset: 0x652707C VA: 0x652707C Slot: 91
	public override Vector3 GetMoveDir(int JCJINEBJOCL, bool NJLFNGOPKAG) { }

	// RVA: 0x65272F0 Offset: 0x65272F0 VA: 0x65272F0 Slot: 94
	public override float GetLength(int JCJINEBJOCL, bool NJLFNGOPKAG) { }

	// RVA: 0x65273AC Offset: 0x65273AC VA: 0x65273AC Slot: 95
	public override bool IsLastSegment(int JCJINEBJOCL) { }

	// RVA: 0x6527438 Offset: 0x6527438 VA: 0x6527438 Slot: 96
	public override Vector3 GetCurrentSegmentEnd(int JCJINEBJOCL, bool NJLFNGOPKAG) { }

	// RVA: 0x6527608 Offset: 0x6527608 VA: 0x6527608 Slot: 97
	public override Vector3 GetCurrentSegmentStartPosition(int JCJINEBJOCL, bool NJLFNGOPKAG, float LHLGBJPNHLI = 0) { }

	// RVA: 0x65277A4 Offset: 0x65277A4 VA: 0x65277A4
	public float GetCurrentProgRate(Vector3 GMDLNNBJEIN, Vector3 DPMNKPMADCH, Vector3 PDGADOPDEEN) { }

	// RVA: 0x6527A44 Offset: 0x6527A44 VA: 0x6527A44
	public float GetProgRate(Vector3 GMDLNNBJEIN, bool NJLFNGOPKAG, int GCKDEBIDNAH) { }

	// RVA: 0x6527BB4 Offset: 0x6527BB4 VA: 0x6527BB4
	public Vector3 GetCurrentRatePosition(float LHLGBJPNHLI, Vector3 DPMNKPMADCH, Vector3 PDGADOPDEEN) { }

	// RVA: 0x6527C9C Offset: 0x6527C9C VA: 0x6527C9C
	public int GetReverseIndex(int JCJINEBJOCL) { }

	// RVA: 0x6527D0C Offset: 0x6527D0C VA: 0x6527D0C
	public Vector3 GetReversePostion(Vector3 NAMFLEDCGNB, int JCJINEBJOCL, bool NJLFNGOPKAG) { }

	// RVA: 0x6526204 Offset: 0x6526204 VA: 0x6526204
	protected void HGHDBHFJJGM() { }

	// RVA: 0x6528014 Offset: 0x6528014 VA: 0x6528014 Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6528498 Offset: 0x6528498 VA: 0x6528498 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6528D84 Offset: 0x6528D84 VA: 0x6528D84
	public void .ctor() { }

	// RVA: 0x6528F9C Offset: 0x6528F9C VA: 0x6528F9C
	public LevelStropShelf <>iFixBaseProxy_GetStartShelf() { }

	// RVA: 0x6528FA4 Offset: 0x6528FA4 VA: 0x6528FA4
	public LevelStropShelf <>iFixBaseProxy_GetEndShelf() { }

	// RVA: 0x6528FAC Offset: 0x6528FAC VA: 0x6528FAC
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x6528FB4 Offset: 0x6528FB4 VA: 0x6528FB4
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x6528FBC Offset: 0x6528FBC VA: 0x6528FBC
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x6528FC4 Offset: 0x6528FC4 VA: 0x6528FC4
	public int <>iFixBaseProxy_get_NodeCount() { }

	// RVA: 0x6528FCC Offset: 0x6528FCC VA: 0x6528FCC
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x6528FD4 Offset: 0x6528FD4 VA: 0x6528FD4
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x6528FDC Offset: 0x6528FDC VA: 0x6528FDC
	public bool <>iFixBaseProxy_IsLastSegment(int P0) { }

	// RVA: 0x6528FE4 Offset: 0x6528FE4 VA: 0x6528FE4
	public Vector3 <>iFixBaseProxy_GetCurrentSegmentEnd(int P0, bool P1) { }

	// RVA: 0x6528FEC Offset: 0x6528FEC VA: 0x6528FEC
	public Vector3 <>iFixBaseProxy_GetCurrentSegmentStartPosition(int P0, bool P1, float P2) { }

	// RVA: 0x6528FF4 Offset: 0x6528FF4 VA: 0x6528FF4
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x6528FFC Offset: 0x6528FFC VA: 0x6528FFC
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }
}
