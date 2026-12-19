// Dll : mscorlib.dll
// Namespace: System.Security.AccessControl
[Flags]
public enum AccessControlSections // TypeDefIndex: 40562
{

	// Fields
	public int value__; // 0x0
	public const AccessControlSections None = 0;
	public const AccessControlSections Audit = 1;
	public const AccessControlSections Access = 2;
	public const AccessControlSections Owner = 4;
	public const AccessControlSections Group = 8;
	public const AccessControlSections All = 15;
}
