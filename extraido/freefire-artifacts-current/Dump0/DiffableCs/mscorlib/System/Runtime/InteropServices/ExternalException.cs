// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[Serializable]
public class ExternalException : SystemException // TypeDefIndex: 40828
{

	// Properties
	public virtual int ErrorCode { get; }

	// Methods

	// RVA: 0x8A57F28 Offset: 0x8A57F28 VA: 0x8A57F28
	public void .ctor() { }

	// RVA: 0x8A57F90 Offset: 0x8A57F90 VA: 0x8A57F90
	public void .ctor(string message) { }

	// RVA: 0x8A57FC0 Offset: 0x8A57FC0 VA: 0x8A57FC0
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A57FC8 Offset: 0x8A57FC8 VA: 0x8A57FC8 Slot: 15
	public virtual int get_ErrorCode() { }

	// RVA: 0x8A57FD0 Offset: 0x8A57FD0 VA: 0x8A57FD0 Slot: 3
	public override string ToString() { }
}
