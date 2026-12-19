// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class TBTActionParallel : TBTAction // TypeDefIndex: 2556
{

	// Fields
	private TBTActionParallel.ECHILDREN_RELATIONSHIP _evaluationRelationship; // 0x28
	private TBTActionParallel.ECHILDREN_RELATIONSHIP _runningStatusRelationship; // 0x2C

	// Methods

	// RVA: 0x2419CE0 Offset: 0x2419CE0 VA: 0x2419CE0
	public void .ctor() { }

	// RVA: 0x2419D60 Offset: 0x2419D60 VA: 0x2419D60
	public TBTActionParallel SetEvaluationRelationship(TBTActionParallel.ECHILDREN_RELATIONSHIP v) { }

	// RVA: 0x2419D68 Offset: 0x2419D68 VA: 0x2419D68
	public TBTActionParallel SetRunningStatusRelationship(TBTActionParallel.ECHILDREN_RELATIONSHIP v) { }

	// RVA: 0x2419D70 Offset: 0x2419D70 VA: 0x2419D70 Slot: 5
	protected override bool onEvaluate(TBTWorkingData wData) { }

	// RVA: 0x2419F2C Offset: 0x2419F2C VA: 0x2419F2C Slot: 6
	protected override int onUpdate(TBTWorkingData wData) { }

	// RVA: 0x241A1CC Offset: 0x241A1CC VA: 0x241A1CC Slot: 7
	protected override void onTransition(TBTWorkingData wData) { }

	// RVA: -1 Offset: -1
	private void initListTo<T>(List<T> list, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B5764 Offset: 0x79B5764 VA: 0x79B5764
	|-TBTActionParallel.initListTo<bool>
	|
	|-RVA: 0x79B58F8 Offset: 0x79B58F8 VA: 0x79B58F8
	|-TBTActionParallel.initListTo<int>
	|
	|-RVA: 0x79B5A8C Offset: 0x79B5A8C VA: 0x79B5A8C
	|-TBTActionParallel.initListTo<__Il2CppFullySharedGenericType>
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECHILDREN_RELATIONSHIP // TypeDefIndex: 2554
{

	// Fields
	public int value__; // 0x0
	public const TBTActionParallel.ECHILDREN_RELATIONSHIP AND = 0;
	public const TBTActionParallel.ECHILDREN_RELATIONSHIP OR = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class TBTActionParallelContext : TBTActionContext // TypeDefIndex: 2555
{

	// Fields
	internal List<bool> evaluationStatus; // 0x10
	internal List<int> runningStatus; // 0x18

	// Methods

	// RVA: 0x241A30C Offset: 0x241A30C VA: 0x241A30C
	public void .ctor() { }
}
