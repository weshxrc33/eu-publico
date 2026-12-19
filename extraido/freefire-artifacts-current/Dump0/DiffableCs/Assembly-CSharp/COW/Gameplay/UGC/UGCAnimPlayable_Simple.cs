// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[DefaultMember("Item")]
public class UGCAnimPlayable_Simple // TypeDefIndex: 32890
{

	// Fields
	[CompilerGenerated]
	private Animator <Anim>k__BackingField; // 0x10
	private AnimationPlayableOutput m_animatorControllerOutput; // 0x18
	private AnimationPlayableOutput m_selfOutput; // 0x28
	private Playable m_animatorControllerPlayable; // 0x38
	private bool m_autoFadeToAnimatorControllerPlayable; // 0x48
	public Playable m_ActualPlayable; // 0x50
	private AnimationLayerMixerPlayable m_layerMixer; // 0x60
	private AnimationMixerPlayable m_mixMainAndAnimatorController; // 0x70
	private List<UGCAnimPlayable_Simple.LayerInfo> m_layers; // 0x80
	private int m_curConnectStatus; // 0x88
	private Playable m_animatorControllerParent; // 0x90
	private int m_animatorControllerIndexInParent; // 0xA0
	private bool m_isForceSetAnimatorControllerWeight; // 0xA4
	private float m_forceSetAnimatorControllerWeight; // 0xA8
	private bool m_isAllDone; // 0xAC
	public float RemainTime; // 0xB0
	public UGCAnimPlayable_Simple.OnPrepareFrame onPrepareFrame; // 0xB8
	private bool m_isFadingAnimatorController; // 0xC0
	public float m_animatorControllerWeight; // 0xC4
	public float m_animatorControllerTargetWeight; // 0xC8
	private float m_animatorControllerFadeSpeed; // 0xCC

