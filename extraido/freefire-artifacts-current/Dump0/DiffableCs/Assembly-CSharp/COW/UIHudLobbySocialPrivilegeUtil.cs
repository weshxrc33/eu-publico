// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class UIHudLobbySocialPrivilegeUtil // TypeDefIndex: 17432
{

	// Methods

	[IDTag(2)]
	// RVA: 0x22554E4 Offset: 0x22554E4 VA: 0x22554E4
	internal static bool TryGetLobbySocialPropType(LGDPEFPFOBK item, out LobbySocialPropType propType) { }

	// RVA: 0x2255730 Offset: 0x2255730 VA: 0x2255730
	internal static bool IsLobbySocialPrivilegeItem(LGDPEFPFOBK item) { }

	// RVA: 0x2255800 Offset: 0x2255800 VA: 0x2255800
	internal static void TryRecord9AnniversaryPrivilegeItemUse(LGDPEFPFOBK item) { }

	// RVA: 0x2255968 Offset: 0x2255968 VA: 0x2255968
	internal static void TryExitGrenadeAndFireworkPrivilegeReleaseStateAfterUse(LGDPEFPFOBK item) { }

	// RVA: 0x2255B00 Offset: 0x2255B00 VA: 0x2255B00
	internal static bool IsLobbySocialGrenadeOrFireworkPrivilegeItem(LGDPEFPFOBK item) { }

	// RVA: 0x2255C00 Offset: 0x2255C00 VA: 0x2255C00
	internal static bool IsLobbySocialDeformPrivilege(LobbySocialPropType slotType) { }

	// RVA: 0x22509EC Offset: 0x22509EC VA: 0x22509EC
	internal static bool ShouldHideLobbySocialPrivilegeCount(LobbySocialPropType slotType) { }

	[IDTag(1)]
	// RVA: 0x2255560 Offset: 0x2255560 VA: 0x2255560
	internal static bool TryGetLobbySocialPropType(CHJDJHMPOJG itemData, out LobbySocialPropType propType) { }

	[IDTag(0)]
	// RVA: 0x2255C60 Offset: 0x2255C60 VA: 0x2255C60
	internal static bool TryGetLobbySocialPropType(INLOKDLLJIC grenadeData, out LobbySocialPropType propType) { }

	// RVA: 0x2255DA8 Offset: 0x2255DA8 VA: 0x2255DA8
	public static bool TryGetLobbySocialFireHudSpriteName(LobbySocialPropType type, out string spriteName) { }

	// RVA: 0x224E5F4 Offset: 0x224E5F4 VA: 0x224E5F4
	public static string GetHudIconSpriteNameForSlot(LobbySocialPropType slot) { }
}
