// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class SerializationHeaderRecord // TypeDefIndex: 40784
{

	// Fields
	internal int binaryFormatterMajorVersion; // 0x10
	internal int binaryFormatterMinorVersion; // 0x14
	internal BinaryHeaderEnum binaryHeaderEnum; // 0x18
	internal int topId; // 0x1C
	internal int headerId; // 0x20
	internal int majorVersion; // 0x24
	internal int minorVersion; // 0x28

	// Methods

	// RVA: 0x8A3DBB8 Offset: 0x8A3DBB8 VA: 0x8A3DBB8
	internal void .ctor() { }

	// RVA: 0x8A3DBC8 Offset: 0x8A3DBC8 VA: 0x8A3DBC8
	internal void .ctor(BinaryHeaderEnum binaryHeaderEnum, int topId, int headerId, int majorVersion, int minorVersion) { }

	// RVA: 0x8A3DC24 Offset: 0x8A3DC24 VA: 0x8A3DC24 Slot: 4
	public void Write(__BinaryWriter sout) { }

	// RVA: 0x8A3DD30 Offset: 0x8A3DD30 VA: 0x8A3DD30
	private static int GetInt32(byte[] buffer, int index) { }

	// RVA: 0x8A3DD9C Offset: 0x8A3DD9C VA: 0x8A3DD9C Slot: 5
	public void Read(__BinaryParser input) { }

	// RVA: 0x8A3DF38 Offset: 0x8A3DF38 VA: 0x8A3DF38
	public void Dump() { }
}
