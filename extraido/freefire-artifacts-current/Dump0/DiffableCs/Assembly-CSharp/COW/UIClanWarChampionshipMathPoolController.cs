// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanWarChampionshipMathPoolController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 20112
{

	// Fields
	private UIClanWarChampionshipMathPoolView m_View; // 0xF0
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0xF8
	private UIModelClanWarV2 m_ModelClanWarV2; // 0x100
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0x108
	private List<LeaderBoardInfo> m_Data; // 0x110
	private uint m_SeasonId; // 0x118
	private ClanWarChampionshipStage m_Stage; // 0x120
	private LeaderBoardIDV2 m_BoardV2; // 0x128
	private UIClanWarChampionshipGuildItemController m_Self; // 0x130
	private UIClickMask m_ClickMask; // 0x138

	// Methods

	// RVA: 0x2F422E4 Offset: 0x2F422E4 VA: 0x2F422E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F42390 Offset: 0x2F42390 VA: 0x2F42390 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x2F423F0 Offset: 0x2F423F0 VA: 0x2F423F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F42748 Offset: 0x2F42748 VA: 0x2F42748 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2F428D8 Offset: 0x2F428D8 VA: 0x2F428D8
	public void RefreshView() { }

	// RVA: 0x2F39C24 Offset: 0x2F39C24 VA: 0x2F39C24
	public void ShowClanBriefBox(ClanInfo info) { }

	// RVA: 0x2F42BF8 Offset: 0x2F42BF8 VA: 0x2F42BF8
	private void OnCloseBtnClick() { }

	// RVA: 0x2F42C5C Offset: 0x2F42C5C VA: 0x2F42C5C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F42CC0 Offset: 0x2F42CC0 VA: 0x2F42CC0 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2F42DA0 Offset: 0x2F42DA0 VA: 0x2F42DA0 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2F42E10 Offset: 0x2F42E10 VA: 0x2F42E10 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F4305C Offset: 0x2F4305C VA: 0x2F4305C Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F430E8 Offset: 0x2F430E8 VA: 0x2F430E8
	public void .ctor() { }

	// RVA: 0x2F43174 Offset: 0x2F43174 VA: 0x2F43174
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x2F4317C Offset: 0x2F4317C VA: 0x2F4317C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F43184 Offset: 0x2F43184 VA: 0x2F43184
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2F4318C Offset: 0x2F4318C VA: 0x2F4318C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
