using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000302 RID: 770
	public static class CompressionMatchmaker
	{
		// Token: 0x0400111F RID: 4383
		public static CompressionInfo.Integer KillDeathAssistCountCompressionInfo = new CompressionInfo.Integer(-1000, 100000, true);

		// Token: 0x04001120 RID: 4384
		public static CompressionInfo.Float MissionTimeCompressionInfo = new CompressionInfo.Float(-5f, 86400f, 20);

		// Token: 0x04001121 RID: 4385
		public static CompressionInfo.Float MissionTimeLowPrecisionCompressionInfo = new CompressionInfo.Float(-5f, 12, 4f);

		// Token: 0x04001122 RID: 4386
		public static CompressionInfo.Integer MissionCurrentStateCompressionInfo = new CompressionInfo.Integer(0, 6);

		// Token: 0x04001123 RID: 4387
		public static CompressionInfo.Integer ScoreCompressionInfo = new CompressionInfo.Integer(-1000000, 21);
	}
}
