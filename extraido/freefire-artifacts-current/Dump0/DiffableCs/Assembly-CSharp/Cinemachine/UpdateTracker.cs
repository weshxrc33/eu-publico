// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[DocumentationSorting]
public class UpdateTracker // TypeDefIndex: 1502
{

	// Fields
	private static Dictionary<Transform, UpdateTracker.UpdateStatus> mUpdateStatus; // 0x0
	private static List<Transform> sToDelete; // 0x8
	private static float mLastUpdateTime; // 0x10

	// Methods

	[RuntimeInitializeOnLoadMethod]
	// RVA: 0x20FC86C Offset: 0x20FC86C VA: 0x20FC86C
	private static void InitializeModule() { }

	// RVA: 0x20FC900 Offset: 0x20FC900 VA: 0x20FC900
	private static void UpdateTargets(UpdateTracker.UpdateClock currentClock) { }

	// RVA: 0x20F7548 Offset: 0x20F7548 VA: 0x20F7548
	public static UpdateTracker.UpdateClock GetPreferredUpdate(Transform target) { }

	// RVA: 0x20FCF18 Offset: 0x20FCF18 VA: 0x20FCF18
	public static void OnUpdate(UpdateTracker.UpdateClock currentClock) { }

	// RVA: 0x20FCFF4 Offset: 0x20FCFF4 VA: 0x20FCFF4
	public void .ctor() { }

	// RVA: 0x20FCFFC Offset: 0x20FCFFC VA: 0x20FCFFC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UpdateClock // TypeDefIndex: 1500
{

	// Fields
	public int value__; // 0x0
	public const UpdateTracker.UpdateClock Fixed = 0;
	public const UpdateTracker.UpdateClock Late = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class UpdateStatus // TypeDefIndex: 1501
{

	// Fields
	private const int kWindowSize = 30;
	private int windowStart; // 0x10
	private int numWindowLateUpdateMoves; // 0x14
	private int numWindowFixedUpdateMoves; // 0x18
	private int numWindows; // 0x1C
	private int lastFrameUpdated; // 0x20
	private Matrix4x4 lastPos; // 0x24
	[CompilerGenerated]
	private UpdateTracker.UpdateClock <PreferredUpdate>k__BackingField; // 0x64

	// Properties
	public UpdateTracker.UpdateClock PreferredUpdate { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x20FD0E8 Offset: 0x20FD0E8 VA: 0x20FD0E8
	public UpdateTracker.UpdateClock get_PreferredUpdate() { }

	[CompilerGenerated]
	// RVA: 0x20FD0F0 Offset: 0x20FD0F0 VA: 0x20FD0F0
	private void set_PreferredUpdate(UpdateTracker.UpdateClock value) { }

	// RVA: 0x20FCEB4 Offset: 0x20FCEB4 VA: 0x20FCEB4
	public void .ctor(int currentFrame, Matrix4x4 pos) { }

	// RVA: 0x20FCD84 Offset: 0x20FCD84 VA: 0x20FCD84
	public void OnUpdate(int currentFrame, UpdateTracker.UpdateClock currentClock, Matrix4x4 pos) { }
}
