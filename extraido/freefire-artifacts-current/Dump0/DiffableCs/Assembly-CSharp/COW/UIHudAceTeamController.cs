// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudAceTeamController : UIHUDFeedbackItemBaseController // TypeDefIndex: 21073
{

	// Fields
	private UIHudAceTeamView m_View; // 0xC0
	private UIHudClanAceTeamController m_ClanCtrl; // 0xC8
	private GameObject m_UIFXGo; // 0xD0
	private ResourceID m_CurrentShowResID; // 0xD8
	private Animation m_CurrentUIFXAnimation; // 0xE0
	private LRUCacheResource m_vfxCache; // 0xE8
	private const int VFX_CACHE_CAPACITY = 10;
	private uint m_TicketID; // 0xF0

	// Methods

	// RVA: 0x33C600C Offset: 0x33C600C VA: 0x33C600C
	public static ResourceID GetResourceID() { }

	// RVA: 0x33C60B8 Offset: 0x33C60B8 VA: 0x33C60B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33C63B0 Offset: 0x33C63B0 VA: 0x33C63B0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33C6670 Offset: 0x33C6670 VA: 0x33C6670
	private void ResetAndPlayView() { }

	// RVA: 0x33C6708 Offset: 0x33C6708 VA: 0x33C6708
	private void HandleClanAceTeam(HMGPJFPFGNN beKilledID) { }

	// RVA: 0x33C6980 Offset: 0x33C6980 VA: 0x33C6980
	private void HandleNormalKillIcon(uint weaponSkinID) { }

	// RVA: 0x33C6EC8 Offset: 0x33C6EC8 VA: 0x33C6EC8
	private void SetTextLabelBG(uint weaponSkinID) { }

	// RVA: 0x33C6BF0 Offset: 0x33C6BF0 VA: 0x33C6BF0
	private void SetPrivilegeLabel(uint weaponSkinID) { }

	// RVA: 0x33C6FEC Offset: 0x33C6FEC VA: 0x33C6FEC
	public void SetViewData(HMGPJFPFGNN beKilledID, uint weaponSkinID, HMGPJFPFGNN killerID) { }

	// RVA: 0x33C7644 Offset: 0x33C7644 VA: 0x33C7644
	private void PlaySoundEffect() { }

	// RVA: 0x33C77D4 Offset: 0x33C77D4 VA: 0x33C77D4 Slot: 56
	public override void ShowIcon(NotificationData data) { }

	// RVA: 0x33C7168 Offset: 0x33C7168 VA: 0x33C7168
	private void ProcessPrivilegeVFXAdd(uint weaponSkinID, HMGPJFPFGNN killerID) { }

	// RVA: 0x33C7950 Offset: 0x33C7950 VA: 0x33C7950
	private void ProcessSpecialVFXInKillHud(WeaponSkinData skinData) { }

	// RVA: 0x33C7B60 Offset: 0x33C7B60 VA: 0x33C7B60
	private bool IsValidSkinData(WeaponSkinData skinData) { }

	// RVA: 0x33C7C90 Offset: 0x33C7C90 VA: 0x33C7C90
	private bool IsShowingSameVFX(ResourceID vfxResID) { }

	// RVA: 0x33C6518 Offset: 0x33C6518 VA: 0x33C6518
	private void HideCurrentVFX() { }

	// RVA: 0x33C7DA0 Offset: 0x33C7DA0 VA: 0x33C7DA0
	private GameObject GetOrCreateVFXFromManager(ResourceID vfxResID) { }

	// RVA: 0x33C7E44 Offset: 0x33C7E44 VA: 0x33C7E44
	private void SetupVFX(GameObject vfxObject, ResourceID vfxResID) { }

	// RVA: 0x33C6248 Offset: 0x33C6248 VA: 0x33C6248
	private void InitializeVFXCache() { }

	// RVA: 0x33C65EC Offset: 0x33C65EC VA: 0x33C65EC
	private void CleanupVFXCache() { }

	// RVA: 0x33C8380 Offset: 0x33C8380 VA: 0x33C8380
	private void RemoveVFXFromCache(ResourceID resID, GameObject go) { }

	// RVA: 0x33C8548 Offset: 0x33C8548 VA: 0x33C8548
	private void HandleVFXCacheError(Exception ex) { }

	// RVA: 0x33C8690 Offset: 0x33C8690 VA: 0x33C8690
	private GameObject CreateVFXGameObject(ResourceID resourceID) { }

	// RVA: 0x33C803C Offset: 0x33C803C VA: 0x33C803C
	private bool TryGetVFXFromCache(ResourceID resourceID, out GameObject vfxObject) { }

	// RVA: 0x33C8264 Offset: 0x33C8264 VA: 0x33C8264
	private GameObject CreateAndAddVFXToCache(ResourceID resourceID) { }

	// RVA: 0x33C8AA8 Offset: 0x33C8AA8 VA: 0x33C8AA8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x33C8B1C Offset: 0x33C8B1C VA: 0x33C8B1C
	private void <SetPrivilegeLabel>b__15_0(uint ticket, bool isSuccess, Object obj) { }

	// RVA: 0x33C8DF8 Offset: 0x33C8DF8 VA: 0x33C8DF8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33C8E00 Offset: 0x33C8E00 VA: 0x33C8E00
	public void <>iFixBaseProxy_OnUIDestory() { }
}
