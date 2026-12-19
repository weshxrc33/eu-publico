// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudKilledController : UIHUDFeedbackItemBaseController // TypeDefIndex: 21585
{

	// Fields
	private const string REINFORCE_TOKEN_FORMAT = "+{0}";
	private UIHudKilledView m_View; // 0xC0
	private UGCResourceUIAtlas m_CustomKillIconAtlas; // 0xC8
	private int m_CustomKillIconRequestVersion; // 0xD0
	private int m_CustomKillIconWidth; // 0xD4
	private int m_CustomKillIconHeight; // 0xD8
	private EntityVisualEffectManager m_EffectManager; // 0xE0
	private uint m_CurrentVFXUniqueID; // 0xE8
	private Dictionary<GameObject, uint> m_VFXGOToUniqueID; // 0xF0
	private GameObject m_UIFXGo; // 0xF8
	private uint m_HeadShotKnockDownVFXUniqueID; // 0x100
	private ResourceID m_CurrentShowResID; // 0x104
	private Animation m_CurrentUIFXAnimation; // 0x108
	private string[] m_VFXKnockDownAnimationClips; // 0x110
	private LRUCacheResource m_vfxCache; // 0x118
	private const int VFX_CACHE_CAPACITY = 20;
	private UIHudKilledBigHeadNode m_BigheadNode; // 0x120
	private const string NORMAL_KNOCKDOWN_ICON = "icon_KnockDown_1";
	private const string INDIA_KNOCKDOWN_ICON = "icon_KnockDown_1_India";
	private const string ASSIST_KNOCKDOWN_ICON = "icon_KnockDownAssist";
	private int m_CacheVFXAnimationIndex; // 0x128
	private bool m_isHeadShot; // 0x12C
	private int m_BigHeadKillScore; // 0x130

	// Methods

	// RVA: 0x36971D0 Offset: 0x36971D0 VA: 0x36971D0
	public EntityVisualEffectManager GetEffectManager() { }

	// RVA: 0x3697260 Offset: 0x3697260 VA: 0x3697260
	public static ResourceID GetResourceID() { }

	// RVA: 0x369730C Offset: 0x369730C VA: 0x369730C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3697734 Offset: 0x3697734 VA: 0x3697734 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3697830 Offset: 0x3697830 VA: 0x3697830
	private void HideAllNode() { }

	// RVA: 0x3697CFC Offset: 0x3697CFC VA: 0x3697CFC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36980A0 Offset: 0x36980A0 VA: 0x36980A0 Slot: 57
	public override void HideIcon() { }

	// RVA: 0x3697B34 Offset: 0x3697B34 VA: 0x3697B34
	private void ClearCustomKillIcon() { }

	// RVA: 0x3698114 Offset: 0x3698114 VA: 0x3698114
	private void ShowCustomKillIcon(string icon) { }

	// RVA: 0x36982C0 Offset: 0x36982C0 VA: 0x36982C0
	private void OnCustomKillIconLoaded(int requestVersion, UGCResourceUIAtlas atlas, string spriteName) { }

	// RVA: 0x3698500 Offset: 0x3698500 VA: 0x3698500
	private void ShowSimpleKillTypeIcon(bool showHeadShotKnockDownEffect) { }

	// RVA: 0x3698630 Offset: 0x3698630 VA: 0x3698630
	private void PlayHeadShotKnockDownAnimation() { }

	// RVA: 0x36974D4 Offset: 0x36974D4 VA: 0x36974D4
	private void HideHeadShotKnockDownAnimation() { }

	[IDTag(1)]
	// RVA: 0x369874C Offset: 0x369874C VA: 0x369874C
	private void PlayHeadShotKnockDownVFX() { }

	[IDTag(0)]
	// RVA: 0x3698848 Offset: 0x3698848 VA: 0x3698848
	private void PlayHeadShotKnockDownVFX(Transform parent) { }

	// RVA: 0x3697C48 Offset: 0x3697C48 VA: 0x3697C48
	private void HideHeadShotKnockDownVFX() { }

	// RVA: 0x3698AAC Offset: 0x3698AAC VA: 0x3698AAC
	private void ReleaseHeadShotKnockDownVFX() { }

	// RVA: 0x3698B30 Offset: 0x3698B30 VA: 0x3698B30
	private void TargetPlayerMetropolisKillIcon(int weaponID, uint scannerMarkAddCoin = 0) { }

	// RVA: 0x3698E8C Offset: 0x3698E8C VA: 0x3698E8C
	private void TargetPlayerKilledIcon(bool isHeadShot, HMGPJFPFGNN victimPlayerID, int killStack = -1, uint scannerMarkAddCoin = 0, uint weaponSkinID = 0) { }

	// RVA: 0x369A014 Offset: 0x369A014 VA: 0x369A014
	private void RefreshScannerMarkKillInfo(uint scannerMarkAddCoin) { }

	// RVA: 0x3699298 Offset: 0x3699298 VA: 0x3699298
	private ResourceID GetDefaultKillIconRes(bool isHeadShot, HMGPJFPFGNN victimPlayerID, int killStack) { }

	// RVA: 0x3699430 Offset: 0x3699430 VA: 0x3699430
	private void BigHeadKilledIcon(bool isHeadShot, ResourceID killIconRes, bool bPriviliegeKillStyle, HMGPJFPFGNN victimPlayerID) { }

	// RVA: 0x369A334 Offset: 0x369A334 VA: 0x369A334
	private int GetBigHeadKillScore(bool isHeadShot, HMGPJFPFGNN victimPlayerID) { }

	// RVA: 0x369A64C Offset: 0x369A64C VA: 0x369A64C
	private void OnBigHeadKillNodeInstanced(uint uniqueID, ResourceID vfxResID, GameObject instance) { }

	// RVA: 0x3699AA8 Offset: 0x3699AA8 VA: 0x3699AA8
	private void KilledIcon(bool isHeadShot, ResourceID killIconRes, bool bPriviliegeKillStyle) { }

	// RVA: 0x3699ED4 Offset: 0x3699ED4 VA: 0x3699ED4
	private void KilledIconInSimple(ResourceID killIconRes) { }

	// RVA: 0x369A8F4 Offset: 0x369A8F4 VA: 0x369A8F4
	private void TargetPlayerKnockdownIcon(uint gainCoins, int knockdownCount, uint weaponSkinID, bool isHeadShot) { }

	// RVA: 0x369AE9C Offset: 0x369AE9C VA: 0x369AE9C
	private ResourceID GetDefaultKnockDownIconRes() { }

	// RVA: 0x369B008 Offset: 0x369B008 VA: 0x369B008
	private void PlayPrivilegeKnockDownVFX(int inKnockDownCount) { }

	// RVA: 0x369B2CC Offset: 0x369B2CC VA: 0x369B2CC
	private void TargetPlayerAssistKnockdownIcon(uint weaponSkinID) { }

	// RVA: 0x369B708 Offset: 0x369B708 VA: 0x369B708
	private static string GetNormalKillSpriteName(BloodType bloodType) { }

	// RVA: 0x369B8E4 Offset: 0x369B8E4 VA: 0x369B8E4
	private static string GetHeadshotKillSpriteName(BloodType bloodType) { }

	// RVA: 0x369BAC0 Offset: 0x369BAC0 VA: 0x369BAC0
	private static string GetBattleLevelKillSpriteName(BloodType bloodType) { }

	// RVA: 0x369A1B0 Offset: 0x369A1B0 VA: 0x369A1B0
	private static string GetKillSpriteName(BloodType bloodType, bool isHeadShot, HMGPJFPFGNN victimPlayerID, int killStack) { }

	// RVA: 0x3699230 Offset: 0x3699230 VA: 0x3699230
	private static EPrivilegeKillIconType GetPrivilegeKillType(bool isHeadShot) { }

	// RVA: 0x369BC9C Offset: 0x369BC9C VA: 0x369BC9C
	private void PlayKillAudio(int killStack, uint scannerMarkAddCoin, HMGPJFPFGNN victimPlayerID) { }

	// RVA: 0x369BE24 Offset: 0x369BE24 VA: 0x369BE24
	private void PlaySoundKillAudio() { }

	// RVA: 0x369BEE4 Offset: 0x369BEE4 VA: 0x369BEE4 Slot: 56
	public override void ShowIcon(NotificationData data) { }

	// RVA: 0x369C7FC Offset: 0x369C7FC VA: 0x369C7FC
	private void RefreshLeftReviveCount(HMGPJFPFGNN beKilledId) { }

	// RVA: 0x369C6E4 Offset: 0x369C6E4 VA: 0x369C6E4
	private void HandleLoadoutReinforceToken(uint reinforceToken) { }

	// RVA: 0x369C280 Offset: 0x369C280 VA: 0x369C280
	private void ProcessPrivilegeVFXAdd(NotifyShowDataKill KillData) { }

	// RVA: 0x369C9E4 Offset: 0x369C9E4 VA: 0x369C9E4
	private void ProcessSpecialVFXInKillHud(WeaponSkinData skinData) { }

	// RVA: 0x369D35C Offset: 0x369D35C VA: 0x369D35C
	private GameObject GetOrCreateVFX(ResourceID vfxResID) { }

	// RVA: 0x369D110 Offset: 0x369D110 VA: 0x369D110
	private void SetupVFX(GameObject vfxObject, ResourceID vfxResID) { }

	// RVA: 0x3697A54 Offset: 0x3697A54 VA: 0x3697A54
	private void HideCurrentVFX() { }

	// RVA: 0x36975D8 Offset: 0x36975D8 VA: 0x36975D8
	private void InitializeVFXCache() { }

	// RVA: 0x369801C Offset: 0x369801C VA: 0x369801C
	private void CleanupVFXCache() { }

	// RVA: 0x369D52C Offset: 0x369D52C VA: 0x369D52C
	private void RemoveVFXFromCache(ResourceID resID, GameObject go) { }

	// RVA: 0x369D8A8 Offset: 0x369D8A8 VA: 0x369D8A8
	private void HandleVFXCacheError(Exception ex) { }

	// RVA: 0x369D9F8 Offset: 0x369D9F8 VA: 0x369D9F8
	private GameObject CreateVFXGameObject(ResourceID resourceID) { }

	// RVA: 0x369CEE0 Offset: 0x369CEE0 VA: 0x369CEE0
	private bool TryGetVFXFromCache(ResourceID resourceID, out GameObject vfxObject) { }

	// RVA: 0x369D408 Offset: 0x369D408 VA: 0x369D408
	private GameObject CreateAndAddVFXToCache(ResourceID resourceID) { }

	// RVA: 0x369DE18 Offset: 0x369DE18 VA: 0x369DE18
	public void .ctor() { }

	// RVA: 0x369DEE8 Offset: 0x369DEE8 VA: 0x369DEE8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x369DEF0 Offset: 0x369DEF0 VA: 0x369DEF0
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x369DEF8 Offset: 0x369DEF8 VA: 0x369DEF8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x369DF00 Offset: 0x369DF00 VA: 0x369DF00
	public void <>iFixBaseProxy_HideIcon() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 21583
{

	// Fields
	public UIHudKilledController <>4__this; // 0x10
	public int requestVersion; // 0x18

	// Methods

	// RVA: 0x369DF08 Offset: 0x369DF08 VA: 0x369DF08
	public void .ctor() { }

	// RVA: 0x369DF10 Offset: 0x369DF10 VA: 0x369DF10
	internal void <ShowCustomKillIcon>b__0(UGCResourceUIAtlas atlas, string spriteName) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 21584
{

	// Fields
	public UIHudKilledController <>4__this; // 0x10
	public ResourceID knockDownUIFXRes; // 0x18

	// Methods

	// RVA: 0x369DF3C Offset: 0x369DF3C VA: 0x369DF3C
	public void .ctor() { }

	// RVA: 0x369DF44 Offset: 0x369DF44 VA: 0x369DF44
	internal void <ProcessSpecialVFXInKillHud>b__0(uint id, ResourceID resID, GameObject go) { }
}
