// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AnimAudioEvt : MonoBehaviour // TypeDefIndex: 13548
{

	// Fields
	private const string _DEFAULT = "_DEFAULT";
	public EAnimAudioBusType AudioBus; // 0x20
	[Header("If res NOT found, add SUFFIX to find again")]
	public AnimAudioEvt.ESuffixType AddSuffixWhenNotFound; // 0x24
	public bool playAsync; // 0x28
	private AudioPlaybackParams_Unity m_playbackParams; // 0x30
	private uint m_OwnedPlayingID; // 0x38
	private static int s_DrawShopAudioScopeCount; // 0x0
	private bool m_StopOwnedAudioOnly; // 0x3C

	// Methods

	// RVA: 0x60575C8 Offset: 0x60575C8 VA: 0x60575C8 Slot: 4
	protected virtual void OnEnable() { }

	// RVA: 0x605776C Offset: 0x605776C VA: 0x605776C
	internal static void EnterDrawShopAudioScope() { }

	// RVA: 0x60577F4 Offset: 0x60577F4 VA: 0x60577F4
	internal static void ExitDrawShopAudioScope() { }

	// RVA: 0x6057674 Offset: 0x6057674 VA: 0x6057674
	private void TryMarkDrawShopAudioScope() { }

	// RVA: 0x6057880 Offset: 0x6057880 VA: 0x6057880
	private void OnTransformParentChanged() { }

	// RVA: 0x60578D8 Offset: 0x60578D8 VA: 0x60578D8
	private void OnDisable() { }

	// RVA: 0x6057A00 Offset: 0x6057A00 VA: 0x6057A00
	public void PlaySound3D(AnimationEvent evt) { }

	// RVA: 0x6057CE8 Offset: 0x6057CE8 VA: 0x6057CE8
	private ResourceID GetResourceIDWithCurrentSuffix(string soundIDStr) { }

	// RVA: 0x6057FAC Offset: 0x6057FAC VA: 0x6057FAC
	public void PlayAnimAudioBackGroundEvt(string soundIDStr) { }

	// RVA: 0x60580C8 Offset: 0x60580C8 VA: 0x60580C8
	public void PlayAnimAudioLoopBackGroundEvt(string soundIDStr) { }

	// RVA: 0x605822C Offset: 0x605822C VA: 0x605822C
	public void PlayAnimOneShotWithoutStopShotEvt(string soundIDStr) { }

	// RVA: 0x6058340 Offset: 0x6058340 VA: 0x6058340
	public void PlayAnimWwiseOneShotWithoutStopShotEvt(string eventName) { }

	// RVA: 0x605839C Offset: 0x605839C VA: 0x605839C
	public void PlayGachaFeatureAnimOneShotWithoutStopShotEvt() { }

	// RVA: 0x605860C Offset: 0x605860C VA: 0x605860C
	public void PlayAnimOneShotEvt(string soundIDStr) { }

	// RVA: 0x6057930 Offset: 0x6057930 VA: 0x6057930
	public void StopEvtShot() { }

	// RVA: 0x60587C8 Offset: 0x60587C8 VA: 0x60587C8
	public void PlayAnimOnlyOneShotEvt(string soundIDStr) { }

	// RVA: 0x60586F4 Offset: 0x60586F4 VA: 0x60586F4
	private void PlayOwnedAnimAudio(ResourceID soundID) { }

	// RVA: 0x60588B0 Offset: 0x60588B0 VA: 0x60588B0
	public void DispatchAnimEvent(string eventName) { }

	// RVA: 0x6058A68 Offset: 0x6058A68 VA: 0x6058A68
	public void DispatchCharacterVoiceEvt(string soundID) { }

	// RVA: 0x6058BD8 Offset: 0x6058BD8 VA: 0x6058BD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESuffixType // TypeDefIndex: 13547
{

	// Fields
	public int value__; // 0x0
	public const AnimAudioEvt.ESuffixType None = 0;
	public const AnimAudioEvt.ESuffixType ADD_DEFAULT = 1;
}
