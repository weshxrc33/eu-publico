// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHUDWereWolvesCreateRoom : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 24032
{

	// Fields
	private const int TOGGLE_GROUP_ID = 117;
	protected const int ROOM_CODE_MAX_LENGTH = 10;
	protected const uint Const_GameModeID = 37;
	protected const uint Const_MapID = 8;
	protected const int POPMENU_WIDTH = 240;
	protected uint m_LevelLimitNum; // 0xF0
	protected UIWereWolvesCreateRoomView m_View; // 0xF8
	protected UIModelCustomRoom m_CustomRoomModel; // 0x100
	protected Dictionary<string, CSVBaseData> m_CsvDataMap; // 0x108
	protected Dictionary<string, CSVBaseData> m_CsvDefaultParamsMap; // 0x110
	protected Dictionary<uint, UIWereWolvesRoomParamItemController> m_GameParamControllerList; // 0x118
	protected Dictionary<uint, uint> m_DefaultParamsMap; // 0x120
	protected Dictionary<uint, uint> m_CurParamsMap; // 0x128
	protected List<uint> m_GameSettingTypes; // 0x130
	protected UIRoomCardListController m_RoomCardCtrl; // 0x138
	protected UIStandardTabController m_TabCtrl; // 0x140
	protected UIPopMenuSmallControler m_PlayerCountPopMenuSmallCtrl; // 0x148
	protected UIPopMenuSmallControler m_WolfCountPopMenuSmallCtrl; // 0x150
	protected UIPopMenuSmallControler m_LevelLimitMenuCtrl; // 0x158
	protected List<PopMenuData> m_DataList; // 0x160
	private List<PopMenuData> m_LanguageDataList; // 0x168
	protected ESocial.Language m_SelectedLanguage; // 0x170
	protected string m_RoomName; // 0x178
	protected string m_Code; // 0x180
	private UISelectLanguageController m_CurLanguagePage; // 0x188

	// Methods

	// RVA: 0x423E104 Offset: 0x423E104 VA: 0x423E104
	public static ResourceID GetResourceID() { }

	// RVA: 0x423E1A8 Offset: 0x423E1A8 VA: 0x423E1A8 Slot: 14
	protected override void Awake() { }

	// RVA: 0x423E218 Offset: 0x423E218 VA: 0x423E218 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x423F748 Offset: 0x423F748 VA: 0x423F748 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x423F80C Offset: 0x423F80C VA: 0x423F80C
	protected WereWolvesRoomSettingData GetSettingDataByType(CKINLJKOEAI settingType) { }

	// RVA: 0x423F944 Offset: 0x423F944 VA: 0x423F944
	protected WereWolvesRoomDefaultParams GetDefaultParmasDataByPlayerCount(uint playerCount) { }

	// RVA: 0x423FA7C Offset: 0x423FA7C VA: 0x423FA7C Slot: 68
	protected override void OnInitDepth() { }

	// RVA: 0x423EC24 Offset: 0x423EC24 VA: 0x423EC24
	private void InitStandardTabs() { }

	// RVA: 0x4240208 Offset: 0x4240208 VA: 0x4240208
	private void OnRoomSettingClick() { }

	// RVA: 0x42402B0 Offset: 0x42402B0 VA: 0x42402B0
	private void OnGameSettingClick() { }

	// RVA: 0x4240358 Offset: 0x4240358 VA: 0x4240358 Slot: 80
	protected virtual void InitDefaultParams() { }

	// RVA: 0x42407D4 Offset: 0x42407D4 VA: 0x42407D4
	private void RefreshDefaultParams(uint playerCount) { }

	// RVA: 0x423F06C Offset: 0x423F06C VA: 0x423F06C
	private void InitRoomSetting() { }

	// RVA: 0x4240F30 Offset: 0x4240F30 VA: 0x4240F30 Slot: 81
	protected virtual void InitLanguageUIComponent() { }

	// RVA: 0x423FC84 Offset: 0x423FC84 VA: 0x423FC84
	private void InitWolfCountUIComponent() { }

	// RVA: 0x423FF40 Offset: 0x423FF40 VA: 0x423FF40
	private void InitLevelLimitUIComponent() { }

	// RVA: 0x4241018 Offset: 0x4241018 VA: 0x4241018
	protected void GenerateWolfCountMenuData() { }

	// RVA: 0x424133C Offset: 0x424133C VA: 0x424133C
	protected void GenerateLevelLimitMenuData() { }

	// RVA: 0x424169C Offset: 0x424169C VA: 0x424169C
	private void OnLevelLimitSelected(object obj) { }

	// RVA: 0x424181C Offset: 0x424181C VA: 0x424181C Slot: 82
	protected virtual void InitPlayerCountUIComponent() { }

	// RVA: 0x4241AD4 Offset: 0x4241AD4 VA: 0x4241AD4
	protected void GeneratePlayerCountMenuData() { }

	// RVA: 0x4241DF8 Offset: 0x4241DF8 VA: 0x4241DF8
	private void OnPlayerCountMenuSelected(object value) { }

	// RVA: 0x4242030 Offset: 0x4242030 VA: 0x4242030
	private void OnWolfCountMenuSelecte(object value) { }

	// RVA: 0x42420FC Offset: 0x42420FC VA: 0x42420FC
	private void InitLanguageList() { }

	// RVA: 0x42424AC Offset: 0x42424AC VA: 0x42424AC Slot: 83
	protected virtual void OnLanguageBtnClick() { }

	// RVA: 0x42426AC Offset: 0x42426AC VA: 0x42426AC
	private void OnLocLanguageSelect(object obj) { }

	// RVA: 0x423F2C8 Offset: 0x423F2C8 VA: 0x423F2C8
	private void InitGameSetting() { }

	// RVA: 0x4241ED4 Offset: 0x4241ED4 VA: 0x4241ED4
	private void ChangeParamByType(CKINLJKOEAI paramType, uint paramValue) { }

	// RVA: 0x4240CE8 Offset: 0x4240CE8 VA: 0x4240CE8
	private void OnResetGameSetting() { }

	// RVA: 0x4242888 Offset: 0x4242888 VA: 0x4242888 Slot: 84
	protected virtual bool NeedCheckRoomCard() { }

	// RVA: 0x42428E8 Offset: 0x42428E8 VA: 0x42428E8 Slot: 85
	protected virtual void OnConfirm() { }

	// RVA: 0x4243404 Offset: 0x4243404 VA: 0x4243404 Slot: 86
	protected virtual void ProcessConfirmRoomInfo() { }

	// RVA: 0x42438D4 Offset: 0x42438D4 VA: 0x42438D4
	protected void RequestCreateRoom() { }

	// RVA: 0x42434D0 Offset: 0x42434D0 VA: 0x42434D0
	protected void RequestGroupCreateRoom() { }

	// RVA: 0x4243CEC Offset: 0x4243CEC VA: 0x4243CEC
	private void OnClose() { }

	// RVA: 0x4243D50 Offset: 0x4243D50 VA: 0x4243D50
	private void OnTrapOn(UIToggleButton btn) { }

	// RVA: 0x4243E0C Offset: 0x4243E0C VA: 0x4243E0C
	private void OnTrapOff(UIToggleButton btn) { }

	// RVA: 0x4243E7C Offset: 0x4243E7C VA: 0x4243E7C
	private void OnPredictOn(UIToggleButton btn) { }

	// RVA: 0x4243EEC Offset: 0x4243EEC VA: 0x4243EEC
	private void OnPredictOff(UIToggleButton btn) { }

	// RVA: 0x4243F5C Offset: 0x4243F5C VA: 0x4243F5C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4244134 Offset: 0x4244134 VA: 0x4244134 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x42441C0 Offset: 0x42441C0 VA: 0x42441C0
	public void .ctor() { }

	// RVA: 0x4244694 Offset: 0x4244694 VA: 0x4244694
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x424469C Offset: 0x424469C VA: 0x424469C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x42446A4 Offset: 0x42446A4 VA: 0x42446A4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x42446AC Offset: 0x42446AC VA: 0x42446AC
	public void <>iFixBaseProxy_OnInitDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24031
{

	// Fields
	public static readonly UIHUDWereWolvesCreateRoom.<>c <>9; // 0x0
	public static Action<string> <>9__55_0; // 0x8

	// Methods

	// RVA: 0x42446B4 Offset: 0x42446B4 VA: 0x42446B4
	private static void .cctor() { }

	// RVA: 0x4244718 Offset: 0x4244718 VA: 0x4244718
	public void .ctor() { }

	// RVA: 0x4244720 Offset: 0x4244720 VA: 0x4244720
	internal void <OnConfirm>b__55_0(string s) { }
}
