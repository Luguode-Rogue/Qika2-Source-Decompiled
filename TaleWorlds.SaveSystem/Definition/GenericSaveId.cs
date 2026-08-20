using System;
using System.Collections.Generic;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000062 RID: 98
	internal class GenericSaveId : SaveId
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600034C RID: 844 RVA: 0x0000EA97 File Offset: 0x0000CC97
		// (set) Token: 0x0600034D RID: 845 RVA: 0x0000EA9F File Offset: 0x0000CC9F
		public SaveId BaseId { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0000EAA8 File Offset: 0x0000CCA8
		// (set) Token: 0x0600034F RID: 847 RVA: 0x0000EAB0 File Offset: 0x0000CCB0
		public SaveId[] GenericTypeIDs { get; set; }

		// Token: 0x06000350 RID: 848 RVA: 0x0000EAB9 File Offset: 0x0000CCB9
		public GenericSaveId(TypeSaveId baseId, SaveId[] saveIds)
		{
			this.BaseId = baseId;
			this.GenericTypeIDs = saveIds;
			this._stringId = this.CalculateStringId();
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000EADC File Offset: 0x0000CCDC
		private string CalculateStringId()
		{
			string text = "";
			for (int i = 0; i < this.GenericTypeIDs.Length; i++)
			{
				if (i != 0)
				{
					text += ",";
				}
				SaveId saveId = this.GenericTypeIDs[i];
				text += saveId.GetStringId();
			}
			return string.Concat(new string[]
			{
				"G(",
				this.BaseId.GetStringId(),
				")-(",
				text,
				")"
			});
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000EB5C File Offset: 0x0000CD5C
		public override string GetStringId()
		{
			return this._stringId;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000EB64 File Offset: 0x0000CD64
		public override void WriteTo(IWriter writer)
		{
			writer.WriteByte(1);
			this.BaseId.WriteTo(writer);
			writer.WriteByte((byte)this.GenericTypeIDs.Length);
			for (int i = 0; i < this.GenericTypeIDs.Length; i++)
			{
				this.GenericTypeIDs[i].WriteTo(writer);
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000EBB4 File Offset: 0x0000CDB4
		public static GenericSaveId ReadFrom(IReader reader)
		{
			reader.ReadByte();
			TypeSaveId baseId = TypeSaveId.ReadFrom(reader);
			byte b = reader.ReadByte();
			List<SaveId> list = new List<SaveId>();
			for (int i = 0; i < (int)b; i++)
			{
				SaveId item = null;
				byte b2 = reader.ReadByte();
				if (b2 == 0)
				{
					item = TypeSaveId.ReadFrom(reader);
				}
				else if (b2 == 1)
				{
					item = GenericSaveId.ReadFrom(reader);
				}
				else if (b2 == 2)
				{
					item = ContainerSaveId.ReadFrom(reader);
				}
				list.Add(item);
			}
			return new GenericSaveId(baseId, list.ToArray());
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000EC34 File Offset: 0x0000CE34
		public override int GetSizeInBytes()
		{
			int num = 2 + this.BaseId.GetSizeInBytes();
			for (int i = 0; i < this.GenericTypeIDs.Length; i++)
			{
				SaveId saveId = this.GenericTypeIDs[i];
				num += saveId.GetSizeInBytes();
			}
			return num;
		}

		// Token: 0x040000FC RID: 252
		private readonly string _stringId;
	}
}
