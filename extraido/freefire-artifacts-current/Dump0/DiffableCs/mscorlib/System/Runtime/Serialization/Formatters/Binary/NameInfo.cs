// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class NameInfo // TypeDefIndex: 40824
{

	// Fields
	internal string NIFullName; // 0x10
	internal long NIobjectId; // 0x18
	internal long NIassemId; // 0x20
	internal InternalPrimitiveTypeE NIprimitiveTypeEnum; // 0x28
	internal Type NItype; // 0x30
	internal bool NIisSealed; // 0x38
	internal bool NIisArray; // 0x39
	internal bool NIisArrayItem; // 0x3A
	internal bool NItransmitTypeOnObject; // 0x3B
	internal bool NItransmitTypeOnMember; // 0x3C
	internal bool NIisParentTypeOnObject; // 0x3D
	internal InternalArrayTypeE NIarrayEnum; // 0x40
	private bool NIsealedStatusChecked; // 0x44

	// Properties
	public bool IsSealed { get; }
	public string NIname { get; set; }

	// Methods

	// RVA: 0x8A4FCBC Offset: 0x8A4FCBC VA: 0x8A4FCBC
	internal void .ctor() { }

	// RVA: 0x8A4FBE8 Offset: 0x8A4FBE8 VA: 0x8A4FBE8
	internal void Init() { }

	// RVA: 0x8A4F784 Offset: 0x8A4F784 VA: 0x8A4F784
	public bool get_IsSealed() { }

	// RVA: 0x8A575A0 Offset: 0x8A575A0 VA: 0x8A575A0
	public string get_NIname() { }

	// RVA: 0x8A57610 Offset: 0x8A57610 VA: 0x8A57610
	public void set_NIname(string value) { }
}
