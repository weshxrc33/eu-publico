// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSKeepsakeController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15078
{

	// Fields
	private const float WIDTH = 736;
	private const float HEIGHT = 515;
	private const float SHARE_OFFSET_CENTER = 40;
	private const float SHARE_OFFSET_BOTTOM = 50;
	private readonly Vector3 COUNT_POS_NORMAL; // 0xF0
	private readonly Vector3 COUNT_POS_SHARE; // 0xFC
	private const string PROGRESS_FORMAT = "[fs=40][fec21c]{0}[-][/fs]/{1}";
	private UINB2RESYSKeepsakeView m_View; // 0x108
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0x110
	private UIModelNB2RESYSCollection m_ModelNB2RESYSCollection; // 0x118
	private UIModelActivity m_ModelActivity; // 0x120
	private UIModelBigEvent m_ModelBigEvent; // 0x128
	private List<UINB2RESYSKeepsakeItemController> m_ItemList; // 0x130
	private UINB2RESYSKeepsakeController.EClaimState m_ClaimState; // 0x138
	private bool m_IsShareLayout; // 0x13C

	// Methods

	// RVA: 0x1843C5C Offset: 0x1843C5C VA: 0x1843C5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1843D08 Offset: 0x1843D08 VA: 0x1843D08 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1843D60 Offset: 0x1843D60 VA: 0x1843D60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1844688 Offset: 0x1844688 VA: 0x1844688
	private void RefreshTitleBg() { }

	// RVA: 0x18447C4 Offset: 0x18447C4 VA: 0x18447C4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1844900 Offset: 0x1844900 VA: 0x1844900
	private void OnSettingReady() { }

	// RVA: 0x184518C Offset: 0x184518C VA: 0x184518C
	private void OnObtainChanged() { }

	// RVA: 0x1844968 Offset: 0x1844968 VA: 0x1844968
	private void OpenItems() { }

	// RVA: 0x1844FAC Offset: 0x1844FAC VA: 0x1844FAC
	private void RefreshClaimProgress() { }

	// RVA: 0x184534C Offset: 0x184534C VA: 0x184534C
	private void OnClaimBtnClick() { }

	// RVA: 0x1845464 Offset: 0x1845464 VA: 0x1845464
	private void OnItemClick(Transform childTrans, NB2ReSysKeepsakeDesc desc) { }

	// RVA: 0x1844444 Offset: 0x1844444 VA: 0x1844444
	private void HideDetail() { }

	// RVA: 0x184590C Offset: 0x184590C VA: 0x184590C
	private Vector3 CalculateDetailPanelPosition(Vector3 itemPos) { }

	// RVA: 0x184557C Offset: 0x184557C VA: 0x184557C
	private void ShowDetail(Vector3 localPos, NB2ReSysKeepsakeDesc desc) { }

	// RVA: 0x1845A44 Offset: 0x1845A44 VA: 0x1845A44 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1845B88 Offset: 0x1845B88 VA: 0x1845B88 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1845404 Offset: 0x1845404 VA: 0x1845404
	private void GoToBR() { }

	// RVA: 0x1845C6C Offset: 0x1845C6C VA: 0x1845C6C
	private void GoToCS() { }

	// RVA: 0x1845CCC Offset: 0x1845CCC VA: 0x1845CCC
	private void ShowAwardPreview() { }

	// RVA: 0x1845E1C Offset: 0x1845E1C VA: 0x1845E1C
	private void OnShareBtnClick() { }

	// RVA: 0x1845FC8 Offset: 0x1845FC8 VA: 0x1845FC8 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x1846144 Offset: 0x1846144 VA: 0x1846144 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x18444AC Offset: 0x18444AC VA: 0x18444AC
	private void RefreshBottomUI(bool isShare) { }

	// RVA: 0x1846294 Offset: 0x1846294 VA: 0x1846294
	private void RefreshOwnedTime() { }

	// RVA: 0x1846360 Offset: 0x1846360 VA: 0x1846360 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x184648C Offset: 0x184648C VA: 0x184648C Slot: 52
	public override void OnCopyShareLink(bool success) { }

	// RVA: 0x1846504 Offset: 0x1846504 VA: 0x1846504 Slot: 51
	public override void OnSaveSharePhoto(bool success) { }

	// RVA: 0x18463F0 Offset: 0x18463F0 VA: 0x18463F0
	private void SendBigEventShareLog(bool success, uint platform) { }

	// RVA: 0x184657C Offset: 0x184657C VA: 0x184657C
	public void .ctor() { }

	// RVA: 0x184659C Offset: 0x184659C VA: 0x184659C
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x18465A4 Offset: 0x18465A4 VA: 0x18465A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x18465AC Offset: 0x18465AC VA: 0x18465AC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x18465B4 Offset: 0x18465B4 VA: 0x18465B4
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x18465BC Offset: 0x18465BC VA: 0x18465BC
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x18465C4 Offset: 0x18465C4 VA: 0x18465C4
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }

	// RVA: 0x18465CC Offset: 0x18465CC VA: 0x18465CC
	public void <>iFixBaseProxy_OnCopyShareLink(bool P0) { }

	// RVA: 0x18465D4 Offset: 0x18465D4 VA: 0x18465D4
	public void <>iFixBaseProxy_OnSaveSharePhoto(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EClaimState // TypeDefIndex: 15077
{

	// Fields
	public int value__; // 0x0
	public const UINB2RESYSKeepsakeController.EClaimState NotClaimable = 0;
	public const UINB2RESYSKeepsakeController.EClaimState Claimable = 1;
	public const UINB2RESYSKeepsakeController.EClaimState Claimed = 2;
}
