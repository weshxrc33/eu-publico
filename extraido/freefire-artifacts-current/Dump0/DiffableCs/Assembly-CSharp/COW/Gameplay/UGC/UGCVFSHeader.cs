// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCVFSHeader // TypeDefIndex: 33400
{

	// Fields
	public byte[] MagicNumber; // 0x10
	public ushort Version; // 0x18
	public ushort MiscInfo; // 0x1A
	public long FirstIndexChunkPosition; // 0x20
	public long EmptySpacePosition; // 0x28
	public byte[] Reserved; // 0x30
	public static readonly byte[] VFS_MAGIC; // 0x0
	public static readonly byte[] VFS_MAGIC_END; // 0x8
	public const ushort CURRENT_VERSION = 1;

	// Properties
	public static uint HeaderSize { get; }

	// Methods

	// RVA: 0x592C914 Offset: 0x592C914 VA: 0x592C914
	public static uint get_HeaderSize() { }

	// RVA: 0x592BD80 Offset: 0x592BD80 VA: 0x592BD80
	public void .ctor() { }

	// RVA: 0x592BF1C Offset: 0x592BF1C VA: 0x592BF1C
	public void Serialize(UGCVFSBinarySerializer serializer) { }

	// RVA: 0x592E7BC Offset: 0x592E7BC VA: 0x592E7BC
	private static void .cctor() { }
}
