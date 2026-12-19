// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITenth_Special_Sys_UpgradeController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15272
{

	// Fields
	private UITenth_Special_Sys_UpgradeWndView m_View; // 0xB0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xB8
	private UIModelActivity m_ModelActivity; // 0xC0
	private UIModelTenth_Special_Sys m_Model; // 0xC8
	private UIModelInventory m_ModelInventory; // 0xD0
	private uint m_CurSkinId; // 0xD8
	private int m_CurLevel; // 0xDC
	private uint m_UpgradeFragmentItemId; // 0xE0
	private uint m_UpgradeFragmentCurrentCount; // 0xE4

	// Methods

	// RVA: 0x1913368 Offset: 0x1913368 VA: 0x1913368
	public static ResourceID GetResourceID() { }

	// RVA: 0x1913414 Offset: 0x1913414 VA: 0x1913414 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1913790 Offset: 0x1913790 VA: 0x1913790
	public void SetPanelDepth(int depth) { }

	// RVA: 0x1913810 Offset: 0x1913810 VA: 0x1913810
	public void Refresh(uint skinId, int level) { }

	// RVA: 0x1913F5C Offset: 0x1913F5C VA: 0x1913F5C
	private void RefreshUpgradeFragmentDescription(uint skinId, int level) { }

	// RVA: 0x19144EC Offset: 0x19144EC VA: 0x19144EC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19148E0 Offset: 0x19148E0 VA: 0x19148E0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1913A94 Offset: 0x1913A94 VA: 0x1913A94
	private void RefreshLevelDescription(uint skinId, int level) { }

	// RVA: 0x19143BC Offset: 0x19143BC VA: 0x19143BC
	private bool HasNextLevelPrivilege(uint skinId, int level) { }

	// RVA: 0x19139D0 Offset: 0x19139D0 VA: 0x19139D0
	private void ResolveCurrentEvoGunLevel(ref uint skinId, ref int level) { }

	// RVA: 0x1913900 Offset: 0x1913900 VA: 0x1913900
	private bool IsCurrentActivityWeapon(uint skinId) { }

	// RVA: 0x1914814 Offset: 0x1914814 VA: 0x1914814
	private bool IsCurrentEvoGun(uint skinId) { }

	// RVA: 0x19149A8 Offset: 0x19149A8 VA: 0x19149A8
	private void OnGotoLinkBtnClick() { }

	// RVA: 0x1914CCC Offset: 0x1914CCC VA: 0x1914CCC
	public void .ctor() { }

	// RVA: 0x1914D54 Offset: 0x1914D54 VA: 0x1914D54
	public void <>iFixBaseProxy_OnUIInit() { }
}
