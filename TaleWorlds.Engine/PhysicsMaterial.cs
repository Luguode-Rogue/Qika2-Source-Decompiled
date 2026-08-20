using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.Engine
{
	// Token: 0x02000078 RID: 120
	[EngineStruct("int", false, null)]
	public readonly struct PhysicsMaterial
	{
		// Token: 0x06000AA3 RID: 2723 RVA: 0x0000AEC7 File Offset: 0x000090C7
		internal PhysicsMaterial(int index)
		{
			this = default(PhysicsMaterial);
			this.Index = index;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x0000AED7 File Offset: 0x000090D7
		public bool IsValid
		{
			get
			{
				return this.Index >= 0;
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x0000AEE5 File Offset: 0x000090E5
		public PhysicsMaterialFlags GetFlags()
		{
			return PhysicsMaterial.GetFlagsAtIndex(this.Index);
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x0000AEF2 File Offset: 0x000090F2
		public float GetDynamicFriction()
		{
			return PhysicsMaterial.GetDynamicFrictionAtIndex(this.Index);
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x0000AEFF File Offset: 0x000090FF
		public float GetStaticFriction()
		{
			return PhysicsMaterial.GetStaticFrictionAtIndex(this.Index);
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x0000AF0C File Offset: 0x0000910C
		public float GetRestitution()
		{
			return PhysicsMaterial.GetRestitutionAtIndex(this.Index);
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x0000AF19 File Offset: 0x00009119
		public float GetLinearDamping()
		{
			return PhysicsMaterial.GetLinearDampingAtIndex(this.Index);
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x0000AF26 File Offset: 0x00009126
		public float GetAngularDamping()
		{
			return PhysicsMaterial.GetAngularDampingAtIndex(this.Index);
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x0000AF33 File Offset: 0x00009133
		public string Name
		{
			get
			{
				return PhysicsMaterial.GetNameAtIndex(this.Index);
			}
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0000AF40 File Offset: 0x00009140
		public bool Equals(PhysicsMaterial m)
		{
			return this.Index == m.Index;
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0000AF50 File Offset: 0x00009150
		public static int GetMaterialCount()
		{
			return EngineApplicationInterface.IPhysicsMaterial.GetMaterialCount();
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0000AF5C File Offset: 0x0000915C
		public static PhysicsMaterial GetFromName(string id)
		{
			return EngineApplicationInterface.IPhysicsMaterial.GetIndexWithName(id);
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0000AF69 File Offset: 0x00009169
		public static string GetNameAtIndex(int index)
		{
			return EngineApplicationInterface.IPhysicsMaterial.GetMaterialNameAtIndex(index);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0000AF76 File Offset: 0x00009176
		public static PhysicsMaterialFlags GetFlagsAtIndex(int index)
		{
			return EngineApplicationInterface.IPhysicsMaterial.GetFlagsAtIndex(index);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0000AF83 File Offset: 0x00009183
		public static float GetRestitutionAtIndex(int index)
		{
			return EngineApplicationInterface.IPhysicsMaterial.GetRestitutionAtIndex(index);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0000AF90 File Offset: 0x00009190
		public static float GetDynamicFrictionAtIndex(int index)
		{
			return EngineApplicationInterface.IPhysicsMaterial.GetDynamicFrictionAtIndex(index);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0000AF9D File Offset: 0x0000919D
		public static float GetStaticFrictionAtIndex(int index)
		{
			return EngineApplicationInterface.IPhysicsMaterial.GetStaticFrictionAtIndex(index);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0000AFAA File Offset: 0x000091AA
		public static float GetLinearDampingAtIndex(int index)
		{
			return EngineApplicationInterface.IPhysicsMaterial.GetLinearDampingAtIndex(index);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0000AFB7 File Offset: 0x000091B7
		public static float GetAngularDampingAtIndex(int index)
		{
			return EngineApplicationInterface.IPhysicsMaterial.GetAngularDampingAtIndex(index);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0000AFC4 File Offset: 0x000091C4
		public static PhysicsMaterial GetFromIndex(int index)
		{
			return new PhysicsMaterial(index);
		}

		// Token: 0x0400016B RID: 363
		[CustomEngineStructMemberData("ignoredMember", true)]
		public readonly int Index;

		// Token: 0x0400016C RID: 364
		public static readonly PhysicsMaterial InvalidPhysicsMaterial = new PhysicsMaterial(-1);
	}
}
