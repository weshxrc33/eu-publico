// Dll : Assembly-CSharp.dll
// Namespace: TsiU
internal class TDiscreteEventSystem // TypeDefIndex: 2589
{

	// Fields
	private LinkedList<TDiscreteEvent> _events; // 0x10

	// Methods

	// RVA: 0x241CE78 Offset: 0x241CE78 VA: 0x241CE78
	public void .ctor() { }

	// RVA: 0x241CF04 Offset: 0x241CF04 VA: 0x241CF04
	public void Clear() { }

	// RVA: 0x241CF58 Offset: 0x241CF58 VA: 0x241CF58
	public void ClearAfter(TTimeAbs gameTime) { }

	// RVA: 0x241D018 Offset: 0x241D018 VA: 0x241D018
	public EDiscreteEventSystemState Process(TTimeAbs gameTime, TAny workingData) { }

	// RVA: 0x241D10C Offset: 0x241D10C VA: 0x241D10C
	public bool PushEvent(TTimeAbs occurredTime, TDiscreteEvent.DiscreteEventAction action, int priority = 0) { }

	// RVA: 0x241D298 Offset: 0x241D298 VA: 0x241D298
	public bool PushEvent(TTimeAbs currentTime, TTimeRel timeAfter, TDiscreteEvent.DiscreteEventAction action, int priority = 0) { }
}
