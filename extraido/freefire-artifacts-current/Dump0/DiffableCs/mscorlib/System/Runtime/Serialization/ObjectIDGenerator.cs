// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
[ComVisible(true)]
[Serializable]
public class ObjectIDGenerator // TypeDefIndex: 40745
{

	// Fields
	internal int m_currentCount; // 0x10
	internal int m_currentSize; // 0x14
	internal long[] m_ids; // 0x18
	internal object[] m_objs; // 0x20
	private static readonly int[] sizes; // 0x0

	// Methods

	// RVA: 0x8A3214C Offset: 0x8A3214C VA: 0x8A3214C
	public void .ctor() { }

	// RVA: 0x8A32244 Offset: 0x8A32244 VA: 0x8A32244
	private int FindElement(object obj, out bool found) { }

	// RVA: 0x8A323E4 Offset: 0x8A323E4 VA: 0x8A323E4 Slot: 4
	public virtual long GetId(object obj, out bool firstTime) { }

	// RVA: 0x8A329BC Offset: 0x8A329BC VA: 0x8A329BC Slot: 5
	public virtual long HasId(object obj, out bool firstTime) { }

	// RVA: 0x8A32608 Offset: 0x8A32608 VA: 0x8A32608
	private void Rehash() { }

	// RVA: 0x8A32B2C Offset: 0x8A32B2C VA: 0x8A32B2C
	private static void .cctor() { }
}
