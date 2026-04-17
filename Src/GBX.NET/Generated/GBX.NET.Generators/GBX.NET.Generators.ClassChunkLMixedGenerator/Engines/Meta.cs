namespace GBX.NET.Engines.Meta
{
    [Class(0x2F0D9000)]
    public partial class NPlugStaticObjectModel_SInstanceParams : SMetaPtr, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x2F0D9000;

        private float phase01;
        public float Phase01 { get => phase01; set => phase01 = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.VersionInt32(this);
            rw.Single(ref phase01);
        }
    }

    [Class(0x2F0C8000)]
    public partial class NPlugDyna_SPrefabConstraintParams : SMetaPtr, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x2F0C8000;

        private int ent1;
        public int Ent1 { get => ent1; set => ent1 = value; }

        private int ent2;
        public int Ent2 { get => ent2; set => ent2 = value; }

        private Vec3 pos1;
        public Vec3 Pos1 { get => pos1; set => pos1 = value; }

        private Vec3 pos2;
        public Vec3 Pos2 { get => pos2; set => pos2 = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.VersionInt32(this);
            rw.Int32(ref ent1);
            rw.Int32(ref ent2);
            rw.Vec3(ref pos1);
            rw.Vec3(ref pos2);
        }
    }

    [Class(0x2F0A9000)]
    public partial class NPlugItemPlacement_SPlacement : SMetaPtr, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x2F0A9000;

        private int iLayout;
        public int ILayout { get => iLayout; set => iLayout = value; }

        private NPlugItemPlacement_SPlacementOption[]? options;
        public NPlugItemPlacement_SPlacementOption[]? Options { get => options; set => options = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.VersionInt32(this);
            rw.Int32(ref iLayout);
            rw.ArrayReadableWritable<NPlugItemPlacement_SPlacementOption>(ref options!);
        }
    }

    [Class(0x2F0B6000)]
    public partial class NPlugDynaObjectModel_SInstanceParams : SMetaPtr, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x2F0B6000;

        private float periodSc;
        public float PeriodSc { get => periodSc; set => periodSc = value; }

        private int textureId;
        public int TextureId { get => textureId; set => textureId = value; }

        private bool isKinematic;
        public bool IsKinematic { get => isKinematic; set => isKinematic = value; }

        private float periodScMax;
        public float PeriodScMax { get => periodScMax; set => periodScMax = value; }

        private float phase01;
        public float Phase01 { get => phase01; set => phase01 = value; }

        private float phase01Max;
        public float Phase01Max { get => phase01Max; set => phase01Max = value; }

        private bool castStaticShadow;
        public bool CastStaticShadow { get => castStaticShadow; set => castStaticShadow = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.VersionInt32(this);
            rw.Single(ref periodSc);
            rw.Int32(ref textureId);
            rw.Boolean(ref isKinematic);
            if (Version>=1)
            {
                rw.Single(ref periodScMax);
                rw.Single(ref phase01);
                rw.Single(ref phase01Max);
                if (Version>=2)
                {
                    rw.Boolean(ref castStaticShadow);
                }
            }
        }
    }

    [Class(0x2F0D8000)]
    public partial class NPlugItemPlacement_SPlacementGroup : SMetaPtr, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x2F0D8000;

        private NPlugItemPlacement_SPlacement[]? placements;
        public NPlugItemPlacement_SPlacement[]? Placements { get => placements; set => placements = value; }

        private short[]? u01;
        public short[]? U01 { get => u01; set => u01 = value; }

        private TransQuat[]? u02;
        public TransQuat[]? U02 { get => u02; set => u02 = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.VersionInt32(this);
            rw.ArrayReadableWritable<NPlugItemPlacement_SPlacement>(ref placements!);
            rw.Array<short>(ref u01!);
            rw.Array<TransQuat>(ref u02!);
        }
    }

    [Class(0x2F0CA000)]
    public partial class NPlugDyna_SKinematicConstraint : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x2F0CA000;

        private int subVersion;
        public int SubVersion { get => subVersion; set => subVersion = value; }

        private AnimFunc? transAnimFunc;
        public AnimFunc? TransAnimFunc { get => transAnimFunc; set => transAnimFunc = value; }

        private AnimFunc? rotAnimFunc;
        public AnimFunc? RotAnimFunc { get => rotAnimFunc; set => rotAnimFunc = value; }

        private EShaderTcType shaderTcType;
        public EShaderTcType ShaderTcType { get => shaderTcType; set => shaderTcType = value; }

        private int shaderTcVersion;
        public int ShaderTcVersion { get => shaderTcVersion; set => shaderTcVersion = value; }

        private AnimFuncNat[]? shaderTcAnimFunc;
        public AnimFuncNat[]? ShaderTcAnimFunc { get => shaderTcAnimFunc; set => shaderTcAnimFunc = value; }

        private TransSubTextureIn? shaderTcDataTransSub;
        public TransSubTextureIn? ShaderTcDataTransSub { get => shaderTcDataTransSub; set => shaderTcDataTransSub = value; }

        private EAxis transAxis;
        public EAxis TransAxis { get => transAxis; set => transAxis = value; }

        private float transMin;
        public float TransMin { get => transMin; set => transMin = value; }

        private float transMax;
        public float TransMax { get => transMax; set => transMax = value; }

        private EAxis rotAxis;
        public EAxis RotAxis { get => rotAxis; set => rotAxis = value; }

        private float angleMinDeg;
        public float AngleMinDeg { get => angleMinDeg; set => angleMinDeg = value; }

        private float angleMaxDeg;
        public float AngleMaxDeg { get => angleMaxDeg; set => angleMaxDeg = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.VersionInt32(this);
            rw.Int32(ref subVersion);
            rw.ReadableWritable<AnimFunc>(ref transAnimFunc);
            rw.ReadableWritable<AnimFunc>(ref rotAnimFunc);
            rw.EnumInt32<EShaderTcType>(ref shaderTcType);
            rw.Int32(ref shaderTcVersion);
            rw.ArrayReadableWritable<AnimFuncNat>(ref shaderTcAnimFunc!);
            if ((int)ShaderTcType==1)
            {
                rw.ReadableWritable<TransSubTextureIn>(ref shaderTcDataTransSub);
            }
            rw.EnumByte<EAxis>(ref transAxis);
            rw.Single(ref transMin);
            rw.Single(ref transMax);
            rw.EnumByte<EAxis>(ref rotAxis);
            rw.Single(ref angleMinDeg);
            rw.Single(ref angleMaxDeg);
        }

        public sealed partial class AnimFunc : IReadableWritable
        {

            private bool isDuration;
            public bool IsDuration { get => isDuration; set => isDuration = value; }

            private SubAnimFunc[]? subFuncs;
            public SubAnimFunc[]? SubFuncs { get => subFuncs; set => subFuncs = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Boolean(ref isDuration);
                rw.ArrayReadableWritable<SubAnimFunc>(ref subFuncs!);
            }
        }

        public sealed partial class TransSubTextureIn : IReadableWritable
        {

            private int nbSubTexture;
            public int NbSubTexture { get => nbSubTexture; set => nbSubTexture = value; }

            private int nbSubTexturePerLine;
            public int NbSubTexturePerLine { get => nbSubTexturePerLine; set => nbSubTexturePerLine = value; }

            private int nbSubTexturePerColumn;
            public int NbSubTexturePerColumn { get => nbSubTexturePerColumn; set => nbSubTexturePerColumn = value; }

            private bool topToBottom;
            public bool TopToBottom { get => topToBottom; set => topToBottom = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref nbSubTexture);
                rw.Int32(ref nbSubTexturePerLine);
                rw.Int32(ref nbSubTexturePerColumn);
                rw.Boolean(ref topToBottom);
            }
        }

        public sealed partial class SubAnimFunc : IReadableWritable
        {

            private AnimEase ease;
            public AnimEase Ease { get => ease; set => ease = value; }

            private bool reverse;
            public bool Reverse { get => reverse; set => reverse = value; }

            private TimeInt32 duration;
            public TimeInt32 Duration { get => duration; set => duration = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.EnumByte<AnimEase>(ref ease);
                rw.Boolean(ref reverse, asByte: true);
                rw.TimeInt32(ref duration);
            }
        }

        public sealed partial class AnimFuncNat : IReadableWritable
        {

            private TimeInt32 duration;
            public TimeInt32 Duration { get => duration; set => duration = value; }

            private int textureId;
            public int TextureId { get => textureId; set => textureId = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeInt32(ref duration);
                rw.Int32(ref textureId);
            }
        }

        public enum EShaderTcType
        {
            None,
            TransSubTexture,
        }

        public enum AnimEase
        {
            Constant,
            Linear,
            QuadIn,
            QuadOut,
            QuadInOut,
            CubicIn,
            CubicOut,
            CubicInOut,
            QuartIn,
            QuartOut,
            QuartInOut,
            QuintIn,
            QuintOut,
            QuintInOut,
            SineIn,
            SineOut,
            SineInOut,
            ExpIn,
            ExpOut,
            ExpInOut,
            CircIn,
            CircOut,
            CircInOut,
            BackIn,
            BackOut,
            BackInOut,
            ElasticIn,
            ElasticOut,
            ElasticInOut,
            ElasticIn2,
            ElasticOut2,
            ElasticInOut2,
            BounceIn,
            BounceOut,
            BounceInOut,
        }

        public enum EAxis
        {
            X,
            Y,
            Z,
        }
    }

    [Class(0x2F0CB000)]
    public partial class NSceneDynaVis_SMgr : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2F0CB000;
    }

    [Class(0x2F0BC000)]
    public partial class NPlugItem_SVariantList : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x2F0BC000;

        private NPlugItem_SVariant[]? variants;
        public NPlugItem_SVariant[]? Variants { get => variants; set => variants = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.VersionInt32(this);
            rw.ArrayReadableWritable<NPlugItem_SVariant>(ref variants!, version: Version);
        }
    }

}
