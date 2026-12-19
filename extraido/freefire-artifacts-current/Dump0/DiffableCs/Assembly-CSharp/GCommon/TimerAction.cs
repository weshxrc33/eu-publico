// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class TimerAction : Timer, IObjectPoolCallback // TypeDefIndex: 39004
{

	// Fields
	private Action m_Action; // 0x18
	private bool m_IsRepeated; // 0x20
	private float m_Duration; // 0x24
	private bool m_IsInPool; // 0x28

	// Methods

	// RVA: 0x71AB314 Offset: 0x71AB314 VA: 0x71AB314
	public void SetActionAt(float gameTime, float expiredTime, Action action, bool isRepeated) { }

	// RVA: 0x71AB360 Offset: 0x71AB360 VA: 0x71AB360
	public void ChangeExpireTime(float deltaExpiredTime) { }

	// RVA: 0x71AB370 Offset: 0x71AB370 VA: 0x71AB370
	public void MoveFront() { }

	// RVA: 0x71AB378 Offset: 0x71AB378 VA: 0x71AB378
	public bool IsRepeated() { }

	// RVA: 0x71AB380 Offset: 0x71AB380 VA: 0x71AB380
	public bool Update(float gameTime, uint actionId, Dictionary<uint, Action> timerActionsToBeCalled) { }

	// RVA: 0x71AB47C Offset: 0x71AB47C VA: 0x71AB47C Slot: 4
	public void OnAllocated() { }

	// RVA: 0x71AB484 Offset: 0x71AB484 VA: 0x71AB484 Slot: 5
	public void OnCollected() { }

	// RVA: 0x71AB4C8 Offset: 0x71AB4C8 VA: 0x71AB4C8 Slot: 6
	public bool IsInPool() { }

	// RVA: 0x71AB4D0 Offset: 0x71AB4D0 VA: 0x71AB4D0
	public void .ctor() { }
}
