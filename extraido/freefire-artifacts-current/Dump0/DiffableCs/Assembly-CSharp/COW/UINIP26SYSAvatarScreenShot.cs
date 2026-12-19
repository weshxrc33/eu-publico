// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINIP26SYSAvatarScreenShot // TypeDefIndex: 15173
{

	// Fields
	private UINIP26SYSAvatarScreenShotManager m_Manager; // 0x10
	private int m_Width; // 0x18
	private int m_Height; // 0x1C
	private int m_Layer; // 0x20
	private int m_CaptureLayerMask; // 0x24
	private bool isDestroy; // 0x28
	[CompilerGenerated]
	private bool <isPlaying>k__BackingField; // 0x29
	private Camera m_Camera; // 0x30
	private Camera m_Camera2; // 0x38
	private GameObject m_AvatarsRoot; // 0x40
	private GameObject m_AvatarsFemaleLight; // 0x48
	private GameObject m_AvatarsMaleLight; // 0x50
	private UIMaleAvatar m_Avatar; // 0x58
	private Transform m_AvatarParent; // 0x60
	private UINIP26SYSAvatarData m_AvaterData; // 0x68
	private Action<Texture2D> m_Callback; // 0x70
	private Texture2D m_ScreenShotTexture; // 0x78
	private RenderTexture m_BlackRenderTexture; // 0x80
	private RenderTexture m_WhiteRenderTexture; // 0x88
	private readonly bool m_UseTemporaryRenderTextures; // 0x90
	private AnimRef m_AnimRef; // 0x98
	private bool m_ShotDone; // 0xA0
	private bool m_ShotDone2; // 0xA1
	private bool m_BlitDone; // 0xA2
	private Material mBlitMaterial; // 0xA8
	private Material m_MaskAMaterial; // 0xB0
	private bool m_Initialized; // 0xB8
	private bool m_HasCameraShotLock; // 0xB9
	private readonly List<PostEffectManagerBase> m_DisabledPostEffects; // 0xC0

	// Properties
	public bool isPlaying { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x18994B4 Offset: 0x18994B4 VA: 0x18994B4
	public bool get_isPlaying() { }

	[CompilerGenerated]
	// RVA: 0x18994BC Offset: 0x18994BC VA: 0x18994BC
	private void set_isPlaying(bool value) { }

	// RVA: 0x189852C Offset: 0x189852C VA: 0x189852C
	public void .ctor(int width, int height, int layer, int captureLayerMask, UINIP26SYSAvatarScreenShotManager manager) { }

	// RVA: 0x1898640 Offset: 0x1898640 VA: 0x1898640
	public bool Init() { }

	// RVA: 0x18994C4 Offset: 0x18994C4 VA: 0x18994C4
	public void DestroyAvatar() { }

	// RVA: 0x189810C Offset: 0x189810C VA: 0x189810C
	public void Destroy() { }

	// RVA: 0x1899A48 Offset: 0x1899A48 VA: 0x1899A48
	private void RestorePostEffects() { }

	// RVA: 0x18996C4 Offset: 0x18996C4 VA: 0x18996C4
	private void SetAvatarLightLayer(GameObject lightGo) { }

	// RVA: 0x189966C Offset: 0x189966C VA: 0x189966C
	private int GetCaptureLayerMask() { }

	[IteratorStateMachine]
	// RVA: 0x1899364 Offset: 0x1899364 VA: 0x1899364
	public IEnumerator ScreenShot(UINIP26SYSAvatarData avatar, Action<Texture2D> callback, float time) { }

	// RVA: 0x1899C70 Offset: 0x1899C70 VA: 0x1899C70
	private void CompleteScreenShot(Texture2D texture) { }

	// RVA: 0x1899BC8 Offset: 0x1899BC8 VA: 0x1899BC8
	private void ReleaseCameraShotLock() { }

	[IteratorStateMachine]
	// RVA: 0x1899ED0 Offset: 0x1899ED0 VA: 0x1899ED0
	private IEnumerator CreateAvatar(UINIP26SYSAvatarData data) { }

	// RVA: 0x1899FA0 Offset: 0x1899FA0 VA: 0x1899FA0
	private bool TryCreateAvatar(UINIP26SYSAvatarData data) { }

	[IteratorStateMachine]
	// RVA: 0x189A670 Offset: 0x189A670 VA: 0x189A670
	private IEnumerator CameraShot(UINIP26SYSAvatarData data, int poseIndex, float time) { }

	// RVA: 0x189A764 Offset: 0x189A764 VA: 0x189A764
	private void PreparePostEffectsForCapture() { }

	// RVA: 0x18997E0 Offset: 0x18997E0 VA: 0x18997E0
	private void CleanupPendingCameraShot(Camera camera) { }

	// RVA: 0x189A9E4 Offset: 0x189A9E4 VA: 0x189A9E4
	private void OnBlitTexture() { }

	// RVA: 0x189B888 Offset: 0x189B888 VA: 0x189B888
	private void OnPortraitReadback(AsyncGPUReadbackRequest request, RenderTexture output) { }

	// RVA: 0x189B534 Offset: 0x189B534 VA: 0x189B534
	private void ReadPortraitSynchronously(RenderTexture output) { }

	// RVA: 0x189B218 Offset: 0x189B218 VA: 0x189B218
	private RenderTexture CreateCaptureRenderTexture(int depth) { }

	// RVA: 0x18999AC Offset: 0x18999AC VA: 0x18999AC
	private void ReleaseCaptureTextures() { }

	// RVA: 0x189B300 Offset: 0x189B300 VA: 0x189B300
	private void ReleaseCaptureRenderTexture(RenderTexture texture) { }

	// RVA: 0x189A4F8 Offset: 0x189A4F8 VA: 0x189A4F8
	private void SetAvatarParent(UIMaleAvatar avatar) { }

	// RVA: 0x189BCE0 Offset: 0x189BCE0 VA: 0x189BCE0
	private Transform GetAvatarParent() { }

	// RVA: 0x189BD38 Offset: 0x189BD38 VA: 0x189BD38
	private bool TrySampleAvatarPose(bool isFemale, int poseIndex, float time, out Animator avatarAnimator, out bool avatarAnimatorWasEnabled) { }

	// RVA: 0x189BF8C Offset: 0x189BF8C VA: 0x189BF8C
	private AnimationClip GetAvatarPoseClip(bool isFemale, int index) { }

	// RVA: 0x189C0B4 Offset: 0x189C0B4 VA: 0x189C0B4
	private void OnCameraRenderedScreenshot(UINIP26SYSAvatarScreenShot.ScreenshotRenderHandler handler) { }

	// RVA: 0x189C1C8 Offset: 0x189C1C8 VA: 0x189C1C8
	private void OnCameraRenderedScreenshot2(UINIP26SYSAvatarScreenShot.ScreenshotRenderHandler handler) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ScreenshotRenderHandler : MonoBehaviour // TypeDefIndex: 15168
{

	// Fields
	public UINIP26SYSAvatarScreenShot.ScreenshotRenderHandler.RenderedCallback OnRendered; // 0x20
	public bool AllowHDR; // 0x28

	// Methods

	// RVA: 0x189C2DC Offset: 0x189C2DC VA: 0x189C2DC
	private void OnPreCull() { }

	// RVA: 0x189C468 Offset: 0x189C468 VA: 0x189C468
	private void OnPostRender() { }

	// RVA: 0x189C524 Offset: 0x189C524 VA: 0x189C524
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class RenderedCallback : MulticastDelegate // TypeDefIndex: 15167
{

	// Methods

	// RVA: 0x189C7A4 Offset: 0x189C7A4 VA: 0x189C7A4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x189C8C8 Offset: 0x189C8C8 VA: 0x189C8C8 Slot: 13
	public virtual void Invoke(UINIP26SYSAvatarScreenShot.ScreenshotRenderHandler handler);

	// RVA: 0x189C8DC Offset: 0x189C8DC VA: 0x189C8DC Slot: 14
	public virtual IAsyncResult BeginInvoke(UINIP26SYSAvatarScreenShot.ScreenshotRenderHandler handler, AsyncCallback callback, object object);

	// RVA: 0x189C92C Offset: 0x189C92C VA: 0x189C92C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_0 // TypeDefIndex: 15169
{

	// Fields
	public UINIP26SYSAvatarScreenShot <>4__this; // 0x10
	public RenderTexture output; // 0x18

	// Methods

	// RVA: 0x189C938 Offset: 0x189C938 VA: 0x189C938
	public void .ctor() { }

	// RVA: 0x189C940 Offset: 0x189C940 VA: 0x189C940
	internal void <OnBlitTexture>b__0(AsyncGPUReadbackRequest request) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CameraShot>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15170
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINIP26SYSAvatarScreenShot <>4__this; // 0x20
	public UINIP26SYSAvatarData data; // 0x28
	public int poseIndex; // 0x30
	public float time; // 0x34
	private float <waitStartTime>5__2; // 0x38
	private Animator <avatarAnimator>5__3; // 0x40
	private bool <avatarAnimatorWasEnabled>5__4; // 0x48
	private float <shotStartTime>5__5; // 0x4C
	private float <readbackStartTime>5__6; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x189C964 Offset: 0x189C964 VA: 0x189C964
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x189C990 Offset: 0x189C990 VA: 0x189C990 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x189C9BC Offset: 0x189C9BC VA: 0x189C9BC Slot: 6
	private bool MoveNext() { }

	// RVA: 0x189D40C Offset: 0x189D40C VA: 0x189D40C
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x189D540 Offset: 0x189D540 VA: 0x189D540 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x189D548 Offset: 0x189D548 VA: 0x189D548 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x189D588 Offset: 0x189D588 VA: 0x189D588 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CreateAvatar>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15171
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINIP26SYSAvatarScreenShot <>4__this; // 0x20
	public UINIP26SYSAvatarData data; // 0x28
	private int <frame>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x189D590 Offset: 0x189D590 VA: 0x189D590
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x189D5BC Offset: 0x189D5BC VA: 0x189D5BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x189D5C0 Offset: 0x189D5C0 VA: 0x189D5C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x189D718 Offset: 0x189D718 VA: 0x189D718 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x189D720 Offset: 0x189D720 VA: 0x189D720 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x189D760 Offset: 0x189D760 VA: 0x189D760 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScreenShot>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15172
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINIP26SYSAvatarScreenShot <>4__this; // 0x20
	public UINIP26SYSAvatarData avatar; // 0x28
	public Action<Texture2D> callback; // 0x30
	public float time; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x189D768 Offset: 0x189D768 VA: 0x189D768
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x189D794 Offset: 0x189D794 VA: 0x189D794 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x189D798 Offset: 0x189D798 VA: 0x189D798 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x189DA40 Offset: 0x189DA40 VA: 0x189DA40 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x189DA48 Offset: 0x189DA48 VA: 0x189DA48 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x189DA88 Offset: 0x189DA88 VA: 0x189DA88 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
