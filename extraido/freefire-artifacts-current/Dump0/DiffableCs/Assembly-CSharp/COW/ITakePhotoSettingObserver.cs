// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface ITakePhotoSettingObserver // TypeDefIndex: 23561
{

	// Methods

	//  Slot: 0
	public abstract void OnPlayerNameSettingBtn();

	//  Slot: 1
	public abstract void OnTeammateSettingBtn();

	//  Slot: 2
	public abstract void OnWeaponSettingBtn();

	//  Slot: 3
	public abstract void OnBackpakSettingBtn();

	//  Slot: 4
	public abstract void OnPetSettingBtn();

	//  Slot: 5
	public abstract void OnSparkPetSettingBtn();

	//  Slot: 6
	public abstract void HideSettingIsOpen();

	//  Slot: 7
	public abstract bool IsShowTeammate();

	//  Slot: 8
	public abstract bool IsShowPlayerName();

	//  Slot: 9
	public abstract bool IsShowBackpack();

	//  Slot: 10
	public abstract bool IsShowWeapon();

	//  Slot: 11
	public abstract bool IsShowPet();

	//  Slot: 12
	public abstract bool IsShowSparkPet();
}
