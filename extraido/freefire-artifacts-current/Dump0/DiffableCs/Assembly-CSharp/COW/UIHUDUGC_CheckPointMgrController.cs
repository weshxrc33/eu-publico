// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_CheckPointMgrController : UIBaseController, IUIHUDBaseController // TypeDefIndex: 19559
{

	// Fields
	private UIHUDUGC_CheckPointMgrView m_View; // 0xB0
	private UGCCheckPointMgrHudRepItem m_ViewData; // 0xB8
	private UIInGameScene m_GameScene; // 0xC0
	private Dictionary<int, UIHUDUGC_CheckPointMarkShowController> m_CheckPointDict; // 0xC8
	private List<UIHUDUGC_CheckPointMarkShowController> m_EndPointList; // 0xD0
	private const int CONST_FirstCheckPointID = 1;
	private string m_EntityID; // 0xD8
	private bool m_IsInit; // 0xE0

	// Methods

	// RVA: 0x2C37974 Offset: 0x2C37974 VA: 0x2C37974
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C37A20 Offset: 0x2C37A20 VA: 0x2C37A20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C38100 Offset: 0x2C38100 VA: 0x2C38100 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C38768 Offset: 0x2C38768 VA: 0x2C38768
	protected void OnPlayerLastCheckPointIDChange(UgcPlayerLastCheckpointIdChangedContext ctx) { }

	// RVA: 0x2C3892C Offset: 0x2C3892C VA: 0x2C3892C
	protected void OnPlayerNextCheckPointIDChange(UgcPlayerNextCheckpointIdChangedContext ctx) { }

	// RVA: 0x2C37E04 Offset: 0x2C37E04 VA: 0x2C37E04
	protected void ProcessPlayerCurCheckPointIDChange(int oldID, int newID) { }

	// RVA: 0x2C37F70 Offset: 0x2C37F70 VA: 0x2C37F70
	protected void ProcessPlayerNextCheckPointIDChange(int oldID, int newID) { }

	// RVA: 0x2C38D34 Offset: 0x2C38D34 VA: 0x2C38D34
	private void ShowEndPoints() { }

	// RVA: 0x2C39398 Offset: 0x2C39398 VA: 0x2C39398
	private void HideEndPoints() { }

	// RVA: 0x2C39098 Offset: 0x2C39098 VA: 0x2C39098
	private void AddCheckPointHud(int index) { }

	// RVA: 0x2C38AF0 Offset: 0x2C38AF0 VA: 0x2C38AF0
	private void RemoveCheckPointHud(int index) { }

	// RVA: 0x2C39650 Offset: 0x2C39650 VA: 0x2C39650
	private UGCLevelCheckPoint GetCheckPoint(int id) { }

	// RVA: 0x2C38C8C Offset: 0x2C38C8C VA: 0x2C38C8C
	private int GetCheckPointCount() { }

	// RVA: 0x2C395A8 Offset: 0x2C395A8 VA: 0x2C395A8
	private Dictionary<uint, BaseLevelObject> GetAllEndPoints() { }

	// RVA: 0x2C3976C Offset: 0x2C3976C VA: 0x2C3976C Slot: 56
	public void SetEntityID(string entityID) { }

	// RVA: 0x2C38664 Offset: 0x2C38664 VA: 0x2C38664 Slot: 57
	public void DestroyEntity() { }

	// RVA: 0x2C398A4 Offset: 0x2C398A4 VA: 0x2C398A4
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2C39BFC Offset: 0x2C39BFC VA: 0x2C39BFC
	private void OnShowArriveEndPointTipsChanged(bool old, bool cur) { }

	// RVA: 0x2C39D8C Offset: 0x2C39D8C VA: 0x2C39D8C
	public void .ctor() { }

	// RVA: 0x2C39E98 Offset: 0x2C39E98 VA: 0x2C39E98
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C39EA0 Offset: 0x2C39EA0 VA: 0x2C39EA0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
