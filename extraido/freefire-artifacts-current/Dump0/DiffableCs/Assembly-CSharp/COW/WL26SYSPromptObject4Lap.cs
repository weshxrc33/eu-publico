// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WL26SYSPromptObject4Lap : WL26SYSPromptObject // TypeDefIndex: 15553
{

	// Fields
	private const string IN_ANIMATION = "UIFX_WL26_SYS_CompletedLapPromptGo_In";
	private const string OUT_ANIMATION = "UIFX_WL26_SYS_CompletedLapPromptGo_Out";
	private const float HOLD_DURATION = 1.5;
	private GameObject m_LapGo; // 0x30
	private GameObject m_DiceGo; // 0x38
	private UILabel m_CompletedLapLabel; // 0x40
	private UILabel m_DiceLabel; // 0x48
	private uint m_Lap; // 0x50
	private uint m_GoldenDice; // 0x54
	private WL26SYSPromptObject4Lap.ELapPromptState m_State; // 0x58
	private float m_StateStartTime; // 0x5C
	private float m_InDuration; // 0x60
	private float m_OutDuration; // 0x64
	private bool m_IsFast; // 0x68

	// Methods

	// RVA: 0x19F9348 Offset: 0x19F9348 VA: 0x19F9348
	public Vector3 GetLapPosition() { }

	// RVA: 0x19F945C Offset: 0x19F945C VA: 0x19F945C
	public Vector3 GetDicePosition() { }

	// RVA: 0x19F9570 Offset: 0x19F9570 VA: 0x19F9570
	public void .ctor(GameObject gameObject) { }

	// RVA: 0x19F96C4 Offset: 0x19F96C4 VA: 0x19F96C4
	public void SetLap(uint lap, uint goldenDice) { }

	// RVA: 0x19F9A50 Offset: 0x19F9A50 VA: 0x19F9A50 Slot: 11
	public override float Play(bool isFast = false) { }

	// RVA: 0x19FA1BC Offset: 0x19FA1BC VA: 0x19FA1BC Slot: 12
	public override void Stop() { }

	// RVA: 0x19F9DCC Offset: 0x19F9DCC VA: 0x19F9DCC
	private void PlayIn() { }

	// RVA: 0x19FA43C Offset: 0x19FA43C VA: 0x19FA43C
	private void EnterHolding() { }

	// RVA: 0x19FA560 Offset: 0x19FA560 VA: 0x19FA560
	private void PlayOut() { }

	// RVA: 0x19F9C48 Offset: 0x19F9C48 VA: 0x19F9C48
	private void ScheduleStateHeartbeat(float delay, Action callback) { }

	// RVA: 0x19FA224 Offset: 0x19FA224 VA: 0x19FA224
	private void CancelStateHeartbeat() { }

	// RVA: 0x19FA2D8 Offset: 0x19FA2D8 VA: 0x19FA2D8
	private float PlayAnimation(string animationName) { }

	// RVA: 0x19FA674 Offset: 0x19FA674 VA: 0x19FA674
	private float GetAnimationDuration(string animationName) { }

	// RVA: 0x19F9BC8 Offset: 0x19F9BC8 VA: 0x19F9BC8
	private float GetPresentationDuration(float duration) { }

	// RVA: 0x19FA804 Offset: 0x19FA804 VA: 0x19FA804
	private float GetRemainingDuration(float duration) { }

	// RVA: 0x19F9F04 Offset: 0x19F9F04 VA: 0x19F9F04
	private float GetTotalDuration() { }

	[CompilerGenerated]
	// RVA: 0x19FA88C Offset: 0x19FA88C VA: 0x19FA88C
	private void <PlayOut>b__23_0() { }

	// RVA: 0x19FA898 Offset: 0x19FA898 VA: 0x19FA898
	public float <>iFixBaseProxy_Play(bool P0) { }

	// RVA: 0x19FA89C Offset: 0x19FA89C VA: 0x19FA89C
	public void <>iFixBaseProxy_Stop() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ELapPromptState // TypeDefIndex: 15551
{

	// Fields
	public int value__; // 0x0
	public const WL26SYSPromptObject4Lap.ELapPromptState None = 0;
	public const WL26SYSPromptObject4Lap.ELapPromptState In = 1;
	public const WL26SYSPromptObject4Lap.ELapPromptState Holding = 2;
	public const WL26SYSPromptObject4Lap.ELapPromptState Out = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 15552
{

	// Fields
	public WL26SYSPromptObject4Lap <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x19FA66C Offset: 0x19FA66C VA: 0x19FA66C
	public void .ctor() { }

	// RVA: 0x19FA8A0 Offset: 0x19FA8A0 VA: 0x19FA8A0
	internal void <ScheduleStateHeartbeat>b__0() { }
}
