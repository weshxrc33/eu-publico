// Dll : Assembly-CSharp.dll
// Namespace: SimpleJSON
[DefaultMember("Item")]
public class JSONObject : JSONNode // TypeDefIndex: 922
{

	// Fields
	private Dictionary<string, JSONNode> m_Dict; // 0x10
	private bool inline; // 0x18

	// Properties
	public override bool Inline { get; set; }
	public override JSONNodeType Tag { get; }
	public override bool IsObject { get; }
	public override JSONNode Item { get; set; }
	public override JSONNode Item { get; set; }
	public override int Count { get; }
	public override IEnumerable<JSONNode> Children { get; }

	// Methods

	// RVA: 0x158EE98 Offset: 0x158EE98 VA: 0x158EE98 Slot: 18
	public override bool get_Inline() { }

	// RVA: 0x158EEA0 Offset: 0x158EEA0 VA: 0x158EEA0 Slot: 19
	public override void set_Inline(bool value) { }

	// RVA: 0x158EEA8 Offset: 0x158EEA8 VA: 0x158EEA8 Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x158EEB0 Offset: 0x158EEB0 VA: 0x158EEB0 Slot: 17
	public override bool get_IsObject() { }

	// RVA: 0x158EEB8 Offset: 0x158EEB8 VA: 0x158EEB8 Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x158EF6C Offset: 0x158EF6C VA: 0x158EF6C Slot: 7
	public override JSONNode get_Item(string aKey) { }

	// RVA: 0x158F0A8 Offset: 0x158F0A8 VA: 0x158F0A8 Slot: 8
	public override void set_Item(string aKey, JSONNode value) { }

	// RVA: 0x158F274 Offset: 0x158F274 VA: 0x158F274 Slot: 5
	public override JSONNode get_Item(int aIndex) { }

	// RVA: 0x158F32C Offset: 0x158F32C VA: 0x158F32C Slot: 6
	public override void set_Item(int aIndex, JSONNode value) { }

	// RVA: 0x158F4F8 Offset: 0x158F4F8 VA: 0x158F4F8 Slot: 11
	public override int get_Count() { }

	// RVA: 0x158F54C Offset: 0x158F54C VA: 0x158F54C Slot: 20
	public override void Add(string aKey, JSONNode aItem) { }

	// RVA: 0x158F78C Offset: 0x158F78C VA: 0x158F78C Slot: 22
	public override JSONNode Remove(string aKey) { }

	// RVA: 0x158F864 Offset: 0x158F864 VA: 0x158F864 Slot: 23
	public override JSONNode Remove(int aIndex) { }

	// RVA: 0x158F958 Offset: 0x158F958 VA: 0x158F958 Slot: 24
	public override JSONNode Remove(JSONNode aNode) { }

	[IteratorStateMachine]
	// RVA: 0x158FB48 Offset: 0x158FB48 VA: 0x158FB48 Slot: 25
	public override IEnumerable<JSONNode> get_Children() { }

	// RVA: 0x158FC08 Offset: 0x158FC08 VA: 0x158FC08 Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

	// RVA: 0x158BD64 Offset: 0x158BD64 VA: 0x158BD64
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 920
{

	// Fields
	public JSONNode aNode; // 0x10

	// Methods

	// RVA: 0x158FB40 Offset: 0x158FB40 VA: 0x158FB40
	public void .ctor() { }

	// RVA: 0x1590048 Offset: 0x1590048 VA: 0x1590048
	internal bool <Remove>b__0(KeyValuePair<string, JSONNode> k) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <get_Children>d__23 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable // TypeDefIndex: 921
{

	// Fields
	private int <>1__state; // 0x10
	private JSONNode <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20
	public JSONObject <>4__this; // 0x28
	private Dictionary.Enumerator<string, JSONNode> <>7__wrap1; // 0x30

	// Properties
	private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x158FBD0 Offset: 0x158FBD0 VA: 0x158FBD0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1590098 Offset: 0x1590098 VA: 0x1590098 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1590110 Offset: 0x1590110 VA: 0x1590110 Slot: 8
	private bool MoveNext() { }

	// RVA: 0x1590308 Offset: 0x1590308 VA: 0x1590308
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x1590398 Offset: 0x1590398 VA: 0x1590398 Slot: 6
	private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x15903A0 Offset: 0x15903A0 VA: 0x15903A0 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x15903E0 Offset: 0x15903E0 VA: 0x15903E0 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x15903E8 Offset: 0x15903E8 VA: 0x15903E8 Slot: 4
	private IEnumerator<JSONNode> System.Collections.Generic.IEnumerable<SimpleJSON.JSONNode>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x159049C Offset: 0x159049C VA: 0x159049C Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
