// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchReviewRewardItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 17317
{

	// Fields
	private LadderMatchReviewRewardItemView m_View; // 0xB0
	private UIModelLadderMatch m_Model; // 0xB8
	private UICSRankIconController m_CSRankIconController; // 0xC0
	private UIBRRankIconController m_BRRankIconController; // 0xC8
	private UIHippoCrisisRankIconController m_HCRankIconController; // 0xD0
	private List<UILadderMatchReviewMiniItemController> m_MiniItemCtrlList; // 0xD8
	private UILadderMatchReviewMiniItemController m_FirstRankRewardItemCtr; // 0xE0
	private uint m_DelayCallID; // 0xE8

	// Methods

	// RVA: 0x21CFE34 Offset: 0x21CFE34 VA: 0x21CFE34
	public static ResourceID GetResourceID() { }

	// RVA: 0x21CFEE0 Offset: 0x21CFEE0 VA: 0x21CFEE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21D00D8 Offset: 0x21D00D8 VA: 0x21D00D8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x21D01A0 Offset: 0x21D01A0 VA: 0x21D01A0
	public void SetViewData(object data, int data_index) { }

	// RVA: 0x21D18C4 Offset: 0x21D18C4 VA: 0x21D18C4
	private void ResetRewardScrollView() { }

	// RVA: 0x21D1C20 Offset: 0x21D1C20 VA: 0x21D1C20
	private void OnEnable() { }

	// RVA: 0x21D1A44 Offset: 0x21D1A44 VA: 0x21D1A44
	private void InitTrans() { }

	// RVA: 0x21D1CA0 Offset: 0x21D1CA0 VA: 0x21D1CA0 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x21D1D34 Offset: 0x21D1D34 VA: 0x21D1D34 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x21D1DCC Offset: 0x21D1DCC VA: 0x21D1DCC Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x21D1E48 Offset: 0x21D1E48 VA: 0x21D1E48
	public void .ctor() { }

	// RVA: 0x21D1F00 Offset: 0x21D1F00 VA: 0x21D1F00
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21D1F08 Offset: 0x21D1F08 VA: 0x21D1F08
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
