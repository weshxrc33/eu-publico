// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILoadingCardController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22512
{

	// Fields
	private UILoadingPlayerInfoController m_BattleCardCtrl; // 0xB0
	private UIModelProfile m_ModelProfile; // 0xB8
	private UIModelLadderMatch m_ModelLadderMatch; // 0xC0
	private UIModelCSLadderMatch m_ModelCsLadderMatch; // 0xC8
	private UIModelCredit m_ModelCredit; // 0xD0

	// Properties
	public UILoadingPlayerInfoController BattleCardCtrl { get; }

	// Methods

	// RVA: 0x3B359C0 Offset: 0x3B359C0 VA: 0x3B359C0
	public UILoadingPlayerInfoController get_BattleCardCtrl() { }

	// RVA: 0x3B35A20 Offset: 0x3B35A20 VA: 0x3B35A20
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B35ACC Offset: 0x3B35ACC VA: 0x3B35ACC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B35C8C Offset: 0x3B35C8C VA: 0x3B35C8C
	public void InitViewAndRefreshLoadingCardUI(uint cardId = 0, bool refreshUI = true, bool changeScale = true, LoadingCardShowPage showPage = 0, int maxDepth = 0) { }

	// RVA: 0x3B36054 Offset: 0x3B36054 VA: 0x3B36054
	public void ChangeBattleCardUIState() { }

	// RVA: 0x3B3612C Offset: 0x3B3612C VA: 0x3B3612C
	public bool GetBattleCardUIState() { }

	// RVA: 0x3B36204 Offset: 0x3B36204 VA: 0x3B36204 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3B36268 Offset: 0x3B36268 VA: 0x3B36268 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B364C4 Offset: 0x3B364C4 VA: 0x3B364C4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B365E0 Offset: 0x3B365E0 VA: 0x3B365E0
	public void .ctor() { }

	// RVA: 0x3B36668 Offset: 0x3B36668 VA: 0x3B36668
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B36670 Offset: 0x3B36670 VA: 0x3B36670
	public void <>iFixBaseProxy_OnUIDestory() { }
}
