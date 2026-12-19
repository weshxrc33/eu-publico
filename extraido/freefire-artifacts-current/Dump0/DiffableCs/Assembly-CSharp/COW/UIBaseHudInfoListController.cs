// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBaseHudInfoListController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19839
{

	// Fields
	protected const uint SINGLE_PLAYER_CELL_HEIGHT = 80;
	protected const uint DUO_PLAYER_CELL_HEIGHT = 150;
	protected const uint TRIPLE_PLAYER_CELL_HEIGHT = 210;
	protected const uint QUAD_PLAYER_CELL_HEIGHT = 270;
	protected const uint PENTA_PLAYER_CELL_HEIGHT = 330;
	protected const uint SIX_PLAYER_CELL_HEIGHT = 405;
	protected const uint EIGHT_PLAYER_CELL_HEIGHT = 570;
	protected const uint TWELVE_PLAYER_CELL_HEIGHT = 810;
	protected const int SINGLE_PLAYER_ITEM_HEIGHT = 78;
	protected const int MULTI_PLAYER_ITEM_HEIGHT = 58;
	protected UIBaseHudInfoListView m_BaseView; // 0xB0
	protected UIModelSpectator m_Model; // 0xB8
	protected MHDHIJFMCHE m_CurrentGroupMode; // 0xC0
	protected Vector3 m_PlayerGridTransform; // 0xC4
	protected float CELL_WIDTH; // 0xD0
	protected float m_CellHeight; // 0xD4
	protected float m_PlayerPanelHeight; // 0xD8
	protected Vector3 m_MoveRelative; // 0xDC
	protected UIScrollView m_PlayerScrollView; // 0xE8
	private bool m_ShowInfoList; // 0xF0

	// Properties
	protected virtual bool HasAirdropTab { get; }

	// Methods

	// RVA: 0x2D965F4 Offset: 0x2D965F4 VA: 0x2D965F4 Slot: 60
	protected virtual bool get_HasAirdropTab() { }

	// RVA: 0x2D96654 Offset: 0x2D96654 VA: 0x2D96654 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D96F5C Offset: 0x2D96F5C VA: 0x2D96F5C
	protected void OnHotkeyInfoTabChanged(bool isPlayer) { }

	// RVA: 0x2D97284 Offset: 0x2D97284 VA: 0x2D97284
	private void OnCloseInfoTab() { }

	// RVA: 0x2D97300 Offset: 0x2D97300 VA: 0x2D97300
	protected void AutoscrollToSelectedPlayer(ObserverSwitchContext ctx) { }

	// RVA: 0x2D9756C Offset: 0x2D9756C VA: 0x2D9756C
	protected void RefreshAirdropSelected(int value) { }

	// RVA: 0x2D975E8 Offset: 0x2D975E8 VA: 0x2D975E8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D977C0 Offset: 0x2D977C0 VA: 0x2D977C0
	protected void OnCloseClick() { }

	// RVA: 0x2D970C4 Offset: 0x2D970C4 VA: 0x2D970C4
	protected void OnPlayerTabClick() { }

	// RVA: 0x2D9719C Offset: 0x2D9719C VA: 0x2D9719C
	protected void OnAirdropTabClick() { }

	// RVA: 0x2D96CDC Offset: 0x2D96CDC VA: 0x2D96CDC
	protected void SetPlayerGridParam() { }

	// RVA: 0x2D978B8 Offset: 0x2D978B8 VA: 0x2D978B8
	protected void RefreshPlayerList() { }

	// RVA: 0x2D979A4 Offset: 0x2D979A4 VA: 0x2D979A4
	protected void RefreshAirdropList() { }

	// RVA: 0x2D97A18 Offset: 0x2D97A18 VA: 0x2D97A18 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D97B90 Offset: 0x2D97B90 VA: 0x2D97B90 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D97C1C Offset: 0x2D97C1C VA: 0x2D97C1C Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2D97D1C Offset: 0x2D97D1C VA: 0x2D97D1C Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2D96E44 Offset: 0x2D96E44 VA: 0x2D96E44
	protected void ShowHudInfoList(bool value) { }

	// RVA: 0x2D97D8C Offset: 0x2D97D8C VA: 0x2D97D8C
	private void OnShowFinished() { }

	// RVA: 0x2D97E64 Offset: 0x2D97E64 VA: 0x2D97E64
	private void OnGlobalEventOpen(bool data) { }

	// RVA: 0x2D97EE8 Offset: 0x2D97EE8 VA: 0x2D97EE8
	private void OnPollEntryOpen() { }

	// RVA: 0x2D97F60 Offset: 0x2D97F60 VA: 0x2D97F60
	public void .ctor() { }

	// RVA: 0x2D98020 Offset: 0x2D98020 VA: 0x2D98020
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D98028 Offset: 0x2D98028 VA: 0x2D98028
	public void <>iFixBaseProxy_OnUIDestory() { }
}
