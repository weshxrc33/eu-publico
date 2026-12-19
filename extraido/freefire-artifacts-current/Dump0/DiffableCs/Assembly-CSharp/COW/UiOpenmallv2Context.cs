// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiOpenmallv2Context : IEventContext // TypeDefIndex: 12520
{

	// Fields
	public readonly uint MallType; // 0x10
	public readonly uint FirstTab; // 0x14
	public readonly uint SecondTab; // 0x18
	public readonly List<uint> ItemIDList; // 0x20
	public readonly List<FriendInfo> LobbySeletFriendList; // 0x28
	public readonly EGiftStore_BuddyType BuddyType; // 0x30
	public readonly uint WeaponPageFilterType; // 0x34
	public readonly uint WeaponPageFilterId; // 0x38
	public readonly uint WeaponClickId; // 0x3C
	public readonly EGiftSendSource Source; // 0x40
	public readonly UINavigationUtil.UINavigationFrom From; // 0x44

	// Methods

	// RVA: 0x540BE00 Offset: 0x540BE00 VA: 0x540BE00
	public void .ctor(uint mallType, uint firstTab, uint secondTab, List<uint> itemIDList, List<FriendInfo> lobbySeletFriendList, EGiftStore_BuddyType buddyType, uint weaponPageFilterType, uint weaponPageFilterId, uint weaponClickId, EGiftSendSource source, UINavigationUtil.UINavigationFrom from) { }
}
