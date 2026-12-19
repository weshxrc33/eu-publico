// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudHGGatherController : UIBaseController // TypeDefIndex: 17020
{

	// Fields
	private UIHudHGGatherView m_View; // 0xB0
	public bool showweapon; // 0xB8
	private bool showbuff; // 0xB9

	// Methods

	// RVA: 0x2055304 Offset: 0x2055304 VA: 0x2055304
	public static ResourceID GetResourceID() { }

	// RVA: 0x20553B0 Offset: 0x20553B0 VA: 0x20553B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2055620 Offset: 0x2055620 VA: 0x2055620 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x2055684 Offset: 0x2055684 VA: 0x2055684
	private void Update() { }

	// RVA: 0x2055894 Offset: 0x2055894 VA: 0x2055894
	public void ChangeShowBuff(bool show) { }

	// RVA: 0x2055728 Offset: 0x2055728 VA: 0x2055728
	private void CheckShowWeapon() { }

	// RVA: 0x2055560 Offset: 0x2055560 VA: 0x2055560
	private void ShowBar(bool show) { }

	// RVA: 0x20558FC Offset: 0x20558FC VA: 0x20558FC
	public void OnGatherEnergyChange(bool showEffect, uint curEnergy, uint maxEnergy) { }

	// RVA: 0x20559B0 Offset: 0x20559B0 VA: 0x20559B0
	public void .ctor() { }

	// RVA: 0x2055A38 Offset: 0x2055A38 VA: 0x2055A38
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2055A40 Offset: 0x2055A40 VA: 0x2055A40
	public void <>iFixBaseProxy_OnDestroy() { }
}
