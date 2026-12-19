// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIRushingPetsCreateRoom : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 18498
{

	// Fields
	protected const uint Const_PlyerCount = 20;
	protected const uint Const_MapID = 12;
	protected const uint Const_GameModeID = 44;
	protected uint m_LevelLimitNum; // 0xF0
	protected UIRushingPetsCreateRoomView m_View; // 0xF8
	protected Dictionary<string, CSVBaseData> m_CsvDataMap; // 0x100
	protected UIRoomCardListController m_RoomCardCtrl; // 0x108
	protected const int ROOM_CODE_MAX_LENGTH = 10;
	protected UIStandardTabController m_TabCtrl; // 0x110
	protected UIPopMenuSmallControler m_LevelLimitCtrl; // 0x118
	protected Dictionary<uint, uint> m_DefaultParamsMap; // 0x120
	protected Dictionary<uint, uint> m_CurParamsMap; // 0x128
	protected string m_RoomName; // 0x130
	protected string m_Code; // 0x138
	protected uint m_GroupMode; // 0x140
	protected List<PopMenuData> m_DataList; // 0x148
	protected UIRoomDropListTemplateController roundCountCtrl; // 0x150
	protected UIRoomDropListTemplateController roundTimeCtrl; // 0x158
	protected uint roundCount; // 0x160
	protected uint roundTime; // 0x164
	protected uint selectRound; // 0x168
	protected List<uint> m_GameSettingTypes; // 0x170
	protected List<GameObject> m_GameParamList; // 0x178

	// Methods

	// RVA: 0x27BB5F0 Offset: 0x27BB5F0 VA: 0x27BB5F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x27BB69C Offset: 0x27BB69C VA: 0x27BB69C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27BCF54 Offset: 0x27BCF54 VA: 0x27BCF54
	private void InitPopMenu() { }

	// RVA: 0x27BD230 Offset: 0x27BD230 VA: 0x27BD230
	protected void GenerateLevelLimitMenuData() { }

	// RVA: 0x27BD57C Offset: 0x27BD57C VA: 0x27BD57C
	private void OnLevelLimitSelected(object obj) { }

	// RVA: 0x27BBDAC Offset: 0x27BBDAC VA: 0x27BBDAC
	private void InitStandardTabs() { }

	// RVA: 0x27BD6FC Offset: 0x27BD6FC VA: 0x27BD6FC
	private void OnRoomSettingClick() { }

	// RVA: 0x27BD7A4 Offset: 0x27BD7A4 VA: 0x27BD7A4
	private void OnGameSettingClick() { }

	// RVA: 0x27BD84C Offset: 0x27BD84C VA: 0x27BD84C Slot: 80
	protected virtual void InitDefaultParams() { }

	// RVA: 0x27BC1F4 Offset: 0x27BC1F4 VA: 0x27BC1F4
	private void InitRoomSetting() { }

	// RVA: 0x27BDC90 Offset: 0x27BDC90 VA: 0x27BDC90
	private void InitModeSelectUIComponent() { }

	// RVA: 0x27BDCF0 Offset: 0x27BDCF0 VA: 0x27BDCF0
	private void SetFirstValidGroupMode() { }

	// RVA: 0x27BE178 Offset: 0x27BE178 VA: 0x27BE178
	protected void OnSoloToggleClick() { }

	// RVA: 0x27BE288 Offset: 0x27BE288 VA: 0x27BE288
	protected void OnDuoToggleClick() { }

	// RVA: 0x27BE330 Offset: 0x27BE330 VA: 0x27BE330
	protected void OnQuadToggleClick() { }

	// RVA: 0x27BE21C Offset: 0x27BE21C VA: 0x27BE21C
	protected void OnGroupModeToggleClick(uint groupMode) { }

	// RVA: 0x27BE0B4 Offset: 0x27BE0B4 VA: 0x27BE0B4
	protected UIToggleButton GetGroupModeToggleBtn(uint groupMode) { }

	// RVA: 0x27BC460 Offset: 0x27BC460 VA: 0x27BC460
	private void InitGameSetting() { }

	// RVA: 0x27BE3D8 Offset: 0x27BE3D8 VA: 0x27BE3D8
	protected RushingPetsRoomSettingData GetSettingDataByType(FLGLBEFKAIG settingType) { }

	// RVA: 0x27BE95C Offset: 0x27BE95C VA: 0x27BE95C
	private List<PopMenuData> GenerateRoundCountMenuData() { }

	// RVA: 0x27BEC48 Offset: 0x27BEC48 VA: 0x27BEC48
	private void OnRoundCountSelected(object obj) { }

	// RVA: 0x27BED40 Offset: 0x27BED40 VA: 0x27BED40
	private List<PopMenuData> GenerateRoundTimeMenuData() { }

	// RVA: 0x27BF02C Offset: 0x27BF02C VA: 0x27BF02C
	private void OnGameTimeSelected(object obj) { }

	// RVA: 0x27BE778 Offset: 0x27BE778 VA: 0x27BE778
	private void ChangeParamByType(FLGLBEFKAIG paramType, uint paramValue) { }

	// RVA: 0x27BF124 Offset: 0x27BF124 VA: 0x27BF124
	private void OnClose() { }

	// RVA: 0x27BF188 Offset: 0x27BF188 VA: 0x27BF188 Slot: 81
	protected virtual void OnConfirm() { }

	// RVA: 0x27BFB64 Offset: 0x27BFB64 VA: 0x27BFB64 Slot: 82
	protected virtual void ProcessConfirmRoomInfo() { }

	// RVA: 0x27BFFBC Offset: 0x27BFFBC VA: 0x27BFFBC
	protected void RequestCreateRoom() { }

	// RVA: 0x27BFC30 Offset: 0x27BFC30 VA: 0x27BFC30
	protected void RequestGroupCreateRoom() { }

	// RVA: 0x27C038C Offset: 0x27C038C VA: 0x27C038C Slot: 83
	protected virtual bool NeedCheckRoomCard() { }

	// RVA: 0x27C03EC Offset: 0x27C03EC VA: 0x27C03EC Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x27C05C4 Offset: 0x27C05C4 VA: 0x27C05C4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x27C0650 Offset: 0x27C0650 VA: 0x27C0650
	public void .ctor() { }

	// RVA: 0x27C0BF0 Offset: 0x27C0BF0 VA: 0x27C0BF0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18497
{

	// Fields
	public static readonly UIRushingPetsCreateRoom.<>c <>9; // 0x0
	public static Action<string> <>9__48_0; // 0x8

	// Methods

	// RVA: 0x27C0BF8 Offset: 0x27C0BF8 VA: 0x27C0BF8
	private static void .cctor() { }

	// RVA: 0x27C0C5C Offset: 0x27C0C5C VA: 0x27C0C5C
	public void .ctor() { }

	// RVA: 0x27C0C64 Offset: 0x27C0C64 VA: 0x27C0C64
	internal void <OnConfirm>b__48_0(string s) { }
}
