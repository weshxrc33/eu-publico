// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IModeVariableLogicOperate // TypeDefIndex: 25192
{

	// Methods

	//  Slot: 0
	public abstract bool FromJsonData(ModeVariables contextVariables, JsonData jsonData);

	//  Slot: 1
	public abstract void AddDataChanged(Action callback);

	//  Slot: 2
	public abstract void RemoveDataChanged(Action callback);

	//  Slot: 3
	public abstract void CleanDataChanged();

	//  Slot: 4
	public abstract void SaveValue();
}
