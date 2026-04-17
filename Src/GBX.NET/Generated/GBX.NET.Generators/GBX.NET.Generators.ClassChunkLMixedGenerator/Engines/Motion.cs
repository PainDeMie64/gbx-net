namespace GBX.NET.Engines.Motion
{
    [Class(0x08054000)]
    public partial class CMotionWeather : CMotionManaged, IClass
    {
        [Hexadecimal] public static new uint Id => 0x08054000;
    }

    [Class(0x08041000)]
    public partial class CMotionTrackMobilPitchin : CMotionTrack, IClass
    {
        [Hexadecimal] public static new uint Id => 0x08041000;

        private CMwNod? sea;
        [AppliedWithChunk<Chunk08041002>]
        public CMwNod? Sea { get => sea; set => sea = value; }

        private float flottaison;
        [AppliedWithChunk<Chunk08041002>]
        public float Flottaison { get => flottaison; set => flottaison = value; }

        private float tangage;
        [AppliedWithChunk<Chunk08041002>]
        public float Tangage { get => tangage; set => tangage = value; }

        private float roulis;
        [AppliedWithChunk<Chunk08041002>]
        public float Roulis { get => roulis; set => roulis = value; }

        private float offsetHauteur;
        [AppliedWithChunk<Chunk08041002>]
        public float OffsetHauteur { get => offsetHauteur; set => offsetHauteur = value; }

        private EPitchinMode pitchinMode;
        [AppliedWithChunk<Chunk08041002>]
        public EPitchinMode PitchinMode { get => pitchinMode; set => pitchinMode = value; }

        private float periodDelta;
        [AppliedWithChunk<Chunk08041002>]
        public float PeriodDelta { get => periodDelta; set => periodDelta = value; }

        private float maxAngle;
        [AppliedWithChunk<Chunk08041002>]
        public float MaxAngle { get => maxAngle; set => maxAngle = value; }

        [Chunk(0x08041002)]
        public partial class Chunk08041002 : Chunk<CMotionTrackMobilPitchin>
        {
            public override uint Id => 0x08041002;


            public override void ReadWrite(CMotionTrackMobilPitchin n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref n.sea);
                rw.Single(ref n.flottaison);
                rw.Single(ref n.tangage);
                rw.Single(ref n.roulis);
                rw.Single(ref n.offsetHauteur);
                rw.EnumInt32<EPitchinMode>(ref n.pitchinMode);
                rw.Single(ref n.periodDelta);
                rw.Single(ref n.maxAngle);
            }
        }

        public enum EPitchinMode
        {
            Normal,
            Simple,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x08041002 => new Chunk08041002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x08001000)]
    public abstract partial class CMotion : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x08001000;

        [Chunk(0x08001000)]
        public partial class Chunk08001000 : Chunk<CMotion>
        {
            public override uint Id => 0x08001000;

            public string? U01;

            public override void ReadWrite(CMotion n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x08001000 => new Chunk08001000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0804C000)]
    public partial class CMotionEmitterLeaves : CMotionManaged, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0804C000;

        private CMotionManagerLeaves? managerModel;
        [AppliedWithChunk<Chunk0804C001>]
        public CMotionManagerLeaves? ManagerModel { get => managerModelFile?.GetNode(ref managerModel) ?? managerModel; set => managerModel = value; }
        private Components.GbxRefTableFile? managerModelFile;
        public Components.GbxRefTableFile? ManagerModelFile { get => managerModelFile; set => managerModelFile = value; }
        public CMotionManagerLeaves? GetManagerModel(GbxReadSettings settings = default, bool exceptions = false) => managerModelFile?.GetNode(ref managerModel, settings, exceptions) ?? managerModel;

        private Vec3 pos;
        [AppliedWithChunk<Chunk0804C001>]
        public Vec3 Pos { get => pos; set => pos = value; }

        private Vec3 radius;
        [AppliedWithChunk<Chunk0804C001>]
        public Vec3 Radius { get => radius; set => radius = value; }

        [Chunk(0x0804C001)]
        public partial class Chunk0804C001 : Chunk<CMotionEmitterLeaves>
        {
            public override uint Id => 0x0804C001;


            public override void ReadWrite(CMotionEmitterLeaves n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMotionManagerLeaves>(ref n.managerModel, ref n.managerModelFile);
                rw.Vec3(ref n.pos);
                rw.Vec3(ref n.radius);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0804C001 => new Chunk0804C001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0804E000)]
    public abstract partial class CMotionManaged : CMotion, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0804E000;
    }

    [Class(0x08055000)]
    public partial class CMotionDayTime : CMotion, IClass
    {
        [Hexadecimal] public static new uint Id => 0x08055000;

        [Chunk(0x08055000)]
        public partial class Chunk08055000 : Chunk<CMotionDayTime>
        {
            public override uint Id => 0x08055000;

            public int U01;
            public int U02;
            public int U03;

            public override void ReadWrite(CMotionDayTime n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x08055000 => new Chunk08055000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x08029000)]
    public partial class CMotionCmdBase : CMwCmd, IClass
    {
        [Hexadecimal] public static new uint Id => 0x08029000;

        [Chunk(0x08029002)]
        public partial class Chunk08029002 : Chunk<CMotionCmdBase>
        {
            public override uint Id => 0x08029002;

            public int U01;
            public float U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;

            public override void ReadWrite(CMotionCmdBase n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Single(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x08029002 => new Chunk08029002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x08036000)]
    public partial class CMotionSkelSimple : CMotionTrack, IClass
    {
        [Hexadecimal] public static new uint Id => 0x08036000;
    }

    [Class(0x0804D000)]
    public partial class CMotionManagerLeaves : CMotionManager, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0804D000;

        private CSceneMobilLeaves? mobilLeaves;
        [AppliedWithChunk<Chunk0804C000>]
        public CSceneMobilLeaves? MobilLeaves { get => mobilLeaves; set => mobilLeaves = value; }

        [Chunk(0x0804C000)]
        public partial class Chunk0804C000 : Chunk<CMotionManagerLeaves>
        {
            public override uint Id => 0x0804C000;


            public override void ReadWrite(CMotionManagerLeaves n, GbxReaderWriter rw)
            {
                rw.NodeRef<CSceneMobilLeaves>(ref n.mobilLeaves);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0804C000 => new Chunk0804C000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x08028000)]
    public partial class CMotions : CMotion, IClass
    {
        [Hexadecimal] public static new uint Id => 0x08028000;

        private List<CMotion>? motions;
        [AppliedWithChunk<Chunk08028001>]
        public List<CMotion>? Motions { get => motions; set => motions = value; }

        [Chunk(0x08028001)]
        public partial class Chunk08028001 : Chunk<CMotions>
        {
            public override uint Id => 0x08028001;


            public override void ReadWrite(CMotions n, GbxReaderWriter rw)
            {
                rw.ListNodeRef<CMotion>(ref n.motions!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x08028001 => new Chunk08028001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0804B000)]
    public abstract partial class CMotionManager : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0804B000;
    }

    [Class(0x08033000)]
    public partial class CMotionTrack : CMwCmdContainer, IClass
    {
        [Hexadecimal] public static new uint Id => 0x08033000;
    }

    [Class(0x08034000)]
    public partial class CMotionPlayer : CMotion, IClass
    {
        [Hexadecimal] public static new uint Id => 0x08034000;

        private CMotionCmdBase? @base;
        [AppliedWithChunk<Chunk08034004>]
        public CMotionCmdBase? Base { get => @base; set => @base = value; }

        private List<CMotionTrack>? tracks;
        [AppliedWithChunk<Chunk08034004>]
        public List<CMotionTrack>? Tracks { get => tracks; set => tracks = value; }

        [Chunk(0x08034004)]
        public partial class Chunk08034004 : Chunk<CMotionPlayer>
        {
            public override uint Id => 0x08034004;

            public int U01;
            public bool U02;
            public string? U03;

            public override void ReadWrite(CMotionPlayer n, GbxReaderWriter rw)
            {
                rw.Node<CMotionCmdBase>(ref n.@base);
                rw.Int32(ref U01); // SavePlayState?
                rw.Boolean(ref U02); // IsPlaying?
                rw.Id(ref U03);
                rw.ListNodeRef<CMotionTrack>(ref n.tracks!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x08034004 => new Chunk08034004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0802B000)]
    public partial class CMotionShader : CMotionTrack, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0802B000;

        [Chunk(0x0802B000)]
        public partial class Chunk0802B000 : Chunk<CMotionShader>
        {
            public override uint Id => 0x0802B000;

            public int U01;
            public int U02;
            public int U03;

            public override void ReadWrite(CMotionShader n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0802B000 => new Chunk0802B000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x08037000)]
    public partial class CMotionSkel : CMotionSkelSimple, IClass
    {
        [Hexadecimal] public static new uint Id => 0x08037000;

        private CFuncKeysSkel? keysSkel;
        [AppliedWithChunk<Chunk08037000>]
        public CFuncKeysSkel? KeysSkel { get => keysSkel; set => keysSkel = value; }

        [Chunk(0x08037000)]
        public partial class Chunk08037000 : Chunk<CMotionSkel>
        {
            public override uint Id => 0x08037000;


            public override void ReadWrite(CMotionSkel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysSkel>(ref n.keysSkel);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x08037000 => new Chunk08037000(),
            _ => base.NewChunk(chunkId),
        };
    }

}
