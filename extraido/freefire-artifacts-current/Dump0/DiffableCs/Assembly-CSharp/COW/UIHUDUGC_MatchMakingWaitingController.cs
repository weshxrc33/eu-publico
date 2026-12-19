// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_MatchMakingWaitingController : UIBaseController // TypeDefIndex: 19620
{

	// Fields
	private UIHUDUGC_MatchMakingWaitingView m_View; // 0xB0
	private float m_Time; // 0xB8
	public Action OnCancel; // 0xC0
	private UIModelCustomRoom m_ModelRoom; // 0xC8
	private UIGroupWaitingDropItem m_DragDropItem; // 0xD0
	private bool m_StopMatchmakingOnUIDestroy; // 0xD8

	// Methods

	// RVA: 0x2C79608 Offset: 0x2C79608 VA: 0x2C79608
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C796B4 Offset: 0x2C796B4 VA: 0x2C796B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C79BE8 Offset: 0x2C79BE8 VA: 0x2C79BE8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2C79CA4 Offset: 0x2C79CA4 VA: 0x2C79CA4
	private void Update() { }

	// RVA: 0x2C79E68 Offset: 0x2C79E68 VA: 0x2C79E68
	protected void OnBtnCancel() { }

	// RVA: 0x2C79F44 Offset: 0x2C79F44 VA: 0x2C79F44
	public void ShowCancelBtn(bool flag) { }

	// RVA: 0x2C79ACC Offset: 0x2C79ACC VA: 0x2C79ACC
	public void InitDrag() { }

	// RVA: 0x2C79FCC Offset: 0x2C79FCC VA: 0x2C79FCC
	private Vector2 GetBound() { }

	// RVA: 0x2C7A060 Offset: 0x2C7A060 VA: 0x2C7A060
	public void SetPanelDepth(int depth) { }

	// RVA: 0x2C7A0D4 Offset: 0x2C7A0D4 VA: 0x2C7A0D4
	public void .ctor() { }

	// RVA: 0x2C7A16C Offset: 0x2C7A16C VA: 0x2C7A16C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C7A174 Offset: 0x2C7A174 VA: 0x2C7A174
	public void <>iFixBaseProxy_OnUIDestory() { }
}
