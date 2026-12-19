// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIEnterGroupRankEffectController : UIBaseController // TypeDefIndex: 20438
{

	// Fields
	private UIEnterGroupRankEffectView m_View; // 0xB0
	public Action<bool> onAnimFinished; // 0xB8
	private UIBRRankIconController m_BRRankIconController; // 0xC0
	private UICSRankIconController m_CSRankIconController; // 0xC8

	// Methods

	// RVA: 0x3096C14 Offset: 0x3096C14 VA: 0x3096C14
	public static ResourceID GetResourceID() { }

	// RVA: 0x3096CC0 Offset: 0x3096CC0 VA: 0x3096CC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3096F2C Offset: 0x3096F2C VA: 0x3096F2C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3096F90 Offset: 0x3096F90 VA: 0x3096F90 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3096FF4 Offset: 0x3096FF4 VA: 0x3096FF4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3097104 Offset: 0x3097104 VA: 0x3097104
	public void SetViewData(int rank, bool isBRRank, int anotherRank, uint peakRankPos = 0) { }

	// RVA: 0x30975F0 Offset: 0x30975F0 VA: 0x30975F0
	public void PlayAnim() { }

	// RVA: 0x3097660 Offset: 0x3097660 VA: 0x3097660
	private void OnAnimFinished() { }

	// RVA: 0x30976E0 Offset: 0x30976E0 VA: 0x30976E0
	private void OnEffectInterrupt() { }

	// RVA: 0x3097760 Offset: 0x3097760 VA: 0x3097760
	public void .ctor() { }

	// RVA: 0x30977E8 Offset: 0x30977E8 VA: 0x30977E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30977F0 Offset: 0x30977F0 VA: 0x30977F0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x30977F8 Offset: 0x30977F8 VA: 0x30977F8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3097800 Offset: 0x3097800 VA: 0x3097800
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
