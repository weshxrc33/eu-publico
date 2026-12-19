// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCVFSMemory : UGCVFSBase // TypeDefIndex: 33416
{

	// Fields
	private byte[] _data; // 0x68

	// Methods

	// RVA: 0x59396B0 Offset: 0x59396B0 VA: 0x59396B0
	public void .ctor(byte[] data) { }

	// RVA: 0x593974C Offset: 0x593974C VA: 0x593974C
	public bool Load() { }

	// RVA: 0x5939A68 Offset: 0x5939A68 VA: 0x5939A68 Slot: 5
	protected override string GetDataIdentifier() { }

	// RVA: 0x5939AF0 Offset: 0x5939AF0 VA: 0x5939AF0 Slot: 6
	protected override void ReadHeader() { }

	// RVA: 0x5939C50 Offset: 0x5939C50 VA: 0x5939C50 Slot: 7
	protected override UGCVFSIndexChunk ReadIndexChunk(long position) { }

	// RVA: 0x5939F6C Offset: 0x5939F6C VA: 0x5939F6C Slot: 8
	protected override bool WriteDataToFile(long position, byte[] data, int offsetData = 0, int lengthData = -1) { }

	// RVA: 0x593A078 Offset: 0x593A078 VA: 0x593A078 Slot: 9
	protected override long GetEndOfFilePosition() { }

	// RVA: 0x593A0F0 Offset: 0x593A0F0 VA: 0x593A0F0 Slot: 10
	protected override bool WriteVFSHeader() { }

	// RVA: 0x593A21C Offset: 0x593A21C VA: 0x593A21C Slot: 20
	protected override void ReadResourceDataAsync(UGCVFSFileBaseInfo resourceInfo, Action<byte[], Exception> callback) { }

	// RVA: 0x593A658 Offset: 0x593A658 VA: 0x593A658 Slot: 21
	protected override byte[] ReadResourceData(UGCVFSFileBaseInfo resourceInfo) { }

	// RVA: 0x593A794 Offset: 0x593A794 VA: 0x593A794 Slot: 23
	protected override void Dispose(bool disposing) { }

	// RVA: 0x593A820 Offset: 0x593A820 VA: 0x593A820
	public void <>iFixBaseProxy_Dispose(bool P0) { }
}
