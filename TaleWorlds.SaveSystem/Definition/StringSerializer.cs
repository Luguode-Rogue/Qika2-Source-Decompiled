using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000058 RID: 88
	internal class StringSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002F8 RID: 760 RVA: 0x0000D532 File Offset: 0x0000B732
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0000D534 File Offset: 0x0000B734
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return null;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000D537 File Offset: 0x0000B737
		public int GetSizeInBytes()
		{
			return 0;
		}
	}
}
