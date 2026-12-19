// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class TBTRunningStatus // TypeDefIndex: 2561
{

	// Fields
	public const int EXECUTING = 0;
	public const int FINISHED = 1;
	public const int TRANSITION = 2;
	public const int USER_EXECUTING = 100;
	public const int USER_FINISHED = 1000;

	// Methods

	// RVA: 0x241AAE8 Offset: 0x241AAE8 VA: 0x241AAE8
	public static bool IsOK(int runningStatus) { }

	// RVA: 0x241A9F4 Offset: 0x241A9F4 VA: 0x241A9F4
	public static bool IsError(int runningStatus) { }

	// RVA: 0x2417630 Offset: 0x2417630 VA: 0x2417630
	public static bool IsFinished(int runningStatus) { }

	// RVA: 0x241AAFC Offset: 0x241AAFC VA: 0x241AAFC
	public static bool IsExecuting(int runningStatus) { }

	// RVA: 0x241AB10 Offset: 0x241AB10 VA: 0x241AB10
	public void .ctor() { }
}
