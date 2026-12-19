// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class SightReskinScopeConfigManager // TypeDefIndex: 19154
{

	// Fields
	private static CSVAsyncDataMap<uint, WeaponScopeSkinData> s_configMap; // 0x0

	// Methods

	// RVA: 0x2A5FF04 Offset: 0x2A5FF04 VA: 0x2A5FF04
	public static void ClearCache() { }

	// RVA: 0x2A5FFC8 Offset: 0x2A5FFC8 VA: 0x2A5FFC8
	public static uint[] GetAvailableScopeIds(uint weaponSkinId) { }

	[IDTag(1)]
	// RVA: 0x2A60544 Offset: 0x2A60544 VA: 0x2A60544
	public static bool HasAnyScopeReskin(uint weaponSkinId) { }

	[IDTag(0)]
	// RVA: 0x2A605A0 Offset: 0x2A605A0 VA: 0x2A605A0
	private static bool HasAnyScopeReskin(WeaponScopeSkinData config) { }

	[IDTag(1)]
	// RVA: 0x2A607A8 Offset: 0x2A607A8 VA: 0x2A607A8
	public static bool HasUnlockedScopeReskin(uint curWeaponSkinId, uint prevWeaponSkinId) { }

	[IDTag(0)]
	// RVA: 0x2A60820 Offset: 0x2A60820 VA: 0x2A60820
	private static bool HasUnlockedScopeReskin(WeaponScopeSkinData curConfig, WeaponScopeSkinData prevConfig) { }

	// RVA: 0x2A608FC Offset: 0x2A608FC VA: 0x2A608FC
	private static bool IsNewlyUnlocked(ResourceID cur, ResourceID prev) { }

	// RVA: 0x2A609E8 Offset: 0x2A609E8 VA: 0x2A609E8
	public static ResourceID GetPreviewRes(uint weaponSkinId, uint scopeAttachmentId) { }

	// RVA: 0x2A60AD4 Offset: 0x2A60AD4 VA: 0x2A60AD4
	internal static ResourceID GetReskinRes(uint weaponSkinId, EKGCLNDJDMO attachData, bool forceThermal = false) { }

	[IDTag(0)]
	// RVA: 0x2A60D48 Offset: 0x2A60D48 VA: 0x2A60D48
	public static ResourceID GetOpeningVFXRes(uint weaponSkinId, uint scopeAttachmentId) { }

	[IDTag(1)]
	// RVA: 0x2A60EF0 Offset: 0x2A60EF0 VA: 0x2A60EF0
	internal static ResourceID GetOpeningVFXRes(uint weaponSkinId, EKGCLNDJDMO attachData, bool forceThermal = false) { }

	[IDTag(0)]
	// RVA: 0x2A6116C Offset: 0x2A6116C VA: 0x2A6116C
	public static ResourceID GetSightVFXRes(uint weaponSkinId, uint scopeAttachmentId) { }

	[IDTag(1)]
	// RVA: 0x2A61314 Offset: 0x2A61314 VA: 0x2A61314
	internal static ResourceID GetSightVFXRes(uint weaponSkinId, EKGCLNDJDMO attachData, bool forceThermal = false) { }

	// RVA: 0x2A6031C Offset: 0x2A6031C VA: 0x2A6031C
	public static WeaponScopeSkinData FindConfig(uint weaponSkinId) { }

	[IDTag(1)]
	// RVA: 0x2A60490 Offset: 0x2A60490 VA: 0x2A60490
	private static ResourceID GetReskinResourceForScope(WeaponScopeSkinData config, uint scopeAttachmentId) { }

	[IDTag(1)]
	// RVA: 0x2A60E34 Offset: 0x2A60E34 VA: 0x2A60E34
	private static ResourceID GetOpeningVFXResourceForScope(WeaponScopeSkinData config, uint scopeAttachmentId) { }

	[IDTag(1)]
	// RVA: 0x2A61258 Offset: 0x2A61258 VA: 0x2A61258
	private static ResourceID GetSightVFXResourceForScope(WeaponScopeSkinData config, uint scopeAttachmentId) { }

	[IDTag(0)]
	// RVA: 0x2A60BCC Offset: 0x2A60BCC VA: 0x2A60BCC
	private static ResourceID GetReskinResourceForScope(WeaponScopeSkinData config, EKGCLNDJDMO attachData, bool forceThermal = false) { }

	[IDTag(0)]
	// RVA: 0x2A60FE8 Offset: 0x2A60FE8 VA: 0x2A60FE8
	private static ResourceID GetOpeningVFXResourceForScope(WeaponScopeSkinData config, EKGCLNDJDMO attachData, bool forceThermal = false) { }

	[IDTag(0)]
	// RVA: 0x2A6140C Offset: 0x2A6140C VA: 0x2A6140C
	private static ResourceID GetSightVFXResourceForScope(WeaponScopeSkinData config, EKGCLNDJDMO attachData, bool forceThermal = false) { }
}
