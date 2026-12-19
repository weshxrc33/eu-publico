// Dll : mscorlib.dll
// Namespace: System.Security.AccessControl
[Flags]
public enum ControlFlags // TypeDefIndex: 40568
{

	// Fields
	public int value__; // 0x0
	public const ControlFlags None = 0;
	public const ControlFlags OwnerDefaulted = 1;
	public const ControlFlags GroupDefaulted = 2;
	public const ControlFlags DiscretionaryAclPresent = 4;
	public const ControlFlags DiscretionaryAclDefaulted = 8;
	public const ControlFlags SystemAclPresent = 16;
	public const ControlFlags SystemAclDefaulted = 32;
	public const ControlFlags DiscretionaryAclUntrusted = 64;
	public const ControlFlags ServerSecurity = 128;
	public const ControlFlags DiscretionaryAclAutoInheritRequired = 256;
	public const ControlFlags SystemAclAutoInheritRequired = 512;
	public const ControlFlags DiscretionaryAclAutoInherited = 1024;
	public const ControlFlags SystemAclAutoInherited = 2048;
	public const ControlFlags DiscretionaryAclProtected = 4096;
	public const ControlFlags SystemAclProtected = 8192;
	public const ControlFlags RMControlValid = 16384;
	public const ControlFlags SelfRelative = 32768;
}
