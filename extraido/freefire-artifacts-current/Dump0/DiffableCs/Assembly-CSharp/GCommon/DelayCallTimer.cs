// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class DelayCallTimer // TypeDefIndex: 39005
{

	// Fields
	protected Dictionary<uint, TimerAction> m_TimerActions; // 0x10
	protected List<uint> m_ExpiredTimerActions; // 0x18
	protected Dictionary<uint, Action> m_TimerActionsToBeCalled; // 0x20

	// Methods

	// RVA: 0x71AB4E0 Offset: 0x71AB4E0 VA: 0x71AB4E0
	public void UpdateTimer(float gameTime) { }

	// RVA: 0x71ABC1C Offset: 0x71ABC1C VA: 0x71ABC1C
	public uint DelayCall(uint delayCallID, float currentTime, float delayTime, Action action, bool isRepeated = false) { }

	// RVA: 0x71ABD9C Offset: 0x71ABD9C VA: 0x71ABD9C
	public void Clear() { }

	// RVA: 0x71ABDF0 Offset: 0x71ABDF0 VA: 0x71ABDF0
	public void ClearAllNoneRepeatedDelayCalls() { }

	// RVA: 0x71AC254 Offset: 0x71AC254 VA: 0x71AC254
	public bool ExistDelayCall(uint id) { }

	// RVA: 0x71AC2E8 Offset: 0x71AC2E8 VA: 0x71AC2E8
	public void CancelDelayCall(uint id) { }

	// RVA: 0x71AC3E4 Offset: 0x71AC3E4 VA: 0x71AC3E4
	public void ChangeDelayCallTime(uint id, float deltaTime) { }

	// RVA: 0x71AC484 Offset: 0x71AC484 VA: 0x71AC484
	public void MoveFrontDelayCall(uint id) { }

	// RVA: 0x71AC50C Offset: 0x71AC50C VA: 0x71AC50C
	public void .ctor() { }
}
