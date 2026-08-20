using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000047 RID: 71
	internal class UshortBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002B4 RID: 692 RVA: 0x0000D0B3 File Offset: 0x0000B2B3
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			writer.WriteUShort((ushort)value);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000D0C1 File Offset: 0x0000B2C1
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return reader.ReadUShort();
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000D0CE File Offset: 0x0000B2CE
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 2;
		}
	}
}
