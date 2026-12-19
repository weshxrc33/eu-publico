// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class CaptureCustomToMaterial : MonoBehaviour // TypeDefIndex: 38719
{

	// Fields
	public RenderTexture CaptureRenderTexture; // 0x20
	public UILabel NameLabel; // 0x28
	public UITable NumberGrid; // 0x30
	public UISprite TenDigitSprite; // 0x38
	public UISprite OneDigitSprite; // 0x40
	private GameObject m_CameraObj; // 0x48
	private Camera m_Camera; // 0x50
	private UIStatedAvatar m_Avatar; // 0x58
	private AvatarManager m_AvatarManager; // 0x60
	private static Color _BackGroundColor; // 0x0
	private static readonly int s_SourceAlpha2ID; // 0x10
	public Vector2 PositionOffset; // 0x68
	public float OrthographicSize; // 0x70
	private bool m_Capture; // 0x74
	private bool m_SourceAlpha2Set; // 0x75
	private uint m_Cloth; // 0x78
	private bool m_IsFemale; // 0x7C
	private bool m_IsForSharer; // 0x7D
	private bool m_HasPending; // 0x7E
	private string m_PendingName; // 0x80
	private int m_PendingNumber; // 0x88
	private bool m_PendingIsHighQuality; // 0x8C
	private uint m_PendingCloth; // 0x90
	private UIStatedAvatar m_PendingAvatar; // 0x98
	private AvatarManager m_PendingAvatarManager; // 0xA0
	private bool m_PendingIsForSharer; // 0xA8
	private bool m_PendingIsFrontGame; // 0xA9
	public Action<RenderTexture, bool> OnCaptureFinished; // 0xB0

	// Methods

	// RVA: 0x7121F8C Offset: 0x7121F8C VA: 0x7121F8C
	public static int GetCaptureTextureSize(bool isHighQuality, bool isFrontGame) { }

	// RVA: 0x7121FAC Offset: 0x7121FAC VA: 0x7121FAC
	public void SetInfo(string name, int number, bool isHighQuality, uint cloth, UIStatedAvatar avatar, AvatarManager avatarManager, bool isForSharer = false, bool isFrontGame = false, RenderTexture captureRenderTexture) { }

	// RVA: 0x7122210 Offset: 0x7122210 VA: 0x7122210
	private void SetData(string name, int number) { }

	// RVA: 0x7122690 Offset: 0x7122690 VA: 0x7122690
	private void SetupCamera(bool isHighQuality, bool isFrontGame) { }

	[IteratorStateMachine]
	// RVA: 0x7122600 Offset: 0x7122600 VA: 0x7122600
	private IEnumerator Capture(bool isHighQuality, bool isFrontGame) { }

	// RVA: 0x7122C74 Offset: 0x7122C74 VA: 0x7122C74
	private static void SetSourceAlpha2(UISprite sprite) { }

	// RVA: 0x7122F84 Offset: 0x7122F84 VA: 0x7122F84
	public void .ctor() { }

	// RVA: 0x7122FF4 Offset: 0x7122FF4 VA: 0x7122FF4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Capture>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38718
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CaptureCustomToMaterial <>4__this; // 0x20
	public bool isHighQuality; // 0x28
	public bool isFrontGame; // 0x29
	private bool <rendered>5__2; // 0x2A

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x7122C48 Offset: 0x7122C48 VA: 0x7122C48
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x7123074 Offset: 0x7123074 VA: 0x7123074 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x71230A0 Offset: 0x71230A0 VA: 0x71230A0 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x7123308 Offset: 0x7123308 VA: 0x7123308
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x7123500 Offset: 0x7123500 VA: 0x7123500 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x7123508 Offset: 0x7123508 VA: 0x7123508 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x7123548 Offset: 0x7123548 VA: 0x7123548 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
