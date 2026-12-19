// Dll : Assembly-CSharp.dll
// Namespace: COW
[ExecuteInEditMode]
[AddComponentMenu("")]
public class UINIP26SYSProgressBarView : MonoBehaviour // TypeDefIndex: 15225
{

	// Fields
	private const int PathSampleCount = 32;
	private static readonly Vector2[] s_PathSamples; // 0x0
	private static readonly float[] s_PathLengths; // 0x8
	public UISprite[] Items; // 0x20
	public GameObject FillFxGo; // 0x28
	public UINIP26SYSProgressBarView.ItemPath[] ItemPaths; // 0x30
	public bool FillFxAlignToPath; // 0x38
	public float FillFxRotationOffset; // 0x3C
	private uint[] m_Ticks; // 0x40
	private uint m_FromProgress; // 0x48
	private uint m_TargetProgress; // 0x4C
	private uint m_DisplayProgress; // 0x50
	private float m_AnimElapsed; // 0x54
	private float m_AnimDuration; // 0x58
	private bool m_Animating; // 0x5C
	private Action m_OnComplete; // 0x60
	private Action<uint> m_OnDisplayProgressChanged; // 0x68

	// Properties
	public bool IsAnimating { get; }
	public uint DisplayProgress { get; }
	public int ItemCount { get; }

	// Methods

	// RVA: 0x18DF908 Offset: 0x18DF908 VA: 0x18DF908
	public bool get_IsAnimating() { }

	// RVA: 0x18DF960 Offset: 0x18DF960 VA: 0x18DF960
	public uint get_DisplayProgress() { }

	// RVA: 0x18DF9B8 Offset: 0x18DF9B8 VA: 0x18DF9B8
	public int get_ItemCount() { }

	// RVA: 0x18DFA28 Offset: 0x18DFA28 VA: 0x18DFA28
	public void SetOnDisplayProgressChanged(Action<uint> callback) { }

	// RVA: 0x18DFA90 Offset: 0x18DFA90 VA: 0x18DFA90
	public void SetTicks(uint[] ticks) { }

	[IDTag(1)]
	// RVA: 0x18DFBF0 Offset: 0x18DFBF0 VA: 0x18DFBF0
	public void SetProgress(uint progress) { }

	[IDTag(2)]
	// RVA: 0x18DFE24 Offset: 0x18DFE24 VA: 0x18DFE24
	public void SetProgress(uint progress, float duration) { }

	[IDTag(0)]
	// RVA: 0x18DFC5C Offset: 0x18DFC5C VA: 0x18DFC5C
	public void SetProgress(uint progress, float duration, Action onComplete) { }

	// RVA: 0x18DFEA4 Offset: 0x18DFEA4 VA: 0x18DFEA4
	public void StopAnimation() { }

	// RVA: 0x18E0110 Offset: 0x18E0110 VA: 0x18E0110
	private void Update() { }

	// RVA: 0x18DFF00 Offset: 0x18DFF00 VA: 0x18DFF00
	private void ApplyProgress(uint progress) { }

	// RVA: 0x18E0350 Offset: 0x18E0350 VA: 0x18E0350
	private float CalculateItemFill(int index, uint progress) { }

	// RVA: 0x18E0458 Offset: 0x18E0458 VA: 0x18E0458
	private void RefreshFillFx(uint progress) { }

	// RVA: 0x18E0C98 Offset: 0x18E0C98 VA: 0x18E0C98
	private UINIP26SYSProgressBarView.ItemPath GetItemPath(int index) { }

	// RVA: 0x18E09EC Offset: 0x18E09EC VA: 0x18E09EC
	private int GetFillingItemIndex(uint progress) { }

	// RVA: 0x18E0B44 Offset: 0x18E0B44 VA: 0x18E0B44
	private int GetLastFilledItemIndex(uint progress) { }

	// RVA: 0x18E0D3C Offset: 0x18E0D3C VA: 0x18E0D3C
	private static Vector3 GetSpriteFillEdgeWorldPosition(UISprite sprite, float fill, UINIP26SYSProgressBarView.ItemPath path) { }

	// RVA: 0x18E0F68 Offset: 0x18E0F68 VA: 0x18E0F68
	private static float GetFillEdgeNormalized(UISprite sprite, float fill, bool vertical) { }

	// RVA: 0x18E164C Offset: 0x18E164C VA: 0x18E164C
	private static Vector3 NormalizedToWorld(UISprite sprite, Vector2 normalized) { }

	// RVA: 0x18E174C Offset: 0x18E174C VA: 0x18E174C
	private static Vector2 EvaluateBezier(UINIP26SYSProgressBarView.ItemPath path, float t) { }

	// RVA: 0x18E181C Offset: 0x18E181C VA: 0x18E181C
	private static void SamplePath(UINIP26SYSProgressBarView.ItemPath path) { }

	// RVA: 0x18E1100 Offset: 0x18E1100 VA: 0x18E1100
	private static Vector2 EvaluatePath(UINIP26SYSProgressBarView.ItemPath path, float fill, float target, bool vertical) { }

	// RVA: 0x18E0908 Offset: 0x18E0908 VA: 0x18E0908
	private float GetOverallFill(uint progress) { }

	// RVA: 0x18E1A4C Offset: 0x18E1A4C VA: 0x18E1A4C
	private uint GetMaxTick() { }

	// RVA: 0x18E0888 Offset: 0x18E0888 VA: 0x18E0888
	private void NotifyDisplayProgress(uint progress) { }

	// RVA: 0x18E008C Offset: 0x18E008C VA: 0x18E008C
	private void NotifyComplete() { }

	// RVA: 0x18E1AD8 Offset: 0x18E1AD8 VA: 0x18E1AD8
	public void .ctor() { }

	// RVA: 0x18E1AE0 Offset: 0x18E1AE0 VA: 0x18E1AE0
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ItemPath // TypeDefIndex: 15224
{

	// Fields
	public Vector2 Start; // 0x10
	public Vector2 Control1; // 0x18
	public Vector2 Control2; // 0x20
	public Vector2 End; // 0x28
	public bool UseArcLength; // 0x30

	// Properties
	public bool IsValid { get; }

	// Methods

	// RVA: 0x18E0E94 Offset: 0x18E0E94 VA: 0x18E0E94
	public bool get_IsValid() { }

	// RVA: 0x18E1B8C Offset: 0x18E1B8C VA: 0x18E1B8C
	public void .ctor() { }
}
