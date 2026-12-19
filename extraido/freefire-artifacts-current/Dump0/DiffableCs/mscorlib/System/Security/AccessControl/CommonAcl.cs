// Dll : mscorlib.dll
// Namespace: System.Security.AccessControl
[DefaultMember("Item")]
public abstract class CommonAcl : GenericAcl // TypeDefIndex: 40565
{

	// Fields
	private const int default_capacity = 10;
	private bool is_aefa; // 0x10
	private bool is_canonical; // 0x11
	private bool is_container; // 0x12
	private bool is_ds; // 0x13
	internal RawAcl raw_acl; // 0x18
}
