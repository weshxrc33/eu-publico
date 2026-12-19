// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public static class UGCProfilerDataIO // TypeDefIndex: 38235
{

	// Fields
	private const string CSV_HEADER = "FrameIndex,TimeOffsetMs,SampleIndex,ParentIndex,Depth,Name,CallCount,TotalMs,TotalMemoryDelta,CodeID";
	private const string FRAME_SUMMARY_CSV_HEADER = "SampleIndex,EditorTime,Total,ProfilerFrameIndex,ProfilerCpuMs,GcAllocatedBytes,ProfilerMemoryDelta,TotalUsedBytes,AddEntityCount,RemoveEntityCount,DrawCallCount,TriangleCount,PhysicsCostMs,EffectCount,ParticleCount,GraphCount,RuleCount,FunctionCount,EventCount,DirtyEntityCount,DirtyPropertyCount,SyncBatchCount,HotSampleName,HotSampleCodeID,HotSampleMs,NetworkSyncKB,UnityFrameCount";
	private const int CsvBatchChars = 32768;

	// Methods

	// RVA: 0x6EE6B58 Offset: 0x6EE6B58 VA: 0x6EE6B58
	public static void ExportToCSV(string filePath, List<ProfilerFrame> frames) { }

	// RVA: 0x6EE6DB8 Offset: 0x6EE6DB8 VA: 0x6EE6DB8
	public static UGCProfilerCsvWriteTiming WriteSamplesCsv(string filePath, ProfilerFrame[] frames, int count) { }

	// RVA: 0x6EE751C Offset: 0x6EE751C VA: 0x6EE751C
	public static void PublishTempFile(string tempPath, string finalPath) { }

	// RVA: 0x6EE7610 Offset: 0x6EE7610 VA: 0x6EE7610
	public static void DeleteQuiet(string path) { }

	// RVA: 0x6EE6BF0 Offset: 0x6EE6BF0 VA: 0x6EE6BF0
	private static void CopyFrames(List<ProfilerFrame> frames, out ProfilerFrame[] buffer, out int count) { }

	// RVA: 0x6EE6FF0 Offset: 0x6EE6FF0 VA: 0x6EE6FF0
	private static UGCProfilerCsvWriteTiming WriteCsvFile(string filePath, UGCProfilerDataIO.CsvWriteCallback write) { }

	// RVA: 0x6EE78D8 Offset: 0x6EE78D8 VA: 0x6EE78D8
	public static List<ProfilerFrame> ImportFromCSV(string filePath) { }

	// RVA: 0x6EE861C Offset: 0x6EE861C VA: 0x6EE861C
	private static string EscapeCSV(string field) { }

	// RVA: 0x6EE8074 Offset: 0x6EE8074 VA: 0x6EE8074
	private static string[] ParseCSVLine(string line) { }

	// RVA: 0x6EE8740 Offset: 0x6EE8740 VA: 0x6EE8740
	private static string FormatFloat(float value, string format) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class CsvBatchSession // TypeDefIndex: 38232
{

	// Fields
	public StreamWriter writer; // 0x10
	public StringBuilder batch; // 0x18
	public Stopwatch serializeWatch; // 0x20
	public Stopwatch writeWatch; // 0x28
	private bool serializing; // 0x30

	// Methods

	// RVA: 0x6EE8814 Offset: 0x6EE8814 VA: 0x6EE8814
	public void BeginSerialize() { }

	// RVA: 0x6EE771C Offset: 0x6EE771C VA: 0x6EE771C
	public void EndSerialize() { }

	// RVA: 0x6EE8884 Offset: 0x6EE8884 VA: 0x6EE8884
	public void FlushIfNeeded() { }

	// RVA: 0x6EE7798 Offset: 0x6EE7798 VA: 0x6EE7798
	public void FlushBatch() { }

	// RVA: 0x6EE7714 Offset: 0x6EE7714 VA: 0x6EE7714
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class CsvWriteCallback : MulticastDelegate // TypeDefIndex: 38233
{

	// Methods

	// RVA: 0x6EE6F3C Offset: 0x6EE6F3C VA: 0x6EE6F3C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6EE898C Offset: 0x6EE898C VA: 0x6EE898C Slot: 13
	public virtual void Invoke(UGCProfilerDataIO.CsvBatchSession session);

	// RVA: 0x6EE89A0 Offset: 0x6EE89A0 VA: 0x6EE89A0 Slot: 14
	public virtual IAsyncResult BeginInvoke(UGCProfilerDataIO.CsvBatchSession session, AsyncCallback callback, object object);

	// RVA: 0x6EE89F0 Offset: 0x6EE89F0 VA: 0x6EE89F0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 38234
{

	// Fields
	public ProfilerFrame[] frames; // 0x10
	public int count; // 0x18

	// Methods

	// RVA: 0x6EE6F34 Offset: 0x6EE6F34 VA: 0x6EE6F34
	public void .ctor() { }

	// RVA: 0x6EE89FC Offset: 0x6EE89FC VA: 0x6EE89FC
	internal void <WriteSamplesCsv>b__0(UGCProfilerDataIO.CsvBatchSession session) { }
}
