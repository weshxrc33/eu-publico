// Dll : Assembly-CSharp.dll
// Namespace: SimpleJSON
[DefaultMember("Item")]
public class JSONArray : JSONNode // TypeDefIndex: 919
{

	// Fields
	private List<JSONNode> m_List; // 0x10
	private bool inline; // 0x18

	// Properties
	public override bool Inline { get; set; }
	public override JSONNodeType Tag { get; }
	public override bool IsArray { get; }
	public override JSONNode Item { get; set; }
	public override JSONNode Item { get; set; }
	public override int Count { get; }
	public override IEnumerable<JSONNode> Children { get; }

	// Methods

	// RVA: 0x158DCD4 Offset: 0x158DCD4 VA: 0x158DCD4 Slot: 18
	public override bool get_Inline() { }

	// RVA: 0x158DCDC Offset: 0x158DCDC VA: 0x158DCDC Slot: 19
	public override void set_Inline(bool value) { }

	// RVA: 0x158DCE4 Offset: 0x158DCE4 VA: 0x158DCE4 Slot: 4
	public override JSONNodeType get_Tag() { }

	// RVA: 0x158DCEC Offset: 0x158DCEC VA: 0x158DCEC Slot: 16
	public override bool get_IsArray() { }

	// RVA: 0x158DCF4 Offset: 0x158DCF4 VA: 0x158DCF4 Slot: 28
	public override JSONNode.Enumerator GetEnumerator() { }

	// RVA: 0x158DD9C Offset: 0x158DD9C VA: 0x158DD9C Slot: 5
	public override JSONNode get_Item(int aIndex) { }

	// RVA: 0x158DEBC Offset: 0x158DEBC VA: 0x158DEBC Slot: 6
	public override void set_Item(int aIndex, JSONNode value) { }

	// RVA: 0x158E198 Offset: 0x158E198 VA: 0x158E198 Slot: 7
	public override JSONNode get_Item(string aKey) { }

	// RVA: 0x158E21C Offset: 0x158E21C VA: 0x158E21C Slot: 8
	public override void set_Item(string aKey, JSONNode value) { }

	// RVA: 0x158E3E4 Offset: 0x158E3E4 VA: 0x158E3E4 Slot: 11
	public override int get_Count() { }

	// RVA: 0x158E430 Offset: 0x158E430 VA: 0x158E430 Slot: 20
	public override void Add(string aKey, JSONNode aItem) { }

	// RVA: 0x158E5F8 Offset: 0x158E5F8 VA: 0x158E5F8 Slot: 23
	public override JSONNode Remove(int aIndex) { }

	// RVA: 0x158E6C0 Offset: 0x158E6C0 VA: 0x158E6C0 Slot: 24
	public override JSONNode Remove(JSONNode aNode) { }

	[IteratorStateMachine]
	// RVA: 0x158E72C Offset: 0x158E72C VA: 0x158E72C Slot: 25
	public override IEnumerable<JSONNode> get_Children() { }

	// RVA: 0x158E7EC Offset: 0x158E7EC VA: 0x158E7EC Slot: 27
	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode) { }

	// RVA: 0x158BDF0 Offset: 0x158BDF0 VA: 0x158BDF0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <get_Children>d__22 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable // TypeDefIndex: 918
{

	// Fields
	private int <>1__state; // 0x10
	private JSONNode <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20
	public JSONArray <>4__this; // 0x28
	private List.Enumerator<JSONNode> <>7__wrap1; // 0x30

	// Properties
	private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x158E7B4 Offset: 0x158E7B4 VA: 0x158E7B4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x158EAA4 Offset: 0x158EAA4 VA: 0x158EAA4 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x158EB1C Offset: 0x158EB1C VA: 0x158EB1C Slot: 8
	private bool MoveNext() { }

	// RVA: 0x158ED00 Offset: 0x158ED00 VA: 0x158ED00
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x158ED90 Offset: 0x158ED90 VA: 0x158ED90 Slot: 6
	private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x158ED98 Offset: 0x158ED98 VA: 0x158ED98 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x158EDD8 Offset: 0x158EDD8 VA: 0x158EDD8 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x158EDE0 Offset: 0x158EDE0 VA: 0x158EDE0 Slot: 4
	private IEnumerator<JSONNode> System.Collections.Generic.IEnumerable<SimpleJSON.JSONNode>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x158EE94 Offset: 0x158EE94 VA: 0x158EE94 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
