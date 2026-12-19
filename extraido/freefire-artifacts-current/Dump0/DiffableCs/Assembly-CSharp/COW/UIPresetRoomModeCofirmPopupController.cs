// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPresetRoomModeCofirmPopupController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23017
{

	// Fields
	private UIPresetRoomModeCofirmPopupView m_View; // 0xF0
	private UIModelCustomRoom m_ModelCustomRoom; // 0xF8
	private UIModelOptionalDownload m_ModelDownload; // 0x100
	private MapModeData m_MapModeData; // 0x108
	private PresetRoomCreateRuleInfo m_RuleInfo; // 0x110
	private DropListConfigInfo m_DropInfo; // 0x118
	private List<UIPresetRoomModeCofirmTagController> m_TagControllers; // 0x120
	private bool m_IsQuickJoinCountDown; // 0x128
	private object m_QuickJoinRequestToken; // 0x130
	private UICountDownLabel m_CreateCountDownLabel; // 0x138
	private UICountDownLabel m_QuickJoinCountDownLabel; // 0x140
	private CountDownConfig m_QuickJoinCountDownConfig; // 0x148
	private const string CreateRoomLabelKey = "TXT_ROOM_LOBBY_CREATE";
	private const string QuickJoinLabelKey = "T_35_ZF_ROOM_QUICKJOIN";

	// Properties
	private uint QuickJoinCoolDownSeconds { get; }

	// Methods

	// RVA: 0x3D75480 Offset: 0x3D75480 VA: 0x3D75480
	private uint get_QuickJoinCoolDownSeconds() { }

	// RVA: 0x3D75534 Offset: 0x3D75534 VA: 0x3D75534
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D755E8 Offset: 0x3D755E8 VA: 0x3D755E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D75B1C Offset: 0x3D75B1C VA: 0x3D75B1C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D75B90 Offset: 0x3D75B90 VA: 0x3D75B90 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D75E2C Offset: 0x3D75E2C VA: 0x3D75E2C
	public void SetData(MapModeData mapModeData, PresetRoomCreateRuleInfo ruleInfo, DropListConfigInfo dropInfo) { }

	// RVA: 0x3D75FFC Offset: 0x3D75FFC VA: 0x3D75FFC
	private void RefreshCDN() { }

	// RVA: 0x3D761F8 Offset: 0x3D761F8 VA: 0x3D761F8
	private void RefreshTags() { }

	// RVA: 0x3D767D0 Offset: 0x3D767D0 VA: 0x3D767D0
	private bool CanDoRoomAction() { }

	// RVA: 0x3D759D8 Offset: 0x3D759D8 VA: 0x3D759D8
	private UICountDownLabel GetOrAddCountDownLabel(UILabel label) { }

	// RVA: 0x3D76660 Offset: 0x3D76660 VA: 0x3D76660
	private void RefreshButtonLabels() { }

	// RVA: 0x3D76A40 Offset: 0x3D76A40 VA: 0x3D76A40
	private void RefreshCreateRoomLabel() { }

	// RVA: 0x3D76D70 Offset: 0x3D76D70 VA: 0x3D76D70
	private bool TryGetPresetCreateRoomCoolDownEndTime(out ulong coolDownEndTime) { }

	// RVA: 0x3D76C64 Offset: 0x3D76C64 VA: 0x3D76C64
	private void RefreshQuickJoinLabel() { }

	// RVA: 0x3D76E04 Offset: 0x3D76E04 VA: 0x3D76E04
	private void OnQuickJoinCountDownStarted() { }

	// RVA: 0x3D76E90 Offset: 0x3D76E90 VA: 0x3D76E90
	private void OnQuickJoinCountDownEnded() { }

	// RVA: 0x3D76EF0 Offset: 0x3D76EF0 VA: 0x3D76EF0
	private void OnBtnCreateRoom() { }

	// RVA: 0x3D773D4 Offset: 0x3D773D4 VA: 0x3D773D4
	private bool NeedDownloadMap() { }

	// RVA: 0x3D77870 Offset: 0x3D77870 VA: 0x3D77870
	private void OnBtnQuickJoin() { }

	// RVA: 0x3D77750 Offset: 0x3D77750 VA: 0x3D77750
	private void LogPresetRoomClick(string clickName) { }

	// RVA: 0x3D77C34 Offset: 0x3D77C34 VA: 0x3D77C34 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D77DEC Offset: 0x3D77DEC VA: 0x3D77DEC Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D77B70 Offset: 0x3D77B70 VA: 0x3D77B70
	private string GetPresetSlotLogValue() { }

	// RVA: 0x3D77E78 Offset: 0x3D77E78 VA: 0x3D77E78
	public void .ctor() { }

	// RVA: 0x3D77F44 Offset: 0x3D77F44 VA: 0x3D77F44
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D77F4C Offset: 0x3D77F4C VA: 0x3D77F4C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3D77F54 Offset: 0x3D77F54 VA: 0x3D77F54
	public void <>iFixBaseProxy_OnUIDestory() { }
}
