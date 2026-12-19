// Dll : Assembly-CSharp.dll
// Namespace: GCommon.CommandPattern
public abstract class Command : CommandPoolCallback, ICommand // TypeDefIndex: 39496
{

	// Methods

	//  Slot: 14
	public abstract void Execute();

	//  Slot: 15
	public abstract void UnExecute();

	// RVA: 0x731B240 Offset: 0x731B240 VA: 0x731B240 Slot: 16
	public virtual void Clear() { }

	// RVA: 0x731B270 Offset: 0x731B270 VA: 0x731B270
	protected void .ctor() { }
}
