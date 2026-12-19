// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponPropertyToggleController : UIBaseController // TypeDefIndex: 23830
{

	// Fields
	private UIWeaponPropertyToggleView m_View; // 0xB0
	private uint m_WeaponID; // 0xB8
	private WeaponSpecialMode m_SpecialMode; // 0xBC
	private bool m_IsSelected; // 0xC0
	private uint m_Level; // 0xC4

	// Properties
	public uint WeaponID { get; }
	public WeaponSpecialMode SpecialMode { get; }
	public bool IsSelected { get; }

	// Methods

	// RVA: 0x412F92C Offset: 0x412F92C VA: 0x412F92C
	public uint get_WeaponID() { }

	// RVA: 0x412F98C Offset: 0x412F98C VA: 0x412F98C
	public WeaponSpecialMode get_SpecialMode() { }

	// RVA: 0x412F9EC Offset: 0x412F9EC VA: 0x412F9EC
	public bool get_IsSelected() { }

	// RVA: 0x412FA4C Offset: 0x412FA4C VA: 0x412FA4C
	public static ResourceID GetResourceID() { }

	// RVA: 0x412FAF8 Offset: 0x412FAF8 VA: 0x412FAF8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x412FD2C Offset: 0x412FD2C VA: 0x412FD2C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x412FD90 Offset: 0x412FD90 VA: 0x412FD90
	private void OnBtnClick() { }

	// RVA: 0x412FF98 Offset: 0x412FF98 VA: 0x412FF98
	public void SetUIData(uint weaponID, bool selected, WeaponSpecialMode specialMode, bool isOriginal, uint level = 0) { }

	// RVA: 0x41303CC Offset: 0x41303CC VA: 0x41303CC
	public void SetSelected(bool selected) { }

	// RVA: 0x41304B0 Offset: 0x41304B0 VA: 0x41304B0
	public void .ctor() { }

	// RVA: 0x4130538 Offset: 0x4130538 VA: 0x4130538
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4130540 Offset: 0x4130540 VA: 0x4130540
	public void <>iFixBaseProxy_OnUIDestory() { }
}
