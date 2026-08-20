using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x0200004E RID: 78
	internal class Vec2BasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002D0 RID: 720 RVA: 0x0000D1C0 File Offset: 0x0000B3C0
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			Vec2 vec = (Vec2)value;
			writer.WriteVec2(vec);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000D1DB File Offset: 0x0000B3DB
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return reader.ReadVec2();
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000D1E8 File Offset: 0x0000B3E8
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 8;
		}
	}
}
