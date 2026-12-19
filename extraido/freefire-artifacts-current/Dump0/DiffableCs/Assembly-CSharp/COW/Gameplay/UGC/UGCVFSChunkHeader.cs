// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCVFSChunkHeader // TypeDefIndex: 33401
{

	// Fields
	public byte[] MagicNumber; // 0x10
	public uint DataChunkSize; // 0x18
	public long IndexChunkPosition; // 0x20
	public uint IndexChunkSize; // 0x28
	public long NextChunkPosition; // 0x30
	public static readonly byte[] IDX_MAGIC; // 0x0
	public long ChunkHeaderPosition; // 0x38

	// Properties
	public static uint HeaderSize { get; }
	public long DataChunkPosition { get; }

	// Methods

	// RVA: 0x592E8A4 Offset: 0x592E8A4 VA: 0x592E8A4
	public static uint get_HeaderSize() { }

	// RVA: 0x592E8F0 Offset: 0x592E8F0 VA: 0x592E8F0
	public long get_DataChunkPosition() { }

	// RVA: 0x592C3A4 Offset: 0x592C3A4 VA: 0x592C3A4
	public void .ctor() { }

	// RVA: 0x592C414 Offset: 0x592C414 VA: 0x592C414
	public void Serialize(UGCVFSBinarySerializer serializer) { }

	// RVA: 0x592E9E8 Offset: 0x592E9E8 VA: 0x592E9E8
	private static void .cctor() { }
}
