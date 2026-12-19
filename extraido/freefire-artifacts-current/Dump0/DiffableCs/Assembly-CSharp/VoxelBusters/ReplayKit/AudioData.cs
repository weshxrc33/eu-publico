// Dll : Assembly-CSharp.dll
// Namespace: VoxelBusters.ReplayKit
public class AudioData // TypeDefIndex: 1002
{

	// Fields
	public const int AUDIO_MAX_COUNT = 2048;
	private float[] mBuffers; // 0x10
	private int mLength; // 0x18

	// Properties
	public int Count { get; }

	// Methods

	// RVA: 0x17C3DE4 Offset: 0x17C3DE4 VA: 0x17C3DE4
	public void Reset() { }

	// RVA: 0x17C3DEC Offset: 0x17C3DEC VA: 0x17C3DEC
	public bool Full() { }

	// RVA: 0x17C3DFC Offset: 0x17C3DFC VA: 0x17C3DFC
	public bool Empty() { }

	// RVA: 0x17C3E0C Offset: 0x17C3E0C VA: 0x17C3E0C
	public int get_Count() { }

	// RVA: 0x17C3E14 Offset: 0x17C3E14 VA: 0x17C3E14
	public int Write(float[] datas, int offest) { }

	// RVA: 0x17C3ECC Offset: 0x17C3ECC VA: 0x17C3ECC
	public int Read(float[] datas, int offest) { }

	// RVA: 0x17C3F74 Offset: 0x17C3F74 VA: 0x17C3F74
	public void .ctor() { }
}
