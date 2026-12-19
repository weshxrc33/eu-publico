// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class SimpleMap : DirtyNotify // TypeDefIndex: 38362
{

	// Fields
	private Dictionary<object, object> pairs; // 0x20
	private Dictionary<object, bool> diffCache; // 0x28
	private bool diff2Clean; // 0x30

	// Methods

	// RVA: 0x6F8B6A0 Offset: 0x6F8B6A0 VA: 0x6F8B6A0
	public SimpleMap Create() { }

	// RVA: 0x6F8B7C0 Offset: 0x6F8B7C0 VA: 0x6F8B7C0
	public SimpleMap Clone() { }

	// RVA: 0x6F8BBA4 Offset: 0x6F8BBA4 VA: 0x6F8BBA4
	public void Reset() { }

	// RVA: 0x6F8BD0C Offset: 0x6F8BD0C VA: 0x6F8BD0C
	public Dictionary<object, object> Buffer() { }

	// RVA: 0x6F8BD64 Offset: 0x6F8BD64 VA: 0x6F8BD64 Slot: 3
	public override string ToString() { }

	// RVA: 0x6F8BEF0 Offset: 0x6F8BEF0 VA: 0x6F8BEF0
	public void Iterator(Action<object, object> callback) { }

	// RVA: 0x6F8C0C0 Offset: 0x6F8C0C0 VA: 0x6F8C0C0
	public Dictionary<object, object> Pairs() { }

	// RVA: 0x6F8C120 Offset: 0x6F8C120 VA: 0x6F8C120
	public bool IsDirty() { }

	// RVA: 0x6F8C294 Offset: 0x6F8C294 VA: 0x6F8C294
	public Dictionary<object, bool> DiffCache() { }

	// RVA: 0x6F8C23C Offset: 0x6F8C23C VA: 0x6F8C23C
	public bool IsDiff2Clean() { }

	// RVA: 0x6F8C2EC Offset: 0x6F8C2EC VA: 0x6F8C2EC
	public void PushOperate(MapOperateType operateType, object key) { }

	// RVA: 0x6F8BAE0 Offset: 0x6F8BAE0 VA: 0x6F8BAE0
	public void ResetDirty() { }

	// RVA: 0x6F8BA10 Offset: 0x6F8BA10 VA: 0x6F8BA10
	public void SetKV(object key, object value) { }

	// RVA: 0x6F8C464 Offset: 0x6F8C464 VA: 0x6F8C464
	public bool Exist(object key) { }

	// RVA: 0x6F8C524 Offset: 0x6F8C524 VA: 0x6F8C524
	public bool TryGet(object key, out object value) { }

	// RVA: 0x6F8C5F8 Offset: 0x6F8C5F8 VA: 0x6F8C5F8
	public object Get(object key) { }

	// RVA: 0x6F8C6D0 Offset: 0x6F8C6D0 VA: 0x6F8C6D0
	public void Del(object key) { }

	// RVA: 0x6F8BC0C Offset: 0x6F8BC0C VA: 0x6F8BC0C
	public void Clean() { }

	// RVA: 0x6F8C794 Offset: 0x6F8C794 VA: 0x6F8C794
	public int Length() { }

	// RVA: 0x6F8C81C Offset: 0x6F8C81C VA: 0x6F8C81C
	public object[] Keys() { }

	// RVA: 0x6F8BA08 Offset: 0x6F8BA08 VA: 0x6F8BA08
	public void .ctor() { }

	// RVA: 0x6F8C8C0 Offset: 0x6F8C8C0 VA: 0x6F8C8C0
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 38361
{

	// Fields
	public string toStr; // 0x10

	// Methods

	// RVA: 0x6F8BEE8 Offset: 0x6F8BEE8 VA: 0x6F8BEE8
	public void .ctor() { }

	// RVA: 0x6F8C8C8 Offset: 0x6F8C8C8 VA: 0x6F8C8C8
	internal void <ToString>b__0(object key, object value) { }
}
