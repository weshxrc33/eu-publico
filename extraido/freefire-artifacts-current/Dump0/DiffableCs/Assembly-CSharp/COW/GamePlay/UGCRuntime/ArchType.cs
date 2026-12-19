// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class ArchType // TypeDefIndex: 38345
{

	// Fields
	private string id; // 0x10
	private List<long> buf; // 0x18

	// Methods

	// RVA: 0x6F81790 Offset: 0x6F81790 VA: 0x6F81790
	private void _RefreshID() { }

	// RVA: 0x6F81A04 Offset: 0x6F81A04 VA: 0x6F81A04
	private bool _CheckExist(int typeID) { }

	// RVA: 0x6F81B88 Offset: 0x6F81B88 VA: 0x6F81B88
	public ArchType Init(long[] typeIDs) { }

	// RVA: 0x6F81C8C Offset: 0x6F81C8C VA: 0x6F81C8C
	public long[] GetComponents() { }

	// RVA: 0x6F81D60 Offset: 0x6F81D60 VA: 0x6F81D60
	public ArchType Clone() { }

	// RVA: 0x6F81F64 Offset: 0x6F81F64 VA: 0x6F81F64 Slot: 3
	public override string ToString() { }

	[IDTag(0)]
	// RVA: 0x6F81FC4 Offset: 0x6F81FC4 VA: 0x6F81FC4
	public bool Has(long typeID) { }

	[IDTag(1)]
	// RVA: 0x6F82030 Offset: 0x6F82030 VA: 0x6F82030
	public bool Has(long[] typeIDs) { }

	[IDTag(0)]
	// RVA: 0x6F820EC Offset: 0x6F820EC VA: 0x6F820EC
	public bool Not(long typeID) { }

	[IDTag(1)]
	// RVA: 0x6F82160 Offset: 0x6F82160 VA: 0x6F82160
	public bool Not(long[] typeIDs) { }

	// RVA: 0x6F82220 Offset: 0x6F82220 VA: 0x6F82220
	public bool Any(long[] typeIDs) { }

	// RVA: 0x6F81ED8 Offset: 0x6F81ED8 VA: 0x6F81ED8
	public void .ctor() { }

	// RVA: 0x6F822F4 Offset: 0x6F822F4 VA: 0x6F822F4
	public string <>iFixBaseProxy_ToString() { }
}
