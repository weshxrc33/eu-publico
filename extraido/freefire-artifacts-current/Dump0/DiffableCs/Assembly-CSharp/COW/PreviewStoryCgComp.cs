// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PreviewStoryCgComp : PreviewBaseComponent // TypeDefIndex: 13810
{

	// Fields
	private bool m_CgStart; // 0x28
	private GameObject m_CurrentCg; // 0x30
	private Camera m_CurrentCgCamera; // 0x38
	public Transform CgAnimTrans; // 0x40
	public Transform CGShowUITrans; // 0x48
	public float LastFrame; // 0x50
	public GameObject BgMask; // 0x58
	public GameObject ShowMask; // 0x60
	public UIButton ReturnBtn_LowerLeft; // 0x68
	public UIButton ReturnBtn_UpperRight; // 0x70
	private UIButton CurrentButton; // 0x78
	private PreviewStoryCgShowUIComp m_previewcomp; // 0x80
	private bool m_IsSubtitleBlocked; // 0x88
	private bool m_IsAudioContinue; // 0x89
	public UITexture BgPanel; // 0x90
	public Camera m_CurrentBgCamera; // 0x98
	private Dictionary<ParticleSystem, ParticleSystem.MinMaxCurve> m_CGLoopParticleSystemDelayTable; // 0xA0
	private uint m_type; // 0xA8
	private bool m_IsInSkip; // 0xAC
	private Action m_callback; // 0xB0

	// Properties
	public uint CurrentType { get; }
	public Camera CurrentCGCamera { get; set; }
	public GameObject CurrentCG { get; set; }

	// Methods

	// RVA: 0x6A2ABB0 Offset: 0x6A2ABB0 VA: 0x6A2ABB0
	public uint get_CurrentType() { }

	// RVA: 0x6A2AC08 Offset: 0x6A2AC08 VA: 0x6A2AC08
	public Camera get_CurrentCGCamera() { }

	// RVA: 0x6A2AC60 Offset: 0x6A2AC60 VA: 0x6A2AC60
	public void set_CurrentCGCamera(Camera value) { }

	// RVA: 0x6A2ACC8 Offset: 0x6A2ACC8 VA: 0x6A2ACC8
	public GameObject get_CurrentCG() { }

	// RVA: 0x6A2AD20 Offset: 0x6A2AD20 VA: 0x6A2AD20
	public void set_CurrentCG(GameObject value) { }

	// RVA: 0x6A2AD88 Offset: 0x6A2AD88 VA: 0x6A2AD88
	public void SetReturnBtnVisble(bool enabled) { }

	// RVA: 0x6A2AE00 Offset: 0x6A2AE00 VA: 0x6A2AE00
	protected void Awake() { }

	// RVA: 0x6A2B324 Offset: 0x6A2B324 VA: 0x6A2B324 Slot: 4
	public override void SetFrontEndPreviewComponent(FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x6A2B3A8 Offset: 0x6A2B3A8 VA: 0x6A2B3A8
	public void SetCgCameraEnable(bool enabled) { }

	// RVA: 0x6A2B50C Offset: 0x6A2B50C VA: 0x6A2B50C
	private void OnbtnReturn() { }

	// RVA: 0x6A2B6E0 Offset: 0x6A2B6E0 VA: 0x6A2B6E0
	private void SkipAnim() { }

	[IteratorStateMachine]
	// RVA: 0x6A2C37C Offset: 0x6A2C37C VA: 0x6A2C37C
	private IEnumerator SkipCg() { }

	// RVA: 0x6A2C450 Offset: 0x6A2C450 VA: 0x6A2C450
	public bool GetCgInSkip() { }

	// RVA: 0x6A2C4A8 Offset: 0x6A2C4A8 VA: 0x6A2C4A8
	public void ReplayCg() { }

	// RVA: 0x6A2B2C0 Offset: 0x6A2B2C0 VA: 0x6A2B2C0
	private void ClearMask() { }

	// RVA: 0x6A2CB14 Offset: 0x6A2CB14 VA: 0x6A2CB14
	public void InitCgConf(ResourceID cgresid, uint uitype, bool isHas, bool isAudioContinue = false, bool showFuncBtn = true) { }

	// RVA: 0x6A2D5AC Offset: 0x6A2D5AC VA: 0x6A2D5AC
	public void PlaySubtitle(string text) { }

	// RVA: 0x6A2B898 Offset: 0x6A2B898 VA: 0x6A2B898
	public void StopSubtitle() { }

	// RVA: 0x6A2B564 Offset: 0x6A2B564 VA: 0x6A2B564
	public void ClearCG() { }

	// RVA: 0x6A2D3F4 Offset: 0x6A2D3F4 VA: 0x6A2D3F4
	public void PlayCg() { }

	// RVA: 0x6A2B964 Offset: 0x6A2B964 VA: 0x6A2B964
	private void DispatchEventStoryOver() { }

	// RVA: 0x6A2D7EC Offset: 0x6A2D7EC VA: 0x6A2D7EC
	public void OnCGOver() { }

	// RVA: 0x6A2D894 Offset: 0x6A2D894 VA: 0x6A2D894
	public void StopCg(object[] data) { }

	// RVA: 0x6A2BAD0 Offset: 0x6A2BAD0 VA: 0x6A2BAD0
	private void SetCgMeshEffect(bool enabled) { }

	// RVA: 0x6A2BD34 Offset: 0x6A2BD34 VA: 0x6A2BD34
	private void SetPreviewCgSpeed(int speed) { }

	// RVA: 0x6A2C830 Offset: 0x6A2C830 VA: 0x6A2C830
	private void ResetParticleSystemSpeed() { }

	// RVA: 0x6A2D9E8 Offset: 0x6A2D9E8 VA: 0x6A2D9E8
	private void Executecallback() { }

	// RVA: 0x6A2DACC Offset: 0x6A2DACC VA: 0x6A2DACC
	private void OnDestroy() { }

	// RVA: 0x6A2DCF8 Offset: 0x6A2DCF8 VA: 0x6A2DCF8
	public void .ctor() { }

	// RVA: 0x6A2DD08 Offset: 0x6A2DD08 VA: 0x6A2DD08
	public void <>iFixBaseProxy_SetFrontEndPreviewComponent(FrontEndPreviewComponent P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FULLCG // TypeDefIndex: 13808
{

	// Fields
	public int value__; // 0x0
	public const PreviewStoryCgComp.FULLCG IceAge = 101;
	public const PreviewStoryCgComp.FULLCG BioManiac = 102;
	public const PreviewStoryCgComp.FULLCG FlyWing = 103;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SkipCg>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13809
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PreviewStoryCgComp <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6A2C424 Offset: 0x6A2C424 VA: 0x6A2C424
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x6A2DD10 Offset: 0x6A2DD10 VA: 0x6A2DD10 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6A2DD14 Offset: 0x6A2DD14 VA: 0x6A2DD14 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6A2DE04 Offset: 0x6A2DE04 VA: 0x6A2DE04 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6A2DE0C Offset: 0x6A2DE0C VA: 0x6A2DE0C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6A2DE4C Offset: 0x6A2DE4C VA: 0x6A2DE4C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
