// Dll : Assembly-CSharp.dll
// Namespace: GCommon.CommandPattern
public class CommandPool // TypeDefIndex: 39500
{

	// Fields
	private string m_TypeName; // 0x10
	private Queue m_FreeObjects; // 0x18

	// Methods

	// RVA: 0x731C168 Offset: 0x731C168 VA: 0x731C168
	public void .ctor(string name) { }

	// RVA: -1 Offset: -1
	public T AllocObject<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EB9E4 Offset: 0x78EB9E4 VA: 0x78EB9E4
	|-CommandPool.AllocObject<object>
	*/

	// RVA: -1 Offset: -1
	public void CollectObject<T>(T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EBC04 Offset: 0x78EBC04 VA: 0x78EBC04
	|-CommandPool.CollectObject<object>
	*/

	// RVA: 0x731B350 Offset: 0x731B350 VA: 0x731B350
	public void Clear() { }

	// RVA: 0x731C1F4 Offset: 0x731C1F4 VA: 0x731C1F4
	protected CommandPoolCallback AllocObjectInternal() { }

	// RVA: 0x731C328 Offset: 0x731C328 VA: 0x731C328
	protected void CollectObjectInternal(object obj) { }

	// RVA: 0x731C36C Offset: 0x731C36C VA: 0x731C36C
	private bool CheckType(Type type) { }
}
