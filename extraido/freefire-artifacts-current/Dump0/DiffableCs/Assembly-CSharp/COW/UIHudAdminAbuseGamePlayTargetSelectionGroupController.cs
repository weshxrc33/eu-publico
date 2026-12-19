// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudAdminAbuseGamePlayTargetSelectionGroupController : UIBaseController // TypeDefIndex: 15779
{

	// Fields
	private UIHudAdminAbuseGamePlayTargetSelectionGroupView m_View; // 0xB0
	private readonly List<UIHudAdminAbuseGamePlayTargetSelectionItemController> m_RowItems; // 0xB8
	public Action<UIHudAdminAbuseGamePlayTargetSelectionItemController> OnPlayerClicked; // 0xC0
	public Action<UIHudAdminAbuseGamePlayTargetSelectionItemController> OnPlayerUnselected; // 0xC8
	public Func<HMGPJFPFGNN> GetSelectedPlayerID; // 0xD0

	// Methods

	// RVA: 0x1AD5F04 Offset: 0x1AD5F04 VA: 0x1AD5F04
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AD5FB0 Offset: 0x1AD5FB0 VA: 0x1AD5FB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AD0FF4 Offset: 0x1AD0FF4 VA: 0x1AD0FF4
	public void SetData(TargetSelectionTeamData teamData) { }

	// RVA: 0x1AD2E2C Offset: 0x1AD2E2C VA: 0x1AD2E2C
	public void ApplySelection(HMGPJFPFGNN selectedId) { }

	// RVA: 0x1AD6144 Offset: 0x1AD6144 VA: 0x1AD6144
	private UIHudAdminAbuseGamePlayTargetSelectionItemController GetOrCreateRow(int index) { }

	// RVA: 0x1AD6950 Offset: 0x1AD6950 VA: 0x1AD6950
	private void OnRowClicked(UIHudAdminAbuseGamePlayTargetSelectionItemController item) { }

	// RVA: 0x1AD69D0 Offset: 0x1AD69D0 VA: 0x1AD69D0
	private void OnRowUnselected(UIHudAdminAbuseGamePlayTargetSelectionItemController item) { }

	// RVA: 0x1AD6A50 Offset: 0x1AD6A50 VA: 0x1AD6A50
	public void .ctor() { }

	// RVA: 0x1AD6B08 Offset: 0x1AD6B08 VA: 0x1AD6B08
	public void <>iFixBaseProxy_OnUIInit() { }
}
