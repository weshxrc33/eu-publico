// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIWL26SYSBoardDiceObject // TypeDefIndex: 15555
{

	// Fields
	private GameObject m_Go; // 0x10
	private Transform m_DicePatent; // 0x18
	private uint m_AnimDelayKey; // 0x20
	private uint m_StayDelayKey; // 0x24
	private readonly float DisplayX; // 0x28
	private readonly float DisplayY; // 0x2C
	private Dictionary<ResourceID, GameObject> m_DiceGoDict; // 0x30
	private GameObject m_CurrentDiceGo; // 0x38

	// Methods

	// RVA: 0x19FA8D4 Offset: 0x19FA8D4 VA: 0x19FA8D4
	public void .ctor() { }

	// RVA: 0x19FACA8 Offset: 0x19FACA8 VA: 0x19FACA8
	public void Destroy() { }

	// RVA: 0x19FB0DC Offset: 0x19FB0DC VA: 0x19FB0DC
	public void Reset() { }

	// RVA: 0x19FA974 Offset: 0x19FA974 VA: 0x19FA974
	private void CreateCamera3D() { }

	// RVA: 0x19FB220 Offset: 0x19FB220 VA: 0x19FB220
	private GameObject CreateDiceGo(ResourceID resId) { }

	// RVA: 0x19FB50C Offset: 0x19FB50C VA: 0x19FB50C
	private ResourceID GetDiceResId(WL26SYSRollDiceFlowData flowData) { }

	// RVA: 0x19FB798 Offset: 0x19FB798 VA: 0x19FB798
	public void PlayDiceRoll(WL26SYSRollDiceFlowData flowData, Action onComplete, bool isFast = false) { }

	// RVA: 0x19FBBF8 Offset: 0x19FBBF8 VA: 0x19FBBF8
	public bool PlayDiceAnimation(WL26SYSRollDiceFlowData flowData, bool isFast, out float clipDuration, out float eventDuration) { }

	// RVA: 0x19FB14C Offset: 0x19FB14C VA: 0x19FB14C
	private void DestroyDice() { }

	// RVA: 0x19FAF74 Offset: 0x19FAF74 VA: 0x19FAF74
	private void CancelDelayCalls() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 15554
{

	// Fields
	public UIWL26SYSBoardDiceObject <>4__this; // 0x10
	public Action onComplete; // 0x18

	// Methods

	// RVA: 0x19FBBF0 Offset: 0x19FBBF0 VA: 0x19FBBF0
	public void .ctor() { }

	// RVA: 0x19FC05C Offset: 0x19FC05C VA: 0x19FC05C
	internal void <PlayDiceRoll>b__0() { }

	// RVA: 0x19FC090 Offset: 0x19FC090 VA: 0x19FC090
	internal void <PlayDiceRoll>b__1() { }
}
