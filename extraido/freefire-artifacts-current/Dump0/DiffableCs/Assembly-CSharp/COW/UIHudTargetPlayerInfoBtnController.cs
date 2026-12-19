// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTargetPlayerInfoBtnController : UIBaseController // TypeDefIndex: 22109
{

	// Fields
	private UIHudTargetPlayerInfoBtnView m_View; // 0xB0
	private uint m_DelayCallId; // 0xB8
	private HMGPJFPFGNN m_PlayerID; // 0xC0
	private bool m_ActionVisible; // 0xD8

	// Methods

	// RVA: 0x392DF28 Offset: 0x392DF28 VA: 0x392DF28
	public static ResourceID GetResourceID() { }

	// RVA: 0x392DFD4 Offset: 0x392DFD4 VA: 0x392DFD4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x392E308 Offset: 0x392E308 VA: 0x392E308 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x392E3D4 Offset: 0x392E3D4 VA: 0x392E3D4
	private void OnClickActionBtn() { }

	// RVA: 0x392E504 Offset: 0x392E504 VA: 0x392E504
	private void AimAtPlayerStart(uint playerID) { }

	// RVA: 0x392E980 Offset: 0x392E980 VA: 0x392E980
	private void AimAtPlayerEnd(float delayHideTime) { }

	// RVA: 0x392EADC Offset: 0x392EADC VA: 0x392EADC
	private void SetActionVisible(bool visible) { }

	// RVA: 0x392EB8C Offset: 0x392EB8C VA: 0x392EB8C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x392EC80 Offset: 0x392EC80 VA: 0x392EC80
	public void .ctor() { }

	// RVA: 0x392ED08 Offset: 0x392ED08 VA: 0x392ED08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x392ED10 Offset: 0x392ED10 VA: 0x392ED10
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x392ED18 Offset: 0x392ED18 VA: 0x392ED18
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
