// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IDefalutVariableInternalRule // TypeDefIndex: 25194
{

	// Methods

	//  Slot: 0
	public abstract bool FromJsonData(JsonData jsonData);

	//  Slot: 1
	public abstract bool TryGetBoolDefaultValueByRule(ModeVariable variable);

	//  Slot: 2
	public abstract int TryGetIntDefaultValueByRule(ModeVariable variable);

	//  Slot: 3
	public abstract float TryGetFloatDefaultValueByRule(ModeVariable variable);

	//  Slot: 4
	public abstract Vector3 TryGetVector3DefaultValueByRule(ModeVariable variable);
}
