// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class EmotionManager // TypeDefIndex: 12881
{

	// Fields
	private Animator m_Animator; // 0x10
	[CompilerGenerated]
	private Action<AnimationClip> OnOverrideClip; // 0x18

	// Methods

	[CompilerGenerated]
	// RVA: 0x5990C48 Offset: 0x5990C48 VA: 0x5990C48
	public void add_OnOverrideClip(Action<AnimationClip> value) { }

	[CompilerGenerated]
	// RVA: 0x5990CFC Offset: 0x5990CFC VA: 0x5990CFC
	public void remove_OnOverrideClip(Action<AnimationClip> value) { }

	// RVA: 0x5990DB0 Offset: 0x5990DB0 VA: 0x5990DB0
	public void .ctor(Animator animator) { }

	// RVA: 0x5990DE4 Offset: 0x5990DE4 VA: 0x5990DE4
	public float PlayEmotionAnimation(uint emotionID, bool isFemale, EDuoEmoteStage duoEmoteStage = 0, bool isPreview = false) { }

	// RVA: 0x5991470 Offset: 0x5991470 VA: 0x5991470
	public void PlayFreezeEmotionAnimation(uint emotionID, bool isFemale, EDuoEmoteStage duoEmoteStage, bool isPreview = false) { }

	// RVA: 0x599166C Offset: 0x599166C VA: 0x599166C
	public float PlaySuperEmotionAnimation(uint superEmoteId, bool isFemale) { }

	// RVA: 0x599187C Offset: 0x599187C VA: 0x599187C
	public float PlayFinishMoveAnimation(uint finishMoveId, bool isFemale) { }

	// RVA: 0x5991A8C Offset: 0x5991A8C VA: 0x5991A8C
	public void PlayGroupFreezeAnim(ResourceID groupAnimID, ResourceID groupFreezeAnimId) { }

	// RVA: 0x5991C60 Offset: 0x5991C60 VA: 0x5991C60
	public void PlayAnimClip(ResourceID animResId) { }

	// RVA: 0x5991DCC Offset: 0x5991DCC VA: 0x5991DCC
	public void StopEmotionAnimation() { }

	// RVA: 0x59911B4 Offset: 0x59911B4 VA: 0x59911B4
	public void SetOverrideAnim(AnimationClip clip, string clipName) { }

	// RVA: 0x5991EDC Offset: 0x5991EDC VA: 0x5991EDC
	private AnimationClip GetAnimClip(RuntimeAnimatorController controller, bool baseClip, string clipName) { }

	// RVA: 0x599101C Offset: 0x599101C VA: 0x599101C
	private static AnimationClip LoadAnimClip(ResourceID id) { }
}
