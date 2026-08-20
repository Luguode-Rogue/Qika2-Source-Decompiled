using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x0200004F RID: 79
	internal class Vec2iBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002D4 RID: 724 RVA: 0x0000D1F4 File Offset: 0x0000B3F4
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			Vec2i vec2i = (Vec2i)value;
			writer.WriteFloat((float)vec2i.Item1);
			writer.WriteFloat((float)vec2i.Item2);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000D224 File Offset: 0x0000B424
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			int x = reader.ReadInt();
			int y = reader.ReadInt();
			return new Vec2i(x, y);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000D249 File Offset: 0x0000B449
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 8;
		}
	}
}
