// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWeaponExpContentController : UIBaseController // TypeDefIndex: 23816
{

	// Fields
	private UIWeaponExpContentView m_View; // 0xB0
	private List<UIWeaponExpItemController> m_Items; // 0xB8
	private List<WeaponExpUpdateInfo> m_WeaponExpUpdateInfoList; // 0xC0
	private const int DefaultShowNum = 4;
	private const float OnlyProficiencyPos = 64;
	private UIModelUser m_ModelUser; // 0xC8

	// Methods

	// RVA: 0x411F018 Offset: 0x411F018 VA: 0x411F018
	public static ResourceID GetResourceID() { }

	// RVA: 0x411F0C4 Offset: 0x411F0C4 VA: 0x411F0C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x411F364 Offset: 0x411F364 VA: 0x411F364
	private void SetData() { }

	// RVA: 0x411FBB4 Offset: 0x411FBB4 VA: 0x411FBB4
	public void PlayVFX() { }

	// RVA: 0x411FD70 Offset: 0x411FD70 VA: 0x411FD70
	public void DisableVFX() { }

	// RVA: 0x411FFA0 Offset: 0x411FFA0 VA: 0x411FFA0
	public int GetItemCount() { }

	// RVA: 0x4120020 Offset: 0x4120020 VA: 0x4120020
	public int GetItemWidth() { }

	// RVA: 0x4120118 Offset: 0x4120118 VA: 0x4120118
	public void SetOnlyProficiency() { }

	// RVA: 0x41201C4 Offset: 0x41201C4 VA: 0x41201C4
	public void .ctor() { }

	// RVA: 0x412027C Offset: 0x412027C VA: 0x412027C
	public void <>iFixBaseProxy_OnUIInit() { }
}
