// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCBasePhase : IUGCPhase, IBridgingEntity // TypeDefIndex: 38507
{

	// Fields
	protected DCJIINBALOC m_EntityType; // 0x10
	protected string m_EntityID; // 0x18
	protected UGCRuntime m_UGCRuntime; // 0x20
	protected UGCLogicEntity m_LogicEntity; // 0x28
	protected int m_PhaseIndex; // 0x30
	protected Action m_OnTickEvent; // 0x38

	// Methods

	// RVA: 0x700FCBC Offset: 0x700FCBC VA: 0x700FCBC Slot: 10
	public int BridgingTypeID() { }

	// RVA: 0x700FD1C Offset: 0x700FD1C VA: 0x700FD1C Slot: 11
	public string UGCEntityID() { }

	// RVA: 0x700FD7C Offset: 0x700FD7C VA: 0x700FD7C
	public UGCLogicEntity ToUGCLogicEntity() { }

	// RVA: 0x700FDF4 Offset: 0x700FDF4 VA: 0x700FDF4 Slot: 15
	public virtual IUGCValue BridgingPropGetter(long bridgingProp) { }

	// RVA: 0x700FE5C Offset: 0x700FE5C VA: 0x700FE5C Slot: 16
	public virtual bool BridgingPropSetter(long bridgingProp, UGCSimpleValue value) { }

	// RVA: 0x700FEE0 Offset: 0x700FEE0 VA: 0x700FEE0 Slot: 17
	public virtual void OnLogicEntityCreated(string entityID) { }

	// RVA: 0x700FF50 Offset: 0x700FF50 VA: 0x700FF50 Slot: 18
	public virtual void OnStartPhase(int curTimeMs) { }

	// RVA: 0x70101F8 Offset: 0x70101F8 VA: 0x70101F8 Slot: 19
	public virtual void OnTick(int curTimeMs, out int switchPhaseIndex, out bool isKeepRun) { }

	// RVA: 0x70102A0 Offset: 0x70102A0 VA: 0x70102A0 Slot: 20
	public virtual void OnEndPhase(int curTimeMs) { }

	// RVA: 0x7010400 Offset: 0x7010400 VA: 0x7010400 Slot: 21
	public virtual int GetPhaseIndex() { }

	// RVA: 0x7010460 Offset: 0x7010460 VA: 0x7010460 Slot: 22
	public virtual int GetNextPhaseIndex() { }

	// RVA: 0x70104C0 Offset: 0x70104C0 VA: 0x70104C0
	public void .ctor() { }
}
