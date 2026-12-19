// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DelayCallSequencer // TypeDefIndex: 14398
{

	// Fields
	private uint m_DelayCallID; // 0x10
	private int m_CurrentStep; // 0x14
	private bool m_IsRunning; // 0x18
	private int m_MaxStep; // 0x1C
	private Func<int, float> m_GetStepDuration; // 0x20
	private Action<int> m_ExecuteStep; // 0x28

	// Properties
	public int CurrentStep { get; }
	public bool ReachMaxStep { get; }
	public bool IsRunning { get; }

	// Methods

	// RVA: 0x161F2A0 Offset: 0x161F2A0 VA: 0x161F2A0
	public int get_CurrentStep() { }

	// RVA: 0x161F2F8 Offset: 0x161F2F8 VA: 0x161F2F8
	public bool get_ReachMaxStep() { }

	// RVA: 0x161F35C Offset: 0x161F35C VA: 0x161F35C
	public bool get_IsRunning() { }

	// RVA: 0x161F3B4 Offset: 0x161F3B4 VA: 0x161F3B4
	public void Init(int maxStep, Func<int, float> getStepDuration, Action<int> executeStep) { }

	[IDTag(1)]
	// RVA: 0x161F44C Offset: 0x161F44C VA: 0x161F44C
	public bool Start() { }

	[IDTag(0)]
	// RVA: 0x161F4A8 Offset: 0x161F4A8 VA: 0x161F4A8
	public bool Start(int initialStep) { }

	// RVA: 0x161F7B0 Offset: 0x161F7B0 VA: 0x161F7B0
	public void Stop() { }

	// RVA: 0x161F5A4 Offset: 0x161F5A4 VA: 0x161F5A4
	private void ExecuteThenScheduleNext() { }

	// RVA: 0x161F868 Offset: 0x161F868 VA: 0x161F868
	private void OnCurrentStepComplete() { }

	// RVA: 0x161F8CC Offset: 0x161F8CC VA: 0x161F8CC
	public void .ctor() { }
}
