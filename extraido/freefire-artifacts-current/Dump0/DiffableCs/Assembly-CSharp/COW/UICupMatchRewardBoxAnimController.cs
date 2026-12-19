// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchRewardBoxAnimController : UIBaseController // TypeDefIndex: 16365
{

	// Fields
	private UICupMatchRewardBoxView m_View; // 0xB0
	private List<Transform> m_ResultTrans; // 0xB8
	private List<CupMatchRewardBoxResultItem> m_ResultItems; // 0xC0
	private UIModelCupMatch m_ModelCupMatch; // 0xC8
	private int m_CupMatchKey; // 0xD0
	private List<GameObject> m_BoxEffects; // 0xD8

	// Methods

	// RVA: 0x1D6015C Offset: 0x1D6015C VA: 0x1D6015C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D60200 Offset: 0x1D60200 VA: 0x1D60200 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D60B38 Offset: 0x1D60B38 VA: 0x1D60B38 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D60C50 Offset: 0x1D60C50 VA: 0x1D60C50
	public void Init(int key) { }

	// RVA: 0x1D61120 Offset: 0x1D61120 VA: 0x1D61120
	public void ShowClaimed() { }

	// RVA: 0x1D60E58 Offset: 0x1D60E58 VA: 0x1D60E58
	private void RefreshBox() { }

	// RVA: 0x1D60880 Offset: 0x1D60880 VA: 0x1D60880
	private void CreateResultItem() { }

	// RVA: 0x1D60CBC Offset: 0x1D60CBC VA: 0x1D60CBC
	private void UpdateResultItem() { }

	// RVA: 0x1D611FC Offset: 0x1D611FC VA: 0x1D611FC
	private void AnimationEventHandler(string data) { }

	// RVA: 0x1D6118C Offset: 0x1D6118C VA: 0x1D6118C
	private bool NeedUpdateBox() { }

	// RVA: 0x1D61538 Offset: 0x1D61538 VA: 0x1D61538
	public void .ctor() { }

	// RVA: 0x1D61698 Offset: 0x1D61698 VA: 0x1D61698
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D616A0 Offset: 0x1D616A0 VA: 0x1D616A0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
