// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public sealed class FastBinaryWriter // TypeDefIndex: 39031
{

	// Fields
	private static ulong Normal_Byte_Count; // 0x0
	private static ulong Fast_Byte_Count; // 0x8
	private Stream _stream; // 0x10
	private byte[] _ioBuffer; // 0x18
	private int _ioIndex; // 0x20
	public static bool OptWriteFloat; // 0x10
	private FastBinaryWriter.FloatToUint m_FloatToUint; // 0x24

	// Methods

	// RVA: 0x71B4778 Offset: 0x71B4778 VA: 0x71B4778
	public static void LogProtoWriteByteCount() { }

	// RVA: 0x71B491C Offset: 0x71B491C VA: 0x71B491C
	public void .ctor(Stream s) { }

	// RVA: 0x71B49A8 Offset: 0x71B49A8 VA: 0x71B49A8
	private void DemandSpace(int required) { }

	// RVA: 0x71B4A2C Offset: 0x71B4A2C VA: 0x71B4A2C
	public void Flush() { }

	// RVA: 0x71B4A98 Offset: 0x71B4A98 VA: 0x71B4A98
	internal ulong Zig(long value) { }

	// RVA: 0x71B4AA4 Offset: 0x71B4AA4 VA: 0x71B4AA4
	public void Write(int value) { }

	// RVA: 0x71B5570 Offset: 0x71B5570 VA: 0x71B5570
	public void Write(uint value) { }

	// RVA: 0x71B55E0 Offset: 0x71B55E0 VA: 0x71B55E0
	public void Write(long value) { }

	// RVA: 0x71B5654 Offset: 0x71B5654 VA: 0x71B5654
	public void Write(ulong value) { }

	// RVA: 0x71B56C4 Offset: 0x71B56C4 VA: 0x71B56C4
	public void Write(byte[] data) { }

	// RVA: 0x71B580C Offset: 0x71B580C VA: 0x71B580C
	public void Write(float value) { }

	// RVA: 0x71B58E8 Offset: 0x71B58E8 VA: 0x71B58E8
	public void Write(short value) { }

	// RVA: 0x71B5960 Offset: 0x71B5960 VA: 0x71B5960
	public void Write(ushort value) { }

	// RVA: 0x71B59D0 Offset: 0x71B59D0 VA: 0x71B59D0
	public void Write(bool value) { }

	// RVA: 0x71B5A64 Offset: 0x71B5A64 VA: 0x71B5A64
	public void Write(byte value) { }

	// RVA: 0x71B5AE0 Offset: 0x71B5AE0 VA: 0x71B5AE0
	public void Write(sbyte value) { }

	// RVA: 0x71B4B1C Offset: 0x71B4B1C VA: 0x71B4B1C
	private void AppendVarint(ulong v) { }

	// RVA: 0x71B5B60 Offset: 0x71B5B60 VA: 0x71B5B60
	public void WriteFix(int value) { }

	// RVA: 0x71B5CA8 Offset: 0x71B5CA8 VA: 0x71B5CA8
	public void WriteFix(uint value) { }

	// RVA: 0x71B5CAC Offset: 0x71B5CAC VA: 0x71B5CAC
	public void WriteFix(long value) { }

	// RVA: 0x71B5EA4 Offset: 0x71B5EA4 VA: 0x71B5EA4
	public void WriteFix(ulong value) { }

	// RVA: 0x71B5A50 Offset: 0x71B5A50 VA: 0x71B5A50
	public void WriteFix(bool value) { }

	// RVA: 0x71B5750 Offset: 0x71B5750 VA: 0x71B5750
	public void WriteFix(byte[] data) { }

	// RVA: 0x71B5F68 Offset: 0x71B5F68 VA: 0x71B5F68
	public void WriteFix(float value) { }

	// RVA: 0x71B5FA0 Offset: 0x71B5FA0 VA: 0x71B5FA0
	public void WriteFix(short value) { }

	// RVA: 0x71B6094 Offset: 0x71B6094 VA: 0x71B6094
	public void WriteFix(ushort value) { }

	// RVA: 0x71B5ADC Offset: 0x71B5ADC VA: 0x71B5ADC
	public void WriteFix(byte value) { }

	// RVA: 0x71B5B58 Offset: 0x71B5B58 VA: 0x71B5B58
	public void WriteFix(sbyte value) { }

	// RVA: 0x71B5CB0 Offset: 0x71B5CB0 VA: 0x71B5CB0
	private void WriteFixU64(ulong value) { }

	// RVA: 0x71B5B64 Offset: 0x71B5B64 VA: 0x71B5B64
	private void WriteFixU32(uint value) { }

	// RVA: 0x71B5FA8 Offset: 0x71B5FA8 VA: 0x71B5FA8
	private void WriteFixU16(ushort value) { }

	// RVA: 0x71B5EA8 Offset: 0x71B5EA8 VA: 0x71B5EA8
	private void WriteFixU8(byte value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct FloatToUint // TypeDefIndex: 39030
{

	// Fields
	public float fVal; // 0x0
	public uint uVal; // 0x0
}
