// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchRewardBoxController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16366
{

	// Fields
	private UICupMatchRewardBoxView m_View; // 0xB0
	private List<Transform> m_ResultTrans; // 0xB8
	private List<CupMatchRewardBoxResultItem> m_ResultItems; // 0xC0
	private UIModelCupMatch m_ModelCupMatch; // 0xC8
	private uint m_CupMatchType; // 0xD0
	private uint m_CupMatchID; // 0xD4
	private int m_CupMatchKey; // 0xD8
	private CupChestDesc m_CacheReward; // 0xE0
	private bool m_CanShowReward; // 0xE8
	private List<GameObject> m_BoxEffects; // 0xF0

	// Methods

	// RVA: 0x1D616A8 Offset: 0x1D616A8 VA: 0x1D616A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D6174C Offset: 0x1D6174C VA: 0x1D6174C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D62054 Offset: 0x1D62054 VA: 0x1D62054 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D51070 Offset: 0x1D51070 VA: 0x1D51070
	public void Init(int key, bool top, bool showReward = true) { }

	// RVA: 0x1D516AC Offset: 0x1D516AC VA: 0x1D516AC
	public void RefreshBox() { }

	// RVA: 0x1D62260 Offset: 0x1D62260 VA: 0x1D62260
	private void RefreshBoxState() { }

	// RVA: 0x1D61D9C Offset: 0x1D61D9C VA: 0x1D61D9C
	private void CreateResultItem() { }

	// RVA: 0x1D620C4 Offset: 0x1D620C4 VA: 0x1D620C4
	private void UpdateResultItem() { }

	// RVA: 0x1D62358 Offset: 0x1D62358 VA: 0x1D62358
	private void OnRewardClick() { }

	// RVA: 0x1D62604 Offset: 0x1D62604 VA: 0x1D62604 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D62758 Offset: 0x1D62758 VA: 0x1D62758 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D627DC Offset: 0x1D627DC VA: 0x1D627DC
	public void .ctor() { }

	// RVA: 0x1D6293C Offset: 0x1D6293C VA: 0x1D6293C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D62944 Offset: 0x1D62944 VA: 0x1D62944
	public void <>iFixBaseProxy_OnUIDestory() { }
}
