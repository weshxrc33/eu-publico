// Dll : mscorlib.dll
// Namespace: System.Security.AccessControl
[Flags]
public enum AceFlags // TypeDefIndex: 40563
{

	// Fields
	public byte value__; // 0x0
	public const AceFlags None = 0;
	public const AceFlags ObjectInherit = 1;
	public const AceFlags ContainerInherit = 2;
	public const AceFlags NoPropagateInherit = 4;
	public const AceFlags InheritOnly = 8;
	public const AceFlags InheritanceFlags = 15;
	public const AceFlags Inherited = 16;
	public const AceFlags SuccessfulAccess = 64;
	public const AceFlags FailedAccess = 128;
	public const AceFlags AuditFlags = 192;
}
