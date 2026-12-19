// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanLevelAwardItemController : UIBaseController // TypeDefIndex: 20065
{

	// Fields
	private UIClanLevelAwardItemView m_View; // 0xB0
	private const float DELAY_UNLOCK_ANIM = 1.83;
	private const float DELAY_LOCK_ANIM = 0.63;
	private uint m_DelayCallPlayLockAnim; // 0xB8
	private uint m_DelayCallPlayUnlockAnim; // 0xBC

	// Methods

	// RVA: 0x2EE6C80 Offset: 0x2EE6C80 VA: 0x2EE6C80
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EE6D2C Offset: 0x2EE6D2C VA: 0x2EE6D2C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EE6EC8 Offset: 0x2EE6EC8 VA: 0x2EE6EC8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2EE6F9C Offset: 0x2EE6F9C VA: 0x2EE6F9C
	public void SetViewData(ExchangeStoreItemDesc desc, bool islock, bool isConvert = false) { }

	// RVA: 0x2EE753C Offset: 0x2EE753C VA: 0x2EE753C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2EE75C4 Offset: 0x2EE75C4 VA: 0x2EE75C4
	private void <SetViewData>b__8_0() { }

	[CompilerGenerated]
	// RVA: 0x2EE7668 Offset: 0x2EE7668 VA: 0x2EE7668
	private void <SetViewData>b__8_1() { }

	// RVA: 0x2EE76C8 Offset: 0x2EE76C8 VA: 0x2EE76C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EE76D0 Offset: 0x2EE76D0 VA: 0x2EE76D0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
