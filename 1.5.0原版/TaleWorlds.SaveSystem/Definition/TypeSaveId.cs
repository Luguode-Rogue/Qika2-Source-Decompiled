using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x0200006F RID: 111
	public class TypeSaveId : SaveId
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0001151E File Offset: 0x0000F71E
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x00011526 File Offset: 0x0000F726
		public int Id { get; private set; }

		// Token: 0x060003C9 RID: 969 RVA: 0x00011530 File Offset: 0x0000F730
		public TypeSaveId(int id)
		{
			this.Id = id;
			this._stringId = this.Id.ToString();
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0001155E File Offset: 0x0000F75E
		public override string GetStringId()
		{
			return this._stringId;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00011566 File Offset: 0x0000F766
		public override void WriteTo(IWriter writer)
		{
			writer.WriteByte(0);
			writer.WriteInt(this.Id);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0001157B File Offset: 0x0000F77B
		public static TypeSaveId ReadFrom(IReader reader)
		{
			return new TypeSaveId(reader.ReadInt());
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00011588 File Offset: 0x0000F788
		public override int GetSizeInBytes()
		{
			return 5;
		}

		// Token: 0x04000125 RID: 293
		private readonly string _stringId;
	}
}
