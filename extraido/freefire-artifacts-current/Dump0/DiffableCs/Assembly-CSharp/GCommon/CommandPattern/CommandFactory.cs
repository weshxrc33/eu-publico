// Dll : Assembly-CSharp.dll
// Namespace: GCommon.CommandPattern
public class CommandFactory // TypeDefIndex: 39497
{

	// Fields
	private Dictionary<string, CommandPool> m_CommandPoolMap; // 0x10

	// Methods

	// RVA: -1 Offset: -1
	public T CreateCommand<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EB66C Offset: 0x78EB66C VA: 0x78EB66C
	|-CommandFactory.CreateCommand<object>
	*/

	// RVA: -1 Offset: -1
	public void ReleaseCommand<T>(T command) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EB820 Offset: 0x78EB820 VA: 0x78EB820
	|-CommandFactory.ReleaseCommand<object>
	*/

	// RVA: 0x731B280 Offset: 0x731B280 VA: 0x731B280
	public void Clear(string typeFullName) { }

	// RVA: 0x731B38C Offset: 0x731B38C VA: 0x731B38C
	public void ClearAll() { }

	// RVA: 0x731B574 Offset: 0x731B574 VA: 0x731B574
	public void .ctor() { }
}
