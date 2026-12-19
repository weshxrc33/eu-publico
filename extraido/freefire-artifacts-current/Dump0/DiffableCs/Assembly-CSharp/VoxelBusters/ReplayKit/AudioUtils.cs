// Dll : Assembly-CSharp.dll
// Namespace: VoxelBusters.ReplayKit
public static class AudioUtils // TypeDefIndex: 1003
{

	// Fields
	private static AudioData current_data; // 0x0
	private static Queue<AudioData> audio_pools; // 0x8
	private static Queue<AudioData> audio_datas; // 0x10

	// Methods

	// RVA: 0x17C3FE4 Offset: 0x17C3FE4 VA: 0x17C3FE4
	public static void Reset() { }

	// RVA: 0x17C40E8 Offset: 0x17C40E8 VA: 0x17C40E8
	private static AudioData GetEmptyAudioData() { }

	// RVA: 0x17C4240 Offset: 0x17C4240 VA: 0x17C4240
	public static void CollectAudioData(AudioData data) { }

	// RVA: 0x17C42D8 Offset: 0x17C42D8 VA: 0x17C42D8
	public static void WriteData(float[] data) { }

	// RVA: 0x17C4478 Offset: 0x17C4478 VA: 0x17C4478
	public static bool Empty() { }

	// RVA: 0x17C450C Offset: 0x17C450C VA: 0x17C450C
	public static AudioData Dequeue() { }

	// RVA: 0x17C45A0 Offset: 0x17C45A0 VA: 0x17C45A0
	public static float[] GetCurrentLastData() { }

	// RVA: 0x17C4738 Offset: 0x17C4738 VA: 0x17C4738
	private static void .cctor() { }
}
