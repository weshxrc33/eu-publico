// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class StreamerObjectRefInfo // TypeDefIndex: 704
{

	// Fields
	public int RefCount; // 0x10

	// Methods

	// RVA: 0x62BBA0C Offset: 0x62BBA0C VA: 0x62BBA0C
	public void InCreaseRefCount() { }

	// RVA: 0x62BB73C Offset: 0x62BB73C VA: 0x62BB73C
	public void DecreaseRefCount(SceneStreamerInfoHelper helper) { }

	//  Slot: 4
	public abstract void UnLoadAsset(SceneStreamerInfoHelper helper);

	// RVA: 0x62BBAE8 Offset: 0x62BBAE8 VA: 0x62BBAE8
	protected void .ctor() { }
}
