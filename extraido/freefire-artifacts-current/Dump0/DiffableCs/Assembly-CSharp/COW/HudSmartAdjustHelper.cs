// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HudSmartAdjustHelper // TypeDefIndex: 24357
{

	// Fields
	private const string LOG_TAG = "[HudSmartAdjust]";
	private const int MAX_MEMORY_LEVEL = 2;
	private MonoBehaviour m_Host; // 0x10
	private HudSmartAdjustHelper.FindHudItemDelegate m_FindHudItem; // 0x18
	private HudSmartAdjustHelper.ApplyHudPositionDelegate m_OnPositionApplied; // 0x20
	private HudSmartAdjustHelper.GetSavedHudLocalPositionDelegate m_GetSavedLocalPosition; // 0x28
	private int m_PresetIndex; // 0x30
	private KMeansClustering.ClusterResult m_ClusterResult; // 0x38
	private bool m_ShowClusters; // 0x40
	private bool m_ShowFittedCenters; // 0x41
	private int m_ClusterCount; // 0x44
	private List<GlobalClickRecorder.ClickRecord> m_FilteredRecords; // 0x48
	private List<GlobalClickRecorder.ClickRecord> m_DisplayRecords; // 0x50
	private List<HudClickCollectionInfo> m_HudCollectionInfos; // 0x58
	private List<float> m_CentroidRadii; // 0x60
	private bool m_EnableNoiseFiltering; // 0x68
	private HeatmapType m_CurrentHeatmapType; // 0x6C
	private Material m_GLMaterial; // 0x70
	private bool m_ShowClickDots; // 0x78
	private bool m_DotsHiddenByPopup; // 0x79
	private Coroutine m_SmartAdjustCoroutine; // 0x80
	private const int DOT_SEGMENTS = 12;
	private const float DOT_RADIUS_BASE = 3;
	private const string DOT_COLOR_HEX = "#00FFEA";
	private Color m_DotColor; // 0x88
	private bool m_DotColorParsed; // 0x98
	private const string CONSUMED_TIMESTAMP_KEY_PREFIX = "SmartAdjust_LastFileTime_P";
	private bool m_HasAppliedAdjustment; // 0x99

	// Properties
	public bool HasClusterResult { get; }
	public bool HasAppliedAdjustment { get; }

	// Methods

	// RVA: 0x4373938 Offset: 0x4373938 VA: 0x4373938
	public bool get_HasClusterResult() { }

	// RVA: 0x43739C0 Offset: 0x43739C0 VA: 0x43739C0
	public bool get_HasAppliedAdjustment() { }

	// RVA: 0x4373A20 Offset: 0x4373A20 VA: 0x4373A20
	public void .ctor(MonoBehaviour host, HudSmartAdjustHelper.FindHudItemDelegate findHudItem, HudSmartAdjustHelper.ApplyHudPositionDelegate onPositionApplied, int presetIndex, HudSmartAdjustHelper.GetSavedHudLocalPositionDelegate getSavedLocalPosition) { }

	// RVA: 0x4373BEC Offset: 0x4373BEC VA: 0x4373BEC
	private void StopSmartAdjustCoroutine() { }

	// RVA: 0x4373CF4 Offset: 0x4373CF4 VA: 0x4373CF4
	public void SetPresetIndex(int presetIndex) { }

	// RVA: 0x4373D5C Offset: 0x4373D5C VA: 0x4373D5C
	private string GetConsumedTimestampKey() { }

	// RVA: 0x4373EAC Offset: 0x4373EAC VA: 0x4373EAC
	public bool HasNewDataSinceLastAdjust() { }

	// RVA: 0x4373FD0 Offset: 0x4373FD0 VA: 0x4373FD0
	public void MarkDataAsConsumed() { }

	// RVA: 0x4374264 Offset: 0x4374264 VA: 0x4374264
	public void HudSmartAdjust() { }

	// RVA: 0x43748E8 Offset: 0x43748E8 VA: 0x43748E8
	public void ShowDotsOnly() { }

	[IteratorStateMachine]
	// RVA: 0x4374A5C Offset: 0x4374A5C VA: 0x4374A5C
	private IEnumerator ShowDotsOnlyCoroutine(uint level) { }

	// RVA: 0x4374B50 Offset: 0x4374B50 VA: 0x4374B50
	public bool CheckMatchCountValid() { }

	[IteratorStateMachine]
	// RVA: 0x4374820 Offset: 0x4374820 VA: 0x4374820
	private IEnumerator SmartAdjustCoroutine(uint level) { }

	// RVA: 0x4374CCC Offset: 0x4374CCC VA: 0x4374CCC
	public void ClearVisualization() { }

	// RVA: 0x4374F70 Offset: 0x4374F70 VA: 0x4374F70
	public void ApplyClusterResultsToHudPositions() { }

	// RVA: 0x4375EE8 Offset: 0x4375EE8 VA: 0x4375EE8
	public void Dispose() { }

	// RVA: 0x4374508 Offset: 0x4374508 VA: 0x4374508
	private void SetupHudCollectionInfoList(string[] hudNames, float noiseMultiplier) { }

	// RVA: 0x43760CC Offset: 0x43760CC VA: 0x43760CC
	private void LoadHudInfoFromCache(HudClickCollectionInfo info) { }

	// RVA: 0x4376B1C Offset: 0x4376B1C VA: 0x4376B1C
	private List<GlobalClickRecorder.ClickRecord> FilterNoisePoints(List<GlobalClickRecorder.ClickRecord> records) { }

	// RVA: 0x43771D8 Offset: 0x43771D8 VA: 0x43771D8
	private List<GlobalClickRecorder.ClickRecord> DownsampleRecords(List<GlobalClickRecorder.ClickRecord> records, int maxCount) { }

	// RVA: 0x437769C Offset: 0x437769C VA: 0x437769C
	private void PerformKMeansClustering(List<Vector2> points) { }

	// RVA: 0x4377E88 Offset: 0x4377E88 VA: 0x4377E88
	private void PerformCentroidAnalysis(List<GlobalClickRecorder.ClickRecord> filteredRecords, uint level) { }

	// RVA: 0x4379308 Offset: 0x4379308 VA: 0x4379308
	private void EnsureGLMaterial() { }

	// RVA: 0x4379638 Offset: 0x4379638 VA: 0x4379638
	private void OnPostRenderDots(Camera cam) { }

	// RVA: 0x43799EC Offset: 0x43799EC VA: 0x43799EC
	public void SetDotsHiddenByPopup(bool hidden) { }

	// RVA: 0x4379A54 Offset: 0x4379A54 VA: 0x4379A54
	private void ShowClickDots() { }

	// RVA: 0x4374DF0 Offset: 0x4374DF0 VA: 0x4374DF0
	private void HideClickDots() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class FindHudItemDelegate : MulticastDelegate // TypeDefIndex: 24351
{

	// Methods

	// RVA: 0x4379C6C Offset: 0x4379C6C VA: 0x4379C6C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x4379D20 Offset: 0x4379D20 VA: 0x4379D20 Slot: 13
	public virtual CustomHudItem Invoke(string hudName);

	// RVA: 0x4379D34 Offset: 0x4379D34 VA: 0x4379D34 Slot: 14
	public virtual IAsyncResult BeginInvoke(string hudName, AsyncCallback callback, object object);

	// RVA: 0x4379D84 Offset: 0x4379D84 VA: 0x4379D84 Slot: 15
	public virtual CustomHudItem EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ApplyHudPositionDelegate : MulticastDelegate // TypeDefIndex: 24352
{

	// Methods

	// RVA: 0x4379E74 Offset: 0x4379E74 VA: 0x4379E74
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x4379F30 Offset: 0x4379F30 VA: 0x4379F30 Slot: 13
	public virtual void Invoke(string hudName, float localX, float localY);

	// RVA: 0x4379F44 Offset: 0x4379F44 VA: 0x4379F44 Slot: 14
	public virtual IAsyncResult BeginInvoke(string hudName, float localX, float localY, AsyncCallback callback, object object);

	// RVA: 0x437A018 Offset: 0x437A018 VA: 0x437A018 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class GetSavedHudLocalPositionDelegate : MulticastDelegate // TypeDefIndex: 24353
{

	// Methods

	// RVA: 0x437A10C Offset: 0x437A10C VA: 0x437A10C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x437A1C0 Offset: 0x437A1C0 VA: 0x437A1C0 Slot: 13
	public virtual Vector2 Invoke(string hudName);

	// RVA: 0x437A1D4 Offset: 0x437A1D4 VA: 0x437A1D4 Slot: 14
	public virtual IAsyncResult BeginInvoke(string hudName, AsyncCallback callback, object object);

	// RVA: 0x437A224 Offset: 0x437A224 VA: 0x437A224 Slot: 15
	public virtual Vector2 EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24354
{

	// Fields
	public static readonly HudSmartAdjustHelper.<>c <>9; // 0x0
	public static Converter<GlobalClickRecorder.ClickRecord, Vector2> <>9__45_0; // 0x8

	// Methods

	// RVA: 0x437A250 Offset: 0x437A250 VA: 0x437A250
	private static void .cctor() { }

	// RVA: 0x437A2B4 Offset: 0x437A2B4 VA: 0x437A2B4
	public void .ctor() { }

	// RVA: 0x437A2BC Offset: 0x437A2BC VA: 0x437A2BC
	internal Vector2 <SmartAdjustCoroutine>b__45_0(GlobalClickRecorder.ClickRecord r) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowDotsOnlyCoroutine>d__43 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24355
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HudSmartAdjustHelper <>4__this; // 0x20
	public uint level; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4374B24 Offset: 0x4374B24 VA: 0x4374B24
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x437A324 Offset: 0x437A324 VA: 0x437A324 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x437A328 Offset: 0x437A328 VA: 0x437A328 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x437A868 Offset: 0x437A868 VA: 0x437A868 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x437A870 Offset: 0x437A870 VA: 0x437A870 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x437A8B0 Offset: 0x437A8B0 VA: 0x437A8B0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SmartAdjustCoroutine>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24356
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint level; // 0x20
	public HudSmartAdjustHelper <>4__this; // 0x28
	private HeatmapType <targetHeatmapType>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4374CA0 Offset: 0x4374CA0 VA: 0x4374CA0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x437A8B8 Offset: 0x437A8B8 VA: 0x437A8B8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x437A8BC Offset: 0x437A8BC VA: 0x437A8BC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x437B3A0 Offset: 0x437B3A0 VA: 0x437B3A0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x437B3A8 Offset: 0x437B3A8 VA: 0x437B3A8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x437B3E8 Offset: 0x437B3E8 VA: 0x437B3E8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
