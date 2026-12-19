// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCVFSFileBaseInfo // TypeDefIndex: 33402
{

	// Fields
	public string _UUID; // 0x10
	public uint Type; // 0x18
	public UGCVFSFileFlags Flags; // 0x1C
	public long Position; // 0x20
	public uint Length; // 0x28
	public int UnZipLength; // 0x2C
	public uint SpaceLength; // 0x30
	public string _Path; // 0x38
	public UGCVFSIndexChunk CacheOwnerChunk; // 0x40
	public uint CacheUUIDBytes; // 0x48
	public uint CachePathBytes; // 0x4C
	[CompilerGenerated]
	private byte[] <Data>k__BackingField; // 0x50

	// Properties
	public string UUID { get; set; }
	public string Path { get; set; }
	public static int PathMaxLength { get; }
	public uint NeedSpace { get; }
	public byte[] Data { get; set; }
	public bool IsDeleted { get; set; }
	public bool IsCompressed { get; }

	// Methods

	// RVA: 0x592B07C Offset: 0x592B07C VA: 0x592B07C
	public string get_UUID() { }

	// RVA: 0x592AF20 Offset: 0x592AF20 VA: 0x592AF20
	public void set_UUID(string value) { }

	// RVA: 0x592A0D0 Offset: 0x592A0D0 VA: 0x592A0D0
	public string get_Path() { }

	// RVA: 0x592B00C Offset: 0x592B00C VA: 0x592B00C
	public void set_Path(string value) { }

	// RVA: 0x592EA84 Offset: 0x592EA84 VA: 0x592EA84
	public static int get_PathMaxLength() { }

	// RVA: 0x592EAD0 Offset: 0x592EAD0 VA: 0x592EAD0
	public uint get_NeedSpace() { }

	// RVA: 0x592EB38 Offset: 0x592EB38 VA: 0x592EB38
	public void CopyFrom(UGCVFSFileBaseInfo other) { }

	[CompilerGenerated]
	// RVA: 0x592EC88 Offset: 0x592EC88 VA: 0x592EC88
	public byte[] get_Data() { }

	[CompilerGenerated]
	// RVA: 0x592EC90 Offset: 0x592EC90 VA: 0x592EC90
	public void set_Data(byte[] value) { }

	// RVA: 0x59294C4 Offset: 0x59294C4 VA: 0x59294C4
	public bool get_IsDeleted() { }

	// RVA: 0x592EC98 Offset: 0x592EC98 VA: 0x592EC98
	public void set_IsDeleted(bool value) { }

	// RVA: 0x5929004 Offset: 0x5929004 VA: 0x5929004
	public bool get_IsCompressed() { }

	// RVA: 0x592A424 Offset: 0x592A424 VA: 0x592A424
	public void RefreshUUIDPathBytes() { }

	// RVA: 0x592AE4C Offset: 0x592AE4C VA: 0x592AE4C
	public void .ctor() { }

	// RVA: 0x592ED20 Offset: 0x592ED20 VA: 0x592ED20
	public void Serialize(UGCVFSBinarySerializer serializer) { }
}
