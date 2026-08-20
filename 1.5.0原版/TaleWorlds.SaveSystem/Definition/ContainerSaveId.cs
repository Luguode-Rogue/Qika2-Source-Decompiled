using System;
using System.Collections.Generic;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x0200005A RID: 90
	public class ContainerSaveId : SaveId
	{
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0000D596 File Offset: 0x0000B796
		// (set) Token: 0x06000305 RID: 773 RVA: 0x0000D59E File Offset: 0x0000B79E
		public ContainerType ContainerType { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0000D5A7 File Offset: 0x0000B7A7
		// (set) Token: 0x06000307 RID: 775 RVA: 0x0000D5AF File Offset: 0x0000B7AF
		public SaveId KeyId { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000D5B8 File Offset: 0x0000B7B8
		// (set) Token: 0x06000309 RID: 777 RVA: 0x0000D5C0 File Offset: 0x0000B7C0
		public SaveId ValueId { get; set; }

		// Token: 0x0600030A RID: 778 RVA: 0x0000D5C9 File Offset: 0x0000B7C9
		public ContainerSaveId(ContainerType containerType, SaveId elementId)
		{
			this.ContainerType = containerType;
			this.KeyId = elementId;
			this._stringId = this.CalculateStringId();
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000D5EB File Offset: 0x0000B7EB
		public ContainerSaveId(ContainerType containerType, SaveId keyId, SaveId valueId)
		{
			this.ContainerType = containerType;
			this.KeyId = keyId;
			this.ValueId = valueId;
			this._stringId = this.CalculateStringId();
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000D614 File Offset: 0x0000B814
		private string CalculateStringId()
		{
			string result;
			if (this.ContainerType == ContainerType.Dictionary)
			{
				string stringId = this.KeyId.GetStringId();
				string stringId2 = this.ValueId.GetStringId();
				result = string.Concat(new object[]
				{
					"C(",
					(int)this.ContainerType,
					")-(",
					stringId,
					",",
					stringId2,
					")"
				});
			}
			else
			{
				string stringId3 = this.KeyId.GetStringId();
				result = string.Concat(new object[]
				{
					"C(",
					(int)this.ContainerType,
					")-(",
					stringId3,
					")"
				});
			}
			return result;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000D6CF File Offset: 0x0000B8CF
		public override string GetStringId()
		{
			return this._stringId;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000D6D7 File Offset: 0x0000B8D7
		public override void WriteTo(IWriter writer)
		{
			writer.WriteByte(2);
			writer.WriteByte((byte)this.ContainerType);
			this.KeyId.WriteTo(writer);
			if (this.ContainerType == ContainerType.Dictionary)
			{
				this.ValueId.WriteTo(writer);
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000D710 File Offset: 0x0000B910
		public static ContainerSaveId ReadFrom(IReader reader)
		{
			ContainerType containerType = (ContainerType)reader.ReadByte();
			int num = (containerType == ContainerType.Dictionary) ? 2 : 1;
			List<SaveId> list = new List<SaveId>();
			for (int i = 0; i < num; i++)
			{
				SaveId item = null;
				byte b = reader.ReadByte();
				if (b == 0)
				{
					item = TypeSaveId.ReadFrom(reader);
				}
				else if (b == 1)
				{
					item = GenericSaveId.ReadFrom(reader);
				}
				else if (b == 2)
				{
					item = ContainerSaveId.ReadFrom(reader);
				}
				list.Add(item);
			}
			SaveId keyId = list[0];
			SaveId valueId = (list.Count > 1) ? list[1] : null;
			return new ContainerSaveId(containerType, keyId, valueId);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000D7A8 File Offset: 0x0000B9A8
		public override int GetSizeInBytes()
		{
			int num = 2 + this.KeyId.GetSizeInBytes();
			if (this.ContainerType == ContainerType.Dictionary)
			{
				num += this.ValueId.GetSizeInBytes();
			}
			return num;
		}

		// Token: 0x040000DD RID: 221
		private readonly string _stringId;
	}
}
