// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Playables
[RequiredByNativeCode]
[Serializable]
public abstract class PlayableBehaviour : IPlayableBehaviour, ICloneable // TypeDefIndex: 42800
{

	// Methods

	// RVA: 0x8DC3208 Offset: 0x8DC3208 VA: 0x8DC3208
	public void .ctor() { }

	// RVA: 0x8DC3210 Offset: 0x8DC3210 VA: 0x8DC3210 Slot: 13
	public virtual void OnGraphStart(Playable playable) { }

	// RVA: 0x8DC3214 Offset: 0x8DC3214 VA: 0x8DC3214 Slot: 14
	public virtual void OnGraphStop(Playable playable) { }

	// RVA: 0x8DC3218 Offset: 0x8DC3218 VA: 0x8DC3218 Slot: 15
	public virtual void OnPlayableCreate(Playable playable) { }

	// RVA: 0x8DC321C Offset: 0x8DC321C VA: 0x8DC321C Slot: 16
	public virtual void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x8DC3220 Offset: 0x8DC3220 VA: 0x8DC3220 Slot: 17
	public virtual void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x8DC3224 Offset: 0x8DC3224 VA: 0x8DC3224 Slot: 18
	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x8DC3228 Offset: 0x8DC3228 VA: 0x8DC3228 Slot: 19
	public virtual void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x8DC322C Offset: 0x8DC322C VA: 0x8DC322C Slot: 20
	public virtual void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	// RVA: 0x8DC3230 Offset: 0x8DC3230 VA: 0x8DC3230 Slot: 21
	public virtual object Clone() { }
}
