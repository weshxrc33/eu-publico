// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewTeammatePanelController : UIBaseController // TypeDefIndex: 16078
{

	// Fields
	private UIBRMatchReviewTeammatePanelView m_View; // 0xB0
	private List<UIBRMatchReviewTeamMemberItemController> m_MemberControllers; // 0xB8
	private HashSet<uint> m_VisiblePlayerIds; // 0xC0

	// Properties
	private UIBRMatchReviewController ReviewCtrl { get; }

	// Methods

	// RVA: 0x1C18C0C Offset: 0x1C18C0C VA: 0x1C18C0C
	private UIBRMatchReviewController get_ReviewCtrl() { }

	// RVA: 0x1C18CCC Offset: 0x1C18CCC VA: 0x1C18CCC
	public HashSet<uint> GetVisiblePlayerIds() { }

	// RVA: 0x1C18D24 Offset: 0x1C18D24 VA: 0x1C18D24
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C18DD0 Offset: 0x1C18DD0 VA: 0x1C18DD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C18F64 Offset: 0x1C18F64 VA: 0x1C18F64 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1C18FC0 Offset: 0x1C18FC0 VA: 0x1C18FC0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C190B4 Offset: 0x1C190B4 VA: 0x1C190B4
	public void SetData(List<KFEKHDCHDGH> players, uint localPlayerID) { }

	// RVA: 0x1C1984C Offset: 0x1C1984C VA: 0x1C1984C
	public void OnMemberVisibilityChanged(uint playerId, bool isVisible) { }

	// RVA: 0x1C19024 Offset: 0x1C19024 VA: 0x1C19024
	public void ClearData() { }

	// RVA: 0x1C195FC Offset: 0x1C195FC VA: 0x1C195FC
	private void CleanupMembers() { }

	// RVA: 0x1C19CA0 Offset: 0x1C19CA0 VA: 0x1C19CA0
	public void .ctor() { }

	// RVA: 0x1C19DB0 Offset: 0x1C19DB0 VA: 0x1C19DB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C19DB8 Offset: 0x1C19DB8 VA: 0x1C19DB8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1C19DC0 Offset: 0x1C19DC0 VA: 0x1C19DC0
	public void <>iFixBaseProxy_OnUIClose() { }
}
