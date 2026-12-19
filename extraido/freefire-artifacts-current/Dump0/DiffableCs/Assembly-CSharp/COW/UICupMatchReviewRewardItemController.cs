// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchReviewRewardItemController : UIBaseController // TypeDefIndex: 16360
{

	// Fields
	private UICupMatchReviewRewardItemView m_View; // 0xB0
	private CupChestDesc m_AwardData; // 0xB8
	private bool m_IsLeft; // 0xC0
	private List<GameObject> LevelList; // 0xC8
	private List<GameObject> LeftRewardList; // 0xD0
	private List<GameObject> RightRewardList; // 0xD8
	private UIModelCupMatch m_ModelCupMatch; // 0xE0
	private int m_CupMatchKey; // 0xE8
	private Color m_BGColor; // 0xEC

	// Methods

	// RVA: 0x1D5B90C Offset: 0x1D5B90C VA: 0x1D5B90C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D5B9B0 Offset: 0x1D5B9B0 VA: 0x1D5B9B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D5C144 Offset: 0x1D5C144 VA: 0x1D5C144
	public void SetData(CupChestDesc data, bool isLeft, int key) { }

	// RVA: 0x1D5C1D8 Offset: 0x1D5C1D8 VA: 0x1D5C1D8
	private void RefreshView() { }

	// RVA: 0x1D5C4AC Offset: 0x1D5C4AC VA: 0x1D5C4AC
	private void RefreshRewardList() { }

	// RVA: 0x1D5C8B8 Offset: 0x1D5C8B8 VA: 0x1D5C8B8
	private void UpdateBGColor() { }

	// RVA: 0x1D5C974 Offset: 0x1D5C974 VA: 0x1D5C974
	public void .ctor() { }

	// RVA: 0x1D5CA74 Offset: 0x1D5CA74 VA: 0x1D5CA74
	public void <>iFixBaseProxy_OnUIInit() { }
}
