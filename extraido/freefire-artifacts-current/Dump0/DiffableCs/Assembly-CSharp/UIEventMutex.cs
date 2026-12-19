// Dll : Assembly-CSharp.dll
// Namespace: 
public class UIEventMutex // TypeDefIndex: 875
{

	// Fields
	private HashSet<int> m_MutexList; // 0x10

	// Methods

	// RVA: 0x157D454 Offset: 0x157D454 VA: 0x157D454
	public bool IsMutex(int Id) { }

	// RVA: 0x157D4F4 Offset: 0x157D4F4 VA: 0x157D4F4
	public void SetMutex(int Id, uint autoReleaseTimeMs = 0) { }

	// RVA: 0x157D66C Offset: 0x157D66C VA: 0x157D66C
	public void ReleaseMutex(int Id) { }

	// RVA: 0x157D6D0 Offset: 0x157D6D0 VA: 0x157D6D0
	public bool Check(int Id, Action callback, uint autoReleaseTimeMs = 0) { }

	// RVA: 0x157D7AC Offset: 0x157D7AC VA: 0x157D7AC
	public void Clear() { }

	// RVA: 0x157D800 Offset: 0x157D800 VA: 0x157D800
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass2_0 // TypeDefIndex: 874
{

	// Fields
	public UIEventMutex <>4__this; // 0x10
	public int Id; // 0x18

	// Methods

	// RVA: 0x157D664 Offset: 0x157D664 VA: 0x157D664
	public void .ctor() { }

	// RVA: 0x157D88C Offset: 0x157D88C VA: 0x157D88C
	internal void <SetMutex>b__0() { }
}
