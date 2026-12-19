// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip.Compression.Streams
public class OutputWindow // TypeDefIndex: 1235
{

	// Fields
	private const int WindowSize = 32768;
	private const int WindowMask = 32767;
	private byte[] window; // 0x10
	private int windowEnd; // 0x18
	private int windowFilled; // 0x1C

	// Methods

	// RVA: 0x1CD84FC Offset: 0x1CD84FC VA: 0x1CD84FC
	public void Write(int value) { }

	// RVA: 0x1CDE144 Offset: 0x1CDE144 VA: 0x1CDE144
	private void SlowRepeat(int repStart, int length, int distance) { }

	// RVA: 0x1CD87B8 Offset: 0x1CD87B8 VA: 0x1CD87B8
	public void Repeat(int length, int distance) { }

	// RVA: 0x1CD9178 Offset: 0x1CD9178 VA: 0x1CD9178
	public int CopyStored(StreamManipulator input, int length) { }

	// RVA: 0x1CD9F48 Offset: 0x1CD9F48 VA: 0x1CD9F48
	public void CopyDict(byte[] dictionary, int offset, int length) { }

	// RVA: 0x1CD84EC Offset: 0x1CD84EC VA: 0x1CD84EC
	public int GetFreeSpace() { }

	// RVA: 0x1CDE380 Offset: 0x1CDE380 VA: 0x1CDE380
	public int GetAvailable() { }

	// RVA: 0x1CDA590 Offset: 0x1CDA590 VA: 0x1CDA590
	public int CopyOutput(byte[] output, int offset, int len) { }

	// RVA: 0x1CD7C60 Offset: 0x1CD7C60 VA: 0x1CD7C60
	public void Reset() { }

	// RVA: 0x1CD7B54 Offset: 0x1CD7B54 VA: 0x1CD7B54
	public void .ctor() { }
}
