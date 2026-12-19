// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class BlockFieldDefine // TypeDefIndex: 33671
{

	// Fields
	public string fieldType; // 0x10
	public string labelKey; // 0x18
	public string enumType; // 0x20
	public string nameKey; // 0x28
	public bool isNotLinkable; // 0x30
	public bool updateBlock; // 0x31
	public bool locWithIndex; // 0x32
	public HashSet<string> filters; // 0x38
	public BlockDefine Owner; // 0x40

	// Properties
	public BlockEditContext Context { get; }

	// Methods

	// RVA: 0x5A1CFF0 Offset: 0x5A1CFF0 VA: 0x5A1CFF0
	public void .ctor(BlockDefine owner) { }

	// RVA: 0x5A1D024 Offset: 0x5A1D024 VA: 0x5A1D024
	public BlockEditContext get_Context() { }

	// RVA: 0x5A1D09C Offset: 0x5A1D09C VA: 0x5A1D09C Slot: 4
	public virtual bool FromJsonData(JsonData jsonData, ref int serializedFieldIndex) { }
}
