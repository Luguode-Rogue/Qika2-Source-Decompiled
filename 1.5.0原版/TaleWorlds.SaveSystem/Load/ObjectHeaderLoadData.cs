using System;
using System.Runtime.Serialization;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem.Definition;

namespace TaleWorlds.SaveSystem.Load
{
	// Token: 0x0200003E RID: 62
	public class ObjectHeaderLoadData
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000C417 File Offset: 0x0000A617
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0000C41F File Offset: 0x0000A61F
		public int Id { get; private set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000C428 File Offset: 0x0000A628
		// (set) Token: 0x0600026B RID: 619 RVA: 0x0000C430 File Offset: 0x0000A630
		public object LoadedObject { get; private set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000C439 File Offset: 0x0000A639
		// (set) Token: 0x0600026D RID: 621 RVA: 0x0000C441 File Offset: 0x0000A641
		public object Target { get; private set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000C44A File Offset: 0x0000A64A
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000C452 File Offset: 0x0000A652
		public short PropertyCount { get; private set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000C45B File Offset: 0x0000A65B
		// (set) Token: 0x06000271 RID: 625 RVA: 0x0000C463 File Offset: 0x0000A663
		public short ChildStructCount { get; private set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000C46C File Offset: 0x0000A66C
		// (set) Token: 0x06000273 RID: 627 RVA: 0x0000C474 File Offset: 0x0000A674
		public TypeDefinition TypeDefinition { get; private set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000C47D File Offset: 0x0000A67D
		// (set) Token: 0x06000275 RID: 629 RVA: 0x0000C485 File Offset: 0x0000A685
		public LoadContext Context { get; private set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000C48E File Offset: 0x0000A68E
		// (set) Token: 0x06000277 RID: 631 RVA: 0x0000C496 File Offset: 0x0000A696
		public SaveId SaveId { get; private set; }

		// Token: 0x06000278 RID: 632 RVA: 0x0000C49F File Offset: 0x0000A69F
		public ObjectHeaderLoadData(LoadContext context, int id)
		{
			this.Context = context;
			this.Id = id;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000C4B8 File Offset: 0x0000A6B8
		public void InitialieReaders(SaveEntryFolder saveEntryFolder)
		{
			BinaryReader binaryReader = saveEntryFolder.GetEntry(new EntryId(-1, SaveEntryExtension.Basics)).GetBinaryReader();
			this.SaveId = SaveId.ReadSaveIdFrom(binaryReader);
			this.PropertyCount = binaryReader.ReadShort();
			this.ChildStructCount = binaryReader.ReadShort();
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000C4FC File Offset: 0x0000A6FC
		public void CreateObject()
		{
			this.TypeDefinition = (this.Context.DefinitionContext.TryGetTypeDefinition(this.SaveId) as TypeDefinition);
			if (this.TypeDefinition != null)
			{
				Type type = this.TypeDefinition.Type;
				this.LoadedObject = FormatterServices.GetUninitializedObject(type);
				this.Target = this.LoadedObject;
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000C556 File Offset: 0x0000A756
		public void AdvancedResolveObject(MetaData metaData, ObjectLoadData objectLoadData)
		{
			this.Target = this.TypeDefinition.AdvancedResolveObject(this.LoadedObject, metaData, objectLoadData);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000C571 File Offset: 0x0000A771
		public void ResolveObject()
		{
			this.Target = this.TypeDefinition.ResolveObject(this.LoadedObject);
		}
	}
}
