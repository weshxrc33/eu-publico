// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class StackVarsMem : IUGCObjectPoolItem // TypeDefIndex: 38267
{

	// Fields
	public QuickObjectPoolMap objPoolMgr; // 0x10
	public ScriptScope scope; // 0x18
	public Dictionary<string, int> name2Index; // 0x20
	public List<StackVar> items; // 0x28
	public int topLayer; // 0x30
	public string lastKey; // 0x38
	public StackVar lastItem; // 0x40

	// Methods

	// RVA: 0x6F366F0 Offset: 0x6F366F0 VA: 0x6F366F0
	public StackVarsMem Create(QuickObjectPoolMap quickObjectPoolMap, ScriptScope scope) { }

	// RVA: 0x6F3DEE8 Offset: 0x6F3DEE8 VA: 0x6F3DEE8 Slot: 4
	public void Reset() { }

	// RVA: 0x6F3E144 Offset: 0x6F3E144 VA: 0x6F3E144
	public void ReverseIterator(Func<int, StackVar, IteratorResultType> delegateFunc) { }

	// RVA: 0x6F38624 Offset: 0x6F38624 VA: 0x6F38624
	public StackVar AddVarBool(long typeID, string varName, bool varValue) { }

	// RVA: 0x6F389F0 Offset: 0x6F389F0 VA: 0x6F389F0
	public StackVar AddVarInt(long typeID, string varName, int varValue) { }

	// RVA: 0x6F38DBC Offset: 0x6F38DBC VA: 0x6F38DBC
	public StackVar AddVarInt64(long typeID, string varName, long varValue) { }

	// RVA: 0x6F39190 Offset: 0x6F39190 VA: 0x6F39190
	public StackVar AddVarFloat(long typeID, string varName, float varValue) { }

	// RVA: 0x6F39570 Offset: 0x6F39570 VA: 0x6F39570
	public StackVar AddVarInterface(StackContext upStack, long typeID, string varName, object varValue, byte option) { }

	// RVA: 0x6F37DC8 Offset: 0x6F37DC8 VA: 0x6F37DC8
	public StackVar AddVar(StackContext upStack, long typeID, string varName, UGCSimpleValue varValue, byte options) { }

	// RVA: 0x6F3E254 Offset: 0x6F3E254 VA: 0x6F3E254
	public bool Exist(string key) { }

	// RVA: 0x6F39814 Offset: 0x6F39814 VA: 0x6F39814
	public Tuple2<StackVar, bool> TryGet(string key) { }

	// RVA: 0x6F3E2EC Offset: 0x6F3E2EC VA: 0x6F3E2EC
	public StackVar Get(string key) { }

	// RVA: 0x6F39BE4 Offset: 0x6F39BE4 VA: 0x6F39BE4
	public Tuple2<StackVar, bool> TryGetByIndex(int index) { }

	// RVA: 0x6F37994 Offset: 0x6F37994 VA: 0x6F37994
	public void PushStack() { }

	// RVA: 0x6F37ACC Offset: 0x6F37ACC VA: 0x6F37ACC
	public void PopStack() { }

	// RVA: 0x6F3E404 Offset: 0x6F3E404 VA: 0x6F3E404
	private void _DelRange(int startIndex) { }

	// RVA: 0x6F3E384 Offset: 0x6F3E384 VA: 0x6F3E384
	public int Length() { }

	// RVA: 0x6F3E5D4 Offset: 0x6F3E5D4 VA: 0x6F3E5D4
	public void .ctor() { }
}
