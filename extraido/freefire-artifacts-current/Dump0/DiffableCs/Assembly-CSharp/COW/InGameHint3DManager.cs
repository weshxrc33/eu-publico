// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InGameHint3DManager : SingletonModule<InGameHint3DManager> // TypeDefIndex: 11561
{

	// Fields
	private List<float> m_HintObjYOffset; // 0x18
	private Vector3 m_HintObjScale; // 0x20
	private Dictionary<uint, bool> m_Hint3DShow; // 0x30
	private readonly Color HINT_COLOR1; // 0x38
	private readonly Color HINT_COLOR2; // 0x48
	private List<uint> m_HitTraceParams; // 0x58
	public static int HitTraceCnt; // 0x0

	// Methods

	// RVA: 0x49C8620 Offset: 0x49C8620 VA: 0x49C8620 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x49C9154 Offset: 0x49C9154 VA: 0x49C9154 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x49C8690 Offset: 0x49C8690 VA: 0x49C8690
	public void InitYOffset() { }

	// RVA: 0x49C89F0 Offset: 0x49C89F0 VA: 0x49C89F0
	public void InitScale() { }

	// RVA: 0x49C8B98 Offset: 0x49C8B98 VA: 0x49C8B98
	private void Init3DShow() { }

	// RVA: 0x49C928C Offset: 0x49C928C VA: 0x49C928C
	public bool CheckShowHint3D() { }

	// RVA: 0x49C9628 Offset: 0x49C9628 VA: 0x49C9628
	public bool CheckShowHint3DByHint3DType(InGameHint3DManager.EHint3DType hint3DType) { }

	// RVA: 0x49C9708 Offset: 0x49C9708 VA: 0x49C9708
	private float GetYOffsetByHint3DType(float diff, InGameHint3DManager.EHint3DType hint3DType) { }

	// RVA: 0x49C988C Offset: 0x49C988C VA: 0x49C988C
	public ResourceID GetResIDByHint3DType(float diff, InGameHint3DManager.EHint3DType hint3DType) { }

	// RVA: 0x49C9A24 Offset: 0x49C9A24 VA: 0x49C9A24
	private Vector3 GetScaleByHint3DType(InGameHint3DManager.EHint3DType hint3DType) { }

	// RVA: 0x49C9A8C Offset: 0x49C9A8C VA: 0x49C9A8C
	public void InitHint3DByHint3DType(UIHud3DHint hud3DHint, float diff) { }

	// RVA: 0x49C9E98 Offset: 0x49C9E98 VA: 0x49C9E98
	private ResourceID GetVFXResourceIDByHint3DType(InGameHint3DManager.EHint3DType hint3DType) { }

	// RVA: 0x49CA0C4 Offset: 0x49CA0C4 VA: 0x49CA0C4
	private Vector3 GetVFXlocalScaleByHint3DType(InGameHint3DManager.EHint3DType hint3DType) { }

	// RVA: 0x49CA208 Offset: 0x49CA208 VA: 0x49CA208
	public void SetHint3DRotation(UIHud3DHint hint, bool isPlayer = true) { }

	// RVA: 0x49C8F84 Offset: 0x49C8F84 VA: 0x49C8F84
	private void InitHitTraceParams() { }

	// RVA: 0x49CA8CC Offset: 0x49CA8CC VA: 0x49CA8CC
	public void PlayHitTraceIceWallPenetrated(Vector3 fromPos) { }

	[IDTag(0)]
	// RVA: 0x49CAC14 Offset: 0x49CAC14 VA: 0x49CAC14
	public void PlayHitTrace(HMGPJFPFGNN playerID) { }

	[IDTag(1)]
	// RVA: 0x49CB1E4 Offset: 0x49CB1E4 VA: 0x49CB1E4
	public void PlayHitTrace(Vector3 fromPos) { }

	// RVA: 0x49CB024 Offset: 0x49CB024 VA: 0x49CB024
	private void LoadHitTrace(Vector3 pos1, Vector3 pos2) { }

	// RVA: 0x49CB530 Offset: 0x49CB530 VA: 0x49CB530
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EHint3DType // TypeDefIndex: 11558
{

	// Fields
	public int value__; // 0x0
	public const InGameHint3DManager.EHint3DType None = 0;
	public const InGameHint3DManager.EHint3DType NormalHitHint = 1;
	public const InGameHint3DManager.EHint3DType PenetrateHitHint = 2;
	public const InGameHint3DManager.EHint3DType FireHint = 3;
	public const InGameHint3DManager.EHint3DType GrenadeHint = 4;
	public const InGameHint3DManager.EHint3DType EnemyReviveHint = 5;
	public const InGameHint3DManager.EHint3DType EnemyChargeHint = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 11559
{

	// Fields
	public Vector3 pos1; // 0x10
	public Vector3 pos2; // 0x1C
	public InGameHint3DManager <>4__this; // 0x28

	// Methods

	// RVA: 0x4B302C8 Offset: 0x4B302C8 VA: 0x4B302C8
	public void .ctor() { }

	// RVA: 0x4B302D0 Offset: 0x4B302D0 VA: 0x4B302D0
	internal void <PlayHitTraceIceWallPenetrated>b__0(uint ticket, bool success, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 11560
{

	// Fields
	public Vector3 pos1; // 0x10
	public Vector3 pos2; // 0x1C
	public InGameHint3DManager <>4__this; // 0x28

	// Methods

	// RVA: 0x4B3071C Offset: 0x4B3071C VA: 0x4B3071C
	public void .ctor() { }

	// RVA: 0x4B30724 Offset: 0x4B30724 VA: 0x4B30724
	internal void <LoadHitTrace>b__0(uint ticket, bool success, Object obj) { }
}
