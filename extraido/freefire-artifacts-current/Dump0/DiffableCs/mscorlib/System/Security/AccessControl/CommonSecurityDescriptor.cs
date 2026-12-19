// Dll : mscorlib.dll
// Namespace: System.Security.AccessControl
public sealed class CommonSecurityDescriptor : GenericSecurityDescriptor // TypeDefIndex: 40567
{

	// Fields
	private bool is_container; // 0x10
	private bool is_ds; // 0x11
	private ControlFlags flags; // 0x14
	private SecurityIdentifier owner; // 0x18
	private SecurityIdentifier group; // 0x20
	private SystemAcl system_acl; // 0x28
	private DiscretionaryAcl discretionary_acl; // 0x30
}
