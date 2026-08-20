using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000184 RID: 388
	public struct TacticalDecision
	{
		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x0004D3CB File Offset: 0x0004B5CB
		// (set) Token: 0x060014E5 RID: 5349 RVA: 0x0004D3D3 File Offset: 0x0004B5D3
		public TacticComponent DecidingComponent { get; private set; }

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x0004D3DC File Offset: 0x0004B5DC
		// (set) Token: 0x060014E7 RID: 5351 RVA: 0x0004D3E4 File Offset: 0x0004B5E4
		public byte DecisionCode { get; private set; }

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060014E8 RID: 5352 RVA: 0x0004D3ED File Offset: 0x0004B5ED
		// (set) Token: 0x060014E9 RID: 5353 RVA: 0x0004D3F5 File Offset: 0x0004B5F5
		public Formation SubjectFormation { get; private set; }

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x0004D3FE File Offset: 0x0004B5FE
		// (set) Token: 0x060014EB RID: 5355 RVA: 0x0004D406 File Offset: 0x0004B606
		public Formation TargetFormation { get; private set; }

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060014EC RID: 5356 RVA: 0x0004D40F File Offset: 0x0004B60F
		// (set) Token: 0x060014ED RID: 5357 RVA: 0x0004D417 File Offset: 0x0004B617
		public WorldPosition? TargetPosition { get; private set; }

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060014EE RID: 5358 RVA: 0x0004D420 File Offset: 0x0004B620
		// (set) Token: 0x060014EF RID: 5359 RVA: 0x0004D428 File Offset: 0x0004B628
		public MissionObject TargetObject { get; private set; }

		// Token: 0x060014F0 RID: 5360 RVA: 0x0004D431 File Offset: 0x0004B631
		public TacticalDecision(TacticComponent decidingComponent, byte decisionCode, Formation subjectFormation = null, Formation targetFormation = null, WorldPosition? targetPosition = null, MissionObject targetObject = null)
		{
			this.DecidingComponent = decidingComponent;
			this.DecisionCode = decisionCode;
			this.SubjectFormation = subjectFormation;
			this.TargetFormation = targetFormation;
			this.TargetPosition = targetPosition;
			this.TargetObject = targetObject;
		}
	}
}
