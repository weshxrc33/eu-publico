// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class PRIDataPool : ReplicationDataPool, IPRIDataPool, IRepDataPool // TypeDefIndex: 39114
{

	// Fields
	protected ReplicationEntity m_Owner; // 0x28
	protected LReplicationEntity m_LOwner; // 0x30
	protected uint m_ReplicationID; // 0x38

	// Methods

	// RVA: 0x71EACBC Offset: 0x71EACBC VA: 0x71EACBC
	public void .ctor(ReplicationEntity owner, uint repID, int maxVarCount) { }

	// RVA: 0x71EAD5C Offset: 0x71EAD5C VA: 0x71EAD5C
	public void .ctor(LReplicationEntity owner, uint repID, int maxVarCount) { }

	// RVA: 0x71EADFC Offset: 0x71EADFC VA: 0x71EADFC Slot: 48
	public uint GetReplicationID() { }
}
