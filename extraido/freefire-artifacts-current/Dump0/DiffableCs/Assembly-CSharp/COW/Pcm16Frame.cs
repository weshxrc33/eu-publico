// Dll : Assembly-CSharp.dll
// Namespace: COW
[IsReadOnly]
public struct Pcm16Frame // TypeDefIndex: 14334
{

	// Fields
	public readonly short[] Samples; // 0x0
	public readonly int SampleCount; // 0x8
	public readonly int Channels; // 0xC
	public readonly int SampleRate; // 0x10
	public readonly int StreamVersion; // 0x14
	public readonly long FirstSampleFrame; // 0x18
	public readonly double DspTime; // 0x20

	// Properties
	public int ByteCount { get; }
	public int FramesPerChannel { get; }

	// Methods

	// RVA: 0x15ADDC4 Offset: 0x15ADDC4 VA: 0x15ADDC4
	public int get_ByteCount() { }

	// RVA: 0x15ADE7C Offset: 0x15ADE7C VA: 0x15ADE7C
	public int get_FramesPerChannel() { }

	// RVA: 0x15A9C2C Offset: 0x15A9C2C VA: 0x15A9C2C
	public void .ctor(short[] samples, int count, int channels, int rate, int version, long firstSampleFrame, double dspTime) { }
}
