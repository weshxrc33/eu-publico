// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiWeaponskinGridlistItemSelectContext : IEventContext // TypeDefIndex: 12266
{

	// Fields
	public readonly UIWeaponSkinLobbyMainController.GridListType FromGridList; // 0x10
	public readonly uint Id; // 0x14
	public readonly WeaponSkinBaseInfo SkinInfo; // 0x18
	public readonly bool HasSkinInfo; // 0x20
	public readonly bool NeedSelectNextTabItem; // 0x21
	public readonly bool HasNeedSelectNextTabItem; // 0x22

	// Methods

	// RVA: 0x534D75C Offset: 0x534D75C VA: 0x534D75C
	public void .ctor(UIWeaponSkinLobbyMainController.GridListType fromGridList, uint id) { }

	// RVA: 0x534D7AC Offset: 0x534D7AC VA: 0x534D7AC
	public void .ctor(UIWeaponSkinLobbyMainController.GridListType fromGridList, uint id, WeaponSkinBaseInfo skinInfo) { }

	// RVA: 0x534D804 Offset: 0x534D804 VA: 0x534D804
	public void .ctor(UIWeaponSkinLobbyMainController.GridListType fromGridList, uint id, WeaponSkinBaseInfo skinInfo, bool needSelectNextTabItem) { }
}
