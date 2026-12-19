// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class PRIDataPoolUnsafe : ReplicationDataPoolUnsafe, IPRIDataPool, IRepDataPool // TypeDefIndex: 39118
{

	// Fields
	protected ReplicationEntity m_Owner; // 0x70
	protected LReplicationEntity m_LOwner; // 0x78
	protected uint m_ReplicationID; // 0x80

	// Methods

	// RVA: 0x71EE9A4 Offset: 0x71EE9A4 VA: 0x71EE9A4
	public void .ctor(ReplicationEntity owner, uint repID, int maxVarCount) { }

	// RVA: 0x71EE9EC Offset: 0x71EE9EC VA: 0x71EE9EC
	public void .ctor(LReplicationEntity owner, uint repID, int maxVarCount) { }

	// RVA: 0x71EEA34 Offset: 0x71EEA34 VA: 0x71EEA34 Slot: 48
	public uint GetReplicationID() { }
}
