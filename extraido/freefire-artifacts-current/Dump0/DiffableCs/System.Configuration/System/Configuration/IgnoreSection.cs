// Dll : System.Configuration.dll
// Namespace: System.Configuration
public sealed class IgnoreSection : ConfigurationSection // TypeDefIndex: 44565
{

	// Properties
	protected internal override ConfigurationPropertyCollection Properties { get; }

	// Methods

	// RVA: 0x8C68110 Offset: 0x8C68110 VA: 0x8C68110
	public void .ctor() { }

	// RVA: 0x8C6814C Offset: 0x8C6814C VA: 0x8C6814C Slot: 4
	protected internal override ConfigurationPropertyCollection get_Properties() { }

	// RVA: 0x8C68188 Offset: 0x8C68188 VA: 0x8C68188 Slot: 8
	protected internal override void DeserializeSection(XmlReader xmlReader) { }

	// RVA: 0x8C681C4 Offset: 0x8C681C4 VA: 0x8C681C4 Slot: 5
	protected internal override bool IsModified() { }

	// RVA: 0x8C68200 Offset: 0x8C68200 VA: 0x8C68200 Slot: 6
	protected internal override void Reset(ConfigurationElement parentSection) { }

	// RVA: 0x8C6823C Offset: 0x8C6823C VA: 0x8C6823C Slot: 7
	protected internal override void ResetModified() { }

	// RVA: 0x8C68278 Offset: 0x8C68278 VA: 0x8C68278 Slot: 9
	protected internal override string SerializeSection(ConfigurationElement parentSection, string name, ConfigurationSaveMode saveMode) { }
}
