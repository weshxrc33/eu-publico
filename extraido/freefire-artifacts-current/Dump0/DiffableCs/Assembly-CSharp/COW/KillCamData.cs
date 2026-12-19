// Dll : Assembly-CSharp.dll
// Namespace: COW
public class KillCamData // TypeDefIndex: 13674
{

	// Fields
	public int Time; // 0x10
	public ushort Cmd; // 0x14
	public ushort Length; // 0x16
	public byte SendOption; // 0x18
	public byte[] Data; // 0x20

	// Methods

	// RVA: 0x65E2184 Offset: 0x65E2184 VA: 0x65E2184
	public void Deserialize(BinaryReader reader) { }

	// RVA: 0x65E229C Offset: 0x65E229C VA: 0x65E229C
	public KillCamData Clone() { }

	// RVA: 0x65E23EC Offset: 0x65E23EC VA: 0x65E23EC
	public static UDPMsgPacket op_Implicit(KillCamData replay) { }

	// RVA: 0x65E24BC Offset: 0x65E24BC VA: 0x65E24BC
	public void SerializeTo(List<byte> list) { }

	// RVA: 0x65E29D0 Offset: 0x65E29D0 VA: 0x65E29D0
	private static int ReadInt32(List<byte> list, int p) { }

	// RVA: 0x65E2AC8 Offset: 0x65E2AC8 VA: 0x65E2AC8
	private static ushort ReadUInt16(List<byte> list, int p) { }

	// RVA: 0x65E2B84 Offset: 0x65E2B84 VA: 0x65E2B84
	private static int ReadLength(List<byte> list, int len, int p) { }

	// RVA: 0x65E2C20 Offset: 0x65E2C20 VA: 0x65E2C20
	public static int ReadDataSize(List<byte> list, int len, int p) { }

	// RVA: 0x65E2D0C Offset: 0x65E2D0C VA: 0x65E2D0C
	public bool DeserializeTimeOnly(List<byte> list, int len, ref int p) { }

	// RVA: 0x65E2DD4 Offset: 0x65E2DD4 VA: 0x65E2DD4
	public bool DeserializeCmdOnly(List<byte> list, int len, ref int p) { }

	// RVA: 0x65E2E98 Offset: 0x65E2E98 VA: 0x65E2E98
	public bool DeserializeNoBytes(List<byte> list, int len, ref int p) { }

	// RVA: 0x65E23E4 Offset: 0x65E23E4 VA: 0x65E23E4
	public void .ctor() { }
}
