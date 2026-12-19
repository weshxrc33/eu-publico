// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class ProfilerSample // TypeDefIndex: 38242
{

	// Fields
	public string name; // 0x10
	public int parentIndex; // 0x18
	public int depth; // 0x1C
	public int callCount; // 0x20
	public long totalTicks; // 0x28
	public long totalMemoryDelta; // 0x30
	public string codeID; // 0x38
	public List<ProfilerSampleCodeInfo> codeData; // 0x40

	// Properties
	public float TotalMs { get; }
	public float AvgMs { get; }

	// Methods

	// RVA: 0x6EE8560 Offset: 0x6EE8560 VA: 0x6EE8560
	public float get_TotalMs() { }

	// RVA: 0x6EE9144 Offset: 0x6EE9144 VA: 0x6EE9144
	public float get_AvgMs() { }

	// RVA: 0x6EE91D0 Offset: 0x6EE91D0 VA: 0x6EE91D0
	public void Reset(string sampleName, int parent, int sampleDepth, string codeID) { }

	// RVA: 0x6EE8558 Offset: 0x6EE8558 VA: 0x6EE8558
	public void .ctor() { }
}
