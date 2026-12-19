// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchTeamProfileController : UIBaseController // TypeDefIndex: 16386
{

	// Fields
	public UICupMatchTeamProfileView m_View; // 0xB0
	protected UICupMatchTeamProfileController.InfoEasyListFactory m_InfoEasyListFactory; // 0xB8
	protected UICupMatchTeamOverviewController m_TeamOverviewUI; // 0xC0
	protected int m_CupMatchKey; // 0xC8
	protected Vector3 m_RecruitBtnInitPos; // 0xCC

	// Methods

	// RVA: 0x1D7132C Offset: 0x1D7132C VA: 0x1D7132C
	public static ResourceID UIResource() { }

	// RVA: 0x1D713D0 Offset: 0x1D713D0 VA: 0x1D713D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: -1 Offset: -1
	public T OpenChild<T>(Transform parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CF188 Offset: 0x79CF188 VA: 0x79CF188
	|-UICupMatchTeamProfileController.OpenChild<object>
	*/

	// RVA: 0x1D71854 Offset: 0x1D71854 VA: 0x1D71854
	protected Bounds CalcPriceContainerBounds(Transform priceContainer) { }

	// RVA: 0x1D718D4 Offset: 0x1D718D4 VA: 0x1D718D4
	protected void UpdateRecruitPostion(List<UIModelCupMatch.AccountInfoBasicWithCupInfo> list) { }

	// RVA: 0x1D71AD0 Offset: 0x1D71AD0 VA: 0x1D71AD0
	public void UpdateTeamMemberView(CupTeamInfo teamInfo, List<UIModelCupMatch.AccountInfoBasicWithCupInfo> members, bool sortPresence = false) { }

	// RVA: 0x1D71CA0 Offset: 0x1D71CA0 VA: 0x1D71CA0
	public void .ctor() { }

	// RVA: 0x1D71D28 Offset: 0x1D71D28 VA: 0x1D71D28
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class InfoEasyListFactory : IEasyList // TypeDefIndex: 16385
{

	// Fields
	private UICupMatchTeamProfileController teamProfile; // 0x10
	public bool ShowPresence; // 0x18
	public bool ShowPopupMenu; // 0x19
	public int CupMatchKey; // 0x1C

	// Methods

	// RVA: 0x1D71818 Offset: 0x1D71818 VA: 0x1D71818
	public void .ctor(UICupMatchTeamProfileController teamProfile) { }

	// RVA: 0x1D71D30 Offset: 0x1D71D30 VA: 0x1D71D30 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1D71D98 Offset: 0x1D71D98 VA: 0x1D71D98 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}
