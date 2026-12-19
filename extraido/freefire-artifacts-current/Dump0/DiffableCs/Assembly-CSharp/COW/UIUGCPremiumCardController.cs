// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCPremiumCardController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23750
{

	// Fields
	public Action onClickAction; // 0xB0
	private UIUGCPremiumCardView m_View; // 0xB8
	private UIModelUGCPremium m_UGCPremium; // 0xC0
	private bool m_ShowRedPoint; // 0xC8

	// Properties
	public UIButton Button { get; }
	public UIWidget GuideNode { get; }

	// Methods

	// RVA: 0x40EB94C Offset: 0x40EB94C VA: 0x40EB94C
	public static ResourceID GetResourceID() { }

	// RVA: 0x40EB9F8 Offset: 0x40EB9F8 VA: 0x40EB9F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40EBFA4 Offset: 0x40EBFA4 VA: 0x40EBFA4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x40EC028 Offset: 0x40EC028 VA: 0x40EC028
	public UIButton get_Button() { }

	// RVA: 0x40EC090 Offset: 0x40EC090 VA: 0x40EC090
	public UIWidget get_GuideNode() { }

	// RVA: 0x40EC0F8 Offset: 0x40EC0F8 VA: 0x40EC0F8
	private void OnClickCard() { }

	// RVA: 0x40EBDF8 Offset: 0x40EBDF8 VA: 0x40EBDF8
	private string GetRedPointKey() { }

	// RVA: 0x40EBF00 Offset: 0x40EBF00 VA: 0x40EBF00
	private void RefreshCardStatus() { }

	// RVA: 0x40EC6B4 Offset: 0x40EC6B4 VA: 0x40EC6B4
	private void OnPlayerPremiumChanged(int data) { }

	// RVA: 0x40EC718 Offset: 0x40EC718 VA: 0x40EC718
	public void PlayActiveAnim() { }

	// RVA: 0x40EC7E4 Offset: 0x40EC7E4 VA: 0x40EC7E4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x40EC8B0 Offset: 0x40EC8B0 VA: 0x40EC8B0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x40EC93C Offset: 0x40EC93C VA: 0x40EC93C
	public void .ctor() { }

	// RVA: 0x40EC9C4 Offset: 0x40EC9C4 VA: 0x40EC9C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40EC9CC Offset: 0x40EC9CC VA: 0x40EC9CC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 23749
{

	// Fields
	public UIDetailTipsController ctrl; // 0x10
	public Action <>9__1; // 0x18

	// Methods

	// RVA: 0x40EC6AC Offset: 0x40EC6AC VA: 0x40EC6AC
	public void .ctor() { }

	// RVA: 0x40EC9D4 Offset: 0x40EC9D4 VA: 0x40EC9D4
	internal void <OnClickCard>b__0(int i, UIDetailTipsBtnItemController goBtn) { }

	// RVA: 0x40ECAC0 Offset: 0x40ECAC0 VA: 0x40ECAC0
	internal void <OnClickCard>b__1() { }
}
