// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UIWL26SYSProgressStepGoObject // TypeDefIndex: 15566
{

	// Fields
	private readonly GameObject m_GameObject; // 0x10
	private readonly WL26SYSProgressStepGoView m_View; // 0x18
	private UIWL26SYSProgressStepGoObject.EState m_State; // 0x20

	// Properties
	public Transform Transform { get; }

	// Methods

	// RVA: 0x1A05D14 Offset: 0x1A05D14 VA: 0x1A05D14
	public Transform get_Transform() { }

	// RVA: 0x1A05930 Offset: 0x1A05930 VA: 0x1A05930
	public void .ctor(GameObject gameObject) { }

	// RVA: 0x1A04918 Offset: 0x1A04918 VA: 0x1A04918
	public void SetEmpty() { }

	// RVA: 0x1A04974 Offset: 0x1A04974 VA: 0x1A04974
	public void SetCollapsed() { }

	// RVA: 0x1A0544C Offset: 0x1A0544C VA: 0x1A0544C
	public bool SetComplete() { }

	// RVA: 0x1A05CA0 Offset: 0x1A05CA0 VA: 0x1A05CA0
	public void ResetForNewLap() { }

	// RVA: 0x1A05654 Offset: 0x1A05654 VA: 0x1A05654
	public void Destroy() { }

	// RVA: 0x1A05E04 Offset: 0x1A05E04 VA: 0x1A05E04
	private void SetState(UIWL26SYSProgressStepGoObject.EState state) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EState // TypeDefIndex: 15565
{

	// Fields
	public int value__; // 0x0
	public const UIWL26SYSProgressStepGoObject.EState Empty = 0;
	public const UIWL26SYSProgressStepGoObject.EState Collapsed = 1;
	public const UIWL26SYSProgressStepGoObject.EState Complete = 2;
}
