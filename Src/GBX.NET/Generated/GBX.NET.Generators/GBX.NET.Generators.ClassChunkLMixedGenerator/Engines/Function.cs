namespace GBX.NET.Engines.Function
{
    [Class(0x05045000)]
    public partial class CFuncDayTime : CFunc, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05045000;
    }

    [Class(0x05002000)]
    public partial class CFuncKeys : CFunc, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05002000;

        private float[]? xs;
        [AppliedWithChunk<Chunk05002001>]
        public float[]? Xs { get => xs; set => xs = value; }

        [Chunk(0x05002001)]
        public partial class Chunk05002001 : Chunk<CFuncKeys>
        {
            public override uint Id => 0x05002001;


            public override void ReadWrite(CFuncKeys n, GbxReaderWriter rw)
            {
                rw.Array<float>(ref n.xs!);
            }
        }

        [Chunk(0x05002003)]
        public partial class Chunk05002003 : Chunk<CFuncKeys>
        {
            public override uint Id => 0x05002003;

            public string? U01;

            public override void ReadWrite(CFuncKeys n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x05002001 => new Chunk05002001(),
            0x05002003 => new Chunk05002003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0501A000)]
    public partial class CFuncKeysReal : CFuncKeys, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0501A000;

        private float[]? ys;
        [AppliedWithChunk<Chunk0501A000>]
        [AppliedWithChunk<Chunk0501A001>]
        [AppliedWithChunk<Chunk0501A002>]
        public float[]? Ys { get => ys; set => ys = value; }

        private ERealInterp realInterp;
        [AppliedWithChunk<Chunk0501A001>]
        [AppliedWithChunk<Chunk0501A002>]
        public ERealInterp RealInterp { get => realInterp; set => realInterp = value; }

        private bool forceTangentMinX;
        [AppliedWithChunk<Chunk0501A002>]
        public bool ForceTangentMinX { get => forceTangentMinX; set => forceTangentMinX = value; }

        private bool forceTangentMaxX;
        [AppliedWithChunk<Chunk0501A002>]
        public bool ForceTangentMaxX { get => forceTangentMaxX; set => forceTangentMaxX = value; }

        private float forcedTangentMinX;
        [AppliedWithChunk<Chunk0501A002>]
        public float ForcedTangentMinX { get => forcedTangentMinX; set => forcedTangentMinX = value; }

        private float forcedTangentMaxX;
        [AppliedWithChunk<Chunk0501A002>]
        public float ForcedTangentMaxX { get => forcedTangentMaxX; set => forcedTangentMaxX = value; }

        [Chunk(0x0501A000)]
        public partial class Chunk0501A000 : Chunk<CFuncKeysReal>
        {
            public override uint Id => 0x0501A000;


            public override void ReadWrite(CFuncKeysReal n, GbxReaderWriter rw)
            {
                rw.Array<float>(ref n.ys!);
            }
        }

        [Chunk(0x0501A001)]
        public partial class Chunk0501A001 : Chunk<CFuncKeysReal>
        {
            public override uint Id => 0x0501A001;


            public override void ReadWrite(CFuncKeysReal n, GbxReaderWriter rw)
            {
                rw.Array<float>(ref n.ys!);
                rw.EnumInt32<ERealInterp>(ref n.realInterp);
            }
        }

        [Chunk(0x0501A002)]
        public partial class Chunk0501A002 : Chunk0501A001
        {
            public override uint Id => 0x0501A002;


            public override void ReadWrite(CFuncKeysReal n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.Boolean(ref n.forceTangentMinX);
                rw.Boolean(ref n.forceTangentMaxX);
                rw.Single(ref n.forcedTangentMinX);
                rw.Single(ref n.forcedTangentMaxX);
            }
        }

        public enum ERealInterp
        {
            None,
            Linear,
            Hermite,
            SmoothStep,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0501A000 => new Chunk0501A000(),
            0x0501A001 => new Chunk0501A001(),
            0x0501A002 => new Chunk0501A002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x05006000)]
    public partial class CFuncKeysSkel : CFuncKeys, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05006000;

        private CFuncSkel? skel;
        [AppliedWithChunk<Chunk05006000>]
        public CFuncSkel? Skel { get => skel; set => skel = value; }

        [Chunk(0x05006000)]
        public partial class Chunk05006000 : Chunk<CFuncKeysSkel>
        {
            public override uint Id => 0x05006000;


            public override void ReadWrite(CFuncKeysSkel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncSkel>(ref n.skel);
            }
        }

        [Chunk(0x05006001)]
        public partial class Chunk05006001 : Chunk<CFuncKeysSkel>
        {
            public override uint Id => 0x05006001;

        }

        public sealed partial class Loc : IReadable, IWritable
        {
            public Quat U01 { get; set; }
            public Vec3 U02 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                U01 = r.ReadQuat();
                U02 = r.ReadVec3();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(U01);
                w.Write(U02);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x05006000 => new Chunk05006000(),
            0x05006001 => new Chunk05006001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x05011000)]
    public abstract partial class CFuncShader : CFuncPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05011000;
    }

    [Class(0x05036000)]
    public partial class CFuncEnvelope : CFunc, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05036000;

        private float keyFrameValue0;
        [AppliedWithChunk<Chunk05036000>]
        public float KeyFrameValue0 { get => keyFrameValue0; set => keyFrameValue0 = value; }

        private float keyFrameValue1;
        [AppliedWithChunk<Chunk05036000>]
        public float KeyFrameValue1 { get => keyFrameValue1; set => keyFrameValue1 = value; }

        private float keyFrameValue2;
        [AppliedWithChunk<Chunk05036000>]
        public float KeyFrameValue2 { get => keyFrameValue2; set => keyFrameValue2 = value; }

        private float keyFrameValue3;
        [AppliedWithChunk<Chunk05036000>]
        public float KeyFrameValue3 { get => keyFrameValue3; set => keyFrameValue3 = value; }

        private float keyFramePos1;
        [AppliedWithChunk<Chunk05036000>]
        [AppliedWithChunk<Chunk05036000>]
        public float KeyFramePos1 { get => keyFramePos1; set => keyFramePos1 = value; }

        private float frequency;
        [AppliedWithChunk<Chunk05036000>]
        public float Frequency { get => frequency; set => frequency = value; }

        private float amplitude;
        [AppliedWithChunk<Chunk05036000>]
        public float Amplitude { get => amplitude; set => amplitude = value; }

        private EModulation modFunc;
        [AppliedWithChunk<Chunk05036000>]
        public EModulation ModFunc { get => modFunc; set => modFunc = value; }

        [Chunk(0x05036000)]
        public partial class Chunk05036000 : Chunk<CFuncEnvelope>
        {
            public override uint Id => 0x05036000;


            public override void ReadWrite(CFuncEnvelope n, GbxReaderWriter rw)
            {
                rw.Single(ref n.keyFrameValue0);
                rw.Single(ref n.keyFrameValue1);
                rw.Single(ref n.keyFrameValue2);
                rw.Single(ref n.keyFrameValue3);
                rw.Single(ref n.keyFramePos1);
                rw.Single(ref n.keyFramePos1);
                rw.Single(ref n.frequency);
                rw.Single(ref n.amplitude);
                rw.EnumInt32<EModulation>(ref n.modFunc);
            }
        }

        public enum EModulation
        {
            Cos,
            Sin,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x05036000 => new Chunk05036000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0500D000)]
    public partial class CFuncTreeTranslate : CFuncTree, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0500D000;

        private Vec3 startPoint;
        [AppliedWithChunk<Chunk0500D000>]
        public Vec3 StartPoint { get => startPoint; set => startPoint = value; }

        private Vec3 endPoint;
        [AppliedWithChunk<Chunk0500D000>]
        public Vec3 EndPoint { get => endPoint; set => endPoint = value; }

        private EFlags flags;
        [AppliedWithChunk<Chunk0500D001>]
        public EFlags Flags { get => flags; set => flags = value; }

        [Chunk(0x0500D000)]
        public partial class Chunk0500D000 : Chunk<CFuncTreeTranslate>
        {
            public override uint Id => 0x0500D000;


            public override void ReadWrite(CFuncTreeTranslate n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.startPoint);
                rw.Vec3(ref n.endPoint);
            }
        }

        [Chunk(0x0500D001)]
        public partial class Chunk0500D001 : Chunk<CFuncTreeTranslate>
        {
            public override uint Id => 0x0500D001;


            public override void ReadWrite(CFuncTreeTranslate n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EFlags>(ref n.flags);
            }
        }

        public enum EFlags
        {
            None,
            PingPong,
            Smooth,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0500D000 => new Chunk0500D000(),
            0x0500D001 => new Chunk0500D001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x05010000)]
    public abstract partial class CFunc : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05010000;
    }

    [Class(0x05019000)]
    public partial class CFuncLightColor : CFuncLight, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05019000;

        private Vec4 color0;
        [AppliedWithChunk<Chunk05019001>]
        [AppliedWithChunk<Chunk05019002>]
        public Vec4 Color0 { get => color0; set => color0 = value; }

        private Vec4 color1;
        [AppliedWithChunk<Chunk05019001>]
        [AppliedWithChunk<Chunk05019002>]
        public Vec4 Color1 { get => color1; set => color1 = value; }

        private CPlugFileImg? image;
        [AppliedWithChunk<Chunk05019002>]
        public CPlugFileImg? Image { get => imageFile?.GetNode(ref image) ?? image; set => image = value; }
        private Components.GbxRefTableFile? imageFile;
        public Components.GbxRefTableFile? ImageFile { get => imageFile; set => imageFile = value; }
        public CPlugFileImg? GetImage(GbxReadSettings settings = default, bool exceptions = false) => imageFile?.GetNode(ref image, settings, exceptions) ?? image;

        [Chunk(0x05019001)]
        public partial class Chunk05019001 : Chunk<CFuncLightColor>
        {
            public override uint Id => 0x05019001;


            public override void ReadWrite(CFuncLightColor n, GbxReaderWriter rw)
            {
                rw.Vec4(ref n.color0);
                rw.Vec4(ref n.color1);
            }
        }

        [Chunk(0x05019002)]
        public partial class Chunk05019002 : Chunk05019001
        {
            public override uint Id => 0x05019002;


            public override void ReadWrite(CFuncLightColor n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.NodeRef<CPlugFileImg>(ref n.image, ref n.imageFile);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x05019001 => new Chunk05019001(),
            0x05019002 => new Chunk05019002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x05038000)]
    public partial class CFuncColorGradient : CFunc, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05038000;

        private Vec3 keyFrameValue0;
        [AppliedWithChunk<Chunk05038000>]
        [AppliedWithChunk<Chunk05038001>]
        public Vec3 KeyFrameValue0 { get => keyFrameValue0; set => keyFrameValue0 = value; }

        private Vec3 keyFrameValue1;
        [AppliedWithChunk<Chunk05038000>]
        [AppliedWithChunk<Chunk05038001>]
        public Vec3 KeyFrameValue1 { get => keyFrameValue1; set => keyFrameValue1 = value; }

        private Vec3 keyFrameValue2;
        [AppliedWithChunk<Chunk05038000>]
        [AppliedWithChunk<Chunk05038001>]
        public Vec3 KeyFrameValue2 { get => keyFrameValue2; set => keyFrameValue2 = value; }

        private Vec3 keyFrameValue3;
        [AppliedWithChunk<Chunk05038000>]
        [AppliedWithChunk<Chunk05038001>]
        public Vec3 KeyFrameValue3 { get => keyFrameValue3; set => keyFrameValue3 = value; }

        private float keyFramePos1;
        [AppliedWithChunk<Chunk05038000>]
        [AppliedWithChunk<Chunk05038001>]
        public float KeyFramePos1 { get => keyFramePos1; set => keyFramePos1 = value; }

        private float keyFramePos2;
        [AppliedWithChunk<Chunk05038000>]
        [AppliedWithChunk<Chunk05038001>]
        public float KeyFramePos2 { get => keyFramePos2; set => keyFramePos2 = value; }

        private EColorSpace colorSpace;
        [AppliedWithChunk<Chunk05038001>]
        public EColorSpace ColorSpace { get => colorSpace; set => colorSpace = value; }

        [Chunk(0x05038000)]
        public partial class Chunk05038000 : Chunk<CFuncColorGradient>
        {
            public override uint Id => 0x05038000;


            public override void ReadWrite(CFuncColorGradient n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.keyFrameValue0);
                rw.Vec3(ref n.keyFrameValue1);
                rw.Vec3(ref n.keyFrameValue2);
                rw.Vec3(ref n.keyFrameValue3);
                rw.Single(ref n.keyFramePos1);
                rw.Single(ref n.keyFramePos2);
            }
        }

        [Chunk(0x05038001)]
        public partial class Chunk05038001 : Chunk05038000
        {
            public override uint Id => 0x05038001;


            public override void ReadWrite(CFuncColorGradient n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.EnumInt32<EColorSpace>(ref n.colorSpace);
            }
        }

        public enum EColorSpace
        {
            Linear,
            sRGB,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x05038000 => new Chunk05038000(),
            0x05038001 => new Chunk05038001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x05031000)]
    public partial class CFuncTreeSubVisualSequence : CFuncTree, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05031000;

        private CFuncKeysNatural? subKeys;
        [AppliedWithChunk<Chunk05031000>]
        [AppliedWithChunk<Chunk05031002>]
        public CFuncKeysNatural? SubKeys { get => subKeys; set => subKeys = value; }

        private bool simpleModeIsLooping;
        [AppliedWithChunk<Chunk05031003>]
        public bool SimpleModeIsLooping { get => simpleModeIsLooping; set => simpleModeIsLooping = value; }

        private int simpleModeStartIndex;
        [AppliedWithChunk<Chunk05031003>]
        public int SimpleModeStartIndex { get => simpleModeStartIndex; set => simpleModeStartIndex = value; }

        private int simpleModeEndIndex;
        [AppliedWithChunk<Chunk05031003>]
        public int SimpleModeEndIndex { get => simpleModeEndIndex; set => simpleModeEndIndex = value; }

        [Chunk(0x05031000)]
        public partial class Chunk05031000 : Chunk<CFuncTreeSubVisualSequence>
        {
            public override uint Id => 0x05031000;


            public override void ReadWrite(CFuncTreeSubVisualSequence n, GbxReaderWriter rw)
            {
                rw.Node<CFuncKeysNatural>(ref n.subKeys);
            }
        }

        [Chunk(0x05031001)]
        public partial class Chunk05031001 : Chunk<CFuncTreeSubVisualSequence>
        {
            public override uint Id => 0x05031001;

            public string? U01;

            public override void ReadWrite(CFuncTreeSubVisualSequence n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        [Chunk(0x05031002)]
        public partial class Chunk05031002 : Chunk<CFuncTreeSubVisualSequence>
        {
            public override uint Id => 0x05031002;


            public override void ReadWrite(CFuncTreeSubVisualSequence n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysNatural>(ref n.subKeys);
            }
        }

        [Chunk(0x05031003)]
        public partial class Chunk05031003 : Chunk<CFuncTreeSubVisualSequence>
        {
            public override uint Id => 0x05031003;


            public override void ReadWrite(CFuncTreeSubVisualSequence n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.simpleModeIsLooping);
                rw.Int32(ref n.simpleModeStartIndex);
                rw.Int32(ref n.simpleModeEndIndex);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x05031000 => new Chunk05031000(),
            0x05031001 => new Chunk05031001(),
            0x05031002 => new Chunk05031002(),
            0x05031003 => new Chunk05031003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0501E000)]
    public partial class CFuncTreeRotate : CFuncTree, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0501E000;

        private Vec3 axis;
        [AppliedWithChunk<Chunk0501E001>]
        public Vec3 Axis { get => axis; set => axis = value; }

        private float angleMin;
        [AppliedWithChunk<Chunk0501E001>]
        public float AngleMin { get => angleMin; set => angleMin = value; }

        private float angleMax;
        [AppliedWithChunk<Chunk0501E001>]
        public float AngleMax { get => angleMax; set => angleMax = value; }

        [Chunk(0x0501E001)]
        [ChunkGameVersion(GameVersion.TM10)]
        public partial class Chunk0501E001 : Chunk<CFuncTreeRotate>
        {
            public override uint Id => 0x0501E001;

            public override GameVersion GameVersion => GameVersion.TM10;


            public override void ReadWrite(CFuncTreeRotate n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.axis);
                rw.Single(ref n.angleMin);
                rw.Single(ref n.angleMax);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0501E001 => new Chunk0501E001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x05030000)]
    public partial class CFuncKeysNatural : CFuncKeys, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05030000;

        private int[]? naturals;
        [AppliedWithChunk<Chunk05030000>]
        public int[]? Naturals { get => naturals; set => naturals = value; }

        [Chunk(0x05030000)]
        public partial class Chunk05030000 : Chunk<CFuncKeysNatural>
        {
            public override uint Id => 0x05030000;


            public override void ReadWrite(CFuncKeysNatural n, GbxReaderWriter rw)
            {
                rw.Array<int>(ref n.naturals!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x05030000 => new Chunk05030000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x05047000)]
    public partial class CFuncCloudsSolids : CFunc, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05047000;
    }

    [Class(0x0501C000)]
    public abstract partial class CFuncTree : CFuncPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0501C000;
    }

    [Class(0x05014000)]
    public partial class CFuncShaders : CFuncShader, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05014000;

        private List<CFuncShader>? funcShaders;
        [AppliedWithChunk<Chunk05014000>]
        public List<CFuncShader>? FuncShaders { get => funcShaders; set => funcShaders = value; }

        [Chunk(0x05014000)]
        public partial class Chunk05014000 : Chunk<CFuncShaders>
        {
            public override uint Id => 0x05014000;


            public override void ReadWrite(CFuncShaders n, GbxReaderWriter rw)
            {
                rw.ListNodeRef<CFuncShader>(ref n.funcShaders!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x05014000 => new Chunk05014000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0500B000)]
    public partial class CFuncPlug : CFunc, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0500B000;

        private float period;
        [AppliedWithChunk<Chunk0500B003>]
        [AppliedWithChunk<Chunk0500B004>]
        [AppliedWithChunk<Chunk0500B005>]
        public float Period { get => period; set => period = value; }

        private float phase;
        [AppliedWithChunk<Chunk0500B003>]
        [AppliedWithChunk<Chunk0500B004>]
        [AppliedWithChunk<Chunk0500B005>]
        public float Phase { get => phase; set => phase = value; }

        private bool autoCreateMotion;
        [AppliedWithChunk<Chunk0500B003>]
        [AppliedWithChunk<Chunk0500B004>]
        [AppliedWithChunk<Chunk0500B005>]
        public bool AutoCreateMotion { get => autoCreateMotion; set => autoCreateMotion = value; }

        private bool randomizePhase;
        [AppliedWithChunk<Chunk0500B004>]
        [AppliedWithChunk<Chunk0500B005>]
        public bool RandomizePhase { get => randomizePhase; set => randomizePhase = value; }

        private string? inputValId;
        [AppliedWithChunk<Chunk0500B005>]
        public string? InputValId { get => inputValId; set => inputValId = value; }

        [Chunk(0x0500B003)]
        [ChunkGameVersion(GameVersion.TM10)]
        public partial class Chunk0500B003 : Chunk<CFuncPlug>
        {
            public override uint Id => 0x0500B003;

            public override GameVersion GameVersion => GameVersion.TM10;


            public override void ReadWrite(CFuncPlug n, GbxReaderWriter rw)
            {
                rw.Single(ref n.period);
                rw.Single(ref n.phase);
                rw.Boolean(ref n.autoCreateMotion);
            }
        }

        [Chunk(0x0500B004)]
        public partial class Chunk0500B004 : Chunk<CFuncPlug>
        {
            public override uint Id => 0x0500B004;


            public override void ReadWrite(CFuncPlug n, GbxReaderWriter rw)
            {
                rw.Single(ref n.period);
                rw.Single(ref n.phase);
                rw.Boolean(ref n.autoCreateMotion);
                rw.Boolean(ref n.randomizePhase);
            }
        }

        [Chunk(0x0500B005)]
        public partial class Chunk0500B005 : Chunk<CFuncPlug>
        {
            public override uint Id => 0x0500B005;


            public override void ReadWrite(CFuncPlug n, GbxReaderWriter rw)
            {
                rw.Single(ref n.period);
                rw.Single(ref n.phase);
                rw.Boolean(ref n.autoCreateMotion);
                rw.Boolean(ref n.randomizePhase);
                rw.Id(ref n.inputValId);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0500B003 => new Chunk0500B003(),
            0x0500B004 => new Chunk0500B004(),
            0x0500B005 => new Chunk0500B005(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x05018000)]
    public abstract partial class CFuncLight : CFuncPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05018000;

        private EFctType fctType;
        [AppliedWithChunk<Chunk05018000>]
        public EFctType FctType { get => fctType; set => fctType = value; }

        private float flickPeriod;
        [AppliedWithChunk<Chunk05018000>]
        public float FlickPeriod { get => flickPeriod; set => flickPeriod = value; }

        private int flickCount;
        [AppliedWithChunk<Chunk05018000>]
        public int FlickCount { get => flickCount; set => flickCount = value; }

        [Chunk(0x05018000)]
        public partial class Chunk05018000 : Chunk<CFuncLight>
        {
            public override uint Id => 0x05018000;


            public override void ReadWrite(CFuncLight n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EFctType>(ref n.fctType);
                rw.Single(ref n.flickPeriod);
                rw.Int32(ref n.flickCount);
            }
        }

        public enum EFctType
        {
            Sinus,
            Flick,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x05018000 => new Chunk05018000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x05005000)]
    public partial class CFuncSkel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05005000;

        private string[]? bones;
        [AppliedWithChunk<Chunk05005002>]
        public string[]? Bones { get => bones; set => bones = value; }

        [Chunk(0x05005002)]
        public partial class Chunk05005002 : Chunk<CFuncSkel>
        {
            public override uint Id => 0x05005002;


            public override void ReadWrite(CFuncSkel n, GbxReaderWriter rw)
            {
                rw.ArrayId(ref n.bones!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x05005002 => new Chunk05005002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x05015000)]
    public partial class CFuncShaderLayerUV : CFuncShader, IClass
    {
        [Hexadecimal] public static new uint Id => 0x05015000;

        private string? layerName;
        [AppliedWithChunk<Chunk05015005>]
        public string? LayerName { get => layerName; set => layerName = value; }

        [Chunk(0x05015005)]
        public partial class Chunk05015005 : Chunk<CFuncShaderLayerUV>
        {
            public override uint Id => 0x05015005;

            public int U01;

            public override void ReadWrite(CFuncShaderLayerUV n, GbxReaderWriter rw)
            {
                rw.String(ref n.layerName);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x05015009)]
        public partial class Chunk05015009 : Chunk<CFuncShaderLayerUV>
        {
            public override uint Id => 0x05015009;

            public Vec2 U01;
            public Vec2 U02;

            public override void ReadWrite(CFuncShaderLayerUV n, GbxReaderWriter rw)
            {
                rw.Vec2(ref U01);
                rw.Vec2(ref U02);
            }
        }

        [Chunk(0x0501500A)]
        public partial class Chunk0501500A : Chunk05015009
        {
            public override uint Id => 0x0501500A;

            public Vec2 U03;

            public override void ReadWrite(CFuncShaderLayerUV n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.Vec2(ref U03);
            }
        }

        [Chunk(0x0501500D)]
        public partial class Chunk0501500D : Chunk<CFuncShaderLayerUV>
        {
            public override uint Id => 0x0501500D;

            public Vec2 U01;
            public Vec2 U02;
            public Vec2 U03;

            public override void ReadWrite(CFuncShaderLayerUV n, GbxReaderWriter rw)
            {
                rw.Vec2(ref U01);
                rw.Vec2(ref U02);
                rw.Vec2(ref U03);
            }
        }

        [Chunk(0x05015011)]
        public partial class Chunk05015011 : Chunk<CFuncShaderLayerUV>
        {
            public override uint Id => 0x05015011;

            public int U01;
            public int U02;
            public bool U03;
            public bool U04;
            public bool U05;
            public CMwNod? U06;

            public override void ReadWrite(CFuncShaderLayerUV n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Boolean(ref U03);
                rw.Boolean(ref U04);
                rw.Boolean(ref U05);
                rw.NodeRef<CMwNod>(ref U06);
            }
        }

        [Chunk(0x05015012)]
        public partial class Chunk05015012 : Chunk<CFuncShaderLayerUV>
        {
            public override uint Id => 0x05015012;

            public int U01;
            public int U02;

            public override void ReadWrite(CFuncShaderLayerUV n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
            }
        }

        [Chunk(0x05015013)]
        public partial class Chunk05015013 : Chunk0501500A
        {
            public override uint Id => 0x05015013;

        }

        [Chunk(0x05015014)]
        public partial class Chunk05015014 : Chunk<CFuncShaderLayerUV>
        {
            public override uint Id => 0x05015014;

            public Vec2 U01;
            public float U02;
            public float U03;

            public override void ReadWrite(CFuncShaderLayerUV n, GbxReaderWriter rw)
            {
                rw.Vec2(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
            }
        }

        [Chunk(0x05015015)]
        public partial class Chunk05015015 : Chunk<CFuncShaderLayerUV>
        {
            public override uint Id => 0x05015015;

            public int U01;
            public int U02;
            public int U03;
            public int U04;

            public override void ReadWrite(CFuncShaderLayerUV n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
            }
        }

        [Chunk(0x05015016)]
        public partial class Chunk05015016 : Chunk<CFuncShaderLayerUV>
        {
            public override uint Id => 0x05015016;

            public uint U01;

            public override void ReadWrite(CFuncShaderLayerUV n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x05015005 => new Chunk05015005(),
            0x05015009 => new Chunk05015009(),
            0x0501500A => new Chunk0501500A(),
            0x0501500D => new Chunk0501500D(),
            0x05015011 => new Chunk05015011(),
            0x05015012 => new Chunk05015012(),
            0x05015013 => new Chunk05015013(),
            0x05015014 => new Chunk05015014(),
            0x05015015 => new Chunk05015015(),
            0x05015016 => new Chunk05015016(),
            _ => base.NewChunk(chunkId),
        };
    }

}
