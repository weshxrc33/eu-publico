// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UIWL26SYSSurplusDiceObject // TypeDefIndex: 15570
{

	// Fields
	private readonly GameObject m_Container; // 0x10
	private readonly UITable m_Table; // 0x18
	private readonly UILabel m_Label; // 0x20
	private readonly WL26SYSSurplusDiceGoView m_Template; // 0x28
	private readonly List<UIWL26SYSSurplusDiceObject.DiceItem> m_DiceItems; // 0x30
	private uint m_TotalDiceCount; // 0x38
	private uint m_CompletedDiceCount; // 0x3C
	private bool m_IsRoundCompleted; // 0x40
	private Animation m_Animation; // 0x48
	private UIWL26SYSSurplusDiceObject.EContainerState m_ContainerState; // 0x50
	private uint m_AnimationDelayKey; // 0x54
	private bool m_IsFastMoving; // 0x58
	private readonly string ANIMATION_IN_NAME; // 0x60
	private readonly string ANIMATION_OUT_NAME; // 0x68

	// Methods

	// RVA: 0x1A05F34 Offset: 0x1A05F34 VA: 0x1A05F34
	public void .ctor(GameObject container, UITable table, UILabel label, WL26SYSSurplusDiceGoView template) { }

	// RVA: 0x1A0635C Offset: 0x1A0635C VA: 0x1A0635C
	public void SetFastMoving(bool isFastMoving) { }

	// RVA: 0x1A063BC Offset: 0x1A063BC VA: 0x1A063BC
	public bool AddDice(uint count) { }

	// RVA: 0x1A06AC0 Offset: 0x1A06AC0 VA: 0x1A06AC0
	private void PlayAnimationIn() { }

	// RVA: 0x1A06FA0 Offset: 0x1A06FA0 VA: 0x1A06FA0
	private void OnAnimationInFinished() { }

	// RVA: 0x1A070B8 Offset: 0x1A070B8 VA: 0x1A070B8
	private void PlayAnimationOut() { }

	// RVA: 0x1A07224 Offset: 0x1A07224 VA: 0x1A07224
	private void CancelAnimation() { }

	// RVA: 0x1A06DD8 Offset: 0x1A06DD8 VA: 0x1A06DD8
	private float PlayContainerAnimation(string animationName) { }

	// RVA: 0x1A072D8 Offset: 0x1A072D8 VA: 0x1A072D8
	public uint GetCurrentRound() { }

	// RVA: 0x1A07334 Offset: 0x1A07334 VA: 0x1A07334
	public void BeginNextDice() { }

	// RVA: 0x1A07610 Offset: 0x1A07610 VA: 0x1A07610
	public void CompleteRunningDice() { }

	// RVA: 0x1A07750 Offset: 0x1A07750 VA: 0x1A07750
	public void Clear(bool immediately = true) { }

	// RVA: 0x1A061E0 Offset: 0x1A061E0 VA: 0x1A061E0
	private void ResetDiceData() { }

	// RVA: 0x1A078F8 Offset: 0x1A078F8 VA: 0x1A078F8
	public void Destroy() { }

	// RVA: 0x1A06584 Offset: 0x1A06584 VA: 0x1A06584
	private UIWL26SYSSurplusDiceObject.DiceItem CreateDiceItem() { }

	// RVA: 0x1A06800 Offset: 0x1A06800 VA: 0x1A06800
	private void RefreshView() { }

	// RVA: 0x1A06C20 Offset: 0x1A06C20 VA: 0x1A06C20
	private void PlayPendingDiceAppearEffects(int startIndex = 0) { }

	// RVA: 0x1A06CF0 Offset: 0x1A06CF0 VA: 0x1A06CF0
	private void SetContainerActive(bool active) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EDiceStatus // TypeDefIndex: 15567
{

	// Fields
	public int value__; // 0x0
	public const UIWL26SYSSurplusDiceObject.EDiceStatus UnStarted = 0;
	public const UIWL26SYSSurplusDiceObject.EDiceStatus Running = 1;
	public const UIWL26SYSSurplusDiceObject.EDiceStatus Completed = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EContainerState // TypeDefIndex: 15568
{

	// Fields
	public int value__; // 0x0
	public const UIWL26SYSSurplusDiceObject.EContainerState Hidden = 0;
	public const UIWL26SYSSurplusDiceObject.EContainerState In = 1;
	public const UIWL26SYSSurplusDiceObject.EContainerState Idle = 2;
	public const UIWL26SYSSurplusDiceObject.EContainerState Out = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class DiceItem // TypeDefIndex: 15569
{

	// Fields
	private readonly WL26SYSSurplusDiceGoView m_View; // 0x10
	private bool m_NeedsAppearEffect; // 0x18
	[CompilerGenerated]
	private UIWL26SYSSurplusDiceObject.EDiceStatus <Status>k__BackingField; // 0x1C

	// Properties
	public UIWL26SYSSurplusDiceObject.EDiceStatus Status { get; set; }
	public bool IsValid { get; }
	public bool IsActive { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1A07ADC Offset: 0x1A07ADC VA: 0x1A07ADC
	public UIWL26SYSSurplusDiceObject.EDiceStatus get_Status() { }

	[CompilerGenerated]
	// RVA: 0x1A07AE4 Offset: 0x1A07AE4 VA: 0x1A07AE4
	private void set_Status(UIWL26SYSSurplusDiceObject.EDiceStatus value) { }

	// RVA: 0x1A07AEC Offset: 0x1A07AEC VA: 0x1A07AEC
	public bool get_IsValid() { }

	// RVA: 0x1A07C0C Offset: 0x1A07C0C VA: 0x1A07C0C
	public bool get_IsActive() { }

	// RVA: 0x1A079B0 Offset: 0x1A079B0 VA: 0x1A079B0
	public void .ctor(WL26SYSSurplusDiceGoView view) { }

	// RVA: 0x1A07C90 Offset: 0x1A07C90 VA: 0x1A07C90
	public void Reset() { }

	// RVA: 0x1A07D04 Offset: 0x1A07D04 VA: 0x1A07D04
	public void SetActive(bool active) { }

	// RVA: 0x1A07428 Offset: 0x1A07428 VA: 0x1A07428
	public void SetStatus(UIWL26SYSSurplusDiceObject.EDiceStatus status) { }

	// RVA: 0x1A07A40 Offset: 0x1A07A40 VA: 0x1A07A40
	public void PlayPendingAppearEffect() { }

	// RVA: 0x1A07D9C Offset: 0x1A07D9C VA: 0x1A07D9C
	private void PlayAppearEffect() { }

	// RVA: 0x1A07818 Offset: 0x1A07818 VA: 0x1A07818
	public void Destroy() { }
}
