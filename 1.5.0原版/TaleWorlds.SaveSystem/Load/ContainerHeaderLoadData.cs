using System;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem.Definition;

namespace TaleWorlds.SaveSystem.Load
{
	// Token: 0x02000035 RID: 53
	public class ContainerHeaderLoadData
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000AE0A File Offset: 0x0000900A
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0000AE12 File Offset: 0x00009012
		public int Id { get; private set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600021A RID: 538 RVA: 0x0000AE1B File Offset: 0x0000901B
		// (set) Token: 0x0600021B RID: 539 RVA: 0x0000AE23 File Offset: 0x00009023
		public object Target { get; private set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600021C RID: 540 RVA: 0x0000AE2C File Offset: 0x0000902C
		// (set) Token: 0x0600021D RID: 541 RVA: 0x0000AE34 File Offset: 0x00009034
		public LoadContext Context { get; private set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600021E RID: 542 RVA: 0x0000AE3D File Offset: 0x0000903D
		// (set) Token: 0x0600021F RID: 543 RVA: 0x0000AE45 File Offset: 0x00009045
		public ContainerDefinition TypeDefinition { get; private set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000AE4E File Offset: 0x0000904E
		// (set) Token: 0x06000221 RID: 545 RVA: 0x0000AE56 File Offset: 0x00009056
		public SaveId SaveId { get; private set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000AE5F File Offset: 0x0000905F
		// (set) Token: 0x06000223 RID: 547 RVA: 0x0000AE67 File Offset: 0x00009067
		public int ElementCount { get; private set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0000AE70 File Offset: 0x00009070
		// (set) Token: 0x06000225 RID: 549 RVA: 0x0000AE78 File Offset: 0x00009078
		public ContainerType ContainerType { get; private set; }

		// Token: 0x06000226 RID: 550 RVA: 0x0000AE81 File Offset: 0x00009081
		public ContainerHeaderLoadData(LoadContext context, int id)
		{
			this.Context = context;
			this.Id = id;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000AE97 File Offset: 0x00009097
		public bool GetObjectTypeDefinition()
		{
			this.TypeDefinition = (this.Context.DefinitionContext.TryGetTypeDefinition(this.SaveId) as ContainerDefinition);
			return this.TypeDefinition != null;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000AEC4 File Offset: 0x000090C4
		public void CreateObject()
		{
			Type type = this.TypeDefinition.Type;
			if (this.ContainerType == ContainerType.Array)
			{
				this.Target = Activator.CreateInstance(type, new object[]
				{
					this.ElementCount
				});
				return;
			}
			if (this.ContainerType == ContainerType.List)
			{
				this.Target = Activator.CreateInstance(typeof(MBList<>).MakeGenericType(type.GetGenericArguments()));
				return;
			}
			this.Target = Activator.CreateInstance(type);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000AF40 File Offset: 0x00009140
		public void InitialieReaders(SaveEntryFolder saveEntryFolder)
		{
			BinaryReader binaryReader = saveEntryFolder.GetEntry(new EntryId(-1, SaveEntryExtension.Object)).GetBinaryReader();
			this.SaveId = SaveId.ReadSaveIdFrom(binaryReader);
			this.ContainerType = (ContainerType)binaryReader.ReadByte();
			this.ElementCount = binaryReader.ReadInt();
		}
	}
}
