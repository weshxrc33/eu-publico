// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class TCPMsgPacket // TypeDefIndex: 39128
{

	// Fields
	public const uint TCPMESSAGE_CMD_HEADER_SIZE = 1;
	public const uint TCPMESSAGE_LENGTH_HEADER_SIZE = 4;
	public const uint TCPMESSAGE_HEADER_SIZE = 5;
	public byte Cmd; // 0x10
	public byte Region; // 0x11
	public int Length; // 0x14
	public byte[] Data; // 0x18
	public object UnSerializedDataObject; // 0x20
	public AccessValidInfo accessValidInfo; // 0x28
	public string ServerAddr; // 0x30
	public int ServerPort; // 0x38
	public bool NeedWatermark; // 0x3C
	public bool WatermarkEnabled; // 0x3D
	public string WatermarkKey; // 0x40
	public uint SignTimestamp; // 0x48

	// Methods

	// RVA: 0x71EF268 Offset: 0x71EF268 VA: 0x71EF268
	public uint Unserialize(BinaryReader reader) { }

	// RVA: 0x71EF35C Offset: 0x71EF35C VA: 0x71EF35C
	public void Serialize(BinaryWriter writer) { }

	// RVA: 0x71EF7E8 Offset: 0x71EF7E8 VA: 0x71EF7E8
	public static bool IsHeartbeatPackage(int cmd) { }

	// RVA: 0x71EF5CC Offset: 0x71EF5CC VA: 0x71EF5CC
	public static bool IsInitPackage(int cmd) { }

	// RVA: 0x71EF7F8 Offset: 0x71EF7F8 VA: 0x71EF7F8
	public static byte GetInitPackageCmd() { }

	// RVA: 0x71EF5DC Offset: 0x71EF5DC VA: 0x71EF5DC
	public static uint CalcInitWatermark(string serverAddr, int serverPort, string key) { }

	// RVA: 0x71EF81C Offset: 0x71EF81C VA: 0x71EF81C
	public void .ctor() { }
}