	// Properties
	public Animator Anim { get; set; }
	public PlayableGraph m_graph { get; }
	public List<UGCAnimPlayable_Simple.LayerInfo> Layers { get; }
	public UGCAnimPlayable_IClipPlayer MainClipPlayer { get; }
	public Playable RootPlayable { get; }
	public bool isPlaying { get; }
	public UGCAnimPlayable_State Item { get; }
	public bool IsAllDone { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x578B1D4 Offset: 0x578B1D4 VA: 0x578B1D4
	public Animator get_Anim() { }

	[CompilerGenerated]
	// RVA: 0x578B1DC Offset: 0x578B1DC VA: 0x578B1DC
	public void set_Anim(Animator value) { }

	// RVA: 0x578B1E4 Offset: 0x578B1E4 VA: 0x578B1E4
	public PlayableGraph get_m_graph() { }

	// RVA: 0x578B268 Offset: 0x578B268 VA: 0x578B268
	public List<UGCAnimPlayable_Simple.LayerInfo> get_Layers() { }

	// RVA: 0x578B2C8 Offset: 0x578B2C8 VA: 0x578B2C8
	private void disconnectByConnectStatus() { }

	// RVA: 0x578B66C Offset: 0x578B66C VA: 0x578B66C
	private void refreshMixerOrLayerConnect() { }

	// RVA: 0x578C76C Offset: 0x578C76C VA: 0x578C76C
	public void Clear(int stateMask = 0) { }

	// RVA: 0x578C9B4 Offset: 0x578C9B4 VA: 0x578C9B4
	public void EnableMultiLayer(bool refreshMixer = true) { }

	// RVA: 0x578CB88 Offset: 0x578CB88 VA: 0x578CB88
	private UGCAnimPlayable_Simple.LayerInfo getLayerByClipPlayer(UGCAnimPlayable_SingleClipPlayer clipPlayer) { }

	// RVA: 0x578CC68 Offset: 0x578CC68 VA: 0x578CC68
	public UGCAnimPlayable_SingleClipPlayer AddSingleClipPlayer(bool isAddition, bool autoMultiLayer) { }

	[IDTag(1)]
	// RVA: 0x578D074 Offset: 0x578D074 VA: 0x578D074
	public AvatarMask SetClipPlayerMask(UGCAnimPlayable_SingleClipPlayer clipPlayer, List<Transform> transformPathList) { }

	[IDTag(0)]
	// RVA: 0x578D278 Offset: 0x578D278 VA: 0x578D278
	public void SetClipPlayerMask(UGCAnimPlayable_SingleClipPlayer clipPlayer, AvatarMask avatarMask) { }

	// RVA: 0x578D390 Offset: 0x578D390 VA: 0x578D390
	public void ForceSetAnimatorControllerWeight(bool isEnable, float w) { }

	// RVA: 0x578C58C Offset: 0x578C58C VA: 0x578C58C
	public void SetExistAnimatorControllerWeight(float w) { }

	// RVA: 0x5784344 Offset: 0x5784344 VA: 0x5784344
	public void AttachUnityPlayableWrap(UGCAnimPlayableUnityWrap unityWrap, bool isInit, bool restoreGraph = true) { }

	// RVA: 0x57827DC Offset: 0x57827DC VA: 0x57827DC
	public UGCAnimPlayable_IClipPlayer get_MainClipPlayer() { }

	// RVA: 0x578D494 Offset: 0x578D494 VA: 0x578D494
	public Playable get_RootPlayable() { }

	// RVA: 0x578D4F8 Offset: 0x578D4F8 VA: 0x578D4F8
	public void AddClip(string name, AnimationClip clip) { }

	// RVA: 0x578D684 Offset: 0x578D684 VA: 0x578D684
	public UGCAnimPlayable_State getStateByName(string stateName) { }

	// RVA: 0x578D794 Offset: 0x578D794 VA: 0x578D794
	public UGCAnimPlayable_State Play(string stateName) { }

	// RVA: 0x577DFA0 Offset: 0x577DFA0 VA: 0x577DFA0
	public UGCAnimPlayable_State CrossFade(string stateName, float fadeTime = 0.2) { }

	// RVA: 0x577E3D0 Offset: 0x577E3D0 VA: 0x577E3D0
	public UGCAnimPlayable_State PlayQueued(string stateName) { }

	// RVA: 0x577E788 Offset: 0x577E788 VA: 0x577E788
	public UGCAnimPlayable_State CrossFadeQueued(string stateName, float fadeTime = 0.2) { }

	// RVA: 0x577EF88 Offset: 0x577EF88 VA: 0x577EF88
	public bool get_isPlaying() { }

	// RVA: 0x577EE0C Offset: 0x577EE0C VA: 0x577EE0C
	public bool IsPlaying(string stateName) { }

	// RVA: 0x578D900 Offset: 0x578D900 VA: 0x578D900
	public UGCAnimPlayable_State get_Item(string name) { }

	// RVA: 0x578D8A8 Offset: 0x578D8A8 VA: 0x578D8A8
	public bool get_IsAllDone() { }

	// RVA: 0x5783AE4 Offset: 0x5783AE4 VA: 0x5783AE4
	public void StopAll() { }

	// RVA: 0x57852E0 Offset: 0x57852E0 VA: 0x57852E0
	public void OnGraphStop(Playable playable) { }

	// RVA: 0x5785458 Offset: 0x5785458 VA: 0x5785458
	public void Update(double animationDeltaTime) { }

	// RVA: 0x578DAB4 Offset: 0x578DAB4 VA: 0x578DAB4
	private void updateAnimatorControllerFade(float deltaTime) { }

	// RVA: 0x578D96C Offset: 0x578D96C VA: 0x578D96C
	private void fadeAnimatorController(float targetWeight, float fadeTime) { }

	// RVA: 0x578DC1C Offset: 0x578DC1C VA: 0x578DC1C
	public void Pause() { }

	// RVA: 0x578DCD8 Offset: 0x578DCD8 VA: 0x578DCD8
	public void Resume() { }

	// RVA: 0x578DEA4 Offset: 0x578DEA4 VA: 0x578DEA4
	public void CaptureSnap(UGCAnimPlayableSnapPlayer snapPlayer) { }

	// RVA: 0x578E208 Offset: 0x578E208 VA: 0x578E208
	public void ApplySnap(UGCAnimPlayableSnapPlayer snapPlayer) { }

	// RVA: 0x57842A0 Offset: 0x57842A0 VA: 0x57842A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LayerInfo // TypeDefIndex: 32888
{

	// Fields
	public uint m_layerIndex; // 0x10
	public UGCAnimPlayable_IClipPlayer m_clipPlayer; // 0x18
	public bool m_isAddition; // 0x20
	public AvatarMask m_avatarMask; // 0x28

	// Methods

	// RVA: 0x578D06C Offset: 0x578D06C VA: 0x578D06C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnPrepareFrame : MulticastDelegate // TypeDefIndex: 32889
{

	// Methods

	// RVA: 0x5780244 Offset: 0x5780244 VA: 0x5780244
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x578E720 Offset: 0x578E720 VA: 0x578E720 Slot: 13
	public virtual void Invoke();

	// RVA: 0x578E734 Offset: 0x578E734 VA: 0x578E734 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x578E78C Offset: 0x578E78C VA: 0x578E78C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
