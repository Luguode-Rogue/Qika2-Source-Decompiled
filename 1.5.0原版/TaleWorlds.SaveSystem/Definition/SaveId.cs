using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x0200006A RID: 106
	public abstract class SaveId
	{
		// Token: 0x06000398 RID: 920
		public abstract string GetStringId();

		// Token: 0x06000399 RID: 921 RVA: 0x00010E38 File Offset: 0x0000F038
		public override int GetHashCode()
		{
			return this.GetStringId().GetHashCode();
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00010E45 File Offset: 0x0000F045
		public override bool Equals(object obj)
		{
			return obj != null && !(obj.GetType() != base.GetType()) && this.GetStringId() == ((SaveId)obj).GetStringId();
		}

		// Token: 0x0600039B RID: 923
		public abstract void WriteTo(IWriter writer);

		// Token: 0x0600039C RID: 924 RVA: 0x00010E78 File Offset: 0x0000F078
		public static SaveId ReadSaveIdFrom(IReader reader)
		{
			byte b = reader.ReadByte();
			SaveId result = null;
			if (b == 0)
			{
				result = TypeSaveId.ReadFrom(reader);
			}
			else if (b == 1)
			{
				result = GenericSaveId.ReadFrom(reader);
			}
			else if (b == 2)
			{
				result = ContainerSaveId.ReadFrom(reader);
			}
			return result;
		}

		// Token: 0x0600039D RID: 925
		public abstract int GetSizeInBytes();
	}
}
