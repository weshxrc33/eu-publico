// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudWeaponAffixTipController : UIBaseController // TypeDefIndex: 22269
{

	// Fields
	private const float AUTO_CLOSE_DELAY = 2;
	private UIHudWeaponAffixTipView m_View; // 0xB0
	private uint m_DelayCall; // 0xB8

	// Methods

	// RVA: 0x3A022CC Offset: 0x3A022CC VA: 0x3A022CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A02380 Offset: 0x3A02380 VA: 0x3A02380 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3A023E0 Offset: 0x3A023E0 VA: 0x3A023E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A0257C Offset: 0x3A0257C VA: 0x3A0257C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A02640 Offset: 0x3A02640 VA: 0x3A02640
	public void SetData(bool showIcon, string iconName) { }

	// RVA: 0x3A027F8 Offset: 0x3A027F8 VA: 0x3A027F8
	private void OnDelayCall() { }

	// RVA: 0x3A02858 Offset: 0x3A02858 VA: 0x3A02858
	public void .ctor() { }

	// RVA: 0x3A028E0 Offset: 0x3A028E0 VA: 0x3A028E0
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x3A028E8 Offset: 0x3A028E8 VA: 0x3A028E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A028F0 Offset: 0x3A028F0 VA: 0x3A028F0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
