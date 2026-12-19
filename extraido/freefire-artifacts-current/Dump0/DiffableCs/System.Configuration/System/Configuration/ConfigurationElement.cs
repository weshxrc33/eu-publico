// Dll : System.Configuration.dll
// Namespace: System.Configuration
[DefaultMember("Item")]
public abstract class ConfigurationElement // TypeDefIndex: 44558
{

	// Properties
	protected internal virtual ConfigurationPropertyCollection Properties { get; }

	// Methods

	// RVA: 0x8C67F2C Offset: 0x8C67F2C VA: 0x8C67F2C Slot: 4
	protected internal virtual ConfigurationPropertyCollection get_Properties() { }

	// RVA: 0x8C67F68 Offset: 0x8C67F68 VA: 0x8C67F68 Slot: 5
	protected internal virtual bool IsModified() { }

	// RVA: 0x8C67FA4 Offset: 0x8C67FA4 VA: 0x8C67FA4 Slot: 6
	protected internal virtual void Reset(ConfigurationElement parentElement) { }

	// RVA: 0x8C67FE0 Offset: 0x8C67FE0 VA: 0x8C67FE0 Slot: 7
	protected internal virtual void ResetModified() { }
}
