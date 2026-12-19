// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ReplayData // TypeDefIndex: 13835
{

	// Fields
	public bool ForKillCam; // 0x10
	public float Time; // 0x14
	public byte SendOption; // 0x18
	public ushort Cmd; // 0x1A
	public ushort Length; // 0x1C
	public byte[] Data; // 0x20
	private static ReplayData.FloatToUint m_FloatToUint; // 0x0

	// Methods

	// RVA: 0x6B48AB0 Offset: 0x6B48AB0 VA: 0x6B48AB0
	public void Serialize(BinaryWriter writer) { }

	// RVA: 0x6B48C44 Offset: 0x6B48C44 VA: 0x6B48C44
	public void Deserialize(BinaryReader reader) { }

	// RVA: 0x6B48DC8 Offset: 0x6B48DC8 VA: 0x6B48DC8
	public static bool TryDeserialize(BinaryReader reader, ref ReplayData replayData) { }

	// RVA: 0x6B49188 Offset: 0x6B49188 VA: 0x6B49188
	public ReplayData Clone() { }

	// RVA: 0x6B492E0 Offset: 0x6B492E0 VA: 0x6B492E0
	public void CopyFrom(UDPMsgPacket packet) { }

	// RVA: 0x6B49364 Offset: 0x6B49364 VA: 0x6B49364
	public void DeepCopyFrom(UDPMsgPacket packet) { }

	// RVA: 0x6B494B0 Offset: 0x6B494B0 VA: 0x6B494B0
	public void InitBuffer(uint bufferLength) { }

	// RVA: 0x6B49558 Offset: 0x6B49558 VA: 0x6B49558
	public static UDPMsgPacket op_Implicit(ReplayData replay) { }

	// RVA: 0x6B492D8 Offset: 0x6B492D8 VA: 0x6B492D8
	public void .ctor() { }

	// RVA: 0x6B49628 Offset: 0x6B49628 VA: 0x6B49628
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct FloatToUint // TypeDefIndex: 13834
{

	// Fields
	public float fVal; // 0x0
	public uint uVal; // 0x0
}
