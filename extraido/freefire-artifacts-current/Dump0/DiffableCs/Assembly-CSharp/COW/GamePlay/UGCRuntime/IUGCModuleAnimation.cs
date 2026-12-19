// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
internal interface IUGCModuleAnimation : IUGCModule // TypeDefIndex: 38395
{

	// Methods

	//  Slot: 0
	public abstract UGCLogicEntity CreateAnimationController(string attachEntityID, string animationControllerResUUID);

	//  Slot: 1
	public abstract void PlayAnimationController(List<FGKOEGNKFBE> msgParams);

	//  Slot: 2
	public abstract void SetAnimationBodyPartWeight(List<FGKOEGNKFBE> msgParams);

	//  Slot: 3
	public abstract void StopAnimationState(List<FGKOEGNKFBE> msgParams);

	//  Slot: 4
	public abstract void ControlAnimationBodyParts(List<FGKOEGNKFBE> msgParams);

	//  Slot: 5
	public abstract void SetAnimationClipSpeed(List<FGKOEGNKFBE> msgParams);

	//  Slot: 6
	public abstract void SetAnimationStateLoop(List<FGKOEGNKFBE> msgParams);
}
