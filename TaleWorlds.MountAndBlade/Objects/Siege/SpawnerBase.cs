using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Objects.Siege
{
	// Token: 0x020003BF RID: 959
	public class SpawnerBase : ScriptComponentBehavior
	{
		// Token: 0x060035E9 RID: 13801 RVA: 0x000DE459 File Offset: 0x000DC659
		protected internal override bool OnCheckForProblems()
		{
			return !this._spawnerEditorHelper.IsValid;
		}

		// Token: 0x060035EA RID: 13802 RVA: 0x000DE469 File Offset: 0x000DC669
		public virtual void AssignParameters(SpawnerEntityMissionHelper _spawnerMissionHelper)
		{
			Debug.FailedAssert("Please override 'AssignParameters' function in the derived class.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Siege\\SpawnerBase.cs", "AssignParameters", 40);
		}

		// Token: 0x04001716 RID: 5910
		[EditorVisibleScriptComponentVariable(true)]
		public string ToBeSpawnedOverrideName = "";

		// Token: 0x04001717 RID: 5911
		[EditorVisibleScriptComponentVariable(true)]
		public string ToBeSpawnedOverrideNameForFireVersion = "";

		// Token: 0x04001718 RID: 5912
		protected SpawnerEntityEditorHelper _spawnerEditorHelper;

		// Token: 0x04001719 RID: 5913
		protected SpawnerEntityMissionHelper _spawnerMissionHelper;

		// Token: 0x0400171A RID: 5914
		protected SpawnerEntityMissionHelper _spawnerMissionHelperFire;

		// Token: 0x02000688 RID: 1672
		public class SpawnerPermissionField : EditorVisibleScriptComponentVariable
		{
			// Token: 0x060041D2 RID: 16850 RVA: 0x000FE06D File Offset: 0x000FC26D
			public SpawnerPermissionField() : base(false)
			{
			}
		}
	}
}
