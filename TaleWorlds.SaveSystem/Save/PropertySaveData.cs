using System;
using TaleWorlds.SaveSystem.Definition;

namespace TaleWorlds.SaveSystem.Save
{
	// Token: 0x0200002D RID: 45
	internal class PropertySaveData : MemberSaveData
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000980B File Offset: 0x00007A0B
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x00009813 File Offset: 0x00007A13
		public PropertyDefinition PropertyDefinition { get; private set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000981C File Offset: 0x00007A1C
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x00009824 File Offset: 0x00007A24
		public MemberTypeId SaveId { get; private set; }

		// Token: 0x060001C9 RID: 457 RVA: 0x0000982D File Offset: 0x00007A2D
		public PropertySaveData(ObjectSaveData objectSaveData, PropertyDefinition propertyDefinition, MemberTypeId saveId) : base(objectSaveData)
		{
			this.PropertyDefinition = propertyDefinition;
			this.SaveId = saveId;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00009844 File Offset: 0x00007A44
		public override void Initialize(TypeDefinitionBase typeDefinition)
		{
			object value = this.PropertyDefinition.GetValue(base.ObjectSaveData.Target);
			base.InitializeData(this.SaveId, this.PropertyDefinition.PropertyInfo.PropertyType, typeDefinition, value);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00009886 File Offset: 0x00007A86
		public override void InitializeAsCustomStruct(int structId)
		{
			base.InitializeDataAsCustomStruct(this.SaveId, structId, base.TypeDefinition);
		}
	}
}
