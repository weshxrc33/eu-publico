// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudLevelObjectHPController : UIHudNameBaseController // TypeDefIndex: 32192
{

	// Fields
	private UIHudInfectionHPView m_View; // 0x108
	private BaseLevelObject m_LvlObj; // 0x110

	// Methods

	// RVA: 0x5577368 Offset: 0x5577368 VA: 0x5577368
	public static ResourceID GetResourceID() { }

	// RVA: 0x5577414 Offset: 0x5577414 VA: 0x5577414 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x557761C Offset: 0x557761C VA: 0x557761C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x5577680 Offset: 0x5577680 VA: 0x5577680 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x55776E0 Offset: 0x55776E0 VA: 0x55776E0 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x5577740 Offset: 0x5577740 VA: 0x5577740 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x55778DC Offset: 0x55778DC VA: 0x55778DC Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x5577938 Offset: 0x5577938 VA: 0x5577938
	public void BindLevelObject(BaseLevelObject lvlObj) { }

	// RVA: 0x55779C4 Offset: 0x55779C4 VA: 0x55779C4
	public void UnbindLevelObject() { }

	// RVA: 0x5577A3C Offset: 0x5577A3C VA: 0x5577A3C
	public void OnHpChanged(uint id, DJPPHMNBDGN lvlObjType, int oldHP, int curHP, int maxHP) { }

	// RVA: 0x5577CF4 Offset: 0x5577CF4 VA: 0x5577CF4
	public void .ctor() { }

	// RVA: 0x5577CFC Offset: 0x5577CFC VA: 0x5577CFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x5577D04 Offset: 0x5577D04 VA: 0x5577D04
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x5577D0C Offset: 0x5577D0C VA: 0x5577D0C
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x5577D14 Offset: 0x5577D14 VA: 0x5577D14
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x5577D1C Offset: 0x5577D1C VA: 0x5577D1C
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x5577D24 Offset: 0x5577D24 VA: 0x5577D24
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }
}
