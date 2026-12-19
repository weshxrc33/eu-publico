// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class CaptureClanToMaterial : MonoBehaviour // TypeDefIndex: 38717
{

	// Fields
	public Renderer TargetRenderer; // 0x20
	public int TargetMaterialIndex; // 0x28
	public string ShaderPropertyName; // 0x30
	public int CaptureTextureSize; // 0x38
	public float OrthographicSize; // 0x3C
	public Vector2 PositionOffset; // 0x40
	public UISprite m_ClanIcon; // 0x48
	public UILabel m_ClanNameLabel; // 0x50
	public UISprite m_ClanFrameIcon; // 0x58
	private int m_ShaderPropertyID; // 0x60
	private RenderTexture m_RenderTexture; // 0x68
	private Material m_TargetMaterial; // 0x70
	private GameObject m_CameraObj; // 0x78
	private Camera m_Camera; // 0x80
	private bool m_ClanIconSetFinish; // 0x88
	private bool m_ClanFrameSetFinish; // 0x89
	private static Color _BackGroundColor; // 0x0
	private static bool _Capture; // 0x10

	// Methods

	// RVA: 0x71204E0 Offset: 0x71204E0 VA: 0x71204E0
	private void Start() { }

	// RVA: 0x712062C Offset: 0x712062C VA: 0x712062C
	private void SetupCamera() { }

	[IteratorStateMachine]
	// RVA: 0x7120B1C Offset: 0x7120B1C VA: 0x7120B1C
	private IEnumerator Capture() { }

	// RVA: 0x7120BC0 Offset: 0x7120BC0 VA: 0x7120BC0
	private void SetTexture(Material[] sharedMaterials) { }

	// RVA: 0x7120D50 Offset: 0x7120D50 VA: 0x7120D50
	private void DisableSubmeshRendering() { }

	// RVA: 0x7120F18 Offset: 0x7120F18 VA: 0x7120F18
	private void OnDestroy() { }

	// RVA: 0x71210C8 Offset: 0x71210C8 VA: 0x71210C8
	public void SetInfo(string clanName, uint clanBadgeId, uint clanFrameId, bool isInGame) { }

	// RVA: 0x7121708 Offset: 0x7121708 VA: 0x7121708
	private void SetChildEnable(bool enable) { }

	// RVA: 0x71217A0 Offset: 0x71217A0 VA: 0x71217A0
	private void StartCapture() { }

	// RVA: 0x71218C0 Offset: 0x71218C0 VA: 0x71218C0
	public void .ctor() { }

	// RVA: 0x712196C Offset: 0x712196C VA: 0x712196C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x71219BC Offset: 0x71219BC VA: 0x71219BC
	private void <SetInfo>b__24_0() { }

	[CompilerGenerated]
	// RVA: 0x71219C8 Offset: 0x71219C8 VA: 0x71219C8
	private void <SetInfo>b__24_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Capture>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38716
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CaptureClanToMaterial <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x7120B94 Offset: 0x7120B94 VA: 0x7120B94
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x71219D4 Offset: 0x71219D4 VA: 0x71219D4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x7121A68 Offset: 0x7121A68 VA: 0x7121A68 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x7121E6C Offset: 0x7121E6C VA: 0x7121E6C
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x7121F3C Offset: 0x7121F3C VA: 0x7121F3C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x7121F44 Offset: 0x7121F44 VA: 0x7121F44 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x7121F84 Offset: 0x7121F84 VA: 0x7121F84 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
