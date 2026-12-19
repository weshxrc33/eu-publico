// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCPlayer // TypeDefIndex: 38403
{

	// Properties
	public abstract GameObject gameObject { get; }
	public abstract Transform BoneRootTransform { get; }

	// Methods

	//  Slot: 0
	public abstract GameObject get_gameObject();

	//  Slot: 1
	public abstract Transform get_BoneRootTransform();

	//  Slot: 2
	public abstract ulong GetShowUserID();

	//  Slot: 3
	public abstract void PlayUGCEmoteClip(string emoteClipUUID, bool isLooping, bool overrideGamePlayControl);

	//  Slot: 4
	public abstract void StopUGCEmoteClip();

	//  Slot: 5
	public abstract void PauseUGCEmoteClip();

	//  Slot: 6
	public abstract void ResumeUGCEmoteClip();

	//  Slot: 7
	public abstract void ResetUGCEmoteClip();
}
