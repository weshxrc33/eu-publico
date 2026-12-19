// Dll : Assembly-CSharp.dll
// Namespace: UMA
public interface IUmaAvatar : IUmaAvatarWithSlots, IUmaAvatarBase // TypeDefIndex: 1069
{

	// Methods

	//  Slot: 0
	public abstract void SetForceChangeRace();

	//  Slot: 1
	public abstract void ChangeRace(string racename, ChangeRaceOptions customChangeRaceOptions = 0);

	//  Slot: 2
	public abstract void SetColor(string Name, OverlayColorData colorData, bool UpdateTexture = true);

	//  Slot: 3
	public abstract void SetMaskColors(Color[] mask, Color[] additive, bool updateTexture = false);

	//  Slot: 4
	public abstract void ForceUpdateColor();

	//  Slot: 5
	public abstract void BuildCharacterImmediatly();

	//  Slot: 6
	public abstract void BuildCharacter();

	//  Slot: 7
	public abstract void BuildCharacter(bool highPriority);

	//  Slot: 8
	public abstract void ForceUpdate(bool DnaDirty, bool TextureDirty = false, bool MeshDirty = false);

	//  Slot: 9
	public abstract void InitAsyncLoading(bool pre);

	//  Slot: 10
	public abstract bool IsAsyncLoading();

	//  Slot: 11
	public abstract void SetUpdateWeaponFlag(bool flag);

	//  Slot: 12
	public abstract bool GetUpdateWeaponFlag();

	//  Slot: 13
	public abstract void SetCustomTextureDirty(bool dirty);

	//  Slot: 14
	public abstract bool IsSlotSuppressedByVisibleSlots(EWardrobeSlot slot);
}
