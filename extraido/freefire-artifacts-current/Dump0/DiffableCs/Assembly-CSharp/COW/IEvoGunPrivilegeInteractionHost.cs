// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IEvoGunPrivilegeInteractionHost // TypeDefIndex: 25149
{

	// Methods

	//  Slot: 0
	public abstract void OnPrivilegeSelected(EvoGunPrivilegeSelection selection);

	//  Slot: 1
	public abstract void OnPrivilegeDetailControlSelected(EVOGunUIPrivilegeType type, int index);

	//  Slot: 2
	public abstract void PreviewPrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature, bool isSpecialToggle);

	//  Slot: 3
	public abstract void SetSightReskinScope(uint scopeId);

	//  Slot: 4
	public abstract void OpenCustomizePrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature);
}
