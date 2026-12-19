// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CenterFocusCarouselHelper : MonoBehaviour // TypeDefIndex: 16123
{

	// Fields
	public Transform leftItem; // 0x20
	public Transform centerItem; // 0x28
	public Transform rightItem; // 0x30
	public UIButton leftButton; // 0x38
	public UIButton centerButton; // 0x40
	public UIButton rightButton; // 0x48
	private Vector3 m_LeftPos; // 0x50
	private Vector3 m_CenterPos; // 0x5C
	private Vector3 m_RightPos; // 0x68
	public int FirstDepth; // 0x74
	public int SecondDepth; // 0x78
	public int ThirdDepth; // 0x7C
	public float smallScale; // 0x80
	public float bigScale; // 0x84
	public float animDuration; // 0x88
	private bool m_IsAnimating; // 0x8C
	private Action m_CenterClickAction; // 0x90
	private Action m_CompleteAction; // 0x98
	private Transform m_DefaultLeftItem; // 0xA0
	private Transform m_DefaultCenterItem; // 0xA8
	private Transform m_DefaultRightItem; // 0xB0
	private bool m_DefaultCached; // 0xB8

	// Methods

	// RVA: 0x1C4CD7C Offset: 0x1C4CD7C VA: 0x1C4CD7C
	private void Start() { }

	// RVA: 0x1C4CDD4 Offset: 0x1C4CDD4 VA: 0x1C4CDD4
	private void InitState() { }

	// RVA: 0x1C4CF68 Offset: 0x1C4CF68 VA: 0x1C4CF68
	private void CacheDefaultLayout() { }

	// RVA: 0x1C4D068 Offset: 0x1C4D068 VA: 0x1C4D068
	public void ResetLayout() { }

	// RVA: 0x1C4D184 Offset: 0x1C4D184 VA: 0x1C4D184
	private void StopItemTween(Transform item) { }

	// RVA: 0x1C4D344 Offset: 0x1C4D344 VA: 0x1C4D344
	private void ApplyItemLayout(Transform item, Vector3 localPos, float scale, int depth) { }

	// RVA: 0x1C4D680 Offset: 0x1C4D680 VA: 0x1C4D680
	private void OnClickCenter() { }

	// RVA: 0x1C4D6FC Offset: 0x1C4D6FC VA: 0x1C4D6FC
	public void SetCenterClickAction(Action action) { }

	// RVA: 0x1C4D764 Offset: 0x1C4D764 VA: 0x1C4D764
	public void SetCompleteAction(Action action) { }

	// RVA: 0x1C4D7CC Offset: 0x1C4D7CC VA: 0x1C4D7CC
	public void OnClickLeft() { }

	// RVA: 0x1C4DC58 Offset: 0x1C4DC58 VA: 0x1C4DC58
	public void OnClickRight() { }

	// RVA: 0x1C4DA2C Offset: 0x1C4DA2C VA: 0x1C4DA2C
	private void Tween(Transform item, Vector3 targetPos, float targetScale, Action onComplete) { }

	// RVA: 0x1C4D4EC Offset: 0x1C4D4EC VA: 0x1C4D4EC
	private void SetDepth(Transform item, int depth) { }

	// RVA: 0x1C4DEC0 Offset: 0x1C4DEC0 VA: 0x1C4DEC0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1C4DEE0 Offset: 0x1C4DEE0 VA: 0x1C4DEE0
	private void <OnClickLeft>b__31_0() { }

	[CompilerGenerated]
	// RVA: 0x1C4DFA8 Offset: 0x1C4DFA8 VA: 0x1C4DFA8
	private void <OnClickRight>b__32_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 16122
{

	// Fields
	public Action onComplete; // 0x10

	// Methods

	// RVA: 0x1C4DEB8 Offset: 0x1C4DEB8 VA: 0x1C4DEB8
	public void .ctor() { }

	// RVA: 0x1C4E070 Offset: 0x1C4E070 VA: 0x1C4E070
	internal void <Tween>b__0() { }
}
