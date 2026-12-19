// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IClothTriggerEffectPreviewContext // TypeDefIndex: 24101
{

	// Properties
	public abstract FrontEndPreviewComponent FrontEndPreviewComponent { get; }
	public abstract uint ClothOrBundleId { get; set; }
	public abstract uint ClothesSetID { get; }
	public abstract bool IsFemaleAvatar { get; set; }

	// Methods

	//  Slot: 0
	public abstract FrontEndPreviewComponent get_FrontEndPreviewComponent();

	//  Slot: 1
	public abstract uint get_ClothOrBundleId();

	//  Slot: 2
	public abstract void set_ClothOrBundleId(uint value);

	//  Slot: 3
	public abstract uint get_ClothesSetID();

	//  Slot: 4
	public abstract bool get_IsFemaleAvatar();

	//  Slot: 5
	public abstract void set_IsFemaleAvatar(bool value);

	//  Slot: 6
	public abstract void SwtichEffectAvatarPreview(bool isAvatarPreview);

	//  Slot: 7
	public abstract void RefreshPreview(uint clothID, int clothEffectTriggerID, bool refreshNow, EPrivilegePreviewType privilegePreviewType);
}
