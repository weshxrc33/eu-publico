// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResWithTempFileLoader : ResWithTimeoutFileLoader // TypeDefIndex: 39167
{

	// Fields
	public string TempPath; // 0x58
	public string TempFileHash; // 0x60
	public string FlagPath; // 0x68

	// Properties
	public virtual long CELL_SIZE { get; }
	public string ResFileHash { get; }
	public ResFileType FileType { get; }

	// Methods

	// RVA: 0x721140C Offset: 0x721140C VA: 0x721140C Slot: 16
	public virtual long get_CELL_SIZE() { }

	// RVA: 0x7211414 Offset: 0x7211414 VA: 0x7211414
	public string get_ResFileHash() { }

	// RVA: 0x7211430 Offset: 0x7211430 VA: 0x7211430
	public ResFileType get_FileType() { }

	// RVA: 0x721144C Offset: 0x721144C VA: 0x721144C
	public void .ctor() { }
}
