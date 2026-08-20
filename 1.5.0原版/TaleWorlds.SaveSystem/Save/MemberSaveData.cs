using System;
using TaleWorlds.SaveSystem.Definition;

namespace TaleWorlds.SaveSystem.Save
{
	// Token: 0x0200002B RID: 43
	internal abstract class MemberSaveData : VariableSaveData
	{
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600019D RID: 413 RVA: 0x000089A8 File Offset: 0x00006BA8
		// (set) Token: 0x0600019E RID: 414 RVA: 0x000089B0 File Offset: 0x00006BB0
		public ObjectSaveData ObjectSaveData { get; private set; }

		// Token: 0x0600019F RID: 415 RVA: 0x000089B9 File Offset: 0x00006BB9
		protected MemberSaveData(ObjectSaveData objectSaveData) : base(objectSaveData.Context)
		{
			this.ObjectSaveData = objectSaveData;
		}

		// Token: 0x060001A0 RID: 416
		public abstract void Initialize(TypeDefinitionBase typeDefinition);

		// Token: 0x060001A1 RID: 417
		public abstract void InitializeAsCustomStruct(int structId);
	}
}
