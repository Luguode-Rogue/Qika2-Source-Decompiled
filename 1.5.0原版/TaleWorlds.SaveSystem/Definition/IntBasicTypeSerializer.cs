using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000044 RID: 68
	internal class IntBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002A8 RID: 680 RVA: 0x0000D041 File Offset: 0x0000B241
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			writer.WriteInt((int)value);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000D04F File Offset: 0x0000B24F
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return reader.ReadInt();
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000D05C File Offset: 0x0000B25C
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 4;
		}
	}
}
