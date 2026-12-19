// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
internal interface IUGCModuleAvatar : IUGCModule // TypeDefIndex: 38397
{

	// Methods

	//  Slot: 0
	public abstract void CreateAvatarController(EntityIndex index, string resID);

	//  Slot: 1
	public abstract void ChangeAvatarPart(EntityIndex index, string partName);

	//  Slot: 2
	public abstract void DisableAvatarPart(EntityIndex index, string partName);

	//  Slot: 3
	public abstract void EnableAvatarPart(EntityIndex index, string partName);

	//  Slot: 4
	public abstract bool IsAvatarableEntity(EntityIndex index);

	//  Slot: 5
	public abstract bool SetAppearanceMaterial(EntityIndex index, string group, string part, int slotOneBase, string materialResUUID);

	//  Slot: 6
	public abstract bool ResetAppearanceMaterial(EntityIndex index, string group, string part, int slotOneBase);

	//  Slot: 7
	public abstract bool ResetAppearanceMaterialGroup(EntityIndex index, string group);

	//  Slot: 8
	public abstract bool TryGetAppearanceMaterial(EntityIndex index, string group, string part, int slotOneBase, out string materialResUUID);
}
