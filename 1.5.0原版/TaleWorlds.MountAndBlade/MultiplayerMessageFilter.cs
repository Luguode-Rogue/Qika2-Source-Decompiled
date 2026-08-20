using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002EE RID: 750
	[Flags]
	public enum MultiplayerMessageFilter : ulong
	{
		// Token: 0x040010C7 RID: 4295
		None = 0UL,
		// Token: 0x040010C8 RID: 4296
		Peers = 1UL,
		// Token: 0x040010C9 RID: 4297
		Messaging = 2UL,
		// Token: 0x040010CA RID: 4298
		Items = 4UL,
		// Token: 0x040010CB RID: 4299
		General = 8UL,
		// Token: 0x040010CC RID: 4300
		Equipment = 16UL,
		// Token: 0x040010CD RID: 4301
		EquipmentDetailed = 32UL,
		// Token: 0x040010CE RID: 4302
		Formations = 64UL,
		// Token: 0x040010CF RID: 4303
		Agents = 128UL,
		// Token: 0x040010D0 RID: 4304
		AgentsDetailed = 256UL,
		// Token: 0x040010D1 RID: 4305
		Mission = 512UL,
		// Token: 0x040010D2 RID: 4306
		MissionDetailed = 1024UL,
		// Token: 0x040010D3 RID: 4307
		AgentAnimations = 2048UL,
		// Token: 0x040010D4 RID: 4308
		SiegeWeapons = 4096UL,
		// Token: 0x040010D5 RID: 4309
		MissionObjects = 8192UL,
		// Token: 0x040010D6 RID: 4310
		MissionObjectsDetailed = 16384UL,
		// Token: 0x040010D7 RID: 4311
		SiegeWeaponsDetailed = 32768UL,
		// Token: 0x040010D8 RID: 4312
		Orders = 65536UL,
		// Token: 0x040010D9 RID: 4313
		GameMode = 131072UL,
		// Token: 0x040010DA RID: 4314
		Administration = 262144UL,
		// Token: 0x040010DB RID: 4315
		Particles = 524288UL,
		// Token: 0x040010DC RID: 4316
		RPC = 1048576UL,
		// Token: 0x040010DD RID: 4317
		All = 4294967295UL,
		// Token: 0x040010DE RID: 4318
		LightLogging = 139913UL,
		// Token: 0x040010DF RID: 4319
		NormalLogging = 1979037UL,
		// Token: 0x040010E0 RID: 4320
		AllWithoutDetails = 2044639UL
	}
}
