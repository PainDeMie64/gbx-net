namespace GBX.NET.Engines.Plug
{
    [Class(0x09026000)]
    public partial class CPlugShaderApply : CPlugShaderGeneric, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09026000;

        private CPlugBitmapAddress[]? bitmapAddresses;
        [AppliedWithChunk<Chunk09026001>]
        [AppliedWithChunk<Chunk09026002>]
        [AppliedWithChunk<Chunk0902600C>]
        public CPlugBitmapAddress[]? BitmapAddresses { get => bitmapAddresses; set => bitmapAddresses = value; }

        [Chunk(0x09026001)]
        public partial class Chunk09026001 : Chunk<CPlugShaderApply>
        {
            public override uint Id => 0x09026001;

            public int U01;
            public int U02;
            public uint U03;

            public override void ReadWrite(CPlugShaderApply n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.ArrayNodeRef<CPlugBitmapAddress>(ref n.bitmapAddresses!);
                rw.UInt32(ref U03);
            }
        }

        [Chunk(0x09026002)]
        public partial class Chunk09026002 : Chunk<CPlugShaderApply>
        {
            public override uint Id => 0x09026002;


            public override void ReadWrite(CPlugShaderApply n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef<CPlugBitmapAddress>(ref n.bitmapAddresses!);
            }
        }

        [Chunk(0x09026004)]
        public partial class Chunk09026004 : Chunk<CPlugShaderApply>
        {
            public override uint Id => 0x09026004;

            public int U01;

            public override void ReadWrite(CPlugShaderApply n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x09026006)]
        public partial class Chunk09026006 : Chunk<CPlugShaderApply>
        {
            public override uint Id => 0x09026006;

            public int U01;

            public override void ReadWrite(CPlugShaderApply n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x09026007)]
        public partial class Chunk09026007 : Chunk<CPlugShaderApply>
        {
            public override uint Id => 0x09026007;

            public int U01;

            public override void ReadWrite(CPlugShaderApply n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x09026008)]
        public partial class Chunk09026008 : Chunk<CPlugShaderApply>
        {
            public override uint Id => 0x09026008;

            public int U01;
            public int U02;

            public override void ReadWrite(CPlugShaderApply n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
            }
        }

        [Chunk(0x0902600A)]
        public partial class Chunk0902600A : Chunk<CPlugShaderApply>
        {
            public override uint Id => 0x0902600A;

            public uint U01;
            public uint U02;
            public uint U03;

            public override void ReadWrite(CPlugShaderApply n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
                rw.UInt32(ref U02);
                rw.UInt32(ref U03);
            }
        }

        [Chunk(0x0902600C)]
        public partial class Chunk0902600C : Chunk<CPlugShaderApply>
        {
            public override uint Id => 0x0902600C;


            public override void ReadWrite(CPlugShaderApply n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CPlugBitmapAddress>(ref n.bitmapAddresses!);
            }
        }

        [Chunk(0x0902600D)]
        public partial class Chunk0902600D : Chunk<CPlugShaderApply>
        {
            public override uint Id => 0x0902600D;

            public byte U01;

            public override void ReadWrite(CPlugShaderApply n, GbxReaderWriter rw)
            {
                rw.Byte(ref U01); // DoData
            }
        }

        [Chunk(0x09026010)]
        public partial class Chunk09026010 : Chunk<CPlugShaderApply>
        {
            public override uint Id => 0x09026010;

            public byte U01;

            public override void ReadWrite(CPlugShaderApply n, GbxReaderWriter rw)
            {
                rw.Byte(ref U01); // DoData
            }
        }

        [Chunk(0x09026011)]
        public partial class Chunk09026011 : Chunk<CPlugShaderApply>, IVersionable
        {
            public override uint Id => 0x09026011;

            public int Version { get; set; }

            public CMwNod? U01;
            public Components.GbxRefTableFile? U01File;

            public override void ReadWrite(CPlugShaderApply n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CMwNod>(ref U01, ref U01File);
            }
        }

        [Chunk(0x09026012)]
        public partial class Chunk09026012 : Chunk<CPlugShaderApply>, IVersionable
        {
            public override uint Id => 0x09026012;

            public int Version { get; set; }

            public uint U01;
            public uint U02;
            public uint U03;

            public override void ReadWrite(CPlugShaderApply n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.UInt32(ref U01);
                rw.UInt32(ref U02);
                rw.UInt32(ref U03);
            }
        }

        [Chunk(0x09063002)]
        public partial class Chunk09063002 : Chunk<CPlugShaderApply>
        {
            public override uint Id => 0x09063002;

            public int U01;
            public int U02;
            public CPlugBitmapAddress? U03;
            public CPlugBitmapAddress? U04;
            public CPlugBitmapAddress? U05;
            public CPlugBitmapAddress? U06;
            public CPlugBitmapAddress? U07;

            public override void ReadWrite(CPlugShaderApply n, GbxReaderWriter rw)
            {
                rw.DataInt32(ref U01);
                rw.Int32(ref U02);
                rw.NodeRef<CPlugBitmapAddress>(ref U03);
                rw.NodeRef<CPlugBitmapAddress>(ref U04);
                rw.NodeRef<CPlugBitmapAddress>(ref U05);
                rw.NodeRef<CPlugBitmapAddress>(ref U06);
                rw.NodeRef<CPlugBitmapAddress>(ref U07);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09026001 => new Chunk09026001(),
            0x09026002 => new Chunk09026002(),
            0x09026004 => new Chunk09026004(),
            0x09026006 => new Chunk09026006(),
            0x09026007 => new Chunk09026007(),
            0x09026008 => new Chunk09026008(),
            0x0902600A => new Chunk0902600A(),
            0x0902600C => new Chunk0902600C(),
            0x0902600D => new Chunk0902600D(),
            0x09026010 => new Chunk09026010(),
            0x09026011 => new Chunk09026011(),
            0x09026012 => new Chunk09026012(),
            0x09063002 => new Chunk09063002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09189000)]
    public partial class CPlugMediaClipList : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09189000;

        private External<CMwNod>[]? mediaClipFids;
        [AppliedWithChunk<Chunk09189000>]
        public External<CMwNod>[]? MediaClipFids { get => mediaClipFids; set => mediaClipFids = value; }

        [Chunk(0x09189000)]
        public partial class Chunk09189000 : Chunk<CPlugMediaClipList>, IVersionable
        {
            public override uint Id => 0x09189000;

            public int Version { get; set; }


            public override void ReadWrite(CPlugMediaClipList n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayNodeRef<CMwNod>(ref n.mediaClipFids!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09189000 => new Chunk09189000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090BA000)]
    public partial class CPlugSkel : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x090BA000;

        [Chunk(0x090BA000)]
        public partial class Chunk090BA000 : Chunk<CPlugSkel>
        {
            public override uint Id => 0x090BA000;

        }

        public sealed partial class Joint : IReadableWritable
        {

            private string? name;
            public string? Name { get => name; set => name = value; }

            private short parentIndex;
            public short ParentIndex { get => parentIndex; set => parentIndex = value; }

            private Quat globalJoint;
            public Quat GlobalJoint { get => globalJoint; set => globalJoint = value; }

            private Vec3 u01;
            public Vec3 U01 { get => u01; set => u01 = value; }

            private Iso4 u02;
            public Iso4 U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref name);
                rw.Int16(ref parentIndex);
                if (v <= 14)
                {
                    rw.Quat(ref globalJoint);
                    rw.Vec3(ref u01);
                }
                if (v >= 1)
                {
                    rw.Iso4(ref u02);
                }
            }
        }

        public sealed partial class Socket : IReadableWritable
        {

            private string? name;
            public string? Name { get => name; set => name = value; }

            private short u01;
            public short U01 { get => u01; set => u01 = value; }

            private Iso4 u02;
            public Iso4 U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref name);
                rw.Int16(ref u01);
                rw.Iso4(ref u02);
            }
        }

        public sealed partial class JointExpr : IReadableWritable
        {

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090BA000 => new Chunk090BA000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09160000)]
    public partial class CPlugPlacementPatch : CPlugRoadChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09160000;
    }

    [Class(0x090B2000)]
    public partial class CPlugParticleEmitterSubModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090B2000;

        private CPlugMaterial? material;
        [AppliedWithChunk<Chunk090B2011>]
        [AppliedWithChunk<Chunk090B2031>]
        public CPlugMaterial? Material { get => materialFile?.GetNode(ref material) ?? material; set => material = value; }
        private Components.GbxRefTableFile? materialFile;
        public Components.GbxRefTableFile? MaterialFile { get => materialFile; set => materialFile = value; }
        public CPlugMaterial? GetMaterial(GbxReadSettings settings = default, bool exceptions = false) => materialFile?.GetNode(ref material, settings, exceptions) ?? material;

        private CPlugShader? shader;
        [AppliedWithChunk<Chunk090B2011>]
        [AppliedWithChunk<Chunk090B2031>]
        public CPlugShader? Shader { get => shaderFile?.GetNode(ref shader) ?? shader; set => shader = value; }
        private Components.GbxRefTableFile? shaderFile;
        public Components.GbxRefTableFile? ShaderFile { get => shaderFile; set => shaderFile = value; }
        public CPlugShader? GetShader(GbxReadSettings settings = default, bool exceptions = false) => shaderFile?.GetNode(ref shader, settings, exceptions) ?? shader;

        private float sizeBirthRatioXY;
        [AppliedWithChunk<Chunk090B2011>]
        public float SizeBirthRatioXY { get => sizeBirthRatioXY; set => sizeBirthRatioXY = value; }

        private Vec2 spritePivotPoint;
        [AppliedWithChunk<Chunk090B2011>]
        public Vec2 SpritePivotPoint { get => spritePivotPoint; set => spritePivotPoint = value; }

        private CFuncColorGradient? colorGradient;
        [AppliedWithChunk<Chunk090B2011>]
        public CFuncColorGradient? ColorGradient { get => colorGradient; set => colorGradient = value; }

        private int colorGradientUse;
        [AppliedWithChunk<Chunk090B2011>]
        public int ColorGradientUse { get => colorGradientUse; set => colorGradientUse = value; }

        private bool colorModulateWithTransparency;
        [AppliedWithChunk<Chunk090B2011>]
        public bool ColorModulateWithTransparency { get => colorModulateWithTransparency; set => colorModulateWithTransparency = value; }

        private int maxParticleCount;
        [AppliedWithChunk<Chunk090B2011>]
        public int MaxParticleCount { get => maxParticleCount; set => maxParticleCount = value; }

        private float spawnPeriod;
        [AppliedWithChunk<Chunk090B2011>]
        public float SpawnPeriod { get => spawnPeriod; set => spawnPeriod = value; }

        private float life;
        [AppliedWithChunk<Chunk090B2011>]
        public float Life { get => life; set => life = value; }

        private float lifeVariation;
        [AppliedWithChunk<Chunk090B2011>]
        public float LifeVariation { get => lifeVariation; set => lifeVariation = value; }

        private float sizeBirth;
        [AppliedWithChunk<Chunk090B2011>]
        public float SizeBirth { get => sizeBirth; set => sizeBirth = value; }

        private float sizeBirthVariation;
        [AppliedWithChunk<Chunk090B2011>]
        public float SizeBirthVariation { get => sizeBirthVariation; set => sizeBirthVariation = value; }

        private float weightBirth;
        [AppliedWithChunk<Chunk090B2011>]
        public float WeightBirth { get => weightBirth; set => weightBirth = value; }

        private float weightBirthVariation;
        [AppliedWithChunk<Chunk090B2011>]
        public float WeightBirthVariation { get => weightBirthVariation; set => weightBirthVariation = value; }

        private float rollSpeedBirth;
        [AppliedWithChunk<Chunk090B2011>]
        public float RollSpeedBirth { get => rollSpeedBirth; set => rollSpeedBirth = value; }

        private float rollSpeedBirthVariation;
        [AppliedWithChunk<Chunk090B2011>]
        public float RollSpeedBirthVariation { get => rollSpeedBirthVariation; set => rollSpeedBirthVariation = value; }

        private float transparencyBirth;
        [AppliedWithChunk<Chunk090B2011>]
        public float TransparencyBirth { get => transparencyBirth; set => transparencyBirth = value; }

        private float transparencyBirthVariation;
        [AppliedWithChunk<Chunk090B2011>]
        public float TransparencyBirthVariation { get => transparencyBirthVariation; set => transparencyBirthVariation = value; }

        private CFuncEnvelope? sizeOverLife;
        [AppliedWithChunk<Chunk090B2011>]
        public CFuncEnvelope? SizeOverLife { get => sizeOverLife; set => sizeOverLife = value; }

        private CFuncEnvelope? transparencyOverLife;
        [AppliedWithChunk<Chunk090B2011>]
        public CFuncEnvelope? TransparencyOverLife { get => transparencyOverLife; set => transparencyOverLife = value; }

        private EPlugParticleEmitterSubModel particleEmitterSubModel;
        [AppliedWithChunk<Chunk090B2011>]
        public EPlugParticleEmitterSubModel ParticleEmitterSubModel { get => particleEmitterSubModel; set => particleEmitterSubModel = value; }

        private int multiStateRenderMode;
        [AppliedWithChunk<Chunk090B2011>]
        public int MultiStateRenderMode { get => multiStateRenderMode; set => multiStateRenderMode = value; }

        private int spawnCond;
        [AppliedWithChunk<Chunk090B2011>]
        public int SpawnCond { get => spawnCond; set => spawnCond = value; }

        private float spawnMinDist;
        [AppliedWithChunk<Chunk090B2011>]
        public float SpawnMinDist { get => spawnMinDist; set => spawnMinDist = value; }

        private float uScaleDist;
        [AppliedWithChunk<Chunk090B2011>]
        public float UScaleDist { get => uScaleDist; set => uScaleDist = value; }

        private int standardRenderMode;
        [AppliedWithChunk<Chunk090B2011>]
        public int StandardRenderMode { get => standardRenderMode; set => standardRenderMode = value; }

        private float vScaleDist;
        [AppliedWithChunk<Chunk090B2011>]
        public float VScaleDist { get => vScaleDist; set => vScaleDist = value; }

        private float fluidFrictionBirth;
        [AppliedWithChunk<Chunk090B2011>]
        public float FluidFrictionBirth { get => fluidFrictionBirth; set => fluidFrictionBirth = value; }

        private float fluidFrictionBirthVariation;
        [AppliedWithChunk<Chunk090B2011>]
        public float FluidFrictionBirthVariation { get => fluidFrictionBirthVariation; set => fluidFrictionBirthVariation = value; }

        private CFuncEnvelope? sizeXOverLife;
        [AppliedWithChunk<Chunk090B2011>]
        public CFuncEnvelope? SizeXOverLife { get => sizeXOverLife; set => sizeXOverLife = value; }

        private bool sizeUseSizeX;
        [AppliedWithChunk<Chunk090B2011>]
        public bool SizeUseSizeX { get => sizeUseSizeX; set => sizeUseSizeX = value; }

        private bool sizeBirthUseEmissionZone;
        [AppliedWithChunk<Chunk090B2011>]
        public bool SizeBirthUseEmissionZone { get => sizeBirthUseEmissionZone; set => sizeBirthUseEmissionZone = value; }

        private int circularTrailVertPerPartCount;
        [AppliedWithChunk<Chunk090B2011>]
        public int CircularTrailVertPerPartCount { get => circularTrailVertPerPartCount; set => circularTrailVertPerPartCount = value; }

        private bool sizeBirthUseIntensity;
        [AppliedWithChunk<Chunk090B2015>]
        public bool SizeBirthUseIntensity { get => sizeBirthUseIntensity; set => sizeBirthUseIntensity = value; }

        private bool colorBirthUseIntensity;
        [AppliedWithChunk<Chunk090B2015>]
        public bool ColorBirthUseIntensity { get => colorBirthUseIntensity; set => colorBirthUseIntensity = value; }

        private bool transparencyBirthUseIntensity;
        [AppliedWithChunk<Chunk090B2015>]
        public bool TransparencyBirthUseIntensity { get => transparencyBirthUseIntensity; set => transparencyBirthUseIntensity = value; }

        private float sizeBirthEmissionZoneScale;
        [AppliedWithChunk<Chunk090B2016>]
        public float SizeBirthEmissionZoneScale { get => sizeBirthEmissionZoneScale; set => sizeBirthEmissionZoneScale = value; }

        private float fluidFrictionBirthIntensityBase;
        [AppliedWithChunk<Chunk090B2017>]
        public float FluidFrictionBirthIntensityBase { get => fluidFrictionBirthIntensityBase; set => fluidFrictionBirthIntensityBase = value; }

        private bool fluidFrictionBirthUseIntensity;
        [AppliedWithChunk<Chunk090B2017>]
        public bool FluidFrictionBirthUseIntensity { get => fluidFrictionBirthUseIntensity; set => fluidFrictionBirthUseIntensity = value; }

        private CFuncEnvelope? intensityFilter;
        [AppliedWithChunk<Chunk090B2018>]
        public CFuncEnvelope? IntensityFilter { get => intensityFilter; set => intensityFilter = value; }

        private bool multiState_IsAsyncLink;
        [AppliedWithChunk<Chunk090B201B>]
        public bool MultiState_IsAsyncLink { get => multiState_IsAsyncLink; set => multiState_IsAsyncLink = value; }

        private int textureAtlas;
        [AppliedWithChunk<Chunk090B201C>]
        public int TextureAtlas { get => textureAtlas; set => textureAtlas = value; }

        private int textureAtlasDimX;
        [AppliedWithChunk<Chunk090B201C>]
        public int TextureAtlasDimX { get => textureAtlasDimX; set => textureAtlasDimX = value; }

        private int textureAtlasDimY;
        [AppliedWithChunk<Chunk090B201C>]
        public int TextureAtlasDimY { get => textureAtlasDimY; set => textureAtlasDimY = value; }

        private int textureAtlasFixedIndex;
        [AppliedWithChunk<Chunk090B201C>]
        public int TextureAtlasFixedIndex { get => textureAtlasFixedIndex; set => textureAtlasFixedIndex = value; }

        private float beamLengthSpeedScale;
        [AppliedWithChunk<Chunk090B201F>]
        public float BeamLengthSpeedScale { get => beamLengthSpeedScale; set => beamLengthSpeedScale = value; }

        private bool precalcEnabled;
        [AppliedWithChunk<Chunk090B2020>]
        public bool PrecalcEnabled { get => precalcEnabled; set => precalcEnabled = value; }

        private int precalcPartCount;
        [AppliedWithChunk<Chunk090B2020>]
        public int PrecalcPartCount { get => precalcPartCount; set => precalcPartCount = value; }

        private int precalcSampleRate;
        [AppliedWithChunk<Chunk090B2020>]
        public int PrecalcSampleRate { get => precalcSampleRate; set => precalcSampleRate = value; }

        private bool collisionEnabled;
        [AppliedWithChunk<Chunk090B2020>]
        public bool CollisionEnabled { get => collisionEnabled; set => collisionEnabled = value; }

        private float collisionBounce;
        [AppliedWithChunk<Chunk090B2020>]
        public float CollisionBounce { get => collisionBounce; set => collisionBounce = value; }

        private float collisionRadius;
        [AppliedWithChunk<Chunk090B2020>]
        public float CollisionRadius { get => collisionRadius; set => collisionRadius = value; }

        private float collisionDamper;
        [AppliedWithChunk<Chunk090B2021>]
        public float CollisionDamper { get => collisionDamper; set => collisionDamper = value; }

        private bool sortSprites;
        [AppliedWithChunk<Chunk090B2022>]
        public bool SortSprites { get => sortSprites; set => sortSprites = value; }

        private CPlugVisual? visual;
        [AppliedWithChunk<Chunk090B2031>]
        public CPlugVisual? Visual { get => visual; set => visual = value; }

        private CPlugSolid2Model? solid2Model;
        [AppliedWithChunk<Chunk090B2031>]
        public CPlugSolid2Model? Solid2Model { get => solid2ModelFile?.GetNode(ref solid2Model) ?? solid2Model; set => solid2Model = value; }
        private Components.GbxRefTableFile? solid2ModelFile;
        public Components.GbxRefTableFile? Solid2ModelFile { get => solid2ModelFile; set => solid2ModelFile = value; }
        public CPlugSolid2Model? GetSolid2Model(GbxReadSettings settings = default, bool exceptions = false) => solid2ModelFile?.GetNode(ref solid2Model, settings, exceptions) ?? solid2Model;

        [Chunk(0x090B2011)]
        public partial class Chunk090B2011 : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B2011;

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public int U07;
            public int U08;
            public float U09;
            public int U10;
            public int U11;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugMaterial>(ref n.material, ref n.materialFile);
                if (n.Material==null&&n.MaterialFile==null)
                {
                    rw.NodeRef<CPlugShader>(ref n.shader, ref n.shaderFile);
                }
                rw.Single(ref n.sizeBirthRatioXY);
                rw.Vec2(ref n.spritePivotPoint);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.NodeRef<CFuncColorGradient>(ref n.colorGradient);
                rw.Int32(ref n.colorGradientUse);
                rw.Boolean(ref n.colorModulateWithTransparency);
                rw.Int32(ref n.maxParticleCount);
                rw.Single(ref n.spawnPeriod);
                rw.Single(ref n.life);
                rw.Single(ref n.lifeVariation);
                rw.Single(ref n.sizeBirth);
                rw.Single(ref n.sizeBirthVariation);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref n.weightBirth);
                rw.Single(ref n.weightBirthVariation);
                rw.Single(ref n.rollSpeedBirth);
                rw.Single(ref n.rollSpeedBirthVariation);
                rw.Single(ref n.transparencyBirth);
                rw.Single(ref n.transparencyBirthVariation);
                rw.NodeRef<CFuncEnvelope>(ref n.sizeOverLife);
                rw.NodeRef<CFuncEnvelope>(ref n.transparencyOverLife);
                rw.EnumInt32<EPlugParticleEmitterSubModel>(ref n.particleEmitterSubModel);
                rw.Int32(ref U07);
                rw.Int32(ref n.multiStateRenderMode);
                rw.Int32(ref U08);
                rw.Int32(ref n.spawnCond);
                rw.Single(ref n.spawnMinDist);
                rw.Single(ref U09);
                rw.Int32(ref U10);
                rw.Single(ref n.uScaleDist);
                rw.Int32(ref n.standardRenderMode);
                rw.Single(ref n.vScaleDist);
                rw.Single(ref n.fluidFrictionBirth);
                rw.Single(ref n.fluidFrictionBirthVariation);
                rw.NodeRef<CFuncEnvelope>(ref n.sizeXOverLife);
                rw.Boolean(ref n.sizeUseSizeX);
                rw.Boolean(ref n.sizeBirthUseEmissionZone);
                rw.Int32(ref n.circularTrailVertPerPartCount);
                rw.Int32(ref U11);
            }
        }

        [Chunk(0x090B2013)]
        public partial class Chunk090B2013 : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B2013;

            public int U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public float U08;
            public float U09;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
            }
        }

        [Chunk(0x090B2015)]
        public partial class Chunk090B2015 : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B2015;

            public float U01;
            public float U02;
            public float U03;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.sizeBirthUseIntensity);
                rw.Boolean(ref n.colorBirthUseIntensity);
                rw.Boolean(ref n.transparencyBirthUseIntensity);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
            }
        }

        [Chunk(0x090B2016)]
        public partial class Chunk090B2016 : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B2016;

            public int U01;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Single(ref n.sizeBirthEmissionZoneScale);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x090B2017)]
        public partial class Chunk090B2017 : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B2017;


            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Single(ref n.fluidFrictionBirthIntensityBase);
                rw.Boolean(ref n.fluidFrictionBirthUseIntensity);
            }
        }

        [Chunk(0x090B2018)]
        public partial class Chunk090B2018 : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B2018;


            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncEnvelope>(ref n.intensityFilter);
            }
        }

        [Chunk(0x090B2019)]
        public partial class Chunk090B2019 : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B2019;

            public string? U01;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        [Chunk(0x090B201A)]
        public partial class Chunk090B201A : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B201A;

            public CMwNod? U01;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
            }
        }

        [Chunk(0x090B201B)]
        public partial class Chunk090B201B : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B201B;

            public bool U01;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.multiState_IsAsyncLink);
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x090B201C)]
        public partial class Chunk090B201C : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B201C;


            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.textureAtlas);
                rw.Int32(ref n.textureAtlasDimX);
                rw.Int32(ref n.textureAtlasDimY);
                rw.Int32(ref n.textureAtlasFixedIndex);
            }
        }

        [Chunk(0x090B201D)]
        public partial class Chunk090B201D : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B201D;

            public float U01;
            public float U02;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x090B201E)]
        public partial class Chunk090B201E : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B201E;

            public float U01;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090B201F)]
        public partial class Chunk090B201F : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B201F;


            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Single(ref n.beamLengthSpeedScale);
            }
        }

        [Chunk(0x090B2020)]
        public partial class Chunk090B2020 : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B2020;


            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.precalcEnabled);
                rw.Int32(ref n.precalcPartCount);
                rw.Int32(ref n.precalcSampleRate);
                rw.Boolean(ref n.collisionEnabled);
                rw.Single(ref n.collisionBounce);
                rw.Single(ref n.collisionRadius);
            }
        }

        [Chunk(0x090B2021)]
        public partial class Chunk090B2021 : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B2021;


            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Single(ref n.collisionDamper);
            }
        }

        [Chunk(0x090B2022)]
        public partial class Chunk090B2022 : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B2022;


            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.sortSprites);
            }
        }

        [Chunk(0x090B2023)]
        public partial class Chunk090B2023 : Chunk<CPlugParticleEmitterSubModel>
        {
            public override uint Id => 0x090B2023;

            public bool U01;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x090B202D)]
        public partial class Chunk090B202D : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B202D;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public bool U05;
            public int U06;
            public int U07;
            public bool U08;
            public bool U09;
            public string? U10;
            public float U11;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                if (Version >= 3)
                {
                    rw.Int32(ref U02);
                    rw.Int32(ref U03);
                }
                rw.Int32(ref U04);
                rw.Boolean(ref U05);
                rw.Int32(ref U06);
                rw.Int32(ref U07);
                rw.Boolean(ref U08);
                if (Version <= 1)
                {
                    rw.Boolean(ref U09);
                }
                if (Version >= 1)
                {
                    rw.Id(ref U10);
                }
                if (Version >= 4)
                {
                    rw.Single(ref U11);
                }
            }
        }

        [Chunk(0x090B202E)]
        public partial class Chunk090B202E : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B202E;

            public int Version { get; set; }

            public CPlugParticleSplashModel? U01;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version == 0)
                {
                    rw.NodeRef<CPlugParticleSplashModel>(ref U01);
                }
            }
        }

        [Chunk(0x090B202F)]
        public partial class Chunk090B202F : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B202F;

            public int Version { get; set; }

            public int U01;
            public float U02;
            public float U03;
            public Iso4 U04;
            public CFuncEnvelope? U05;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 2)
                {
                    rw.Int32(ref U01);
                    rw.Single(ref U02);
                    rw.Single(ref U03);
                    if (Version >= 1)
                    {
                        rw.Iso4(ref U04);
                    }
                    if (Version >= 2)
                    {
                        rw.NodeRef<CFuncEnvelope>(ref U05);
                    }
                }
            }
        }

        [Chunk(0x090B2030)]
        public partial class Chunk090B2030 : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B2030;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public int U03;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Int32(ref U03);
            }
        }

        [Chunk(0x090B2031)]
        public partial class Chunk090B2031 : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B2031;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public bool U03;
            public float U04;
            public string? U05;
            public Iso4 U06;
            public Vec2 U07;
            public int U08;
            public float U09;
            public float U10;
            public float U11;
            public bool U12;
            public bool U13 = true;
            public bool U14;
            public bool U15;
            public int U16;
            public CFuncKeysReal? U17;
            public CFuncKeysReal? U18;
            public CFuncKeysReal? U19;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Boolean(ref U03);
                rw.Single(ref U04);
                rw.NodeRef<CPlugMaterial>(ref n.material, ref n.materialFile);
                if (n.Material==null&&n.MaterialFile==null)
                {
                    rw.NodeRef<CPlugShader>(ref n.shader, ref n.shaderFile);
                }
                if (Version <= 4)
                {
                    rw.NodeRef<CPlugVisual>(ref n.visual);
                }
                if (Version >= 6)
                {
                    rw.String(ref U05);
                }
                rw.NodeRef<CPlugSolid2Model>(ref n.solid2Model, ref n.solid2ModelFile);
                if (Version >= 7)
                {
                    rw.Iso4(ref U06);
                }
                rw.Vec2(ref U07);
                rw.Int32(ref U08);
                rw.Single(ref U09);
                rw.Single(ref U10);
                if (Version >= 3)
                {
                    rw.Single(ref U11);
                    if (Version >= 4)
                    {
                        rw.Boolean(ref U12);
                        if (Version >= 5)
                        {
                            rw.Boolean(ref U13);
                            if (Version >= 9)
                            {
                                rw.Boolean(ref U14);
                                if (Version >= 10)
                                {
                                    rw.Boolean(ref U15);
                                    if (Version >= 11)
                                    {
                                        rw.Int32(ref U16);
                                        if (Version >= 12)
                                        {
                                            rw.NodeRef<CFuncKeysReal>(ref U17);
                                            if (Version >= 13)
                                            {
                                                rw.NodeRef<CFuncKeysReal>(ref U18);
                                                rw.NodeRef<CFuncKeysReal>(ref U19);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090B2032)]
        public partial class Chunk090B2032 : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B2032;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public bool U05;
            public int U06;
            public int U07;
            public bool U08;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Boolean(ref U05);
                rw.Int32(ref U06);
                rw.Int32(ref U07);
                rw.Boolean(ref U08);
            }
        }

        [Chunk(0x090B2033)]
        public partial class Chunk090B2033 : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B2033;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public bool U03;
            public float U04;
            public float U05;
            public bool U06;
            public CFuncEnvelope? U07;
            public bool U08;
            public CFuncEnvelope? U09;
            public float U10;
            public float U11;
            public bool U12;
            public CFuncColorGradient? U13;
            public int U14;
            public bool U15;
            public bool U16;
            public bool U17;
            public int U18;
            public float U19;
            public float U20;
            public bool U21;
            public CFuncEnvelope? U22;
            public float U23;
            public float U24;
            public float U25;
            public CFuncKeysReal? U26;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Boolean(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Boolean(ref U06);
                rw.NodeRef<CFuncEnvelope>(ref U07);
                rw.Boolean(ref U08);
                rw.NodeRef<CFuncEnvelope>(ref U09);
                rw.Single(ref U10);
                rw.Single(ref U11);
                rw.Boolean(ref U12);
                rw.NodeRef<CFuncColorGradient>(ref U13);
                rw.Int32(ref U14);
                rw.Boolean(ref U15);
                if (Version <= 2)
                {
                    if (Version >= 1)
                    {
                        rw.Boolean(ref U16);
                        if (Version >= 2)
                        {
                            rw.Boolean(ref U17);
                        }
                    }
                }
                if (Version >= 3)
                {
                    rw.Int32(ref U18);
                }
                rw.Single(ref U19);
                rw.Single(ref U20);
                rw.Boolean(ref U21);
                rw.NodeRef<CFuncEnvelope>(ref U22);
                rw.Single(ref U23);
                rw.Single(ref U24);
                if (Version >= 4)
                {
                    rw.Single(ref U25);
                    rw.NodeRef<CFuncKeysReal>(ref U26);
                }
            }
        }

        [Chunk(0x090B2034)]
        public partial class Chunk090B2034 : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B2034;

            public int Version { get; set; }

            public GxLightBall? U01;
            public CFuncEnvelope? U02;
            public CFuncColorGradient? U03;
            public bool U04;
            public bool U05;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<GxLightBall>(ref U01);
                rw.NodeRef<CFuncEnvelope>(ref U02);
                rw.NodeRef<CFuncColorGradient>(ref U03);
                if (Version >= 1)
                {
                    rw.Boolean(ref U04);
                    if (Version >= 2)
                    {
                        rw.Boolean(ref U05);
                    }
                }
            }
        }

        [Chunk(0x090B2035)]
        public partial class Chunk090B2035 : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B2035;

            public int Version { get; set; }

            public CMwNod? U01;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 1)
                {
                    return;
                }
                rw.NodeRef<CMwNod>(ref U01);
            }
        }

        [Chunk(0x090B2036)]
        public partial class Chunk090B2036 : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B2036;

            public int Version { get; set; }

            public bool U01;
            public int U02;
            public int U03;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
            }
        }

        [Chunk(0x090B2037)]
        public partial class Chunk090B2037 : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B2037;

            public int Version { get; set; }

            public int U01;
            public float U02;
            public float U03;
            public CFuncKeysReal? U04;
            public CFuncKeysReal? U05;
            public float U06;
            public float U07;
            public float U08;
            public float U09;
            public float U10;
            public float U11;
            public float U12;
            public float U13;
            public int U14;
            public CFuncKeysReal? U15;
            public float U16;
            public float U17;
            public float U18;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.NodeRef<CFuncKeysReal>(ref U04);
                rw.NodeRef<CFuncKeysReal>(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Single(ref U10);
                rw.Single(ref U11);
                rw.Single(ref U12);
                rw.Single(ref U13);
                rw.Int32(ref U14);
                rw.NodeRef<CFuncKeysReal>(ref U15);
                rw.Single(ref U16);
                rw.Single(ref U17);
                rw.Single(ref U18);
            }
        }

        [Chunk(0x090B2038)]
        public partial class Chunk090B2038 : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B2038;

            public int Version { get; set; }

            public float U01;
            public float U02;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x090B2039)]
        public partial class Chunk090B2039 : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B2039;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public bool U03;
            public float U04;
            public float U05;
            public float U06;
            public bool U07;
            public float U08;
            public float U09;
            public float U10;
            public bool U11;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Boolean(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Boolean(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Single(ref U10);
                rw.Boolean(ref U11);
            }
        }

        [Chunk(0x090B203A)]
        public partial class Chunk090B203A : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B203A;

            public int Version { get; set; }

            public CPlugParticleGpuSpawn? U01;
            public CPlugParticleGpuModel? U02;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 1)
                {
                    rw.NodeRef<CPlugParticleGpuSpawn>(ref U01);
                    rw.NodeRef<CPlugParticleGpuModel>(ref U02);
                }
            }
        }

        [Chunk(0x090B203B)]
        public partial class Chunk090B203B : Chunk<CPlugParticleEmitterSubModel>, IVersionable
        {
            public override uint Id => 0x090B203B;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public float U08;
            public float U09;
            public float U10;
            public float U11;

            public override void ReadWrite(CPlugParticleEmitterSubModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Single(ref U10);
                if (Version >= 1)
                {
                    rw.Single(ref U11);
                }
            }
        }

        public enum EPlugParticleEmitterSubModel
        {
            Standard,
            MultiState,
            OneParticle,
            VortexSim_Particle,
            VortexSim_VortexFilament,
            VortexSim_Repulsor,
            Chain,
            Gpu,
            Energy,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090B2011 => new Chunk090B2011(),
            0x090B2013 => new Chunk090B2013(),
            0x090B2015 => new Chunk090B2015(),
            0x090B2016 => new Chunk090B2016(),
            0x090B2017 => new Chunk090B2017(),
            0x090B2018 => new Chunk090B2018(),
            0x090B2019 => new Chunk090B2019(),
            0x090B201A => new Chunk090B201A(),
            0x090B201B => new Chunk090B201B(),
            0x090B201C => new Chunk090B201C(),
            0x090B201D => new Chunk090B201D(),
            0x090B201E => new Chunk090B201E(),
            0x090B201F => new Chunk090B201F(),
            0x090B2020 => new Chunk090B2020(),
            0x090B2021 => new Chunk090B2021(),
            0x090B2022 => new Chunk090B2022(),
            0x090B2023 => new Chunk090B2023(),
            0x090B202D => new Chunk090B202D(),
            0x090B202E => new Chunk090B202E(),
            0x090B202F => new Chunk090B202F(),
            0x090B2030 => new Chunk090B2030(),
            0x090B2031 => new Chunk090B2031(),
            0x090B2032 => new Chunk090B2032(),
            0x090B2033 => new Chunk090B2033(),
            0x090B2034 => new Chunk090B2034(),
            0x090B2035 => new Chunk090B2035(),
            0x090B2036 => new Chunk090B2036(),
            0x090B2037 => new Chunk090B2037(),
            0x090B2038 => new Chunk090B2038(),
            0x090B2039 => new Chunk090B2039(),
            0x090B203A => new Chunk090B203A(),
            0x090B203B => new Chunk090B203B(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090B5000)]
    public partial class CPlugParticleSplashModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090B5000;

        [Chunk(0x090B5000)]
        public partial class Chunk090B5000 : Chunk<CPlugParticleSplashModel>, IVersionable
        {
            public override uint Id => 0x090B5000;

            public int Version { get; set; }

            public int U01;
            public float U02;
            public float U03;
            public float U04;
            public int U05;
            public float U06;
            public float U07;
            public float U08;
            public bool U09;
            public float U10;
            public float U11;
            public float U12;
            public float U13;
            public float U14;
            public float U15;
            public float U16;
            public bool U17;
            public float U18;
            public float U19;
            public float U20;
            public float U21;
            public float U22;
            public float U23;
            public float U24;
            public float U25;
            public CFuncEnvelope? U26;
            public float U27;
            public float U28;
            public float U29;

            public override void ReadWrite(CPlugParticleSplashModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Int32(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                if (Version >= 1)
                {
                    rw.Boolean(ref U09);
                }
                rw.Single(ref U10);
                rw.Single(ref U11);
                rw.Single(ref U12);
                rw.Single(ref U13);
                rw.Single(ref U14);
                rw.Single(ref U15);
                rw.Single(ref U16);
                rw.Boolean(ref U17);
                rw.Single(ref U18);
                rw.Single(ref U19);
                rw.Single(ref U20);
                rw.Single(ref U21);
                rw.Single(ref U22);
                rw.Single(ref U23);
                if (Version >= 2)
                {
                    rw.Single(ref U24);
                    rw.Single(ref U25);
                    if (Version >= 3)
                    {
                        rw.NodeRef<CFuncEnvelope>(ref U26);
                        if (Version >= 4)
                        {
                            rw.Single(ref U27);
                            rw.Single(ref U28);
                            rw.Single(ref U29);
                        }
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090B5000 => new Chunk090B5000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090E9000)]
    public partial class CPlugVehicleMaterialGroup : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090E9000;

        [Chunk(0x090E9000)]
        public partial class Chunk090E9000 : Chunk<CPlugVehicleMaterialGroup>
        {
            public override uint Id => 0x090E9000;

            public int[]? U01;

            public override void ReadWrite(CPlugVehicleMaterialGroup n, GbxReaderWriter rw)
            {
                rw.Array<int>(ref U01!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090E9000 => new Chunk090E9000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09039000)]
    public partial class CPlugAudioEnvironment : CPlugAudio, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09039000;

        private EEAXPreset eAXPreset;
        [AppliedWithChunk<Chunk09039000>]
        public EEAXPreset EAXPreset { get => eAXPreset; set => eAXPreset = value; }

        private float sizeFactor;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float SizeFactor { get => sizeFactor; set => sizeFactor = value; }

        private float diffusion;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float Diffusion { get => diffusion; set => diffusion = value; }

        private float room;
        [AppliedWithChunk<Chunk09039000>]
        public float Room { get => room; set => room = value; }

        private float roomHFRatio;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float RoomHFRatio { get => roomHFRatio; set => roomHFRatio = value; }

        private float roomLFRatio;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float RoomLFRatio { get => roomLFRatio; set => roomLFRatio = value; }

        private float decayTime;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float DecayTime { get => decayTime; set => decayTime = value; }

        private float decayHFRatio;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float DecayHFRatio { get => decayHFRatio; set => decayHFRatio = value; }

        private float decayLFRatio;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float DecayLFRatio { get => decayLFRatio; set => decayLFRatio = value; }

        private float reflections;
        [AppliedWithChunk<Chunk09039000>]
        public float Reflections { get => reflections; set => reflections = value; }

        private float reflectionsDelay;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float ReflectionsDelay { get => reflectionsDelay; set => reflectionsDelay = value; }

        private float reverb;
        [AppliedWithChunk<Chunk09039000>]
        public float Reverb { get => reverb; set => reverb = value; }

        private float reverbDelay;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float ReverbDelay { get => reverbDelay; set => reverbDelay = value; }

        private float echoTime;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float EchoTime { get => echoTime; set => echoTime = value; }

        private float echoDepth;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float EchoDepth { get => echoDepth; set => echoDepth = value; }

        private float modulationTime;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float ModulationTime { get => modulationTime; set => modulationTime = value; }

        private float modulationDepth;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float ModulationDepth { get => modulationDepth; set => modulationDepth = value; }

        private float rolloffFactor;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float RolloffFactor { get => rolloffFactor; set => rolloffFactor = value; }

        private float airAbsorbtionHF;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float AirAbsorbtionHF { get => airAbsorbtionHF; set => airAbsorbtionHF = value; }

        private float hFReference;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float HFReference { get => hFReference; set => hFReference = value; }

        private float lFReference;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public float LFReference { get => lFReference; set => lFReference = value; }

        private bool decayTimeScale;
        [AppliedWithChunk<Chunk09039000>]
        public bool DecayTimeScale { get => decayTimeScale; set => decayTimeScale = value; }

        private bool reflectionsScale;
        [AppliedWithChunk<Chunk09039000>]
        public bool ReflectionsScale { get => reflectionsScale; set => reflectionsScale = value; }

        private bool reflectionsDelayScale;
        [AppliedWithChunk<Chunk09039000>]
        public bool ReflectionsDelayScale { get => reflectionsDelayScale; set => reflectionsDelayScale = value; }

        private bool reverbScale;
        [AppliedWithChunk<Chunk09039000>]
        public bool ReverbScale { get => reverbScale; set => reverbScale = value; }

        private bool reverbDelayScale;
        [AppliedWithChunk<Chunk09039000>]
        public bool ReverbDelayScale { get => reverbDelayScale; set => reverbDelayScale = value; }

        private bool echoTimeScale;
        [AppliedWithChunk<Chunk09039000>]
        public bool EchoTimeScale { get => echoTimeScale; set => echoTimeScale = value; }

        private bool modulationTimeScale;
        [AppliedWithChunk<Chunk09039000>]
        public bool ModulationTimeScale { get => modulationTimeScale; set => modulationTimeScale = value; }

        private bool decayHFLimitScale;
        [AppliedWithChunk<Chunk09039000>]
        [AppliedWithChunk<Chunk09039002>]
        public bool DecayHFLimitScale { get => decayHFLimitScale; set => decayHFLimitScale = value; }

        private float dopplerFactor;
        [AppliedWithChunk<Chunk09039001>]
        public float DopplerFactor { get => dopplerFactor; set => dopplerFactor = value; }

        private float gain;
        [AppliedWithChunk<Chunk09039002>]
        public float Gain { get => gain; set => gain = value; }

        private float reflectionsGain;
        [AppliedWithChunk<Chunk09039002>]
        public float ReflectionsGain { get => reflectionsGain; set => reflectionsGain = value; }

        private float lateReverbGain;
        [AppliedWithChunk<Chunk09039002>]
        public float LateReverbGain { get => lateReverbGain; set => lateReverbGain = value; }

        [Chunk(0x09039000)]
        public partial class Chunk09039000 : Chunk<CPlugAudioEnvironment>
        {
            public override uint Id => 0x09039000;


            public override void ReadWrite(CPlugAudioEnvironment n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EEAXPreset>(ref n.eAXPreset);
                rw.Single(ref n.sizeFactor);
                rw.Single(ref n.diffusion);
                rw.Single(ref n.room);
                rw.Single(ref n.roomHFRatio);
                rw.Single(ref n.roomLFRatio);
                rw.Single(ref n.decayTime);
                rw.Single(ref n.decayHFRatio);
                rw.Single(ref n.decayLFRatio);
                rw.Single(ref n.reflections);
                rw.Single(ref n.reflectionsDelay);
                rw.Single(ref n.reverb);
                rw.Single(ref n.reverbDelay);
                rw.Single(ref n.echoTime);
                rw.Single(ref n.echoDepth);
                rw.Single(ref n.modulationTime);
                rw.Single(ref n.modulationDepth);
                rw.Single(ref n.rolloffFactor);
                rw.Single(ref n.airAbsorbtionHF);
                rw.Single(ref n.hFReference);
                rw.Single(ref n.lFReference);
                rw.Boolean(ref n.decayTimeScale);
                rw.Boolean(ref n.reflectionsScale);
                rw.Boolean(ref n.reflectionsDelayScale);
                rw.Boolean(ref n.reverbScale);
                rw.Boolean(ref n.reverbDelayScale);
                rw.Boolean(ref n.echoTimeScale);
                rw.Boolean(ref n.modulationTimeScale);
                rw.Boolean(ref n.decayHFLimitScale);
            }
        }

        [Chunk(0x09039001)]
        public partial class Chunk09039001 : Chunk<CPlugAudioEnvironment>
        {
            public override uint Id => 0x09039001;


            public override void ReadWrite(CPlugAudioEnvironment n, GbxReaderWriter rw)
            {
                rw.Single(ref n.dopplerFactor);
            }
        }

        [Chunk(0x09039002)]
        public partial class Chunk09039002 : Chunk<CPlugAudioEnvironment>
        {
            public override uint Id => 0x09039002;


            public override void ReadWrite(CPlugAudioEnvironment n, GbxReaderWriter rw)
            {
                rw.Single(ref n.sizeFactor);
                rw.Single(ref n.diffusion);
                rw.Single(ref n.gain);
                rw.Single(ref n.roomHFRatio);
                rw.Single(ref n.roomLFRatio);
                rw.Single(ref n.decayTime);
                rw.Single(ref n.decayHFRatio);
                rw.Single(ref n.decayLFRatio);
                rw.Single(ref n.reflectionsGain);
                rw.Single(ref n.reflectionsDelay);
                rw.Single(ref n.lateReverbGain);
                rw.Single(ref n.reverbDelay);
                rw.Single(ref n.echoTime);
                rw.Single(ref n.echoDepth);
                rw.Single(ref n.modulationTime);
                rw.Single(ref n.modulationDepth);
                rw.Single(ref n.rolloffFactor);
                rw.Single(ref n.hFReference);
                rw.Single(ref n.lFReference);
                rw.Single(ref n.airAbsorbtionHF); // NOT REALLY SURE
                rw.Boolean(ref n.decayHFLimitScale);
            }
        }

        [Chunk(0x09039004)]
        public partial class Chunk09039004 : Chunk<CPlugAudioEnvironment>, IVersionable
        {
            public override uint Id => 0x09039004;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public float U08;
            public float U09;
            public float U10;
            public float U11;
            public float U12;
            public float U13;
            public float U14;

            public override void ReadWrite(CPlugAudioEnvironment n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                if (Version >= 1)
                {
                    rw.Single(ref U02);
                    if (Version >= 2)
                    {
                        rw.Single(ref U03);
                        rw.Single(ref U04);
                        rw.Single(ref U05);
                        rw.Single(ref U06);
                        rw.Single(ref U07);
                        rw.Single(ref U08);
                        rw.Single(ref U09);
                        rw.Single(ref U10);
                        if (Version >= 3)
                        {
                            rw.Single(ref U11);
                            rw.Single(ref U12);
                            rw.Single(ref U13);
                            rw.Single(ref U14);
                        }
                    }
                }
            }
        }

        public enum EEAXPreset
        {
            Generic,
            PaddedCell,
            Room,
            Bathroom,
            LivingRoom,
            Stoneroom,
            Auditorium,
            ConcertHall,
            Cave,
            Arena,
            Hangar,
            CarpetedHallway,
            Hallway,
            StoneCorridor,
            Alley,
            Forest,
            City,
            Mountains,
            Quarry,
            Plain,
            ParkingLot,
            Sewerpipe,
            Underwater,
            Drugged,
            Dizzy,
            Psychotic,
            Undefined,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09039000 => new Chunk09039000(),
            0x09039001 => new Chunk09039001(),
            0x09039002 => new Chunk09039002(),
            0x09039004 => new Chunk09039004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090BD000)]
    public partial class CPlugTimedPixelArray : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090BD000;
    }

    [Class(0x0903A000)]
    public partial class CPlugMaterialCustom : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0903A000;

        private Bitmap[]? textures;
        [AppliedWithChunk<Chunk0903A006>]
        [AppliedWithChunk<Chunk0903A013>]
        public Bitmap[]? Textures { get => textures; set => textures = value; }

        private GpuFx[]? gpuFxs1;
        [AppliedWithChunk<Chunk0903A00A>]
        public GpuFx[]? GpuFxs1 { get => gpuFxs1; set => gpuFxs1 = value; }

        private GpuFx[]? gpuFxs2;
        [AppliedWithChunk<Chunk0903A00A>]
        public GpuFx[]? GpuFxs2 { get => gpuFxs2; set => gpuFxs2 = value; }

        private BitmapSkip[]? skipSamplers;
        [AppliedWithChunk<Chunk0903A00C>]
        public BitmapSkip[]? SkipSamplers { get => skipSamplers; set => skipSamplers = value; }

        [Chunk(0x0903A004)]
        public partial class Chunk0903A004 : Chunk<CPlugMaterialCustom>
        {
            public override uint Id => 0x0903A004;

            public int[]? U01;

            public override void ReadWrite(CPlugMaterialCustom n, GbxReaderWriter rw)
            {
                rw.Array<int>(ref U01!);
            }
        }

        [Chunk(0x0903A006)]
        public partial class Chunk0903A006 : Chunk<CPlugMaterialCustom>
        {
            public override uint Id => 0x0903A006;


            public override void ReadWrite(CPlugMaterialCustom n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<Bitmap>(ref n.textures!);
            }
        }

        [Chunk(0x0903A00A)]
        public partial class Chunk0903A00A : Chunk<CPlugMaterialCustom>
        {
            public override uint Id => 0x0903A00A;


            public override void Read(CPlugMaterialCustom n, GbxReader r)
            {
                n.GpuFxs1 = r.ReadArrayReadable<GpuFx>();
                n.GpuFxs2 = r.ReadArrayReadable<GpuFx>();
            }

            public override void Write(CPlugMaterialCustom n, GbxWriter w)
            {
                w.WriteArrayWritable<GpuFx>(n.GpuFxs1);
                w.WriteArrayWritable<GpuFx>(n.GpuFxs2);
            }
        }

        [Chunk(0x0903A00B)]
        public partial class Chunk0903A00B : Chunk<CPlugMaterialCustom>
        {
            public override uint Id => 0x0903A00B;

            public uint U01;
            public ulong U02;
            public short U03;
            public short U04;

            public override void ReadWrite(CPlugMaterialCustom n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
                rw.UInt64(ref U02);
                if ((U01&1)!=0)
                {
                    rw.Int16(ref U03);
                    rw.Int16(ref U04);
                }
            }
        }

        [Chunk(0x0903A00C)]
        public partial class Chunk0903A00C : Chunk<CPlugMaterialCustom>
        {
            public override uint Id => 0x0903A00C;


            public override void ReadWrite(CPlugMaterialCustom n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<BitmapSkip>(ref n.skipSamplers!);
            }
        }

        [Chunk(0x0903A00D)]
        public partial class Chunk0903A00D : Chunk<CPlugMaterialCustom>
        {
            public override uint Id => 0x0903A00D;

            public ulong U01;
            public ulong U02;
            public short U03;
            public short U04;

            public override void ReadWrite(CPlugMaterialCustom n, GbxReaderWriter rw)
            {
                rw.UInt64(ref U01);
                rw.UInt64(ref U02);
                if ((U01&1)!=0)
                {
                    rw.Int16(ref U03);
                    rw.Int16(ref U04);
                }
            }
        }

        [Chunk(0x0903A00F)]
        public partial class Chunk0903A00F : SkippableChunk<CPlugMaterialCustom>, IVersionable
        {
            public override uint Id => 0x0903A00F;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public DefineNat[]? U04;

            public override void ReadWrite(CPlugMaterialCustom n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                if (Version >= 1)
                {
                    rw.Single(ref U03);
                    if (Version >= 2)
                    {
                        rw.ArrayReadableWritable<DefineNat>(ref U04!);
                    }
                }
            }
        }

        [Chunk(0x0903A010)]
        public partial class Chunk0903A010 : Chunk<CPlugMaterialCustom>
        {
            public override uint Id => 0x0903A010;

            public CPlugBitmap? U01;
            public Components.GbxRefTableFile? U01File;

            public override void ReadWrite(CPlugMaterialCustom n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugBitmap>(ref U01, ref U01File);
            }
        }

        [Chunk(0x0903A011)]
        public partial class Chunk0903A011 : SkippableChunk<CPlugMaterialCustom>
        {
            public override uint Id => 0x0903A011;

            public int U01;

            public override void ReadWrite(CPlugMaterialCustom n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0903A012)]
        public partial class Chunk0903A012 : Chunk<CPlugMaterialCustom>
        {
            public override uint Id => 0x0903A012;

            public CMwNod? U01;

            public override void ReadWrite(CPlugMaterialCustom n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
            }
        }

        [Chunk(0x0903A013)]
        public partial class Chunk0903A013 : Chunk<CPlugMaterialCustom>, IVersionable
        {
            public override uint Id => 0x0903A013;

            public int Version { get; set; }


            public override void ReadWrite(CPlugMaterialCustom n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<Bitmap>(ref n.textures!, version: 1);
            }
        }

        [Chunk(0x0903A014)]
        public partial class Chunk0903A014 : Chunk<CPlugMaterialCustom>, IVersionable
        {
            public override uint Id => 0x0903A014;

            public int Version { get; set; }

            public CBuffer[]? U01;

            public override void ReadWrite(CPlugMaterialCustom n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<CBuffer>(ref U01!);
            }
        }

        [Chunk(0x0903A015)]
        public partial class Chunk0903A015 : Chunk<CPlugMaterialCustom>, IVersionable
        {
            public override uint Id => 0x0903A015;

            public int Version { get; set; }

            public int U01;
            public string? U02;
            public string? U03;
            public string? U04;
            public string? U05;

            public override void ReadWrite(CPlugMaterialCustom n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 1)
                {
                    rw.Int32(ref U01);
                }
                if (U01==0)
                {
                    rw.String(ref U02);
                    rw.String(ref U03);
                    if (Version >= 2)
                    {
                        rw.String(ref U04);
                        rw.String(ref U05);
                    }
                }
            }
        }

        [Chunk(0x0903A016)]
        public partial class Chunk0903A016 : Chunk<CPlugMaterialCustom>, IVersionable
        {
            public override uint Id => 0x0903A016;

            public int Version { get; set; }

            public ulong U01;
            public ulong U02;
            public int U03;
            public short U04;
            public short U05;

            public override void ReadWrite(CPlugMaterialCustom n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.UInt64(ref U01);
                rw.UInt64(ref U02);
                if (Version >= 1)
                {
                    rw.Int32(ref U03);
                }
                if ((U01&1)!=0)
                {
                    rw.Int16(ref U04);
                    rw.Int16(ref U05);
                }
            }
        }

        public sealed partial class Bitmap : IReadableWritable
        {

            private string? name;
            public string? Name { get => name; set => name = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private CMwNod? texture;
            public CMwNod? Texture { get => textureFile?.GetNode(ref texture) ?? texture; set => texture = value; }
            private Components.GbxRefTableFile? textureFile;
            public Components.GbxRefTableFile? TextureFile { get => textureFile; set => textureFile = value; }
            public CMwNod? GetTexture(GbxReadSettings settings = default, bool exceptions = false) => textureFile?.GetNode(ref texture, settings, exceptions) ?? texture;

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref name);
                rw.Int32(ref u01);
                rw.NodeRef<CMwNod>(ref texture, ref textureFile);
                if (v >= 1)
                {
                    rw.Int32(ref u02);
                    rw.Int32(ref u03);
                }
            }
        }

        public sealed partial class BitmapSkip : IReadableWritable
        {

            private string? name;
            public string? Name { get => name; set => name = value; }

            private bool u01;
            public bool U01 { get => u01; set => u01 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref name);
                rw.Boolean(ref u01);
            }
        }

        public sealed partial class CBuffer : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private byte[]? u02;
            public byte[]? U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Data(ref u02);
            }
        }

        public sealed partial class DefineNat : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.Int32(ref u02);
            }
        }

        public sealed partial class GpuFx : IReadable, IWritable
        {
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0903A004 => new Chunk0903A004(),
            0x0903A006 => new Chunk0903A006(),
            0x0903A00A => new Chunk0903A00A(),
            0x0903A00B => new Chunk0903A00B(),
            0x0903A00C => new Chunk0903A00C(),
            0x0903A00D => new Chunk0903A00D(),
            0x0903A00F => new Chunk0903A00F(),
            0x0903A010 => new Chunk0903A010(),
            0x0903A011 => new Chunk0903A011(),
            0x0903A012 => new Chunk0903A012(),
            0x0903A013 => new Chunk0903A013(),
            0x0903A014 => new Chunk0903A014(),
            0x0903A015 => new Chunk0903A015(),
            0x0903A016 => new Chunk0903A016(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09187000)]
    public partial class NPlugItemPlacement_SClass : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x09187000;

        private string? sizeGroup;
        public string? SizeGroup { get => sizeGroup; set => sizeGroup = value; }

        private string[]? compatibleGroupsIds;
        public string[]? CompatibleGroupsIds { get => compatibleGroupsIds; set => compatibleGroupsIds = value; }

        private bool alwaysUp;
        public bool AlwaysUp { get => alwaysUp; set => alwaysUp = value; }

        private bool alignToInterior;
        public bool AlignToInterior { get => alignToInterior; set => alignToInterior = value; }

        private bool alignToWorldDir;
        public bool AlignToWorldDir { get => alignToWorldDir; set => alignToWorldDir = value; }

        private Vec3 worldDir;
        public Vec3 WorldDir { get => worldDir; set => worldDir = value; }

        private PatchLayout[]? patchLayouts;
        public PatchLayout[]? PatchLayouts { get => patchLayouts; set => patchLayouts = value; }

        private int[]? groupCurPatchLayouts;
        public int[]? GroupCurPatchLayouts { get => groupCurPatchLayouts; set => groupCurPatchLayouts = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.VersionInt32(this);
            rw.Id(ref sizeGroup);
            rw.ArrayId(ref compatibleGroupsIds!);
            rw.Boolean(ref alwaysUp);
            rw.Boolean(ref alignToInterior);
            rw.Boolean(ref alignToWorldDir);
            rw.Vec3(ref worldDir);
            rw.ArrayReadableWritable<PatchLayout>(ref patchLayouts!);
            rw.Array<int>(ref groupCurPatchLayouts!);
        }

        public sealed partial class PatchLayout : IReadableWritable
        {

            private int itemCount;
            public int ItemCount { get => itemCount; set => itemCount = value; }

            private float itemSpacing;
            public float ItemSpacing { get => itemSpacing; set => itemSpacing = value; }

            private int fillAlign;
            public int FillAlign { get => fillAlign; set => fillAlign = value; }

            private int fillDir;
            public int FillDir { get => fillDir; set => fillDir = value; }

            private float normedPos;
            public float NormedPos { get => normedPos; set => normedPos = value; }

            private float u01;
            public float U01 { get => u01; set => u01 = value; }

            private string[]? onlyOnGroups;
            public string[]? OnlyOnGroups { get => onlyOnGroups; set => onlyOnGroups = value; }

            private float altitude;
            public float Altitude { get => altitude; set => altitude = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref itemCount);
                rw.Single(ref itemSpacing);
                rw.Int32(ref fillAlign);
                rw.Int32(ref fillDir);
                rw.Single(ref normedPos);
                rw.Single(ref u01); // DistFromNormedPos?
                rw.ArrayId(ref onlyOnGroups!);
                rw.Single(ref altitude);
                rw.Single(ref u02); // FillBorderOffset?
            }
        }
    }

    [Class(0x0917E000)]
    public partial class CPlugWeather : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0917E000;

        private Vec2 lDirSpecIntens;
        [AppliedWithChunk<Chunk0917E00D>]
        public Vec2 LDirSpecIntens { get => lDirSpecIntens; set => lDirSpecIntens = value; }

        private Vec2 lDirSpecPower;
        [AppliedWithChunk<Chunk0917E00D>]
        public Vec2 LDirSpecPower { get => lDirSpecPower; set => lDirSpecPower = value; }

        private Vec3 seaTwkWaterColor_Night;
        [AppliedWithChunk<Chunk0917E00D>]
        public Vec3 SeaTwkWaterColor_Night { get => seaTwkWaterColor_Night; set => seaTwkWaterColor_Night = value; }

        private Vec3 seaTwkWaterColor_Day;
        [AppliedWithChunk<Chunk0917E00D>]
        public Vec3 SeaTwkWaterColor_Day { get => seaTwkWaterColor_Day; set => seaTwkWaterColor_Day = value; }

        private CPlugFileImg? imageLightAmb;
        [AppliedWithChunk<Chunk0917E00E>]
        public CPlugFileImg? ImageLightAmb { get => imageLightAmbFile?.GetNode(ref imageLightAmb) ?? imageLightAmb; set => imageLightAmb = value; }
        private Components.GbxRefTableFile? imageLightAmbFile;
        public Components.GbxRefTableFile? ImageLightAmbFile { get => imageLightAmbFile; set => imageLightAmbFile = value; }
        public CPlugFileImg? GetImageLightAmb(GbxReadSettings settings = default, bool exceptions = false) => imageLightAmbFile?.GetNode(ref imageLightAmb, settings, exceptions) ?? imageLightAmb;

        private CPlugFileImg? imageLightDirSun;
        [AppliedWithChunk<Chunk0917E00E>]
        public CPlugFileImg? ImageLightDirSun { get => imageLightDirSunFile?.GetNode(ref imageLightDirSun) ?? imageLightDirSun; set => imageLightDirSun = value; }
        private Components.GbxRefTableFile? imageLightDirSunFile;
        public Components.GbxRefTableFile? ImageLightDirSunFile { get => imageLightDirSunFile; set => imageLightDirSunFile = value; }
        public CPlugFileImg? GetImageLightDirSun(GbxReadSettings settings = default, bool exceptions = false) => imageLightDirSunFile?.GetNode(ref imageLightDirSun, settings, exceptions) ?? imageLightDirSun;

        private CPlugFileImg? imageLightDirMoon;
        [AppliedWithChunk<Chunk0917E00E>]
        public CPlugFileImg? ImageLightDirMoon { get => imageLightDirMoonFile?.GetNode(ref imageLightDirMoon) ?? imageLightDirMoon; set => imageLightDirMoon = value; }
        private Components.GbxRefTableFile? imageLightDirMoonFile;
        public Components.GbxRefTableFile? ImageLightDirMoonFile { get => imageLightDirMoonFile; set => imageLightDirMoonFile = value; }
        public CPlugFileImg? GetImageLightDirMoon(GbxReadSettings settings = default, bool exceptions = false) => imageLightDirMoonFile?.GetNode(ref imageLightDirMoon, settings, exceptions) ?? imageLightDirMoon;

        private CPlugFileImg? bitmapFlareSun;
        [AppliedWithChunk<Chunk0917E00E>]
        public CPlugFileImg? BitmapFlareSun { get => bitmapFlareSunFile?.GetNode(ref bitmapFlareSun) ?? bitmapFlareSun; set => bitmapFlareSun = value; }
        private Components.GbxRefTableFile? bitmapFlareSunFile;
        public Components.GbxRefTableFile? BitmapFlareSunFile { get => bitmapFlareSunFile; set => bitmapFlareSunFile = value; }
        public CPlugFileImg? GetBitmapFlareSun(GbxReadSettings settings = default, bool exceptions = false) => bitmapFlareSunFile?.GetNode(ref bitmapFlareSun, settings, exceptions) ?? bitmapFlareSun;

        private CPlugFileImg? bitmapFlareMoon;
        [AppliedWithChunk<Chunk0917E00E>]
        public CPlugFileImg? BitmapFlareMoon { get => bitmapFlareMoonFile?.GetNode(ref bitmapFlareMoon) ?? bitmapFlareMoon; set => bitmapFlareMoon = value; }
        private Components.GbxRefTableFile? bitmapFlareMoonFile;
        public Components.GbxRefTableFile? BitmapFlareMoonFile { get => bitmapFlareMoonFile; set => bitmapFlareMoonFile = value; }
        public CPlugFileImg? GetBitmapFlareMoon(GbxReadSettings settings = default, bool exceptions = false) => bitmapFlareMoonFile?.GetNode(ref bitmapFlareMoon, settings, exceptions) ?? bitmapFlareMoon;

        private float flareAngularSizeSun;
        [AppliedWithChunk<Chunk0917E00E>]
        public float FlareAngularSizeSun { get => flareAngularSizeSun; set => flareAngularSizeSun = value; }

        private float flareAngularSizeMoon;
        [AppliedWithChunk<Chunk0917E00E>]
        public float FlareAngularSizeMoon { get => flareAngularSizeMoon; set => flareAngularSizeMoon = value; }

        private float cameraFarZ;
        [AppliedWithChunk<Chunk0917E00E>]
        public float CameraFarZ { get => cameraFarZ; set => cameraFarZ = value; }

        private CPlugBitmap? bitmapRainFid;
        [AppliedWithChunk<Chunk0917E00E>]
        public CPlugBitmap? BitmapRainFid { get => bitmapRainFid; set => bitmapRainFid = value; }

        private CMwNod? sceneFxFid;
        [AppliedWithChunk<Chunk0917E00E>]
        public CMwNod? SceneFxFid { get => sceneFxFid; set => sceneFxFid = value; }

        private CPlugFileImg? imageLightDirDblSided;
        [AppliedWithChunk<Chunk0917E00F>]
        public CPlugFileImg? ImageLightDirDblSided { get => imageLightDirDblSidedFile?.GetNode(ref imageLightDirDblSided) ?? imageLightDirDblSided; set => imageLightDirDblSided = value; }
        private Components.GbxRefTableFile? imageLightDirDblSidedFile;
        public Components.GbxRefTableFile? ImageLightDirDblSidedFile { get => imageLightDirDblSidedFile; set => imageLightDirDblSidedFile = value; }
        public CPlugFileImg? GetImageLightDirDblSided(GbxReadSettings settings = default, bool exceptions = false) => imageLightDirDblSidedFile?.GetNode(ref imageLightDirDblSided, settings, exceptions) ?? imageLightDirDblSided;

        private CPlugFileImg? bitmapSkyGradV;
        [AppliedWithChunk<Chunk0917E011>]
        public CPlugFileImg? BitmapSkyGradV { get => bitmapSkyGradVFile?.GetNode(ref bitmapSkyGradV) ?? bitmapSkyGradV; set => bitmapSkyGradV = value; }
        private Components.GbxRefTableFile? bitmapSkyGradVFile;
        public Components.GbxRefTableFile? BitmapSkyGradVFile { get => bitmapSkyGradVFile; set => bitmapSkyGradVFile = value; }
        public CPlugFileImg? GetBitmapSkyGradV(GbxReadSettings settings = default, bool exceptions = false) => bitmapSkyGradVFile?.GetNode(ref bitmapSkyGradV, settings, exceptions) ?? bitmapSkyGradV;

        private CPlugFileImg? imageFogColor;
        [AppliedWithChunk<Chunk0917E013>]
        public CPlugFileImg? ImageFogColor { get => imageFogColorFile?.GetNode(ref imageFogColor) ?? imageFogColor; set => imageFogColor = value; }
        private Components.GbxRefTableFile? imageFogColorFile;
        public Components.GbxRefTableFile? ImageFogColorFile { get => imageFogColorFile; set => imageFogColorFile = value; }
        public CPlugFileImg? GetImageFogColor(GbxReadSettings settings = default, bool exceptions = false) => imageFogColorFile?.GetNode(ref imageFogColor, settings, exceptions) ?? imageFogColor;

        private CPlugFileImg? imageSeaColor;
        [AppliedWithChunk<Chunk0917E014>]
        public CPlugFileImg? ImageSeaColor { get => imageSeaColorFile?.GetNode(ref imageSeaColor) ?? imageSeaColor; set => imageSeaColor = value; }
        private Components.GbxRefTableFile? imageSeaColorFile;
        public Components.GbxRefTableFile? ImageSeaColorFile { get => imageSeaColorFile; set => imageSeaColorFile = value; }
        public CPlugFileImg? GetImageSeaColor(GbxReadSettings settings = default, bool exceptions = false) => imageSeaColorFile?.GetNode(ref imageSeaColor, settings, exceptions) ?? imageSeaColor;

        private CPlugClouds? clouds;
        [AppliedWithChunk<Chunk0917E016>]
        public CPlugClouds? Clouds { get => cloudsFile?.GetNode(ref clouds) ?? clouds; set => clouds = value; }
        private Components.GbxRefTableFile? cloudsFile;
        public Components.GbxRefTableFile? CloudsFile { get => cloudsFile; set => cloudsFile = value; }
        public CPlugClouds? GetClouds(GbxReadSettings settings = default, bool exceptions = false) => cloudsFile?.GetNode(ref clouds, settings, exceptions) ?? clouds;

        private GxFogBlender? fogBlender;
        [AppliedWithChunk<Chunk0917E017>]
        public GxFogBlender? FogBlender { get => fogBlenderFile?.GetNode(ref fogBlender) ?? fogBlender; set => fogBlender = value; }
        private Components.GbxRefTableFile? fogBlenderFile;
        public Components.GbxRefTableFile? FogBlenderFile { get => fogBlenderFile; set => fogBlenderFile = value; }
        public GxFogBlender? GetFogBlender(GbxReadSettings settings = default, bool exceptions = false) => fogBlenderFile?.GetNode(ref fogBlender, settings, exceptions) ?? fogBlender;

        [Chunk(0x0917E007)]
        public partial class Chunk0917E007 : Chunk<CPlugWeather>
        {
            public override uint Id => 0x0917E007;

        }

        [Chunk(0x0917E00B)]
        public partial class Chunk0917E00B : Chunk<CPlugWeather>
        {
            public override uint Id => 0x0917E00B;

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;

            public override void ReadWrite(CPlugWeather n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
            }
        }

        [Chunk(0x0917E00D)]
        public partial class Chunk0917E00D : Chunk<CPlugWeather>
        {
            public override uint Id => 0x0917E00D;

            public Vec2 U01;
            public Vec2 U02;
            public Vec2 U03;
            public Vec2 U04;

            public override void ReadWrite(CPlugWeather n, GbxReaderWriter rw)
            {
                rw.Vec2(ref U01);
                rw.Vec2(ref n.lDirSpecIntens);
                rw.Vec2(ref n.lDirSpecPower);
                rw.Vec3(ref n.seaTwkWaterColor_Night);
                rw.Vec3(ref n.seaTwkWaterColor_Day);
                rw.Vec2(ref U02);
                rw.Vec2(ref U03);
                rw.Vec2(ref U04);
            }
        }

        [Chunk(0x0917E00E)]
        public partial class Chunk0917E00E : Chunk<CPlugWeather>
        {
            public override uint Id => 0x0917E00E;

            public byte[]? U01;
            public byte[]? U02;
            public string? U03;
            public float U04;
            public float U05;
            public float U06;

            public override void ReadWrite(CPlugWeather n, GbxReaderWriter rw)
            {
                rw.Data(ref U01!, 28);
                rw.Data(ref U02!, 28);
                rw.Id(ref U03);
                rw.NodeRef<CPlugFileImg>(ref n.imageLightAmb, ref n.imageLightAmbFile);
                rw.NodeRef<CPlugFileImg>(ref n.imageLightDirSun, ref n.imageLightDirSunFile);
                rw.NodeRef<CPlugFileImg>(ref n.imageLightDirMoon, ref n.imageLightDirMoonFile);
                rw.NodeRef<CPlugFileImg>(ref n.bitmapFlareSun, ref n.bitmapFlareSunFile);
                rw.NodeRef<CPlugFileImg>(ref n.bitmapFlareMoon, ref n.bitmapFlareMoonFile);
                rw.Single(ref n.flareAngularSizeSun);
                rw.Single(ref n.flareAngularSizeMoon);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref n.cameraFarZ);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapRainFid);
                rw.NodeRef<CMwNod>(ref n.sceneFxFid);
            }
        }

        [Chunk(0x0917E00F)]
        public partial class Chunk0917E00F : Chunk<CPlugWeather>
        {
            public override uint Id => 0x0917E00F;


            public override void ReadWrite(CPlugWeather n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugFileImg>(ref n.imageLightDirDblSided, ref n.imageLightDirDblSidedFile);
            }
        }

        [Chunk(0x0917E011)]
        public partial class Chunk0917E011 : Chunk<CPlugWeather>
        {
            public override uint Id => 0x0917E011;


            public override void ReadWrite(CPlugWeather n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugFileImg>(ref n.bitmapSkyGradV, ref n.bitmapSkyGradVFile);
            }
        }

        [Chunk(0x0917E013)]
        public partial class Chunk0917E013 : Chunk<CPlugWeather>
        {
            public override uint Id => 0x0917E013;


            public override void ReadWrite(CPlugWeather n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugFileImg>(ref n.imageFogColor, ref n.imageFogColorFile);
            }
        }

        [Chunk(0x0917E014)]
        public partial class Chunk0917E014 : Chunk<CPlugWeather>
        {
            public override uint Id => 0x0917E014;


            public override void ReadWrite(CPlugWeather n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugFileImg>(ref n.imageSeaColor, ref n.imageSeaColorFile);
            }
        }

        [Chunk(0x0917E016)]
        public partial class Chunk0917E016 : Chunk<CPlugWeather>
        {
            public override uint Id => 0x0917E016;


            public override void ReadWrite(CPlugWeather n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugClouds>(ref n.clouds, ref n.cloudsFile);
            }
        }

        [Chunk(0x0917E017)]
        public partial class Chunk0917E017 : Chunk<CPlugWeather>
        {
            public override uint Id => 0x0917E017;


            public override void ReadWrite(CPlugWeather n, GbxReaderWriter rw)
            {
                rw.NodeRef<GxFogBlender>(ref n.fogBlender, ref n.fogBlenderFile);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0917E007 => new Chunk0917E007(),
            0x0917E00B => new Chunk0917E00B(),
            0x0917E00D => new Chunk0917E00D(),
            0x0917E00E => new Chunk0917E00E(),
            0x0917E00F => new Chunk0917E00F(),
            0x0917E011 => new Chunk0917E011(),
            0x0917E013 => new Chunk0917E013(),
            0x0917E014 => new Chunk0917E014(),
            0x0917E016 => new Chunk0917E016(),
            0x0917E017 => new Chunk0917E017(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090D4000)]
    public partial class CPlugFogVolume : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090D4000;

        [Chunk(0x090D4001)]
        public partial class Chunk090D4001 : Chunk<CPlugFogVolume>, IVersionable
        {
            public override uint Id => 0x090D4001;

            public int Version { get; set; }

            public string? U01;

            public override void ReadWrite(CPlugFogVolume n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Id(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090D4001 => new Chunk090D4001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09040000)]
    public abstract partial class CPlugFileGPU : CPlugFileText, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09040000;
    }

    [Class(0x0913B000)]
    public partial class CPlugAnimVariantGroup : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0913B000;
    }

    [Class(0x090A2000)]
    public partial class CPlugDecoratorTree : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090A2000;

        private string? treeId;
        [AppliedWithChunk<Chunk090A2006>]
        [AppliedWithChunk<Chunk090A2007>]
        [AppliedWithChunk<Chunk090A2008>]
        [AppliedWithChunk<Chunk090A2009>]
        public string? TreeId { get => treeId; set => treeId = value; }

        private CPlugMaterial? material;
        [AppliedWithChunk<Chunk090A2006>]
        [AppliedWithChunk<Chunk090A2007>]
        [AppliedWithChunk<Chunk090A2008>]
        [AppliedWithChunk<Chunk090A2009>]
        public CPlugMaterial? Material { get => material; set => material = value; }

        private CPlugTreeLight? treeLight;
        [AppliedWithChunk<Chunk090A2006>]
        [AppliedWithChunk<Chunk090A2007>]
        [AppliedWithChunk<Chunk090A2008>]
        [AppliedWithChunk<Chunk090A2009>]
        public CPlugTreeLight? TreeLight { get => treeLight; set => treeLight = value; }

        private int visibleCond;
        [AppliedWithChunk<Chunk090A2006>]
        [AppliedWithChunk<Chunk090A2007>]
        [AppliedWithChunk<Chunk090A2008>]
        [AppliedWithChunk<Chunk090A2009>]
        public int VisibleCond { get => visibleCond; set => visibleCond = value; }

        private bool visibleApplyOnChilds;
        [AppliedWithChunk<Chunk090A2006>]
        [AppliedWithChunk<Chunk090A2007>]
        [AppliedWithChunk<Chunk090A2008>]
        [AppliedWithChunk<Chunk090A2009>]
        public bool VisibleApplyOnChilds { get => visibleApplyOnChilds; set => visibleApplyOnChilds = value; }

        private int shadowCasterCond;
        [AppliedWithChunk<Chunk090A2006>]
        [AppliedWithChunk<Chunk090A2007>]
        [AppliedWithChunk<Chunk090A2008>]
        [AppliedWithChunk<Chunk090A2009>]
        public int ShadowCasterCond { get => shadowCasterCond; set => shadowCasterCond = value; }

        private bool shadowCasterApplyOnChilds;
        [AppliedWithChunk<Chunk090A2006>]
        [AppliedWithChunk<Chunk090A2007>]
        [AppliedWithChunk<Chunk090A2008>]
        [AppliedWithChunk<Chunk090A2009>]
        public bool ShadowCasterApplyOnChilds { get => shadowCasterApplyOnChilds; set => shadowCasterApplyOnChilds = value; }

        private bool transformVisualToSurface;
        [AppliedWithChunk<Chunk090A2006>]
        [AppliedWithChunk<Chunk090A2007>]
        [AppliedWithChunk<Chunk090A2008>]
        [AppliedWithChunk<Chunk090A2009>]
        public bool TransformVisualToSurface { get => transformVisualToSurface; set => transformVisualToSurface = value; }

        private int existCond;
        [AppliedWithChunk<Chunk090A2007>]
        [AppliedWithChunk<Chunk090A2008>]
        [AppliedWithChunk<Chunk090A2009>]
        public int ExistCond { get => existCond; set => existCond = value; }

        private bool noLocation;
        [AppliedWithChunk<Chunk090A2008>]
        [AppliedWithChunk<Chunk090A2009>]
        public bool NoLocation { get => noLocation; set => noLocation = value; }

        private int collidableCond;
        [AppliedWithChunk<Chunk090A2009>]
        public int CollidableCond { get => collidableCond; set => collidableCond = value; }

        [Chunk(0x090A2006)]
        public partial class Chunk090A2006 : Chunk<CPlugDecoratorTree>
        {
            public override uint Id => 0x090A2006;


            public override void ReadWrite(CPlugDecoratorTree n, GbxReaderWriter rw)
            {
                rw.Id(ref n.treeId);
                rw.NodeRef<CPlugMaterial>(ref n.material);
                rw.NodeRef<CPlugTreeLight>(ref n.treeLight);
                rw.Int32(ref n.visibleCond);
                rw.Boolean(ref n.visibleApplyOnChilds);
                rw.Int32(ref n.shadowCasterCond);
                rw.Boolean(ref n.shadowCasterApplyOnChilds);
                rw.Boolean(ref n.transformVisualToSurface);
            }
        }

        [Chunk(0x090A2007)]
        public partial class Chunk090A2007 : Chunk<CPlugDecoratorTree>
        {
            public override uint Id => 0x090A2007;


            public override void ReadWrite(CPlugDecoratorTree n, GbxReaderWriter rw)
            {
                rw.Id(ref n.treeId);
                rw.NodeRef<CPlugMaterial>(ref n.material);
                rw.NodeRef<CPlugTreeLight>(ref n.treeLight);
                rw.Int32(ref n.existCond);
                rw.Int32(ref n.visibleCond);
                rw.Boolean(ref n.visibleApplyOnChilds);
                rw.Int32(ref n.shadowCasterCond);
                rw.Boolean(ref n.shadowCasterApplyOnChilds);
                rw.Boolean(ref n.transformVisualToSurface);
            }
        }

        [Chunk(0x090A2008)]
        public partial class Chunk090A2008 : Chunk090A2007
        {
            public override uint Id => 0x090A2008;


            public override void ReadWrite(CPlugDecoratorTree n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.Boolean(ref n.noLocation);
            }
        }

        [Chunk(0x090A2009)]
        public partial class Chunk090A2009 : Chunk090A2008
        {
            public override uint Id => 0x090A2009;


            public override void ReadWrite(CPlugDecoratorTree n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.Int32(ref n.collidableCond);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090A2006 => new Chunk090A2006(),
            0x090A2007 => new Chunk090A2007(),
            0x090A2008 => new Chunk090A2008(),
            0x090A2009 => new Chunk090A2009(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090B7000)]
    public partial class CPlugParticleMaterialImpactModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090B7000;
    }

    [Class(0x090D3000)]
    public partial class CPlugFogMatter : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090D3000;

        [Chunk(0x090D3000)]
        public partial class Chunk090D3000 : Chunk<CPlugFogMatter>, IVersionable
        {
            public override uint Id => 0x090D3000;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;

            public override void ReadWrite(CPlugFogMatter n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090D3000 => new Chunk090D3000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09153000)]
    public partial class CPlugVFXFile : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09153000;
    }

    [Class(0x09005000)]
    public partial class CPlugSolid : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09005000;

        private int typeAndIndex;
        [AppliedWithChunk<Chunk09005000>]
        public int TypeAndIndex { get => typeAndIndex; set => typeAndIndex = value; }

        private CPlug? tree;
        [AppliedWithChunk<Chunk0900500D>]
        [AppliedWithChunk<Chunk09005011>]
        public CPlug? Tree { get => treeFile?.GetNode(ref tree) ?? tree; set => tree = value; }
        private Components.GbxRefTableFile? treeFile;
        public Components.GbxRefTableFile? TreeFile { get => treeFile; set => treeFile = value; }
        public CPlug? GetTree(GbxReadSettings settings = default, bool exceptions = false) => treeFile?.GetNode(ref tree, settings, exceptions) ?? tree;

        private PreLightGen? solidPreLightGen;
        [AppliedWithChunk<Chunk09005017>]
        public PreLightGen? SolidPreLightGen { get => solidPreLightGen; set => solidPreLightGen = value; }

        private DateTime? fileWriteTime;
        [AppliedWithChunk<Chunk09005017>]
        public DateTime? FileWriteTime { get => fileWriteTime; set => fileWriteTime = value; }

        [Chunk(0x09005000)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk09005000 : Chunk<CPlugSolid>
        {
            public override uint Id => 0x09005000;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CPlugSolid n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.typeAndIndex);
            }
        }

        [Chunk(0x09005006)]
        public partial class Chunk09005006 : Chunk<CPlugSolid>
        {
            public override uint Id => 0x09005006;

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public Mat3? U07;

            public override void ReadWrite(CPlugSolid n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Mat3(ref U07);
            }
        }

        [Chunk(0x09005007)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX)]
        public partial class Chunk09005007 : Chunk<CPlugSolid>
        {
            public override uint Id => 0x09005007;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX;

            public bool U01;

            public override void ReadWrite(CPlugSolid n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0900500B)]
        public partial class Chunk0900500B : Chunk<CPlugSolid>
        {
            public override uint Id => 0x0900500B;

            public bool U01;
            public bool U02;
            public bool U03;
            public bool U04;
            public bool U05;
            public bool U06;
            public int U07;

            public override void ReadWrite(CPlugSolid n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
                rw.Boolean(ref U03);
                rw.Boolean(ref U04);
                rw.Boolean(ref U05);
                rw.Boolean(ref U06);
                rw.Int32(ref U07);
            }
        }

        [Chunk(0x0900500C)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk0900500C : Chunk<CPlugSolid>
        {
            public override uint Id => 0x0900500C;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC;

            public bool U01;
            public bool U02;
            public bool U03;
            public bool U04;
            public bool U05;
            public bool U06;
            public bool U07;
            public bool U08;
            public bool U09;
            public bool U10;
            public float U11;
            public int U12;
            public float U13;
            public float U14;
            public float U15;
            public float U16;
            public int U17;
            public int U18;

            public override void ReadWrite(CPlugSolid n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
                rw.Boolean(ref U03);
                rw.Boolean(ref U04);
                rw.Boolean(ref U05);
                rw.Boolean(ref U06);
                rw.Boolean(ref U07);
                rw.Boolean(ref U08);
                rw.Boolean(ref U09);
                rw.Boolean(ref U10);
                rw.Single(ref U11);
                rw.Int32(ref U12);
                rw.Single(ref U13);
                rw.Single(ref U14);
                rw.Single(ref U15);
                rw.Single(ref U16);
                rw.Int32(ref U17);
                rw.Int32(ref U18);
            }
        }

        [Chunk(0x0900500D)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk0900500D : Chunk<CPlugSolid>
        {
            public override uint Id => 0x0900500D;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC;

            public bool U01;
            public bool U02;

            public override void ReadWrite(CPlugSolid n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
                rw.NodeRef<CPlug>(ref n.tree, ref n.treeFile);
            }
        }

        [Chunk(0x0900500E)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF)]
        public partial class Chunk0900500E : Chunk<CPlugSolid>
        {
            public override uint Id => 0x0900500E;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF;

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public Iso4 U05;

            public override void ReadWrite(CPlugSolid n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Iso4(ref U05);
            }
        }

        [Chunk(0x0900500F)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk0900500F : Chunk<CPlugSolid>
        {
            public override uint Id => 0x0900500F;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC;

            public float U01;
            public float U02;

            public override void ReadWrite(CPlugSolid n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x09005010)]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk09005010 : Chunk<CPlugSolid>
        {
            public override uint Id => 0x09005010;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;

            public CMwNod? U01;

            public override void ReadWrite(CPlugSolid n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01); // CSceneVehicleEnvironment
            }
        }

        [Chunk(0x09005011)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk09005011 : Chunk<CPlugSolid>
        {
            public override uint Id => 0x09005011;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;

            public bool U01;
            public bool U02;
            public bool? U03;

            public override void ReadWrite(CPlugSolid n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01); // part of SetUseModel, possibly the 'Use' parameter
                rw.Boolean(ref U02); // m_Model != null
                if (U02)
                {
                    rw.Boolean(ref U03);
                }
                rw.NodeRef<CPlug>(ref n.tree, ref n.treeFile);
            }
        }

        [Chunk(0x09005012)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk09005012 : Chunk<CPlugSolid>
        {
            public override uint Id => 0x09005012;

            public override GameVersion GameVersion => GameVersion.TMF;

            public byte U01;

            public override void ReadWrite(CPlugSolid n, GbxReaderWriter rw)
            {
                rw.Byte(ref U01);
            }
        }

        [Chunk(0x09005017, "SolidPreLightGen")]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 3, 3)]
        public partial class Chunk09005017 : Chunk<CPlugSolid>, IVersionable
        {
            public override uint Id => 0x09005017;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }

            public bool U01;
            public byte U02;
            public float U03;
            public bool U04;
            public Rect U05;
            public Rect U06;
            public Int2 U07;
            public BoxAligned[]? U08;

            public override void ReadWrite(CPlugSolid n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 3)
                {
                    rw.Boolean(ref U01);
                    if (U01)
                    {
                        rw.ReadableWritable<PreLightGen>(ref n.solidPreLightGen);
                    }
                }
                if (Version <= 2)
                {
                    rw.Byte(ref U02);
                    rw.Single(ref U03);
                    rw.Boolean(ref U04);
                    rw.Rect(ref U05);
                    rw.Rect(ref U06);
                    rw.Int2(ref U07); // sprite count def
                    if (Version >= 1)
                    {
                        rw.Array<BoxAligned>(ref U08!);
                    }
                }
                if (Version >= 2)
                {
                    rw.FileTime(ref n.fileWriteTime);
                }
            }
        }

        [Chunk(0x09005019)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 0, 3)]
        public partial class Chunk09005019 : Chunk<CPlugSolid>, IVersionable
        {
            public override uint Id => 0x09005019;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }

            public CPlugSound[]? U01;
            public CPlugParticleEmitterModel[]? U02;
            public LocatedInstance[]? U03;
            public LocatedInstance[]? U04;
            public int U05;
            public string[]? U06;
            public Iso4[]? U07;
            public string? U08;
            public int U09;
            public CPlugPath? U10;

            public override void ReadWrite(CPlugSolid n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayNodeRef_deprec<CPlugSound>(ref U01!);
                rw.ArrayNodeRef_deprec<CPlugParticleEmitterModel>(ref U02!);
                rw.ArrayReadableWritable<LocatedInstance>(ref U03!);
                rw.ArrayReadableWritable<LocatedInstance>(ref U04!);
                if (Version >= 1)
                {
                    rw.Int32(ref U05);
                    if (Version >= 2)
                    {
                        rw.ArrayId(ref U06!);
                        rw.Array<Iso4>(ref U07!);
                        if (Version >= 3)
                        {
                            rw.String(ref U08);
                            if (Version >= 4)
                            {
                                rw.Int32(ref U09);
                                if (Version >= 5)
                                {
                                    rw.NodeRef<CPlugPath>(ref U10);
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x0900501A, "lod normal map")]
        public partial class Chunk0900501A : SkippableChunk<CPlugSolid>
        {
            public override uint Id => 0x0900501A;

            public override bool Ignore => true;

        }

        public sealed partial class LocatedInstance : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private Iso4 u02;
            public Iso4 U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Iso4(ref u02);
            }
        }

        public sealed partial class PreLightGen : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private bool u03;
            public bool U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            private float u06;
            public float U06 { get => u06; set => u06 = value; }

            private float u07;
            public float U07 { get => u07; set => u07 = value; }

            private float u08;
            public float U08 { get => u08; set => u08 = value; }

            private float u09;
            public float U09 { get => u09; set => u09 = value; }

            private float u10;
            public float U10 { get => u10; set => u10 = value; }

            private float u11;
            public float U11 { get => u11; set => u11 = value; }

            private int u12;
            public int U12 { get => u12; set => u12 = value; }

            private int u13;
            public int U13 { get => u13; set => u13 = value; }

            private BoxAligned[]? u14;
            public BoxAligned[]? U14 { get => u14; set => u14 = value; }

            private UvGroup[]? u15;
            public UvGroup[]? U15 { get => u15; set => u15 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                rw.Int32(ref u01);
                rw.Single(ref u02);
                rw.Boolean(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
                rw.Single(ref u06);
                rw.Single(ref u07);
                rw.Single(ref u08);
                rw.Single(ref u09);
                rw.Single(ref u10);
                rw.Single(ref u11);
                rw.Int32(ref u12);
                rw.Int32(ref u13);
                rw.Array<BoxAligned>(ref u14!);
                if (Version>=1)
                {
                    rw.ArrayReadableWritable<UvGroup>(ref u15!);
                }
            }
        }

        public sealed partial class UvGroup : IReadableWritable
        {

            private float u01;
            public float U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Single(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09005000 => new Chunk09005000(),
            0x09005006 => new Chunk09005006(),
            0x09005007 => new Chunk09005007(),
            0x0900500B => new Chunk0900500B(),
            0x0900500C => new Chunk0900500C(),
            0x0900500D => new Chunk0900500D(),
            0x0900500E => new Chunk0900500E(),
            0x0900500F => new Chunk0900500F(),
            0x09005010 => new Chunk09005010(),
            0x09005011 => new Chunk09005011(),
            0x09005012 => new Chunk09005012(),
            0x09005017 => new Chunk09005017(),
            0x09005019 => new Chunk09005019(),
            0x0900501A => new Chunk0900501A(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090E5000)]
    public partial class CPlugFlockModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090E5000;

        private float range;
        [AppliedWithChunk<Chunk090E5000>]
        public float Range { get => range; set => range = value; }

        private float cosViewAngle;
        [AppliedWithChunk<Chunk090E5000>]
        public float CosViewAngle { get => cosViewAngle; set => cosViewAngle = value; }

        private float minSpeed;
        [AppliedWithChunk<Chunk090E5000>]
        public float MinSpeed { get => minSpeed; set => minSpeed = value; }

        private float maxSpeed;
        [AppliedWithChunk<Chunk090E5000>]
        public float MaxSpeed { get => maxSpeed; set => maxSpeed = value; }

        private int updateFrequency;
        [AppliedWithChunk<Chunk090E5000>]
        public int UpdateFrequency { get => updateFrequency; set => updateFrequency = value; }

        private float variance;
        [AppliedWithChunk<Chunk090E5000>]
        public float Variance { get => variance; set => variance = value; }

        private float vAvoidance;
        [AppliedWithChunk<Chunk090E5000>]
        public float VAvoidance { get => vAvoidance; set => vAvoidance = value; }

        private float kAvoidance;
        [AppliedWithChunk<Chunk090E5000>]
        public float KAvoidance { get => kAvoidance; set => kAvoidance = value; }

        private float vGrouping;
        [AppliedWithChunk<Chunk090E5000>]
        public float VGrouping { get => vGrouping; set => vGrouping = value; }

        private float kGrouping;
        [AppliedWithChunk<Chunk090E5000>]
        public float KGrouping { get => kGrouping; set => kGrouping = value; }

        private float vMatching;
        [AppliedWithChunk<Chunk090E5000>]
        public float VMatching { get => vMatching; set => vMatching = value; }

        private float kMatching;
        [AppliedWithChunk<Chunk090E5000>]
        public float KMatching { get => kMatching; set => kMatching = value; }

        private float volatility;
        [AppliedWithChunk<Chunk090E5000>]
        public float Volatility { get => volatility; set => volatility = value; }

        private float vGroundAvoid;
        [AppliedWithChunk<Chunk090E5000>]
        public float VGroundAvoid { get => vGroundAvoid; set => vGroundAvoid = value; }

        private float kGroundAvoid;
        [AppliedWithChunk<Chunk090E5000>]
        public float KGroundAvoid { get => kGroundAvoid; set => kGroundAvoid = value; }

        private int standingDuration;
        [AppliedWithChunk<Chunk090E5000>]
        public int StandingDuration { get => standingDuration; set => standingDuration = value; }

        private EFlockType flockType;
        [AppliedWithChunk<Chunk090E5000>]
        public EFlockType FlockType { get => flockType; set => flockType = value; }

        private CMwNod? animFileFid;
        [AppliedWithChunk<Chunk090E5000>]
        public CMwNod? AnimFileFid { get => animFileFidFile?.GetNode(ref animFileFid) ?? animFileFid; set => animFileFid = value; }
        private Components.GbxRefTableFile? animFileFidFile;
        public Components.GbxRefTableFile? AnimFileFidFile { get => animFileFidFile; set => animFileFidFile = value; }
        public CMwNod? GetAnimFileFid(GbxReadSettings settings = default, bool exceptions = false) => animFileFidFile?.GetNode(ref animFileFid, settings, exceptions) ?? animFileFid;

        private int defSpawnCount;
        [AppliedWithChunk<Chunk090E5000>]
        public int DefSpawnCount { get => defSpawnCount; set => defSpawnCount = value; }

        private CMwNod? birdModel;
        [AppliedWithChunk<Chunk090E5000>]
        public CMwNod? BirdModel { get => birdModelFile?.GetNode(ref birdModel) ?? birdModel; set => birdModel = value; }
        private Components.GbxRefTableFile? birdModelFile;
        public Components.GbxRefTableFile? BirdModelFile { get => birdModelFile; set => birdModelFile = value; }
        public CMwNod? GetBirdModel(GbxReadSettings settings = default, bool exceptions = false) => birdModelFile?.GetNode(ref birdModel, settings, exceptions) ?? birdModel;

        private CMwNod? birdModelFid;
        [AppliedWithChunk<Chunk090E5001>]
        public CMwNod? BirdModelFid { get => birdModelFidFile?.GetNode(ref birdModelFid) ?? birdModelFid; set => birdModelFid = value; }
        private Components.GbxRefTableFile? birdModelFidFile;
        public Components.GbxRefTableFile? BirdModelFidFile { get => birdModelFidFile; set => birdModelFidFile = value; }
        public CMwNod? GetBirdModelFid(GbxReadSettings settings = default, bool exceptions = false) => birdModelFidFile?.GetNode(ref birdModelFid, settings, exceptions) ?? birdModelFid;

        private int animPeriod;
        [AppliedWithChunk<Chunk090E5001>]
        public int AnimPeriod { get => animPeriod; set => animPeriod = value; }

        private int animStandingStart;
        [AppliedWithChunk<Chunk090E5001>]
        public int AnimStandingStart { get => animStandingStart; set => animStandingStart = value; }

        private int animStandingEnd;
        [AppliedWithChunk<Chunk090E5001>]
        public int AnimStandingEnd { get => animStandingEnd; set => animStandingEnd = value; }

        private int animGlidingStart;
        [AppliedWithChunk<Chunk090E5001>]
        public int AnimGlidingStart { get => animGlidingStart; set => animGlidingStart = value; }

        private int animGlidingEnd;
        [AppliedWithChunk<Chunk090E5001>]
        public int AnimGlidingEnd { get => animGlidingEnd; set => animGlidingEnd = value; }

        private int animFlappingStart;
        [AppliedWithChunk<Chunk090E5001>]
        public int AnimFlappingStart { get => animFlappingStart; set => animFlappingStart = value; }

        private int animFlappingEnd;
        [AppliedWithChunk<Chunk090E5001>]
        public int AnimFlappingEnd { get => animFlappingEnd; set => animFlappingEnd = value; }

        private CPlugSound? soundLoop;
        [AppliedWithChunk<Chunk090E5002>]
        public CPlugSound? SoundLoop { get => soundLoopFile?.GetNode(ref soundLoop) ?? soundLoop; set => soundLoop = value; }
        private Components.GbxRefTableFile? soundLoopFile;
        public Components.GbxRefTableFile? SoundLoopFile { get => soundLoopFile; set => soundLoopFile = value; }
        public CPlugSound? GetSoundLoop(GbxReadSettings settings = default, bool exceptions = false) => soundLoopFile?.GetNode(ref soundLoop, settings, exceptions) ?? soundLoop;

        private CPlugSound? soundEventTakeOff;
        [AppliedWithChunk<Chunk090E5002>]
        public CPlugSound? SoundEventTakeOff { get => soundEventTakeOff; set => soundEventTakeOff = value; }

        [Chunk(0x090E5000)]
        public partial class Chunk090E5000 : Chunk<CPlugFlockModel>, IVersionable
        {
            public override uint Id => 0x090E5000;

            public int Version { get; set; }

            public float U01;

            public override void ReadWrite(CPlugFlockModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 5)
                {
                    rw.Single(ref n.range);
                    rw.Single(ref n.cosViewAngle);
                    rw.Single(ref n.minSpeed);
                    rw.Single(ref n.maxSpeed);
                    rw.Int32(ref n.updateFrequency);
                    rw.Single(ref n.variance);
                    rw.Single(ref n.vAvoidance);
                    rw.Single(ref n.kAvoidance);
                    rw.Single(ref n.vGrouping);
                    rw.Single(ref n.kGrouping);
                    rw.Single(ref n.vMatching);
                    rw.Single(ref n.kMatching);
                    rw.Single(ref n.volatility);
                    rw.Single(ref n.vGroundAvoid);
                    rw.Single(ref n.kGroundAvoid);
                    rw.Single(ref U01);
                    rw.Int32(ref n.standingDuration);
                    if (Version >= 2)
                    {
                        rw.EnumInt32<EFlockType>(ref n.flockType);
                        if (Version >= 3)
                        {
                            rw.NodeRef<CMwNod>(ref n.animFileFid, ref n.animFileFidFile);
                            if (Version >= 4)
                            {
                                rw.Int32(ref n.defSpawnCount);
                                if (Version >= 5)
                                {
                                    rw.NodeRef<CMwNod>(ref n.birdModel, ref n.birdModelFile);
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090E5001)]
        public partial class Chunk090E5001 : Chunk<CPlugFlockModel>, IVersionable
        {
            public override uint Id => 0x090E5001;

            public int Version { get; set; }


            public override void ReadWrite(CPlugFlockModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CMwNod>(ref n.birdModelFid, ref n.birdModelFidFile);
                rw.Int32(ref n.animPeriod);
                if (Version >= 2)
                {
                    rw.Int32(ref n.animStandingStart);
                    rw.Int32(ref n.animStandingEnd);
                    rw.Int32(ref n.animGlidingStart);
                    rw.Int32(ref n.animGlidingEnd);
                    rw.Int32(ref n.animFlappingStart);
                    rw.Int32(ref n.animFlappingEnd);
                }
            }
        }

        [Chunk(0x090E5002)]
        public partial class Chunk090E5002 : Chunk<CPlugFlockModel>, IVersionable
        {
            public override uint Id => 0x090E5002;

            public int Version { get; set; }


            public override void ReadWrite(CPlugFlockModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugSound>(ref n.soundLoop, ref n.soundLoopFile);
                if (Version >= 2)
                {
                    rw.NodeRef<CPlugSound>(ref n.soundEventTakeOff);
                }
            }
        }

        public enum EFlockType
        {
            Bird,
            Pig,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090E5000 => new Chunk090E5000(),
            0x090E5001 => new Chunk090E5001(),
            0x090E5002 => new Chunk090E5002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0915F000)]
    public partial class CPlugDynaWaterModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0915F000;

        [Chunk(0x0915F000)]
        public partial class Chunk0915F000 : Chunk<CPlugDynaWaterModel>, IVersionable
        {
            public override uint Id => 0x0915F000;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public Keys? U04;
            public Keys? U05;
            public Keys? U06;
            public float U07;
            public Keys? U08;
            public float U09;
            public CPlugSurface? U10;

            public override void ReadWrite(CPlugDynaWaterModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.ReadableWritable<Keys>(ref U04);
                rw.ReadableWritable<Keys>(ref U05);
                rw.ReadableWritable<Keys>(ref U06);
                rw.Single(ref U07);
                rw.ReadableWritable<Keys>(ref U08);
                rw.Single(ref U09);
                if (Version >= 3)
                {
                    rw.NodeRef<CPlugSurface>(ref U10);
                }
            }
        }

        public sealed partial class Keys : IReadableWritable
        {
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0915F000 => new Chunk0915F000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09074000)]
    public partial class CPlugFileVHlsl : CPlugFileGPUV, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09074000;
    }

    [Class(0x09133000)]
    public partial class CPlugAnimSkelJointGroup : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09133000;
    }

    [Class(0x090D7000)]
    public partial class CPlugDynaPointModel : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x090D7000;

        private int u01;
        public int U01 { get => u01; set => u01 = value; }

        private int u02;
        public int U02 { get => u02; set => u02 = value; }

        private int u03;
        public int U03 { get => u03; set => u03 = value; }

        private int u04;
        public int U04 { get => u04; set => u04 = value; }

        private int u05;
        public int U05 { get => u05; set => u05 = value; }

        private int u06;
        public int U06 { get => u06; set => u06 = value; }

        private int u07;
        public int U07 { get => u07; set => u07 = value; }

        private int u08;
        public int U08 { get => u08; set => u08 = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.Int32(ref u01);
            rw.Int32(ref u02);
            rw.Int32(ref u03);
            rw.Int32(ref u04);
            rw.Int32(ref u05);
            rw.Int32(ref u06);
            rw.Int32(ref u07);
            rw.Int32(ref u08);
        }
    }

    [Class(0x0917D000)]
    public partial class CPlugMaterialWaterArray : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0917D000;
    }

    [Class(0x09025000)]
    public abstract partial class CPlugFileImg : CPlugFile, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09025000;
    }

    [Class(0x0902C000)]
    public partial class CPlugVisual3D : CPlugVisual, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0902C000;

        [Chunk(0x0902C002)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0902C002 : Chunk<CPlugVisual3D>
        {
            public override uint Id => 0x0902C002;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;

            public CMwNod? U01;

            public override void ReadWrite(CPlugVisual3D n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
            }
        }

        [Chunk(0x0902C003)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk0902C003 : Chunk<CPlugVisual3D>
        {
            public override uint Id => 0x0902C003;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC;

        }

        [Chunk(0x0902C004)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0902C004 : Chunk<CPlugVisual3D>
        {
            public override uint Id => 0x0902C004;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0902C002 => new Chunk0902C002(),
            0x0902C003 => new Chunk0902C003(),
            0x0902C004 => new Chunk0902C004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090F9000)]
    public partial class CPlugLightUserModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090F9000;

        private Vec3 color;
        [AppliedWithChunk<Chunk090F9000>]
        public Vec3 Color { get => color; set => color = value; }

        private float intensity;
        [AppliedWithChunk<Chunk090F9000>]
        public float Intensity { get => intensity; set => intensity = value; }

        private float distance;
        [AppliedWithChunk<Chunk090F9000>]
        public float Distance { get => distance; set => distance = value; }

        private float pointEmissionRadius;
        [AppliedWithChunk<Chunk090F9000>]
        public float PointEmissionRadius { get => pointEmissionRadius; set => pointEmissionRadius = value; }

        private float pointEmissionLength;
        [AppliedWithChunk<Chunk090F9000>]
        public float PointEmissionLength { get => pointEmissionLength; set => pointEmissionLength = value; }

        private float spotInnerAngle;
        [AppliedWithChunk<Chunk090F9000>]
        public float SpotInnerAngle { get => spotInnerAngle; set => spotInnerAngle = value; }

        private float spotOuterAngle;
        [AppliedWithChunk<Chunk090F9000>]
        public float SpotOuterAngle { get => spotOuterAngle; set => spotOuterAngle = value; }

        private float spotEmissionSizeX;
        [AppliedWithChunk<Chunk090F9000>]
        public float SpotEmissionSizeX { get => spotEmissionSizeX; set => spotEmissionSizeX = value; }

        private float spotEmissionSizeY;
        [AppliedWithChunk<Chunk090F9000>]
        public float SpotEmissionSizeY { get => spotEmissionSizeY; set => spotEmissionSizeY = value; }

        private bool nightOnly;
        [AppliedWithChunk<Chunk090F9000>]
        public bool NightOnly { get => nightOnly; set => nightOnly = value; }

        [Chunk(0x090F9000)]
        public partial class Chunk090F9000 : Chunk<CPlugLightUserModel>, IVersionable
        {
            public override uint Id => 0x090F9000;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CPlugLightUserModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Vec3(ref n.color);
                rw.Single(ref n.intensity);
                rw.Single(ref n.distance);
                rw.Single(ref n.pointEmissionRadius);
                rw.Single(ref n.pointEmissionLength);
                rw.Single(ref n.spotInnerAngle);
                rw.Single(ref n.spotOuterAngle);
                rw.Single(ref n.spotEmissionSizeX);
                rw.Single(ref n.spotEmissionSizeY);
                if (Version >= 1)
                {
                    rw.Boolean(ref n.nightOnly);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090F9000 => new Chunk090F9000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0902F000)]
    public partial class CPlugFileGen : CPlugFileImg, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0902F000;
    }

    [Class(0x0900C000)]
    public partial class CPlugSurface : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0900C000;

        private CPlugSurfaceGeom? geom;
        [AppliedWithChunk<Chunk0900C000>]
        public CPlugSurfaceGeom? Geom { get => geom; set => geom = value; }

        [Chunk(0x0900C000)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk0900C000 : Chunk<CPlugSurface>
        {
            public override uint Id => 0x0900C000;

            public override GameVersion GameVersion => GameVersion.TMF;


            public override void ReadWrite(CPlugSurface n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugSurfaceGeom>(ref n.geom);
                rw.ArrayReadableWritable<SurfMaterial>(ref n.materials!);
            }
        }

        [Chunk(0x0900C003)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 2, 2)]
        public partial class Chunk0900C003 : Chunk<CPlugSurface>
        {
            public override uint Id => 0x0900C003;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

        }

        public sealed partial class Box : IReadable, IWritable
        {
            public BoxAligned Transform { get; set; }
            public short SurfaceIndex { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                Transform = r.ReadBoxAligned();
                if (v >= 1)
                {
                    SurfaceIndex = r.ReadInt16(); // Only relevant for TM2+
                }
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(Transform);
                if (v >= 1)
                {
                    w.Write(SurfaceIndex); // Only relevant for TM2+
                }
            }
        }

        public sealed partial class Sphere : IReadable, IWritable
        {
            public float Size { get; set; }
            public short SurfaceIndex { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                Size = r.ReadSingle();
                if (v >= 1)
                {
                    SurfaceIndex = r.ReadInt16(); // Only relevant for TM2+
                }
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(Size);
                if (v >= 1)
                {
                    w.Write(SurfaceIndex); // Only relevant for TM2+
                }
            }
        }

        public sealed partial class Ellipsoid : IReadable, IWritable
        {
            public Vec3 Size { get; set; }
            public short SurfaceIndex { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                Size = r.ReadVec3();
                if (v >= 1)
                {
                    SurfaceIndex = r.ReadInt16(); // Only relevant for TM2+
                }
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(Size);
                if (v >= 1)
                {
                    w.Write(SurfaceIndex); // Only relevant for TM2+
                }
            }
        }

        public sealed partial class SurfMaterial : IReadableWritable
        {
        }

        public enum MaterialId
        {
            Concrete,
            Pavement,
            Grass,
            Ice,
            Metal,
            Sand,
            Dirt,
            Turbo_Deprecated,
            DirtRoad,
            Rubber,
            SlidingRubber,
            Test,
            Rock,
            Water,
            Wood,
            Danger,
            Asphalt,
            WetDirtRoad,
            WetAsphalt,
            WetPavement,
            WetGrass,
            Snow,
            ResonantMetal,
            GolfBall,
            GolfWall,
            GolfGround,
            Turbo2_Deprecated,
            Bumper_Deprecated,
            NotCollidable,
            FreeWheeling_Deprecated,
            TurboRoulette_Deprecated,
            WallJump,
            MetalTrans,
            Stone,
            Player,
            Trunk,
            TechLaser,
            SlidingWood,
            PlayerOnly,
            Tech,
            TechArmor,
            TechSafe,
            OffZone,
            Bullet,
            TechHook,
            TechGround,
            TechWall,
            TechArrow,
            TechHook2,
            Forest,
            Wheat,
            TechTarget,
            PavementStair,
            TechTeleport,
            Energy,
            TechMagnetic,
            TurboTechMagnetic_Deprecated,
            Turbo2TechMagnetic_Deprecated,
            TurboWood_Deprecated,
            Turbo2Wood_Deprecated,
            FreeWheelingTechMagnetic_Deprecated,
            FreeWheelingWood_Deprecated,
            TechSuperMagnetic,
            TechNucleus,
            TechMagneticAccel,
            MetalFence,
            TechGravityChange,
            TechGravityReset,
            RubberBand,
            Gravel,
            Hack_NoGrip_Deprecated,
            Bumper2_Deprecated,
            NoSteering_Deprecated,
            NoBrakes_Deprecated,
            RoadIce,
            RoadSynthetic,
            Green,
            Plastic,
            DevDebug,
            Free3,
            XXX_Null,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0900C000 => new Chunk0900C000(),
            0x0900C003 => new Chunk0900C003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090D8000)]
    public partial class CPlugFxLightning : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090D8000;

        private CPlugSound? sound;
        [AppliedWithChunk<Chunk090D8000>]
        public CPlugSound? Sound { get => soundFile?.GetNode(ref sound) ?? sound; set => sound = value; }
        private Components.GbxRefTableFile? soundFile;
        public Components.GbxRefTableFile? SoundFile { get => soundFile; set => soundFile = value; }
        public CPlugSound? GetSound(GbxReadSettings settings = default, bool exceptions = false) => soundFile?.GetNode(ref sound, settings, exceptions) ?? sound;

        [Chunk(0x090D8000)]
        public partial class Chunk090D8000 : Chunk<CPlugFxLightning>, IVersionable
        {
            public override uint Id => 0x090D8000;

            public int Version { get; set; }

            public External<CFuncKeysReal>[]? U01;
            public Components.GbxRefTableFile? U01File;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public float U08;
            public float U09;

            public override void ReadWrite(CPlugFxLightning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugSound>(ref n.sound, ref n.soundFile);
                rw.ArrayNodeRef_deprec<CFuncKeysReal>(ref U01!);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                if (Version >= 1)
                {
                    rw.Single(ref U06);
                    rw.Single(ref U07);
                    rw.Single(ref U08);
                    rw.Single(ref U09);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090D8000 => new Chunk090D8000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0915E000)]
    public partial class CPlugMaterialColorTargetTable : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0915E000;
    }

    [Class(0x090ED000)]
    public partial class CPlugVehicleCarPhyTuning : CPlugVehiclePhyTuning, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090ED000;

        private float steerRadiusMin;
        [AppliedWithChunk<Chunk090ED000>]
        public float SteerRadiusMin { get => steerRadiusMin; set => steerRadiusMin = value; }

        private float steerRadiusCoef;
        [AppliedWithChunk<Chunk090ED000>]
        public float SteerRadiusCoef { get => steerRadiusCoef; set => steerRadiusCoef = value; }

        private float maxSpeed;
        [AppliedWithChunk<Chunk090ED000>]
        public float MaxSpeed { get => maxSpeed; set => maxSpeed = value; }

        private float absorbingValKi;
        [AppliedWithChunk<Chunk090ED000>]
        public float AbsorbingValKi { get => absorbingValKi; set => absorbingValKi = value; }

        private float absorbingValKa;
        [AppliedWithChunk<Chunk090ED000>]
        public float AbsorbingValKa { get => absorbingValKa; set => absorbingValKa = value; }

        private float absorbingValMin;
        [AppliedWithChunk<Chunk090ED000>]
        public float AbsorbingValMin { get => absorbingValMin; set => absorbingValMin = value; }

        private float absorbingValMax;
        [AppliedWithChunk<Chunk090ED000>]
        public float AbsorbingValMax { get => absorbingValMax; set => absorbingValMax = value; }

        private float absorbingValRest;
        [AppliedWithChunk<Chunk090ED000>]
        public float AbsorbingValRest { get => absorbingValRest; set => absorbingValRest = value; }

        private float relSpeedMultCoef;
        [AppliedWithChunk<Chunk090ED000>]
        public float RelSpeedMultCoef { get => relSpeedMultCoef; set => relSpeedMultCoef = value; }

        private float debugAbsorbCoef;
        [AppliedWithChunk<Chunk090ED000>]
        public float DebugAbsorbCoef { get => debugAbsorbCoef; set => debugAbsorbCoef = value; }

        private string? name;
        [AppliedWithChunk<Chunk090ED001>]
        public string? Name { get => name; set => name = value; }

        private float mass;
        [AppliedWithChunk<Chunk090ED002>]
        public float Mass { get => mass; set => mass = value; }

        private float cMAftForce;
        [AppliedWithChunk<Chunk090ED002>]
        public float CMAftForce { get => cMAftForce; set => cMAftForce = value; }

        private float cMDownUp;
        [AppliedWithChunk<Chunk090ED002>]
        public float CMDownUp { get => cMDownUp; set => cMDownUp = value; }

        private bool isFakeEngine;
        [AppliedWithChunk<Chunk090ED004>]
        public bool IsFakeEngine { get => isFakeEngine; set => isFakeEngine = value; }

        private float gravityCoef;
        [AppliedWithChunk<Chunk090ED005>]
        public float GravityCoef { get => gravityCoef; set => gravityCoef = value; }

        private float steerSpeed;
        [AppliedWithChunk<Chunk090ED007>]
        public float SteerSpeed { get => steerSpeed; set => steerSpeed = value; }

        private float reverseMaxSpeed;
        [AppliedWithChunk<Chunk090ED008>]
        [AppliedWithChunk<Chunk090ED060>]
        public float ReverseMaxSpeed { get => reverseMaxSpeed; set => reverseMaxSpeed = value; }

        private float turboBoost;
        [AppliedWithChunk<Chunk090ED008>]
        [AppliedWithChunk<Chunk090ED060>]
        public float TurboBoost { get => turboBoost; set => turboBoost = value; }

        private float brakeBase;
        [AppliedWithChunk<Chunk090ED009>]
        public float BrakeBase { get => brakeBase; set => brakeBase = value; }

        private float linearFluidFrictionCoef;
        [AppliedWithChunk<Chunk090ED00A>]
        [AppliedWithChunk<Chunk090ED018>]
        public float LinearFluidFrictionCoef { get => linearFluidFrictionCoef; set => linearFluidFrictionCoef = value; }

        private float angularFluidFrictionCoef1;
        [AppliedWithChunk<Chunk090ED00A>]
        [AppliedWithChunk<Chunk090ED018>]
        public float AngularFluidFrictionCoef1 { get => angularFluidFrictionCoef1; set => angularFluidFrictionCoef1 = value; }

        private float inertiaMass;
        [AppliedWithChunk<Chunk090ED00B>]
        public float InertiaMass { get => inertiaMass; set => inertiaMass = value; }

        private Vec3 inertiaHalfDiag;
        [AppliedWithChunk<Chunk090ED00B>]
        public Vec3 InertiaHalfDiag { get => inertiaHalfDiag; set => inertiaHalfDiag = value; }

        private int tireMaterial;
        [AppliedWithChunk<Chunk090ED00D>]
        public int TireMaterial { get => tireMaterial; set => tireMaterial = value; }

        private EShockModel shockModel;
        [AppliedWithChunk<Chunk090ED00E>]
        public EShockModel ShockModel { get => shockModel; set => shockModel = value; }

        private ESteerModel steerModel;
        [AppliedWithChunk<Chunk090ED010>]
        public ESteerModel SteerModel { get => steerModel; set => steerModel = value; }

        private float steerGroundTorque;
        [AppliedWithChunk<Chunk090ED010>]
        public float SteerGroundTorque { get => steerGroundTorque; set => steerGroundTorque = value; }

        private float soundEngineVolume;
        [AppliedWithChunk<Chunk090ED012>]
        [AppliedWithChunk<Chunk090ED015>]
        [AppliedWithChunk<Chunk090ED032>]
        public float SoundEngineVolume { get => soundEngineVolume; set => soundEngineVolume = value; }

        private float soundSkidSandVolume;
        [AppliedWithChunk<Chunk090ED012>]
        [AppliedWithChunk<Chunk090ED015>]
        [AppliedWithChunk<Chunk090ED032>]
        public float SoundSkidSandVolume { get => soundSkidSandVolume; set => soundSkidSandVolume = value; }

        private float soundImpactVolume;
        [AppliedWithChunk<Chunk090ED012>]
        [AppliedWithChunk<Chunk090ED015>]
        [AppliedWithChunk<Chunk090ED032>]
        public float SoundImpactVolume { get => soundImpactVolume; set => soundImpactVolume = value; }

        private float soundBodyImpact_Hard_Threshold;
        [AppliedWithChunk<Chunk090ED012>]
        [AppliedWithChunk<Chunk090ED015>]
        [AppliedWithChunk<Chunk090ED032>]
        public float SoundBodyImpact_Hard_Threshold { get => soundBodyImpact_Hard_Threshold; set => soundBodyImpact_Hard_Threshold = value; }

        private float soundSkidConcreteVolume;
        [AppliedWithChunk<Chunk090ED015>]
        [AppliedWithChunk<Chunk090ED032>]
        public float SoundSkidConcreteVolume { get => soundSkidConcreteVolume; set => soundSkidConcreteVolume = value; }

        private float displaySteerRadiusMin;
        [AppliedWithChunk<Chunk090ED016>]
        public float DisplaySteerRadiusMin { get => displaySteerRadiusMin; set => displaySteerRadiusMin = value; }

        private float displaySteerRadiusCoef;
        [AppliedWithChunk<Chunk090ED016>]
        public float DisplaySteerRadiusCoef { get => displaySteerRadiusCoef; set => displaySteerRadiusCoef = value; }

        private float decrepitudeImpactVal;
        [AppliedWithChunk<Chunk090ED017>]
        public float DecrepitudeImpactVal { get => decrepitudeImpactVal; set => decrepitudeImpactVal = value; }

        private float decrepitudeCoef;
        [AppliedWithChunk<Chunk090ED017>]
        public float DecrepitudeCoef { get => decrepitudeCoef; set => decrepitudeCoef = value; }

        private float vibrationPeriodSpeedCoef;
        [AppliedWithChunk<Chunk090ED017>]
        public float VibrationPeriodSpeedCoef { get => vibrationPeriodSpeedCoef; set => vibrationPeriodSpeedCoef = value; }

        private float angularFluidFrictionCoef2;
        [AppliedWithChunk<Chunk090ED018>]
        public float AngularFluidFrictionCoef2 { get => angularFluidFrictionCoef2; set => angularFluidFrictionCoef2 = value; }

        private float bodyFrictionCoef;
        [AppliedWithChunk<Chunk090ED019>]
        public float BodyFrictionCoef { get => bodyFrictionCoef; set => bodyFrictionCoef = value; }

        private float bodyFrictionCoef_Metal;
        [AppliedWithChunk<Chunk090ED019>]
        public float BodyFrictionCoef_Metal { get => bodyFrictionCoef_Metal; set => bodyFrictionCoef_Metal = value; }

        private float bodyRestCoef_Metal;
        [AppliedWithChunk<Chunk090ED019>]
        public float BodyRestCoef_Metal { get => bodyRestCoef_Metal; set => bodyRestCoef_Metal = value; }

        private float bodyRestCoef;
        [AppliedWithChunk<Chunk090ED019>]
        public float BodyRestCoef { get => bodyRestCoef; set => bodyRestCoef = value; }

        private float wheelFrictionCoef_Concrete;
        [AppliedWithChunk<Chunk090ED019>]
        public float WheelFrictionCoef_Concrete { get => wheelFrictionCoef_Concrete; set => wheelFrictionCoef_Concrete = value; }

        private float wheelRestCoef_Concrete;
        [AppliedWithChunk<Chunk090ED019>]
        public float WheelRestCoef_Concrete { get => wheelRestCoef_Concrete; set => wheelRestCoef_Concrete = value; }

        private float wheelFrictionCoef_Metal;
        [AppliedWithChunk<Chunk090ED019>]
        public float WheelFrictionCoef_Metal { get => wheelFrictionCoef_Metal; set => wheelFrictionCoef_Metal = value; }

        private float wheelRestCoef_Metal;
        [AppliedWithChunk<Chunk090ED019>]
        public float WheelRestCoef_Metal { get => wheelRestCoef_Metal; set => wheelRestCoef_Metal = value; }

        private float gravityCoefAir;
        [AppliedWithChunk<Chunk090ED01D>]
        public float GravityCoefAir { get => gravityCoefAir; set => gravityCoefAir = value; }

        private float rolloverAxial;
        [AppliedWithChunk<Chunk090ED01D>]
        public float RolloverAxial { get => rolloverAxial; set => rolloverAxial = value; }

        private int airControlDuration;
        [AppliedWithChunk<Chunk090ED01E>]
        public int AirControlDuration { get => airControlDuration; set => airControlDuration = value; }

        private float steerAngleMax;
        [AppliedWithChunk<Chunk090ED020>]
        public float SteerAngleMax { get => steerAngleMax; set => steerAngleMax = value; }

        private float slipAngleForceMax;
        [AppliedWithChunk<Chunk090ED020>]
        public float SlipAngleForceMax { get => slipAngleForceMax; set => slipAngleForceMax = value; }

        private float slipAngleForceCoef1;
        [AppliedWithChunk<Chunk090ED020>]
        public float SlipAngleForceCoef1 { get => slipAngleForceCoef1; set => slipAngleForceCoef1 = value; }

        private float slipAngleForceCoef2;
        [AppliedWithChunk<Chunk090ED020>]
        public float SlipAngleForceCoef2 { get => slipAngleForceCoef2; set => slipAngleForceCoef2 = value; }

        private float angularSpeedYImpulseScale;
        [AppliedWithChunk<Chunk090ED023>]
        public float AngularSpeedYImpulseScale { get => angularSpeedYImpulseScale; set => angularSpeedYImpulseScale = value; }

        private float steerLowSpeed;
        [AppliedWithChunk<Chunk090ED023>]
        public float SteerLowSpeed { get => steerLowSpeed; set => steerLowSpeed = value; }

        private CFuncKeysReal? accelCurve;
        [AppliedWithChunk<Chunk090ED024>]
        public CFuncKeysReal? AccelCurve { get => accelCurve; set => accelCurve = value; }

        private float lateralSlopeAdherenceMin;
        [AppliedWithChunk<Chunk090ED026>]
        public float LateralSlopeAdherenceMin { get => lateralSlopeAdherenceMin; set => lateralSlopeAdherenceMin = value; }

        private float lateralSlopeAdherenceMax;
        [AppliedWithChunk<Chunk090ED026>]
        public float LateralSlopeAdherenceMax { get => lateralSlopeAdherenceMax; set => lateralSlopeAdherenceMax = value; }

        private float axialSlopeAdherenceMin;
        [AppliedWithChunk<Chunk090ED026>]
        public float AxialSlopeAdherenceMin { get => axialSlopeAdherenceMin; set => axialSlopeAdherenceMin = value; }

        private float axialSlopeAdherenceMax;
        [AppliedWithChunk<Chunk090ED026>]
        public float AxialSlopeAdherenceMax { get => axialSlopeAdherenceMax; set => axialSlopeAdherenceMax = value; }

        private float steerGroundTorqueSlippingCoef;
        [AppliedWithChunk<Chunk090ED027>]
        public float SteerGroundTorqueSlippingCoef { get => steerGroundTorqueSlippingCoef; set => steerGroundTorqueSlippingCoef = value; }

        private float maxSideFrictionBlendCoef;
        [AppliedWithChunk<Chunk090ED027>]
        public float MaxSideFrictionBlendCoef { get => maxSideFrictionBlendCoef; set => maxSideFrictionBlendCoef = value; }

        private CFuncKeysReal? maxSideFriction;
        [AppliedWithChunk<Chunk090ED028>]
        public CFuncKeysReal? MaxSideFriction { get => maxSideFriction; set => maxSideFriction = value; }

        private float maxSideFrictionSliding;
        [AppliedWithChunk<Chunk090ED028>]
        public float MaxSideFrictionSliding { get => maxSideFrictionSliding; set => maxSideFrictionSliding = value; }

        private float groundSlowDownBase;
        [AppliedWithChunk<Chunk090ED028>]
        public float GroundSlowDownBase { get => groundSlowDownBase; set => groundSlowDownBase = value; }

        private float absorbTension;
        [AppliedWithChunk<Chunk090ED028>]
        public float AbsorbTension { get => absorbTension; set => absorbTension = value; }

        private float sideFriction1;
        [AppliedWithChunk<Chunk090ED029>]
        public float SideFriction1 { get => sideFriction1; set => sideFriction1 = value; }

        private CFuncKeysReal? rolloverLateral;
        [AppliedWithChunk<Chunk090ED029>]
        public CFuncKeysReal? RolloverLateral { get => rolloverLateral; set => rolloverLateral = value; }

        private CFuncKeysReal? lateralContactSlowDown;
        [AppliedWithChunk<Chunk090ED02A>]
        public CFuncKeysReal? LateralContactSlowDown { get => lateralContactSlowDown; set => lateralContactSlowDown = value; }

        private CFuncKeysReal? steerSlowDown;
        [AppliedWithChunk<Chunk090ED02B>]
        public CFuncKeysReal? SteerSlowDown { get => steerSlowDown; set => steerSlowDown = value; }

        private float sideFriction2;
        [AppliedWithChunk<Chunk090ED02B>]
        public float SideFriction2 { get => sideFriction2; set => sideFriction2 = value; }

        private float rubberBallElasticity;
        [AppliedWithChunk<Chunk090ED02B>]
        public float RubberBallElasticity { get => rubberBallElasticity; set => rubberBallElasticity = value; }

        private int steerSlowDownFadeInDuration;
        [AppliedWithChunk<Chunk090ED02B>]
        public int SteerSlowDownFadeInDuration { get => steerSlowDownFadeInDuration; set => steerSlowDownFadeInDuration = value; }

        private CFuncKeysReal? rolloverLateralFromAngle;
        [AppliedWithChunk<Chunk090ED02C>]
        public CFuncKeysReal? RolloverLateralFromAngle { get => rolloverLateralFromAngle; set => rolloverLateralFromAngle = value; }

        private float maxAngularSpeedYAirControl;
        [AppliedWithChunk<Chunk090ED02C>]
        public float MaxAngularSpeedYAirControl { get => maxAngularSpeedYAirControl; set => maxAngularSpeedYAirControl = value; }

        private float brakeCoef;
        [AppliedWithChunk<Chunk090ED02C>]
        public float BrakeCoef { get => brakeCoef; set => brakeCoef = value; }

        private float brakeMax;
        [AppliedWithChunk<Chunk090ED02C>]
        public float BrakeMax { get => brakeMax; set => brakeMax = value; }

        private float brakeMaxDynamic;
        [AppliedWithChunk<Chunk090ED02C>]
        public float BrakeMaxDynamic { get => brakeMaxDynamic; set => brakeMaxDynamic = value; }

        private float groundSlowDownCoef;
        [AppliedWithChunk<Chunk090ED02C>]
        public float GroundSlowDownCoef { get => groundSlowDownCoef; set => groundSlowDownCoef = value; }

        private int steerSlowDownFadeOutDuration;
        [AppliedWithChunk<Chunk090ED02D>]
        public int SteerSlowDownFadeOutDuration { get => steerSlowDownFadeOutDuration; set => steerSlowDownFadeOutDuration = value; }

        private float steerSlowDownCoef;
        [AppliedWithChunk<Chunk090ED02E>]
        public float SteerSlowDownCoef { get => steerSlowDownCoef; set => steerSlowDownCoef = value; }

        private int turboDuration;
        [AppliedWithChunk<Chunk090ED02F>]
        [AppliedWithChunk<Chunk090ED060>]
        public int TurboDuration { get => turboDuration; set => turboDuration = value; }

        private CFuncKeysReal? steerDriveTorque;
        [AppliedWithChunk<Chunk090ED030>]
        public CFuncKeysReal? SteerDriveTorque { get => steerDriveTorque; set => steerDriveTorque = value; }

        private float limitToMaxSpeedForce;
        [AppliedWithChunk<Chunk090ED031>]
        public float LimitToMaxSpeedForce { get => limitToMaxSpeedForce; set => limitToMaxSpeedForce = value; }

        private float slopeSpeedGainLimit;
        [AppliedWithChunk<Chunk090ED031>]
        public float SlopeSpeedGainLimit { get => slopeSpeedGainLimit; set => slopeSpeedGainLimit = value; }

        private float soundWheelImpact_Hard_Threshold;
        [AppliedWithChunk<Chunk090ED032>]
        public float SoundWheelImpact_Hard_Threshold { get => soundWheelImpact_Hard_Threshold; set => soundWheelImpact_Hard_Threshold = value; }

        private float soundWheelImpact_Soft_Threshold;
        [AppliedWithChunk<Chunk090ED032>]
        public float SoundWheelImpact_Soft_Threshold { get => soundWheelImpact_Soft_Threshold; set => soundWheelImpact_Soft_Threshold = value; }

        private float soundBodyImpact_Soft_Threshold;
        [AppliedWithChunk<Chunk090ED032>]
        public float SoundBodyImpact_Soft_Threshold { get => soundBodyImpact_Soft_Threshold; set => soundBodyImpact_Soft_Threshold = value; }

        private float angularSpeedClamp;
        [AppliedWithChunk<Chunk090ED033>]
        public float AngularSpeedClamp { get => angularSpeedClamp; set => angularSpeedClamp = value; }

        private float linearSpeed2PositiveDeltaMax;
        [AppliedWithChunk<Chunk090ED034>]
        public float LinearSpeed2PositiveDeltaMax { get => linearSpeed2PositiveDeltaMax; set => linearSpeed2PositiveDeltaMax = value; }

        private bool noSteerSlowDownWhenSlipping;
        [AppliedWithChunk<Chunk090ED035>]
        public bool NoSteerSlowDownWhenSlipping { get => noSteerSlowDownWhenSlipping; set => noSteerSlowDownWhenSlipping = value; }

        private float m4LateralFrictionSquareForce;
        [AppliedWithChunk<Chunk090ED036>]
        public float M4LateralFrictionSquareForce { get => m4LateralFrictionSquareForce; set => m4LateralFrictionSquareForce = value; }

        private float m4LateralFrictionTorque;
        [AppliedWithChunk<Chunk090ED036>]
        public float M4LateralFrictionTorque { get => m4LateralFrictionTorque; set => m4LateralFrictionTorque = value; }

        private float m4LateralFrictionForce;
        [AppliedWithChunk<Chunk090ED036>]
        public float M4LateralFrictionForce { get => m4LateralFrictionForce; set => m4LateralFrictionForce = value; }

        private CFuncKeysReal? m4SteerRadiusFromSpeed;
        [AppliedWithChunk<Chunk090ED036>]
        public CFuncKeysReal? M4SteerRadiusFromSpeed { get => m4SteerRadiusFromSpeed; set => m4SteerRadiusFromSpeed = value; }

        private CFuncKeysReal? m4MaxFrictionTorqueFromSpeed;
        [AppliedWithChunk<Chunk090ED037>]
        public CFuncKeysReal? M4MaxFrictionTorqueFromSpeed { get => m4MaxFrictionTorqueFromSpeed; set => m4MaxFrictionTorqueFromSpeed = value; }

        private float m4MaxFrictionTorqueWhenSlippingCoef;
        [AppliedWithChunk<Chunk090ED038>]
        public float M4MaxFrictionTorqueWhenSlippingCoef { get => m4MaxFrictionTorqueWhenSlippingCoef; set => m4MaxFrictionTorqueWhenSlippingCoef = value; }

        private CFuncKeysReal? m4MaxFrictionForceFromSpeed;
        [AppliedWithChunk<Chunk090ED038>]
        public CFuncKeysReal? M4MaxFrictionForceFromSpeed { get => m4MaxFrictionForceFromSpeed; set => m4MaxFrictionForceFromSpeed = value; }

        private float m4MaxFrictionForceWhenSlipping;
        [AppliedWithChunk<Chunk090ED038>]
        public float M4MaxFrictionForceWhenSlipping { get => m4MaxFrictionForceWhenSlipping; set => m4MaxFrictionForceWhenSlipping = value; }

        private float m4SteerRadiusWhenSlippingCoef;
        [AppliedWithChunk<Chunk090ED038>]
        public float M4SteerRadiusWhenSlippingCoef { get => m4SteerRadiusWhenSlippingCoef; set => m4SteerRadiusWhenSlippingCoef = value; }

        private float m4LateralFrictionSquareTorque;
        [AppliedWithChunk<Chunk090ED039>]
        public float M4LateralFrictionSquareTorque { get => m4LateralFrictionSquareTorque; set => m4LateralFrictionSquareTorque = value; }

        private float m4SlipAngleSpeed;
        [AppliedWithChunk<Chunk090ED03A>]
        public float M4SlipAngleSpeed { get => m4SlipAngleSpeed; set => m4SlipAngleSpeed = value; }

        private float m4SteerRadiusCoefFromSlipAngle;
        [AppliedWithChunk<Chunk090ED03A>]
        public float M4SteerRadiusCoefFromSlipAngle { get => m4SteerRadiusCoefFromSlipAngle; set => m4SteerRadiusCoefFromSlipAngle = value; }

        private float m4LeaveSlippingSpeed;
        [AppliedWithChunk<Chunk090ED03B>]
        public float M4LeaveSlippingSpeed { get => m4LeaveSlippingSpeed; set => m4LeaveSlippingSpeed = value; }

        private float m4SteerAngleWhenSlippingMax;
        [AppliedWithChunk<Chunk090ED03C>]
        public float M4SteerAngleWhenSlippingMax { get => m4SteerAngleWhenSlippingMax; set => m4SteerAngleWhenSlippingMax = value; }

        private CFuncKeysReal? m5SlippingAccelCurve;
        [AppliedWithChunk<Chunk090ED03D>]
        public CFuncKeysReal? M5SlippingAccelCurve { get => m5SlippingAccelCurve; set => m5SlippingAccelCurve = value; }

        private int m5LateralConstantSlowDownDuration;
        [AppliedWithChunk<Chunk090ED03E>]
        public int M5LateralConstantSlowDownDuration { get => m5LateralConstantSlowDownDuration; set => m5LateralConstantSlowDownDuration = value; }

        private CFuncKeysReal? m5SteerCoefFromSpeed;
        [AppliedWithChunk<Chunk090ED03F>]
        public CFuncKeysReal? M5SteerCoefFromSpeed { get => m5SteerCoefFromSpeed; set => m5SteerCoefFromSpeed = value; }

        private CFuncKeysReal? m5SmoothInputSteerDurationFromSpeed;
        [AppliedWithChunk<Chunk090ED040>]
        public CFuncKeysReal? M5SmoothInputSteerDurationFromSpeed { get => m5SmoothInputSteerDurationFromSpeed; set => m5SmoothInputSteerDurationFromSpeed = value; }

        private float m5MaxAxialRolloverTorque;
        [AppliedWithChunk<Chunk090ED041>]
        public float M5MaxAxialRolloverTorque { get => m5MaxAxialRolloverTorque; set => m5MaxAxialRolloverTorque = value; }

        private int m5KeepSlidingAccelDuration;
        [AppliedWithChunk<Chunk090ED041>]
        public int M5KeepSlidingAccelDuration { get => m5KeepSlidingAccelDuration; set => m5KeepSlidingAccelDuration = value; }

        private int m5KeepSteerSlowDownDurarion;
        [AppliedWithChunk<Chunk090ED042>]
        public int M5KeepSteerSlowDownDurarion { get => m5KeepSteerSlowDownDurarion; set => m5KeepSteerSlowDownDurarion = value; }

        private int m5KeepNoSteerSlowDownWhenSlippingDuration;
        [AppliedWithChunk<Chunk090ED043>]
        public int M5KeepNoSteerSlowDownWhenSlippingDuration { get => m5KeepNoSteerSlowDownWhenSlippingDuration; set => m5KeepNoSteerSlowDownWhenSlippingDuration = value; }

        private float m5AccelSlipCoefMax;
        [AppliedWithChunk<Chunk090ED044>]
        public float M5AccelSlipCoefMax { get => m5AccelSlipCoefMax; set => m5AccelSlipCoefMax = value; }

        private float waterGravity;
        [AppliedWithChunk<Chunk090ED045>]
        [AppliedWithChunk<Chunk090ED046>]
        public float WaterGravity { get => waterGravity; set => waterGravity = value; }

        private float waterReboundMinHSpeed;
        [AppliedWithChunk<Chunk090ED045>]
        [AppliedWithChunk<Chunk090ED046>]
        public float WaterReboundMinHSpeed { get => waterReboundMinHSpeed; set => waterReboundMinHSpeed = value; }

        private float waterBumpMinSpeed;
        [AppliedWithChunk<Chunk090ED046>]
        public float WaterBumpMinSpeed { get => waterBumpMinSpeed; set => waterBumpMinSpeed = value; }

        private CFuncKeysReal? waterBumpSlowDownFromSpeedRatio;
        [AppliedWithChunk<Chunk090ED046>]
        public CFuncKeysReal? WaterBumpSlowDownFromSpeedRatio { get => waterBumpSlowDownFromSpeedRatio; set => waterBumpSlowDownFromSpeedRatio = value; }

        private CFuncKeysReal? waterFrictionFromSpeed;
        [AppliedWithChunk<Chunk090ED046>]
        public CFuncKeysReal? WaterFrictionFromSpeed { get => waterFrictionFromSpeed; set => waterFrictionFromSpeed = value; }

        private CFuncKeysReal? waterReboundFromSpeedRatio;
        [AppliedWithChunk<Chunk090ED046>]
        public CFuncKeysReal? WaterReboundFromSpeedRatio { get => waterReboundFromSpeedRatio; set => waterReboundFromSpeedRatio = value; }

        private float waterAngularFriction;
        [AppliedWithChunk<Chunk090ED047>]
        public float WaterAngularFriction { get => waterAngularFriction; set => waterAngularFriction = value; }

        private CFuncKeysReal? waterSplashFromSpeed;
        [AppliedWithChunk<Chunk090ED048>]
        public CFuncKeysReal? WaterSplashFromSpeed { get => waterSplashFromSpeed; set => waterSplashFromSpeed = value; }

        private CFuncKeysReal? modulationFromWheelCompression;
        [AppliedWithChunk<Chunk090ED049>]
        public CFuncKeysReal? ModulationFromWheelCompression { get => modulationFromWheelCompression; set => modulationFromWheelCompression = value; }

        private float m6InertialMass;
        [AppliedWithChunk<Chunk090ED04A>]
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6InertialMass { get => m6InertialMass; set => m6InertialMass = value; }

        private float m6ForceEpsilon;
        [AppliedWithChunk<Chunk090ED04D>]
        public float M6ForceEpsilon { get => m6ForceEpsilon; set => m6ForceEpsilon = value; }

        private float m6InertialTorqueModualtionX;
        [AppliedWithChunk<Chunk090ED04E>]
        public float M6InertialTorqueModualtionX { get => m6InertialTorqueModualtionX; set => m6InertialTorqueModualtionX = value; }

        private float m6InertialTorqueModulationZ;
        [AppliedWithChunk<Chunk090ED04E>]
        public float M6InertialTorqueModulationZ { get => m6InertialTorqueModulationZ; set => m6InertialTorqueModulationZ = value; }

        private float m6MaxSpeed4Burnout;
        [AppliedWithChunk<Chunk090ED04F>]
        public float M6MaxSpeed4Burnout { get => m6MaxSpeed4Burnout; set => m6MaxSpeed4Burnout = value; }

        private CFuncKeysReal? m6BurnoutRadius;
        [AppliedWithChunk<Chunk090ED04F>]
        public CFuncKeysReal? M6BurnoutRadius { get => m6BurnoutRadius; set => m6BurnoutRadius = value; }

        private float m6BurnoutFricMod;
        [AppliedWithChunk<Chunk090ED051>]
        public float M6BurnoutFricMod { get => m6BurnoutFricMod; set => m6BurnoutFricMod = value; }

        private CFuncKeysReal? m6RolloverLateralFromSpeedRatio;
        [AppliedWithChunk<Chunk090ED052>]
        public CFuncKeysReal? M6RolloverLateralFromSpeedRatio { get => m6RolloverLateralFromSpeedRatio; set => m6RolloverLateralFromSpeedRatio = value; }

        private float m6BurnoutCenterForceCoeff2;
        [AppliedWithChunk<Chunk090ED053>]
        public float M6BurnoutCenterForceCoeff2 { get => m6BurnoutCenterForceCoeff2; set => m6BurnoutCenterForceCoeff2 = value; }

        private float m6BurnoutRpmAcc;
        [AppliedWithChunk<Chunk090ED056>]
        public float M6BurnoutRpmAcc { get => m6BurnoutRpmAcc; set => m6BurnoutRpmAcc = value; }

        private float m6AirRpmAcc;
        [AppliedWithChunk<Chunk090ED056>]
        public float M6AirRpmAcc { get => m6AirRpmAcc; set => m6AirRpmAcc = value; }

        private float m6AirRpmDeadening;
        [AppliedWithChunk<Chunk090ED056>]
        public float M6AirRpmDeadening { get => m6AirRpmDeadening; set => m6AirRpmDeadening = value; }

        private float[]? m6RpmWantedOnGearUp;
        [AppliedWithChunk<Chunk090ED057>]
        public float[]? M6RpmWantedOnGearUp { get => m6RpmWantedOnGearUp; set => m6RpmWantedOnGearUp = value; }

        private float m6RpmLossCoefOnGearUp;
        [AppliedWithChunk<Chunk090ED058>]
        public float M6RpmLossCoefOnGearUp { get => m6RpmLossCoefOnGearUp; set => m6RpmLossCoefOnGearUp = value; }

        private float m6RpmGainCoefOnGearDown;
        [AppliedWithChunk<Chunk090ED059>]
        public float M6RpmGainCoefOnGearDown { get => m6RpmGainCoefOnGearDown; set => m6RpmGainCoefOnGearDown = value; }

        private float m6SpeedLimitPositiveForTakeOffFront;
        [AppliedWithChunk<Chunk090ED059>]
        public float M6SpeedLimitPositiveForTakeOffFront { get => m6SpeedLimitPositiveForTakeOffFront; set => m6SpeedLimitPositiveForTakeOffFront = value; }

        private float m6RpmGainOnTakeOff;
        [AppliedWithChunk<Chunk090ED059>]
        public float M6RpmGainOnTakeOff { get => m6RpmGainOnTakeOff; set => m6RpmGainOnTakeOff = value; }

        private float m6RpmLossOnTakeOffFinished;
        [AppliedWithChunk<Chunk090ED059>]
        public float M6RpmLossOnTakeOffFinished { get => m6RpmLossOnTakeOffFinished; set => m6RpmLossOnTakeOffFinished = value; }

        private float m6SpeedLimitPositiveForTakeOffRear;
        [AppliedWithChunk<Chunk090ED05A>]
        public float M6SpeedLimitPositiveForTakeOffRear { get => m6SpeedLimitPositiveForTakeOffRear; set => m6SpeedLimitPositiveForTakeOffRear = value; }

        private float m6SpeedLimitNegForTakeOffFront;
        [AppliedWithChunk<Chunk090ED05A>]
        public float M6SpeedLimitNegForTakeOffFront { get => m6SpeedLimitNegForTakeOffFront; set => m6SpeedLimitNegForTakeOffFront = value; }

        private float m6SpeedLimitNegTakeOffRear;
        [AppliedWithChunk<Chunk090ED05A>]
        public float M6SpeedLimitNegTakeOffRear { get => m6SpeedLimitNegTakeOffRear; set => m6SpeedLimitNegTakeOffRear = value; }

        private CFuncKeysReal? brakeHeatSpeedFromFBrake;
        [AppliedWithChunk<Chunk090ED05B>]
        public CFuncKeysReal? BrakeHeatSpeedFromFBrake { get => brakeHeatSpeedFromFBrake; set => brakeHeatSpeedFromFBrake = value; }

        private float brakeCoolingSpeed;
        [AppliedWithChunk<Chunk090ED05B>]
        public float BrakeCoolingSpeed { get => brakeCoolingSpeed; set => brakeCoolingSpeed = value; }

        private float m6BrakeMaxRear;
        [AppliedWithChunk<Chunk090ED05C>]
        public float M6BrakeMaxRear { get => m6BrakeMaxRear; set => m6BrakeMaxRear = value; }

        private float m6BrakeMaxDynamicRear;
        [AppliedWithChunk<Chunk090ED05C>]
        public float M6BrakeMaxDynamicRear { get => m6BrakeMaxDynamicRear; set => m6BrakeMaxDynamicRear = value; }

        private float m6MaxDiffBtwnPropulsionAndSpeed;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6MaxDiffBtwnPropulsionAndSpeed { get => m6MaxDiffBtwnPropulsionAndSpeed; set => m6MaxDiffBtwnPropulsionAndSpeed = value; }

        private CFuncKeysReal? accelCurveRearGear;
        [AppliedWithChunk<Chunk090ED05D>]
        public CFuncKeysReal? AccelCurveRearGear { get => accelCurveRearGear; set => accelCurveRearGear = value; }

        private CFuncKeysReal? m6BurnoutLateralSpeed;
        [AppliedWithChunk<Chunk090ED05D>]
        public CFuncKeysReal? M6BurnoutLateralSpeed { get => m6BurnoutLateralSpeed; set => m6BurnoutLateralSpeed = value; }

        private float m6BurnoutLateralSpeedCoeff;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6BurnoutLateralSpeedCoeff { get => m6BurnoutLateralSpeedCoeff; set => m6BurnoutLateralSpeedCoeff = value; }

        private float m6MinSpeed4Burnout;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6MinSpeed4Burnout { get => m6MinSpeed4Burnout; set => m6MinSpeed4Burnout = value; }

        private float m6BurnoutSteerCoeff;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6BurnoutSteerCoeff { get => m6BurnoutSteerCoeff; set => m6BurnoutSteerCoeff = value; }

        private float m6BurnoutCenterForceCoeff;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6BurnoutCenterForceCoeff { get => m6BurnoutCenterForceCoeff; set => m6BurnoutCenterForceCoeff = value; }

        private float m6BurnoutRadiusMax;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6BurnoutRadiusMax { get => m6BurnoutRadiusMax; set => m6BurnoutRadiusMax = value; }

        private float m6BurnoutLateralSpeedMax;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6BurnoutLateralSpeedMax { get => m6BurnoutLateralSpeedMax; set => m6BurnoutLateralSpeedMax = value; }

        private float m6BurnoutSteerCoeff2;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6BurnoutSteerCoeff2 { get => m6BurnoutSteerCoeff2; set => m6BurnoutSteerCoeff2 = value; }

        private float m6BurnoutSteerCoeff3;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6BurnoutSteerCoeff3 { get => m6BurnoutSteerCoeff3; set => m6BurnoutSteerCoeff3 = value; }

        private float m6BrakeModulationWhenSlipping;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6BrakeModulationWhenSlipping { get => m6BrakeModulationWhenSlipping; set => m6BrakeModulationWhenSlipping = value; }

        private int m6BurnoutDuration;
        [AppliedWithChunk<Chunk090ED05D>]
        public int M6BurnoutDuration { get => m6BurnoutDuration; set => m6BurnoutDuration = value; }

        private float m6BurnoutAccMod;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6BurnoutAccMod { get => m6BurnoutAccMod; set => m6BurnoutAccMod = value; }

        private float m6AfterBurnoutAccMod;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6AfterBurnoutAccMod { get => m6AfterBurnoutAccMod; set => m6AfterBurnoutAccMod = value; }

        private int m6AfterBurnoutDuration;
        [AppliedWithChunk<Chunk090ED05D>]
        public int M6AfterBurnoutDuration { get => m6AfterBurnoutDuration; set => m6AfterBurnoutDuration = value; }

        private float m6FrictionModulationWhenSlipNBrake;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6FrictionModulationWhenSlipNBrake { get => m6FrictionModulationWhenSlipNBrake; set => m6FrictionModulationWhenSlipNBrake = value; }

        private float m6BrakeSmokeIntensity;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6BrakeSmokeIntensity { get => m6BrakeSmokeIntensity; set => m6BrakeSmokeIntensity = value; }

        private float m6BurnoutSmokeVelocity;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6BurnoutSmokeVelocity { get => m6BurnoutSmokeVelocity; set => m6BurnoutSmokeVelocity = value; }

        private float m6BurnoutSmokeIntensity;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6BurnoutSmokeIntensity { get => m6BurnoutSmokeIntensity; set => m6BurnoutSmokeIntensity = value; }

        private CFuncKeysReal? m6BurnoutRolloverFromSpeed;
        [AppliedWithChunk<Chunk090ED05D>]
        public CFuncKeysReal? M6BurnoutRolloverFromSpeed { get => m6BurnoutRolloverFromSpeed; set => m6BurnoutRolloverFromSpeed = value; }

        private CFuncKeysReal? m6DonutRolloverFromSpeed;
        [AppliedWithChunk<Chunk090ED05D>]
        public CFuncKeysReal? M6DonutRolloverFromSpeed { get => m6DonutRolloverFromSpeed; set => m6DonutRolloverFromSpeed = value; }

        private float m6MaxDiffBtwGroundNormal;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6MaxDiffBtwGroundNormal { get => m6MaxDiffBtwGroundNormal; set => m6MaxDiffBtwGroundNormal = value; }

        private float m6BurnoutWheelAngularRotation;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6BurnoutWheelAngularRotation { get => m6BurnoutWheelAngularRotation; set => m6BurnoutWheelAngularRotation = value; }

        private float m6MaxPosAngle4Burnout;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6MaxPosAngle4Burnout { get => m6MaxPosAngle4Burnout; set => m6MaxPosAngle4Burnout = value; }

        private float m6MaxNegAngle4Burnout;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6MaxNegAngle4Burnout { get => m6MaxNegAngle4Burnout; set => m6MaxNegAngle4Burnout = value; }

        private float m6AfterBurnoutImpulse;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6AfterBurnoutImpulse { get => m6AfterBurnoutImpulse; set => m6AfterBurnoutImpulse = value; }

        private float m6MaxRpm;
        [AppliedWithChunk<Chunk090ED05D>]
        public float M6MaxRpm { get => m6MaxRpm; set => m6MaxRpm = value; }

        private float[]? m6GearRatio;
        [AppliedWithChunk<Chunk090ED05D>]
        public float[]? M6GearRatio { get => m6GearRatio; set => m6GearRatio = value; }

        private float[]? m6MaxRPM;
        [AppliedWithChunk<Chunk090ED05D>]
        public float[]? M6MaxRPM { get => m6MaxRPM; set => m6MaxRPM = value; }

        private float[]? m6MinRPM;
        [AppliedWithChunk<Chunk090ED05D>]
        public float[]? M6MinRPM { get => m6MinRPM; set => m6MinRPM = value; }

        private int steerDurationBeforeSteerSlowDown;
        [AppliedWithChunk<Chunk090ED05D>]
        public int SteerDurationBeforeSteerSlowDown { get => steerDurationBeforeSteerSlowDown; set => steerDurationBeforeSteerSlowDown = value; }

        private CFuncKeysReal? airControlZCoefFromAngularSpeed;
        [AppliedWithChunk<Chunk090ED05E>]
        public CFuncKeysReal? AirControlZCoefFromAngularSpeed { get => airControlZCoefFromAngularSpeed; set => airControlZCoefFromAngularSpeed = value; }

        private float waterAngularFrictionSq;
        [AppliedWithChunk<Chunk090ED05F>]
        public float WaterAngularFrictionSq { get => waterAngularFrictionSq; set => waterAngularFrictionSq = value; }

        private float turbo2Boost;
        [AppliedWithChunk<Chunk090ED060>]
        public float Turbo2Boost { get => turbo2Boost; set => turbo2Boost = value; }

        private int turbo2Duration;
        [AppliedWithChunk<Chunk090ED060>]
        public int Turbo2Duration { get => turbo2Duration; set => turbo2Duration = value; }

        private CFuncKeysReal? visualSteerAngleFromSpeed;
        [AppliedWithChunk<Chunk090ED061>]
        public CFuncKeysReal? VisualSteerAngleFromSpeed { get => visualSteerAngleFromSpeed; set => visualSteerAngleFromSpeed = value; }

        private float[]? engineGearRatios;
        [AppliedWithChunk<Chunk090ED096>]
        public float[]? EngineGearRatios { get => engineGearRatios; set => engineGearRatios = value; }

        private float[]? engineAutoGearMaxRPMs;
        [AppliedWithChunk<Chunk090ED096>]
        public float[]? EngineAutoGearMaxRPMs { get => engineAutoGearMaxRPMs; set => engineAutoGearMaxRPMs = value; }

        private float[]? engineAutoGearMinRPMs;
        [AppliedWithChunk<Chunk090ED096>]
        public float[]? EngineAutoGearMinRPMs { get => engineAutoGearMinRPMs; set => engineAutoGearMinRPMs = value; }

        [Chunk(0x090ED000)]
        public partial class Chunk090ED000 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED000;

            public float U01;
            public float U02;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref n.steerRadiusMin);
                rw.Single(ref n.steerRadiusCoef);
                rw.Single(ref n.maxSpeed);
                rw.Single(ref n.absorbingValKi);
                rw.Single(ref n.absorbingValKa);
                rw.Single(ref n.absorbingValMin);
                rw.Single(ref n.absorbingValMax);
                rw.Single(ref n.absorbingValRest);
                rw.Single(ref n.relSpeedMultCoef);
                rw.Single(ref U02);
                rw.Single(ref n.debugAbsorbCoef);
            }
        }

        [Chunk(0x090ED001)]
        public partial class Chunk090ED001 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED001;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Id(ref n.name);
            }
        }

        [Chunk(0x090ED002)]
        public partial class Chunk090ED002 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED002;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.mass);
                rw.Single(ref n.cMAftForce);
                rw.Single(ref n.cMDownUp);
            }
        }

        [Chunk(0x090ED004)]
        public partial class Chunk090ED004 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED004;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isFakeEngine);
            }
        }

        [Chunk(0x090ED005)]
        public partial class Chunk090ED005 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED005;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.gravityCoef);
            }
        }

        [Chunk(0x090ED006)]
        public partial class Chunk090ED006 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED006;

            public float U01;
            public float U02;
            public float U03;
            public float U04;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
            }
        }

        [Chunk(0x090ED007)]
        public partial class Chunk090ED007 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED007;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.steerSpeed);
            }
        }

        [Chunk(0x090ED008)]
        public partial class Chunk090ED008 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED008;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.reverseMaxSpeed);
                rw.Single(ref n.turboBoost);
            }
        }

        [Chunk(0x090ED009)]
        public partial class Chunk090ED009 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED009;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.brakeBase);
            }
        }

        [Chunk(0x090ED00A)]
        public partial class Chunk090ED00A : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED00A;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.linearFluidFrictionCoef);
                rw.Single(ref n.angularFluidFrictionCoef1);
            }
        }

        [Chunk(0x090ED00B)]
        public partial class Chunk090ED00B : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED00B;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.inertiaMass);
                rw.Vec3(ref n.inertiaHalfDiag);
            }
        }

        [Chunk(0x090ED00C)]
        public partial class Chunk090ED00C : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED00C;

            public bool U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x090ED00D)]
        public partial class Chunk090ED00D : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED00D;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.tireMaterial);
            }
        }

        [Chunk(0x090ED00E)]
        public partial class Chunk090ED00E : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED00E;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EShockModel>(ref n.shockModel);
            }
        }

        [Chunk(0x090ED010)]
        public partial class Chunk090ED010 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED010;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.EnumInt32<ESteerModel>(ref n.steerModel);
                rw.Single(ref n.steerGroundTorque);
            }
        }

        [Chunk(0x090ED011)]
        public partial class Chunk090ED011 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED011;

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public float U08;
            public float U09;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
            }
        }

        [Chunk(0x090ED012)]
        public partial class Chunk090ED012 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED012;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.soundEngineVolume);
                rw.Single(ref n.soundSkidSandVolume);
                rw.Single(ref n.soundImpactVolume);
                rw.Single(ref n.soundBodyImpact_Hard_Threshold);
            }
        }

        [Chunk(0x090ED013)]
        public partial class Chunk090ED013 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED013;

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public float U08;
            public float U09;
            public float U10;
            public float U11;
            public float U12;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Single(ref U10);
                rw.Single(ref U11);
                rw.Single(ref U12);
            }
        }

        [Chunk(0x090ED014)]
        public partial class Chunk090ED014 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED014;

            public float U01;
            public float U02;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x090ED015)]
        public partial class Chunk090ED015 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED015;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.soundEngineVolume);
                rw.Single(ref n.soundSkidSandVolume);
                rw.Single(ref n.soundSkidConcreteVolume);
                rw.Single(ref n.soundImpactVolume);
                rw.Single(ref n.soundBodyImpact_Hard_Threshold);
            }
        }

        [Chunk(0x090ED016)]
        public partial class Chunk090ED016 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED016;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.displaySteerRadiusMin);
                rw.Single(ref n.displaySteerRadiusCoef);
            }
        }

        [Chunk(0x090ED017)]
        public partial class Chunk090ED017 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED017;

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.decrepitudeImpactVal);
                rw.Single(ref n.decrepitudeCoef);
                rw.Single(ref n.vibrationPeriodSpeedCoef);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
            }
        }

        [Chunk(0x090ED018)]
        public partial class Chunk090ED018 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED018;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.linearFluidFrictionCoef);
                rw.Single(ref n.angularFluidFrictionCoef1);
                rw.Single(ref n.angularFluidFrictionCoef2);
            }
        }

        [Chunk(0x090ED019)]
        public partial class Chunk090ED019 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED019;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.bodyFrictionCoef);
                rw.Single(ref n.bodyFrictionCoef_Metal);
                rw.Single(ref n.bodyRestCoef_Metal);
                rw.Single(ref n.bodyRestCoef);
                rw.Single(ref n.wheelFrictionCoef_Concrete);
                rw.Single(ref n.wheelRestCoef_Concrete);
                rw.Single(ref n.wheelFrictionCoef_Metal);
                rw.Single(ref n.wheelRestCoef_Metal);
            }
        }

        [Chunk(0x090ED01A)]
        public partial class Chunk090ED01A : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED01A;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090ED01B)]
        public partial class Chunk090ED01B : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED01B;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090ED01D)]
        public partial class Chunk090ED01D : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED01D;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.gravityCoefAir);
                rw.Single(ref n.rolloverAxial);
            }
        }

        [Chunk(0x090ED01E)]
        public partial class Chunk090ED01E : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED01E;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.airControlDuration);
            }
        }

        [Chunk(0x090ED01F)]
        public partial class Chunk090ED01F : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED01F;

            public float U01;
            public float U02;
            public float U03;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
            }
        }

        [Chunk(0x090ED020)]
        public partial class Chunk090ED020 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED020;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.steerAngleMax);
                rw.Single(ref n.slipAngleForceMax);
                rw.Single(ref n.slipAngleForceCoef1);
                rw.Single(ref n.slipAngleForceCoef2);
            }
        }

        [Chunk(0x090ED021)]
        public partial class Chunk090ED021 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED021;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090ED022)]
        public partial class Chunk090ED022 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED022;

            public float U01;
            public float U02;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x090ED023)]
        public partial class Chunk090ED023 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED023;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.angularSpeedYImpulseScale);
                rw.Single(ref n.steerLowSpeed);
            }
        }

        [Chunk(0x090ED024)]
        public partial class Chunk090ED024 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED024;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.accelCurve);
            }
        }

        [Chunk(0x090ED026)]
        public partial class Chunk090ED026 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED026;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.lateralSlopeAdherenceMin);
                rw.Single(ref n.lateralSlopeAdherenceMax);
                rw.Single(ref n.axialSlopeAdherenceMin);
                rw.Single(ref n.axialSlopeAdherenceMax);
            }
        }

        [Chunk(0x090ED027)]
        public partial class Chunk090ED027 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED027;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.steerGroundTorqueSlippingCoef);
                rw.Single(ref n.maxSideFrictionBlendCoef);
            }
        }

        [Chunk(0x090ED028)]
        public partial class Chunk090ED028 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED028;

            public float U01;
            public float U02;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.NodeRef<CFuncKeysReal>(ref n.maxSideFriction);
                rw.Single(ref n.maxSideFrictionSliding);
                rw.Single(ref U02);
                rw.Single(ref n.groundSlowDownBase);
                rw.Single(ref n.absorbTension);
            }
        }

        [Chunk(0x090ED029)]
        public partial class Chunk090ED029 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED029;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.sideFriction1);
                rw.NodeRef<CFuncKeysReal>(ref n.rolloverLateral);
            }
        }

        [Chunk(0x090ED02A)]
        public partial class Chunk090ED02A : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED02A;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.lateralContactSlowDown);
            }
        }

        [Chunk(0x090ED02B)]
        public partial class Chunk090ED02B : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED02B;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.steerSlowDown);
                rw.Single(ref n.sideFriction2);
                rw.Single(ref n.rubberBallElasticity);
                rw.Int32(ref n.steerSlowDownFadeInDuration);
            }
        }

        [Chunk(0x090ED02C)]
        public partial class Chunk090ED02C : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED02C;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.rolloverLateralFromAngle);
                rw.Single(ref n.maxAngularSpeedYAirControl);
                rw.Single(ref n.brakeCoef);
                rw.Single(ref n.brakeMax);
                rw.Single(ref n.brakeMaxDynamic);
                rw.Single(ref n.groundSlowDownCoef);
            }
        }

        [Chunk(0x090ED02D)]
        public partial class Chunk090ED02D : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED02D;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.steerSlowDownFadeOutDuration);
            }
        }

        [Chunk(0x090ED02E)]
        public partial class Chunk090ED02E : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED02E;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.steerSlowDownCoef);
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090ED02F)]
        public partial class Chunk090ED02F : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED02F;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.turboDuration);
            }
        }

        [Chunk(0x090ED030)]
        public partial class Chunk090ED030 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED030;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.steerDriveTorque); // encryption trick here
            }
        }

        [Chunk(0x090ED031)]
        public partial class Chunk090ED031 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED031;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.limitToMaxSpeedForce);
                rw.Single(ref n.slopeSpeedGainLimit);
            }
        }

        [Chunk(0x090ED032)]
        public partial class Chunk090ED032 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED032;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.soundEngineVolume);
                rw.Single(ref n.soundSkidSandVolume);
                rw.Single(ref n.soundSkidConcreteVolume);
                rw.Single(ref n.soundImpactVolume);
                rw.Single(ref n.soundWheelImpact_Hard_Threshold);
                rw.Single(ref n.soundWheelImpact_Soft_Threshold);
                rw.Single(ref n.soundBodyImpact_Hard_Threshold);
                rw.Single(ref n.soundBodyImpact_Soft_Threshold);
            }
        }

        [Chunk(0x090ED033)]
        public partial class Chunk090ED033 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED033;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.angularSpeedClamp);
            }
        }

        [Chunk(0x090ED034)]
        public partial class Chunk090ED034 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED034;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.linearSpeed2PositiveDeltaMax);
            }
        }

        [Chunk(0x090ED035)]
        public partial class Chunk090ED035 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED035;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.noSteerSlowDownWhenSlipping);
            }
        }

        [Chunk(0x090ED036)]
        public partial class Chunk090ED036 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED036;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m4LateralFrictionSquareForce);
                rw.Single(ref n.m4LateralFrictionTorque);
                rw.Single(ref n.m4LateralFrictionForce);
                rw.NodeRef<CFuncKeysReal>(ref n.m4SteerRadiusFromSpeed);
            }
        }

        [Chunk(0x090ED037)]
        public partial class Chunk090ED037 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED037;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.m4MaxFrictionTorqueFromSpeed);
            }
        }

        [Chunk(0x090ED038)]
        public partial class Chunk090ED038 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED038;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m4MaxFrictionTorqueWhenSlippingCoef);
                rw.NodeRef<CFuncKeysReal>(ref n.m4MaxFrictionForceFromSpeed);
                rw.Single(ref n.m4MaxFrictionForceWhenSlipping);
                rw.Single(ref n.m4SteerRadiusWhenSlippingCoef);
            }
        }

        [Chunk(0x090ED039)]
        public partial class Chunk090ED039 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED039;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m4LateralFrictionSquareTorque);
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090ED03A)]
        public partial class Chunk090ED03A : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED03A;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m4SlipAngleSpeed);
                rw.Single(ref n.m4SteerRadiusCoefFromSlipAngle);
            }
        }

        [Chunk(0x090ED03B)]
        public partial class Chunk090ED03B : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED03B;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m4LeaveSlippingSpeed);
            }
        }

        [Chunk(0x090ED03C)]
        public partial class Chunk090ED03C : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED03C;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m4SteerAngleWhenSlippingMax);
            }
        }

        [Chunk(0x090ED03D)]
        public partial class Chunk090ED03D : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED03D;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.m5SlippingAccelCurve);
            }
        }

        [Chunk(0x090ED03E)]
        public partial class Chunk090ED03E : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED03E;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.m5LateralConstantSlowDownDuration);
            }
        }

        [Chunk(0x090ED03F)]
        public partial class Chunk090ED03F : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED03F;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.m5SteerCoefFromSpeed);
            }
        }

        [Chunk(0x090ED040)]
        public partial class Chunk090ED040 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED040;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.m5SmoothInputSteerDurationFromSpeed);
            }
        }

        [Chunk(0x090ED041)]
        public partial class Chunk090ED041 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED041;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m5MaxAxialRolloverTorque);
                rw.Int32(ref n.m5KeepSlidingAccelDuration);
            }
        }

        [Chunk(0x090ED042)]
        public partial class Chunk090ED042 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED042;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.m5KeepSteerSlowDownDurarion);
            }
        }

        [Chunk(0x090ED043)]
        public partial class Chunk090ED043 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED043;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.m5KeepNoSteerSlowDownWhenSlippingDuration);
            }
        }

        [Chunk(0x090ED044)]
        public partial class Chunk090ED044 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED044;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m5AccelSlipCoefMax);
            }
        }

        [Chunk(0x090ED045)]
        public partial class Chunk090ED045 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED045;

            public float U01;
            public float U02;
            public float U03;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.waterGravity);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref n.waterReboundMinHSpeed);
                rw.Single(ref U03);
            }
        }

        [Chunk(0x090ED046)]
        public partial class Chunk090ED046 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED046;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.waterGravity);
                rw.Single(ref n.waterReboundMinHSpeed);
                rw.Single(ref n.waterBumpMinSpeed);
                rw.NodeRef<CFuncKeysReal>(ref n.waterBumpSlowDownFromSpeedRatio);
                rw.NodeRef<CFuncKeysReal>(ref n.waterFrictionFromSpeed);
                rw.NodeRef<CFuncKeysReal>(ref n.waterReboundFromSpeedRatio);
            }
        }

        [Chunk(0x090ED047)]
        public partial class Chunk090ED047 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED047;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.waterAngularFriction);
            }
        }

        [Chunk(0x090ED048)]
        public partial class Chunk090ED048 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED048;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.waterSplashFromSpeed);
            }
        }

        [Chunk(0x090ED049)]
        public partial class Chunk090ED049 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED049;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.modulationFromWheelCompression);
            }
        }

        [Chunk(0x090ED04A)]
        public partial class Chunk090ED04A : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED04A;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref n.m6InertialMass);
            }
        }

        [Chunk(0x090ED04D)]
        public partial class Chunk090ED04D : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED04D;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m6ForceEpsilon);
            }
        }

        [Chunk(0x090ED04E)]
        public partial class Chunk090ED04E : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED04E;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m6InertialTorqueModualtionX);
                rw.Single(ref n.m6InertialTorqueModulationZ);
            }
        }

        [Chunk(0x090ED04F)]
        public partial class Chunk090ED04F : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED04F;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m6MaxSpeed4Burnout);
                rw.NodeRef<CFuncKeysReal>(ref n.m6BurnoutRadius);
            }
        }

        [Chunk(0x090ED051)]
        public partial class Chunk090ED051 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED051;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m6BurnoutFricMod);
            }
        }

        [Chunk(0x090ED052)]
        public partial class Chunk090ED052 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED052;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.m6RolloverLateralFromSpeedRatio);
            }
        }

        [Chunk(0x090ED053)]
        public partial class Chunk090ED053 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED053;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m6BurnoutCenterForceCoeff2);
            }
        }

        [Chunk(0x090ED056)]
        public partial class Chunk090ED056 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED056;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m6BurnoutRpmAcc);
                rw.Single(ref n.m6AirRpmAcc);
                rw.Single(ref n.m6AirRpmDeadening);
            }
        }

        [Chunk(0x090ED057)]
        public partial class Chunk090ED057 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED057;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Array<float>(ref n.m6RpmWantedOnGearUp!);
            }
        }

        [Chunk(0x090ED058)]
        public partial class Chunk090ED058 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED058;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m6RpmLossCoefOnGearUp);
            }
        }

        [Chunk(0x090ED059)]
        public partial class Chunk090ED059 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED059;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m6RpmGainCoefOnGearDown);
                rw.Single(ref n.m6SpeedLimitPositiveForTakeOffFront);
                rw.Single(ref n.m6RpmGainOnTakeOff);
                rw.Single(ref n.m6RpmLossOnTakeOffFinished);
            }
        }

        [Chunk(0x090ED05A)]
        public partial class Chunk090ED05A : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED05A;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m6SpeedLimitPositiveForTakeOffRear);
                rw.Single(ref n.m6SpeedLimitNegForTakeOffFront);
                rw.Single(ref n.m6SpeedLimitNegTakeOffRear);
            }
        }

        [Chunk(0x090ED05B)]
        public partial class Chunk090ED05B : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED05B;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.brakeHeatSpeedFromFBrake);
                rw.Single(ref n.brakeCoolingSpeed);
            }
        }

        [Chunk(0x090ED05C)]
        public partial class Chunk090ED05C : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED05C;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m6BrakeMaxRear);
                rw.Single(ref n.m6BrakeMaxDynamicRear);
            }
        }

        [Chunk(0x090ED05D)]
        public partial class Chunk090ED05D : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED05D;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.m6InertialMass);
                rw.Single(ref n.m6MaxDiffBtwnPropulsionAndSpeed);
                rw.NodeRef<CFuncKeysReal>(ref n.accelCurveRearGear);
                rw.NodeRef<CFuncKeysReal>(ref n.m6BurnoutLateralSpeed);
                rw.Single(ref n.m6BurnoutLateralSpeedCoeff);
                rw.Single(ref n.m6MinSpeed4Burnout);
                rw.Single(ref n.m6BurnoutSteerCoeff);
                rw.Single(ref n.m6BurnoutCenterForceCoeff);
                rw.Single(ref n.m6BurnoutRadiusMax);
                rw.Single(ref n.m6BurnoutLateralSpeedMax);
                rw.Single(ref n.m6BurnoutSteerCoeff2);
                rw.Single(ref n.m6BurnoutSteerCoeff3);
                rw.Single(ref n.m6BrakeModulationWhenSlipping);
                rw.Int32(ref n.m6BurnoutDuration);
                rw.Single(ref n.m6BurnoutAccMod);
                rw.Single(ref n.m6AfterBurnoutAccMod);
                rw.Int32(ref n.m6AfterBurnoutDuration);
                rw.Single(ref n.m6FrictionModulationWhenSlipNBrake);
                rw.Single(ref n.m6BrakeSmokeIntensity);
                rw.Single(ref n.m6BurnoutSmokeVelocity);
                rw.Single(ref n.m6BurnoutSmokeIntensity);
                rw.NodeRef<CFuncKeysReal>(ref n.m6BurnoutRolloverFromSpeed);
                rw.NodeRef<CFuncKeysReal>(ref n.m6DonutRolloverFromSpeed);
                rw.Single(ref n.m6MaxDiffBtwGroundNormal);
                rw.Single(ref n.m6BurnoutWheelAngularRotation);
                rw.Single(ref n.m6MaxPosAngle4Burnout);
                rw.Single(ref n.m6MaxNegAngle4Burnout);
                rw.Single(ref n.m6AfterBurnoutImpulse);
                rw.Single(ref n.m6MaxRpm);
                rw.Array<float>(ref n.m6GearRatio!);
                rw.Array<float>(ref n.m6MaxRPM!);
                rw.Array<float>(ref n.m6MinRPM!);
                rw.Int32(ref n.steerDurationBeforeSteerSlowDown);
            }
        }

        [Chunk(0x090ED05E)]
        public partial class Chunk090ED05E : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED05E;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.airControlZCoefFromAngularSpeed);
            }
        }

        [Chunk(0x090ED05F)]
        public partial class Chunk090ED05F : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED05F;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.waterAngularFrictionSq);
            }
        }

        [Chunk(0x090ED060)]
        public partial class Chunk090ED060 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED060;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref n.reverseMaxSpeed);
                rw.Single(ref n.turboBoost);
                rw.Single(ref n.turbo2Boost);
                rw.Int32(ref n.turboDuration);
                rw.Int32(ref n.turbo2Duration);
            }
        }

        [Chunk(0x090ED061)]
        public partial class Chunk090ED061 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED061;


            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref n.visualSteerAngleFromSpeed);
            }
        }

        [Chunk(0x090ED062)]
        public partial class Chunk090ED062 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED062;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090ED063)]
        public partial class Chunk090ED063 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED063;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090ED064)]
        public partial class Chunk090ED064 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED064;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090ED065)]
        public partial class Chunk090ED065 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED065;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090ED066)]
        public partial class Chunk090ED066 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED066;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090ED06A)]
        public partial class Chunk090ED06A : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED06A;

            public float U01;
            public float U02;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x090ED06E)]
        public partial class Chunk090ED06E : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED06E;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090ED072)]
        public partial class Chunk090ED072 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED072;

            public float U01;
            public float U02;
            public float U03;
            public int U04;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Int32(ref U04);
            }
        }

        [Chunk(0x090ED077)]
        public partial class Chunk090ED077 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED077;

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public CFuncKeysReal? U05;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.NodeRef<CFuncKeysReal>(ref U05);
            }
        }

        [Chunk(0x090ED078)]
        public partial class Chunk090ED078 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED078;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090ED079)]
        public partial class Chunk090ED079 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED079;

            public bool U01;
            public CFuncKeysReal? U02;
            public CFuncKeysReal? U03;
            public float U04;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.NodeRef<CFuncKeysReal>(ref U02);
                rw.NodeRef<CFuncKeysReal>(ref U03);
                rw.Single(ref U04);
            }
        }

        [Chunk(0x090ED07D)]
        public partial class Chunk090ED07D : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED07D;

            public int U01;
            public float U02;
            public float U03;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
            }
        }

        [Chunk(0x090ED082)]
        public partial class Chunk090ED082 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED082;

            public bool U01;
            public CFuncKeysReal? U02;
            public CFuncKeysReal? U03;
            public CFuncKeysReal? U04;
            public CFuncKeysReal? U05;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.NodeRef<CFuncKeysReal>(ref U02);
                rw.NodeRef<CFuncKeysReal>(ref U03);
                rw.NodeRef<CFuncKeysReal>(ref U04);
                rw.NodeRef<CFuncKeysReal>(ref U05);
            }
        }

        [Chunk(0x090ED084)]
        public partial class Chunk090ED084 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED084;

            public float U01;
            public float U02;
            public float U03;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
            }
        }

        [Chunk(0x090ED085)]
        public partial class Chunk090ED085 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED085;

            public bool U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
            }
        }

        [Chunk(0x090ED086)]
        public partial class Chunk090ED086 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED086;

            public float U01;
            public float U02;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x090ED088)]
        public partial class Chunk090ED088 : Chunk<CPlugVehicleCarPhyTuning>
        {
            public override uint Id => 0x090ED088;

            public float U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090ED089)]
        public partial class Chunk090ED089 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED089;

            public int Version { get; set; }

            public Keys? U01;
            public CFuncKeysReal? U02;
            public float? U03;
            public float? U04;
            public float? U05;
            public float? U06;
            public float? U07;
            public float? U08;
            public float? U09;
            public float? U10;
            public float? U11;
            public float? U12;
            public float? U13;
            public float? U14;
            public float? U15;
            public float? U16;
            public float? U17;
            public float? U18;
            public bool? U19;
            public Keys? U20;
            public Keys? U21;
            public Keys? U22;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ReadableWritable<Keys>(ref U01, version: Version - 10);
                if (Version <= 2)
                {
                    rw.NodeRef<CFuncKeysReal>(ref U02);
                }
                if (Version >= 2)
                {
                    rw.Single(ref U03);
                    rw.Single(ref U04);
                    rw.Single(ref U05);
                    rw.Single(ref U06);
                    if (Version >= 4)
                    {
                        rw.Single(ref U07);
                        rw.Single(ref U08);
                        rw.Single(ref U09);
                        rw.Single(ref U10);
                        rw.Single(ref U11);
                        rw.Single(ref U12);
                        rw.Single(ref U13);
                        rw.Single(ref U14);
                        rw.Single(ref U15);
                        rw.Single(ref U16);
                        rw.Single(ref U17);
                        if (Version >= 6)
                        {
                            rw.Single(ref U18);
                            if (Version >= 7)
                            {
                                rw.Boolean(ref U19);
                                if (Version >= 8)
                                {
                                    rw.ReadableWritable<Keys>(ref U20, version: Version - 10);
                                    rw.ReadableWritable<Keys>(ref U21, version: Version - 10);
                                    if (Version >= 9)
                                    {
                                        rw.ReadableWritable<Keys>(ref U22, version: Version - 10);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090ED08A)]
        public partial class Chunk090ED08A : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED08A;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public Keys? U05;
            public Keys? U06;
            public Keys? U07;
            public Keys? U08;
            public float? U09;
            public float? U10;
            public Keys? U11;
            public Keys? U12;
            public int? U13;
            public float? U14;
            public Keys? U15;
            public bool? U16;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.ReadableWritable<Keys>(ref U05, version: Version - 8);
                rw.ReadableWritable<Keys>(ref U06, version: Version - 8);
                rw.ReadableWritable<Keys>(ref U07, version: Version - 8);
                rw.ReadableWritable<Keys>(ref U08, version: Version - 8);
                if (Version >= 1)
                {
                    if (Version <= 3)
                    {
                        rw.Single(ref U09);
                        rw.Single(ref U10);
                    }
                    if (Version >= 4)
                    {
                        rw.ReadableWritable<Keys>(ref U11, version: Version - 8);
                        rw.ReadableWritable<Keys>(ref U12, version: Version - 8);
                    }
                    if (Version >= 3)
                    {
                        rw.Int32(ref U13);
                        if (Version == 5)
                        {
                            rw.Single(ref U14);
                        }
                        if (Version >= 6)
                        {
                            rw.ReadableWritable<Keys>(ref U15, version: Version - 8);
                            if (Version >= 7)
                            {
                                rw.Boolean(ref U16);
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090ED08B)]
        public partial class Chunk090ED08B : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED08B;

            public int Version { get; set; }

            public float? U01;
            public float? U02;
            public CFuncKeysReal? U03;
            public float U04;
            public CFuncKeysReal? U05;
            public float U06;
            public float U07;
            public CFuncKeysReal? U08;
            public bool U09;
            public float U10;
            public float U11;
            public Keys? U12;
            public int U13;
            public int U14;
            public Keys? U15;
            public float U16;
            public Keys? U17;
            public float U18;
            public Keys? U19;
            public float U20;
            public Keys? U21;
            public Keys? U22;
            public Keys? U23;
            public float U24;
            public float U25;
            public float U26;
            public float U27;
            public float U28;
            public Keys? U29;
            public float U30;
            public Keys? U31;
            public Keys? U32;
            public Keys? U33;
            public int U34;
            public int U35;
            public Keys? U36;
            public float U37;
            public float U38;
            public float U39;
            public int U40;
            public int U41;
            public int U42;
            public bool U43;
            public float U44;
            public float U45;
            public Keys? U46;
            public int U47;
            public bool U48;
            public float U49;
            public float U50;
            public float U51;
            public float U52;
            public float U53;
            public CFuncKeysReal? U54;
            public CFuncKeysReal? U55;
            public int U56;
            public float U57;
            public float U58;
            public CFuncKeysReal? U59;
            public CFuncKeysReal? U60;
            public float U61;
            public CFuncKeysReal? U62;
            public bool U63;
            public bool U64;
            public Keys? U65;
            public CFuncKeysReal? U66;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 2)
                {
                    rw.Single(ref U01);
                }
                if (Version <= 10)
                {
                    rw.Single(ref U02);
                    rw.NodeRef<CFuncKeysReal>(ref U03);
                }
                if (Version <= 9)
                {
                    rw.Single(ref U04);
                }
                if (Version <= 8)
                {
                    rw.NodeRef<CFuncKeysReal>(ref U05);
                }
                rw.Single(ref U06);
                if (Version <= 9)
                {
                    rw.Single(ref U07);
                }
                if (Version <= 10)
                {
                    rw.NodeRef<CFuncKeysReal>(ref U08);
                }
                if (Version >= 1)
                {
                    rw.Boolean(ref U09);
                }
                if (Version >= 3)
                {
                    if (Version <= 9)
                    {
                        rw.Single(ref U10);
                        rw.Single(ref U11);
                    }
                }
                if (Version >= 4)
                {
                    rw.ReadableWritable<Keys>(ref U12, version: Version - 37);
                    if (Version >= 5)
                    {
                        if (Version <= 9)
                        {
                            rw.Int32(ref U13);
                            rw.Int32(ref U14);
                        }
                        if (Version >= 9)
                        {
                            rw.ReadableWritable<Keys>(ref U15, version: Version - 37);
                            if (Version >= 13)
                            {
                                if (Version <= 22)
                                {
                                    rw.Single(ref U16);
                                }
                                if (Version >= 22)
                                {
                                    rw.ReadableWritable<Keys>(ref U17, version: Version - 37);
                                }
                                rw.Single(ref U18);
                            }
                        }
                        if (Version >= 6)
                        {
                            rw.ReadableWritable<Keys>(ref U19, version: Version - 37);
                            if (Version >= 7)
                            {
                                rw.Single(ref U20);
                                if (Version >= 10)
                                {
                                    rw.ReadableWritable<Keys>(ref U21, version: Version - 37);
                                    rw.ReadableWritable<Keys>(ref U22, version: Version - 37);
                                    rw.ReadableWritable<Keys>(ref U23, version: Version - 37);
                                    if (Version >= 11)
                                    {
                                        rw.Single(ref U24);
                                        rw.Single(ref U25);
                                        rw.Single(ref U26);
                                        rw.Single(ref U27);
                                        rw.Single(ref U28);
                                        rw.ReadableWritable<Keys>(ref U29, version: Version - 37);
                                        if (Version >= 12)
                                        {
                                            rw.Single(ref U30);
                                            if (Version >= 14)
                                            {
                                                rw.ReadableWritable<Keys>(ref U31, version: Version - 37);
                                                if (Version >= 15)
                                                {
                                                    rw.ReadableWritable<Keys>(ref U32, version: Version - 37);
                                                    if (Version >= 16)
                                                    {
                                                        rw.ReadableWritable<Keys>(ref U33, version: Version - 37);
                                                        if (Version >= 17)
                                                        {
                                                            rw.Int32(ref U34);
                                                            if (Version >= 18)
                                                            {
                                                                rw.Int32(ref U35);
                                                                if (Version >= 19)
                                                                {
                                                                    rw.ReadableWritable<Keys>(ref U36, version: Version - 37);
                                                                    if (Version >= 20)
                                                                    {
                                                                        rw.Single(ref U37);
                                                                        rw.Single(ref U38);
                                                                        rw.Single(ref U39);
                                                                        if (Version >= 21)
                                                                        {
                                                                            rw.Int32(ref U40);
                                                                            rw.Int32(ref U41);
                                                                            rw.Int32(ref U42);
                                                                            if (Version >= 23)
                                                                            {
                                                                                rw.Boolean(ref U43);
                                                                                rw.Single(ref U44);
                                                                                rw.Single(ref U45);
                                                                                rw.ReadableWritable<Keys>(ref U46, version: Version - 37);
                                                                                if (Version >= 24)
                                                                                {
                                                                                    rw.Int32(ref U47);
                                                                                    if (Version >= 25)
                                                                                    {
                                                                                        rw.Boolean(ref U48);
                                                                                        rw.Single(ref U49);
                                                                                        if (Version >= 26)
                                                                                        {
                                                                                            rw.Single(ref U50);
                                                                                            if (Version >= 27)
                                                                                            {
                                                                                                if (Version <= 33)
                                                                                                {
                                                                                                    rw.Single(ref U51);
                                                                                                    rw.Single(ref U52);
                                                                                                    rw.Single(ref U53);
                                                                                                    rw.NodeRef<CFuncKeysReal>(ref U54);
                                                                                                }
                                                                                                if (Version >= 28)
                                                                                                {
                                                                                                    if (Version <= 33)
                                                                                                    {
                                                                                                        rw.NodeRef<CFuncKeysReal>(ref U55);
                                                                                                    }
                                                                                                    if (Version >= 29)
                                                                                                    {
                                                                                                        rw.Int32(ref U56);
                                                                                                        rw.Single(ref U57);
                                                                                                        rw.Single(ref U58);
                                                                                                        if (Version <= 33)
                                                                                                        {
                                                                                                            if (Version >= 30)
                                                                                                            {
                                                                                                                rw.NodeRef<CFuncKeysReal>(ref U59);
                                                                                                            }
                                                                                                            if (Version >= 31)
                                                                                                            {
                                                                                                                rw.NodeRef<CFuncKeysReal>(ref U60);
                                                                                                            }
                                                                                                            if (Version >= 32)
                                                                                                            {
                                                                                                                rw.Single(ref U61);
                                                                                                                rw.NodeRef<CFuncKeysReal>(ref U62);
                                                                                                            }
                                                                                                        }
                                                                                                        if (Version >= 35)
                                                                                                        {
                                                                                                            rw.Boolean(ref U63);
                                                                                                            if (Version >= 36)
                                                                                                            {
                                                                                                                rw.Boolean(ref U64);
                                                                                                                rw.ReadableWritable<Keys>(ref U65, version: Version - 37);
                                                                                                                rw.NodeRef<CFuncKeysReal>(ref U66);
                                                                                                            }
                                                                                                        }
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090ED08C)]
        public partial class Chunk090ED08C : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED08C;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float? U05;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 2)
                {
                    throw new ("");
                }
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                if (Version >= 1)
                {
                    rw.Single(ref U05);
                }
            }
        }

        [Chunk(0x090ED08D)]
        public partial class Chunk090ED08D : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED08D;

            public int Version { get; set; }

            public float U01;
            public bool U02;
            public bool? U03;
            public float? U04;
            public float? U05;
            public float? U06;
            public float? U07;
            public float U08;
            public bool? U09;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 7)
                {
                    throw new ("");
                }
                rw.Single(ref U01);
                rw.Boolean(ref U02);
                if (Version >= 2)
                {
                    rw.Boolean(ref U03);
                }
                if (Version >= 1)
                {
                    rw.Single(ref U04);
                    rw.Single(ref U05);
                }
                if (Version == 3)
                {
                    rw.Single(ref U06);
                    rw.Single(ref U07);
                }
                if (Version >= 4)
                {
                    rw.Single(ref U08);
                }
                if (Version >= 5)
                {
                    rw.Boolean(ref U09);
                    if (Version == 5)
                    {
                    }
                }
            }
        }

        [Chunk(0x090ED08E)]
        public partial class Chunk090ED08E : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED08E;

            public int Version { get; set; }

            public External<CPlugCamControlModel>[]? U01;
            public Components.GbxRefTableFile? U01File;
            public External<CPlugCamControlModel>[]? U02;
            public Components.GbxRefTableFile? U02File;
            public CPlugCamControlModel? U03;
            public Components.GbxRefTableFile? U03File;
            public CPlugCamControlModel? U04;
            public Components.GbxRefTableFile? U04File;
            public External<CPlugCamControlModel>[]? U05;
            public Components.GbxRefTableFile? U05File;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 5)
                {
                    throw new ("");
                }
                rw.ArrayNodeRef_deprec<CPlugCamControlModel>(ref U01!);
                if (Version >= 1)
                {
                    rw.ArrayNodeRef_deprec<CPlugCamControlModel>(ref U02!);
                    if (Version >= 2)
                    {
                        rw.NodeRef<CPlugCamControlModel>(ref U03, ref U03File);
                        if (Version >= 3)
                        {
                            rw.NodeRef<CPlugCamControlModel>(ref U04, ref U04File);
                            if (Version >= 4)
                            {
                                rw.ArrayNodeRef<CPlugCamControlModel>(ref U05!);
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090ED094)]
        public partial class Chunk090ED094 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED094;

            public int Version { get; set; }

            public float U01;
            public Keys? U02;
            public int U03;
            public float U04;
            public Keys? U05;
            public int U06;
            public int? U07;
            public int? U08;
            public float? U09;
            public Keys? U10;
            public int? U11;
            public int? U12;
            public int? U13;
            public int U14;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 6)
                {
                    throw new ("");
                }
                rw.Single(ref U01);
                rw.ReadableWritable<Keys>(ref U02, version: Version - 3);
                rw.Int32(ref U03);
                rw.Single(ref U04);
                rw.ReadableWritable<Keys>(ref U05, version: Version - 3);
                rw.Int32(ref U06);
                if (Version >= 1)
                {
                    rw.Int32(ref U07);
                    rw.Int32(ref U08);
                    if (Version >= 2)
                    {
                        rw.Single(ref U09);
                        rw.ReadableWritable<Keys>(ref U10, version: Version - 3);
                        rw.Int32(ref U11);
                        rw.Int32(ref U12);
                        if (Version == 3)
                        {
                            rw.Int32(ref U13);
                        }
                        if (Version >= 4)
                        {
                            rw.Int32(ref U14);
                        }
                    }
                }
            }
        }

        [Chunk(0x090ED095)]
        public partial class Chunk090ED095 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED095;

            public int Version { get; set; }

            public int U01;
            public float U02;
            public Keys? U03;
            public bool U04;
            public float U05;
            public float U06;
            public float U07;
            public int? U08;
            public int? U09;
            public Keys? U10;
            public Keys? U11;
            public Keys? U12;
            public int? U13;
            public int? U14;
            public int? U15;
            public Keys? U16;
            public int? U17;
            public Keys? U18;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 8)
                {
                    throw new ("");
                }
                rw.Int32(ref U01);
                rw.Single(ref U02);
                rw.ReadableWritable<Keys>(ref U03, version: Version - 1);
                rw.Boolean(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                if (Version >= 1)
                {
                    rw.Int32(ref U08);
                    if (Version >= 2)
                    {
                        rw.Int32(ref U09);
                        rw.ReadableWritable<Keys>(ref U10, version: Version - 1);
                        rw.ReadableWritable<Keys>(ref U11, version: Version - 1);
                        if (Version >= 3)
                        {
                            rw.ReadableWritable<Keys>(ref U12, version: Version - 1);
                            if (Version >= 4)
                            {
                                rw.Int32(ref U13);
                                if (Version >= 5)
                                {
                                    rw.Int32(ref U14);
                                    rw.Int32(ref U15);
                                    rw.ReadableWritable<Keys>(ref U16, version: Version - 1);
                                    rw.Int32(ref U17);
                                    if (Version >= 6)
                                    {
                                        rw.ReadableWritable<Keys>(ref U18, version: Version - 1);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090ED096)]
        public partial class Chunk090ED096 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED096;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public float U08;
            public float U09;
            public float? U10;
            public float U11;
            public float U12;
            public float U13;
            public float U14;
            public float U15;
            public float U16;
            public float U17;
            public bool U18;
            public float U19;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 6)
                {
                    throw new ("");
                }
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                if (Version >= 2)
                {
                    rw.Single(ref U10);
                }
                rw.Single(ref U11);
                rw.Single(ref U12);
                rw.Single(ref U13);
                rw.Single(ref U14);
                rw.Single(ref U15);
                rw.Single(ref U16);
                rw.Array<float>(ref n.engineGearRatios!);
                rw.Array<float>(ref n.engineAutoGearMaxRPMs!);
                rw.Array<float>(ref n.engineAutoGearMinRPMs!);
                if (Version >= 3)
                {
                    rw.Single(ref U17);
                    if (Version >= 4)
                    {
                        rw.Boolean(ref U18);
                        if (Version >= 5)
                        {
                            rw.Single(ref U19);
                        }
                    }
                }
            }
        }

        [Chunk(0x090ED097)]
        public partial class Chunk090ED097 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED097;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public bool U07;
            public CMwNod? U08;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Boolean(ref U07);
                if (Version >= 2)
                {
                    rw.NodeRef<CMwNod>(ref U08);
                }
            }
        }

        [Chunk(0x090ED098)]
        public partial class Chunk090ED098 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED098;

            public int Version { get; set; }

            public float U01;
            public int U02;
            public float U03;
            public float U04;
            public int U05;
            public float U06;
            public float U07;
            public float U08;
            public bool U09;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Int32(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Int32(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                if (Version >= 2)
                {
                    rw.Boolean(ref U09);
                }
            }
        }

        [Chunk(0x090ED099)]
        public partial class Chunk090ED099 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED099;

            public int Version { get; set; }

            public CMwNod? U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CMwNod>(ref U01);
            }
        }

        [Chunk(0x090ED09A)]
        public partial class Chunk090ED09A : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED09A;

            public int Version { get; set; }

            public CPlugVehicleGearBox? U01;
            public Components.GbxRefTableFile? U01File;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugVehicleGearBox>(ref U01, ref U01File);
            }
        }

        [Chunk(0x090ED09B)]
        public partial class Chunk090ED09B : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED09B;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public int U07;
            public int U08;
            public int U09;
            public float? U10;
            public float? U11;
            public float? U12;
            public float? U13;
            public float? U14;
            public float? U15;
            public float? U16;
            public float? U17;
            public float? U18;
            public float? U19;
            public float? U20;
            public float? U21;
            public float? U22;
            public float? U23;
            public float? U24;
            public float? U25;
            public float? U26;
            public float? U27;
            public float? U28;
            public float? U29;
            public float? U30;
            public Keys? U31;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Int32(ref U07);
                rw.Int32(ref U08);
                rw.Int32(ref U09);
                if (Version >= 1)
                {
                    rw.Single(ref U10);
                    rw.Single(ref U11);
                    rw.Single(ref U12);
                    rw.Single(ref U13);
                    rw.Single(ref U14);
                    rw.Single(ref U15);
                    rw.Single(ref U16);
                    rw.Single(ref U17);
                    rw.Single(ref U18);
                    rw.Single(ref U19);
                    rw.Single(ref U20);
                    rw.Single(ref U21);
                    rw.Single(ref U22);
                    if (Version >= 2)
                    {
                        rw.Single(ref U23);
                        if (Version >= 3)
                        {
                            rw.Single(ref U24);
                            rw.Single(ref U25);
                            rw.Single(ref U26);
                            rw.Single(ref U27);
                            rw.Single(ref U28);
                            rw.Single(ref U29);
                            rw.Single(ref U30);
                            if (Version >= 4)
                            {
                                rw.ReadableWritable<Keys>(ref U31);
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090ED09C)]
        public partial class Chunk090ED09C : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED09C;

            public int Version { get; set; }

            public float? U01;
            public Keys? U02;
            public Keys? U03;
            public Keys? U04;
            public float? U05;
            public float? U06;
            public CFuncKeysReal? U07;
            public CFuncKeysReal? U08;
            public CFuncKeysReal? U09;
            public Keys? U10;
            public Keys? U11;
            public Keys? U12;
            public Keys? U13;
            public float? U14;
            public float? U15;
            public CFuncKeysReal? U16;
            public float? U17;
            public Keys? U18;
            public float? U19;
            public float? U20;
            public float? U21;
            public float? U22;
            public int? U23;
            public Keys? U24;
            public Keys? U25;
            public float? U26;
            public float? U27;
            public Keys? U28;
            public Keys? U29;
            public Keys? U30;
            public Keys? U31;
            public float? U32;
            public float? U33;
            public Keys? U34;
            public float? U35;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 17)
                {
                    rw.Single(ref U01);
                }
                if (Version >= 18)
                {
                    rw.ReadableWritable<Keys>(ref U02, version: Version - 21);
                    rw.ReadableWritable<Keys>(ref U03, version: Version - 21);
                    rw.ReadableWritable<Keys>(ref U04, version: Version - 21);
                }
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.NodeRef<CFuncKeysReal>(ref U07);
                rw.NodeRef<CFuncKeysReal>(ref U08);
                rw.NodeRef<CFuncKeysReal>(ref U09);
                rw.ReadableWritable<Keys>(ref U10, version: Version - 21);
                rw.ReadableWritable<Keys>(ref U11, version: Version - 21);
                if (Version >= 1)
                {
                    rw.ReadableWritable<Keys>(ref U12, version: Version - 21);
                    rw.ReadableWritable<Keys>(ref U13, version: Version - 21);
                }
                if (Version >= 2)
                {
                    rw.Single(ref U14);
                }
                if (Version == 3)
                {
                    rw.Single(ref U15);
                }
                if (Version >= 4)
                {
                    rw.NodeRef<CFuncKeysReal>(ref U16);
                    if (Version >= 5)
                    {
                        rw.Single(ref U17);
                        rw.ReadableWritable<Keys>(ref U18, version: Version - 21);
                        rw.Single(ref U19);
                        rw.Single(ref U20);
                        rw.Single(ref U21);
                        if (Version >= 6)
                        {
                            rw.Single(ref U22);
                            if (Version >= 7)
                            {
                                rw.Int32(ref U23);
                                rw.ReadableWritable<Keys>(ref U24, version: Version - 21);
                                if (Version >= 8)
                                {
                                    rw.ReadableWritable<Keys>(ref U25, version: Version - 21);
                                    if (Version >= 9)
                                    {
                                        rw.Single(ref U26);
                                        if (Version >= 10)
                                        {
                                            rw.Single(ref U27);
                                            if (Version >= 11)
                                            {
                                                rw.ReadableWritable<Keys>(ref U28, version: Version - 21);
                                                rw.ReadableWritable<Keys>(ref U29, version: Version - 21);
                                                if (Version >= 12)
                                                {
                                                    rw.ReadableWritable<Keys>(ref U30, version: Version - 21);
                                                    if (Version >= 13)
                                                    {
                                                        rw.ReadableWritable<Keys>(ref U31, version: Version - 21);
                                                        if (Version >= 15)
                                                        {
                                                            rw.Single(ref U32);
                                                            if (Version >= 16)
                                                            {
                                                                rw.Single(ref U33);
                                                                if (Version >= 19)
                                                                {
                                                                    rw.ReadableWritable<Keys>(ref U34, version: Version - 21);
                                                                    if (Version >= 20)
                                                                    {
                                                                        rw.Single(ref U35);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090ED09D)]
        public partial class Chunk090ED09D : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED09D;

            public int Version { get; set; }

            public bool? U01;
            public float? U02;
            public float? U03;
            public float U04;
            public float U05;
            public bool? U06;
            public float U07;
            public float U08;
            public Keys? U09;
            public float? U10;
            public Keys? U11;
            public float? U12;
            public float? U13;
            public float U14;
            public float U15;
            public Keys? U16;
            public Keys? U17;
            public Keys? U18;
            public Keys? U19;
            public Keys? U20;
            public float? U21;
            public float? U22;
            public float? U23;
            public Keys? U24;
            public Keys? U25;
            public Keys? U26;
            public Keys? U27;
            public Keys? U28;
            public Keys? U29;
            public Keys? U30;
            public Keys? U31;
            public Keys? U32;
            public Keys? U33;
            public Keys? U34;
            public float? U35;
            public Keys? U36;
            public float? U37;
            public float? U38;
            public float? U39;
            public Keys? U40;
            public float? U41;
            public Keys? U42;
            public Keys? U43;
            public Keys? U44;
            public float? U45;
            public float? U46;
            public float? U47;
            public float? U48;
            public Keys? U49;
            public float? U50;
            public CPlugDynaWaterModel? U51;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version == 0)
                {
                    rw.Boolean(ref U01);
                    rw.Single(ref U02);
                    rw.Single(ref U03);
                    rw.Single(ref U04);
                    rw.Single(ref U05);
                    rw.Boolean(ref U06);
                    rw.Single(ref U07);
                    rw.Single(ref U08);
                }
                if (Version >= 1)
                {
                    if (Version <= 20)
                    {
                        rw.ReadableWritable<Keys>(ref U09, version: Version - 21);
                        rw.Single(ref U10);
                        rw.ReadableWritable<Keys>(ref U11, version: Version - 21);
                        rw.Single(ref U12);
                        rw.Single(ref U13);
                    }
                    rw.Single(ref U14);
                    rw.Single(ref U15);
                    rw.ReadableWritable<Keys>(ref U16, version: Version - 21);
                    rw.ReadableWritable<Keys>(ref U17, version: Version - 21);
                }
                if (Version >= 2)
                {
                    if (Version <= 20)
                    {
                        rw.ReadableWritable<Keys>(ref U18, version: Version - 21);
                    }
                }
                if (Version >= 3)
                {
                    rw.ReadableWritable<Keys>(ref U19, version: Version - 21);
                    rw.ReadableWritable<Keys>(ref U20, version: Version - 21);
                }
                if (Version >= 4)
                {
                    rw.Single(ref U21);
                    rw.Single(ref U22);
                }
                if (Version >= 5)
                {
                    rw.Single(ref U23);
                    rw.ReadableWritable<Keys>(ref U24, version: Version - 21);
                    rw.ReadableWritable<Keys>(ref U25, version: Version - 21);
                    rw.ReadableWritable<Keys>(ref U26, version: Version - 21);
                    if (Version <= 20)
                    {
                        rw.ReadableWritable<Keys>(ref U27, version: Version - 21);
                    }
                }
                if (Version >= 6)
                {
                    rw.ReadableWritable<Keys>(ref U28, version: Version - 21);
                }
                if (Version <= 7)
                {
                    rw.ReadableWritable<Keys>(ref U29, version: Version - 21);
                    rw.ReadableWritable<Keys>(ref U30, version: Version - 21);
                    rw.ReadableWritable<Keys>(ref U31, version: Version - 21);
                    rw.ReadableWritable<Keys>(ref U32, version: Version - 21);
                    rw.ReadableWritable<Keys>(ref U33, version: Version - 21);
                    rw.ReadableWritable<Keys>(ref U34, version: Version - 21);
                }
                if (Version >= 8)
                {
                    rw.Single(ref U35);
                    rw.ReadableWritable<Keys>(ref U36, version: Version - 21);
                }
                if (Version >= 9)
                {
                    rw.Single(ref U37);
                    rw.Single(ref U38);
                    rw.Single(ref U39);
                }
                if (Version >= 10)
                {
                    rw.ReadableWritable<Keys>(ref U40, version: Version - 21);
                }
                if (Version >= 11)
                {
                    rw.Single(ref U41);
                }
                if (Version >= 12)
                {
                    rw.ReadableWritable<Keys>(ref U42, version: Version - 21);
                }
                if (Version >= 13)
                {
                    rw.ReadableWritable<Keys>(ref U43, version: Version - 21);
                }
                if (Version >= 14)
                {
                    rw.ReadableWritable<Keys>(ref U44, version: Version - 21);
                }
                if (Version >= 15)
                {
                    rw.Single(ref U45);
                    rw.Single(ref U46);
                }
                if (Version >= 16)
                {
                    rw.Single(ref U47);
                }
                if (Version >= 17)
                {
                    rw.Single(ref U48);
                }
                if (Version >= 18)
                {
                    rw.ReadableWritable<Keys>(ref U49, version: Version - 21);
                }
                if (Version >= 19)
                {
                    rw.Single(ref U50);
                }
                if (Version >= 20)
                {
                    rw.NodeRef<CPlugDynaWaterModel>(ref U51);
                }
            }
        }

        [Chunk(0x090ED09E)]
        public partial class Chunk090ED09E : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED09E;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float? U04;
            public int? U05;
            public float? U06;
            public float? U07;
            public float? U08;
            public Keys? U09;
            public float? U10;
            public Keys? U11;
            public float? U12;
            public int? U13;
            public int? U14;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                if (Version >= 1)
                {
                    rw.Single(ref U04);
                    if (Version >= 2)
                    {
                        rw.Int32(ref U05);
                        rw.Single(ref U06);
                        if (Version >= 3)
                        {
                            rw.Single(ref U07);
                            if (Version >= 4)
                            {
                                rw.Single(ref U08);
                                rw.ReadableWritable<Keys>(ref U09, version: Version - 8);
                                if (Version <= 6)
                                {
                                    rw.Single(ref U10);
                                }
                                if (Version >= 7)
                                {
                                    rw.ReadableWritable<Keys>(ref U11);
                                }
                                if (Version >= 5)
                                {
                                    rw.Single(ref U12);
                                    if (Version >= 6)
                                    {
                                        rw.Int32(ref U13);
                                        rw.Int32(ref U14);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090ED09F)]
        public partial class Chunk090ED09F : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED09F;

            public int Version { get; set; }

            public Keys? U01;
            public float U02;
            public float U03;
            public float U04;
            public float? U05;
            public Keys? U06;
            public Keys? U07;
            public float? U08;
            public float? U09;
            public float? U10;
            public float? U11;
            public float? U12;
            public float? U13;
            public float? U14;
            public Keys? U15;
            public float? U16;
            public Keys? U17;
            public Keys? U18;
            public float? U19;
            public float? U20;
            public float? U21;
            public float? U22;
            public float? U23;
            public Vec3? U24;
            public Vec3? U25;
            public Keys? U26;
            public Keys? U27;
            public bool? U28;
            public int? U29;
            public int? U30;
            public int? U31;
            public int? U32;
            public int? U33;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ReadableWritable<Keys>(ref U01, version: Version - 14);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                if (Version >= 1)
                {
                    rw.Single(ref U05);
                    if (Version >= 2)
                    {
                        rw.ReadableWritable<Keys>(ref U06, version: Version - 14);
                        if (Version >= 3)
                        {
                            rw.ReadableWritable<Keys>(ref U07, version: Version - 14);
                            if (Version >= 4)
                            {
                                rw.Single(ref U08);
                                rw.Single(ref U09);
                                rw.Single(ref U10);
                                rw.Single(ref U11);
                                rw.Single(ref U12);
                                rw.Single(ref U13);
                                if (Version >= 5)
                                {
                                    rw.Single(ref U14);
                                    if (Version >= 6)
                                    {
                                        rw.ReadableWritable<Keys>(ref U15, version: Version - 14);
                                        if (Version >= 7)
                                        {
                                            rw.Single(ref U16);
                                            rw.ReadableWritable<Keys>(ref U17, version: Version - 14);
                                            rw.ReadableWritable<Keys>(ref U18, version: Version - 14);
                                            rw.Single(ref U19);
                                            if (Version >= 8)
                                            {
                                                rw.Single(ref U20);
                                                rw.Single(ref U21);
                                                rw.Single(ref U22);
                                                rw.Single(ref U23);
                                                if (Version >= 9)
                                                {
                                                    rw.Vec3(ref U24);
                                                    rw.Vec3(ref U25);
                                                    if (Version >= 10)
                                                    {
                                                        rw.ReadableWritable<Keys>(ref U26, version: Version - 14);
                                                        if (Version >= 11)
                                                        {
                                                            rw.ReadableWritable<Keys>(ref U27, version: Version - 14);
                                                            if (Version >= 12)
                                                            {
                                                                rw.Boolean(ref U28);
                                                                if (Version >= 13)
                                                                {
                                                                    rw.Int32(ref U29);
                                                                    rw.Int32(ref U30);
                                                                    rw.Int32(ref U31);
                                                                    rw.Int32(ref U32);
                                                                    rw.Int32(ref U33);
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090ED0A0)]
        public partial class Chunk090ED0A0 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0A0;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;
            public int U07;
            public int U08;
            public int U09;
            public int U10;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 1)
                {
                    rw.Int32(ref U01);
                    rw.Int32(ref U02);
                    rw.Int32(ref U03);
                    rw.Int32(ref U04);
                    rw.Int32(ref U05);
                    if (Version >= 2)
                    {
                        rw.Int32(ref U06);
                        rw.Int32(ref U07);
                        rw.Int32(ref U08);
                        rw.Int32(ref U09);
                        rw.Int32(ref U10);
                    }
                }
            }
        }

        [Chunk(0x090ED0A1)]
        public partial class Chunk090ED0A1 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0A1;

            public int Version { get; set; }

            public Keys? U01;
            public Keys? U02;
            public int U03;
            public int U04;
            public Keys? U05;
            public Keys? U06;
            public int U07;
            public int U08;
            public int U09;
            public int U10;
            public int U11;
            public Keys? U12;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ReadableWritable<Keys>(ref U01);
                rw.ReadableWritable<Keys>(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.ReadableWritable<Keys>(ref U05);
                rw.ReadableWritable<Keys>(ref U06);
                rw.Int32(ref U07);
                rw.Int32(ref U08);
                rw.Int32(ref U09);
                rw.Int32(ref U10);
                rw.Int32(ref U11);
                rw.ReadableWritable<Keys>(ref U12);
            }
        }

        [Chunk(0x090ED0A2)]
        public partial class Chunk090ED0A2 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0A2;

            public int Version { get; set; }

            public Keys? U01;
            public Keys? U02;
            public Keys? U03;
            public Keys? U04;
            public Keys? U05;
            public Keys? U06;
            public Keys? U07;
            public Keys? U08;
            public Keys? U09;
            public Keys? U10;
            public Keys? U11;
            public Keys? U12;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ReadableWritable<Keys>(ref U01, version: Version - 2);
                rw.ReadableWritable<Keys>(ref U02, version: Version - 2);
                rw.ReadableWritable<Keys>(ref U03, version: Version - 2);
                rw.ReadableWritable<Keys>(ref U04, version: Version - 2);
                rw.ReadableWritable<Keys>(ref U05, version: Version - 2);
                rw.ReadableWritable<Keys>(ref U06, version: Version - 2);
                rw.ReadableWritable<Keys>(ref U07, version: Version - 2);
                rw.ReadableWritable<Keys>(ref U08, version: Version - 2);
                rw.ReadableWritable<Keys>(ref U09, version: Version - 2);
                rw.ReadableWritable<Keys>(ref U10, version: Version - 2);
                rw.ReadableWritable<Keys>(ref U11, version: Version - 2);
                rw.ReadableWritable<Keys>(ref U12, version: Version - 2);
            }
        }

        [Chunk(0x090ED0A3)]
        public partial class Chunk090ED0A3 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0A3;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;
            public int U07;
            public int U08;
            public int U09;
            public int U10;
            public CFuncKeysReal? U11;
            public int U12;
            public int U13;
            public int U14;
            public int U15;
            public int U16;
            public CFuncKeysReal? U17;
            public CFuncKeysReal? U18;
            public Keys? U19;
            public Keys? U20;
            public int U21;
            public int U22;
            public int U23;
            public int U24;
            public int U25;
            public int U26;
            public int U27;
            public Keys? U28;
            public Keys? U29;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                if (Version >= 1)
                {
                    rw.Int32(ref U05);
                    if (Version >= 2)
                    {
                        rw.Int32(ref U06);
                        rw.Int32(ref U07);
                        rw.Int32(ref U08);
                        rw.Int32(ref U09);
                        if (Version >= 3)
                        {
                            rw.Int32(ref U10);
                            if (Version >= 4)
                            {
                                rw.NodeRef<CFuncKeysReal>(ref U11);
                                rw.Int32(ref U12);
                                rw.Int32(ref U13);
                                rw.Int32(ref U14);
                                rw.Int32(ref U15);
                                if (Version >= 5)
                                {
                                    rw.Int32(ref U16);
                                    rw.NodeRef<CFuncKeysReal>(ref U17);
                                    rw.NodeRef<CFuncKeysReal>(ref U18);
                                    rw.ReadableWritable<Keys>(ref U19, version: Version - 13);
                                    rw.ReadableWritable<Keys>(ref U20, version: Version - 13);
                                    if (Version >= 6)
                                    {
                                        rw.Int32(ref U21);
                                        if (Version >= 7)
                                        {
                                            rw.Int32(ref U22);
                                            if (Version >= 8)
                                            {
                                                rw.Int32(ref U23);
                                                if (Version >= 9)
                                                {
                                                    rw.Int32(ref U24);
                                                    rw.Int32(ref U25);
                                                    if (Version >= 10)
                                                    {
                                                        rw.Int32(ref U26);
                                                        if (Version >= 11)
                                                        {
                                                            rw.Int32(ref U27);
                                                            if (Version >= 12)
                                                            {
                                                                rw.ReadableWritable<Keys>(ref U28, version: Version - 13);
                                                                rw.ReadableWritable<Keys>(ref U29, version: Version - 13);
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090ED0A4)]
        public partial class Chunk090ED0A4 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0A4;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public Keys? U05;
            public int U06;
            public int U07;
            public int U08;
            public int U09;
            public int U10;
            public Keys? U11;
            public Keys? U12;
            public Keys? U13;
            public int U14;
            public Keys? U15;
            public Keys? U16;
            public int U17;
            public int U18;
            public int U19;
            public int U20;
            public int U21;
            public Keys? U22;
            public int U23;
            public int U24;
            public int U25;
            public int U26;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                if (Version >= 1)
                {
                    rw.Int32(ref U02);
                }
                if (Version >= 2)
                {
                    rw.Int32(ref U03);
                }
                if (Version >= 3)
                {
                    rw.Int32(ref U04);
                    rw.ReadableWritable<Keys>(ref U05, version: Version - 14);
                    rw.Int32(ref U06);
                    rw.Int32(ref U07);
                }
                if (Version >= 4)
                {
                    rw.Int32(ref U08);
                    rw.Int32(ref U09);
                    rw.Int32(ref U10);
                }
                if (Version >= 5)
                {
                    rw.ReadableWritable<Keys>(ref U11, version: Version - 14);
                }
                if (Version >= 6)
                {
                    rw.ReadableWritable<Keys>(ref U12, version: Version - 14);
                }
                if (Version >= 7)
                {
                    rw.ReadableWritable<Keys>(ref U13, version: Version - 14);
                    rw.Int32(ref U14);
                }
                if (Version >= 8)
                {
                    rw.ReadableWritable<Keys>(ref U15, version: Version - 14);
                    rw.ReadableWritable<Keys>(ref U16, version: Version - 14);
                }
                if (Version >= 9)
                {
                    rw.Int32(ref U17);
                }
                if (Version >= 10)
                {
                    rw.Int32(ref U18);
                }
                if (Version >= 11)
                {
                    if (Version <= 17)
                    {
                        rw.Int32(ref U19);
                        rw.Int32(ref U20);
                        rw.Int32(ref U21);
                    }
                }
                if (Version >= 12)
                {
                    rw.ReadableWritable<Keys>(ref U22, version: Version - 14);
                }
                if (Version >= 13)
                {
                    if (Version <= 17)
                    {
                        rw.Int32(ref U23);
                    }
                }
                if (Version >= 15)
                {
                    rw.Int32(ref U24);
                }
                if (Version >= 16)
                {
                    rw.Int32(ref U25);
                }
                if (Version >= 18)
                {
                    rw.Int32(ref U26);
                }
            }
        }

        [Chunk(0x090ED0A5)]
        public partial class Chunk090ED0A5 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0A5;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;
            public int U07;
            public int U08;
            public int U09;
            public int U10;
            public int U11;
            public int U12;
            public int U13;
            public int U14;
            public Keys? U15;
            public Keys? U16;
            public Keys? U17;
            public Keys? U18;
            public Keys? U19;
            public Keys? U20;
            public Keys? U21;
            public Keys? U22;
            public Keys? U23;
            public Keys? U24;
            public Keys? U25;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 1)
                {
                    rw.Int32(ref U01);
                }
                rw.Int32(ref U02);
                if (Version <= 1)
                {
                    rw.Int32(ref U03);
                }
                rw.Int32(ref U04);
                if (Version <= 1)
                {
                    rw.Int32(ref U05);
                    rw.Int32(ref U06);
                    rw.Int32(ref U07);
                    rw.Int32(ref U08);
                }
                rw.Int32(ref U09);
                rw.Int32(ref U10);
                rw.Int32(ref U11);
                rw.Int32(ref U12);
                rw.Int32(ref U13);
                rw.Int32(ref U14);
                if (Version <= 1)
                {
                    rw.ReadableWritable<Keys>(ref U15, version: Version - 1);
                    rw.ReadableWritable<Keys>(ref U16, version: Version - 1);
                    rw.ReadableWritable<Keys>(ref U17, version: Version - 1);
                    rw.ReadableWritable<Keys>(ref U18, version: Version - 1);
                    rw.ReadableWritable<Keys>(ref U19, version: Version - 1);
                    rw.ReadableWritable<Keys>(ref U20, version: Version - 1);
                }
                rw.ReadableWritable<Keys>(ref U21);
                if (Version <= 1)
                {
                    rw.ReadableWritable<Keys>(ref U22, version: Version - 1);
                    rw.ReadableWritable<Keys>(ref U23, version: Version - 1);
                    rw.ReadableWritable<Keys>(ref U24, version: Version - 1);
                }
                rw.ReadableWritable<Keys>(ref U25, version: Version - 1);
            }
        }

        [Chunk(0x090ED0A6)]
        public partial class Chunk090ED0A6 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0A6;

            public int Version { get; set; }

            public Keys? U01;
            public Keys? U02;
            public Keys? U03;
            public int U04;
            public int U05;
            public int U06;
            public int U07;
            public Keys? U08;
            public Keys? U09;
            public int U10;
            public Keys? U11;
            public int U12;
            public Keys? U13;
            public Keys? U14;
            public int U15;
            public int U16;
            public Keys? U17;
            public Keys? U18;
            public Keys? U19;
            public Keys? U20;
            public Keys? U21;
            public Keys? U22;
            public int U23;
            public int U24;
            public int U25;
            public int U26;
            public int U27;
            public Keys? U28;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ReadableWritable<Keys>(ref U01, version: Version - 11);
                rw.ReadableWritable<Keys>(ref U02, version: Version - 11);
                rw.ReadableWritable<Keys>(ref U03, version: Version - 11);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
                if (Version >= 1)
                {
                    rw.Int32(ref U07);
                    rw.ReadableWritable<Keys>(ref U08, version: Version - 11);
                    rw.ReadableWritable<Keys>(ref U09, version: Version - 11);
                    rw.Int32(ref U10);
                    rw.ReadableWritable<Keys>(ref U11, version: Version - 11);
                }
                if (Version >= 2)
                {
                    rw.Int32(ref U12);
                }
                if (Version >= 3)
                {
                    rw.ReadableWritable<Keys>(ref U13, version: Version - 11);
                }
                if (Version >= 4)
                {
                    rw.ReadableWritable<Keys>(ref U14, version: Version - 11);
                }
                if (Version >= 5)
                {
                    rw.Int32(ref U15);
                    rw.Int32(ref U16);
                }
                if (Version >= 6)
                {
                    if (Version <= 13)
                    {
                        rw.ReadableWritable<Keys>(ref U17, version: Version - 11);
                    }
                }
                if (Version >= 7)
                {
                    if (Version <= 13)
                    {
                        rw.ReadableWritable<Keys>(ref U18, version: Version - 11);
                    }
                }
                if (Version >= 8)
                {
                    rw.ReadableWritable<Keys>(ref U19, version: Version - 11);
                    rw.ReadableWritable<Keys>(ref U20, version: Version - 11);
                }
                if (Version >= 9)
                {
                    rw.ReadableWritable<Keys>(ref U21, version: Version - 11);
                }
                if (Version >= 10)
                {
                    rw.ReadableWritable<Keys>(ref U22, version: Version - 11);
                }
                if (Version >= 12)
                {
                    if (Version <= 13)
                    {
                        rw.Int32(ref U23);
                        rw.Int32(ref U24);
                    }
                }
                if (Version >= 13)
                {
                    rw.Int32(ref U25);
                    rw.Int32(ref U26);
                }
                if (Version == 14)
                {
                    rw.Int32(ref U27);
                }
                if (Version >= 15)
                {
                    rw.ReadableWritable<Keys>(ref U28);
                }
            }
        }

        [Chunk(0x090ED0A7)]
        public partial class Chunk090ED0A7 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0A7;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;
            public int U07;
            public Keys? U08;
            public Keys? U09;
            public int U10;
            public int U11;
            public Keys? U12;
            public int U13;
            public int U14;
            public int U15;
            public int U16;
            public int U17;
            public int U18;
            public int U19;
            public CFuncKeysReal? U20;
            public int U21;
            public Keys? U22;
            public Keys? U23;
            public Keys? U24;
            public int U25;
            public int U26;
            public Keys? U27;
            public Keys? U28;
            public int U29;
            public int U30;
            public Keys? U31;
            public Keys? U32;
            public Keys? U33;
            public int U34;
            public Keys? U35;
            public Keys? U36;
            public int U37;
            public int U38;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
                rw.Int32(ref U07);
                rw.ReadableWritable<Keys>(ref U08, version: Version - 19);
                rw.ReadableWritable<Keys>(ref U09, version: Version - 19);
                if (Version >= 1)
                {
                    rw.Int32(ref U10);
                }
                if (Version >= 2)
                {
                    rw.Int32(ref U11);
                    rw.ReadableWritable<Keys>(ref U12, version: Version - 19);
                }
                if (Version >= 3)
                {
                    rw.Int32(ref U13);
                }
                if (Version >= 4)
                {
                    rw.Int32(ref U14);
                    rw.Int32(ref U15);
                    rw.Int32(ref U16);
                    rw.Int32(ref U17);
                }
                if (Version >= 5)
                {
                    rw.Int32(ref U18);
                    rw.Int32(ref U19);
                }
                if (Version >= 6)
                {
                    rw.NodeRef<CFuncKeysReal>(ref U20);
                }
                if (Version >= 7)
                {
                    rw.Int32(ref U21);
                }
                if (Version >= 8)
                {
                    rw.ReadableWritable<Keys>(ref U22, version: Version - 19);
                }
                if (Version >= 9)
                {
                    rw.ReadableWritable<Keys>(ref U23, version: Version - 19);
                    rw.ReadableWritable<Keys>(ref U24, version: Version - 19);
                    rw.Int32(ref U25);
                }
                if (Version >= 10)
                {
                    rw.Int32(ref U26);
                    rw.ReadableWritable<Keys>(ref U27, version: Version - 19);
                }
                if (Version >= 11)
                {
                    rw.ReadableWritable<Keys>(ref U28, version: Version - 19);
                }
                if (Version >= 12)
                {
                    rw.Int32(ref U29);
                    rw.Int32(ref U30);
                }
                if (Version >= 13)
                {
                    rw.ReadableWritable<Keys>(ref U31, version: Version - 19);
                }
                if (Version >= 14)
                {
                    rw.ReadableWritable<Keys>(ref U32, version: Version - 19);
                    rw.ReadableWritable<Keys>(ref U33, version: Version - 19);
                }
                if (Version >= 15)
                {
                    rw.Int32(ref U34);
                }
                if (Version >= 16)
                {
                    rw.ReadableWritable<Keys>(ref U35, version: Version - 19);
                }
                if (Version >= 17)
                {
                    rw.ReadableWritable<Keys>(ref U36, version: Version - 19);
                }
                if (Version >= 18)
                {
                    rw.Int32(ref U37);
                    rw.Int32(ref U38);
                }
            }
        }

        [Chunk(0x090ED0A8)]
        public partial class Chunk090ED0A8 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0A8;

            public int Version { get; set; }

            public int U01;
            public Keys? U02;
            public Keys? U03;
            public Keys? U04;
            public Keys? U05;
            public Keys? U06;
            public int U07;
            public int U08;
            public int U09;
            public Keys? U10;
            public Keys? U11;
            public int U12;
            public int U13;
            public Keys? U14;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.ReadableWritable<Keys>(ref U02, version: Version - 10);
                if (Version >= 1)
                {
                    rw.ReadableWritable<Keys>(ref U03, version: Version - 10);
                    rw.ReadableWritable<Keys>(ref U04, version: Version - 10);
                }
                if (Version >= 2)
                {
                    rw.ReadableWritable<Keys>(ref U05, version: Version - 10);
                }
                if (Version >= 3)
                {
                    rw.ReadableWritable<Keys>(ref U06, version: Version - 10);
                }
                if (Version >= 4)
                {
                    rw.Int32(ref U07);
                }
                if (Version >= 5)
                {
                    rw.Int32(ref U08);
                    rw.Int32(ref U09);
                }
                if (Version >= 6)
                {
                    rw.ReadableWritable<Keys>(ref U10, version: Version - 10);
                }
                if (Version >= 7)
                {
                    rw.ReadableWritable<Keys>(ref U11, version: Version - 10);
                }
                if (Version >= 8)
                {
                    rw.Int32(ref U12);
                    rw.Int32(ref U13);
                }
                if (Version >= 9)
                {
                    rw.ReadableWritable<Keys>(ref U14, version: Version - 10);
                }
            }
        }

        [Chunk(0x090ED0A9)]
        public partial class Chunk090ED0A9 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0A9;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public Keys? U03;
            public Keys? U04;
            public int U05;
            public int U06;
            public int U07;
            public Keys? U08;
            public Keys? U09;
            public Keys? U10;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.ReadableWritable<Keys>(ref U03, version: Version - 4);
                rw.ReadableWritable<Keys>(ref U04, version: Version - 4);
                if (Version >= 1)
                {
                    rw.Int32(ref U05);
                }
                if (Version >= 2)
                {
                    rw.Int32(ref U06);
                    rw.Int32(ref U07);
                    rw.ReadableWritable<Keys>(ref U08, version: Version - 4);
                    rw.ReadableWritable<Keys>(ref U09, version: Version - 4);
                }
                if (Version >= 3)
                {
                    rw.ReadableWritable<Keys>(ref U10, version: Version - 4);
                }
            }
        }

        [Chunk(0x090ED0AA)]
        public partial class Chunk090ED0AA : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0AA;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x090ED0AB)]
        public partial class Chunk090ED0AB : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0AB;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public int U03;
            public Keys? U04;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.ReadableWritable<Keys>(ref U04, version: Version - 1);
            }
        }

        [Chunk(0x090ED0AC)]
        public partial class Chunk090ED0AC : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0AC;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x090ED0AD)]
        public partial class Chunk090ED0AD : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0AD;

            public int Version { get; set; }

            public Keys? U01;
            public int U02;
            public int U03;
            public int U04;
            public CFuncKeysReal? U05;
            public int U06;
            public int U07;
            public int U08;
            public int U09;
            public CFuncKeysReal? U10;
            public Keys? U11;
            public int U12;
            public int U13;
            public CFuncKeysReal? U14;
            public Keys? U15;
            public CFuncKeysReal? U16;
            public Keys? U17;
            public Keys? U18;
            public Keys? U19;
            public Keys? U20;
            public int U21;
            public int U22;
            public int U23;
            public Keys? U24;
            public Keys? U25;
            public Keys? U26;
            public int U27;
            public int U28;
            public Keys? U29;
            public CFuncKeysReal? U30;
            public CFuncKeysReal? U31;
            public Keys? U32;
            public int U33;
            public int U34;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ReadableWritable<Keys>(ref U01, version: Version - 10);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.NodeRef<CFuncKeysReal>(ref U05);
                rw.Int32(ref U06);
                rw.Int32(ref U07);
                rw.Int32(ref U08);
                rw.Int32(ref U09);
                rw.NodeRef<CFuncKeysReal>(ref U10);
                rw.ReadableWritable<Keys>(ref U11, version: Version - 10);
                rw.Int32(ref U12);
                rw.Int32(ref U13);
                rw.NodeRef<CFuncKeysReal>(ref U14);
                rw.ReadableWritable<Keys>(ref U15, version: Version - 10);
                rw.NodeRef<CFuncKeysReal>(ref U16);
                if (Version >= 1)
                {
                    rw.ReadableWritable<Keys>(ref U17, version: Version - 10);
                    rw.ReadableWritable<Keys>(ref U18, version: Version - 10);
                    rw.ReadableWritable<Keys>(ref U19, version: Version - 10);
                    rw.ReadableWritable<Keys>(ref U20, version: Version - 10);
                }
                if (Version >= 2)
                {
                    rw.Int32(ref U21);
                    rw.Int32(ref U22);
                    rw.Int32(ref U23);
                }
                if (Version >= 3)
                {
                    rw.ReadableWritable<Keys>(ref U24, version: Version - 10);
                    rw.ReadableWritable<Keys>(ref U25, version: Version - 10);
                }
                if (Version >= 4)
                {
                    rw.ReadableWritable<Keys>(ref U26, version: Version - 10);
                    rw.Int32(ref U27);
                }
                if (Version >= 5)
                {
                    rw.Int32(ref U28);
                }
                if (Version >= 6)
                {
                    rw.ReadableWritable<Keys>(ref U29, version: Version - 10);
                }
                if (Version >= 7)
                {
                    rw.NodeRef<CFuncKeysReal>(ref U30);
                    rw.NodeRef<CFuncKeysReal>(ref U31);
                }
                if (Version >= 8)
                {
                    rw.ReadableWritable<Keys>(ref U32, version: Version - 10);
                }
                if (Version >= 9)
                {
                    rw.Int32(ref U33);
                }
                if (Version >= 11)
                {
                    rw.Int32(ref U34);
                }
            }
        }

        [Chunk(0x090ED0AE)]
        public partial class Chunk090ED0AE : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0AE;

            public int Version { get; set; }

            public int U01;
            public Keys? U02;
            public int U03;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.ReadableWritable<Keys>(ref U02, version: Version - 2);
                if (Version >= 1)
                {
                    rw.Int32(ref U03);
                }
            }
        }

        [Chunk(0x090ED0AF)]
        public partial class Chunk090ED0AF : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0AF;

            public int Version { get; set; }

            public Keys? U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public Keys? U06;
            public Keys? U07;
            public Keys? U08;
            public Keys? U09;
            public int U10;
            public int U11;
            public int U12;
            public int U13;
            public int U14;
            public Keys? U15;
            public int U16;
            public int U17;
            public int U18;
            public Keys? U19;
            public Keys? U20;
            public int U21;
            public Keys? U22;
            public int U23;
            public int U24;
            public Keys? U25;
            public Keys? U26;
            public Keys? U27;
            public int U28;
            public int U29;
            public int U30;
            public Keys? U31;
            public Keys? U32;
            public Keys? U33;
            public Keys? U34;
            public int U35;
            public Keys? U36;
            public Keys? U37;
            public int U38;
            public int U39;
            public Keys? U40;
            public Keys? U41;
            public Keys? U42;
            public int U43;
            public int U44;
            public int U45;
            public int U46;
            public int U47;
            public int U48;
            public int U49;
            public int U50;
            public int U51;
            public int U52;
            public int U53;
            public int U54;
            public int U55;
            public int U56;
            public int U57;
            public int U58;
            public int U59;
            public Keys? U60;
            public Keys? U61;
            public int U62;
            public int U63;
            public int U64;
            public int U65;
            public int U66;
            public Keys? U67;
            public int U68;
            public int U69;
            public Keys? U70;
            public int U71;
            public Keys? U72;
            public Keys? U73;
            public int U74;
            public Keys? U75;
            public Keys? U76;
            public Keys? U77;
            public Keys? U78;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ReadableWritable<Keys>(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.ReadableWritable<Keys>(ref U06);
                rw.ReadableWritable<Keys>(ref U07);
                rw.ReadableWritable<Keys>(ref U08);
                rw.ReadableWritable<Keys>(ref U09);
                rw.Int32(ref U10);
                rw.Int32(ref U11);
                rw.Int32(ref U12);
                rw.Int32(ref U13);
                rw.Int32(ref U14);
                rw.ReadableWritable<Keys>(ref U15);
                rw.Int32(ref U16);
                rw.Int32(ref U17);
                rw.Int32(ref U18);
                rw.ReadableWritable<Keys>(ref U19);
                rw.ReadableWritable<Keys>(ref U20);
                rw.Int32(ref U21);
                rw.ReadableWritable<Keys>(ref U22);
                rw.Int32(ref U23);
                rw.Int32(ref U24);
                rw.ReadableWritable<Keys>(ref U25);
                rw.ReadableWritable<Keys>(ref U26);
                rw.ReadableWritable<Keys>(ref U27);
                rw.Int32(ref U28);
                rw.Int32(ref U29);
                rw.Int32(ref U30);
                rw.ReadableWritable<Keys>(ref U31);
                rw.ReadableWritable<Keys>(ref U32);
                rw.ReadableWritable<Keys>(ref U33);
                rw.ReadableWritable<Keys>(ref U34);
                rw.Int32(ref U35);
                rw.ReadableWritable<Keys>(ref U36);
                rw.ReadableWritable<Keys>(ref U37);
                rw.Int32(ref U38);
                rw.Int32(ref U39);
                rw.ReadableWritable<Keys>(ref U40);
                rw.ReadableWritable<Keys>(ref U41);
                rw.ReadableWritable<Keys>(ref U42);
                rw.Int32(ref U43);
                rw.Int32(ref U44);
                rw.Int32(ref U45);
                rw.Int32(ref U46);
                rw.Int32(ref U47);
                rw.Int32(ref U48);
                rw.Int32(ref U49);
                rw.Int32(ref U50);
                rw.Int32(ref U51);
                rw.Int32(ref U52);
                rw.Int32(ref U53);
                rw.Int32(ref U54);
                rw.Int32(ref U55);
                rw.Int32(ref U56);
                rw.Int32(ref U57);
                rw.Int32(ref U58);
                rw.Int32(ref U59);
                rw.ReadableWritable<Keys>(ref U60);
                rw.ReadableWritable<Keys>(ref U61);
                rw.Int32(ref U62);
                rw.Int32(ref U63);
                rw.Int32(ref U64);
                rw.Int32(ref U65);
                rw.Int32(ref U66);
                rw.ReadableWritable<Keys>(ref U67);
                rw.Int32(ref U68);
                rw.Int32(ref U69);
                rw.ReadableWritable<Keys>(ref U70);
                rw.Int32(ref U71);
                rw.ReadableWritable<Keys>(ref U72);
                rw.ReadableWritable<Keys>(ref U73);
                rw.Int32(ref U74);
                rw.ReadableWritable<Keys>(ref U75);
                rw.ReadableWritable<Keys>(ref U76);
                rw.ReadableWritable<Keys>(ref U77);
                rw.ReadableWritable<Keys>(ref U78);
            }
        }

        [Chunk(0x090ED0B0)]
        public partial class Chunk090ED0B0 : Chunk<CPlugVehicleCarPhyTuning>, IVersionable
        {
            public override uint Id => 0x090ED0B0;

            public int Version { get; set; }

            public int U01;
            public int U02;

            public override void ReadWrite(CPlugVehicleCarPhyTuning n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                if (Version >= 1)
                {
                    rw.Int32(ref U02);
                }
            }
        }

        public sealed partial class Keys : IReadableWritable
        {
        }

        public enum EShockModel
        {
            Demo01,
            Demo02,
            Demo03,
        }

        public enum ESteerModel
        {
            Steer01,
            Steer02,
            Steer03,
            Steer04,
            Steer05,
            Steer06,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090ED000 => new Chunk090ED000(),
            0x090ED001 => new Chunk090ED001(),
            0x090ED002 => new Chunk090ED002(),
            0x090ED004 => new Chunk090ED004(),
            0x090ED005 => new Chunk090ED005(),
            0x090ED006 => new Chunk090ED006(),
            0x090ED007 => new Chunk090ED007(),
            0x090ED008 => new Chunk090ED008(),
            0x090ED009 => new Chunk090ED009(),
            0x090ED00A => new Chunk090ED00A(),
            0x090ED00B => new Chunk090ED00B(),
            0x090ED00C => new Chunk090ED00C(),
            0x090ED00D => new Chunk090ED00D(),
            0x090ED00E => new Chunk090ED00E(),
            0x090ED010 => new Chunk090ED010(),
            0x090ED011 => new Chunk090ED011(),
            0x090ED012 => new Chunk090ED012(),
            0x090ED013 => new Chunk090ED013(),
            0x090ED014 => new Chunk090ED014(),
            0x090ED015 => new Chunk090ED015(),
            0x090ED016 => new Chunk090ED016(),
            0x090ED017 => new Chunk090ED017(),
            0x090ED018 => new Chunk090ED018(),
            0x090ED019 => new Chunk090ED019(),
            0x090ED01A => new Chunk090ED01A(),
            0x090ED01B => new Chunk090ED01B(),
            0x090ED01D => new Chunk090ED01D(),
            0x090ED01E => new Chunk090ED01E(),
            0x090ED01F => new Chunk090ED01F(),
            0x090ED020 => new Chunk090ED020(),
            0x090ED021 => new Chunk090ED021(),
            0x090ED022 => new Chunk090ED022(),
            0x090ED023 => new Chunk090ED023(),
            0x090ED024 => new Chunk090ED024(),
            0x090ED026 => new Chunk090ED026(),
            0x090ED027 => new Chunk090ED027(),
            0x090ED028 => new Chunk090ED028(),
            0x090ED029 => new Chunk090ED029(),
            0x090ED02A => new Chunk090ED02A(),
            0x090ED02B => new Chunk090ED02B(),
            0x090ED02C => new Chunk090ED02C(),
            0x090ED02D => new Chunk090ED02D(),
            0x090ED02E => new Chunk090ED02E(),
            0x090ED02F => new Chunk090ED02F(),
            0x090ED030 => new Chunk090ED030(),
            0x090ED031 => new Chunk090ED031(),
            0x090ED032 => new Chunk090ED032(),
            0x090ED033 => new Chunk090ED033(),
            0x090ED034 => new Chunk090ED034(),
            0x090ED035 => new Chunk090ED035(),
            0x090ED036 => new Chunk090ED036(),
            0x090ED037 => new Chunk090ED037(),
            0x090ED038 => new Chunk090ED038(),
            0x090ED039 => new Chunk090ED039(),
            0x090ED03A => new Chunk090ED03A(),
            0x090ED03B => new Chunk090ED03B(),
            0x090ED03C => new Chunk090ED03C(),
            0x090ED03D => new Chunk090ED03D(),
            0x090ED03E => new Chunk090ED03E(),
            0x090ED03F => new Chunk090ED03F(),
            0x090ED040 => new Chunk090ED040(),
            0x090ED041 => new Chunk090ED041(),
            0x090ED042 => new Chunk090ED042(),
            0x090ED043 => new Chunk090ED043(),
            0x090ED044 => new Chunk090ED044(),
            0x090ED045 => new Chunk090ED045(),
            0x090ED046 => new Chunk090ED046(),
            0x090ED047 => new Chunk090ED047(),
            0x090ED048 => new Chunk090ED048(),
            0x090ED049 => new Chunk090ED049(),
            0x090ED04A => new Chunk090ED04A(),
            0x090ED04D => new Chunk090ED04D(),
            0x090ED04E => new Chunk090ED04E(),
            0x090ED04F => new Chunk090ED04F(),
            0x090ED051 => new Chunk090ED051(),
            0x090ED052 => new Chunk090ED052(),
            0x090ED053 => new Chunk090ED053(),
            0x090ED056 => new Chunk090ED056(),
            0x090ED057 => new Chunk090ED057(),
            0x090ED058 => new Chunk090ED058(),
            0x090ED059 => new Chunk090ED059(),
            0x090ED05A => new Chunk090ED05A(),
            0x090ED05B => new Chunk090ED05B(),
            0x090ED05C => new Chunk090ED05C(),
            0x090ED05D => new Chunk090ED05D(),
            0x090ED05E => new Chunk090ED05E(),
            0x090ED05F => new Chunk090ED05F(),
            0x090ED060 => new Chunk090ED060(),
            0x090ED061 => new Chunk090ED061(),
            0x090ED062 => new Chunk090ED062(),
            0x090ED063 => new Chunk090ED063(),
            0x090ED064 => new Chunk090ED064(),
            0x090ED065 => new Chunk090ED065(),
            0x090ED066 => new Chunk090ED066(),
            0x090ED06A => new Chunk090ED06A(),
            0x090ED06E => new Chunk090ED06E(),
            0x090ED072 => new Chunk090ED072(),
            0x090ED077 => new Chunk090ED077(),
            0x090ED078 => new Chunk090ED078(),
            0x090ED079 => new Chunk090ED079(),
            0x090ED07D => new Chunk090ED07D(),
            0x090ED082 => new Chunk090ED082(),
            0x090ED084 => new Chunk090ED084(),
            0x090ED085 => new Chunk090ED085(),
            0x090ED086 => new Chunk090ED086(),
            0x090ED088 => new Chunk090ED088(),
            0x090ED089 => new Chunk090ED089(),
            0x090ED08A => new Chunk090ED08A(),
            0x090ED08B => new Chunk090ED08B(),
            0x090ED08C => new Chunk090ED08C(),
            0x090ED08D => new Chunk090ED08D(),
            0x090ED08E => new Chunk090ED08E(),
            0x090ED094 => new Chunk090ED094(),
            0x090ED095 => new Chunk090ED095(),
            0x090ED096 => new Chunk090ED096(),
            0x090ED097 => new Chunk090ED097(),
            0x090ED098 => new Chunk090ED098(),
            0x090ED099 => new Chunk090ED099(),
            0x090ED09A => new Chunk090ED09A(),
            0x090ED09B => new Chunk090ED09B(),
            0x090ED09C => new Chunk090ED09C(),
            0x090ED09D => new Chunk090ED09D(),
            0x090ED09E => new Chunk090ED09E(),
            0x090ED09F => new Chunk090ED09F(),
            0x090ED0A0 => new Chunk090ED0A0(),
            0x090ED0A1 => new Chunk090ED0A1(),
            0x090ED0A2 => new Chunk090ED0A2(),
            0x090ED0A3 => new Chunk090ED0A3(),
            0x090ED0A4 => new Chunk090ED0A4(),
            0x090ED0A5 => new Chunk090ED0A5(),
            0x090ED0A6 => new Chunk090ED0A6(),
            0x090ED0A7 => new Chunk090ED0A7(),
            0x090ED0A8 => new Chunk090ED0A8(),
            0x090ED0A9 => new Chunk090ED0A9(),
            0x090ED0AA => new Chunk090ED0AA(),
            0x090ED0AB => new Chunk090ED0AB(),
            0x090ED0AC => new Chunk090ED0AC(),
            0x090ED0AD => new Chunk090ED0AD(),
            0x090ED0AE => new Chunk090ED0AE(),
            0x090ED0AF => new Chunk090ED0AF(),
            0x090ED0B0 => new Chunk090ED0B0(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090AB000)]
    public partial class CPlugBitmapArray : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090AB000;
    }

    [Class(0x090A8000)]
    public partial class CPlugBitmapAtlas : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090A8000;

        private SubTex[]? subTextures;
        [AppliedWithChunk<Chunk090A8002>]
        public SubTex[]? SubTextures { get => subTextures; set => subTextures = value; }

        [Chunk(0x090A8002)]
        public partial class Chunk090A8002 : Chunk<CPlugBitmapAtlas>, IVersionable
        {
            public override uint Id => 0x090A8002;

            public int Version { get; set; }


            public override void ReadWrite(CPlugBitmapAtlas n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<SubTex>(ref n.subTextures!, version: Version);
            }
        }

        public sealed partial class SubTex : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private int u04;
            public int U04 { get => u04; set => u04 = value; }

            private int u05;
            public int U05 { get => u05; set => u05 = value; }

            private int u06;
            public int U06 { get => u06; set => u06 = value; }

            private int u07;
            public int U07 { get => u07; set => u07 = value; }

            private int u08;
            public int U08 { get => u08; set => u08 = value; }

            private float u09;
            public float U09 { get => u09; set => u09 = value; }

            private float u10;
            public float U10 { get => u10; set => u10 = value; }

            private float u11;
            public float U11 { get => u11; set => u11 = value; }

            private bool u12;
            public bool U12 { get => u12; set => u12 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.Id(ref u02);
                rw.Int32(ref u03);
                rw.Int32(ref u04);
                rw.Int32(ref u05);
                rw.Int32(ref u06);
                rw.Int32(ref u07);
                rw.Int32(ref u08);
                if (v >= 1)
                {
                    rw.Single(ref u09);
                    rw.Single(ref u10);
                    if (v >= 2)
                    {
                        rw.Single(ref u11);
                        if (v >= 3)
                        {
                            rw.Boolean(ref u12);
                        }
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090A8002 => new Chunk090A8002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090F1000)]
    public partial class CPlugVehicleMaterial : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090F1000;

        private byte materialId;
        [AppliedWithChunk<Chunk090F1001>]
        [AppliedWithChunk<Chunk090F1009>]
        [AppliedWithChunk<Chunk090F100E>]
        public byte MaterialId { get => materialId; set => materialId = value; }

        private bool trailIsOnlyWhenSliding;
        [AppliedWithChunk<Chunk090F1001>]
        [AppliedWithChunk<Chunk090F1009>]
        public bool TrailIsOnlyWhenSliding { get => trailIsOnlyWhenSliding; set => trailIsOnlyWhenSliding = value; }

        private CPlugShader? trailShader;
        [AppliedWithChunk<Chunk090F1001>]
        public CPlugShader? TrailShader { get => trailShader; set => trailShader = value; }

        private float vibrationSpeedCoef;
        [AppliedWithChunk<Chunk090F1001>]
        [AppliedWithChunk<Chunk090F1009>]
        [AppliedWithChunk<Chunk090F100E>]
        public float VibrationSpeedCoef { get => vibrationSpeedCoef; set => vibrationSpeedCoef = value; }

        private float vibrationMax;
        [AppliedWithChunk<Chunk090F1001>]
        [AppliedWithChunk<Chunk090F1009>]
        [AppliedWithChunk<Chunk090F100E>]
        public float VibrationMax { get => vibrationMax; set => vibrationMax = value; }

        private CPlugBitmap? materialHeightDetailBitmap;
        [AppliedWithChunk<Chunk090F1004>]
        public CPlugBitmap? MaterialHeightDetailBitmap { get => materialHeightDetailBitmapFile?.GetNode(ref materialHeightDetailBitmap) ?? materialHeightDetailBitmap; set => materialHeightDetailBitmap = value; }
        private Components.GbxRefTableFile? materialHeightDetailBitmapFile;
        public Components.GbxRefTableFile? MaterialHeightDetailBitmapFile { get => materialHeightDetailBitmapFile; set => materialHeightDetailBitmapFile = value; }
        public CPlugBitmap? GetMaterialHeightDetailBitmap(GbxReadSettings settings = default, bool exceptions = false) => materialHeightDetailBitmapFile?.GetNode(ref materialHeightDetailBitmap, settings, exceptions) ?? materialHeightDetailBitmap;

        private Vec2 materialHeightDetailScale;
        [AppliedWithChunk<Chunk090F1004>]
        public Vec2 MaterialHeightDetailScale { get => materialHeightDetailScale; set => materialHeightDetailScale = value; }

        private float speed;
        [AppliedWithChunk<Chunk090F1005>]
        public float Speed { get => speed; set => speed = value; }

        private float grip;
        [AppliedWithChunk<Chunk090F1005>]
        public float Grip { get => grip; set => grip = value; }

        private float accelerationCoef;
        [AppliedWithChunk<Chunk090F1005>]
        public float AccelerationCoef { get => accelerationCoef; set => accelerationCoef = value; }

        private float brakeCoef;
        [AppliedWithChunk<Chunk090F1005>]
        public float BrakeCoef { get => brakeCoef; set => brakeCoef = value; }

        private CPlugFlockModel? trailManagerModel;
        [AppliedWithChunk<Chunk090F1006>]
        public CPlugFlockModel? TrailManagerModel { get => trailManagerModelFile?.GetNode(ref trailManagerModel) ?? trailManagerModel; set => trailManagerModel = value; }
        private Components.GbxRefTableFile? trailManagerModelFile;
        public Components.GbxRefTableFile? TrailManagerModelFile { get => trailManagerModelFile; set => trailManagerModelFile = value; }
        public CPlugFlockModel? GetTrailManagerModel(GbxReadSettings settings = default, bool exceptions = false) => trailManagerModelFile?.GetNode(ref trailManagerModel, settings, exceptions) ?? trailManagerModel;

        [Chunk(0x090F1001)]
        public partial class Chunk090F1001 : Chunk<CPlugVehicleMaterial>
        {
            public override uint Id => 0x090F1001;


            public override void ReadWrite(CPlugVehicleMaterial n, GbxReaderWriter rw)
            {
                rw.Byte(ref n.materialId);
                rw.Boolean(ref n.trailIsOnlyWhenSliding);
                rw.NodeRef<CPlugShader>(ref n.trailShader);
                rw.Single(ref n.vibrationSpeedCoef);
                rw.Single(ref n.vibrationMax);
            }
        }

        [Chunk(0x090F1004)]
        public partial class Chunk090F1004 : Chunk<CPlugVehicleMaterial>
        {
            public override uint Id => 0x090F1004;


            public override void ReadWrite(CPlugVehicleMaterial n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugBitmap>(ref n.materialHeightDetailBitmap, ref n.materialHeightDetailBitmapFile);
                rw.Vec2(ref n.materialHeightDetailScale);
            }
        }

        [Chunk(0x090F1005)]
        public partial class Chunk090F1005 : Chunk<CPlugVehicleMaterial>
        {
            public override uint Id => 0x090F1005;


            public override void ReadWrite(CPlugVehicleMaterial n, GbxReaderWriter rw)
            {
                rw.Single(ref n.speed);
                rw.Single(ref n.grip);
                rw.Single(ref n.accelerationCoef);
                rw.Single(ref n.brakeCoef);
            }
        }

        [Chunk(0x090F1006)]
        public partial class Chunk090F1006 : Chunk<CPlugVehicleMaterial>
        {
            public override uint Id => 0x090F1006;


            public override void ReadWrite(CPlugVehicleMaterial n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugFlockModel>(ref n.trailManagerModel, ref n.trailManagerModelFile);
            }
        }

        [Chunk(0x090F1009)]
        public partial class Chunk090F1009 : Chunk<CPlugVehicleMaterial>
        {
            public override uint Id => 0x090F1009;

            public CMwNod? U01;
            public Components.GbxRefTableFile? U01File;
            public CPlugParticleEmitterModel? U02;
            public Components.GbxRefTableFile? U02File;
            public CPlugParticleEmitterModel? U03;
            public Components.GbxRefTableFile? U03File;
            public CPlugParticleEmitterModel? U04;
            public Components.GbxRefTableFile? U04File;
            public CPlugParticleEmitterModel? U05;
            public Components.GbxRefTableFile? U05File;

            public override void ReadWrite(CPlugVehicleMaterial n, GbxReaderWriter rw)
            {
                rw.Byte(ref n.materialId);
                rw.Single(ref n.vibrationSpeedCoef);
                rw.Single(ref n.vibrationMax);
                rw.Boolean(ref n.trailIsOnlyWhenSliding);
                rw.NodeRef<CMwNod>(ref U01, ref U01File);
                rw.NodeRef<CPlugParticleEmitterModel>(ref U02, ref U02File);
                rw.NodeRef<CPlugParticleEmitterModel>(ref U03, ref U03File);
                rw.NodeRef<CPlugParticleEmitterModel>(ref U04, ref U04File);
                rw.NodeRef<CPlugParticleEmitterModel>(ref U05, ref U05File);
            }
        }

        [Chunk(0x090F100A)]
        public partial class Chunk090F100A : Chunk<CPlugVehicleMaterial>
        {
            public override uint Id => 0x090F100A;

            public CPlugParticleEmitterModel? U01;
            public Components.GbxRefTableFile? U01File;

            public override void ReadWrite(CPlugVehicleMaterial n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugParticleEmitterModel>(ref U01, ref U01File);
            }
        }

        [Chunk(0x090F100B)]
        public partial class Chunk090F100B : Chunk<CPlugVehicleMaterial>
        {
            public override uint Id => 0x090F100B;

            public CPlugParticleEmitterModel? U01;
            public Components.GbxRefTableFile? U01File;

            public override void ReadWrite(CPlugVehicleMaterial n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugParticleEmitterModel>(ref U01, ref U01File);
            }
        }

        [Chunk(0x090F100C)]
        public partial class Chunk090F100C : Chunk<CPlugVehicleMaterial>
        {
            public override uint Id => 0x090F100C;

            public CPlugParticleEmitterModel? U01;
            public Components.GbxRefTableFile? U01File;

            public override void ReadWrite(CPlugVehicleMaterial n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugParticleEmitterModel>(ref U01, ref U01File);
            }
        }

        [Chunk(0x090F100D)]
        public partial class Chunk090F100D : Chunk<CPlugVehicleMaterial>
        {
            public override uint Id => 0x090F100D;

            public CPlugParticleEmitterModel? U01;
            public Components.GbxRefTableFile? U01File;

            public override void ReadWrite(CPlugVehicleMaterial n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugParticleEmitterModel>(ref U01, ref U01File);
            }
        }

        [Chunk(0x090F100E)]
        public partial class Chunk090F100E : Chunk<CPlugVehicleMaterial>
        {
            public override uint Id => 0x090F100E;


            public override void ReadWrite(CPlugVehicleMaterial n, GbxReaderWriter rw)
            {
                rw.Byte(ref n.materialId);
                rw.Single(ref n.vibrationSpeedCoef);
                rw.Single(ref n.vibrationMax);
            }
        }

        [Chunk(0x090F100F)]
        public partial class Chunk090F100F : Chunk<CPlugVehicleMaterial>
        {
            public override uint Id => 0x090F100F;

            public float U01;
            public float U02;

            public override void ReadWrite(CPlugVehicleMaterial n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x090F1010)]
        public partial class Chunk090F1010 : Chunk<CPlugVehicleMaterial>, IVersionable
        {
            public override uint Id => 0x090F1010;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public byte U05;
            public float U06;
            public float U07;
            public float U08;
            public float U09;
            public float U10;
            public float U11;
            public float U12;
            public float U13;
            public float U14;
            public float U15;
            public float U16;
            public bool U17;
            public Vec2 U18;
            public float U19;
            public float U20;
            public float U21;
            public float U22;
            public Keys? U23;
            public Keys? U24;
            public float U25;
            public Keys? U26;
            public Keys? U27;
            public float U28;
            public float U29;
            public float U30;
            public Keys? U31;
            public int U32;

            public override void ReadWrite(CPlugVehicleMaterial n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Byte(ref U05);
                if (Version == 1)
                {
                    rw.Single(ref U06);
                    rw.Single(ref U07);
                }
                if (Version >= 7)
                {
                    rw.Single(ref U08);
                    rw.Single(ref U09);
                }
                if (Version >= 1)
                {
                    rw.Single(ref U10);
                    rw.Single(ref U11);
                    rw.Single(ref U12);
                }
                if (Version >= 2)
                {
                    rw.Single(ref U13);
                }
                if (Version >= 3)
                {
                    rw.Single(ref U14);
                    rw.Single(ref U15);
                    rw.Single(ref U16);
                }
                if (Version >= 4)
                {
                    rw.Boolean(ref U17);
                    rw.Vec2(ref U18);
                }
                if (Version >= 5)
                {
                    rw.Single(ref U19);
                }
                if (Version >= 6)
                {
                    rw.Single(ref U20);
                }
                if (Version >= 8)
                {
                    rw.Single(ref U21);
                    if (Version <= 13)
                    {
                        rw.Single(ref U22);
                    }
                }
                if (Version >= 9)
                {
                    rw.ReadableWritable<Keys>(ref U23, version: Version - 12);
                }
                if (Version >= 10)
                {
                    rw.ReadableWritable<Keys>(ref U24, version: Version - 12);
                }
                if (Version >= 11)
                {
                    rw.Single(ref U25);
                }
                if (Version >= 13)
                {
                    rw.ReadableWritable<Keys>(ref U26, version: Version - 12);
                    rw.ReadableWritable<Keys>(ref U27, version: Version - 12);
                    rw.Single(ref U28);
                    rw.Single(ref U29);
                    rw.Single(ref U30);
                }
                if (Version >= 14)
                {
                    rw.ReadableWritable<Keys>(ref U31, version: Version - 12);
                    rw.Int32(ref U32);
                }
            }
        }

        public sealed partial class Keys : IReadableWritable
        {
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090F1001 => new Chunk090F1001(),
            0x090F1004 => new Chunk090F1004(),
            0x090F1005 => new Chunk090F1005(),
            0x090F1006 => new Chunk090F1006(),
            0x090F1009 => new Chunk090F1009(),
            0x090F100A => new Chunk090F100A(),
            0x090F100B => new Chunk090F100B(),
            0x090F100C => new Chunk090F100C(),
            0x090F100D => new Chunk090F100D(),
            0x090F100E => new Chunk090F100E(),
            0x090F100F => new Chunk090F100F(),
            0x090F1010 => new Chunk090F1010(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090F5000)]
    public partial class CPlugFxHdrScales_Tech3 : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090F5000;

        [Chunk(0x090F5000)]
        public partial class Chunk090F5000 : Chunk<CPlugFxHdrScales_Tech3>, IVersionable
        {
            public override uint Id => 0x090F5000;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;

            public override void ReadWrite(CPlugFxHdrScales_Tech3 n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                if (Version >= 1)
                {
                    rw.Single(ref U02);
                }
                rw.Single(ref U03);
                rw.Single(ref U04);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090F5000 => new Chunk090F5000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0901A000)]
    public partial class CPlugSound : CPlugAudio, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0901A000;

        private CMwNod? plugFile;
        [AppliedWithChunk<Chunk0901A000>]
        public CMwNod? PlugFile { get => plugFileFile?.GetNode(ref plugFile) ?? plugFile; set => plugFile = value; }
        private Components.GbxRefTableFile? plugFileFile;
        public Components.GbxRefTableFile? PlugFileFile { get => plugFileFile; set => plugFileFile = value; }
        public CMwNod? GetPlugFile(GbxReadSettings settings = default, bool exceptions = false) => plugFileFile?.GetNode(ref plugFile, settings, exceptions) ?? plugFile;

        private EMode mode;
        [AppliedWithChunk<Chunk0901A009>]
        [AppliedWithChunk<Chunk0901A00D>]
        [AppliedWithChunk<Chunk0901A00E>]
        public EMode Mode { get => mode; set => mode = value; }

        private float volume;
        [AppliedWithChunk<Chunk0901A009>]
        [AppliedWithChunk<Chunk0901A00D>]
        public float Volume { get => volume; set => volume = value; }

        private bool isLooping;
        [AppliedWithChunk<Chunk0901A009>]
        [AppliedWithChunk<Chunk0901A00D>]
        [AppliedWithChunk<Chunk0901A00E>]
        public bool IsLooping { get => isLooping; set => isLooping = value; }

        private bool isContinuous;
        [AppliedWithChunk<Chunk0901A009>]
        [AppliedWithChunk<Chunk0901A00D>]
        [AppliedWithChunk<Chunk0901A00E>]
        public bool IsContinuous { get => isContinuous; set => isContinuous = value; }

        private float priority;
        [AppliedWithChunk<Chunk0901A009>]
        [AppliedWithChunk<Chunk0901A00D>]
        [AppliedWithChunk<Chunk0901A00E>]
        public float Priority { get => priority; set => priority = value; }

        private ESoundKind soundKind;
        [AppliedWithChunk<Chunk0901A00B>]
        [AppliedWithChunk<Chunk0901A011>]
        public ESoundKind SoundKind { get => soundKind; set => soundKind = value; }

        private int insideConeAngle;
        [AppliedWithChunk<Chunk0901A00B>]
        [AppliedWithChunk<Chunk0901A011>]
        public int InsideConeAngle { get => insideConeAngle; set => insideConeAngle = value; }

        private int outsideConeAngle;
        [AppliedWithChunk<Chunk0901A00B>]
        [AppliedWithChunk<Chunk0901A011>]
        public int OutsideConeAngle { get => outsideConeAngle; set => outsideConeAngle = value; }

        private float coneOutsideAttenuation;
        [AppliedWithChunk<Chunk0901A00B>]
        [AppliedWithChunk<Chunk0901A011>]
        public float ConeOutsideAttenuation { get => coneOutsideAttenuation; set => coneOutsideAttenuation = value; }

        private float coneOutsideAttenuationHF;
        [AppliedWithChunk<Chunk0901A00B>]
        public float ConeOutsideAttenuationHF { get => coneOutsideAttenuationHF; set => coneOutsideAttenuationHF = value; }

        private float refDistance;
        [AppliedWithChunk<Chunk0901A00C>]
        [AppliedWithChunk<Chunk0901A00F>]
        public float RefDistance { get => refDistance; set => refDistance = value; }

        private float maxDistanceOmni;
        [AppliedWithChunk<Chunk0901A00C>]
        public float MaxDistanceOmni { get => maxDistanceOmni; set => maxDistanceOmni = value; }

        private bool enableDoppler;
        [AppliedWithChunk<Chunk0901A00C>]
        [AppliedWithChunk<Chunk0901A00F>]
        public bool EnableDoppler { get => enableDoppler; set => enableDoppler = value; }

        private float volumeAttenuationDirect;
        [AppliedWithChunk<Chunk0901A00C>]
        public float VolumeAttenuationDirect { get => volumeAttenuationDirect; set => volumeAttenuationDirect = value; }

        private float volumeAttenuationDirectHF;
        [AppliedWithChunk<Chunk0901A00C>]
        public float VolumeAttenuationDirectHF { get => volumeAttenuationDirectHF; set => volumeAttenuationDirectHF = value; }

        private float volumeAttenuationRoom;
        [AppliedWithChunk<Chunk0901A00C>]
        public float VolumeAttenuationRoom { get => volumeAttenuationRoom; set => volumeAttenuationRoom = value; }

        private float volumeAttenuationRoomHF;
        [AppliedWithChunk<Chunk0901A00C>]
        public float VolumeAttenuationRoomHF { get => volumeAttenuationRoomHF; set => volumeAttenuationRoomHF = value; }

        private float dopplerFactor;
        [AppliedWithChunk<Chunk0901A00C>]
        [AppliedWithChunk<Chunk0901A00F>]
        public float DopplerFactor { get => dopplerFactor; set => dopplerFactor = value; }

        private float rolloffFactor;
        [AppliedWithChunk<Chunk0901A00C>]
        [AppliedWithChunk<Chunk0901A00F>]
        public float RolloffFactor { get => rolloffFactor; set => rolloffFactor = value; }

        private float roomRolloffFactor;
        [AppliedWithChunk<Chunk0901A00C>]
        [AppliedWithChunk<Chunk0901A00F>]
        public float RoomRolloffFactor { get => roomRolloffFactor; set => roomRolloffFactor = value; }

        private float airAbsorptionFactor;
        [AppliedWithChunk<Chunk0901A00C>]
        [AppliedWithChunk<Chunk0901A00F>]
        public float AirAbsorptionFactor { get => airAbsorptionFactor; set => airAbsorptionFactor = value; }

        private bool useLowPassFilter;
        [AppliedWithChunk<Chunk0901A00E>]
        public bool UseLowPassFilter { get => useLowPassFilter; set => useLowPassFilter = value; }

        private int maxDuplicates;
        [AppliedWithChunk<Chunk0901A00E>]
        public int MaxDuplicates { get => maxDuplicates; set => maxDuplicates = value; }

        private int balanceGroup;
        [AppliedWithChunk<Chunk0901A00E>]
        public int BalanceGroup { get => balanceGroup; set => balanceGroup = value; }

        private int duplicatesIntervalMin;
        [AppliedWithChunk<Chunk0901A00E>]
        public int DuplicatesIntervalMin { get => duplicatesIntervalMin; set => duplicatesIntervalMin = value; }

        private float fadeStopDuration;
        [AppliedWithChunk<Chunk0901A00E>]
        public float FadeStopDuration { get => fadeStopDuration; set => fadeStopDuration = value; }

        private float pitch;
        [AppliedWithChunk<Chunk0901A00E>]
        public float Pitch { get => pitch; set => pitch = value; }

        private float fadePlayDuration;
        [AppliedWithChunk<Chunk0901A00E>]
        public float FadePlayDuration { get => fadePlayDuration; set => fadePlayDuration = value; }

        private string? groupDuplicate;
        [AppliedWithChunk<Chunk0901A00E>]
        public string? GroupDuplicate { get => groupDuplicate; set => groupDuplicate = value; }

        private float maxDistance;
        [AppliedWithChunk<Chunk0901A00F>]
        public float MaxDistance { get => maxDistance; set => maxDistance = value; }

        private CFuncKeysReal? volumeFromDistance;
        [AppliedWithChunk<Chunk0901A00F>]
        public CFuncKeysReal? VolumeFromDistance { get => volumeFromDistance; set => volumeFromDistance = value; }

        private int roomFxSend;
        [AppliedWithChunk<Chunk0901A00F>]
        public int RoomFxSend { get => roomFxSend; set => roomFxSend = value; }

        private int pitchFromDistMode;
        [AppliedWithChunk<Chunk0901A00F>]
        public int PitchFromDistMode { get => pitchFromDistMode; set => pitchFromDistMode = value; }

        private int ignoreSourceProperties;
        [AppliedWithChunk<Chunk0901A00F>]
        public int IgnoreSourceProperties { get => ignoreSourceProperties; set => ignoreSourceProperties = value; }

        private CFuncKeysReal? pitchFromDistance;
        [AppliedWithChunk<Chunk0901A00F>]
        public CFuncKeysReal? PitchFromDistance { get => pitchFromDistance; set => pitchFromDistance = value; }

        private CFuncKeysReal? volumeFormSpeedKmh;
        [AppliedWithChunk<Chunk0901A00F>]
        public CFuncKeysReal? VolumeFormSpeedKmh { get => volumeFormSpeedKmh; set => volumeFormSpeedKmh = value; }

        private float radius;
        [AppliedWithChunk<Chunk0901A00F>]
        public float Radius { get => radius; set => radius = value; }

        private float panAngleDeg;
        [AppliedWithChunk<Chunk0901A00F>]
        public float PanAngleDeg { get => panAngleDeg; set => panAngleDeg = value; }

        private CPlugSound? backingSound;
        [AppliedWithChunk<Chunk0901A012>]
        public CPlugSound? BackingSound { get => backingSoundFile?.GetNode(ref backingSound) ?? backingSound; set => backingSound = value; }
        private Components.GbxRefTableFile? backingSoundFile;
        public Components.GbxRefTableFile? BackingSoundFile { get => backingSoundFile; set => backingSoundFile = value; }
        public CPlugSound? GetBackingSound(GbxReadSettings settings = default, bool exceptions = false) => backingSoundFile?.GetNode(ref backingSound, settings, exceptions) ?? backingSound;

        private CPlugSound? focusedSound;
        [AppliedWithChunk<Chunk0901A013>]
        public CPlugSound? FocusedSound { get => focusedSoundFile?.GetNode(ref focusedSound) ?? focusedSound; set => focusedSound = value; }
        private Components.GbxRefTableFile? focusedSoundFile;
        public Components.GbxRefTableFile? FocusedSoundFile { get => focusedSoundFile; set => focusedSoundFile = value; }
        public CPlugSound? GetFocusedSound(GbxReadSettings settings = default, bool exceptions = false) => focusedSoundFile?.GetNode(ref focusedSound, settings, exceptions) ?? focusedSound;

        [Chunk(0x0901A000)]
        public partial class Chunk0901A000 : Chunk<CPlugSound>
        {
            public override uint Id => 0x0901A000;


            public override void ReadWrite(CPlugSound n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref n.plugFile, ref n.plugFileFile); // CPlugFileSnd
            }
        }

        [Chunk(0x0901A002)]
        public partial class Chunk0901A002 : Chunk<CPlugSound>
        {
            public override uint Id => 0x0901A002;

            public string? U01;

            public override void ReadWrite(CPlugSound n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        [Chunk(0x0901A009)]
        public partial class Chunk0901A009 : Chunk<CPlugSound>
        {
            public override uint Id => 0x0901A009;


            public override void ReadWrite(CPlugSound n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EMode>(ref n.mode);
                rw.Single(ref n.volume);
                rw.Boolean(ref n.isLooping);
                rw.Boolean(ref n.isContinuous);
                rw.Single(ref n.priority);
            }
        }

        [Chunk(0x0901A00B)]
        public partial class Chunk0901A00B : Chunk<CPlugSound>
        {
            public override uint Id => 0x0901A00B;


            public override void ReadWrite(CPlugSound n, GbxReaderWriter rw)
            {
                rw.EnumInt32<ESoundKind>(ref n.soundKind);
                rw.Int32(ref n.insideConeAngle);
                rw.Int32(ref n.outsideConeAngle);
                rw.Single(ref n.coneOutsideAttenuation);
                rw.Single(ref n.coneOutsideAttenuationHF);
            }
        }

        [Chunk(0x0901A00C)]
        public partial class Chunk0901A00C : Chunk<CPlugSound>
        {
            public override uint Id => 0x0901A00C;


            public override void ReadWrite(CPlugSound n, GbxReaderWriter rw)
            {
                rw.Single(ref n.refDistance);
                rw.Single(ref n.maxDistanceOmni);
                rw.Boolean(ref n.enableDoppler);
                rw.Single(ref n.volumeAttenuationDirect);
                rw.Single(ref n.volumeAttenuationDirectHF);
                rw.Single(ref n.volumeAttenuationRoom);
                rw.Single(ref n.volumeAttenuationRoomHF);
                rw.Single(ref n.dopplerFactor);
                rw.Single(ref n.rolloffFactor);
                rw.Single(ref n.roomRolloffFactor);
                rw.Single(ref n.airAbsorptionFactor);
            }
        }

        [Chunk(0x0901A00D)]
        public partial class Chunk0901A00D : Chunk<CPlugSound>
        {
            public override uint Id => 0x0901A00D;


            public override void ReadWrite(CPlugSound n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EMode>(ref n.mode);
                rw.Single(ref n.volume);
                rw.Boolean(ref n.isLooping);
                rw.Boolean(ref n.isContinuous);
                rw.Single(ref n.priority);
            }
        }

        [Chunk(0x0901A00E)]
        public partial class Chunk0901A00E : Chunk<CPlugSound>, IVersionable
        {
            public override uint Id => 0x0901A00E;

            public int Version { get; set; }

            public float U01;

            public override void ReadWrite(CPlugSound n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.EnumInt32<EMode>(ref n.mode);
                rw.Single(ref U01);
                rw.Boolean(ref n.isLooping);
                rw.Boolean(ref n.isContinuous);
                rw.Single(ref n.priority);
                if (Version >= 1)
                {
                    rw.Boolean(ref n.useLowPassFilter);
                    if (Version >= 2)
                    {
                        rw.Int32(ref n.maxDuplicates);
                        if (Version >= 3)
                        {
                            rw.Int32(ref n.balanceGroup);
                            if (Version >= 4)
                            {
                                rw.Int32(ref n.duplicatesIntervalMin);
                                if (Version >= 5)
                                {
                                    rw.Single(ref n.fadeStopDuration);
                                    if (Version >= 6)
                                    {
                                        rw.Single(ref n.pitch);
                                        if (Version >= 7)
                                        {
                                            rw.Single(ref n.fadePlayDuration);
                                            if (Version >= 9)
                                            {
                                                rw.Id(ref n.groupDuplicate);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x0901A00F)]
        public partial class Chunk0901A00F : Chunk<CPlugSound>, IVersionable
        {
            public override uint Id => 0x0901A00F;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;

            public override void ReadWrite(CPlugSound n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref n.refDistance);
                rw.Single(ref n.maxDistance);
                rw.Boolean(ref n.enableDoppler);
                rw.Single(ref n.dopplerFactor);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                if (Version >= 1)
                {
                    rw.Single(ref n.rolloffFactor);
                    if (Version >= 2)
                    {
                        rw.NodeRef<CFuncKeysReal>(ref n.volumeFromDistance);
                        if (Version >= 3)
                        {
                            rw.Int32(ref n.roomFxSend);
                            if (Version >= 4)
                            {
                                rw.Single(ref n.roomRolloffFactor);
                                rw.Single(ref n.airAbsorptionFactor);
                                if (Version >= 7)
                                {
                                    rw.Int32(ref n.pitchFromDistMode);
                                    rw.Int32(ref n.ignoreSourceProperties);
                                    if (Version >= 8)
                                    {
                                        rw.NodeRef<CFuncKeysReal>(ref n.pitchFromDistance);
                                        if (Version >= 9)
                                        {
                                            rw.NodeRef<CFuncKeysReal>(ref n.volumeFormSpeedKmh);
                                            if (Version >= 10)
                                            {
                                                rw.Single(ref n.radius);
                                                if (Version >= 11)
                                                {
                                                    rw.Single(ref n.panAngleDeg);
                                                    if (Version >= 12)
                                                    {
                                                        rw.Single(ref U07);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x0901A011)]
        public partial class Chunk0901A011 : Chunk<CPlugSound>, IVersionable
        {
            public override uint Id => 0x0901A011;

            public int Version { get; set; }


            public override void ReadWrite(CPlugSound n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.EnumInt32<ESoundKind>(ref n.soundKind);
                rw.Int32(ref n.insideConeAngle);
                rw.Int32(ref n.outsideConeAngle);
                rw.Single(ref n.coneOutsideAttenuation);
            }
        }

        [Chunk(0x0901A012)]
        public partial class Chunk0901A012 : Chunk<CPlugSound>, IVersionable
        {
            public override uint Id => 0x0901A012;

            public int Version { get; set; }


            public override void ReadWrite(CPlugSound n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugSound>(ref n.backingSound, ref n.backingSoundFile);
            }
        }

        [Chunk(0x0901A013)]
        public partial class Chunk0901A013 : Chunk<CPlugSound>, IVersionable
        {
            public override uint Id => 0x0901A013;

            public int Version { get; set; }


            public override void ReadWrite(CPlugSound n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugSound>(ref n.focusedSound, ref n.focusedSoundFile);
            }
        }

        public enum EMode
        {
            Direct,
            Direct_w__attenuation,
            Spatialised,
            Spatialised_Omni,
            ForceHard3d,
        }

        public enum ESoundKind
        {
            Point,
            Directional,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0901A000 => new Chunk0901A000(),
            0x0901A002 => new Chunk0901A002(),
            0x0901A009 => new Chunk0901A009(),
            0x0901A00B => new Chunk0901A00B(),
            0x0901A00C => new Chunk0901A00C(),
            0x0901A00D => new Chunk0901A00D(),
            0x0901A00E => new Chunk0901A00E(),
            0x0901A00F => new Chunk0901A00F(),
            0x0901A011 => new Chunk0901A011(),
            0x0901A012 => new Chunk0901A012(),
            0x0901A013 => new Chunk0901A013(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090F6000)]
    public partial class CPlugVehicleCameraRace2Model : CPlugCamControlModel, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090F6000;

        [Chunk(0x090F6000)]
        public partial class Chunk090F6000 : Chunk<CPlugVehicleCameraRace2Model>
        {
            public override uint Id => 0x090F6000;

            public float U01;
            public int U02;
            public int U03;
            public float U04;
            public int U05;
            public int U06;
            public float U07;
            public int U08;
            public int U09;
            public float U10;
            public int U11;
            public int U12;
            public float U13;
            public int U14;
            public int U15;
            public float U16;
            public int U17;
            public int U18;
            public float U19;
            public int U20;
            public int U21;
            public float U22;
            public int U23;
            public int U24;
            public float U25;
            public int U26;
            public int U27;
            public float U28;
            public int U29;
            public int U30;
            public float U31;
            public int U32;
            public int U33;
            public float U34;
            public int U35;
            public int U36;
            public float U37;
            public int U38;
            public int U39;
            public float U40;
            public int U41;
            public int U42;
            public float U43;
            public int U44;
            public int U45;
            public float U46;
            public float U47;
            public int U48;
            public int U49;
            public int U50;
            public int U51;
            public int U52;
            public int U53;
            public float U54;
            public float U55;
            public CFuncKeysReal? U56;
            public CFuncKeysReal? U57;
            public CFuncKeysReal? U58;
            public float U59;
            public float U60;
            public float U61;
            public float U62;

            public override void ReadWrite(CPlugVehicleCameraRace2Model n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Single(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
                rw.Single(ref U07);
                rw.Int32(ref U08);
                rw.Int32(ref U09);
                rw.Single(ref U10);
                rw.Int32(ref U11);
                rw.Int32(ref U12);
                rw.Single(ref U13);
                rw.Int32(ref U14);
                rw.Int32(ref U15);
                rw.Single(ref U16);
                rw.Int32(ref U17);
                rw.Int32(ref U18);
                rw.Single(ref U19);
                rw.Int32(ref U20);
                rw.Int32(ref U21);
                rw.Single(ref U22);
                rw.Int32(ref U23);
                rw.Int32(ref U24);
                rw.Single(ref U25);
                rw.Int32(ref U26);
                rw.Int32(ref U27);
                rw.Single(ref U28);
                rw.Int32(ref U29);
                rw.Int32(ref U30);
                rw.Single(ref U31);
                rw.Int32(ref U32);
                rw.Int32(ref U33);
                rw.Single(ref U34);
                rw.Int32(ref U35);
                rw.Int32(ref U36);
                rw.Single(ref U37);
                rw.Int32(ref U38);
                rw.Int32(ref U39);
                rw.Single(ref U40);
                rw.Int32(ref U41);
                rw.Int32(ref U42);
                rw.Single(ref U43);
                rw.Int32(ref U44);
                rw.Int32(ref U45);
                rw.Single(ref U46);
                rw.Single(ref U47);
                rw.Int32(ref U48);
                rw.Int32(ref U49);
                rw.Int32(ref U50);
                rw.Int32(ref U51);
                rw.Int32(ref U52);
                rw.Int32(ref U53);
                rw.Single(ref U54);
                rw.Single(ref U55);
                rw.NodeRef<CFuncKeysReal>(ref U56);
                rw.NodeRef<CFuncKeysReal>(ref U57);
                rw.NodeRef<CFuncKeysReal>(ref U58);
                rw.Single(ref U59);
                rw.Single(ref U60);
                rw.Single(ref U61);
                rw.Single(ref U62);
            }
        }

        [Chunk(0x090F6001)]
        public partial class Chunk090F6001 : Chunk<CPlugVehicleCameraRace2Model>
        {
            public override uint Id => 0x090F6001;

            public bool U01;

            public override void ReadWrite(CPlugVehicleCameraRace2Model n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x090F6002)]
        public partial class Chunk090F6002 : Chunk<CPlugVehicleCameraRace2Model>, IVersionable
        {
            public override uint Id => 0x090F6002;

            public int Version { get; set; }

            public string? U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public int U08;
            public int U09;
            public float U10;
            public int U11;
            public int U12;

            public override void ReadWrite(CPlugVehicleCameraRace2Model n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Id(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                if (Version >= 2)
                {
                    rw.Single(ref U07);
                    rw.Int32(ref U08);
                    rw.Int32(ref U09);
                    rw.Single(ref U10);
                    rw.Int32(ref U11);
                    rw.Int32(ref U12);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090F6000 => new Chunk090F6000(),
            0x090F6001 => new Chunk090F6001(),
            0x090F6002 => new Chunk090F6002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090AC000)]
    public partial class CPlugSpriteParam : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090AC000;

        private Vec3 globalDirection;
        [AppliedWithChunk<Chunk090AC000>]
        [AppliedWithChunk<Chunk090AC001>]
        public Vec3 GlobalDirection { get => globalDirection; set => globalDirection = value; }

        private Vec2 pivotPoint;
        [AppliedWithChunk<Chunk090AC000>]
        [AppliedWithChunk<Chunk090AC001>]
        public Vec2 PivotPoint { get => pivotPoint; set => pivotPoint = value; }

        private float globalDirTiltFactor;
        [AppliedWithChunk<Chunk090AC000>]
        [AppliedWithChunk<Chunk090AC001>]
        public float GlobalDirTiltFactor { get => globalDirTiltFactor; set => globalDirTiltFactor = value; }

        private float textureHeightInWorld;
        [AppliedWithChunk<Chunk090AC001>]
        public float TextureHeightInWorld { get => textureHeightInWorld; set => textureHeightInWorld = value; }

        private float? visibleMaxDistAtFov90;
        [AppliedWithChunk<Chunk090AC001>]
        public float? VisibleMaxDistAtFov90 { get => visibleMaxDistAtFov90; set => visibleMaxDistAtFov90 = value; }

        private float? visibleMinScreenHeight01;
        [AppliedWithChunk<Chunk090AC001>]
        public float? VisibleMinScreenHeight01 { get => visibleMinScreenHeight01; set => visibleMinScreenHeight01 = value; }

        [Chunk(0x090AC000)]
        public partial class Chunk090AC000 : Chunk<CPlugSpriteParam>
        {
            public override uint Id => 0x090AC000;

            public uint U01;

            public override void ReadWrite(CPlugSpriteParam n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
                rw.Vec3(ref n.globalDirection);
                rw.Vec2(ref n.pivotPoint);
                rw.Single(ref n.globalDirTiltFactor);
            }
        }

        [Chunk(0x090AC001)]
        public partial class Chunk090AC001 : Chunk090AC000, IVersionable
        {
            public override uint Id => 0x090AC001;

            public int Version { get; set; }


            public override void ReadWrite(CPlugSpriteParam n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                base.ReadWrite(n, rw);
                rw.Single(ref n.textureHeightInWorld);
                if (Version >= 1)
                {
                    rw.Single(ref n.visibleMaxDistAtFov90);
                    rw.Single(ref n.visibleMinScreenHeight01);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090AC000 => new Chunk090AC000(),
            0x090AC001 => new Chunk090AC001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090F7000)]
    public partial class CPlugVehicleCameraInternalModel : CPlugCamControlModel, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090F7000;

        private string? name;
        [AppliedWithChunk<Chunk090F7000>]
        public string? Name { get => name; set => name = value; }

        private Vec3 relativePos;
        [AppliedWithChunk<Chunk090F7000>]
        public Vec3 RelativePos { get => relativePos; set => relativePos = value; }

        private float? fov;
        [AppliedWithChunk<Chunk090F7000>]
        public float? Fov { get => fov; set => fov = value; }

        private bool isFirstPerson;
        [AppliedWithChunk<Chunk090F7000>]
        public bool IsFirstPerson { get => isFirstPerson; set => isFirstPerson = value; }

        private Vec3 pitchYawRoll;
        [AppliedWithChunk<Chunk090F7000>]
        public Vec3 PitchYawRoll { get => pitchYawRoll; set => pitchYawRoll = value; }

        private bool camBlendEnabled;
        [AppliedWithChunk<Chunk090F7000>]
        public bool CamBlendEnabled { get => camBlendEnabled; set => camBlendEnabled = value; }

        private float pilotHeadCoef;
        [AppliedWithChunk<Chunk090F7000>]
        public float PilotHeadCoef { get => pilotHeadCoef; set => pilotHeadCoef = value; }

        private float bulletTimeFovSmoothDelta_m_Delta;
        [AppliedWithChunk<Chunk090F7000>]
        public float BulletTimeFovSmoothDelta_m_Delta { get => bulletTimeFovSmoothDelta_m_Delta; set => bulletTimeFovSmoothDelta_m_Delta = value; }

        private int bulletTimeFovSmoothDelta_m_TimeDown;
        [AppliedWithChunk<Chunk090F7000>]
        public int BulletTimeFovSmoothDelta_m_TimeDown { get => bulletTimeFovSmoothDelta_m_TimeDown; set => bulletTimeFovSmoothDelta_m_TimeDown = value; }

        private int bulletTimeFovSmoothDelta_m_TimeUp;
        [AppliedWithChunk<Chunk090F7000>]
        public int BulletTimeFovSmoothDelta_m_TimeUp { get => bulletTimeFovSmoothDelta_m_TimeUp; set => bulletTimeFovSmoothDelta_m_TimeUp = value; }

        private float superBulletTimeFovSmoothMultiplier;
        [AppliedWithChunk<Chunk090F7000>]
        public float SuperBulletTimeFovSmoothMultiplier { get => superBulletTimeFovSmoothMultiplier; set => superBulletTimeFovSmoothMultiplier = value; }

        private int superBulletTimeFovSmoothMultiplier_m_TimeUp;
        [AppliedWithChunk<Chunk090F7000>]
        public int SuperBulletTimeFovSmoothMultiplier_m_TimeUp { get => superBulletTimeFovSmoothMultiplier_m_TimeUp; set => superBulletTimeFovSmoothMultiplier_m_TimeUp = value; }

        private int superBulletTimeFovSmoothMultiplier_m_TimeDown;
        [AppliedWithChunk<Chunk090F7000>]
        public int SuperBulletTimeFovSmoothMultiplier_m_TimeDown { get => superBulletTimeFovSmoothMultiplier_m_TimeDown; set => superBulletTimeFovSmoothMultiplier_m_TimeDown = value; }

        [Chunk(0x090F7000)]
        public partial class Chunk090F7000 : Chunk<CPlugVehicleCameraInternalModel>, IVersionable
        {
            public override uint Id => 0x090F7000;

            public int Version { get; set; }

            public Vec3 U01;

            public override void ReadWrite(CPlugVehicleCameraInternalModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Id(ref n.name);
                if (Version >= 2)
                {
                    rw.Vec3(ref n.relativePos);
                    rw.Single(ref n.fov);
                    if (Version >= 3)
                    {
                        rw.Vec3(ref U01); // U01 = RelativePos in v2-
                    }
                }
                if (Version >= 4)
                {
                    rw.Boolean(ref n.isFirstPerson);
                    rw.Vec3(ref n.pitchYawRoll);
                    if (Version >= 5)
                    {
                        rw.Boolean(ref n.camBlendEnabled);
                        if (Version >= 6)
                        {
                            rw.Single(ref n.pilotHeadCoef);
                            if (Version >= 7)
                            {
                                rw.Single(ref n.bulletTimeFovSmoothDelta_m_Delta);
                                rw.Int32(ref n.bulletTimeFovSmoothDelta_m_TimeDown);
                                rw.Int32(ref n.bulletTimeFovSmoothDelta_m_TimeUp);
                                if (Version >= 8)
                                {
                                    rw.Single(ref n.superBulletTimeFovSmoothMultiplier);
                                    rw.Int32(ref n.superBulletTimeFovSmoothMultiplier_m_TimeUp);
                                    rw.Int32(ref n.superBulletTimeFovSmoothMultiplier_m_TimeDown);
                                }
                            }
                        }
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090F7000 => new Chunk090F7000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09004000)]
    public partial class CPlugShaderGeneric : CPlugShader, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09004000;

        [Chunk(0x09004001)]
        public partial class Chunk09004001 : Chunk<CPlugShaderGeneric>
        {
            public override uint Id => 0x09004001;

            public byte[]? U01;

            public override void ReadWrite(CPlugShaderGeneric n, GbxReaderWriter rw)
            {
                rw.Data(ref U01!, 88);
            }
        }

        [Chunk(0x09004002)]
        public partial class Chunk09004002 : Chunk<CPlugShaderGeneric>
        {
            public override uint Id => 0x09004002;

            public byte[]? U01;

            public override void ReadWrite(CPlugShaderGeneric n, GbxReaderWriter rw)
            {
                rw.Data(ref U01!, 88);
            }
        }

        [Chunk(0x09004003)]
        public partial class Chunk09004003 : Chunk<CPlugShaderGeneric>
        {
            public override uint Id => 0x09004003;

            public byte[]? U01;

            public override void ReadWrite(CPlugShaderGeneric n, GbxReaderWriter rw)
            {
                rw.Data(ref U01!, 88);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09004001 => new Chunk09004001(),
            0x09004002 => new Chunk09004002(),
            0x09004003 => new Chunk09004003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09178000)]
    public partial class NPlugTrigger_SWaypoint : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x09178000;

        private EGameItemWaypointType type;
        public EGameItemWaypointType Type { get => type; set => type = value; }

        private CPlugSurface? triggerShape;
        public CPlugSurface? TriggerShape { get => triggerShapeFile?.GetNode(ref triggerShape) ?? triggerShape; set => triggerShape = value; }
        private Components.GbxRefTableFile? triggerShapeFile;
        public Components.GbxRefTableFile? TriggerShapeFile { get => triggerShapeFile; set => triggerShapeFile = value; }
        public CPlugSurface? GetTriggerShape(GbxReadSettings settings = default, bool exceptions = false) => triggerShapeFile?.GetNode(ref triggerShape, settings, exceptions) ?? triggerShape;

        private bool noRespawn;
        public bool NoRespawn { get => noRespawn; set => noRespawn = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.VersionInt32(this);
            rw.EnumInt32<EGameItemWaypointType>(ref type);
            rw.NodeRef<CPlugSurface>(ref triggerShape, ref triggerShapeFile);
            rw.Boolean(ref noRespawn);
        }

        public enum EGameItemWaypointType
        {
            Start,
            Finish,
            Checkpoint,
            None,
            StartFinish,
            Dispenser,
        }
    }

    [Class(0x09084000)]
    public partial class CPlugFileZip : CPlugFileFidContainer, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09084000;
    }

    [Class(0x09035000)]
    public partial class CPlugFileFidContainer : CPlugFile, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09035000;
    }

    [Class(0x0917A000)]
    public partial class CPlugSpawnModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0917A000;

        private Iso4 loc;
        [AppliedWithChunk<Chunk0917A000>]
        public Iso4 Loc { get => loc; set => loc = value; }

        private float torqueX;
        [AppliedWithChunk<Chunk0917A000>]
        public float TorqueX { get => torqueX; set => torqueX = value; }

        private TimeInt32 torqueDuration;
        [AppliedWithChunk<Chunk0917A000>]
        public TimeInt32 TorqueDuration { get => torqueDuration; set => torqueDuration = value; }

        private Vec3 defaultGravitySpawn;
        [AppliedWithChunk<Chunk0917A000>]
        public Vec3 DefaultGravitySpawn { get => defaultGravitySpawn; set => defaultGravitySpawn = value; }

        [Chunk(0x0917A000)]
        public partial class Chunk0917A000 : Chunk<CPlugSpawnModel>, IVersionable
        {
            public override uint Id => 0x0917A000;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CPlugSpawnModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Iso4(ref n.loc);
                rw.Single(ref n.torqueX);
                rw.TimeInt32(ref n.torqueDuration);
                rw.Vec3(ref n.defaultGravitySpawn);
                rw.Int32(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0917A000 => new Chunk0917A000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09010000)]
    public partial class CPlugVisualSprite : CPlugVisual3D, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09010000;

        private CPlugSpriteParam? spriteParam;
        [AppliedWithChunk<Chunk09010008>]
        public CPlugSpriteParam? SpriteParam { get => spriteParam; set => spriteParam = value; }

        [Chunk(0x09010005)]
        public partial class Chunk09010005 : Chunk<CPlugVisualSprite>
        {
            public override uint Id => 0x09010005;

            public int U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;

            public override void ReadWrite(CPlugVisualSprite n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
            }
        }

        [Chunk(0x09010006)]
        public partial class Chunk09010006 : Chunk<CPlugVisualSprite>
        {
            public override uint Id => 0x09010006;

            public short U01;
            public short U02;

            public override void ReadWrite(CPlugVisualSprite n, GbxReaderWriter rw)
            {
                rw.Int16(ref U01);
                rw.Int16(ref U02);
            }
        }

        [Chunk(0x09010008)]
        public partial class Chunk09010008 : Chunk<CPlugVisualSprite>
        {
            public override uint Id => 0x09010008;


            public override void ReadWrite(CPlugVisualSprite n, GbxReaderWriter rw)
            {
                rw.Node<CPlugSpriteParam>(ref n.spriteParam);
            }
        }

        [Chunk(0x09010009)]
        public partial class Chunk09010009 : Chunk<CPlugVisualSprite>
        {
            public override uint Id => 0x09010009;

            public Rect[]? U01;

            public override void ReadWrite(CPlugVisualSprite n, GbxReaderWriter rw)
            {
                rw.Array<Rect>(ref U01!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09010005 => new Chunk09010005(),
            0x09010006 => new Chunk09010006(),
            0x09010008 => new Chunk09010008(),
            0x09010009 => new Chunk09010009(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0912E000)]
    public partial class CPlugVehicleWheelPhyModel : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x0912E000;

        private bool isDriving;
        public bool IsDriving { get => isDriving; set => isDriving = value; }

        private bool isSteering;
        public bool IsSteering { get => isSteering; set => isSteering = value; }

        private string? wheelId;
        public string? WheelId { get => wheelId; set => wheelId = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.Boolean(ref isDriving);
            rw.Boolean(ref isSteering);
            rw.Id(ref wheelId);
        }
    }

    [Class(0x090E8000)]
    public partial class CPlugVehicleVisModelShared : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090E8000;

        private SimulationWheel[]? simulationWheels;
        [AppliedWithChunk<Chunk090E8005>]
        public SimulationWheel[]? SimulationWheels { get => simulationWheels; set => simulationWheels = value; }

        private CPlugVehicleMaterialGroup[]? vehicleMaterialGroups;
        [AppliedWithChunk<Chunk090E8012>]
        public CPlugVehicleMaterialGroup[]? VehicleMaterialGroups { get => vehicleMaterialGroups; set => vehicleMaterialGroups = value; }

        private CPlugVehicleVisEmitterModel[]? vehicleEmitters;
        [AppliedWithChunk<Chunk090E8014>]
        public CPlugVehicleVisEmitterModel[]? VehicleEmitters { get => vehicleEmitters; set => vehicleEmitters = value; }

        [Chunk(0x090E8005)]
        public partial class Chunk090E8005 : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E8005;


            public override void ReadWrite(CPlugVehicleVisModelShared n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<SimulationWheel>(ref n.simulationWheels!);
            }
        }

        [Chunk(0x090E8006)]
        public partial class Chunk090E8006 : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E8006;

        }

        [Chunk(0x090E8009)]
        public partial class Chunk090E8009 : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E8009;

        }

        [Chunk(0x090E800A)]
        public partial class Chunk090E800A : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E800A;

        }

        [Chunk(0x090E800C)]
        public partial class Chunk090E800C : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E800C;

        }

        [Chunk(0x090E800D)]
        public partial class Chunk090E800D : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E800D;

        }

        [Chunk(0x090E800F)]
        public partial class Chunk090E800F : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E800F;

        }

        [Chunk(0x090E8010)]
        public partial class Chunk090E8010 : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E8010;

        }

        [Chunk(0x090E8012)]
        public partial class Chunk090E8012 : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E8012;


            public override void ReadWrite(CPlugVehicleVisModelShared n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CPlugVehicleMaterialGroup>(ref n.vehicleMaterialGroups!);
            }
        }

        [Chunk(0x090E8013)]
        public partial class Chunk090E8013 : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E8013;

            public CFuncKeysReal? U01;
            public CFuncKeysReal? U02;
            public CFuncKeysReal? U03;

            public override void ReadWrite(CPlugVehicleVisModelShared n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref U01);
                rw.NodeRef<CFuncKeysReal>(ref U02);
                rw.NodeRef<CFuncKeysReal>(ref U03);
            }
        }

        [Chunk(0x090E8014)]
        public partial class Chunk090E8014 : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E8014;


            public override void ReadWrite(CPlugVehicleVisModelShared n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CPlugVehicleVisEmitterModel>(ref n.vehicleEmitters!);
            }
        }

        [Chunk(0x090E8015)]
        public partial class Chunk090E8015 : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E8015;

        }

        [Chunk(0x090E8016)]
        public partial class Chunk090E8016 : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E8016;

            public CFuncKeysReal? U01;
            public float U02;

            public override void ReadWrite(CPlugVehicleVisModelShared n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncKeysReal>(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x090E8018)]
        public partial class Chunk090E8018 : Chunk<CPlugVehicleVisModelShared>
        {
            public override uint Id => 0x090E8018;

            public CPlugParticleEmitterModel? U01;

            public override void ReadWrite(CPlugVehicleVisModelShared n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugParticleEmitterModel>(ref U01);
            }
        }

        [Chunk(0x090E801E)]
        public partial class Chunk090E801E : Chunk<CPlugVehicleVisModelShared>, IVersionable
        {
            public override uint Id => 0x090E801E;

            public int Version { get; set; }

            public CPlugMaterial? U01;
            public Components.GbxRefTableFile? U01File;
            public CPlugMaterial? U02;
            public External<CPlugMaterial>[]? U03;
            public Components.GbxRefTableFile? U03File;
            public CPlugMaterial? U04;
            public CPlugMaterial? U05;
            public CPlugMaterial? U06;
            public CPlugMaterial? U07;
            public CPlugMaterial? U08;
            public CPlugMaterial? U09;
            public CPlugMaterial? U10;
            public CPlugLight? U11;
            public Components.GbxRefTableFile? U11File;
            public CPlugLight? U12;
            public Components.GbxRefTableFile? U12File;
            public CPlugLight? U13;
            public Components.GbxRefTableFile? U13File;
            public CPlugLight? U14;
            public Components.GbxRefTableFile? U14File;
            public CPlugLight? U15;
            public Components.GbxRefTableFile? U15File;
            public CPlugLight? U16;
            public Components.GbxRefTableFile? U16File;
            public float U17;
            public float U18;
            public CPlugSolid2Model? U19;
            public Components.GbxRefTableFile? U19File;

            public override void ReadWrite(CPlugVehicleVisModelShared n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugMaterial>(ref U01, ref U01File);
                if (Version >= 1)
                {
                    if (Version <= 2)
                    {
                        rw.NodeRef<CPlugMaterial>(ref U02);
                    }
                    if (Version >= 3)
                    {
                        rw.ArrayNodeRef<CPlugMaterial>(ref U03!);
                    }
                    if (Version <= 1)
                    {
                        rw.NodeRef<CPlugMaterial>(ref U04);
                        rw.NodeRef<CPlugMaterial>(ref U05);
                        rw.NodeRef<CPlugMaterial>(ref U06);
                        rw.NodeRef<CPlugMaterial>(ref U07);
                        rw.NodeRef<CPlugMaterial>(ref U08);
                        rw.NodeRef<CPlugMaterial>(ref U09);
                        rw.NodeRef<CPlugMaterial>(ref U10);
                    }
                    rw.NodeRef<CPlugLight>(ref U11, ref U11File);
                    rw.NodeRef<CPlugLight>(ref U12, ref U12File);
                    rw.NodeRef<CPlugLight>(ref U13, ref U13File);
                    rw.NodeRef<CPlugLight>(ref U14, ref U14File);
                    rw.NodeRef<CPlugLight>(ref U15, ref U15File);
                    rw.NodeRef<CPlugLight>(ref U16, ref U16File);
                    rw.Single(ref U17);
                    rw.Single(ref U18);
                    if (Version >= 4)
                    {
                        rw.NodeRef<CPlugSolid2Model>(ref U19, ref U19File);
                    }
                }
            }
        }

        [Chunk(0x090E801F)]
        public partial class Chunk090E801F : Chunk<CPlugVehicleVisModelShared>, IVersionable
        {
            public override uint Id => 0x090E801F;

            public int Version { get; set; }

            public CPlugParticleEmitterModel? U01;
            public Components.GbxRefTableFile? U01File;
            public CPlugParticleEmitterModel? U02;
            public CPlugParticleEmitterModel? U03;
            public Components.GbxRefTableFile? U03File;
            public CPlugParticleEmitterModel? U04;
            public Components.GbxRefTableFile? U04File;
            public CPlugParticleEmitterModel? U05;
            public Components.GbxRefTableFile? U05File;
            public CPlugVehicleVisEmitterModel[]? U06;
            public CPlugParticleEmitterModel? U07;
            public Components.GbxRefTableFile? U07File;
            public CPlugParticleEmitterModel? U08;
            public Components.GbxRefTableFile? U08File;
            public CPlugVisEntFxModel? U09;
            public CPlugParticleEmitterModel? U10;
            public CPlugParticleEmitterModel? U11;
            public CPlugParticleEmitterModel? U12;
            public CPlugParticleEmitterModel? U13;
            public CPlugVisEntFxModel? U14;
            public CPlugParticleEmitterModel? U15;
            public Components.GbxRefTableFile? U15File;
            public CPlugParticleEmitterModel? U16;
            public Components.GbxRefTableFile? U16File;
            public CPlugParticleEmitterModel? U17;
            public Components.GbxRefTableFile? U17File;
            public CPlugParticleEmitterModel? U18;
            public Components.GbxRefTableFile? U18File;
            public CPlugParticleEmitterModel? U19;
            public Components.GbxRefTableFile? U19File;
            public CPlugParticleEmitterModel? U20;
            public Components.GbxRefTableFile? U20File;
            public CPlugParticleEmitterModel? U21;
            public Components.GbxRefTableFile? U21File;

            public override void ReadWrite(CPlugVehicleVisModelShared n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugParticleEmitterModel>(ref U01, ref U01File);
                if (Version >= 1)
                {
                    rw.NodeRef<CPlugParticleEmitterModel>(ref U02);
                    if (Version >= 2)
                    {
                        rw.NodeRef<CPlugParticleEmitterModel>(ref U03, ref U03File);
                        if (Version >= 3)
                        {
                            rw.NodeRef<CPlugParticleEmitterModel>(ref U04, ref U04File);
                            if (Version >= 4)
                            {
                                rw.NodeRef<CPlugParticleEmitterModel>(ref U05, ref U05File);
                                if (Version >= 5)
                                {
                                    rw.ArrayNodeRef_deprec<CPlugVehicleVisEmitterModel>(ref U06!);
                                    rw.NodeRef<CPlugParticleEmitterModel>(ref U07, ref U07File);
                                    rw.NodeRef<CPlugParticleEmitterModel>(ref U08, ref U08File);
                                    if (Version == 6)
                                    {
                                        rw.NodeRef<CPlugVisEntFxModel>(ref U09);
                                        rw.NodeRef<CPlugParticleEmitterModel>(ref U10);
                                        rw.NodeRef<CPlugParticleEmitterModel>(ref U11);
                                        rw.NodeRef<CPlugParticleEmitterModel>(ref U12);
                                        rw.NodeRef<CPlugParticleEmitterModel>(ref U13);
                                    }
                                    if (Version >= 7)
                                    {
                                        rw.NodeRef<CPlugVisEntFxModel>(ref U14);
                                        if (Version >= 8)
                                        {
                                            rw.NodeRef<CPlugParticleEmitterModel>(ref U15, ref U15File);
                                            if (Version >= 9)
                                            {
                                                rw.NodeRef<CPlugParticleEmitterModel>(ref U16, ref U16File);
                                                if (Version >= 10)
                                                {
                                                    rw.NodeRef<CPlugParticleEmitterModel>(ref U17, ref U17File);
                                                    if (Version >= 11)
                                                    {
                                                        rw.NodeRef<CPlugParticleEmitterModel>(ref U18, ref U18File);
                                                        if (Version >= 12)
                                                        {
                                                            rw.NodeRef<CPlugParticleEmitterModel>(ref U19, ref U19File);
                                                            if (Version >= 13)
                                                            {
                                                                rw.NodeRef<CPlugParticleEmitterModel>(ref U20, ref U20File);
                                                                if (Version >= 14)
                                                                {
                                                                    rw.NodeRef<CPlugParticleEmitterModel>(ref U21, ref U21File);
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090E8020)]
        public partial class Chunk090E8020 : Chunk<CPlugVehicleVisModelShared>, IVersionable
        {
            public override uint Id => 0x090E8020;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;

            public override void ReadWrite(CPlugVehicleVisModelShared n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                if (Version >= 1)
                {
                    rw.Single(ref U03);
                    rw.Single(ref U04);
                }
            }
        }

        [Chunk(0x090E8021)]
        public partial class Chunk090E8021 : Chunk<CPlugVehicleVisModelShared>, IVersionable
        {
            public override uint Id => 0x090E8021;

            public int Version { get; set; }

            public CFuncKeysReal? U01;
            public CFuncKeysReal? U02;

            public override void ReadWrite(CPlugVehicleVisModelShared n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CFuncKeysReal>(ref U01);
                rw.NodeRef<CFuncKeysReal>(ref U02);
            }
        }

        [Chunk(0x090E8022)]
        public partial class Chunk090E8022 : Chunk<CPlugVehicleVisModelShared>, IVersionable
        {
            public override uint Id => 0x090E8022;

            public int Version { get; set; }

            public CPlugLocatedSound? U01;
            public CPlugLocatedSound? U02;
            public CPlugLocatedSound? U03;
            public CPlugLocatedSound? U04;
            public CPlugLocatedSound? U05;
            public CPlugLocatedSound? U06;
            public CPlugLocatedSound? U07;
            public CPlugLocatedSound? U08;
            public CPlugLocatedSound? U09;
            public CPlugLocatedSound? U10;
            public CPlugLocatedSound? U11;
            public CPlugLocatedSound? U12;
            public CPlugLocatedSound? U13;
            public CPlugLocatedSound? U14;
            public CPlugLocatedSound? U15;
            public CPlugLocatedSound? U16;
            public CPlugLocatedSound? U17;
            public CPlugLocatedSound? U18;
            public CPlugLocatedSound? U19;
            public CPlugLocatedSound? U20;
            public CPlugLocatedSound? U21;
            public CPlugLocatedSound? U22;
            public CPlugLocatedSound? U23;
            public CPlugLocatedSound? U24;
            public CPlugLocatedSound? U25;
            public CPlugLocatedSound? U26;

            public override void ReadWrite(CPlugVehicleVisModelShared n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugLocatedSound>(ref U01);
                rw.NodeRef<CPlugLocatedSound>(ref U02);
                rw.NodeRef<CPlugLocatedSound>(ref U03);
                if (Version >= 2)
                {
                    rw.NodeRef<CPlugLocatedSound>(ref U04);
                    if (Version <= 2)
                    {
                        rw.NodeRef<CPlugLocatedSound>(ref U05);
                    }
                    if (Version >= 3)
                    {
                        rw.NodeRef<CPlugLocatedSound>(ref U06);
                        rw.NodeRef<CPlugLocatedSound>(ref U07);
                        rw.NodeRef<CPlugLocatedSound>(ref U08);
                        if (Version >= 4)
                        {
                            rw.NodeRef<CPlugLocatedSound>(ref U09);
                            rw.NodeRef<CPlugLocatedSound>(ref U10);
                            if (Version >= 5)
                            {
                                rw.NodeRef<CPlugLocatedSound>(ref U11);
                                rw.NodeRef<CPlugLocatedSound>(ref U12);
                                rw.NodeRef<CPlugLocatedSound>(ref U13);
                                rw.NodeRef<CPlugLocatedSound>(ref U14);
                                rw.NodeRef<CPlugLocatedSound>(ref U15);
                                rw.NodeRef<CPlugLocatedSound>(ref U16);
                                rw.NodeRef<CPlugLocatedSound>(ref U17);
                                rw.NodeRef<CPlugLocatedSound>(ref U18);
                                rw.NodeRef<CPlugLocatedSound>(ref U19);
                                rw.NodeRef<CPlugLocatedSound>(ref U20);
                                rw.NodeRef<CPlugLocatedSound>(ref U21);
                                rw.NodeRef<CPlugLocatedSound>(ref U22);
                                rw.NodeRef<CPlugLocatedSound>(ref U23);
                                rw.NodeRef<CPlugLocatedSound>(ref U24);
                                if (Version >= 6)
                                {
                                    rw.NodeRef<CPlugLocatedSound>(ref U25);
                                    if (Version >= 7)
                                    {
                                        rw.NodeRef<CPlugLocatedSound>(ref U26);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090E8023)]
        public partial class Chunk090E8023 : Chunk<CPlugVehicleVisModelShared>, IVersionable
        {
            public override uint Id => 0x090E8023;

            public int Version { get; set; }

            public CPlugParticleMaterialImpactModel? U01;
            public Components.GbxRefTableFile? U01File;
            public CPlugParticleMaterialImpactModel? U02;
            public Components.GbxRefTableFile? U02File;
            public int U03;
            public int U04;
            public int U05;
            public int U06;

            public override void ReadWrite(CPlugVehicleVisModelShared n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugParticleMaterialImpactModel>(ref U01, ref U01File);
                rw.NodeRef<CPlugParticleMaterialImpactModel>(ref U02, ref U02File);
                if (Version >= 1)
                {
                    rw.Int32(ref U03);
                    rw.Int32(ref U04);
                    rw.Int32(ref U05);
                    rw.Int32(ref U06);
                }
            }
        }

        public sealed partial class SimulationWheel : IReadableWritable
        {

            private bool u01;
            public bool U01 { get => u01; set => u01 = value; }

            private bool u02;
            public bool U02 { get => u02; set => u02 = value; }

            private string? name;
            public string? Name { get => name; set => name = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Boolean(ref u01);
                rw.Boolean(ref u02);
                rw.Id(ref name);
            }
        }

        public sealed partial class Emitter : IReadable, IWritable
        {
            public int U01 { get; set; }

            private CPlugParticleEmitterModel? emitterModel;
            public CPlugParticleEmitterModel? EmitterModel { get => emitterModelFile?.GetNode(ref emitterModel) ?? emitterModel; set => emitterModel = value; }
            private Components.GbxRefTableFile? emitterModelFile;
            public Components.GbxRefTableFile? EmitterModelFile { get => emitterModelFile; set => emitterModelFile = value; }
            public CPlugParticleEmitterModel? GetEmitterModel(GbxReadSettings settings = default, bool exceptions = false) => emitterModelFile?.GetNode(ref emitterModel, settings, exceptions) ?? emitterModel;
            public int U02 { get; set; }
            public int U03 { get; set; }
            public int U04 { get; set; }
            public bool U05 { get; set; }
            public float U06 { get; set; }
            public float U07 { get; set; }
            public float U08 { get; set; }
            public float U09 { get; set; }
            public float U10 { get; set; }
            public float U11 { get; set; }
            public float U12 { get; set; }
            public float U13 { get; set; }
            public float U14 { get; set; }
            public float U15 { get; set; }
            public float U16 { get; set; }
            public float U17 { get; set; }
            public float U18 { get; set; }
            public float U19 { get; set; }
            public float U20 { get; set; }
            public float U21 { get; set; }
            public float U22 { get; set; }
            public float U23 { get; set; }
            public float U24 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                U01 = r.ReadInt32();
                EmitterModel = r.ReadNodeRef<CPlugParticleEmitterModel>(out emitterModelFile);
                U02 = r.ReadInt32();
                U03 = r.ReadInt32();
                U04 = r.ReadInt32();
                U05 = r.ReadBoolean();
                U06 = r.ReadSingle();
                U07 = r.ReadSingle();
                U08 = r.ReadSingle();
                U09 = r.ReadSingle();
                U10 = r.ReadSingle();
                U11 = r.ReadSingle();
                U12 = r.ReadSingle();
                U13 = r.ReadSingle();
                U14 = r.ReadSingle();
                U15 = r.ReadSingle();
                U16 = r.ReadSingle();
                U17 = r.ReadSingle();
                U18 = r.ReadSingle();
                U19 = r.ReadSingle();
                U20 = r.ReadSingle();
                U21 = r.ReadSingle();
                U22 = r.ReadSingle();
                U23 = r.ReadSingle();
                U24 = r.ReadSingle();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(U01);
                w.WriteNodeRef<CPlugParticleEmitterModel>(EmitterModel, EmitterModelFile);
                w.Write(U02);
                w.Write(U03);
                w.Write(U04);
                w.Write(U05);
                w.Write(U06);
                w.Write(U07);
                w.Write(U08);
                w.Write(U09);
                w.Write(U10);
                w.Write(U11);
                w.Write(U12);
                w.Write(U13);
                w.Write(U14);
                w.Write(U15);
                w.Write(U16);
                w.Write(U17);
                w.Write(U18);
                w.Write(U19);
                w.Write(U20);
                w.Write(U21);
                w.Write(U22);
                w.Write(U23);
                w.Write(U24);
            }
        }

        public sealed partial class VisualLight : IReadable, IWritable
        {
            public VisualId? U01 { get; set; }
            public bool U02 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                U01 = r.ReadReadable<VisualId>();
                U02 = r.ReadBoolean();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.WriteWritable<VisualId>(U01);
                w.Write(U02);
            }
        }

        public sealed partial class VisualId : IReadable, IWritable
        {
            public string? Name { get; set; }
            public bool U01 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                Name = r.ReadId();
                U01 = r.ReadBoolean();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.WriteIdAsString(Name);
                w.Write(U01);
            }
        }

        public sealed partial class VisualWheel : IReadable, IWritable
        {
            public VisualId? U01 { get; set; }
            public VisualId? U02 { get; set; }
            public VisualId? U03 { get; set; }
            public VisualId? U04 { get; set; }
            public VisualId? U05 { get; set; }
            public int U06 { get; set; }
            public bool U07 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                U01 = r.ReadReadable<VisualId>();
                U02 = r.ReadReadable<VisualId>();
                U03 = r.ReadReadable<VisualId>();
                U04 = r.ReadReadable<VisualId>();
                if (v >= 1)
                {
                    U05 = r.ReadReadable<VisualId>();
                }
                U06 = r.ReadInt32();
                U07 = r.ReadBoolean();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.WriteWritable<VisualId>(U01);
                w.WriteWritable<VisualId>(U02);
                w.WriteWritable<VisualId>(U03);
                w.WriteWritable<VisualId>(U04);
                if (v >= 1)
                {
                    w.WriteWritable<VisualId>(U05);
                }
                w.Write(U06);
                w.Write(U07);
            }
        }

        public sealed partial class VisualArm : IReadable, IWritable
        {
            public VisualId? U01 { get; set; }
            public VisualId? U02 { get; set; }
            public VisualId? U03 { get; set; }
            public bool U04 { get; set; }
            public bool U05 { get; set; }
            public int U06 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                U01 = r.ReadReadable<VisualId>();
                U02 = r.ReadReadable<VisualId>();
                U03 = r.ReadReadable<VisualId>();
                U04 = r.ReadBoolean();
                U05 = r.ReadBoolean();
                U06 = r.ReadInt32();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.WriteWritable<VisualId>(U01);
                w.WriteWritable<VisualId>(U02);
                w.WriteWritable<VisualId>(U03);
                w.Write(U04);
                w.Write(U05);
                w.Write(U06);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090E8005 => new Chunk090E8005(),
            0x090E8006 => new Chunk090E8006(),
            0x090E8009 => new Chunk090E8009(),
            0x090E800A => new Chunk090E800A(),
            0x090E800C => new Chunk090E800C(),
            0x090E800D => new Chunk090E800D(),
            0x090E800F => new Chunk090E800F(),
            0x090E8010 => new Chunk090E8010(),
            0x090E8012 => new Chunk090E8012(),
            0x090E8013 => new Chunk090E8013(),
            0x090E8014 => new Chunk090E8014(),
            0x090E8015 => new Chunk090E8015(),
            0x090E8016 => new Chunk090E8016(),
            0x090E8018 => new Chunk090E8018(),
            0x090E801E => new Chunk090E801E(),
            0x090E801F => new Chunk090E801F(),
            0x090E8020 => new Chunk090E8020(),
            0x090E8021 => new Chunk090E8021(),
            0x090E8022 => new Chunk090E8022(),
            0x090E8023 => new Chunk090E8023(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09137000)]
    public partial class CPlugAnimPoseGroup : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09137000;
    }

    [Class(0x090EA000)]
    public partial class CPlugVehiclePhyModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090EA000;

        private CMwRefBuffer? refBuffer;
        [AppliedWithChunk<Chunk090EA002>]
        public CMwRefBuffer? RefBuffer { get => refBufferFile?.GetNode(ref refBuffer) ?? refBuffer; set => refBuffer = value; }
        private Components.GbxRefTableFile? refBufferFile;
        public Components.GbxRefTableFile? RefBufferFile { get => refBufferFile; set => refBufferFile = value; }
        public CMwRefBuffer? GetRefBuffer(GbxReadSettings settings = default, bool exceptions = false) => refBufferFile?.GetNode(ref refBuffer, settings, exceptions) ?? refBuffer;

        private CPlugVehiclePhyTunings? tunings;
        [AppliedWithChunk<Chunk090EA003>]
        public CPlugVehiclePhyTunings? Tunings { get => tuningsFile?.GetNode(ref tunings) ?? tunings; set => tunings = value; }
        private Components.GbxRefTableFile? tuningsFile;
        public Components.GbxRefTableFile? TuningsFile { get => tuningsFile; set => tuningsFile = value; }
        public CPlugVehiclePhyTunings? GetTunings(GbxReadSettings settings = default, bool exceptions = false) => tuningsFile?.GetNode(ref tunings, settings, exceptions) ?? tunings;

        private CPlugVehicleCarPhyShape? phyShape;
        [AppliedWithChunk<Chunk090EA008>]
        public CPlugVehicleCarPhyShape? PhyShape { get => phyShape; set => phyShape = value; }

        private OccupantSlot[]? occupantSlots;
        [AppliedWithChunk<Chunk090EA008>]
        public OccupantSlot[]? OccupantSlots { get => occupantSlots; set => occupantSlots = value; }

        [Chunk(0x090EA002)]
        public partial class Chunk090EA002 : Chunk<CPlugVehiclePhyModel>
        {
            public override uint Id => 0x090EA002;


            public override void ReadWrite(CPlugVehiclePhyModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwRefBuffer>(ref n.refBuffer, ref n.refBufferFile);
            }
        }

        [Chunk(0x090EA003)]
        public partial class Chunk090EA003 : Chunk<CPlugVehiclePhyModel>
        {
            public override uint Id => 0x090EA003;


            public override void ReadWrite(CPlugVehiclePhyModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugVehiclePhyTunings>(ref n.tunings, ref n.tuningsFile);
            }
        }

        [Chunk(0x090EA008)]
        public partial class Chunk090EA008 : Chunk<CPlugVehiclePhyModel>, IVersionable
        {
            public override uint Id => 0x090EA008;

            public int Version { get; set; }

            public Vec3[]? U01;
            public int U02;
            public int U03;

            public override void ReadWrite(CPlugVehiclePhyModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugVehicleCarPhyShape>(ref n.phyShape);
                if (Version >= 1)
                {
                    rw.ArrayReadableWritable<OccupantSlot>(ref n.occupantSlots!, version: Version);
                }
                if (Version >= 6)
                {
                    rw.Array<Vec3>(ref U01!);
                    if (Version >= 10)
                    {
                        if (Version <= 13)
                        {
                            rw.Int32(ref U02);
                        }
                        if (Version >= 12)
                        {
                            rw.Int32(ref U03);
                        }
                    }
                }
            }
        }

        [Chunk(0x090EA009)]
        public partial class Chunk090EA009 : Chunk<CPlugVehiclePhyModel>, IVersionable
        {
            public override uint Id => 0x090EA009;

            public int Version { get; set; }

            public CMwRefBuffer? U01;
            public CMwRefBuffer? U02;

            public override void ReadWrite(CPlugVehiclePhyModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 1)
                {
                    rw.NodeRef<CMwRefBuffer>(ref U01);
                    rw.NodeRef<CMwRefBuffer>(ref U02);
                }
            }
        }

        public sealed partial class OccupantSlot : IReadableWritable
        {

            private byte u01;
            public byte U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private Vec3 u03;
            public Vec3 U03 { get => u03; set => u03 = value; }

            private bool u04;
            public bool U04 { get => u04; set => u04 = value; }

            private int u05;
            public int U05 { get => u05; set => u05 = value; }

            private float u06;
            public float U06 { get => u06; set => u06 = value; }

            private int u07;
            public int U07 { get => u07; set => u07 = value; }

            private int u08;
            public int U08 { get => u08; set => u08 = value; }

            private bool u09;
            public bool U09 { get => u09; set => u09 = value; }

            private byte u10;
            public byte U10 { get => u10; set => u10 = value; }

            private bool u11;
            public bool U11 { get => u11; set => u11 = value; }

            private float u12;
            public float U12 { get => u12; set => u12 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Byte(ref u01);
                if (v >= 2)
                {
                    rw.Id(ref u02);
                    if (v >= 3)
                    {
                        rw.Vec3(ref u03);
                        if (v >= 4)
                        {
                            rw.Boolean(ref u04);
                            if (U04)
                            {
                                rw.Int32(ref u05);
                                rw.Single(ref u06);
                                rw.Int32(ref u07);
                                rw.Int32(ref u08);
                                if (v >= 5)
                                {
                                    rw.Boolean(ref u09);
                                    if (v >= 7)
                                    {
                                        rw.Byte(ref u10);
                                        if (v >= 8)
                                        {
                                            rw.Boolean(ref u11);
                                            rw.Single(ref u12);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090EA002 => new Chunk090EA002(),
            0x090EA003 => new Chunk090EA003(),
            0x090EA008 => new Chunk090EA008(),
            0x090EA009 => new Chunk090EA009(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090B0000)]
    public partial class CPlugAnimFile : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090B0000;

        private int skelVersion;
        [AppliedWithChunk<Chunk090B0003>]
        public int SkelVersion { get => skelVersion; set => skelVersion = value; }

        private int timingFixedPeriodVersion;
        [AppliedWithChunk<Chunk090B0003>]
        public int TimingFixedPeriodVersion { get => timingFixedPeriodVersion; set => timingFixedPeriodVersion = value; }

        private int skelEditionVersion;
        [AppliedWithChunk<Chunk090B0003>]
        public int SkelEditionVersion { get => skelEditionVersion; set => skelEditionVersion = value; }

        private int clipFlagsVersion;
        [AppliedWithChunk<Chunk090B0003>]
        public int ClipFlagsVersion { get => clipFlagsVersion; set => clipFlagsVersion = value; }

        private int graphVersion;
        [AppliedWithChunk<Chunk090B0003>]
        public int GraphVersion { get => graphVersion; set => graphVersion = value; }

        private int skelEditionStateVersion;
        [AppliedWithChunk<Chunk090B0003>]
        public int SkelEditionStateVersion { get => skelEditionStateVersion; set => skelEditionStateVersion = value; }

        [Chunk(0x090B0003)]
        public partial class Chunk090B0003 : Chunk<CPlugAnimFile>, IVersionable
        {
            public override uint Id => 0x090B0003;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;
            public int U07;
            public int U08;
            public int U09;
            public int U10;
            public int U11;
            public CPlugSkel[]? U12;
            public CPlugAnimSkelJointGroup[]? U13;
            public CPlugAnimSkelEdition[]? U14;
            public CPlugAnimClip[]? U15;
            public CPlugAnimPoseGroup[]? U16;
            public CPlugAnimPoseGrid[]? U17;
            public CPlugAnimGraph[]? U18;
            public CPlugAnimGraphStack[]? U19;
            public CPlugAnimVariantGroup[]? U20;
            public CPlugAnimSpotModel[]? U21;
            public CPlugAnimSkelEditionPose[]? U22;
            public int U23;
            public string? U24;
            public string? U25;
            public CPlugSkel[]? U26;
            public CPlugAnimClip[]? U27;
            public CPlugAnimVariantGroup[]? U28;
            public CPlugAnimPoseGroup[]? U29;
            public CPlugAnimPoseGrid[]? U30;
            public CPlugAnimGraphStack[]? U31;
            public int U32;
            public CPlugAnimSpotModel[]? U33;
            public string? U34;
            public string? U35;

            public override void ReadWrite(CPlugAnimFile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 9)
                {
                    rw.Int32(ref n.skelVersion);
                    rw.Int32(ref U01);
                    rw.Int32(ref U02);
                    rw.Int32(ref U03);
                    rw.Int32(ref n.timingFixedPeriodVersion);
                    rw.Int32(ref U04);
                    if (Version >= 3)
                    {
                        rw.Int32(ref n.skelEditionVersion);
                        if (Version >= 4)
                        {
                            rw.Int32(ref n.clipFlagsVersion);
                            rw.Int32(ref U05);
                            rw.Int32(ref U06);
                            rw.Int32(ref n.graphVersion);
                            if (Version >= 5)
                            {
                                rw.Int32(ref U07);
                                if (Version >= 6)
                                {
                                    rw.Int32(ref U08);
                                    if (Version >= 8)
                                    {
                                        rw.Int32(ref n.skelEditionStateVersion);
                                        rw.Int32(ref U09);
                                    }
                                }
                            }
                        }
                    }
                    if (Version == 0)
                    {
                        rw.Int32(ref U10);
                        rw.Int32(ref U11);
                    }
                    rw.ArrayReadableWritable<CPlugSkel>(ref U12!, version: n.SkelVersion);
                    rw.ArrayNodeRef<CPlugAnimSkelJointGroup>(ref U13!);
                    if (Version >= 3)
                    {
                        rw.ArrayNodeRef<CPlugAnimSkelEdition>(ref U14!);
                    }
                    rw.ArrayNodeRef<CPlugAnimClip>(ref U15!);
                    if (Version >= 4)
                    {
                        rw.ArrayNodeRef<CPlugAnimPoseGroup>(ref U16!);
                        rw.ArrayNodeRef<CPlugAnimPoseGrid>(ref U17!);
                        rw.ArrayNodeRef<CPlugAnimGraph>(ref U18!);
                        rw.ArrayNodeRef<CPlugAnimGraphStack>(ref U19!);
                        if (Version >= 5)
                        {
                            rw.ArrayNodeRef<CPlugAnimVariantGroup>(ref U20!);
                            if (Version >= 6)
                            {
                                rw.ArrayNodeRef<CPlugAnimSpotModel>(ref U21!);
                                if (Version >= 8)
                                {
                                    rw.ArrayNodeRef<CPlugAnimSkelEditionPose>(ref U22!);
                                }
                            }
                        }
                    }
                    if (Version == 0)
                    {
                        rw.Int32(ref U23);
                    }
                    if (Version >= 9)
                    {
                        rw.String(ref U24);
                        rw.String(ref U25);
                    }
                }
                if (Version >= 10)
                {
                    if (Version >= 11)
                    {
                        rw.ArrayReadableWritable<CPlugSkel>(ref U26!);
                    }
                    rw.ArrayNodeRef<CPlugAnimClip>(ref U27!);
                    rw.ArrayNodeRef<CPlugAnimVariantGroup>(ref U28!);
                    rw.ArrayNodeRef<CPlugAnimPoseGroup>(ref U29!);
                    rw.ArrayNodeRef<CPlugAnimPoseGrid>(ref U30!);
                    rw.ArrayNodeRef<CPlugAnimGraphStack>(ref U31!);
                    rw.Int32(ref U32);
                    rw.ArrayNodeRef<CPlugAnimSpotModel>(ref U33!);
                    rw.String(ref U34);
                    rw.String(ref U35);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090B0003 => new Chunk090B0003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09128000)]
    public partial class CPlugRoadChunk : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09128000;

        [Chunk(0x09128000)]
        public partial class Chunk09128000 : Chunk<CPlugRoadChunk>
        {
            public override uint Id => 0x09128000;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09128000 => new Chunk09128000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09106000)]
    public partial class CPlugProbe : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09106000;

        [Chunk(0x09106000)]
        public partial class Chunk09106000 : Chunk<CPlugProbe>
        {
            public override uint Id => 0x09106000;

            public int U01;
            public Vec3 U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public float U08;

            public override void ReadWrite(CPlugProbe n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Vec3(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09106000 => new Chunk09106000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09083000)]
    public partial class CPlugScriptWithSettings : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09083000;
    }

    [Class(0x09075000)]
    public abstract partial class CPlugFileGPUV : CPlugFileGPU, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09075000;
    }

    [Class(0x090CE000)]
    public partial class CPlugDataTape : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090CE000;

        [Chunk(0x090CE001)]
        public partial class Chunk090CE001 : Chunk<CPlugDataTape>, IVersionable
        {
            public override uint Id => 0x090CE001;

            public int Version { get; set; }

            public int U01;
            public int[]? U02;
            public int[]? U03;
            public byte[]? U04;
            public int U05;
            public byte[]? U06;

            public override void ReadWrite(CPlugDataTape n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Array<int>(ref U02!);
                rw.Array<int>(ref U03!);
                rw.Data(ref U04);
                rw.Int32(ref U05);
                rw.Data(ref U06);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090CE001 => new Chunk090CE001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090CF000)]
    public partial class CPlugSpline3D : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090CF000;
    }

    [Class(0x09118000)]
    public partial class CPlugPolyLine3 : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09118000;

        private Vec3[]? poss;
        [AppliedWithChunk<Chunk09118000>]
        public Vec3[]? Poss { get => poss; set => poss = value; }

        private Vec3[]? lefts;
        [AppliedWithChunk<Chunk09118000>]
        public Vec3[]? Lefts { get => lefts; set => lefts = value; }

        [Chunk(0x09118000)]
        public partial class Chunk09118000 : Chunk<CPlugPolyLine3>, IVersionable
        {
            public override uint Id => 0x09118000;

            public int Version { get; set; }

            public bool U01;
            public int U02;
            public bool U03;
            public bool U04;
            public bool U05;
            public bool U06;
            public int U07;
            public byte U08;
            public byte U09;
            public string? U10;

            public override void ReadWrite(CPlugPolyLine3 n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Array<Vec3>(ref n.poss!);
                if (Version >= 2)
                {
                    rw.Array<Vec3>(ref n.lefts!);
                    if (Version == 3)
                    {
                        rw.Boolean(ref U01);
                        rw.Int32(ref U02);
                    }
                    if (Version >= 4)
                    {
                        if (Version == 4)
                        {
                            rw.Boolean(ref U03);
                        }
                        rw.Boolean(ref U04);
                        rw.Boolean(ref U05);
                        if (Version >= 5)
                        {
                            rw.Boolean(ref U06);
                            if (Version >= 6)
                            {
                                rw.Int32(ref U07);
                                if (Version >= 7)
                                {
                                    rw.Byte(ref U08);
                                    if (Version >= 8)
                                    {
                                        rw.Byte(ref U09);
                                        rw.Id(ref U10);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09118000 => new Chunk09118000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09088000)]
    public partial class CPlugBitmapRenderCubeMap : CPlugBitmapRender, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09088000;

        private int cubeFaceCount;
        [AppliedWithChunk<Chunk09088002>]
        public int CubeFaceCount { get => cubeFaceCount; set => cubeFaceCount = value; }

        private float nearZ;
        [AppliedWithChunk<Chunk09088002>]
        public float NearZ { get => nearZ; set => nearZ = value; }

        private float farZ;
        [AppliedWithChunk<Chunk09088002>]
        public float FarZ { get => farZ; set => farZ = value; }

        private float minDistToUpdate;
        [AppliedWithChunk<Chunk09088002>]
        public float MinDistToUpdate { get => minDistToUpdate; set => minDistToUpdate = value; }

        [Chunk(0x09088001)]
        public partial class Chunk09088001 : Chunk<CPlugBitmapRenderCubeMap>
        {
            public override uint Id => 0x09088001;

            public uint U01;

            public override void ReadWrite(CPlugBitmapRenderCubeMap n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x09088002)]
        public partial class Chunk09088002 : Chunk<CPlugBitmapRenderCubeMap>
        {
            public override uint Id => 0x09088002;


            public override void ReadWrite(CPlugBitmapRenderCubeMap n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.cubeFaceCount);
                rw.Single(ref n.nearZ);
                rw.Single(ref n.farZ);
                rw.Single(ref n.minDistToUpdate);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09088001 => new Chunk09088001(),
            0x09088002 => new Chunk09088002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09119000)]
    public partial class CPlugPath : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09119000;

        private CPlugPolyLine3[]? polyLines;
        [AppliedWithChunk<Chunk09119000>]
        public CPlugPolyLine3[]? PolyLines { get => polyLines; set => polyLines = value; }

        private byte[]? lineGroups;
        [AppliedWithChunk<Chunk09119000>]
        public byte[]? LineGroups { get => lineGroups; set => lineGroups = value; }

        [Chunk(0x09119000)]
        public partial class Chunk09119000 : Chunk<CPlugPath>, IVersionable
        {
            public override uint Id => 0x09119000;

            public int Version { get; set; } = 2;

            public bool U01;
            public byte U02;

            public override void ReadWrite(CPlugPath n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayNodeRef<CPlugPolyLine3>(ref n.polyLines!);
                if (Version >= 2)
                {
                    rw.Boolean(ref U01);
                    rw.Byte(ref U02);
                    rw.Data(ref n.lineGroups); // length must equal PolyLines
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09119000 => new Chunk09119000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09076000)]
    public abstract partial class CPlugFileGPUP : CPlugFileGPU, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09076000;
    }

    [Class(0x0911C000)]
    public partial class CPlugTrainWagonModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0911C000;

        private CPlugSurface? shape;
        [AppliedWithChunk<Chunk0911C000>]
        public CPlugSurface? Shape { get => shapeFile?.GetNode(ref shape) ?? shape; set => shape = value; }
        private Components.GbxRefTableFile? shapeFile;
        public Components.GbxRefTableFile? ShapeFile { get => shapeFile; set => shapeFile = value; }
        public CPlugSurface? GetShape(GbxReadSettings settings = default, bool exceptions = false) => shapeFile?.GetNode(ref shape, settings, exceptions) ?? shape;

        private CPlugSolid2Model? mesh;
        [AppliedWithChunk<Chunk0911C000>]
        public CPlugSolid2Model? Mesh { get => meshFile?.GetNode(ref mesh) ?? mesh; set => mesh = value; }
        private Components.GbxRefTableFile? meshFile;
        public Components.GbxRefTableFile? MeshFile { get => meshFile; set => meshFile = value; }
        public CPlugSolid2Model? GetMesh(GbxReadSettings settings = default, bool exceptions = false) => meshFile?.GetNode(ref mesh, settings, exceptions) ?? mesh;

        private bool isLoco;
        [AppliedWithChunk<Chunk0911C000>]
        public bool IsLoco { get => isLoco; set => isLoco = value; }

        private CPlugSound? soundEngine;
        [AppliedWithChunk<Chunk0911C000>]
        public CPlugSound? SoundEngine { get => soundEngine; set => soundEngine = value; }

        private CPlugSound? soundBrake;
        [AppliedWithChunk<Chunk0911C000>]
        public CPlugSound? SoundBrake { get => soundBrake; set => soundBrake = value; }

        private CPlugSound? soundRailContact;
        [AppliedWithChunk<Chunk0911C000>]
        public CPlugSound? SoundRailContact { get => soundRailContactFile?.GetNode(ref soundRailContact) ?? soundRailContact; set => soundRailContact = value; }
        private Components.GbxRefTableFile? soundRailContactFile;
        public Components.GbxRefTableFile? SoundRailContactFile { get => soundRailContactFile; set => soundRailContactFile = value; }
        public CPlugSound? GetSoundRailContact(GbxReadSettings settings = default, bool exceptions = false) => soundRailContactFile?.GetNode(ref soundRailContact, settings, exceptions) ?? soundRailContact;

        private CPlugSound? soundCollision;
        [AppliedWithChunk<Chunk0911C000>]
        public CPlugSound? SoundCollision { get => soundCollision; set => soundCollision = value; }

        private float wagonLength;
        [AppliedWithChunk<Chunk0911C000>]
        public float WagonLength { get => wagonLength; set => wagonLength = value; }

        private float wagonColOffset;
        [AppliedWithChunk<Chunk0911C000>]
        public float WagonColOffset { get => wagonColOffset; set => wagonColOffset = value; }

        private bool genLengthFromShape;
        [AppliedWithChunk<Chunk0911C000>]
        public bool GenLengthFromShape { get => genLengthFromShape; set => genLengthFromShape = value; }

        private CFuncKeysReal? accelCurve;
        [AppliedWithChunk<Chunk0911C000>]
        public CFuncKeysReal? AccelCurve { get => accelCurve; set => accelCurve = value; }

        private CPlugParticleEmitterModel? smokeEmitterModel;
        [AppliedWithChunk<Chunk0911C000>]
        public CPlugParticleEmitterModel? SmokeEmitterModel { get => smokeEmitterModel; set => smokeEmitterModel = value; }

        private CPlugParticleEmitterModel? dustEmitterModel;
        [AppliedWithChunk<Chunk0911C000>]
        public CPlugParticleEmitterModel? DustEmitterModel { get => dustEmitterModel; set => dustEmitterModel = value; }

        private CPlugParticleEmitterModel? sparkleParticle;
        [AppliedWithChunk<Chunk0911C000>]
        public CPlugParticleEmitterModel? SparkleParticle { get => sparkleParticle; set => sparkleParticle = value; }

        private CPlugAnimFile? animFile;
        [AppliedWithChunk<Chunk0911C000>]
        public CPlugAnimFile? AnimFile { get => animFile; set => animFile = value; }

        [Chunk(0x0911C000)]
        public partial class Chunk0911C000 : Chunk<CPlugTrainWagonModel>, IVersionable
        {
            public override uint Id => 0x0911C000;

            public int Version { get; set; }

            public Vec3 U01;
            public CFuncKeysReal? U02;
            public CMwNod? U03;

            public override void ReadWrite(CPlugTrainWagonModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugSurface>(ref n.shape, ref n.shapeFile);
                rw.NodeRef<CPlugSolid2Model>(ref n.mesh, ref n.meshFile);
                if (Version >= 2)
                {
                    rw.Boolean(ref n.isLoco);
                    rw.Vec3(ref U01);
                    if (Version >= 3)
                    {
                        rw.NodeRef<CPlugSound>(ref n.soundEngine);
                        rw.NodeRef<CPlugSound>(ref n.soundBrake);
                        rw.NodeRef<CPlugSound>(ref n.soundRailContact, ref n.soundRailContactFile);
                        rw.NodeRef<CPlugSound>(ref n.soundCollision);
                        if (Version >= 5)
                        {
                            rw.Single(ref n.wagonLength);
                            rw.Single(ref n.wagonColOffset);
                            rw.Boolean(ref n.genLengthFromShape);
                            if (Version >= 6)
                            {
                                rw.NodeRef<CFuncKeysReal>(ref n.accelCurve);
                                if (Version >= 7)
                                {
                                    rw.NodeRef<CPlugParticleEmitterModel>(ref n.smokeEmitterModel);
                                    if (Version >= 8)
                                    {
                                        rw.NodeRef<CFuncKeysReal>(ref U02);
                                        rw.NodeRef<CPlugParticleEmitterModel>(ref n.dustEmitterModel);
                                        rw.NodeRef<CPlugParticleEmitterModel>(ref n.sparkleParticle);
                                        if (Version >= 9)
                                        {
                                            rw.NodeRef<CMwNod>(ref U03);
                                            if (Version >= 10)
                                            {
                                                rw.NodeRef<CPlugAnimFile>(ref n.animFile);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0911C000 => new Chunk0911C000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090A7000)]
    public partial class CPlugDecalModel : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090A7000;

        private CPlugBitmap? diffuseA;
        [AppliedWithChunk<Chunk090A7002>]
        [AppliedWithChunk<Chunk090A7002>]
        public CPlugBitmap? DiffuseA { get => diffuseAFile?.GetNode(ref diffuseA) ?? diffuseA; set => diffuseA = value; }
        private Components.GbxRefTableFile? diffuseAFile;
        public Components.GbxRefTableFile? DiffuseAFile { get => diffuseAFile; set => diffuseAFile = value; }
        public CPlugBitmap? GetDiffuseA(GbxReadSettings settings = default, bool exceptions = false) => diffuseAFile?.GetNode(ref diffuseA, settings, exceptions) ?? diffuseA;

        private CPlugBitmap? normal;
        [AppliedWithChunk<Chunk090A7002>]
        [AppliedWithChunk<Chunk090A7002>]
        public CPlugBitmap? Normal { get => normalFile?.GetNode(ref normal) ?? normal; set => normal = value; }
        private Components.GbxRefTableFile? normalFile;
        public Components.GbxRefTableFile? NormalFile { get => normalFile; set => normalFile = value; }
        public CPlugBitmap? GetNormal(GbxReadSettings settings = default, bool exceptions = false) => normalFile?.GetNode(ref normal, settings, exceptions) ?? normal;

        private float texelByMeter;
        [AppliedWithChunk<Chunk090A7002>]
        public float TexelByMeter { get => texelByMeter; set => texelByMeter = value; }

        private bool fadeNormalAndZ;
        [AppliedWithChunk<Chunk090A7002>]
        public bool FadeNormalAndZ { get => fadeNormalAndZ; set => fadeNormalAndZ = value; }

        private CPlugBitmap? specular;
        [AppliedWithChunk<Chunk090A7002>]
        [AppliedWithChunk<Chunk090A7002>]
        public CPlugBitmap? Specular { get => specularFile?.GetNode(ref specular) ?? specular; set => specular = value; }
        private Components.GbxRefTableFile? specularFile;
        public Components.GbxRefTableFile? SpecularFile { get => specularFile; set => specularFile = value; }
        public CPlugBitmap? GetSpecular(GbxReadSettings settings = default, bool exceptions = false) => specularFile?.GetNode(ref specular, settings, exceptions) ?? specular;

        private string? diffuseARef;
        [AppliedWithChunk<Chunk090A7002>]
        public string? DiffuseARef { get => diffuseARef; set => diffuseARef = value; }

        private string? normalRef;
        [AppliedWithChunk<Chunk090A7002>]
        public string? NormalRef { get => normalRef; set => normalRef = value; }

        private string? specularRef;
        [AppliedWithChunk<Chunk090A7002>]
        public string? SpecularRef { get => specularRef; set => specularRef = value; }

        private string? roughnessRef;
        [AppliedWithChunk<Chunk090A7002>]
        public string? RoughnessRef { get => roughnessRef; set => roughnessRef = value; }

        private CPlugBitmap? roughness;
        [AppliedWithChunk<Chunk090A7002>]
        public CPlugBitmap? Roughness { get => roughness; set => roughness = value; }

        private CPlugBitmap? icon;
        [AppliedWithChunk<Chunk090A7003>]
        public CPlugBitmap? Icon { get => iconFile?.GetNode(ref icon) ?? icon; set => icon = value; }
        private Components.GbxRefTableFile? iconFile;
        public Components.GbxRefTableFile? IconFile { get => iconFile; set => iconFile = value; }
        public CPlugBitmap? GetIcon(GbxReadSettings settings = default, bool exceptions = false) => iconFile?.GetNode(ref icon, settings, exceptions) ?? icon;

        private bool randomInstances;
        [AppliedWithChunk<Chunk090A7004>]
        public bool RandomInstances { get => randomInstances; set => randomInstances = value; }

        private CPlugBitmap? sprite3dBitmap;
        [AppliedWithChunk<Chunk090A7004>]
        public CPlugBitmap? Sprite3dBitmap { get => sprite3dBitmapFile?.GetNode(ref sprite3dBitmap) ?? sprite3dBitmap; set => sprite3dBitmap = value; }
        private Components.GbxRefTableFile? sprite3dBitmapFile;
        public Components.GbxRefTableFile? Sprite3dBitmapFile { get => sprite3dBitmapFile; set => sprite3dBitmapFile = value; }
        public CPlugBitmap? GetSprite3dBitmap(GbxReadSettings settings = default, bool exceptions = false) => sprite3dBitmapFile?.GetNode(ref sprite3dBitmap, settings, exceptions) ?? sprite3dBitmap;

        private string? sprite3dGroupId;
        [AppliedWithChunk<Chunk090A7004>]
        public string? Sprite3dGroupId { get => sprite3dGroupId; set => sprite3dGroupId = value; }

        private string? svgRef;
        [AppliedWithChunk<Chunk090A7004>]
        public string? SvgRef { get => svgRef; set => svgRef = value; }

        private CMwNod? svg;
        [AppliedWithChunk<Chunk090A7004>]
        public CMwNod? Svg { get => svgFile?.GetNode(ref svg) ?? svg; set => svg = value; }
        private Components.GbxRefTableFile? svgFile;
        public Components.GbxRefTableFile? SvgFile { get => svgFile; set => svgFile = value; }
        public CMwNod? GetSvg(GbxReadSettings settings = default, bool exceptions = false) => svgFile?.GetNode(ref svg, settings, exceptions) ?? svg;

        private float svgSize;
        [AppliedWithChunk<Chunk090A7004>]
        public float SvgSize { get => svgSize; set => svgSize = value; }

        private float svgAlpha;
        [AppliedWithChunk<Chunk090A7004>]
        public float SvgAlpha { get => svgAlpha; set => svgAlpha = value; }

        private int minAngleN3d;
        [AppliedWithChunk<Chunk090A7004>]
        public int MinAngleN3d { get => minAngleN3d; set => minAngleN3d = value; }

        private CPlugDecalModel[]? decalModels;
        [AppliedWithChunk<Chunk090A7004>]
        public CPlugDecalModel[]? DecalModels { get => decalModels; set => decalModels = value; }

        private MacroDecalSet[]? macroDecalSets;
        [AppliedWithChunk<Chunk090A7004>]
        public MacroDecalSet[]? MacroDecalSets { get => macroDecalSets; set => macroDecalSets = value; }

        [Chunk(0x090A7002)]
        public partial class Chunk090A7002 : Chunk<CPlugDecalModel>, IVersionable
        {
            public override uint Id => 0x090A7002;

            public int Version { get; set; }

            public float U01;

            public override void ReadWrite(CPlugDecalModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 4)
                {
                    rw.NodeRef<CPlugBitmap>(ref n.diffuseA, ref n.diffuseAFile);
                    rw.NodeRef<CPlugBitmap>(ref n.normal, ref n.normalFile);
                }
                if (Version >= 1)
                {
                    rw.Single(ref n.texelByMeter);
                    if (Version >= 2)
                    {
                        rw.Boolean(ref n.fadeNormalAndZ);
                        if (Version >= 3)
                        {
                            rw.Single(ref U01);
                            if (Version == 4)
                            {
                                rw.NodeRef<CPlugBitmap>(ref n.specular, ref n.specularFile);
                            }
                            if (Version >= 5)
                            {
                                rw.String(ref n.diffuseARef);
                                if (n.DiffuseARef==null||n.DiffuseARef=="")
                                {
                                    rw.NodeRef<CPlugBitmap>(ref n.diffuseA, ref n.diffuseAFile);
                                }
                                rw.String(ref n.normalRef);
                                if (n.NormalRef==null||n.NormalRef=="")
                                {
                                    rw.NodeRef<CPlugBitmap>(ref n.normal, ref n.normalFile);
                                }
                                rw.String(ref n.specularRef);
                                if (n.SpecularRef==null||n.SpecularRef=="")
                                {
                                    rw.NodeRef<CPlugBitmap>(ref n.specular, ref n.specularFile);
                                }
                                if (Version >= 6)
                                {
                                    rw.String(ref n.roughnessRef);
                                    if (n.RoughnessRef==null||n.RoughnessRef=="")
                                    {
                                        rw.NodeRef<CPlugBitmap>(ref n.roughness);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090A7003)]
        public partial class Chunk090A7003 : Chunk<CPlugDecalModel>
        {
            public override uint Id => 0x090A7003;


            public override void ReadWrite(CPlugDecalModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugBitmap>(ref n.icon, ref n.iconFile);
            }
        }

        [Chunk(0x090A7004)]
        public partial class Chunk090A7004 : Chunk<CPlugDecalModel>, IVersionable
        {
            public override uint Id => 0x090A7004;

            public int Version { get; set; }

            public CPlugSolid? U01;
            public float U02;

            public override void ReadWrite(CPlugDecalModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugSolid>(ref U01);
                rw.Boolean(ref n.randomInstances);
                if (Version >= 2)
                {
                    rw.Single(ref U02);
                    if (Version >= 3)
                    {
                        rw.NodeRef<CPlugBitmap>(ref n.sprite3dBitmap, ref n.sprite3dBitmapFile);
                        rw.Id(ref n.sprite3dGroupId);
                        if (Version >= 4)
                        {
                            rw.String(ref n.svgRef);
                            if (n.SvgRef==null||n.SvgRef=="")
                            {
                                rw.NodeRef<CMwNod>(ref n.svg, ref n.svgFile);
                            }
                            if (Version >= 5)
                            {
                                rw.Single(ref n.svgSize);
                                if (Version >= 6)
                                {
                                    rw.Single(ref n.svgAlpha);
                                    if (Version >= 7)
                                    {
                                        rw.Int32(ref n.minAngleN3d);
                                        if (Version >= 8)
                                        {
                                            rw.ArrayNodeRef_deprec<CPlugDecalModel>(ref n.decalModels!);
                                            rw.ArrayReadableWritable<MacroDecalSet>(ref n.macroDecalSets!);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090A7006)]
        public partial class Chunk090A7006 : Chunk<CPlugDecalModel>, IVersionable
        {
            public override uint Id => 0x090A7006;

            public int Version { get; set; }

            public uint U01;

            public override void ReadWrite(CPlugDecalModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.UInt32(ref U01);
            }
        }

        public sealed partial class MacroDecal3d : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Id(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
            }
        }

        public sealed partial class MacroDecalSet : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private BoxAligned u02;
            public BoxAligned U02 { get => u02; set => u02 = value; }

            private MacroDecal3d[]? decals;
            public MacroDecal3d[]? Decals { get => decals; set => decals = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.BoxAligned(ref u02);
                rw.ArrayReadableWritable<MacroDecal3d>(ref decals!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090A7002 => new Chunk090A7002(),
            0x090A7003 => new Chunk090A7003(),
            0x090A7004 => new Chunk090A7004(),
            0x090A7006 => new Chunk090A7006(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09034000)]
    public partial class CPlugAudioBalance : CPlugAudio, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09034000;

        private Group[]? groups;
        [AppliedWithChunk<Chunk09034000>]
        public Group[]? Groups { get => groups; set => groups = value; }

        [Chunk(0x09034000)]
        public partial class Chunk09034000 : Chunk<CPlugAudioBalance>, IVersionable
        {
            public override uint Id => 0x09034000;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public CFuncKeysReal? U08;
            public Components.GbxRefTableFile? U08File;
            public CFuncKeysReal? U09;
            public Components.GbxRefTableFile? U09File;
            public CFuncKeysReal? U10;
            public Components.GbxRefTableFile? U10File;
            public CFuncKeysReal? U11;
            public Components.GbxRefTableFile? U11File;
            public CFuncKeysReal? U12;
            public Components.GbxRefTableFile? U12File;
            public float U13;
            public float U14;
            public float U15;
            public float U16;
            public float U17;

            public override void ReadWrite(CPlugAudioBalance n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<Group>(ref n.groups!, version: Version);
                if (Version >= 1)
                {
                    rw.Single(ref U01);
                    if (Version >= 2)
                    {
                        rw.Single(ref U02);
                        if (Version >= 6)
                        {
                            rw.Single(ref U03);
                            if (Version >= 7)
                            {
                                rw.Single(ref U04);
                                rw.Single(ref U05);
                                rw.Single(ref U06);
                                rw.Single(ref U07);
                                rw.NodeRef<CFuncKeysReal>(ref U08, ref U08File);
                                rw.NodeRef<CFuncKeysReal>(ref U09, ref U09File);
                                if (Version >= 8)
                                {
                                    rw.NodeRef<CFuncKeysReal>(ref U10, ref U10File);
                                    rw.NodeRef<CFuncKeysReal>(ref U11, ref U11File);
                                    if (Version >= 9)
                                    {
                                        rw.NodeRef<CFuncKeysReal>(ref U12, ref U12File);
                                        if (Version >= 10)
                                        {
                                            rw.Single(ref U13);
                                            rw.Single(ref U14);
                                            rw.Single(ref U15);
                                            if (Version >= 11)
                                            {
                                                rw.Single(ref U16);
                                                if (Version >= 12)
                                                {
                                                    rw.Single(ref U17);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x09034001)]
        public partial class Chunk09034001 : Chunk<CPlugAudioBalance>, IVersionable
        {
            public override uint Id => 0x09034001;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public bool U04;

            public override void ReadWrite(CPlugAudioBalance n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Boolean(ref U04);
            }
        }

        public sealed partial class Group : IReadableWritable
        {

            private Line? u01;
            public Line? U01 { get => u01; set => u01 = value; }

            private Line? u02;
            public Line? U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.ReadableWritable<Line>(ref u01, version: v);
                rw.ReadableWritable<Line>(ref u02, version: v);
            }
        }

        public sealed partial class Line : IReadableWritable
        {

            private float u01;
            public float U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Single(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
                if (v >= 3)
                {
                    rw.Single(ref u04);
                    if (v >= 6)
                    {
                        rw.Single(ref u05);
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09034000 => new Chunk09034000(),
            0x09034001 => new Chunk09034001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09136000)]
    public partial class CPlugAnimPoseGrid : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09136000;
    }

    [Class(0x090A3000)]
    public partial class CPlugDecoratorSolid : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090A3000;

        private CPlugDecoratorTree[]? treeDecorators;
        [AppliedWithChunk<Chunk090A3000>]
        public CPlugDecoratorTree[]? TreeDecorators { get => treeDecorators; set => treeDecorators = value; }

        [Chunk(0x090A3000)]
        public partial class Chunk090A3000 : Chunk<CPlugDecoratorSolid>
        {
            public override uint Id => 0x090A3000;


            public override void ReadWrite(CPlugDecoratorSolid n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CPlugDecoratorTree>(ref n.treeDecorators!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090A3000 => new Chunk090A3000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0909F000)]
    public partial class CPlugBitmapRenderLightOcc : CPlugBitmapRender, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0909F000;

        private float fovY;
        [AppliedWithChunk<Chunk0909F000>]
        public float FovY { get => fovY; set => fovY = value; }

        private float opacity;
        [AppliedWithChunk<Chunk0909F000>]
        public float Opacity { get => opacity; set => opacity = value; }

        private CPlugBitmap? bitmapToModulate;
        [AppliedWithChunk<Chunk0909F000>]
        public CPlugBitmap? BitmapToModulate { get => bitmapToModulate; set => bitmapToModulate = value; }

        [Chunk(0x0909F000)]
        public partial class Chunk0909F000 : Chunk<CPlugBitmapRenderLightOcc>
        {
            public override uint Id => 0x0909F000;


            public override void ReadWrite(CPlugBitmapRenderLightOcc n, GbxReaderWriter rw)
            {
                rw.Single(ref n.fovY);
                rw.Single(ref n.opacity);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapToModulate);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0909F000 => new Chunk0909F000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09062000)]
    public partial class CPlugTreeLight : CPlugTree, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09062000;

        private CPlugLight? plugLight;
        [AppliedWithChunk<Chunk09062004>]
        public CPlugLight? PlugLight { get => plugLightFile?.GetNode(ref plugLight) ?? plugLight; set => plugLight = value; }
        private Components.GbxRefTableFile? plugLightFile;
        public Components.GbxRefTableFile? PlugLightFile { get => plugLightFile; set => plugLightFile = value; }
        public CPlugLight? GetPlugLight(GbxReadSettings settings = default, bool exceptions = false) => plugLightFile?.GetNode(ref plugLight, settings, exceptions) ?? plugLight;

        [Chunk(0x09062004)]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk09062004 : Chunk<CPlugTreeLight>
        {
            public override uint Id => 0x09062004;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CPlugTreeLight n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugLight>(ref n.plugLight, ref n.plugLightFile);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09062004 => new Chunk09062004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0907A000)]
    public abstract partial class CPlugMaterialFx : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0907A000;
    }

    [Class(0x090EF000)]
    public partial class CPlugVehicleCameraRace3Model : CPlugCamControlModel, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090EF000;

        [Chunk(0x090EF000)]
        public partial class Chunk090EF000 : Chunk<CPlugVehicleCameraRace3Model>
        {
            public override uint Id => 0x090EF000;

            public float U01;
            public float U02;
            public float U03;
            public int U04;
            public int U05;
            public int U06;
            public float U07;
            public float U08;
            public float U09;
            public int U10;
            public int U11;
            public float U12;
            public int U13;
            public int U14;
            public float U15;
            public int U16;
            public int U17;
            public float U18;
            public int U19;
            public int U20;
            public float U21;
            public float U22;
            public int U23;
            public int U24;
            public float U25;
            public float U26;
            public float U27;
            public int U28;
            public int U29;
            public float U30;
            public int U31;
            public int U32;
            public float U33;
            public float U34;
            public int U35;
            public int U36;
            public float U37;
            public float U38;
            public float U39;
            public float U40;
            public float U41;
            public float U42;
            public int U43;
            public int U44;
            public float U45;
            public int U46;
            public int U47;
            public float U48;
            public int U49;
            public int U50;
            public float U51;
            public int U52;
            public int U53;
            public float U54;
            public int U55;
            public int U56;
            public float U57;
            public int U58;
            public int U59;
            public float U60;
            public int U61;
            public int U62;
            public float U63;
            public int U64;
            public int U65;
            public CFuncKeysReal? U66;
            public CFuncKeysReal? U67;
            public CFuncKeysReal? U68;

            public override void ReadWrite(CPlugVehicleCameraRace3Model n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Int32(ref U10);
                rw.Int32(ref U11);
                rw.Single(ref U12);
                rw.Int32(ref U13);
                rw.Int32(ref U14);
                rw.Single(ref U15);
                rw.Int32(ref U16);
                rw.Int32(ref U17);
                rw.Single(ref U18);
                rw.Int32(ref U19);
                rw.Int32(ref U20);
                rw.Single(ref U21);
                rw.Single(ref U22);
                rw.Int32(ref U23);
                rw.Int32(ref U24);
                rw.Single(ref U25);
                rw.Single(ref U26);
                rw.Single(ref U27);
                rw.Int32(ref U28);
                rw.Int32(ref U29);
                rw.Single(ref U30);
                rw.Int32(ref U31);
                rw.Int32(ref U32);
                rw.Single(ref U33);
                rw.Single(ref U34);
                rw.Int32(ref U35);
                rw.Int32(ref U36);
                rw.Single(ref U37);
                rw.Single(ref U38);
                rw.Single(ref U39);
                rw.Single(ref U40);
                rw.Single(ref U41);
                rw.Single(ref U42);
                rw.Int32(ref U43);
                rw.Int32(ref U44);
                rw.Single(ref U45);
                rw.Int32(ref U46);
                rw.Int32(ref U47);
                rw.Single(ref U48);
                rw.Int32(ref U49);
                rw.Int32(ref U50);
                rw.Single(ref U51);
                rw.Int32(ref U52);
                rw.Int32(ref U53);
                rw.Single(ref U54);
                rw.Int32(ref U55);
                rw.Int32(ref U56);
                rw.Single(ref U57);
                rw.Int32(ref U58);
                rw.Int32(ref U59);
                rw.Single(ref U60);
                rw.Int32(ref U61);
                rw.Int32(ref U62);
                rw.Single(ref U63);
                rw.Int32(ref U64);
                rw.Int32(ref U65);
                rw.NodeRef<CFuncKeysReal>(ref U66);
                rw.NodeRef<CFuncKeysReal>(ref U67);
                rw.NodeRef<CFuncKeysReal>(ref U68);
            }
        }

        [Chunk(0x090EF001)]
        public partial class Chunk090EF001 : Chunk<CPlugVehicleCameraRace3Model>
        {
            public override uint Id => 0x090EF001;

            public float U01;

            public override void ReadWrite(CPlugVehicleCameraRace3Model n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x090EF002)]
        public partial class Chunk090EF002 : Chunk<CPlugVehicleCameraRace3Model>
        {
            public override uint Id => 0x090EF002;

            public float U01;
            public float U02;

            public override void ReadWrite(CPlugVehicleCameraRace3Model n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x090EF003)]
        public partial class Chunk090EF003 : Chunk<CPlugVehicleCameraRace3Model>
        {
            public override uint Id => 0x090EF003;

            public bool U01;
            public bool U02;

            public override void ReadWrite(CPlugVehicleCameraRace3Model n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
            }
        }

        [Chunk(0x090EF004)]
        public partial class Chunk090EF004 : Chunk<CPlugVehicleCameraRace3Model>
        {
            public override uint Id => 0x090EF004;

            public string? U01;

            public override void ReadWrite(CPlugVehicleCameraRace3Model n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        [Chunk(0x090EF005)]
        public partial class Chunk090EF005 : Chunk<CPlugVehicleCameraRace3Model>, IVersionable
        {
            public override uint Id => 0x090EF005;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public int U04;
            public int U05;
            public int U06;
            public float U07;
            public float U08;
            public float U09;
            public int U10;
            public int U11;
            public float U12;
            public int U13;
            public int U14;
            public float U15;
            public int U16;
            public int U17;
            public float U18;
            public int U19;
            public int U20;
            public float U21;
            public float U22;
            public int U23;
            public int U24;
            public float U25;
            public float U26;
            public float U27;
            public int U28;
            public int U29;
            public float U30;
            public int U31;
            public int U32;
            public float U33;
            public float U34;
            public int U35;
            public int U36;
            public float U37;
            public float U38;
            public float U39;
            public float U40;
            public float U41;
            public float U42;
            public int U43;
            public int U44;
            public float U45;
            public int U46;
            public int U47;
            public float U48;
            public int U49;
            public int U50;
            public float U51;
            public int U52;
            public int U53;
            public float U54;
            public int U55;
            public int U56;
            public float U57;
            public int U58;
            public int U59;
            public float U60;
            public int U61;
            public int U62;
            public float U63;
            public int U64;
            public int U65;
            public CFuncKeysReal? U66;
            public CFuncKeysReal? U67;
            public CFuncKeysReal? U68;
            public CFuncKeysReal? U69;
            public float U70;
            public float U71;
            public float U72;
            public float U73;
            public float U74;
            public int U75;
            public int U76;
            public float U77;
            public int U78;
            public int U79;
            public float U80;
            public int U81;
            public int U82;

            public override void ReadWrite(CPlugVehicleCameraRace3Model n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Int32(ref U10);
                rw.Int32(ref U11);
                rw.Single(ref U12);
                rw.Int32(ref U13);
                rw.Int32(ref U14);
                rw.Single(ref U15);
                rw.Int32(ref U16);
                rw.Int32(ref U17);
                rw.Single(ref U18);
                rw.Int32(ref U19);
                rw.Int32(ref U20);
                rw.Single(ref U21);
                rw.Single(ref U22);
                rw.Int32(ref U23);
                rw.Int32(ref U24);
                rw.Single(ref U25);
                rw.Single(ref U26);
                rw.Single(ref U27);
                rw.Int32(ref U28);
                rw.Int32(ref U29);
                rw.Single(ref U30);
                rw.Int32(ref U31);
                rw.Int32(ref U32);
                rw.Single(ref U33);
                rw.Single(ref U34);
                rw.Int32(ref U35);
                rw.Int32(ref U36);
                rw.Single(ref U37);
                rw.Single(ref U38);
                rw.Single(ref U39);
                rw.Single(ref U40);
                rw.Single(ref U41);
                rw.Single(ref U42);
                rw.Int32(ref U43);
                rw.Int32(ref U44);
                rw.Single(ref U45);
                rw.Int32(ref U46);
                rw.Int32(ref U47);
                rw.Single(ref U48);
                rw.Int32(ref U49);
                rw.Int32(ref U50);
                rw.Single(ref U51);
                rw.Int32(ref U52);
                rw.Int32(ref U53);
                rw.Single(ref U54);
                rw.Int32(ref U55);
                rw.Int32(ref U56);
                rw.Single(ref U57);
                rw.Int32(ref U58);
                rw.Int32(ref U59);
                rw.Single(ref U60);
                rw.Int32(ref U61);
                rw.Int32(ref U62);
                rw.Single(ref U63);
                rw.Int32(ref U64);
                rw.Int32(ref U65);
                rw.NodeRef<CFuncKeysReal>(ref U66);
                rw.NodeRef<CFuncKeysReal>(ref U67);
                rw.NodeRef<CFuncKeysReal>(ref U68);
                if (Version >= 2)
                {
                    rw.NodeRef<CFuncKeysReal>(ref U69);
                    if (Version >= 3)
                    {
                        rw.Single(ref U70);
                        if (Version >= 5)
                        {
                            rw.Single(ref U71);
                            rw.Single(ref U72);
                            rw.Single(ref U73);
                            if (Version >= 6)
                            {
                                rw.Single(ref U74);
                                rw.Int32(ref U75);
                                rw.Int32(ref U76);
                                rw.Single(ref U77);
                                rw.Int32(ref U78);
                                rw.Int32(ref U79);
                                rw.Single(ref U80);
                                rw.Int32(ref U81);
                                rw.Int32(ref U82);
                            }
                        }
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090EF000 => new Chunk090EF000(),
            0x090EF001 => new Chunk090EF001(),
            0x090EF002 => new Chunk090EF002(),
            0x090EF003 => new Chunk090EF003(),
            0x090EF004 => new Chunk090EF004(),
            0x090EF005 => new Chunk090EF005(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0901D000)]
    public partial class CPlugLight : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0901D000;

        private GxLight? light;
        [AppliedWithChunk<Chunk0901D000>]
        [AppliedWithChunk<Chunk0901D002>]
        [AppliedWithChunk<Chunk0901D004>]
        public GxLight? Light { get => light; set => light = value; }

        private CFuncLight? funcLight;
        [AppliedWithChunk<Chunk0901D000>]
        [AppliedWithChunk<Chunk0901D002>]
        public CFuncLight? FuncLight { get => funcLight; set => funcLight = value; }

        private CPlugBitmap? bitmapFlare;
        [AppliedWithChunk<Chunk0901D000>]
        [AppliedWithChunk<Chunk0901D002>]
        public CPlugBitmap? BitmapFlare { get => bitmapFlareFile?.GetNode(ref bitmapFlare) ?? bitmapFlare; set => bitmapFlare = value; }
        private Components.GbxRefTableFile? bitmapFlareFile;
        public Components.GbxRefTableFile? BitmapFlareFile { get => bitmapFlareFile; set => bitmapFlareFile = value; }
        public CPlugBitmap? GetBitmapFlare(GbxReadSettings settings = default, bool exceptions = false) => bitmapFlareFile?.GetNode(ref bitmapFlare, settings, exceptions) ?? bitmapFlare;

        private CPlugBitmap? bitmapProjector;
        [AppliedWithChunk<Chunk0901D000>]
        [AppliedWithChunk<Chunk0901D002>]
        public CPlugBitmap? BitmapProjector { get => bitmapProjectorFile?.GetNode(ref bitmapProjector) ?? bitmapProjector; set => bitmapProjector = value; }
        private Components.GbxRefTableFile? bitmapProjectorFile;
        public Components.GbxRefTableFile? BitmapProjectorFile { get => bitmapProjectorFile; set => bitmapProjectorFile = value; }
        public CPlugBitmap? GetBitmapProjector(GbxReadSettings settings = default, bool exceptions = false) => bitmapProjectorFile?.GetNode(ref bitmapProjector, settings, exceptions) ?? bitmapProjector;

        private EFlags flags;
        [AppliedWithChunk<Chunk0901D002>]
        public EFlags Flags { get => flags; set => flags = value; }

        private CPlugFileImg? imageAnim;
        [AppliedWithChunk<Chunk0901D003>]
        public CPlugFileImg? ImageAnim { get => imageAnim; set => imageAnim = value; }

        private float animPeriodMin;
        [AppliedWithChunk<Chunk0901D003>]
        public float AnimPeriodMin { get => animPeriodMin; set => animPeriodMin = value; }

        private float animPeriodMax;
        [AppliedWithChunk<Chunk0901D003>]
        public float AnimPeriodMax { get => animPeriodMax; set => animPeriodMax = value; }

        private string? animTimerName;
        [AppliedWithChunk<Chunk0901D003>]
        public string? AnimTimerName { get => animTimerName; set => animTimerName = value; }

        [Chunk(0x0901D000)]
        public partial class Chunk0901D000 : Chunk<CPlugLight>
        {
            public override uint Id => 0x0901D000;


            public override void ReadWrite(CPlugLight n, GbxReaderWriter rw)
            {
                rw.NodeRef<GxLight>(ref n.light);
                rw.NodeRef<CFuncLight>(ref n.funcLight);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapFlare, ref n.bitmapFlareFile);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapProjector, ref n.bitmapProjectorFile);
            }
        }

        [Chunk(0x0901D002)]
        public partial class Chunk0901D002 : Chunk0901D000
        {
            public override uint Id => 0x0901D002;


            public override void ReadWrite(CPlugLight n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.EnumInt32<EFlags>(ref n.flags);
            }
        }

        [Chunk(0x0901D003)]
        public partial class Chunk0901D003 : Chunk<CPlugLight>, IVersionable
        {
            public override uint Id => 0x0901D003;

            public int Version { get; set; }


            public override void ReadWrite(CPlugLight n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugFileImg>(ref n.imageAnim);
                rw.Single(ref n.animPeriodMin);
                rw.Single(ref n.animPeriodMax);
                if (Version >= 1)
                {
                    rw.Id(ref n.animTimerName);
                }
            }
        }

        [Chunk(0x0901D004)]
        public partial class Chunk0901D004 : Chunk<CPlugLight>, IVersionable
        {
            public override uint Id => 0x0901D004;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;

            public override void ReadWrite(CPlugLight n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<GxLight>(ref n.light);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
            }
        }

        public enum EFlags
        {
            None,
            NightOnly,
            ReflectByGround,
            DuplicateGxLight = 4,
            SceneLightOnlyWhenTreeVisible = 8,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0901D000 => new Chunk0901D000(),
            0x0901D002 => new Chunk0901D002(),
            0x0901D003 => new Chunk0901D003(),
            0x0901D004 => new Chunk0901D004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0900F000)]
    public partial class CPlugSurfaceGeom : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0900F000;

        [Chunk(0x0900C000)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk0900C000 : Chunk<CPlugSurfaceGeom>
        {
            public override uint Id => 0x0900C000;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC;

            public string? U01;

            public override void ReadWrite(CPlugSurfaceGeom n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        [Chunk(0x0900C001)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX)]
        public partial class Chunk0900C001 : Chunk<CPlugSurfaceGeom>
        {
            public override uint Id => 0x0900C001;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX;

            public bool U01;

            public override void ReadWrite(CPlugSurfaceGeom n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0900D002)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk0900D002 : Chunk<CPlugSurfaceGeom>
        {
            public override uint Id => 0x0900D002;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC;

        }

        [Chunk(0x0900F002)]
        public partial class Chunk0900F002 : Chunk<CPlugSurfaceGeom>
        {
            public override uint Id => 0x0900F002;

        }

        [Chunk(0x0900F004)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk0900F004 : Chunk<CPlugSurfaceGeom>
        {
            public override uint Id => 0x0900F004;

            public override GameVersion GameVersion => GameVersion.TMF;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0900C000 => new Chunk0900C000(),
            0x0900C001 => new Chunk0900C001(),
            0x0900D002 => new Chunk0900D002(),
            0x0900F002 => new Chunk0900F002(),
            0x0900F004 => new Chunk0900F004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09135000)]
    public partial class CPlugAnimClip : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09135000;
    }

    [Class(0x09104000)]
    public partial class CPlugTriggerAction : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x09104000;

        private int u01;
        public int U01 { get => u01; set => u01 = value; }

        private float u02;
        public float U02 { get => u02; set => u02 = value; }

        private float u03;
        public float U03 { get => u03; set => u03 = value; }

        private float u04;
        public float U04 { get => u04; set => u04 = value; }

        private float u05;
        public float U05 { get => u05; set => u05 = value; }

        private int u06;
        public int U06 { get => u06; set => u06 = value; }

        private int u07;
        public int U07 { get => u07; set => u07 = value; }

        private int u08;
        public int U08 { get => u08; set => u08 = value; }

        private int u09;
        public int U09 { get => u09; set => u09 = value; }

        private float u10;
        public float U10 { get => u10; set => u10 = value; }

        private float u11;
        public float U11 { get => u11; set => u11 = value; }

        private float u12;
        public float U12 { get => u12; set => u12 = value; }

        private float u13;
        public float U13 { get => u13; set => u13 = value; }

        private float u14;
        public float U14 { get => u14; set => u14 = value; }

        private float u15;
        public float U15 { get => u15; set => u15 = value; }

        private string? u16;
        public string? U16 { get => u16; set => u16 = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            if (v >= 5)
            {
                rw.Int32(ref u01);
            }
            if (v >= 4)
            {
                rw.Single(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
            }
            if (v >= 3)
            {
                rw.Int32(ref u06);
            }
            if (v >= 2)
            {
                rw.Int32(ref u07);
            }
            if (v >= 1)
            {
                rw.Int32(ref u08);
                rw.Int32(ref u09);
            }
            rw.Single(ref u10);
            rw.Single(ref u11);
            rw.Single(ref u12);
            rw.Single(ref u13);
            rw.Single(ref u14);
            rw.Single(ref u15);
            rw.Id(ref u16);
        }
    }

    [Class(0x09115000)]
    public partial class CPlugVisEntFxModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09115000;

        [Chunk(0x09115000)]
        public partial class Chunk09115000 : Chunk<CPlugVisEntFxModel>, IVersionable
        {
            public override uint Id => 0x09115000;

            public int Version { get; set; }

            public CPlugParticleEmitterModel? U01;
            public Components.GbxRefTableFile? U01File;
            public CPlugParticleEmitterModel? U02;
            public Components.GbxRefTableFile? U02File;
            public CPlugParticleEmitterModel? U03;
            public Components.GbxRefTableFile? U03File;
            public CPlugParticleEmitterModel? U04;
            public Components.GbxRefTableFile? U04File;
            public CFuncKeysReal? U05;
            public CFuncKeysReal? U06;
            public float U07;
            public float U08;
            public float U09;
            public GxLightBall? U10;

            public override void ReadWrite(CPlugVisEntFxModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugParticleEmitterModel>(ref U01, ref U01File);
                rw.NodeRef<CPlugParticleEmitterModel>(ref U02, ref U02File);
                rw.NodeRef<CPlugParticleEmitterModel>(ref U03, ref U03File);
                rw.NodeRef<CPlugParticleEmitterModel>(ref U04, ref U04File);
                rw.NodeRef<CFuncKeysReal>(ref U05);
                rw.NodeRef<CFuncKeysReal>(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.NodeRef<GxLightBall>(ref U10);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09115000 => new Chunk09115000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09021000)]
    public partial class CPlugBitmapRenderLightFromMap : CPlugBitmapRender, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09021000;

        private int objectCountPerAxisMin;
        [AppliedWithChunk<Chunk09021001>]
        public int ObjectCountPerAxisMin { get => objectCountPerAxisMin; set => objectCountPerAxisMin = value; }

        private int objectCountPerAxisMax;
        [AppliedWithChunk<Chunk09021001>]
        public int ObjectCountPerAxisMax { get => objectCountPerAxisMax; set => objectCountPerAxisMax = value; }

        private float cameraNearZ_FactorInObject;
        [AppliedWithChunk<Chunk09021001>]
        public float CameraNearZ_FactorInObject { get => cameraNearZ_FactorInObject; set => cameraNearZ_FactorInObject = value; }

        private float cameraFarZ_ToAdd;
        [AppliedWithChunk<Chunk09021001>]
        public float CameraFarZ_ToAdd { get => cameraFarZ_ToAdd; set => cameraFarZ_ToAdd = value; }

        private float remapMin_Night;
        [AppliedWithChunk<Chunk09021001>]
        public float RemapMin_Night { get => remapMin_Night; set => remapMin_Night = value; }

        private float remapMax_Night;
        [AppliedWithChunk<Chunk09021001>]
        public float RemapMax_Night { get => remapMax_Night; set => remapMax_Night = value; }

        private float remapMin_DayAmb;
        [AppliedWithChunk<Chunk09021001>]
        public float RemapMin_DayAmb { get => remapMin_DayAmb; set => remapMin_DayAmb = value; }

        private float remapMax_DayAmb;
        [AppliedWithChunk<Chunk09021001>]
        public float RemapMax_DayAmb { get => remapMax_DayAmb; set => remapMax_DayAmb = value; }

        private float remapMin_DayDir;
        [AppliedWithChunk<Chunk09021001>]
        public float RemapMin_DayDir { get => remapMin_DayDir; set => remapMin_DayDir = value; }

        private float remapMax_DayDir;
        [AppliedWithChunk<Chunk09021001>]
        public float RemapMax_DayDir { get => remapMax_DayDir; set => remapMax_DayDir = value; }

        [Chunk(0x09021001)]
        public partial class Chunk09021001 : Chunk<CPlugBitmapRenderLightFromMap>
        {
            public override uint Id => 0x09021001;


            public override void ReadWrite(CPlugBitmapRenderLightFromMap n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.objectCountPerAxisMin);
                rw.Int32(ref n.objectCountPerAxisMax);
                rw.Single(ref n.cameraNearZ_FactorInObject);
                rw.Single(ref n.cameraFarZ_ToAdd);
                rw.Single(ref n.remapMin_Night);
                rw.Single(ref n.remapMax_Night);
                rw.Single(ref n.remapMin_DayAmb);
                rw.Single(ref n.remapMax_DayAmb);
                rw.Single(ref n.remapMin_DayDir);
                rw.Single(ref n.remapMax_DayDir);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09021001 => new Chunk09021001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09182000)]
    public partial class CPlugCloudsParam : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09182000;

        private Vec2[]? points;
        [AppliedWithChunk<Chunk09182001>]
        public Vec2[]? Points { get => points; set => points = value; }

        [Chunk(0x09182001)]
        public partial class Chunk09182001 : Chunk<CPlugCloudsParam>
        {
            public override uint Id => 0x09182001;


            public override void ReadWrite(CPlugCloudsParam n, GbxReaderWriter rw)
            {
                rw.Array<Vec2>(ref n.points!);
            }
        }

        [Chunk(0x09182002)]
        public partial class Chunk09182002 : Chunk<CPlugCloudsParam>
        {
            public override uint Id => 0x09182002;

            public int U01;
            public int U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public int U08;
            public int U09;

            public override void ReadWrite(CPlugCloudsParam n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Int32(ref U08);
                rw.Int32(ref U09);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09182001 => new Chunk09182001(),
            0x09182002 => new Chunk09182002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0903B000)]
    public partial class CPlugVisualGrid : CPlugVisual3D, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0903B000;

        private int nbPointX;
        [AppliedWithChunk<Chunk0903B000>]
        public int NbPointX { get => nbPointX; set => nbPointX = value; }

        private int nbPointZ;
        [AppliedWithChunk<Chunk0903B000>]
        public int NbPointZ { get => nbPointZ; set => nbPointZ = value; }

        private float rangeX;
        [AppliedWithChunk<Chunk0903B000>]
        public float RangeX { get => rangeX; set => rangeX = value; }

        private float rangeZ;
        [AppliedWithChunk<Chunk0903B000>]
        public float RangeZ { get => rangeZ; set => rangeZ = value; }

        [Chunk(0x0903B000)]
        public partial class Chunk0903B000 : Chunk<CPlugVisualGrid>
        {
            public override uint Id => 0x0903B000;


            public override void ReadWrite(CPlugVisualGrid n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.nbPointX);
                rw.Int32(ref n.nbPointZ);
                rw.Single(ref n.rangeX);
                rw.Single(ref n.rangeZ);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0903B000 => new Chunk0903B000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0915D000)]
    public partial class CPlugGameSkinAndFolder : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0915D000;

        [Chunk(0x0915D000)]
        public partial class Chunk0915D000 : Chunk<CPlugGameSkinAndFolder>
        {
            public override uint Id => 0x0915D000;

            public override bool Ignore => true;

        }

        [Chunk(0x0915D001)]
        public partial class Chunk0915D001 : Chunk<CPlugGameSkinAndFolder>
        {
            public override uint Id => 0x0915D001;

            public string? U01;

            public override void ReadWrite(CPlugGameSkinAndFolder n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0915D000 => new Chunk0915D000(),
            0x0915D001 => new Chunk0915D001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09061000)]
    public partial class CPlugLocatedSound : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09061000;

        private CPlugSound? sound;
        [AppliedWithChunk<Chunk09061000>]
        public CPlugSound? Sound { get => soundFile?.GetNode(ref sound) ?? sound; set => sound = value; }
        private Components.GbxRefTableFile? soundFile;
        public Components.GbxRefTableFile? SoundFile { get => soundFile; set => soundFile = value; }
        public CPlugSound? GetSound(GbxReadSettings settings = default, bool exceptions = false) => soundFile?.GetNode(ref sound, settings, exceptions) ?? sound;

        private Iso4 loc;
        [AppliedWithChunk<Chunk09061000>]
        public Iso4 Loc { get => loc; set => loc = value; }

        [Chunk(0x09061000)]
        public partial class Chunk09061000 : Chunk<CPlugLocatedSound>
        {
            public override uint Id => 0x09061000;


            public override void ReadWrite(CPlugLocatedSound n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugSound>(ref n.sound, ref n.soundFile);
                rw.Iso4(ref n.loc);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09061000 => new Chunk09061000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0904F000)]
    public partial class CPlugTree : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0904F000;

        private List<CPlugTree> children = new List<CPlugTree>();
        [AppliedWithChunk<Chunk0904F006>]
        public List<CPlugTree> Children { get => children; set => children = value; }

        private CFuncTree? funcTree;
        [AppliedWithChunk<Chunk0904F011>]
        public CFuncTree? FuncTree { get => funcTree; set => funcTree = value; }

        private CPlugVisual? visual;
        [AppliedWithChunk<Chunk0904F016>]
        public CPlugVisual? Visual { get => visual; set => visual = value; }

        private CPlug? shader;
        [AppliedWithChunk<Chunk0904F016>]
        public CPlug? Shader { get => shaderFile?.GetNode(ref shader) ?? shader; set => shader = value; }
        private Components.GbxRefTableFile? shaderFile;
        public Components.GbxRefTableFile? ShaderFile { get => shaderFile; set => shaderFile = value; }
        public CPlug? GetShader(GbxReadSettings settings = default, bool exceptions = false) => shaderFile?.GetNode(ref shader, settings, exceptions) ?? shader;

        private CPlug? surface;
        [AppliedWithChunk<Chunk0904F016>]
        public CPlug? Surface { get => surface; set => surface = value; }

        private CPlugTreeGenerator? generator;
        [AppliedWithChunk<Chunk0904F016>]
        public CPlugTreeGenerator? Generator { get => generator; set => generator = value; }

        [Chunk(0x0904F006)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0904F006 : Chunk<CPlugTree>
        {
            public override uint Id => 0x0904F006;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CPlugTree n, GbxReaderWriter rw)
            {
                rw.ListNodeRef_deprec<CPlugTree>(ref n.children!);
            }
        }

        [Chunk(0x0904F00C)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX)]
        public partial class Chunk0904F00C : Chunk<CPlugTree>
        {
            public override uint Id => 0x0904F00C;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX;

            public int U01;

            public override void ReadWrite(CPlugTree n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01); // could be array of Ids
                if (U01>0)
                {
                    throw new ("");
                }
            }
        }

        [Chunk(0x0904F00D)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0904F00D : Chunk<CPlugTree>
        {
            public override uint Id => 0x0904F00D;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;

            public string? U01;
        }

        [Chunk(0x0904F011, "FuncTree")]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0904F011 : Chunk<CPlugTree>
        {
            public override uint Id => 0x0904F011;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CPlugTree n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncTree>(ref n.funcTree);
            }
        }

        [Chunk(0x0904F015, "flags+location, TM1.0")]
        [ChunkGameVersion(GameVersion.TM10)]
        public partial class Chunk0904F015 : Chunk<CPlugTree>
        {
            public override uint Id => 0x0904F015;

            public override GameVersion GameVersion => GameVersion.TM10;

        }

        [Chunk(0x0904F016, "properties")]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0904F016 : Chunk<CPlugTree>
        {
            public override uint Id => 0x0904F016;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CPlugTree n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugVisual>(ref n.visual);
                rw.NodeRef<CPlug>(ref n.shader, ref n.shaderFile);
                rw.NodeRef<CPlug>(ref n.surface);
                rw.NodeRef<CPlugTreeGenerator>(ref n.generator);
            }
        }

        [Chunk(0x0904F017)]
        public partial class Chunk0904F017 : Chunk<CPlugTree>
        {
            public override uint Id => 0x0904F017;

            public CPlugVisual? U01;

            public override void ReadWrite(CPlugTree n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugVisual>(ref U01);
            }
        }

        [Chunk(0x0904F018, "flags+location, unused")]
        public partial class Chunk0904F018 : Chunk<CPlugTree>
        {
            public override uint Id => 0x0904F018;

        }

        [Chunk(0x0904F019, "flags+location, TMSX")]
        [ChunkGameVersion(GameVersion.TMSX)]
        public partial class Chunk0904F019 : Chunk<CPlugTree>
        {
            public override uint Id => 0x0904F019;

            public override GameVersion GameVersion => GameVersion.TMSX;

        }

        [Chunk(0x0904F01A, "flags+location, latest")]
        [ChunkGameVersion(GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0904F01A : Chunk<CPlugTree>
        {
            public override uint Id => 0x0904F01A;

            public override GameVersion GameVersion => GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0904F006 => new Chunk0904F006(),
            0x0904F00C => new Chunk0904F00C(),
            0x0904F00D => new Chunk0904F00D(),
            0x0904F011 => new Chunk0904F011(),
            0x0904F015 => new Chunk0904F015(),
            0x0904F016 => new Chunk0904F016(),
            0x0904F017 => new Chunk0904F017(),
            0x0904F018 => new Chunk0904F018(),
            0x0904F019 => new Chunk0904F019(),
            0x0904F01A => new Chunk0904F01A(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090BF000)]
    public partial class CPlugWeatherModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090BF000;

        private CPlugWeather[]? weathers;
        [AppliedWithChunk<Chunk090BF001>]
        public CPlugWeather[]? Weathers { get => weathers; set => weathers = value; }

        private CPlugBitmap? bitmapSpecularDir;
        [AppliedWithChunk<Chunk090BF001>]
        public CPlugBitmap? BitmapSpecularDir { get => bitmapSpecularDir; set => bitmapSpecularDir = value; }

        private CFuncDayTime? funcDayTime;
        [AppliedWithChunk<Chunk090BF002>]
        public CFuncDayTime? FuncDayTime { get => funcDayTimeFile?.GetNode(ref funcDayTime) ?? funcDayTime; set => funcDayTime = value; }
        private Components.GbxRefTableFile? funcDayTimeFile;
        public Components.GbxRefTableFile? FuncDayTimeFile { get => funcDayTimeFile; set => funcDayTimeFile = value; }
        public CFuncDayTime? GetFuncDayTime(GbxReadSettings settings = default, bool exceptions = false) => funcDayTimeFile?.GetNode(ref funcDayTime, settings, exceptions) ?? funcDayTime;

        private CPlugBitmap? bitmapWaterFog;
        [AppliedWithChunk<Chunk090BF003>]
        public CPlugBitmap? BitmapWaterFog { get => bitmapWaterFogFile?.GetNode(ref bitmapWaterFog) ?? bitmapWaterFog; set => bitmapWaterFog = value; }
        private Components.GbxRefTableFile? bitmapWaterFogFile;
        public Components.GbxRefTableFile? BitmapWaterFogFile { get => bitmapWaterFogFile; set => bitmapWaterFogFile = value; }
        public CPlugBitmap? GetBitmapWaterFog(GbxReadSettings settings = default, bool exceptions = false) => bitmapWaterFogFile?.GetNode(ref bitmapWaterFog, settings, exceptions) ?? bitmapWaterFog;

        private CPlugMoodSetting? moodSetting;
        [AppliedWithChunk<Chunk090BF004>]
        public CPlugMoodSetting? MoodSetting { get => moodSettingFile?.GetNode(ref moodSetting) ?? moodSetting; set => moodSetting = value; }
        private Components.GbxRefTableFile? moodSettingFile;
        public Components.GbxRefTableFile? MoodSettingFile { get => moodSettingFile; set => moodSettingFile = value; }
        public CPlugMoodSetting? GetMoodSetting(GbxReadSettings settings = default, bool exceptions = false) => moodSettingFile?.GetNode(ref moodSetting, settings, exceptions) ?? moodSetting;

        [Chunk(0x090BF001)]
        public partial class Chunk090BF001 : Chunk<CPlugWeatherModel>
        {
            public override uint Id => 0x090BF001;


            public override void ReadWrite(CPlugWeatherModel n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CPlugWeather>(ref n.weathers!);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapSpecularDir);
            }
        }

        [Chunk(0x090BF002)]
        public partial class Chunk090BF002 : Chunk<CPlugWeatherModel>
        {
            public override uint Id => 0x090BF002;


            public override void ReadWrite(CPlugWeatherModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncDayTime>(ref n.funcDayTime, ref n.funcDayTimeFile);
            }
        }

        [Chunk(0x090BF003)]
        public partial class Chunk090BF003 : Chunk<CPlugWeatherModel>
        {
            public override uint Id => 0x090BF003;


            public override void ReadWrite(CPlugWeatherModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugBitmap>(ref n.bitmapWaterFog, ref n.bitmapWaterFogFile);
            }
        }

        [Chunk(0x090BF004)]
        public partial class Chunk090BF004 : Chunk<CPlugWeatherModel>
        {
            public override uint Id => 0x090BF004;


            public override void ReadWrite(CPlugWeatherModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugMoodSetting>(ref n.moodSetting, ref n.moodSettingFile);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090BF001 => new Chunk090BF001(),
            0x090BF002 => new Chunk090BF002(),
            0x090BF003 => new Chunk090BF003(),
            0x090BF004 => new Chunk090BF004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090C5000)]
    public partial class CPlugParticleGpuSpawn : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090C5000;

        private ParticleGpuSpawn? spawn;
        [AppliedWithChunk<Chunk090C5000>]
        public ParticleGpuSpawn? Spawn { get => spawn; set => spawn = value; }

        [Chunk(0x090C5000)]
        public partial class Chunk090C5000 : Chunk<CPlugParticleGpuSpawn>, IVersionable
        {
            public override uint Id => 0x090C5000;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CPlugParticleGpuSpawn n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version == 0)
                {
                    rw.Int32(ref U01);
                }
                if (Version >= 1)
                {
                    rw.ReadableWritable<ParticleGpuSpawn>(ref n.spawn);
                }
            }
        }

        public sealed partial class ParticleGpuSpawn : IReadableWritable
        {

            private int version = 4;
            public int Version { get => version; set => version = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            private bool u06;
            public bool U06 { get => u06; set => u06 = value; }

            private float u07;
            public float U07 { get => u07; set => u07 = value; }

            private float u08;
            public float U08 { get => u08; set => u08 = value; }

            private float u09;
            public float U09 { get => u09; set => u09 = value; }

            private float u10;
            public float U10 { get => u10; set => u10 = value; }

            private float u11;
            public float U11 { get => u11; set => u11 = value; }

            private float u12;
            public float U12 { get => u12; set => u12 = value; }

            private float u13;
            public float U13 { get => u13; set => u13 = value; }

            private float u14;
            public float U14 { get => u14; set => u14 = value; }

            private int u15;
            public int U15 { get => u15; set => u15 = value; }

            private float u16;
            public float U16 { get => u16; set => u16 = value; }

            private float u17;
            public float U17 { get => u17; set => u17 = value; }

            private float u18;
            public float U18 { get => u18; set => u18 = value; }

            private float u19;
            public float U19 { get => u19; set => u19 = value; }

            private float u20;
            public float U20 { get => u20; set => u20 = value; }

            private float u21;
            public float U21 { get => u21; set => u21 = value; }

            private float u22;
            public float U22 { get => u22; set => u22 = value; }

            private float u23;
            public float U23 { get => u23; set => u23 = value; }

            private float u24;
            public float U24 { get => u24; set => u24 = value; }

            private float u25;
            public float U25 { get => u25; set => u25 = value; }

            private float u26;
            public float U26 { get => u26; set => u26 = value; }

            private float u27;
            public float U27 { get => u27; set => u27 = value; }

            private BoxAligned u28;
            public BoxAligned U28 { get => u28; set => u28 = value; }

            private float u29;
            public float U29 { get => u29; set => u29 = value; }

            private float u30;
            public float U30 { get => u30; set => u30 = value; }

            private float u31;
            public float U31 { get => u31; set => u31 = value; }

            private float u32;
            public float U32 { get => u32; set => u32 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                rw.Int32(ref u01);
                if (Version>=2)
                {
                    rw.Int32(ref u02);
                }
                rw.Int32(ref u03);
                rw.Single(ref u04);
                if (Version>=3)
                {
                    rw.Single(ref u05);
                }
                if (Version>=4)
                {
                    rw.Boolean(ref u06);
                    rw.Single(ref u07);
                    rw.Single(ref u08);
                    rw.Single(ref u09);
                }
                rw.Single(ref u10);
                rw.Single(ref u11);
                rw.Single(ref u12);
                rw.Single(ref u13);
                rw.Single(ref u14);
                rw.Int32(ref u15);
                if (U15==1)
                {
                    rw.Single(ref u16);
                    rw.Single(ref u17);
                    rw.Single(ref u18);
                    rw.Single(ref u19);
                }
                if (U15==2)
                {
                    rw.Single(ref u20);
                    rw.Single(ref u21);
                    rw.Single(ref u22);
                    rw.Single(ref u23);
                    if (Version>=1)
                    {
                        rw.Single(ref u24);
                        rw.Single(ref u25);
                        rw.Single(ref u26);
                        rw.Single(ref u27);
                    }
                }
                if (U15==3)
                {
                    rw.BoxAligned(ref u28);
                }
                if (U15==4)
                {
                    rw.Single(ref u29);
                    rw.Single(ref u30);
                    rw.Single(ref u31);
                    rw.Single(ref u32);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090C5000 => new Chunk090C5000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09041000)]
    public partial class CPlugFileText : CPlugFile, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09041000;
    }

    [Class(0x09054000)]
    public partial class CPlugFileTextScript : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09054000;
    }

    [Class(0x090FE000)]
    public partial class CPlugMoodSetting : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090FE000;
    }

    [Class(0x090EC000)]
    public partial class CPlugVehiclePhyTunings : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090EC000;

        private CPlugVehiclePhyTuning[]? tuning;
        [AppliedWithChunk<Chunk090EC000>]
        public CPlugVehiclePhyTuning[]? Tuning { get => tuning; set => tuning = value; }

        private int tuningIndex;
        [AppliedWithChunk<Chunk090EC000>]
        public int TuningIndex { get => tuningIndex; set => tuningIndex = value; }

        [Chunk(0x090EC000)]
        public partial class Chunk090EC000 : Chunk<CPlugVehiclePhyTunings>
        {
            public override uint Id => 0x090EC000;


            public override void ReadWrite(CPlugVehiclePhyTunings n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CPlugVehiclePhyTuning>(ref n.tuning!);
                rw.Int32(ref n.tuningIndex);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090EC000 => new Chunk090EC000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0911F000)]
    public partial class CPlugEntRecordData : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0911F000;

        [Chunk(0x0911F000)]
        public partial class Chunk0911F000 : Chunk<CPlugEntRecordData>
        {
            public override uint Id => 0x0911F000;

        }

        public sealed partial class NoticeRecordDesc : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private uint? classId;
            public uint? ClassId { get => classId; set => classId = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Int32(ref u02);
                if (v >= 4)
                {
                    rw.UInt32(ref classId);
                }
            }
        }

        public sealed partial class EntRecordDesc : IReadableWritable
        {

            private uint classId;
            public uint ClassId { get => classId; set => classId = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private byte[]? u04;
            public byte[]? U04 { get => u04; set => u04 = value; }

            private int u05;
            public int U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.UInt32(ref classId);
                rw.Int32(ref u01);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
                rw.Data(ref u04);
                rw.Int32(ref u05);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0911F000 => new Chunk0911F000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090E1000)]
    public partial class CPlugFxWindOnTreeSprite : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090E1000;
    }

    [Class(0x090C6000)]
    public partial class CPlugParticleGpuModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090C6000;

        private CPlugBitmap? bitmap;
        [AppliedWithChunk<Chunk090C6002>]
        [AppliedWithChunk<Chunk090C6002>]
        public CPlugBitmap? Bitmap { get => bitmapFile?.GetNode(ref bitmap) ?? bitmap; set => bitmap = value; }
        private Components.GbxRefTableFile? bitmapFile;
        public Components.GbxRefTableFile? BitmapFile { get => bitmapFile; set => bitmapFile = value; }
        public CPlugBitmap? GetBitmap(GbxReadSettings settings = default, bool exceptions = false) => bitmapFile?.GetNode(ref bitmap, settings, exceptions) ?? bitmap;

        [Chunk(0x090C6000)]
        public partial class Chunk090C6000 : Chunk<CPlugParticleGpuModel>, IVersionable
        {
            public override uint Id => 0x090C6000;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public bool U08;
            public bool U09;

            public override void ReadWrite(CPlugParticleGpuModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                if (Version >= 2)
                {
                    rw.Single(ref U05);
                    rw.Single(ref U06);
                    if (Version >= 3)
                    {
                        rw.Single(ref U07);
                        if (Version >= 5)
                        {
                            rw.Boolean(ref U08);
                            if (Version >= 6)
                            {
                                rw.Boolean(ref U09);
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090C6001)]
        public partial class Chunk090C6001 : Chunk<CPlugParticleGpuModel>, IVersionable
        {
            public override uint Id => 0x090C6001;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public bool U03;
            public bool U04;
            public bool U05;

            public override void ReadWrite(CPlugParticleGpuModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                if (Version >= 1)
                {
                    rw.Boolean(ref U03);
                    rw.Boolean(ref U04);
                    if (Version >= 2)
                    {
                        rw.Boolean(ref U05);
                    }
                }
            }
        }

        [Chunk(0x090C6002)]
        public partial class Chunk090C6002 : Chunk<CPlugParticleGpuModel>, IVersionable
        {
            public override uint Id => 0x090C6002;

            public int Version { get; set; }

            public float U01;
            public bool U02;
            public string? U03;
            public bool U04;
            public float U05;
            public float U06;
            public float U07;
            public int U08;
            public int U09;
            public float U10;
            public float U11;
            public float U12;
            public float U13;
            public float U14;
            public float U15;
            public bool U16;
            public bool U17;
            public bool U18;
            public bool U19;
            public float U20;
            public CPlugBitmap? U21;
            public bool U22;
            public bool U23;
            public bool U24;
            public bool U25;
            public float U26;
            public float U27;
            public bool U28;
            public float U29;
            public bool U30;

            public override void ReadWrite(CPlugParticleGpuModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                if (Version <= 6)
                {
                    rw.NodeRef<CPlugBitmap>(ref n.bitmap, ref n.bitmapFile);
                }
                if (Version >= 7)
                {
                    rw.Boolean(ref U02);
                    if (!U02)
                    {
                        rw.NodeRef<CPlugBitmap>(ref n.bitmap, ref n.bitmapFile);
                    }
                    if (U02)
                    {
                        rw.String(ref U03);
                    }
                    if (Version >= 8)
                    {
                        rw.Boolean(ref U04);
                        rw.Single(ref U05);
                    }
                }
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Int32(ref U08);
                rw.Int32(ref U09);
                if (Version <= 2)
                {
                    rw.Single(ref U10);
                }
                if (Version >= 3)
                {
                    rw.Single(ref U11);
                    rw.Single(ref U12);
                    if (Version >= 4)
                    {
                        rw.Single(ref U13);
                    }
                }
                rw.Single(ref U14);
                rw.Single(ref U15);
                rw.Boolean(ref U16);
                if (Version >= 2)
                {
                    rw.Boolean(ref U17);
                    if (Version >= 5)
                    {
                        rw.Boolean(ref U18);
                        if (Version >= 6)
                        {
                            rw.Boolean(ref U19);
                            rw.Single(ref U20);
                            if (Version >= 9)
                            {
                                rw.NodeRef<CPlugBitmap>(ref U21);
                                rw.Boolean(ref U22);
                                rw.Boolean(ref U23);
                                rw.Boolean(ref U24);
                                rw.Boolean(ref U25);
                                rw.Single(ref U26);
                                if (Version >= 10)
                                {
                                    rw.Single(ref U27);
                                    rw.Boolean(ref U28);
                                    if (Version >= 11)
                                    {
                                        rw.Single(ref U29);
                                        rw.Boolean(ref U30);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090C6003)]
        public partial class Chunk090C6003 : Chunk<CPlugParticleGpuModel>, IVersionable
        {
            public override uint Id => 0x090C6003;

            public int Version { get; set; }

            public float U01;
            public float U02;

            public override void ReadWrite(CPlugParticleGpuModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090C6000 => new Chunk090C6000(),
            0x090C6001 => new Chunk090C6001(),
            0x090C6002 => new Chunk090C6002(),
            0x090C6003 => new Chunk090C6003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09179000)]
    public partial class NPlugTrigger_SSpecial : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x09179000;

        private CPlugSurface? triggerShape;
        public CPlugSurface? TriggerShape { get => triggerShapeFile?.GetNode(ref triggerShape) ?? triggerShape; set => triggerShape = value; }
        private Components.GbxRefTableFile? triggerShapeFile;
        public Components.GbxRefTableFile? TriggerShapeFile { get => triggerShapeFile; set => triggerShapeFile = value; }
        public CPlugSurface? GetTriggerShape(GbxReadSettings settings = default, bool exceptions = false) => triggerShapeFile?.GetNode(ref triggerShape, settings, exceptions) ?? triggerShape;

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.VersionInt32(this);
            rw.NodeRef<CPlugSurface>(ref triggerShape, ref triggerShapeFile);
        }
    }

    [Class(0x0907E000)]
    public partial class CPlugBitmapSampler : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0907E000;

        private string? name;
        [AppliedWithChunk<Chunk0907E002>]
        [AppliedWithChunk<Chunk0907E005>]
        [AppliedWithChunk<Chunk0907E006>]
        [AppliedWithChunk<Chunk0907E007>]
        [AppliedWithChunk<Chunk0907E008>]
        [AppliedWithChunk<Chunk0907E00B>]
        public string? Name { get => name; set => name = value; }

        private CPlugBitmap? bitmap;
        [AppliedWithChunk<Chunk0907E002>]
        [AppliedWithChunk<Chunk0907E005>]
        [AppliedWithChunk<Chunk0907E006>]
        [AppliedWithChunk<Chunk0907E007>]
        [AppliedWithChunk<Chunk0907E008>]
        [AppliedWithChunk<Chunk0907E00B>]
        public CPlugBitmap? Bitmap { get => bitmapFile?.GetNode(ref bitmap) ?? bitmap; set => bitmap = value; }
        private Components.GbxRefTableFile? bitmapFile;
        public Components.GbxRefTableFile? BitmapFile { get => bitmapFile; set => bitmapFile = value; }
        public CPlugBitmap? GetBitmap(GbxReadSettings settings = default, bool exceptions = false) => bitmapFile?.GetNode(ref bitmap, settings, exceptions) ?? bitmap;

        [Chunk(0x0907E002)]
        public partial class Chunk0907E002 : Chunk<CPlugBitmapSampler>
        {
            public override uint Id => 0x0907E002;

            public uint U01;
            public float U02;

            public override void ReadWrite(CPlugBitmapSampler n, GbxReaderWriter rw)
            {
                rw.Id(ref n.name);
                rw.NodeRef<CPlugBitmap>(ref n.bitmap, ref n.bitmapFile);
                rw.UInt32(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x0907E005)]
        public partial class Chunk0907E005 : Chunk0907E002
        {
            public override uint Id => 0x0907E005;

        }

        [Chunk(0x0907E006)]
        public partial class Chunk0907E006 : Chunk0907E002
        {
            public override uint Id => 0x0907E006;

        }

        [Chunk(0x0907E007)]
        public partial class Chunk0907E007 : Chunk0907E002
        {
            public override uint Id => 0x0907E007;

        }

        [Chunk(0x0907E008)]
        public partial class Chunk0907E008 : Chunk0907E002
        {
            public override uint Id => 0x0907E008;

        }

        [Chunk(0x0907E00B)]
        public partial class Chunk0907E00B : Chunk0907E008, IVersionable
        {
            public override uint Id => 0x0907E00B;

            public int Version { get; set; }


            public override void ReadWrite(CPlugBitmapSampler n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                base.ReadWrite(n, rw);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0907E002 => new Chunk0907E002(),
            0x0907E005 => new Chunk0907E005(),
            0x0907E006 => new Chunk0907E006(),
            0x0907E007 => new Chunk0907E007(),
            0x0907E008 => new Chunk0907E008(),
            0x0907E00B => new Chunk0907E00B(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09145000)]
    public partial class CPlugPrefab : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09145000;

        public sealed partial class EntRef : IReadableWritable
        {
        }
    }

    [Class(0x09091000)]
    public partial class CPlugBitmapRenderSub : CPlugBitmapRender, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09091000;

        private CPlugShader? shaderToForce;
        [AppliedWithChunk<Chunk09091000>]
        public CPlugShader? ShaderToForce { get => shaderToForce; set => shaderToForce = value; }

        [Chunk(0x09091000)]
        public partial class Chunk09091000 : Chunk<CPlugBitmapRenderSub>
        {
            public override uint Id => 0x09091000;


            public override void ReadWrite(CPlugBitmapRenderSub n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugShader>(ref n.shaderToForce);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09091000 => new Chunk09091000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090F8000)]
    public partial class CPlugAnimLocSimple : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090F8000;

        private int rotPeriod;
        [AppliedWithChunk<Chunk090F8000>]
        public int RotPeriod { get => rotPeriod; set => rotPeriod = value; }

        private int transPeriod;
        [AppliedWithChunk<Chunk090F8000>]
        public int TransPeriod { get => transPeriod; set => transPeriod = value; }

        private float transY;
        [AppliedWithChunk<Chunk090F8000>]
        public float TransY { get => transY; set => transY = value; }

        private int axis;
        [AppliedWithChunk<Chunk090F8000>]
        public int Axis { get => axis; set => axis = value; }

        private int rotPeriodMax;
        [AppliedWithChunk<Chunk090F8000>]
        public int RotPeriodMax { get => rotPeriodMax; set => rotPeriodMax = value; }

        private int transPeriodMax;
        [AppliedWithChunk<Chunk090F8000>]
        public int TransPeriodMax { get => transPeriodMax; set => transPeriodMax = value; }

        private byte rotFunc;
        [AppliedWithChunk<Chunk090F8000>]
        public byte RotFunc { get => rotFunc; set => rotFunc = value; }

        private float rotAngle;
        [AppliedWithChunk<Chunk090F8000>]
        public float RotAngle { get => rotAngle; set => rotAngle = value; }

        [Chunk(0x090F8000)]
        public partial class Chunk090F8000 : Chunk<CPlugAnimLocSimple>, IVersionable
        {
            public override uint Id => 0x090F8000;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CPlugAnimLocSimple n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.VersionInt32(this);
                rw.Int32(ref n.rotPeriod);
                rw.Int32(ref n.transPeriod);
                rw.Single(ref n.transY);
                if (Version >= 1)
                {
                    rw.Int32(ref n.axis);
                    if (Version >= 2)
                    {
                        rw.Int32(ref n.rotPeriodMax);
                        rw.Int32(ref n.transPeriodMax);
                        if (Version >= 3)
                        {
                            rw.Byte(ref n.rotFunc);
                            rw.Single(ref n.rotAngle);
                        }
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090F8000 => new Chunk090F8000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09086000)]
    public partial class CPlugBitmapRender : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09086000;

        private float fogCustomFarZ;
        [AppliedWithChunk<Chunk0908600A>]
        public float FogCustomFarZ { get => fogCustomFarZ; set => fogCustomFarZ = value; }

        private CPlugBitmap? bitmapClear;
        [AppliedWithChunk<Chunk0908600B>]
        public CPlugBitmap? BitmapClear { get => bitmapClear; set => bitmapClear = value; }

        private Vec2? bitmapClearUV;
        [AppliedWithChunk<Chunk0908600B>]
        public Vec2? BitmapClearUV { get => bitmapClearUV; set => bitmapClearUV = value; }

        private CPlugBitmapRenderSub? renderSub;
        [AppliedWithChunk<Chunk0908600C>]
        public CPlugBitmapRenderSub? RenderSub { get => renderSub; set => renderSub = value; }

        [Chunk(0x09086003)]
        public partial class Chunk09086003 : Chunk<CPlugBitmapRender>
        {
            public override uint Id => 0x09086003;

            public short U01;
            public short U02;
            public short U03;
            public short U04;

            public override void ReadWrite(CPlugBitmapRender n, GbxReaderWriter rw)
            {
                rw.Int16(ref U01);
                rw.Int16(ref U02);
                rw.Int16(ref U03);
                rw.Int16(ref U04);
            }
        }

        [Chunk(0x0908600A)]
        public partial class Chunk0908600A : Chunk<CPlugBitmapRender>
        {
            public override uint Id => 0x0908600A;


            public override void ReadWrite(CPlugBitmapRender n, GbxReaderWriter rw)
            {
                rw.Single(ref n.fogCustomFarZ);
            }
        }

        [Chunk(0x0908600B)]
        public partial class Chunk0908600B : Chunk<CPlugBitmapRender>
        {
            public override uint Id => 0x0908600B;

            public int U01;
            public uint U02;

            public override void ReadWrite(CPlugBitmapRender n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.UInt32(ref U02);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapClear);
                rw.Vec2(ref n.bitmapClearUV);
            }
        }

        [Chunk(0x0908600C)]
        public partial class Chunk0908600C : Chunk<CPlugBitmapRender>
        {
            public override uint Id => 0x0908600C;


            public override void ReadWrite(CPlugBitmapRender n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugBitmapRenderSub>(ref n.renderSub);
            }
        }

        [Chunk(0x0908600D)]
        public partial class Chunk0908600D : Chunk<CPlugBitmapRender>
        {
            public override uint Id => 0x0908600D;

            public uint U01;

            public override void ReadWrite(CPlugBitmapRender n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x0908600E)]
        public partial class Chunk0908600E : Chunk<CPlugBitmapRender>
        {
            public override uint Id => 0x0908600E;

            public uint U01;

            public override void ReadWrite(CPlugBitmapRender n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09086003 => new Chunk09086003(),
            0x0908600A => new Chunk0908600A(),
            0x0908600B => new Chunk0908600B(),
            0x0908600C => new Chunk0908600C(),
            0x0908600D => new Chunk0908600D(),
            0x0908600E => new Chunk0908600E(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090EB000)]
    public partial class CPlugVehiclePhyTuning : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090EB000;

        private string name = string.Empty;
        [AppliedWithChunk<Chunk090EB000>]
        public string Name { get => name; set => name = value; }

        [Chunk(0x090EB000)]
        public partial class Chunk090EB000 : Chunk<CPlugVehiclePhyTuning>
        {
            public override uint Id => 0x090EB000;

            public CFuncKeysReal? U01;
            public float U02;
        }

        [Chunk(0x090EB001)]
        public partial class Chunk090EB001 : Chunk<CPlugVehiclePhyTuning>
        {
            public override uint Id => 0x090EB001;

            public bool U01;

            public override void ReadWrite(CPlugVehiclePhyTuning n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090EB000 => new Chunk090EB000(),
            0x090EB001 => new Chunk090EB001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09107000)]
    public partial class CPlugCustomBeamModel : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x09107000;

        private string? bulletName;
        public string? BulletName { get => bulletName; set => bulletName = value; }

        private CPlugBeamEmitterSubModel[]? u01;
        public CPlugBeamEmitterSubModel[]? U01 { get => u01; set => u01 = value; }

        private CPlugParticleEmitterSubModel[]? u02;
        public CPlugParticleEmitterSubModel[]? U02 { get => u02; set => u02 = value; }

        private string? u03;
        public string? U03 { get => u03; set => u03 = value; }

        private string? u04;
        public string? U04 { get => u04; set => u04 = value; }

        private string? u05;
        public string? U05 { get => u05; set => u05 = value; }

        private float u06;
        public float U06 { get => u06; set => u06 = value; }

        private float u07;
        public float U07 { get => u07; set => u07 = value; }

        private float u08;
        public float U08 { get => u08; set => u08 = value; }

        private bool u09;
        public bool U09 { get => u09; set => u09 = value; }

        private bool u10;
        public bool U10 { get => u10; set => u10 = value; }

        private bool u11;
        public bool U11 { get => u11; set => u11 = value; }

        private float u12;
        public float U12 { get => u12; set => u12 = value; }

        private float u13;
        public float U13 { get => u13; set => u13 = value; }

        private int laserDamage;
        public int LaserDamage { get => laserDamage; set => laserDamage = value; }

        private float laserRadiusDamage;
        public float LaserRadiusDamage { get => laserRadiusDamage; set => laserRadiusDamage = value; }

        private float bulletVsRadius;
        public float BulletVsRadius { get => bulletVsRadius; set => bulletVsRadius = value; }

        private Vec3 visualOffsetFirstPerson;
        public Vec3 VisualOffsetFirstPerson { get => visualOffsetFirstPerson; set => visualOffsetFirstPerson = value; }

        private byte beamType;
        public byte BeamType { get => beamType; set => beamType = value; }

        private float laserDispersionAngle;
        public float LaserDispersionAngle { get => laserDispersionAngle; set => laserDispersionAngle = value; }

        private bool damageAttenuationWithDist;
        public bool DamageAttenuationWithDist { get => damageAttenuationWithDist; set => damageAttenuationWithDist = value; }

        private float u14;
        public float U14 { get => u14; set => u14 = value; }

        private int u15;
        public int U15 { get => u15; set => u15 = value; }

        private CFuncKeysReal? damageAttenuationFromDist;
        public CFuncKeysReal? DamageAttenuationFromDist { get => damageAttenuationFromDist; set => damageAttenuationFromDist = value; }

        private float maxDistance;
        public float MaxDistance { get => maxDistance; set => maxDistance = value; }

        private byte u16;
        public byte U16 { get => u16; set => u16 = value; }

        private float laserRadius;
        public float LaserRadius { get => laserRadius; set => laserRadius = value; }

        private float blowRadius;
        public float BlowRadius { get => blowRadius; set => blowRadius = value; }

        private float blowValue;
        public float BlowValue { get => blowValue; set => blowValue = value; }

        private bool laserShowAdvancedCrosshair;
        public bool LaserShowAdvancedCrosshair { get => laserShowAdvancedCrosshair; set => laserShowAdvancedCrosshair = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.String(ref bulletName);
            rw.ArrayNodeRef_deprec<CPlugBeamEmitterSubModel>(ref u01!);
            rw.ArrayNodeRef_deprec<CPlugParticleEmitterSubModel>(ref u02!);
            rw.Id(ref u03);
            rw.Id(ref u04);
            rw.Id(ref u05);
            if (v >= 1)
            {
                rw.Single(ref u06);
                rw.Single(ref u07);
                rw.Single(ref u08);
                if (v >= 2)
                {
                    rw.Boolean(ref u09);
                    rw.Boolean(ref u10);
                    if (v >= 3)
                    {
                        rw.Boolean(ref u11);
                        if (v >= 4)
                        {
                            rw.Single(ref u12);
                            rw.Single(ref u13);
                            if (v >= 5)
                            {
                                rw.Int32(ref laserDamage);
                                if (v >= 6)
                                {
                                    rw.Single(ref laserRadiusDamage);
                                    if (v >= 7)
                                    {
                                        rw.Single(ref bulletVsRadius);
                                        if (v >= 8)
                                        {
                                            rw.Vec3(ref visualOffsetFirstPerson);
                                            rw.Byte(ref beamType);
                                            if (v >= 9)
                                            {
                                                rw.Single(ref laserDispersionAngle);
                                                if (v >= 10)
                                                {
                                                    rw.Boolean(ref damageAttenuationWithDist);
                                                    rw.Single(ref u14);
                                                    rw.Int32(ref u15);
                                                    if (v >= 11)
                                                    {
                                                        rw.NodeRef<CFuncKeysReal>(ref damageAttenuationFromDist);
                                                        if (v >= 12)
                                                        {
                                                            rw.Single(ref maxDistance);
                                                            rw.Byte(ref u16);
                                                            rw.Single(ref laserRadius);
                                                            if (v >= 13)
                                                            {
                                                                rw.Single(ref blowRadius);
                                                                rw.Single(ref blowValue);
                                                                if (v >= 14)
                                                                {
                                                                    rw.Boolean(ref laserShowAdvancedCrosshair);
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    [Class(0x09027000)]
    public partial class CPlugVisualQuads : CPlugVisual3D, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09027000;
    }

    [Class(0x090B3000)]
    public partial class CPlugParticleEmitterModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090B3000;

        private External<CPlugParticleEmitterSubModel>[]? particleEmitterSubModels;
        [AppliedWithChunk<Chunk090B3000>]
        public External<CPlugParticleEmitterSubModel>[]? ParticleEmitterSubModels { get => particleEmitterSubModels; set => particleEmitterSubModels = value; }

        private bool isSplashMode;
        [AppliedWithChunk<Chunk090B3002>]
        public bool IsSplashMode { get => isSplashMode; set => isSplashMode = value; }

        private float shadowMapTexelSize;
        [AppliedWithChunk<Chunk090B3002>]
        public float ShadowMapTexelSize { get => shadowMapTexelSize; set => shadowMapTexelSize = value; }

        [Chunk(0x090B3000)]
        public partial class Chunk090B3000 : Chunk<CPlugParticleEmitterModel>
        {
            public override uint Id => 0x090B3000;


            public override void ReadWrite(CPlugParticleEmitterModel n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CPlugParticleEmitterSubModel>(ref n.particleEmitterSubModels!);
            }
        }

        [Chunk(0x090B3001)]
        public partial class Chunk090B3001 : Chunk<CPlugParticleEmitterModel>
        {
            public override uint Id => 0x090B3001;

            public string? U01;

            public override void ReadWrite(CPlugParticleEmitterModel n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        [Chunk(0x090B3002)]
        public partial class Chunk090B3002 : Chunk<CPlugParticleEmitterModel>, IVersionable
        {
            public override uint Id => 0x090B3002;

            public int Version { get; set; }


            public override void ReadWrite(CPlugParticleEmitterModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref n.isSplashMode);
                if (Version >= 3)
                {
                    rw.Single(ref n.shadowMapTexelSize);
                }
            }
        }

        [Chunk(0x090B3003)]
        public partial class Chunk090B3003 : Chunk<CPlugParticleEmitterModel>, IVersionable
        {
            public override uint Id => 0x090B3003;

            public int Version { get; set; }

            public string[]? U01;

            public override void ReadWrite(CPlugParticleEmitterModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayString(ref U01!);
            }
        }

        [Chunk(0x090B3004)]
        public partial class Chunk090B3004 : Chunk<CPlugParticleEmitterModel>, IVersionable
        {
            public override uint Id => 0x090B3004;

            public int Version { get; set; }

            public bool U01;
            public byte[]? U02;
            public byte[]? U03;
            public float U04;
            public int U05;
            public float U06;
            public int U07;
            public float U08;
            public float U09;
            public bool U10;
            public int U11;
            public bool U12;

            public override void ReadWrite(CPlugParticleEmitterModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 1)
                {
                    if (Version == 1)
                    {
                        rw.Boolean(ref U01);
                        if (U01)
                        {
                            rw.Data(ref U02!, 40);
                        }
                    }
                }
                if (Version >= 2)
                {
                    if (Version == 2)
                    {
                        rw.Data(ref U03!, 12);
                    }
                    rw.Single(ref U04);
                    rw.Int32(ref U05);
                    rw.Single(ref U06);
                    rw.Int32(ref U07);
                    rw.Single(ref U08);
                    rw.Single(ref U09);
                    rw.Boolean(ref U10);
                    rw.Int32(ref U11);
                    rw.Boolean(ref U12);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090B3000 => new Chunk090B3000(),
            0x090B3001 => new Chunk090B3001(),
            0x090B3002 => new Chunk090B3002(),
            0x090B3003 => new Chunk090B3003(),
            0x090B3004 => new Chunk090B3004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09134000)]
    public partial class CPlugAnimSkelEdition : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09134000;
    }

    [Class(0x09058000)]
    public partial class CPlugBitmapRenderHemisphere : CPlugBitmapRender, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09058000;

        private EHemiLayout hemiLayout;
        [AppliedWithChunk<Chunk09058001>]
        public EHemiLayout HemiLayout { get => hemiLayout; set => hemiLayout = value; }

        [Chunk(0x09058001)]
        public partial class Chunk09058001 : Chunk<CPlugBitmapRenderHemisphere>
        {
            public override uint Id => 0x09058001;

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public float U08;

            public override void ReadWrite(CPlugBitmapRenderHemisphere n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EHemiLayout>(ref n.hemiLayout);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
            }
        }

        public enum EHemiLayout
        {
            _1,
            _2_4_16,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09058001 => new Chunk09058001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0917B000)]
    public partial class CPlugEditorHelper : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x0917B000;

        private CPlugPrefab? prefab;
        public CPlugPrefab? Prefab { get => prefabFile?.GetNode(ref prefab) ?? prefab; set => prefab = value; }
        private Components.GbxRefTableFile? prefabFile;
        public Components.GbxRefTableFile? PrefabFile { get => prefabFile; set => prefabFile = value; }
        public CPlugPrefab? GetPrefab(GbxReadSettings settings = default, bool exceptions = false) => prefabFile?.GetNode(ref prefab, settings, exceptions) ?? prefab;

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.VersionInt32(this);
            rw.NodeRef<CPlugPrefab>(ref prefab, ref prefabFile);
        }
    }

    [Class(0x09045000)]
    public partial class CPlugFilePsh : CPlugFileGPUP, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09045000;
    }

    [Class(0x09051000)]
    public partial class CPlugTreeGenerator : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09051000;

        [Chunk(0x09051000)]
        public partial class Chunk09051000 : Chunk<CPlugTreeGenerator>
        {
            public override uint Id => 0x09051000;

            public uint U01;

            public override void ReadWrite(CPlugTreeGenerator n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09051000 => new Chunk09051000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090CD000)]
    public partial class CPlugBulletModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090CD000;
    }

    [Class(0x090D9000)]
    public partial class CPlugFxWindOnDecal : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090D9000;
    }

    [Class(0x090FD000)]
    public partial class CPlugMaterialUserInst : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090FD000;

        private bool isUsingGameMaterial;
        [AppliedWithChunk<Chunk090FD000>]
        public bool IsUsingGameMaterial { get => isUsingGameMaterial; set => isUsingGameMaterial = value; }

        private string? materialName;
        [AppliedWithChunk<Chunk090FD000>]
        public string? MaterialName { get => materialName; set => materialName = value; }

        private string? model;
        [AppliedWithChunk<Chunk090FD000>]
        public string? Model { get => model; set => model = value; }

        private string? baseTexture;
        [AppliedWithChunk<Chunk090FD000>]
        public string? BaseTexture { get => baseTexture; set => baseTexture = value; }

        private CPlugSurface.MaterialId surfacePhysicId;
        [AppliedWithChunk<Chunk090FD000>]
        public CPlugSurface.MaterialId SurfacePhysicId { get => surfacePhysicId; set => surfacePhysicId = value; }

        private GameplayId surfaceGameplayId;
        [AppliedWithChunk<Chunk090FD000>]
        public GameplayId SurfaceGameplayId { get => surfaceGameplayId; set => surfaceGameplayId = value; }

        private string? link;
        [AppliedWithChunk<Chunk090FD000>]
        [AppliedWithChunk<Chunk090FD000>]
        [AppliedWithChunk<Chunk090FD000>]
        [AppliedWithChunk<Chunk090FD000>]
        public string? Link { get => link; set => link = value; }

        private Cst[]? csts;
        [AppliedWithChunk<Chunk090FD000>]
        public Cst[]? Csts { get => csts; set => csts = value; }

        private int[]? color;
        [AppliedWithChunk<Chunk090FD000>]
        public int[]? Color { get => color; set => color = value; }

        private UvAnim[]? uvAnims;
        [AppliedWithChunk<Chunk090FD000>]
        public UvAnim[]? UvAnims { get => uvAnims; set => uvAnims = value; }

        private UserTexture[]? userTextures;
        [AppliedWithChunk<Chunk090FD000>]
        public UserTexture[]? UserTextures { get => userTextures; set => userTextures = value; }

        private string? hidingGroup;
        [AppliedWithChunk<Chunk090FD000>]
        public string? HidingGroup { get => hidingGroup; set => hidingGroup = value; }

        private ETexAddress tilingU;
        [AppliedWithChunk<Chunk090FD001>]
        public ETexAddress TilingU { get => tilingU; set => tilingU = value; }

        private ETexAddress tilingV;
        [AppliedWithChunk<Chunk090FD001>]
        public ETexAddress TilingV { get => tilingV; set => tilingV = value; }

        private float textureSizeInMeters;
        [AppliedWithChunk<Chunk090FD001>]
        public float TextureSizeInMeters { get => textureSizeInMeters; set => textureSizeInMeters = value; }

        private bool isNatural;
        [AppliedWithChunk<Chunk090FD001>]
        public bool IsNatural { get => isNatural; set => isNatural = value; }

        [Chunk(0x090FD000)]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020, 9, 11)]
        public partial class Chunk090FD000 : Chunk<CPlugMaterialUserInst>, IVersionable
        {
            public override uint Id => 0x090FD000;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public string[]? U01;

            public override void ReadWrite(CPlugMaterialUserInst n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 11)
                {
                    rw.Boolean(ref n.isUsingGameMaterial, asByte: true);
                }
                rw.Id(ref n.materialName);
                rw.Id(ref n.model);
                rw.String(ref n.baseTexture);
                rw.EnumByte<CPlugSurface.MaterialId>(ref n.surfacePhysicId);
                if (Version >= 10)
                {
                    rw.EnumByte<GameplayId>(ref n.surfaceGameplayId);
                }
                if (Version >= 1)
                {
                    if (n.IsUsingGameMaterial)
                    {
                        rw.String(ref n.link);
                    }
                    if (!n.IsUsingGameMaterial)
                    {
                        if (Version >= 9)
                        {
                            if (Version <= 10)
                            {
                                rw.String(ref n.link);
                            }
                            if (Version >= 11)
                            {
                                rw.Id(ref n.link);
                            }
                        }
                        if (Version <= 8)
                        {
                            rw.Id(ref n.link);
                        }
                    }
                    if (Version >= 2)
                    {
                        rw.ArrayReadableWritable<Cst>(ref n.csts!);
                        rw.Array<int>(ref n.color!);
                        if (Version >= 3)
                        {
                            rw.ArrayReadableWritable<UvAnim>(ref n.uvAnims!, version: Version);
                            if (Version >= 4)
                            {
                                rw.ArrayId(ref U01!);
                                if (Version >= 6)
                                {
                                    rw.ArrayReadableWritable<UserTexture>(ref n.userTextures!);
                                    if (Version >= 7)
                                    {
                                        rw.Id(ref n.hidingGroup);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090FD001)]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk090FD001 : Chunk<CPlugMaterialUserInst>, IVersionable
        {
            public override uint Id => 0x090FD001;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; } = 5;

            public CPlugBitmapAtlas? U01;
            public int? U02;

            public override void ReadWrite(CPlugMaterialUserInst n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugBitmapAtlas>(ref U01);
                if (Version == 2)
                {
                    throw new ("");
                }
                if (Version >= 3)
                {
                    rw.EnumInt32<ETexAddress>(ref n.tilingU);
                    rw.EnumInt32<ETexAddress>(ref n.tilingV);
                    rw.Single(ref n.textureSizeInMeters);
                    if (Version >= 4)
                    {
                        rw.Int32(ref U02);
                        if (Version >= 5)
                        {
                            rw.Boolean(ref n.isNatural);
                        }
                    }
                }
            }
        }

        [Chunk(0x090FD002)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk090FD002 : Chunk<CPlugMaterialUserInst>, IVersionable
        {
            public override uint Id => 0x090FD002;

            public override GameVersion GameVersion => GameVersion.TM2020;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CPlugMaterialUserInst n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        public sealed partial class UserTexture : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private string? texture;
            public string? Texture { get => texture; set => texture = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.String(ref texture);
            }
        }

        public sealed partial class Cst : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.Id(ref u02);
                rw.Int32(ref u03);
            }
        }

        public sealed partial class UvAnim : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private ulong u04;
            public ulong U04 { get => u04; set => u04 = value; }

            private string? u05;
            public string? U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.Id(ref u02);
                rw.Single(ref u03);
                rw.UInt64(ref u04);
                if (v >= 5)
                {
                    rw.Id(ref u05);
                }
            }
        }

        public enum ETexAddress
        {
            Wrap,
            Mirror,
            Clamp,
            Border,
        }

        public enum GameplayId
        {
            None,
            Turbo,
            Turbo2,
            TurboRoulette,
            FreeWheeling,
            NoGrip,
            NoSteering,
            ForceAcceleration,
            Reset,
            SlowMotion,
            Bumper,
            Bumper2,
            Fragile,
            NoBrakes,
            Cruise,
            ReactorBoost_Oriented,
            ReactorBoost2_Oriented,
            VehicleTransform_Reset,
            VehicleTransform_CarSnow,
            VehicleTransform_CarRally,
            VehicleTransform_CarDesert,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090FD000 => new Chunk090FD000(),
            0x090FD001 => new Chunk090FD001(),
            0x090FD002 => new Chunk090FD002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09015000)]
    public partial class CPlugTreeVisualMip : CPlugTree, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09015000;

        [Chunk(0x09015002)]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk09015002 : Chunk<CPlugTreeVisualMip>
        {
            public override uint Id => 0x09015002;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09015002 => new Chunk09015002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09123000)]
    public partial class CPlugEntitySpawner : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09123000;
    }

    [Class(0x090BB000)]
    public partial class CPlugSolid2Model : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090BB000;

        private int fileVersion;
        [AppliedWithChunk<HeaderChunk090BB000>]
        public int FileVersion { get => fileVersion; set => fileVersion = value; }

        private FakeOccProj[]? fakeOccProjs;
        [AppliedWithChunk<Chunk090BB002>]
        public FakeOccProj[]? FakeOccProjs { get => fakeOccProjs; set => fakeOccProjs = value; }

        [Chunk(0x090BB000, "file version")]
        public partial class HeaderChunk090BB000 : HeaderChunk<CPlugSolid2Model>
        {
            public override uint Id => 0x090BB000;


            public override void ReadWrite(CPlugSolid2Model n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.fileVersion);
            }
        }

        [Chunk(0x090BB000)]
        public partial class Chunk090BB000 : Chunk<CPlugSolid2Model>
        {
            public override uint Id => 0x090BB000;

        }

        [Chunk(0x090BB002, "fake occlusion")]
        public partial class Chunk090BB002 : SkippableChunk<CPlugSolid2Model>
        {
            public override uint Id => 0x090BB002;


            public override void ReadWrite(CPlugSolid2Model n, GbxReaderWriter rw)
            {
                rw.Data(ref n.fileImageBytes);
                rw.ArrayReadableWritable<FakeOccProj>(ref n.fakeOccProjs!);
            }
        }

        public sealed partial class FakeOccProj : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private Quat u04;
            public Quat U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            private float u06;
            public float U06 { get => u06; set => u06 = value; }

            private float u07;
            public float U07 { get => u07; set => u07 = value; }

            private float u08;
            public float U08 { get => u08; set => u08 = value; }

            private float u09;
            public float U09 { get => u09; set => u09 = value; }

            private float u10;
            public float U10 { get => u10; set => u10 = value; }

            private float u11;
            public float U11 { get => u11; set => u11 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
                rw.Quat(ref u04);
                rw.Single(ref u05);
                rw.Single(ref u06);
                rw.Single(ref u07);
                rw.Single(ref u08);
                rw.Single(ref u09);
                rw.Single(ref u10);
                rw.Single(ref u11);
            }
        }

        public sealed partial class PreLightGen : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private bool u03;
            public bool U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            private float u06;
            public float U06 { get => u06; set => u06 = value; }

            private float u07;
            public float U07 { get => u07; set => u07 = value; }

            private float u08;
            public float U08 { get => u08; set => u08 = value; }

            private float u09;
            public float U09 { get => u09; set => u09 = value; }

            private float u10;
            public float U10 { get => u10; set => u10 = value; }

            private float u11;
            public float U11 { get => u11; set => u11 = value; }

            private Int2 spriteCount;
            public Int2 SpriteCount { get => spriteCount; set => spriteCount = value; }

            private BoxAligned[]? u12;
            public BoxAligned[]? U12 { get => u12; set => u12 = value; }

            private Int4[]? uvGroups;
            public Int4[]? UvGroups { get => uvGroups; set => uvGroups = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                rw.Int32(ref u01);
                rw.Single(ref u02);
                rw.Boolean(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
                rw.Single(ref u06);
                rw.Single(ref u07);
                rw.Single(ref u08);
                rw.Single(ref u09);
                rw.Single(ref u10);
                rw.Single(ref u11);
                rw.Int2(ref spriteCount);
                rw.Array<BoxAligned>(ref u12!);
                if (Version>=1)
                {
                    rw.Array<Int4>(ref uvGroups!);
                }
            }
        }

        public sealed partial class ShadedGeom : IReadableWritable
        {

            private int visualIndex;
            public int VisualIndex { get => visualIndex; set => visualIndex = value; }

            private int materialIndex;
            public int MaterialIndex { get => materialIndex; set => materialIndex = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int lodMask;
            public int LodMask { get => lodMask; set => lodMask = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref visualIndex);
                rw.Int32(ref materialIndex);
                rw.Int32(ref u01);
                if (v >= 1)
                {
                    rw.Int32(ref lodMask);
                    if (v >= 32)
                    {
                        rw.Int32(ref u02);
                    }
                }
            }
        }

        public sealed partial class Material : IReadableWritable
        {

            private string? materialName;
            public string? MaterialName { get => materialName; set => materialName = value; }

            private CPlugMaterialUserInst? materialUserInst;
            public CPlugMaterialUserInst? MaterialUserInst { get => materialUserInst; set => materialUserInst = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref materialName);
                if (MaterialName==null||MaterialName=="")
                {
                    rw.NodeRef<CPlugMaterialUserInst>(ref materialUserInst);
                }
            }
        }

        public sealed partial class Light : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private bool u02;
            public bool U02 { get => u02; set => u02 = value; }

            private CPlugLight? u03;
            public CPlugLight? U03 { get => u03File?.GetNode(ref u03) ?? u03; set => u03 = value; }
            private Components.GbxRefTableFile? u03File;
            public Components.GbxRefTableFile? U03File { get => u03File; set => u03File = value; }
            public CPlugLight? GetU03(GbxReadSettings settings = default, bool exceptions = false) => u03File?.GetNode(ref u03, settings, exceptions) ?? u03;

            private string? u04;
            public string? U04 { get => u04; set => u04 = value; }

            private Iso4 u05;
            public Iso4 U05 { get => u05; set => u05 = value; }

            private int u06;
            public int U06 { get => u06; set => u06 = value; }

            private int u07;
            public int U07 { get => u07; set => u07 = value; }

            private int u08;
            public int U08 { get => u08; set => u08 = value; }

            private int u09;
            public int U09 { get => u09; set => u09 = value; }

            private int u10;
            public int U10 { get => u10; set => u10 = value; }

            private int u11;
            public int U11 { get => u11; set => u11 = value; }

            private int u12;
            public int U12 { get => u12; set => u12 = value; }

            private int u13;
            public int U13 { get => u13; set => u13 = value; }

            private int u14;
            public int U14 { get => u14; set => u14 = value; }

            private bool u15;
            public bool U15 { get => u15; set => u15 = value; }

            private float u16;
            public float U16 { get => u16; set => u16 = value; }

            private float u17;
            public float U17 { get => u17; set => u17 = value; }

            private float u18;
            public float U18 { get => u18; set => u18 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.Boolean(ref u02);
                if (U02)
                {
                    rw.NodeRef<CPlugLight>(ref u03, ref u03File);
                }
                if (!U02)
                {
                    rw.String(ref u04);
                }
                rw.Iso4(ref u05);
                rw.Int32(ref u06);
                rw.Int32(ref u07);
                rw.Int32(ref u08);
                rw.Int32(ref u09);
                rw.Int32(ref u10);
                rw.Int32(ref u11);
                if (v >= 26)
                {
                    rw.Int32(ref u12);
                    rw.Int32(ref u13);
                    rw.Int32(ref u14);
                }
                rw.Boolean(ref u15);
                if (U15)
                {
                    rw.Single(ref u16);
                    rw.Single(ref u17);
                    rw.Single(ref u18);
                }
            }
        }

        public sealed partial class LightInst : IReadableWritable
        {

            private int modelIndex;
            public int ModelIndex { get => modelIndex; set => modelIndex = value; }

            private int socketIndex;
            public int SocketIndex { get => socketIndex; set => socketIndex = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref modelIndex);
                rw.Int32(ref socketIndex);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090BB000 => new Chunk090BB000(),
            0x090BB002 => new Chunk090BB002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090F2000)]
    public partial class CPlugCharPhySpecialProperty : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090F2000;

        [Chunk(0x090F2000)]
        public partial class Chunk090F2000 : Chunk<CPlugCharPhySpecialProperty>, IVersionable
        {
            public override uint Id => 0x090F2000;

            public int Version { get; set; }

            public int U01;
            public float U02;
            public float U03;
            public float U04;
            public bool U05;
            public int U06;
            public float U07;
            public int U08;
            public float U09;
            public int U10;
            public float U11;
            public float U12;
            public float U13;
            public float U14;
            public int U15;
            public bool U16;

            public override void ReadWrite(CPlugCharPhySpecialProperty n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                if (Version <= 1)
                {
                    rw.Single(ref U02);
                    rw.Single(ref U03);
                    rw.Single(ref U04);
                }
                rw.Boolean(ref U05);
                rw.Int32(ref U06);
                rw.Single(ref U07);
                rw.Int32(ref U08);
                rw.Single(ref U09);
                if (Version >= 1)
                {
                    rw.Int32(ref U10);
                }
                if (Version >= 2)
                {
                    rw.Single(ref U11);
                    rw.Single(ref U12);
                    rw.Single(ref U13);
                    rw.Single(ref U14);
                    if (Version >= 3)
                    {
                        rw.Int32(ref U15);
                        if (Version >= 4)
                        {
                            rw.Boolean(ref U16);
                        }
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090F2000 => new Chunk090F2000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0910F000)]
    public partial class CPlugTurret : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0910F000;

        private string? skelRef;
        [AppliedWithChunk<Chunk0910F000>]
        public string? SkelRef { get => skelRef; set => skelRef = value; }

        private CPlugSkel? skel;
        [AppliedWithChunk<Chunk0910F000>]
        public CPlugSkel? Skel { get => skel; set => skel = value; }

        private string? bulletModelRef;
        [AppliedWithChunk<Chunk0910F000>]
        public string? BulletModelRef { get => bulletModelRef; set => bulletModelRef = value; }

        private CPlugBulletModel? bulletModel;
        [AppliedWithChunk<Chunk0910F000>]
        public CPlugBulletModel? BulletModel { get => bulletModel; set => bulletModel = value; }

        private string? meshRef;
        [AppliedWithChunk<Chunk0910F000>]
        public string? MeshRef { get => meshRef; set => meshRef = value; }

        private CPlugSolid2Model? mesh;
        [AppliedWithChunk<Chunk0910F000>]
        public CPlugSolid2Model? Mesh { get => mesh; set => mesh = value; }

        private string? visEntFxRef;
        [AppliedWithChunk<Chunk0910F000>]
        public string? VisEntFxRef { get => visEntFxRef; set => visEntFxRef = value; }

        private CPlugVisEntFxModel? visEntFx;
        [AppliedWithChunk<Chunk0910F000>]
        public CPlugVisEntFxModel? VisEntFx { get => visEntFx; set => visEntFx = value; }

        private string? shapeRef;
        [AppliedWithChunk<Chunk0910F000>]
        public string? ShapeRef { get => shapeRef; set => shapeRef = value; }

        private CPlugSurface? shape;
        [AppliedWithChunk<Chunk0910F000>]
        public CPlugSurface? Shape { get => shape; set => shape = value; }

        private string? joint0Name;
        [AppliedWithChunk<Chunk0910F000>]
        public string? Joint0Name { get => joint0Name; set => joint0Name = value; }

        private string? joint1Name;
        [AppliedWithChunk<Chunk0910F000>]
        public string? Joint1Name { get => joint1Name; set => joint1Name = value; }

        private string? jointFireName;
        [AppliedWithChunk<Chunk0910F000>]
        public string? JointFireName { get => jointFireName; set => jointFireName = value; }

        private Vec3 joint0LocalAxis;
        [AppliedWithChunk<Chunk0910F000>]
        public Vec3 Joint0LocalAxis { get => joint0LocalAxis; set => joint0LocalAxis = value; }

        private Vec3 joint1LocalAxis;
        [AppliedWithChunk<Chunk0910F000>]
        public Vec3 Joint1LocalAxis { get => joint1LocalAxis; set => joint1LocalAxis = value; }

        private Vec3 jointFireLocalAxis;
        [AppliedWithChunk<Chunk0910F000>]
        public Vec3 JointFireLocalAxis { get => jointFireLocalAxis; set => jointFireLocalAxis = value; }

        private float joint0MinAngleDeg;
        [AppliedWithChunk<Chunk0910F000>]
        public float Joint0MinAngleDeg { get => joint0MinAngleDeg; set => joint0MinAngleDeg = value; }

        private float joint0MaxAngleDeg;
        [AppliedWithChunk<Chunk0910F000>]
        public float Joint0MaxAngleDeg { get => joint0MaxAngleDeg; set => joint0MaxAngleDeg = value; }

        private float joint1MinAngleDeg;
        [AppliedWithChunk<Chunk0910F000>]
        public float Joint1MinAngleDeg { get => joint1MinAngleDeg; set => joint1MinAngleDeg = value; }

        private float joint1MaxAngleDeg;
        [AppliedWithChunk<Chunk0910F000>]
        public float Joint1MaxAngleDeg { get => joint1MaxAngleDeg; set => joint1MaxAngleDeg = value; }

        private float joint0SpeedDegPerS;
        [AppliedWithChunk<Chunk0910F000>]
        public float Joint0SpeedDegPerS { get => joint0SpeedDegPerS; set => joint0SpeedDegPerS = value; }

        private float joint1SpeedDegPerS;
        [AppliedWithChunk<Chunk0910F000>]
        public float Joint1SpeedDegPerS { get => joint1SpeedDegPerS; set => joint1SpeedDegPerS = value; }

        private float aimDetectRadius;
        [AppliedWithChunk<Chunk0910F000>]
        public float AimDetectRadius { get => aimDetectRadius; set => aimDetectRadius = value; }

        private float aimDetectFOVDeg;
        [AppliedWithChunk<Chunk0910F000>]
        public float AimDetectFOVDeg { get => aimDetectFOVDeg; set => aimDetectFOVDeg = value; }

        private float aimMaxTrackDist;
        [AppliedWithChunk<Chunk0910F000>]
        public float AimMaxTrackDist { get => aimMaxTrackDist; set => aimMaxTrackDist = value; }

        private float aimAnticipation;
        [AppliedWithChunk<Chunk0910F000>]
        public float AimAnticipation { get => aimAnticipation; set => aimAnticipation = value; }

        private int aimKeepAimingDurationMs;
        [AppliedWithChunk<Chunk0910F000>]
        public int AimKeepAimingDurationMs { get => aimKeepAimingDurationMs; set => aimKeepAimingDurationMs = value; }

        private int aimFireTargetChangeDelayMs;
        [AppliedWithChunk<Chunk0910F000>]
        public int AimFireTargetChangeDelayMs { get => aimFireTargetChangeDelayMs; set => aimFireTargetChangeDelayMs = value; }

        private float aimFireMaxAngleDeg;
        [AppliedWithChunk<Chunk0910F000>]
        public float AimFireMaxAngleDeg { get => aimFireMaxAngleDeg; set => aimFireMaxAngleDeg = value; }

        private ETurretFixedAngleSignal fixedAngleSignal;
        [AppliedWithChunk<Chunk0910F000>]
        public ETurretFixedAngleSignal FixedAngleSignal { get => fixedAngleSignal; set => fixedAngleSignal = value; }

        private int fixedAnglePeriodMs;
        [AppliedWithChunk<Chunk0910F000>]
        public int FixedAnglePeriodMs { get => fixedAnglePeriodMs; set => fixedAnglePeriodMs = value; }

        private float fixedAngleMinDeg;
        [AppliedWithChunk<Chunk0910F000>]
        public float FixedAngleMinDeg { get => fixedAngleMinDeg; set => fixedAngleMinDeg = value; }

        private float fixedAngleMaxDeg;
        [AppliedWithChunk<Chunk0910F000>]
        public float FixedAngleMaxDeg { get => fixedAngleMaxDeg; set => fixedAngleMaxDeg = value; }

        private int firePeriodMs;
        [AppliedWithChunk<Chunk0910F000>]
        public int FirePeriodMs { get => firePeriodMs; set => firePeriodMs = value; }

        private string? rotateSound1Ref;
        [AppliedWithChunk<Chunk0910F000>]
        public string? RotateSound1Ref { get => rotateSound1Ref; set => rotateSound1Ref = value; }

        private CMwNod? rotateSound1;
        [AppliedWithChunk<Chunk0910F000>]
        public CMwNod? RotateSound1 { get => rotateSound1; set => rotateSound1 = value; }

        private float joint0NextJointUpdateAngleMaxDeg;
        [AppliedWithChunk<Chunk0910F000>]
        public float Joint0NextJointUpdateAngleMaxDeg { get => joint0NextJointUpdateAngleMaxDeg; set => joint0NextJointUpdateAngleMaxDeg = value; }

        private float joint1NextJointUpdateAngleMaxDeg;
        [AppliedWithChunk<Chunk0910F000>]
        public float Joint1NextJointUpdateAngleMaxDeg { get => joint1NextJointUpdateAngleMaxDeg; set => joint1NextJointUpdateAngleMaxDeg = value; }

        private float aimFireMaxDist;
        [AppliedWithChunk<Chunk0910F000>]
        public float AimFireMaxDist { get => aimFireMaxDist; set => aimFireMaxDist = value; }

        private bool aimEnabled;
        [AppliedWithChunk<Chunk0910F000>]
        public bool AimEnabled { get => aimEnabled; set => aimEnabled = value; }

        private string? jointRadarName;
        [AppliedWithChunk<Chunk0910F000>]
        public string? JointRadarName { get => jointRadarName; set => jointRadarName = value; }

        private int lifeArmorMax;
        [AppliedWithChunk<Chunk0910F000>]
        public int LifeArmorMax { get => lifeArmorMax; set => lifeArmorMax = value; }

        private EOnArmorEmtpy lifeOnArmorEmtpy;
        [AppliedWithChunk<Chunk0910F000>]
        public EOnArmorEmtpy LifeOnArmorEmtpy { get => lifeOnArmorEmtpy; set => lifeOnArmorEmtpy = value; }

        private int lifeDisabledDuration;
        [AppliedWithChunk<Chunk0910F000>]
        public int LifeDisabledDuration { get => lifeDisabledDuration; set => lifeDisabledDuration = value; }

        private bool isControllable;
        [AppliedWithChunk<Chunk0910F000>]
        public bool IsControllable { get => isControllable; set => isControllable = value; }

        private CPlugParticleEmitterModel? onFireParticle;
        [AppliedWithChunk<Chunk0910F000>]
        public CPlugParticleEmitterModel? OnFireParticle { get => onFireParticle; set => onFireParticle = value; }

        [Chunk(0x0910F000)]
        public partial class Chunk0910F000 : Chunk<CPlugTurret>, IVersionable
        {
            public override uint Id => 0x0910F000;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public TransQuat[]? U03;
            public short[]? U04;
            public short[]? U05;
            public string[]? U06;
            public int[]? U07;
            public int U36;

            public override void ReadWrite(CPlugTurret n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 4)
                {
                    if (Version >= 3)
                    {
                        rw.Int32(ref U01);
                    }
                    if (Version >= 2)
                    {
                        rw.Int32(ref U02);
                    }
                    rw.Array<TransQuat>(ref U03!);
                    rw.Array<short>(ref U04!);
                    if (Version >= 1)
                    {
                        rw.Array<short>(ref U05!);
                    }
                    rw.ArrayId(ref U06!);
                    if (Version >= 4)
                    {
                        rw.Array<int>(ref U07!);
                    }
                }
                if (Version >= 5)
                {
                    rw.String(ref n.skelRef);
                    if (n.SkelRef==null||n.SkelRef=="")
                    {
                        rw.NodeRef<CPlugSkel>(ref n.skel);
                    }
                    rw.String(ref n.bulletModelRef);
                    if (n.BulletModelRef==null||n.BulletModelRef=="")
                    {
                        rw.NodeRef<CPlugBulletModel>(ref n.bulletModel);
                    }
                    if (Version >= 6)
                    {
                        rw.String(ref n.meshRef);
                        if (n.MeshRef==null||n.MeshRef=="")
                        {
                            rw.NodeRef<CPlugSolid2Model>(ref n.mesh);
                        }
                        if (Version >= 7)
                        {
                            rw.String(ref n.visEntFxRef);
                            if (n.VisEntFxRef==null||n.VisEntFxRef=="")
                            {
                                rw.NodeRef<CPlugVisEntFxModel>(ref n.visEntFx);
                            }
                            if (Version >= 8)
                            {
                                rw.String(ref n.shapeRef);
                                if (n.ShapeRef==null||n.ShapeRef=="")
                                {
                                    rw.NodeRef<CPlugSurface>(ref n.shape);
                                }
                                if (Version >= 9)
                                {
                                    rw.Id(ref n.joint0Name);
                                    rw.Id(ref n.joint1Name);
                                    if (Version >= 10)
                                    {
                                        rw.Id(ref n.jointFireName);
                                        rw.Vec3(ref n.joint0LocalAxis);
                                        rw.Vec3(ref n.joint1LocalAxis);
                                        rw.Vec3(ref n.jointFireLocalAxis);
                                        rw.Single(ref n.joint0MinAngleDeg);
                                        rw.Single(ref n.joint0MaxAngleDeg);
                                        rw.Single(ref n.joint1MinAngleDeg);
                                        rw.Single(ref n.joint1MaxAngleDeg);
                                        if (Version >= 11)
                                        {
                                            rw.Single(ref n.joint0SpeedDegPerS);
                                            rw.Single(ref n.joint1SpeedDegPerS);
                                            if (Version >= 12)
                                            {
                                                rw.Int32(ref U36);
                                                rw.Single(ref n.aimDetectRadius);
                                                rw.Single(ref n.aimDetectFOVDeg);
                                                rw.Single(ref n.aimMaxTrackDist);
                                                rw.Single(ref n.aimAnticipation);
                                                rw.Int32(ref n.aimKeepAimingDurationMs);
                                                rw.Int32(ref n.aimFireTargetChangeDelayMs);
                                                rw.Single(ref n.aimFireMaxAngleDeg);
                                                rw.EnumInt32<ETurretFixedAngleSignal>(ref n.fixedAngleSignal);
                                                rw.Int32(ref n.fixedAnglePeriodMs);
                                                rw.Single(ref n.fixedAngleMinDeg);
                                                rw.Single(ref n.fixedAngleMaxDeg);
                                                rw.Int32(ref n.firePeriodMs);
                                                if (Version >= 13)
                                                {
                                                    rw.String(ref n.rotateSound1Ref);
                                                    if (n.RotateSound1Ref==null||n.RotateSound1Ref=="")
                                                    {
                                                        rw.NodeRef<CMwNod>(ref n.rotateSound1);
                                                    }
                                                    if (Version >= 14)
                                                    {
                                                        rw.Single(ref n.joint0NextJointUpdateAngleMaxDeg);
                                                        rw.Single(ref n.joint1NextJointUpdateAngleMaxDeg);
                                                        rw.Single(ref n.aimFireMaxDist);
                                                        if (Version >= 15)
                                                        {
                                                            rw.Boolean(ref n.aimEnabled);
                                                            if (Version >= 16)
                                                            {
                                                                rw.Id(ref n.jointRadarName);
                                                                if (Version >= 17)
                                                                {
                                                                    rw.Int32(ref n.lifeArmorMax);
                                                                    rw.EnumInt32<EOnArmorEmtpy>(ref n.lifeOnArmorEmtpy);
                                                                    rw.Int32(ref n.lifeDisabledDuration);
                                                                    if (Version >= 18)
                                                                    {
                                                                        rw.Boolean(ref n.isControllable);
                                                                        if (Version >= 19)
                                                                        {
                                                                            rw.NodeRef<CPlugParticleEmitterModel>(ref n.onFireParticle);
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public enum EOnArmorEmtpy
        {
            Destroy,
            Disable,
        }

        public enum ETurretFixedAngleSignal
        {
            Constant,
            Linear,
            PingPong,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0910F000 => new Chunk0910F000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09067000)]
    public partial class CPlugShaderPass : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09067000;

        private CPlugBitmapSampler[]? vertexTextures;
        [AppliedWithChunk<Chunk09067006>]
        public CPlugBitmapSampler[]? VertexTextures { get => vertexTextures; set => vertexTextures = value; }

        private CPlugFileGPU? vHlslGpu;
        [AppliedWithChunk<Chunk09067008>]
        public CPlugFileGPU? VHlslGpu { get => vHlslGpuFile?.GetNode(ref vHlslGpu) ?? vHlslGpu; set => vHlslGpu = value; }
        private Components.GbxRefTableFile? vHlslGpuFile;
        public Components.GbxRefTableFile? VHlslGpuFile { get => vHlslGpuFile; set => vHlslGpuFile = value; }
        public CPlugFileGPU? GetVHlslGpu(GbxReadSettings settings = default, bool exceptions = false) => vHlslGpuFile?.GetNode(ref vHlslGpu, settings, exceptions) ?? vHlslGpu;

        private GpuLoadFx[]? vHlslGpuLoadFxs1;
        [AppliedWithChunk<Chunk09067008>]
        public GpuLoadFx[]? VHlslGpuLoadFxs1 { get => vHlslGpuLoadFxs1; set => vHlslGpuLoadFxs1 = value; }

        private Vec4[]? vHlslU01;
        [AppliedWithChunk<Chunk09067008>]
        public Vec4[]? VHlslU01 { get => vHlslU01; set => vHlslU01 = value; }

        private CPlugFileGPU? pHlslGpu;
        [AppliedWithChunk<Chunk09067008>]
        public CPlugFileGPU? PHlslGpu { get => pHlslGpuFile?.GetNode(ref pHlslGpu) ?? pHlslGpu; set => pHlslGpu = value; }
        private Components.GbxRefTableFile? pHlslGpuFile;
        public Components.GbxRefTableFile? PHlslGpuFile { get => pHlslGpuFile; set => pHlslGpuFile = value; }
        public CPlugFileGPU? GetPHlslGpu(GbxReadSettings settings = default, bool exceptions = false) => pHlslGpuFile?.GetNode(ref pHlslGpu, settings, exceptions) ?? pHlslGpu;

        private GpuLoadFx[]? pHlslGpuLoadFxs2;
        [AppliedWithChunk<Chunk09067008>]
        public GpuLoadFx[]? PHlslGpuLoadFxs2 { get => pHlslGpuLoadFxs2; set => pHlslGpuLoadFxs2 = value; }

        private Vec4[]? pHlslU01;
        [AppliedWithChunk<Chunk09067008>]
        public Vec4[]? PHlslU01 { get => pHlslU01; set => pHlslU01 = value; }

        private PipelineGpu? vHlsl;
        [AppliedWithChunk<Chunk0906700A>]
        public PipelineGpu? VHlsl { get => vHlsl; set => vHlsl = value; }

        private PipelineGpu? pHlsl;
        [AppliedWithChunk<Chunk0906700A>]
        public PipelineGpu? PHlsl { get => pHlsl; set => pHlsl = value; }

        [Chunk(0x09067006)]
        public partial class Chunk09067006 : Chunk<CPlugShaderPass>
        {
            public override uint Id => 0x09067006;


            public override void ReadWrite(CPlugShaderPass n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef<CPlugBitmapSampler>(ref n.vertexTextures!);
            }
        }

        [Chunk(0x09067007)]
        public partial class Chunk09067007 : Chunk<CPlugShaderPass>
        {
            public override uint Id => 0x09067007;

            public uint U01;

            public override void ReadWrite(CPlugShaderPass n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x09067008)]
        public partial class Chunk09067008 : Chunk<CPlugShaderPass>
        {
            public override uint Id => 0x09067008;


            public override void ReadWrite(CPlugShaderPass n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugFileGPU>(ref n.vHlslGpu, ref n.vHlslGpuFile);
                if (n.VHlslGpu!=null||n.VHlslGpuFile!=null)
                {
                    rw.ArrayReadableWritable<GpuLoadFx>(ref n.vHlslGpuLoadFxs1!);
                    rw.Array<Vec4>(ref n.vHlslU01!);
                }
                rw.NodeRef<CPlugFileGPU>(ref n.pHlslGpu, ref n.pHlslGpuFile);
                if (n.PHlslGpu!=null||n.PHlslGpuFile!=null)
                {
                    rw.ArrayReadableWritable<GpuLoadFx>(ref n.pHlslGpuLoadFxs2!);
                    rw.Array<Vec4>(ref n.pHlslU01!);
                }
            }
        }

        [Chunk(0x0906700A)]
        public partial class Chunk0906700A : Chunk<CPlugShaderPass>
        {
            public override uint Id => 0x0906700A;

            public string[]? U01;

            public override void ReadWrite(CPlugShaderPass n, GbxReaderWriter rw)
            {
                rw.ArrayId(ref U01!);
                rw.ReadableWritable<PipelineGpu>(ref n.vHlsl);
                rw.ReadableWritable<PipelineGpu>(ref n.pHlsl);
            }
        }

        [Chunk(0x0906700B)]
        public partial class Chunk0906700B : Chunk<CPlugShaderPass>, IVersionable
        {
            public override uint Id => 0x0906700B;

            public int Version { get; set; }

            public PipelineGpu? U01;
            public PipelineGpu? U02;
            public PipelineGpu? U03;

            public override void ReadWrite(CPlugShaderPass n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ReadableWritable<PipelineGpu>(ref U01);
                rw.ReadableWritable<PipelineGpu>(ref U02);
                if (Version >= 1)
                {
                    rw.ReadableWritable<PipelineGpu>(ref U03);
                }
            }
        }

        [Chunk(0x0906700C)]
        public partial class Chunk0906700C : Chunk<CPlugShaderPass>
        {
            public override uint Id => 0x0906700C;

            public uint U01;

            public override void ReadWrite(CPlugShaderPass n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x0906700D)]
        public partial class Chunk0906700D : Chunk<CPlugShaderPass>
        {
            public override uint Id => 0x0906700D;

            public UnknownStruct[]? U01;
            public UnknownStruct[]? U02;
            public UnknownStruct[]? U03;
            public UnknownStruct[]? U04;
            public UnknownStruct[]? U05;

            public override void ReadWrite(CPlugShaderPass n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<UnknownStruct>(ref U01!);
                rw.ArrayReadableWritable<UnknownStruct>(ref U02!);
                rw.ArrayReadableWritable<UnknownStruct>(ref U03!);
                rw.ArrayReadableWritable<UnknownStruct>(ref U04!);
                rw.ArrayReadableWritable<UnknownStruct>(ref U05!);
            }
        }

        public sealed partial class UnknownStruct : IReadableWritable
        {

            private CPlugBitmap? u01;
            public CPlugBitmap? U01 { get => u01File?.GetNode(ref u01) ?? u01; set => u01 = value; }
            private Components.GbxRefTableFile? u01File;
            public Components.GbxRefTableFile? U01File { get => u01File; set => u01File = value; }
            public CPlugBitmap? GetU01(GbxReadSettings settings = default, bool exceptions = false) => u01File?.GetNode(ref u01, settings, exceptions) ?? u01;

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.NodeRef<CPlugBitmap>(ref u01, ref u01File);
                rw.Id(ref u02);
            }
        }

        public sealed partial class PipelineGpu : IReadableWritable
        {

            private bool u01;
            public bool U01 { get => u01; set => u01 = value; }

            private CMwNod? script;
            public CMwNod? Script { get => scriptFile?.GetNode(ref script) ?? script; set => script = value; }
            private Components.GbxRefTableFile? scriptFile;
            public Components.GbxRefTableFile? ScriptFile { get => scriptFile; set => scriptFile = value; }
            public CMwNod? GetScript(GbxReadSettings settings = default, bool exceptions = false) => scriptFile?.GetNode(ref script, settings, exceptions) ?? script;

            private GpuLoadFx[]? gpuLoadFxs;
            public GpuLoadFx[]? GpuLoadFxs { get => gpuLoadFxs; set => gpuLoadFxs = value; }

            private Vec4[]? u02;
            public Vec4[]? U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Boolean(ref u01);
                rw.NodeRef<CMwNod>(ref script, ref scriptFile);
                if (!U01)
                {
                    return;
                }
                rw.ArrayReadableWritable<GpuLoadFx>(ref gpuLoadFxs!);
                rw.Array<Vec4>(ref u02!);
            }
        }

        public sealed partial class GpuLoadFx : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private int u04;
            public int U04 { get => u04; set => u04 = value; }

            private int u05;
            public int U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
                rw.Int32(ref u04);
                rw.Int32(ref u05);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09067006 => new Chunk09067006(),
            0x09067007 => new Chunk09067007(),
            0x09067008 => new Chunk09067008(),
            0x0906700A => new Chunk0906700A(),
            0x0906700B => new Chunk0906700B(),
            0x0906700C => new Chunk0906700C(),
            0x0906700D => new Chunk0906700D(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0906A000)]
    public partial class CPlugVisualIndexed : CPlugVisual3D, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0906A000;

        [Chunk(0x0906A000)]
        [ChunkGameVersion(GameVersion.TM10)]
        public partial class Chunk0906A000 : Chunk<CPlugVisualIndexed>
        {
            public override uint Id => 0x0906A000;

            public override GameVersion GameVersion => GameVersion.TM10;

        }

        [Chunk(0x0906A001)]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0906A001 : Chunk<CPlugVisualIndexed>
        {
            public override uint Id => 0x0906A001;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0906A000 => new Chunk0906A000(),
            0x0906A001 => new Chunk0906A001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0913C000)]
    public partial class CPlugAnimSpotModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0913C000;
    }

    [Class(0x0910C000)]
    public partial class CPlugCamControlModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0910C000;

        private CPlugCamShakeModel? shake;
        [AppliedWithChunk<Chunk0910C000>]
        public CPlugCamShakeModel? Shake { get => shake; set => shake = value; }

        [Chunk(0x0910C000)]
        public partial class Chunk0910C000 : Chunk<CPlugCamControlModel>, IVersionable
        {
            public override uint Id => 0x0910C000;

            public int Version { get; set; }


            public override void ReadWrite(CPlugCamControlModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugCamShakeModel>(ref n.shake);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0910C000 => new Chunk0910C000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0904A000)]
    public partial class CPlugVisual2D : CPlugVisual, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0904A000;

        private Vertex2D[]? vertices2D;
        [AppliedWithChunk<Chunk0904A000>]
        public Vertex2D[]? Vertices2D { get => vertices2D; set => vertices2D = value; }

        [Chunk(0x0904A000)]
        public partial class Chunk0904A000 : Chunk<CPlugVisual2D>
        {
            public override uint Id => 0x0904A000;


            public override void ReadWrite(CPlugVisual2D n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<Vertex2D>(ref n.vertices2D!);
            }
        }

        public sealed partial class Vertex2D : IReadableWritable
        {

            private float u01;
            public float U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            private float u06;
            public float U06 { get => u06; set => u06 = value; }

            private float u07;
            public float U07 { get => u07; set => u07 = value; }

            private float u08;
            public float U08 { get => u08; set => u08 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Single(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
                rw.Single(ref u06);
                rw.Single(ref u07);
                rw.Single(ref u08);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0904A000 => new Chunk0904A000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09064000)]
    public partial class CPlugSoundMulti : CPlugSound, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09064000;

        private CMwNod? additionalSounds;
        [AppliedWithChunk<Chunk09064000>]
        public CMwNod? AdditionalSounds { get => additionalSoundsFile?.GetNode(ref additionalSounds) ?? additionalSounds; set => additionalSounds = value; }
        private Components.GbxRefTableFile? additionalSoundsFile;
        public Components.GbxRefTableFile? AdditionalSoundsFile { get => additionalSoundsFile; set => additionalSoundsFile = value; }
        public CMwNod? GetAdditionalSounds(GbxReadSettings settings = default, bool exceptions = false) => additionalSoundsFile?.GetNode(ref additionalSounds, settings, exceptions) ?? additionalSounds;

        private ESoundInputMapping inputMapping;
        [AppliedWithChunk<Chunk09064000>]
        [AppliedWithChunk<Chunk09064001>]
        [AppliedWithChunk<Chunk09064003>]
        public ESoundInputMapping InputMapping { get => inputMapping; set => inputMapping = value; }

        private External<CMwNod>[]? additionalSounds2;
        [AppliedWithChunk<Chunk09064001>]
        public External<CMwNod>[]? AdditionalSounds2 { get => additionalSounds2; set => additionalSounds2 = value; }

        private float pitchVariancePos;
        [AppliedWithChunk<Chunk09064002>]
        public float PitchVariancePos { get => pitchVariancePos; set => pitchVariancePos = value; }

        private float volumeVariance;
        [AppliedWithChunk<Chunk09064002>]
        public float VolumeVariance { get => volumeVariance; set => volumeVariance = value; }

        private bool avoidDuplicates;
        [AppliedWithChunk<Chunk09064002>]
        public bool AvoidDuplicates { get => avoidDuplicates; set => avoidDuplicates = value; }

        private bool alternateParity;
        [AppliedWithChunk<Chunk09064002>]
        public bool AlternateParity { get => alternateParity; set => alternateParity = value; }

        private float pitchVarianceNeg;
        [AppliedWithChunk<Chunk09064002>]
        public float PitchVarianceNeg { get => pitchVarianceNeg; set => pitchVarianceNeg = value; }

        private Vec3[]? preferedDistances;
        [AppliedWithChunk<Chunk09064003>]
        public Vec3[]? PreferedDistances { get => preferedDistances; set => preferedDistances = value; }

        private CFuncKeysReal? volumeFromInput;
        [AppliedWithChunk<Chunk09064003>]
        public CFuncKeysReal? VolumeFromInput { get => volumeFromInputFile?.GetNode(ref volumeFromInput) ?? volumeFromInput; set => volumeFromInput = value; }
        private Components.GbxRefTableFile? volumeFromInputFile;
        public Components.GbxRefTableFile? VolumeFromInputFile { get => volumeFromInputFile; set => volumeFromInputFile = value; }
        public CFuncKeysReal? GetVolumeFromInput(GbxReadSettings settings = default, bool exceptions = false) => volumeFromInputFile?.GetNode(ref volumeFromInput, settings, exceptions) ?? volumeFromInput;

        [Chunk(0x09064000)]
        public partial class Chunk09064000 : Chunk<CPlugSoundMulti>
        {
            public override uint Id => 0x09064000;


            public override void ReadWrite(CPlugSoundMulti n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref n.additionalSounds, ref n.additionalSoundsFile);
                rw.EnumInt32<ESoundInputMapping>(ref n.inputMapping);
            }
        }

        [Chunk(0x09064001)]
        public partial class Chunk09064001 : Chunk<CPlugSoundMulti>
        {
            public override uint Id => 0x09064001;


            public override void ReadWrite(CPlugSoundMulti n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CMwNod>(ref n.additionalSounds2!);
                rw.EnumInt32<ESoundInputMapping>(ref n.inputMapping);
            }
        }

        [Chunk(0x09064002)]
        public partial class Chunk09064002 : Chunk<CPlugSoundMulti>, IVersionable
        {
            public override uint Id => 0x09064002;

            public int Version { get; set; }


            public override void ReadWrite(CPlugSoundMulti n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref n.pitchVariancePos);
                rw.Single(ref n.volumeVariance);
                if (Version >= 1)
                {
                    rw.Boolean(ref n.avoidDuplicates);
                    if (Version >= 2)
                    {
                        rw.Boolean(ref n.alternateParity);
                        if (Version >= 3)
                        {
                            rw.Single(ref n.pitchVarianceNeg);
                        }
                    }
                }
            }
        }

        [Chunk(0x09064003)]
        public partial class Chunk09064003 : Chunk<CPlugSoundMulti>, IVersionable
        {
            public override uint Id => 0x09064003;

            public int Version { get; set; }

            public bool U01;

            public override void ReadWrite(CPlugSoundMulti n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref U01); // is Distance from ESoundInputMapping
                rw.Array<Vec3>(ref n.preferedDistances!);
                if (Version >= 1)
                {
                    rw.NodeRef<CFuncKeysReal>(ref n.volumeFromInput, ref n.volumeFromInputFile);
                    if (Version >= 2)
                    {
                        rw.EnumInt32<ESoundInputMapping>(ref n.inputMapping);
                    }
                }
            }
        }

        public enum ESoundInputMapping
        {
            Direct,
            ForceRandom,
            Distance,
            Scale,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09064000 => new Chunk09064000(),
            0x09064001 => new Chunk09064001(),
            0x09064002 => new Chunk09064002(),
            0x09064003 => new Chunk09064003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09056000)]
    public partial class CPlugVertexStream : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09056000;

        [Chunk(0x09056000)]
        public partial class Chunk09056000 : Chunk<CPlugVertexStream>
        {
            public override uint Id => 0x09056000;

        }

        public sealed partial class DataDecl : IReadableWritable
        {
        }

        public enum EPlugVDclSpace
        {
            Global3D,
            Local3D,
            Global2D,
        }

        public enum EPlugVDcl
        {
            Position,
            Position1,
            TgtRotation,
            BlendWeight,
            BlendIndices,
            Normal,
            Normal1,
            PointSize,
            Color0,
            Color1,
            TexCoord0,
            TexCoord1,
            TexCoord2,
            TexCoord3,
            TexCoord4,
            TexCoord5,
            TexCoord6,
            TexCoord7,
            TangentU,
            TangentU1,
            TangentV,
            TangentV1,
            Color2,
        }

        public enum EPlugVDclType
        {
            U01,
            Float2,
            Float3,
            Float4,
            Color,
            Int32,
            Dec3N = 14,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09056000 => new Chunk09056000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09009000)]
    public partial class CPlugVisualIndexedLines : CPlugVisualIndexed, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09009000;

        [Chunk(0x09009001)]
        public partial class Chunk09009001 : Chunk<CPlugVisualIndexedLines>
        {
            public override uint Id => 0x09009001;

            public int U01;

            public override void ReadWrite(CPlugVisualIndexedLines n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09009001 => new Chunk09009001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09103000)]
    public partial class CPlugCustomBulletModel : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x09103000;

        private string? bulletName;
        public string? BulletName { get => bulletName; set => bulletName = value; }

        private float bulletSpeed;
        public float BulletSpeed { get => bulletSpeed; set => bulletSpeed = value; }

        private float bulletMass;
        public float BulletMass { get => bulletMass; set => bulletMass = value; }

        private float bulletHitboxRadius;
        public float BulletHitboxRadius { get => bulletHitboxRadius; set => bulletHitboxRadius = value; }

        private float bulletFluidFriction;
        public float BulletFluidFriction { get => bulletFluidFriction; set => bulletFluidFriction = value; }

        private float bulletLifeTime;
        public float BulletLifeTime { get => bulletLifeTime; set => bulletLifeTime = value; }

        private bool bulletExplodeOnEndLife;
        public bool BulletExplodeOnEndLife { get => bulletExplodeOnEndLife; set => bulletExplodeOnEndLife = value; }

        private int bulletRebounds;
        public int BulletRebounds { get => bulletRebounds; set => bulletRebounds = value; }

        private bool bulletBounceOnTechWall;
        public bool BulletBounceOnTechWall { get => bulletBounceOnTechWall; set => bulletBounceOnTechWall = value; }

        private int bulletPattern;
        public int BulletPattern { get => bulletPattern; set => bulletPattern = value; }

        private float u01;
        public float U01 { get => u01; set => u01 = value; }

        private float u02;
        public float U02 { get => u02; set => u02 = value; }

        private float u03;
        public float U03 { get => u03; set => u03 = value; }

        private float u04;
        public float U04 { get => u04; set => u04 = value; }

        private int patternBulletCount;
        public int PatternBulletCount { get => patternBulletCount; set => patternBulletCount = value; }

        private float patternBulletRadius;
        public float PatternBulletRadius { get => patternBulletRadius; set => patternBulletRadius = value; }

        private float patternBulletSpinSecond;
        public float PatternBulletSpinSecond { get => patternBulletSpinSecond; set => patternBulletSpinSecond = value; }

        private float patternBulletBlendDuration;
        public float PatternBulletBlendDuration { get => patternBulletBlendDuration; set => patternBulletBlendDuration = value; }

        private bool patternBulletApexRegroup;
        public bool PatternBulletApexRegroup { get => patternBulletApexRegroup; set => patternBulletApexRegroup = value; }

        private float patternBulletMinApexTime;
        public float PatternBulletMinApexTime { get => patternBulletMinApexTime; set => patternBulletMinApexTime = value; }

        private bool patternBulletRandomRotations;
        public bool PatternBulletRandomRotations { get => patternBulletRandomRotations; set => patternBulletRandomRotations = value; }

        private int noPatternBulletCount;
        public int NoPatternBulletCount { get => noPatternBulletCount; set => noPatternBulletCount = value; }

        private float noPatternBulletDispersionAngle;
        public float NoPatternBulletDispersionAngle { get => noPatternBulletDispersionAngle; set => noPatternBulletDispersionAngle = value; }

        private float noPatternBulletSpeedCoef;
        public float NoPatternBulletSpeedCoef { get => noPatternBulletSpeedCoef; set => noPatternBulletSpeedCoef = value; }

        private string? bulletAliveSound;
        public string? BulletAliveSound { get => bulletAliveSound; set => bulletAliveSound = value; }

        private string? bulletExplosionSound;
        public string? BulletExplosionSound { get => bulletExplosionSound; set => bulletExplosionSound = value; }

        private string? bulletShootingSound;
        public string? BulletShootingSound { get => bulletShootingSound; set => bulletShootingSound = value; }

        private CPlugParticleEmitterSubModel[]? aliveParticleEmitterSubModels;
        public CPlugParticleEmitterSubModel[]? AliveParticleEmitterSubModels { get => aliveParticleEmitterSubModels; set => aliveParticleEmitterSubModels = value; }

        private CPlugParticleEmitterSubModel[]? explosionParticleEmitterSubModels;
        public CPlugParticleEmitterSubModel[]? ExplosionParticleEmitterSubModels { get => explosionParticleEmitterSubModels; set => explosionParticleEmitterSubModels = value; }

        private float u05;
        public float U05 { get => u05; set => u05 = value; }

        private int u06;
        public int U06 { get => u06; set => u06 = value; }

        private float u07;
        public float U07 { get => u07; set => u07 = value; }

        private int u08;
        public int U08 { get => u08; set => u08 = value; }

        private int u09;
        public int U09 { get => u09; set => u09 = value; }

        private int u10;
        public int U10 { get => u10; set => u10 = value; }

        private float bulletLifeTimeAfterFirstImpact;
        public float BulletLifeTimeAfterFirstImpact { get => bulletLifeTimeAfterFirstImpact; set => bulletLifeTimeAfterFirstImpact = value; }

        private float bulletImpactBouncingN;
        public float BulletImpactBouncingN { get => bulletImpactBouncingN; set => bulletImpactBouncingN = value; }

        private float bulletImpactBouncingT;
        public float BulletImpactBouncingT { get => bulletImpactBouncingT; set => bulletImpactBouncingT = value; }

        private bool u11 = true;
        public bool U11 { get => u11; set => u11 = value; }

        private float bulletHomingDist;
        public float BulletHomingDist { get => bulletHomingDist; set => bulletHomingDist = value; }

        private float bulletHomingAngularSpeed;
        public float BulletHomingAngularSpeed { get => bulletHomingAngularSpeed; set => bulletHomingAngularSpeed = value; }

        private float bulletHomingPeriod;
        public float BulletHomingPeriod { get => bulletHomingPeriod; set => bulletHomingPeriod = value; }

        private bool bulletShowPlayerExplosion;
        public bool BulletShowPlayerExplosion { get => bulletShowPlayerExplosion; set => bulletShowPlayerExplosion = value; }

        private float u12;
        public float U12 { get => u12; set => u12 = value; }

        private string? bulletReboundSound;
        public string? BulletReboundSound { get => bulletReboundSound; set => bulletReboundSound = value; }

        private float bulletAliveSoundVolume;
        public float BulletAliveSoundVolume { get => bulletAliveSoundVolume; set => bulletAliveSoundVolume = value; }

        private float bulletExplosionSoundVolume;
        public float BulletExplosionSoundVolume { get => bulletExplosionSoundVolume; set => bulletExplosionSoundVolume = value; }

        private float bulletShootingSoundVolume;
        public float BulletShootingSoundVolume { get => bulletShootingSoundVolume; set => bulletShootingSoundVolume = value; }

        private float bulletReboundSoundVolume;
        public float BulletReboundSoundVolume { get => bulletReboundSoundVolume; set => bulletReboundSoundVolume = value; }

        private bool bulletShowDebris;
        public bool BulletShowDebris { get => bulletShowDebris; set => bulletShowDebris = value; }

        private bool bulletModifyFOV;
        public bool BulletModifyFOV { get => bulletModifyFOV; set => bulletModifyFOV = value; }

        private bool u13;
        public bool U13 { get => u13; set => u13 = value; }

        private bool bulletIsFlare;
        public bool BulletIsFlare { get => bulletIsFlare; set => bulletIsFlare = value; }

        private float bulletFlareAttractionRadius;
        public float BulletFlareAttractionRadius { get => bulletFlareAttractionRadius; set => bulletFlareAttractionRadius = value; }

        private float bulletFlareExplosionRadius;
        public float BulletFlareExplosionRadius { get => bulletFlareExplosionRadius; set => bulletFlareExplosionRadius = value; }

        private string? bulletHomingSound;
        public string? BulletHomingSound { get => bulletHomingSound; set => bulletHomingSound = value; }

        private float bulletHomingSoundVolume;
        public float BulletHomingSoundVolume { get => bulletHomingSoundVolume; set => bulletHomingSoundVolume = value; }

        private bool u14;
        public bool U14 { get => u14; set => u14 = value; }

        private float bulletGuidedAngularSpeed;
        public float BulletGuidedAngularSpeed { get => bulletGuidedAngularSpeed; set => bulletGuidedAngularSpeed = value; }

        private int bulletHomingLockDuration;
        public int BulletHomingLockDuration { get => bulletHomingLockDuration; set => bulletHomingLockDuration = value; }

        private bool bulletIsWard;
        public bool BulletIsWard { get => bulletIsWard; set => bulletIsWard = value; }

        private float bulletWardRadius;
        public float BulletWardRadius { get => bulletWardRadius; set => bulletWardRadius = value; }

        private bool u15;
        public bool U15 { get => u15; set => u15 = value; }

        private int bulletGuidedMinLifeTime;
        public int BulletGuidedMinLifeTime { get => bulletGuidedMinLifeTime; set => bulletGuidedMinLifeTime = value; }

        private float bulletGunSpeedCoef;
        public float BulletGunSpeedCoef { get => bulletGunSpeedCoef; set => bulletGunSpeedCoef = value; }

        private int bulletType;
        public int BulletType { get => bulletType; set => bulletType = value; }

        private int bulletHomingDamageMinAngle_Deg;
        public int BulletHomingDamageMinAngle_Deg { get => bulletHomingDamageMinAngle_Deg; set => bulletHomingDamageMinAngle_Deg = value; }

        private int bulletHomingDamageMaxAngle_Deg;
        public int BulletHomingDamageMaxAngle_Deg { get => bulletHomingDamageMaxAngle_Deg; set => bulletHomingDamageMaxAngle_Deg = value; }

        private float bulletRecoil;
        public float BulletRecoil { get => bulletRecoil; set => bulletRecoil = value; }

        private float bulletGunSpeedCoefRatioMin;
        public float BulletGunSpeedCoefRatioMin { get => bulletGunSpeedCoefRatioMin; set => bulletGunSpeedCoefRatioMin = value; }

        private float bulletGunSpeedCoefRatioMax;
        public float BulletGunSpeedCoefRatioMax { get => bulletGunSpeedCoefRatioMax; set => bulletGunSpeedCoefRatioMax = value; }

        private int u16;
        public int U16 { get => u16; set => u16 = value; }

        private bool u17;
        public bool U17 { get => u17; set => u17 = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.String(ref bulletName);
            rw.Single(ref bulletSpeed);
            rw.Single(ref bulletMass);
            rw.Single(ref bulletHitboxRadius);
            rw.Single(ref bulletFluidFriction);
            rw.Single(ref bulletLifeTime);
            rw.Boolean(ref bulletExplodeOnEndLife);
            rw.Int32(ref bulletRebounds);
            rw.Boolean(ref bulletBounceOnTechWall);
            rw.Int32(ref bulletPattern);
            rw.Single(ref u01);
            rw.Single(ref u02);
            rw.Single(ref u03);
            rw.Single(ref u04);
            rw.Int32(ref patternBulletCount);
            rw.Single(ref patternBulletRadius);
            rw.Single(ref patternBulletSpinSecond);
            rw.Single(ref patternBulletBlendDuration);
            rw.Boolean(ref patternBulletApexRegroup);
            rw.Single(ref patternBulletMinApexTime);
            rw.Boolean(ref patternBulletRandomRotations);
            rw.Int32(ref noPatternBulletCount);
            rw.Single(ref noPatternBulletDispersionAngle);
            rw.Single(ref noPatternBulletSpeedCoef);
            rw.Id(ref bulletAliveSound);
            rw.Id(ref bulletExplosionSound);
            rw.Id(ref bulletShootingSound);
            rw.ArrayNodeRef_deprec<CPlugParticleEmitterSubModel>(ref aliveParticleEmitterSubModels!);
            rw.ArrayNodeRef_deprec<CPlugParticleEmitterSubModel>(ref explosionParticleEmitterSubModels!);
            if (v >= 1)
            {
                rw.Single(ref u05);
                rw.Int32(ref u06);
                rw.Single(ref u07);
                if (v <= 2)
                {
                    rw.Int32(ref u08);
                    rw.Int32(ref u09);
                    rw.Int32(ref u10);
                }
                rw.Single(ref bulletLifeTimeAfterFirstImpact);
                if (v >= 2)
                {
                    rw.Single(ref bulletImpactBouncingN);
                    rw.Single(ref bulletImpactBouncingT);
                    if (v >= 4)
                    {
                        if (v <= 18)
                        {
                            rw.Boolean(ref u11);
                        }
                        rw.Single(ref bulletHomingDist);
                        rw.Single(ref bulletHomingAngularSpeed);
                        rw.Single(ref bulletHomingPeriod);
                        if (v >= 5)
                        {
                            rw.Boolean(ref bulletShowPlayerExplosion);
                            if (v >= 6)
                            {
                                rw.Single(ref u12);
                                if (v >= 7)
                                {
                                    rw.Id(ref bulletReboundSound);
                                    if (v >= 8)
                                    {
                                        rw.Single(ref bulletAliveSoundVolume);
                                        rw.Single(ref bulletExplosionSoundVolume);
                                        rw.Single(ref bulletShootingSoundVolume);
                                        rw.Single(ref bulletReboundSoundVolume);
                                        if (v >= 9)
                                        {
                                            rw.Boolean(ref bulletShowDebris);
                                            if (v >= 10)
                                            {
                                                rw.Boolean(ref bulletModifyFOV);
                                                if (v >= 11)
                                                {
                                                    rw.Boolean(ref u13);
                                                    if (v >= 12)
                                                    {
                                                        rw.Boolean(ref bulletIsFlare);
                                                        if (v >= 13)
                                                        {
                                                            rw.Single(ref bulletFlareAttractionRadius);
                                                            rw.Single(ref bulletFlareExplosionRadius);
                                                            if (v >= 14)
                                                            {
                                                                rw.Id(ref bulletHomingSound);
                                                                rw.Single(ref bulletHomingSoundVolume);
                                                                if (v >= 15)
                                                                {
                                                                    if (v <= 18)
                                                                    {
                                                                        rw.Boolean(ref u14);
                                                                    }
                                                                    rw.Single(ref bulletGuidedAngularSpeed);
                                                                    if (v >= 16)
                                                                    {
                                                                        rw.Int32(ref bulletHomingLockDuration);
                                                                        if (v >= 17)
                                                                        {
                                                                            rw.Boolean(ref bulletIsWard);
                                                                            rw.Single(ref bulletWardRadius);
                                                                            if (v >= 18)
                                                                            {
                                                                                if (v == 18)
                                                                                {
                                                                                    rw.Boolean(ref u15);
                                                                                }
                                                                                rw.Int32(ref bulletGuidedMinLifeTime);
                                                                                if (v >= 20)
                                                                                {
                                                                                    rw.Single(ref bulletGunSpeedCoef);
                                                                                    if (v >= 21)
                                                                                    {
                                                                                        rw.Int32(ref bulletType);
                                                                                        if (v >= 22)
                                                                                        {
                                                                                            rw.Int32(ref bulletHomingDamageMinAngle_Deg);
                                                                                            rw.Int32(ref bulletHomingDamageMaxAngle_Deg);
                                                                                            if (v >= 23)
                                                                                            {
                                                                                                rw.Single(ref bulletRecoil);
                                                                                                if (v >= 24)
                                                                                                {
                                                                                                    rw.Single(ref bulletGunSpeedCoefRatioMin);
                                                                                                    rw.Single(ref bulletGunSpeedCoefRatioMax);
                                                                                                    if (v >= 25)
                                                                                                    {
                                                                                                        rw.Int32(ref u16);
                                                                                                        if (v >= 26)
                                                                                                        {
                                                                                                            rw.Boolean(ref u17);
                                                                                                        }
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    [Class(0x09066000)]
    public partial class CPlugPointsInSphereOpt : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09066000;

        private Pack[]? packs;
        [AppliedWithChunk<Chunk09066000>]
        public Pack[]? Packs { get => packs; set => packs = value; }

        [Chunk(0x09066000)]
        public partial class Chunk09066000 : Chunk<CPlugPointsInSphereOpt>
        {
            public override uint Id => 0x09066000;

            public Vec3[]? U01;

            public override void ReadWrite(CPlugPointsInSphereOpt n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<Pack>(ref n.packs!);
                rw.Array<Vec3>(ref U01!);
            }
        }

        public sealed partial class Pack : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Int32(ref u02);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09066000 => new Chunk09066000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09105000)]
    public partial class CPlugBeamEmitterSubModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09105000;
    }

    [Class(0x090E7000)]
    public partial class CPlugVehicleVisModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090E7000;

        [Chunk(0x090E7000)]
        public partial class Chunk090E7000 : Chunk<CPlugVehicleVisModel>
        {
            public override uint Id => 0x090E7000;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090E7000 => new Chunk090E7000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09012000)]
    public partial class CPlugBitmapApply : CPlugBitmapAddress, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09012000;

        [Chunk(0x09012003)]
        public partial class Chunk09012003 : Chunk<CPlugBitmapApply>
        {
            public override uint Id => 0x09012003;

            public int U01;
            public int U02;

            public override void ReadWrite(CPlugBitmapApply n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
            }
        }

        [Chunk(0x09012004)]
        public partial class Chunk09012004 : Chunk<CPlugBitmapApply>
        {
            public override uint Id => 0x09012004;

            public uint U01;

            public override void ReadWrite(CPlugBitmapApply n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09012003 => new Chunk09012003(),
            0x09012004 => new Chunk09012004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090D5000)]
    public partial class CPlugFogVolumeBox : CPlugFogVolume, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090D5000;
    }

    [Class(0x09111000)]
    public partial class CPlugShieldModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09111000;

        private CPlugSound? shieldActiveSound;
        [AppliedWithChunk<Chunk09111000>]
        public CPlugSound? ShieldActiveSound { get => shieldActiveSound; set => shieldActiveSound = value; }

        private CPlugSound? shieldTouchSound;
        [AppliedWithChunk<Chunk09111000>]
        public CPlugSound? ShieldTouchSound { get => shieldTouchSound; set => shieldTouchSound = value; }

        private CPlugSound? shieldDestroySound;
        [AppliedWithChunk<Chunk09111000>]
        public CPlugSound? ShieldDestroySound { get => shieldDestroySound; set => shieldDestroySound = value; }

        private string? shieldTouchParticleRef;
        [AppliedWithChunk<Chunk09111000>]
        public string? ShieldTouchParticleRef { get => shieldTouchParticleRef; set => shieldTouchParticleRef = value; }

        private CPlugParticleEmitterModel? shieldTouchParticle;
        [AppliedWithChunk<Chunk09111000>]
        public CPlugParticleEmitterModel? ShieldTouchParticle { get => shieldTouchParticle; set => shieldTouchParticle = value; }

        private int textureNotches;
        [AppliedWithChunk<Chunk09111000>]
        public int TextureNotches { get => textureNotches; set => textureNotches = value; }

        private Vec3 relativePos;
        [AppliedWithChunk<Chunk09111000>]
        public Vec3 RelativePos { get => relativePos; set => relativePos = value; }

        private bool needActivation;
        [AppliedWithChunk<Chunk09111000>]
        public bool NeedActivation { get => needActivation; set => needActivation = value; }

        private bool isBouncing;
        [AppliedWithChunk<Chunk09111000>]
        public bool IsBouncing { get => isBouncing; set => isBouncing = value; }

        private int shieldArmor;
        [AppliedWithChunk<Chunk09111000>]
        public int ShieldArmor { get => shieldArmor; set => shieldArmor = value; }

        private int shieldDuration;
        [AppliedWithChunk<Chunk09111000>]
        public int ShieldDuration { get => shieldDuration; set => shieldDuration = value; }

        private string? shapeRef;
        [AppliedWithChunk<Chunk09111000>]
        public string? ShapeRef { get => shapeRef; set => shapeRef = value; }

        private CPlugSurface? shape;
        [AppliedWithChunk<Chunk09111000>]
        public CPlugSurface? Shape { get => shape; set => shape = value; }

        private string? shapeVisModelRef;
        [AppliedWithChunk<Chunk09111000>]
        public string? ShapeVisModelRef { get => shapeVisModelRef; set => shapeVisModelRef = value; }

        private CPlugSolid2Model? shapeVisModel;
        [AppliedWithChunk<Chunk09111000>]
        public CPlugSolid2Model? ShapeVisModel { get => shapeVisModel; set => shapeVisModel = value; }

        [Chunk(0x09111000)]
        public partial class Chunk09111000 : Chunk<CPlugShieldModel>, IVersionable
        {
            public override uint Id => 0x09111000;

            public int Version { get; set; }

            public int U01;
            public float U02;
            public float U03;
            public int U04;
            public float U05;
            public bool U06;
            public bool U07;

            public override void ReadWrite(CPlugShieldModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 7)
                {
                    rw.NodeRef<CPlugSound>(ref n.shieldActiveSound);
                    rw.NodeRef<CPlugSound>(ref n.shieldTouchSound);
                    rw.NodeRef<CPlugSound>(ref n.shieldDestroySound);
                    rw.String(ref n.shieldTouchParticleRef);
                    if (n.ShieldTouchParticleRef==null||n.ShieldTouchParticleRef=="")
                    {
                        rw.NodeRef<CPlugParticleEmitterModel>(ref n.shieldTouchParticle);
                    }
                }
                if (Version >= 6)
                {
                    rw.Int32(ref U01);
                    rw.Single(ref U02);
                    rw.Single(ref U03);
                    rw.Int32(ref U04);
                }
                if (Version >= 5)
                {
                    rw.Single(ref U05);
                    rw.Boolean(ref U06);
                    rw.Boolean(ref U07);
                }
                if (Version >= 4)
                {
                    rw.Int32(ref n.textureNotches);
                }
                if (Version >= 3)
                {
                    rw.Vec3(ref n.relativePos);
                }
                if (Version >= 2)
                {
                    rw.Boolean(ref n.needActivation);
                }
                if (Version >= 1)
                {
                    rw.Boolean(ref n.isBouncing);
                    rw.Int32(ref n.shieldArmor);
                    rw.Int32(ref n.shieldDuration);
                }
                rw.String(ref n.shapeRef);
                if (n.ShapeRef==null||n.ShapeRef=="")
                {
                    rw.NodeRef<CPlugSurface>(ref n.shape);
                }
                rw.String(ref n.shapeVisModelRef);
                if (n.ShapeVisModelRef==null||n.ShapeVisModelRef=="")
                {
                    rw.NodeRef<CPlugSolid2Model>(ref n.shapeVisModel);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09111000 => new Chunk09111000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09094000)]
    public partial class CPlugVehicleGearBox : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09094000;

        [Chunk(0x09094001)]
        public partial class Chunk09094001 : Chunk<CPlugVehicleGearBox>, IVersionable
        {
            public override uint Id => 0x09094001;

            public int Version { get; set; }

            public float[]? U01;
            public bool U02;
            public int U03;
            public int U04;
            public float U05;
            public float U06;
            public float U07;
            public float U08;
            public float U09;
            public float U10;
            public float? U11;
            public float? U12;

            public override void ReadWrite(CPlugVehicleGearBox n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Array<float>(ref U01!);
                rw.Boolean(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Single(ref U10);
                if (Version >= 1)
                {
                    rw.Single(ref U11);
                    if (Version >= 2)
                    {
                        rw.Single(ref U12);
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09094001 => new Chunk09094001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09079000)]
    public partial class CPlugMaterial : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09079000;

        private CPlugMaterialCustom? customMaterial;
        [AppliedWithChunk<Chunk09079007>]
        public CPlugMaterialCustom? CustomMaterial { get => customMaterial; set => customMaterial = value; }

        private CPlug? shader;
        [AppliedWithChunk<Chunk09079015>]
        public CPlug? Shader { get => shaderFile?.GetNode(ref shader) ?? shader; set => shader = value; }
        private Components.GbxRefTableFile? shaderFile;
        public Components.GbxRefTableFile? ShaderFile { get => shaderFile; set => shaderFile = value; }
        public CPlug? GetShader(GbxReadSettings settings = default, bool exceptions = false) => shaderFile?.GetNode(ref shader, settings, exceptions) ?? shader;

        [Chunk(0x09079001)]
        public partial class Chunk09079001 : Chunk<CPlugMaterial>
        {
            public override uint Id => 0x09079001;

            public CMwNod? U01;

            public override void ReadWrite(CPlugMaterial n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
            }
        }

        [Chunk(0x09079002)]
        public partial class Chunk09079002 : Chunk<CPlugMaterial>
        {
            public override uint Id => 0x09079002;

            public int U01;

            public override void ReadWrite(CPlugMaterial n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x09079004)]
        public partial class Chunk09079004 : Chunk<CPlugMaterial>
        {
            public override uint Id => 0x09079004;


            public override void ReadWrite(CPlugMaterial n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<DeviceMat>(ref n.deviceMaterials!, version: 0x004);
            }
        }

        [Chunk(0x09079007)]
        public partial class Chunk09079007 : Chunk<CPlugMaterial>
        {
            public override uint Id => 0x09079007;


            public override void ReadWrite(CPlugMaterial n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugMaterialCustom>(ref n.customMaterial);
            }
        }

        [Chunk(0x09079009)]
        public partial class Chunk09079009 : Chunk<CPlugMaterial>
        {
            public override uint Id => 0x09079009;

        }

        [Chunk(0x0907900A)]
        public partial class Chunk0907900A : Chunk<CPlugMaterial>
        {
            public override uint Id => 0x0907900A;

            public int U01;

            public override void ReadWrite(CPlugMaterial n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0907900D)]
        public partial class Chunk0907900D : Chunk<CPlugMaterial>
        {
            public override uint Id => 0x0907900D;

        }

        [Chunk(0x0907900E)]
        public partial class Chunk0907900E : Chunk<CPlugMaterial>
        {
            public override uint Id => 0x0907900E;

            public short U01;
        }

        [Chunk(0x0907900F)]
        public partial class Chunk0907900F : Chunk<CPlugMaterial>
        {
            public override uint Id => 0x0907900F;

            public int U01;

            public override void ReadWrite(CPlugMaterial n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x09079010)]
        public partial class Chunk09079010 : Chunk<CPlugMaterial>
        {
            public override uint Id => 0x09079010;

            public float U01;

            public override void ReadWrite(CPlugMaterial n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x09079011)]
        public partial class Chunk09079011 : Chunk<CPlugMaterial>
        {
            public override uint Id => 0x09079011;

            public string[]? U01;

            public override void ReadWrite(CPlugMaterial n, GbxReaderWriter rw)
            {
                rw.ArrayId(ref U01!);
            }
        }

        [Chunk(0x09079012)]
        public partial class Chunk09079012 : SkippableChunk<CPlugMaterial>
        {
            public override uint Id => 0x09079012;

            public override bool Ignore => true;

        }

        [Chunk(0x09079013)]
        public partial class Chunk09079013 : SkippableChunk<CPlugMaterial>
        {
            public override uint Id => 0x09079013;

            public override bool Ignore => true;

        }

        [Chunk(0x09079014)]
        public partial class Chunk09079014 : SkippableChunk<CPlugMaterial>
        {
            public override uint Id => 0x09079014;

            public override bool Ignore => true;

        }

        [Chunk(0x09079015)]
        public partial class Chunk09079015 : Chunk<CPlugMaterial>, IVersionable
        {
            public override uint Id => 0x09079015;

            public int Version { get; set; }

            public int[]? U01;
            public int U02;
            public CPlugMaterialColorTargetTable[]? U03;
            public CMwNod? U04;

            public override void ReadWrite(CPlugMaterial n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlug>(ref n.shader, ref n.shaderFile);
                if (n.Shader==null&&n.ShaderFile==null)
                {
                    rw.ArrayReadableWritable<DeviceMat>(ref n.deviceMaterials!, version: 0x015);
                    rw.Array<int>(ref U01!);
                    if (Version >= 3)
                    {
                        rw.Int32(ref U02);
                    }
                }
                if (n.Shader!=null||n.ShaderFile!=null)
                {
                    rw.ArrayNodeRef<CPlugMaterialColorTargetTable>(ref U03!);
                    if (Version >= 7)
                    {
                        rw.NodeRef<CMwNod>(ref U04);
                    }
                }
            }
        }

        [Chunk(0x09079016)]
        public partial class Chunk09079016 : Chunk<CPlugMaterial>, IVersionable
        {
            public override uint Id => 0x09079016;

            public int Version { get; set; }

            public uint U01;

            public override void ReadWrite(CPlugMaterial n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x09079017)]
        public partial class Chunk09079017 : Chunk<CPlugMaterial>, IVersionable
        {
            public override uint Id => 0x09079017;

            public int Version { get; set; }

            public uint U01;
            public int U02;
            public int U03;
            public string? U04;

            public override void ReadWrite(CPlugMaterial n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.UInt32(ref U01);
                if (Version >= 1)
                {
                    rw.Int32(ref U02);
                    rw.Int32(ref U03);
                    rw.String(ref U04);
                }
            }
        }

        [Chunk(0x09079019)]
        public partial class Chunk09079019 : SkippableChunk<CPlugMaterial>
        {
            public override uint Id => 0x09079019;

            public override bool Ignore => true;

        }

        public sealed partial class DeviceMat : IReadableWritable
        {

            private short u01;
            public short U01 { get => u01; set => u01 = value; }

            private short u02;
            public short U02 { get => u02; set => u02 = value; }

            private bool u03;
            public bool U03 { get => u03; set => u03 = value; }

            private CPlugShader? shader1;
            public CPlugShader? Shader1 { get => shader1File?.GetNode(ref shader1) ?? shader1; set => shader1 = value; }
            private Components.GbxRefTableFile? shader1File;
            public Components.GbxRefTableFile? Shader1File { get => shader1File; set => shader1File = value; }
            public CPlugShader? GetShader1(GbxReadSettings settings = default, bool exceptions = false) => shader1File?.GetNode(ref shader1, settings, exceptions) ?? shader1;

            private CPlugShader? shader2;
            public CPlugShader? Shader2 { get => shader2File?.GetNode(ref shader2) ?? shader2; set => shader2 = value; }
            private Components.GbxRefTableFile? shader2File;
            public Components.GbxRefTableFile? Shader2File { get => shader2File; set => shader2File = value; }
            public CPlugShader? GetShader2(GbxReadSettings settings = default, bool exceptions = false) => shader2File?.GetNode(ref shader2, settings, exceptions) ?? shader2;

            private CPlugShader? shader3;
            public CPlugShader? Shader3 { get => shader3File?.GetNode(ref shader3) ?? shader3; set => shader3 = value; }
            private Components.GbxRefTableFile? shader3File;
            public Components.GbxRefTableFile? Shader3File { get => shader3File; set => shader3File = value; }
            public CPlugShader? GetShader3(GbxReadSettings settings = default, bool exceptions = false) => shader3File?.GetNode(ref shader3, settings, exceptions) ?? shader3;

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int16(ref u01);
                rw.Int16(ref u02);
                if (v >= 4)
                {
                    rw.Boolean(ref u03);
                }
                rw.NodeRef<CPlugShader>(ref shader1, ref shader1File);
                if (v >= 9)
                {
                    rw.NodeRef<CPlugShader>(ref shader2, ref shader2File);
                    rw.NodeRef<CPlugShader>(ref shader3, ref shader3File);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09079001 => new Chunk09079001(),
            0x09079002 => new Chunk09079002(),
            0x09079004 => new Chunk09079004(),
            0x09079007 => new Chunk09079007(),
            0x09079009 => new Chunk09079009(),
            0x0907900A => new Chunk0907900A(),
            0x0907900D => new Chunk0907900D(),
            0x0907900E => new Chunk0907900E(),
            0x0907900F => new Chunk0907900F(),
            0x09079010 => new Chunk09079010(),
            0x09079011 => new Chunk09079011(),
            0x09079012 => new Chunk09079012(),
            0x09079013 => new Chunk09079013(),
            0x09079014 => new Chunk09079014(),
            0x09079015 => new Chunk09079015(),
            0x09079016 => new Chunk09079016(),
            0x09079017 => new Chunk09079017(),
            0x09079019 => new Chunk09079019(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09180000)]
    public partial class CPlugClouds : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09180000;

        private External<CPlugSolid>[]? solidFids;
        [AppliedWithChunk<Chunk09180000>]
        [AppliedWithChunk<Chunk09180004>]
        public External<CPlugSolid>[]? SolidFids { get => solidFids; set => solidFids = value; }

        private float bottomNearZ;
        [AppliedWithChunk<Chunk09180000>]
        [AppliedWithChunk<Chunk09180004>]
        public float BottomNearZ { get => bottomNearZ; set => bottomNearZ = value; }

        private float bottomFarZ;
        [AppliedWithChunk<Chunk09180000>]
        [AppliedWithChunk<Chunk09180004>]
        public float BottomFarZ { get => bottomFarZ; set => bottomFarZ = value; }

        private CPlugFileImg? imageColorMin;
        [AppliedWithChunk<Chunk09180000>]
        [AppliedWithChunk<Chunk09180004>]
        public CPlugFileImg? ImageColorMin { get => imageColorMinFile?.GetNode(ref imageColorMin) ?? imageColorMin; set => imageColorMin = value; }
        private Components.GbxRefTableFile? imageColorMinFile;
        public Components.GbxRefTableFile? ImageColorMinFile { get => imageColorMinFile; set => imageColorMinFile = value; }
        public CPlugFileImg? GetImageColorMin(GbxReadSettings settings = default, bool exceptions = false) => imageColorMinFile?.GetNode(ref imageColorMin, settings, exceptions) ?? imageColorMin;

        private CPlugFileImg? imageColorMax;
        [AppliedWithChunk<Chunk09180000>]
        [AppliedWithChunk<Chunk09180004>]
        public CPlugFileImg? ImageColorMax { get => imageColorMaxFile?.GetNode(ref imageColorMax) ?? imageColorMax; set => imageColorMax = value; }
        private Components.GbxRefTableFile? imageColorMaxFile;
        public Components.GbxRefTableFile? ImageColorMaxFile { get => imageColorMaxFile; set => imageColorMaxFile = value; }
        public CPlugFileImg? GetImageColorMax(GbxReadSettings settings = default, bool exceptions = false) => imageColorMaxFile?.GetNode(ref imageColorMax, settings, exceptions) ?? imageColorMax;

        private int lighting;
        [AppliedWithChunk<Chunk09180000>]
        [AppliedWithChunk<Chunk09180004>]
        public int Lighting { get => lighting; set => lighting = value; }

        private Vec2[]? pointHeights;
        [AppliedWithChunk<Chunk09180002>]
        public Vec2[]? PointHeights { get => pointHeights; set => pointHeights = value; }

        private int heightCenter;
        [AppliedWithChunk<Chunk09180003>]
        public int HeightCenter { get => heightCenter; set => heightCenter = value; }

        private Vec2 heightCenterXZ;
        [AppliedWithChunk<Chunk09180003>]
        public Vec2 HeightCenterXZ { get => heightCenterXZ; set => heightCenterXZ = value; }

        private float speedScale;
        [AppliedWithChunk<Chunk09180004>]
        public float SpeedScale { get => speedScale; set => speedScale = value; }

        [Chunk(0x09180000)]
        public partial class Chunk09180000 : Chunk<CPlugClouds>
        {
            public override uint Id => 0x09180000;


            public override void ReadWrite(CPlugClouds n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef<CPlugSolid>(ref n.solidFids!);
                rw.Single(ref n.bottomNearZ);
                rw.Single(ref n.bottomFarZ);
                rw.NodeRef<CPlugFileImg>(ref n.imageColorMin, ref n.imageColorMinFile);
                rw.NodeRef<CPlugFileImg>(ref n.imageColorMax, ref n.imageColorMaxFile);
                rw.Int32(ref n.lighting);
            }
        }

        [Chunk(0x09180002)]
        public partial class Chunk09180002 : Chunk<CPlugClouds>
        {
            public override uint Id => 0x09180002;


            public override void ReadWrite(CPlugClouds n, GbxReaderWriter rw)
            {
                rw.Array<Vec2>(ref n.pointHeights!);
            }
        }

        [Chunk(0x09180003)]
        public partial class Chunk09180003 : Chunk<CPlugClouds>
        {
            public override uint Id => 0x09180003;


            public override void ReadWrite(CPlugClouds n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.heightCenter);
                rw.Vec2(ref n.heightCenterXZ);
            }
        }

        [Chunk(0x09180004)]
        public partial class Chunk09180004 : Chunk09180000
        {
            public override uint Id => 0x09180004;


            public override void ReadWrite(CPlugClouds n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.Single(ref n.speedScale);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09180000 => new Chunk09180000(),
            0x09180002 => new Chunk09180002(),
            0x09180003 => new Chunk09180003(),
            0x09180004 => new Chunk09180004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09011000)]
    public partial class CPlugBitmap : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09011000;

        private CPlugFileImg? image;
        [AppliedWithChunk<Chunk09011014>]
        [AppliedWithChunk<Chunk09011015>]
        [AppliedWithChunk<Chunk09011018>]
        [AppliedWithChunk<Chunk09011022>]
        public CPlugFileImg? Image { get => imageFile?.GetNode(ref image) ?? image; set => image = value; }
        private Components.GbxRefTableFile? imageFile;
        public Components.GbxRefTableFile? ImageFile { get => imageFile; set => imageFile = value; }
        public CPlugFileImg? GetImage(GbxReadSettings settings = default, bool exceptions = false) => imageFile?.GetNode(ref image, settings, exceptions) ?? image;

        private ulong flags;
        [AppliedWithChunk<Chunk09011014>]
        [AppliedWithChunk<Chunk09011015>]
        [AppliedWithChunk<Chunk09011018>]
        [AppliedWithChunk<Chunk09011022>]
        public ulong Flags { get => flags; set => flags = value; }

        private float mipMapLowerAlpha;
        [AppliedWithChunk<Chunk09011014>]
        [AppliedWithChunk<Chunk09011015>]
        [AppliedWithChunk<Chunk09011018>]
        [AppliedWithChunk<Chunk09011022>]
        public float MipMapLowerAlpha { get => mipMapLowerAlpha; set => mipMapLowerAlpha = value; }

        private float bumpScaleFactor;
        [AppliedWithChunk<Chunk09011014>]
        [AppliedWithChunk<Chunk09011015>]
        [AppliedWithChunk<Chunk09011018>]
        [AppliedWithChunk<Chunk09011022>]
        public float BumpScaleFactor { get => bumpScaleFactor; set => bumpScaleFactor = value; }

        private float mipMapLodBiasDefault;
        [AppliedWithChunk<Chunk09011014>]
        [AppliedWithChunk<Chunk09011015>]
        [AppliedWithChunk<Chunk09011018>]
        [AppliedWithChunk<Chunk09011022>]
        public float MipMapLodBiasDefault { get => mipMapLodBiasDefault; set => mipMapLodBiasDefault = value; }

        private int borderRGB;
        [AppliedWithChunk<Chunk09011014>]
        [AppliedWithChunk<Chunk09011015>]
        [AppliedWithChunk<Chunk09011018>]
        [AppliedWithChunk<Chunk09011022>]
        public int BorderRGB { get => borderRGB; set => borderRGB = value; }

        private uint flags2;
        [AppliedWithChunk<Chunk09011017>]
        [AppliedWithChunk<Chunk0901101B>]
        [AppliedWithChunk<Chunk0901101F>]
        [AppliedWithChunk<Chunk09011024>]
        public uint Flags2 { get => flags2; set => flags2 = value; }

        private Vec2 defaultTexCoordScale;
        [AppliedWithChunk<Chunk09011017>]
        [AppliedWithChunk<Chunk0901101C>]
        [AppliedWithChunk<Chunk09011025>]
        public Vec2 DefaultTexCoordScale { get => defaultTexCoordScale; set => defaultTexCoordScale = value; }

        private float bumpScaleMipLevel;
        [AppliedWithChunk<Chunk09011019>]
        public float BumpScaleMipLevel { get => bumpScaleMipLevel; set => bumpScaleMipLevel = value; }

        private Vec2 defaultTexCoordTrans;
        [AppliedWithChunk<Chunk0901101C>]
        [AppliedWithChunk<Chunk09011025>]
        public Vec2 DefaultTexCoordTrans { get => defaultTexCoordTrans; set => defaultTexCoordTrans = value; }

        private float defaultTexCoordRotate;
        [AppliedWithChunk<Chunk0901101C>]
        [AppliedWithChunk<Chunk09011025>]
        public float DefaultTexCoordRotate { get => defaultTexCoordRotate; set => defaultTexCoordRotate = value; }

        private Vec2[]? atlasCountUVs;
        [AppliedWithChunk<Chunk0901101E>]
        public Vec2[]? AtlasCountUVs { get => atlasCountUVs; set => atlasCountUVs = value; }

        private float[]? mipMapFadeAlphas;
        [AppliedWithChunk<Chunk09011020>]
        public float[]? MipMapFadeAlphas { get => mipMapFadeAlphas; set => mipMapFadeAlphas = value; }

        private CPlugSpriteParam? spriteParam;
        [AppliedWithChunk<Chunk0901102A>]
        public CPlugSpriteParam? SpriteParam { get => spriteParam; set => spriteParam = value; }

        private CPlugBitmapAtlas? atlas;
        [AppliedWithChunk<Chunk0901102B>]
        public CPlugBitmapAtlas? Atlas { get => atlas; set => atlas = value; }

        private CPlugBitmapDecals? decals;
        [AppliedWithChunk<Chunk0901102C>]
        public CPlugBitmapDecals? Decals { get => decals; set => decals = value; }

        private float heightInMeters;
        [AppliedWithChunk<Chunk09011033>]
        public float HeightInMeters { get => heightInMeters; set => heightInMeters = value; }

        private CPlugImageArray? imageArray;
        [AppliedWithChunk<Chunk09011034>]
        public CPlugImageArray? ImageArray { get => imageArray; set => imageArray = value; }

        private string? imageArraySuffix;
        [AppliedWithChunk<Chunk09011034>]
        public string? ImageArraySuffix { get => imageArraySuffix; set => imageArraySuffix = value; }

        private string[]? imageArrayFids;
        [AppliedWithChunk<Chunk09011034>]
        public string[]? ImageArrayFids { get => imageArrayFids; set => imageArrayFids = value; }

        private CPlugBitmapArray? bitmapArray;
        [AppliedWithChunk<Chunk09011034>]
        public CPlugBitmapArray? BitmapArray { get => bitmapArray; set => bitmapArray = value; }

        private string? bitmapArrayElemName;
        [AppliedWithChunk<Chunk09011034>]
        public string? BitmapArrayElemName { get => bitmapArrayElemName; set => bitmapArrayElemName = value; }

        [Chunk(0x09011014)]
        public partial class Chunk09011014 : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x09011014;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugFileImg>(ref n.image, ref n.imageFile);
                rw.UInt64(ref n.flags);
                rw.Single(ref n.mipMapLowerAlpha);
                rw.Single(ref n.bumpScaleFactor);
                rw.Single(ref n.mipMapLodBiasDefault);
                rw.Int32(ref n.borderRGB);
            }
        }

        [Chunk(0x09011015)]
        public partial class Chunk09011015 : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x09011015;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugFileImg>(ref n.image, ref n.imageFile);
                rw.UInt64(ref n.flags);
                rw.Single(ref n.mipMapLowerAlpha);
                rw.Single(ref n.bumpScaleFactor);
                rw.Single(ref n.mipMapLodBiasDefault);
                rw.Int32(ref n.borderRGB);
            }
        }

        [Chunk(0x09011017)]
        public partial class Chunk09011017 : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x09011017;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.UInt32(ref n.flags2);
                rw.Vec2(ref n.defaultTexCoordScale);
            }
        }

        [Chunk(0x09011018)]
        public partial class Chunk09011018 : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x09011018;

            public CMwNod? U01;

            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugFileImg>(ref n.image, ref n.imageFile);
                rw.UInt64(ref n.flags);
                rw.Single(ref n.mipMapLowerAlpha);
                rw.Single(ref n.bumpScaleFactor);
                rw.Single(ref n.mipMapLodBiasDefault);
                rw.Int32(ref n.borderRGB);
                if (n.Image!=null)
                {
                    rw.NodeRef<CMwNod>(ref U01);
                }
            }
        }

        [Chunk(0x09011019)]
        public partial class Chunk09011019 : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x09011019;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.Single(ref n.bumpScaleMipLevel);
            }
        }

        [Chunk(0x0901101B)]
        public partial class Chunk0901101B : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x0901101B;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.UInt32(ref n.flags2);
            }
        }

        [Chunk(0x0901101C)]
        public partial class Chunk0901101C : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x0901101C;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.Vec2(ref n.defaultTexCoordScale);
                rw.Vec2(ref n.defaultTexCoordTrans);
                rw.Single(ref n.defaultTexCoordRotate);
            }
        }

        [Chunk(0x0901101D)]
        public partial class Chunk0901101D : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x0901101D;

            public short U01;
            public short U02;

            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.Int16(ref U01);
                rw.Int16(ref U02);
            }
        }

        [Chunk(0x0901101E)]
        public partial class Chunk0901101E : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x0901101E;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.Array<Vec2>(ref n.atlasCountUVs!);
            }
        }

        [Chunk(0x0901101F)]
        public partial class Chunk0901101F : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x0901101F;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.UInt32(ref n.flags2);
            }
        }

        [Chunk(0x09011020)]
        public partial class Chunk09011020 : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x09011020;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.Array<float>(ref n.mipMapFadeAlphas!);
            }
        }

        [Chunk(0x09011021)]
        public partial class Chunk09011021 : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x09011021;

            public uint U01;

            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x09011022)]
        public partial class Chunk09011022 : Chunk09011018
        {
            public override uint Id => 0x09011022;

        }

        [Chunk(0x09011023)]
        public partial class Chunk09011023 : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x09011023;

            public uint U01;

            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x09011024)]
        public partial class Chunk09011024 : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x09011024;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.UInt32(ref n.flags2);
            }
        }

        [Chunk(0x09011025)]
        public partial class Chunk09011025 : Chunk0901101C
        {
            public override uint Id => 0x09011025;

            public uint U01;

            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x09011028)]
        public partial class Chunk09011028 : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x09011028;

            public Int2 U01;

            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.Int2(ref U01);
            }
        }

        [Chunk(0x0901102A)]
        public partial class Chunk0901102A : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x0901102A;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugSpriteParam>(ref n.spriteParam);
            }
        }

        [Chunk(0x0901102B)]
        public partial class Chunk0901102B : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x0901102B;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugBitmapAtlas>(ref n.atlas);
            }
        }

        [Chunk(0x0901102C)]
        public partial class Chunk0901102C : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x0901102C;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugBitmapDecals>(ref n.decals);
            }
        }

        [Chunk(0x0901102D)]
        public partial class Chunk0901102D : Chunk<CPlugBitmap>, IVersionable
        {
            public override uint Id => 0x0901102D;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x09011030)]
        public partial class Chunk09011030 : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x09011030;

        }

        [Chunk(0x09011032)]
        public partial class Chunk09011032 : Chunk<CPlugBitmap>, IVersionable
        {
            public override uint Id => 0x09011032;

            public int Version { get; set; }

            public uint U01;

            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x09011033)]
        public partial class Chunk09011033 : Chunk<CPlugBitmap>
        {
            public override uint Id => 0x09011033;


            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.Single(ref n.heightInMeters);
            }
        }

        [Chunk(0x09011034)]
        public partial class Chunk09011034 : Chunk<CPlugBitmap>, IVersionable
        {
            public override uint Id => 0x09011034;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugImageArray>(ref n.imageArray);
                if (Version >= 1)
                {
                    rw.String(ref n.imageArraySuffix);
                    if (Version >= 2)
                    {
                        rw.ArrayString(ref n.imageArrayFids!);
                        if (Version >= 3)
                        {
                            rw.NodeRef<CPlugBitmapArray>(ref n.bitmapArray);
                            rw.String(ref n.bitmapArrayElemName);
                            if (Version == 4)
                            {
                                rw.Int32(ref U01);
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x09011035)]
        public partial class Chunk09011035 : Chunk<CPlugBitmap>, IVersionable
        {
            public override uint Id => 0x09011035;

            public int Version { get; set; }

            public short U01;

            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int16(ref U01);
            }
        }

        [Chunk(0x09011036)]
        public partial class Chunk09011036 : Chunk<CPlugBitmap>, IVersionable
        {
            public override uint Id => 0x09011036;

            public int Version { get; set; }

            public CMwNod? U01;
            public string? U02;
            public Vec2 U03;
            public Vec2 U04;
            public int U05;
            public CMwNod? U06;

            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CMwNod>(ref U01);
                if (Version == 0)
                {
                    rw.Id(ref U02);
                }
                if (Version >= 1)
                {
                    if (U01==null)
                    {
                        rw.Id(ref U02);
                    }
                    if (U01!=null)
                    {
                        rw.Vec2(ref U03);
                        rw.Vec2(ref U04);
                        rw.Int32(ref U05);
                    }
                }
                rw.NodeRef<CMwNod>(ref U06);
            }
        }

        [Chunk(0x09011037)]
        public partial class Chunk09011037 : Chunk<CPlugBitmap>, IVersionable
        {
            public override uint Id => 0x09011037;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;
            public int U07;
            public int U08;

            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
                rw.Int32(ref U07);
                rw.Int32(ref U08);
            }
        }

        [Chunk(0x09011038)]
        public partial class Chunk09011038 : Chunk<CPlugBitmap>, IVersionable
        {
            public override uint Id => 0x09011038;

            public int Version { get; set; }

            public CPlugBitmapAtlas? U01;
            public int U02;

            public override void ReadWrite(CPlugBitmap n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugBitmapAtlas>(ref U01);
                rw.Int32(ref U02);
            }
        }

        public sealed partial class SpecularSubMapCat : IReadableWritable
        {

            private float u01;
            public float U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Single(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
            }
        }

        public enum EUsage
        {
            Color,
            Light,
            Height2DuDv,
            Render,
            Height2DuDvLumi,
            Height2NxNyNz,
            Height2NxNy,
            Depth,
            DispH01,
            Height2NormPal8b,
            NxNyNz,
            NxNy,
            NormPal8b,
            NormPal16b,
            ColorFloat,
            RenderFloat,
            Height2DuDv1,
            Alpha,
            LightAlpha,
            Height2RxG0BzAy,
            NormRxG0BzAy,
            TexCoord,
            Render16b,
            Vertex,
            Height2BumpTxTy,
            BumpTxTy,
            Height2R0GyBzAx,
            NormR0GyBzAx,
            NormXYZ0YZX,
        }

        public enum EGxUVGenerate
        {
            NoGenerate,
            CameraVertex,
            WorldVertex,
            WorldVertexXY,
            WorldVertexXZ,
            WorldVertexYZ,
            CameraNormal,
            WorldNormal,
            CameraReflectionVector,
            WorldReflectionVector,
            WorldNormalNeg,
            WaterReflectionVector,
            Hack1Vertex,
            MapTexel,
            FogPlane0,
            Vsk3SeaFoam,
            ImageSpace,
            LightDir0Reflect,
            EyeNormal,
            ShadowB1Pw01,
            Tex3AsPosPrCamera,
            FlatWaterReflect,
            FlatWaterRefract,
            FlatWaterFresnel,
        }

        public enum EGxTexFilter
        {
            Point,
            Bilinear,
            Trilinear,
            Anisotropic,
        }

        public enum ECubeFace
        {
            None,
            XPos,
            XNeg,
            YPos,
            YNeg,
            ZPos,
            ZNeg,
        }

        public enum EColorDepth
        {
            DefaultColorDepth,
            Color16b,
            Color32b,
        }

        public enum EGxTexAddress
        {
            Wrap,
            Mirror,
            Clamp,
            BorderSM3,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09011014 => new Chunk09011014(),
            0x09011015 => new Chunk09011015(),
            0x09011017 => new Chunk09011017(),
            0x09011018 => new Chunk09011018(),
            0x09011019 => new Chunk09011019(),
            0x0901101B => new Chunk0901101B(),
            0x0901101C => new Chunk0901101C(),
            0x0901101D => new Chunk0901101D(),
            0x0901101E => new Chunk0901101E(),
            0x0901101F => new Chunk0901101F(),
            0x09011020 => new Chunk09011020(),
            0x09011021 => new Chunk09011021(),
            0x09011022 => new Chunk09011022(),
            0x09011023 => new Chunk09011023(),
            0x09011024 => new Chunk09011024(),
            0x09011025 => new Chunk09011025(),
            0x09011028 => new Chunk09011028(),
            0x0901102A => new Chunk0901102A(),
            0x0901102B => new Chunk0901102B(),
            0x0901102C => new Chunk0901102C(),
            0x0901102D => new Chunk0901102D(),
            0x09011030 => new Chunk09011030(),
            0x09011032 => new Chunk09011032(),
            0x09011033 => new Chunk09011033(),
            0x09011034 => new Chunk09011034(),
            0x09011035 => new Chunk09011035(),
            0x09011036 => new Chunk09011036(),
            0x09011037 => new Chunk09011037(),
            0x09011038 => new Chunk09011038(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09006000)]
    public partial class CPlugVisual : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09006000;

        private Int3[]? subVisuals;
        [AppliedWithChunk<Chunk09006005>]
        public Int3[]? SubVisuals { get => subVisuals; set => subVisuals = value; }

        private Split[]? splits;
        [AppliedWithChunk<Chunk0900600B>]
        public Split[]? Splits { get => splits; set => splits = value; }

        private BitmapElemToPack[]? bitmapElemToPacks;
        [AppliedWithChunk<Chunk0900600E>]
        [AppliedWithChunk<Chunk0900600F>]
        public BitmapElemToPack[]? BitmapElemToPacks { get => bitmapElemToPacks; set => bitmapElemToPacks = value; }

        private int morphCount;
        [AppliedWithChunk<Chunk09006010>]
        public int MorphCount { get => morphCount; set => morphCount = value; }

        [Chunk(0x09006001)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk09006001 : Chunk<CPlugVisual>
        {
            public override uint Id => 0x09006001;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;

            public string? U01;

            public override void ReadWrite(CPlugVisual n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        [Chunk(0x09006004)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk09006004 : Chunk<CPlugVisual>
        {
            public override uint Id => 0x09006004;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;

            public CMwNod? U01;

            public override void ReadWrite(CPlugVisual n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
            }
        }

        [Chunk(0x09006005)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk09006005 : Chunk<CPlugVisual>
        {
            public override uint Id => 0x09006005;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CPlugVisual n, GbxReaderWriter rw)
            {
                rw.Array<Int3>(ref n.subVisuals!); // SSubVisual?
            }
        }

        [Chunk(0x09006006)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk09006006 : Chunk<CPlugVisual>
        {
            public override uint Id => 0x09006006;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMNESWC;

        }

        [Chunk(0x09006007)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX)]
        public partial class Chunk09006007 : Chunk<CPlugVisual>
        {
            public override uint Id => 0x09006007;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX;

            public bool U01;

            public override void ReadWrite(CPlugVisual n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x09006008)]
        [ChunkGameVersion(GameVersion.TM10)]
        public partial class Chunk09006008 : Chunk<CPlugVisual>
        {
            public override uint Id => 0x09006008;

            public override GameVersion GameVersion => GameVersion.TM10;

        }

        [Chunk(0x09006009)]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk09006009 : Chunk<CPlugVisual>
        {
            public override uint Id => 0x09006009;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;

            public float U01;

            public override void ReadWrite(CPlugVisual n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x0900600A)]
        [ChunkGameVersion(GameVersion.TMSX)]
        public partial class Chunk0900600A : Chunk<CPlugVisual>
        {
            public override uint Id => 0x0900600A;

            public override GameVersion GameVersion => GameVersion.TMSX;

        }

        [Chunk(0x0900600B)]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0900600B : Chunk<CPlugVisual>
        {
            public override uint Id => 0x0900600B;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CPlugVisual n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<Split>(ref n.splits!); // SSplit array
            }
        }

        [Chunk(0x0900600C)]
        [ChunkGameVersion(GameVersion.TMNESWC)]
        public partial class Chunk0900600C : Chunk<CPlugVisual>
        {
            public override uint Id => 0x0900600C;

            public override GameVersion GameVersion => GameVersion.TMNESWC;

        }

        [Chunk(0x0900600D)]
        public partial class Chunk0900600D : Chunk<CPlugVisual>
        {
            public override uint Id => 0x0900600D;

        }

        [Chunk(0x0900600E)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk0900600E : Chunk0900600D
        {
            public override uint Id => 0x0900600E;

            public override GameVersion GameVersion => GameVersion.TMF;


            public override void Read(CPlugVisual n, GbxReader r)
            {
                base.Read(n, r);
                n.BitmapElemToPacks = r.ReadArrayReadable<BitmapElemToPack>();
            }

            public override void Write(CPlugVisual n, GbxWriter w)
            {
                base.Write(n, w);
                w.WriteArrayWritable<BitmapElemToPack>(n.BitmapElemToPacks);
            }
        }

        [Chunk(0x0900600F)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 4, 5)]
        public partial class Chunk0900600F : Chunk0900600E
        {
            public override uint Id => 0x0900600F;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

        }

        [Chunk(0x09006010)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 0, 0)]
        public partial class Chunk09006010 : Chunk<CPlugVisual>, IVersionable
        {
            public override uint Id => 0x09006010;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }


            public override void ReadWrite(CPlugVisual n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.morphCount);
                if (n.MorphCount>0)
                {
                    throw new ("");
                }
            }
        }

        public sealed partial class BitmapElemToPack : IReadable, IWritable
        {
            public int U01 { get; set; }
            public int U02 { get; set; }
            public int U03 { get; set; }
            public int U04 { get; set; }
            public int U05 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                U01 = r.ReadInt32();
                U02 = r.ReadInt32();
                U03 = r.ReadInt32();
                U04 = r.ReadInt32();
                U05 = r.ReadInt32();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(U01);
                w.Write(U02);
                w.Write(U03);
                w.Write(U04);
                w.Write(U05);
            }
        }

        public sealed partial class Split : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private BoxAligned boundingBox;
            public BoxAligned BoundingBox { get => boundingBox; set => boundingBox = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Int32(ref u02);
                rw.BoxAligned(ref boundingBox);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09006001 => new Chunk09006001(),
            0x09006004 => new Chunk09006004(),
            0x09006005 => new Chunk09006005(),
            0x09006006 => new Chunk09006006(),
            0x09006007 => new Chunk09006007(),
            0x09006008 => new Chunk09006008(),
            0x09006009 => new Chunk09006009(),
            0x0900600A => new Chunk0900600A(),
            0x0900600B => new Chunk0900600B(),
            0x0900600C => new Chunk0900600C(),
            0x0900600D => new Chunk0900600D(),
            0x0900600E => new Chunk0900600E(),
            0x0900600F => new Chunk0900600F(),
            0x09006010 => new Chunk09006010(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09002000)]
    public partial class CPlugShader : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09002000;

        private CFuncShader? funcShader;
        [AppliedWithChunk<Chunk09002007>]
        [AppliedWithChunk<Chunk0900200E>]
        public CFuncShader? FuncShader { get => funcShaderFile?.GetNode(ref funcShader) ?? funcShader; set => funcShader = value; }
        private Components.GbxRefTableFile? funcShaderFile;
        public Components.GbxRefTableFile? FuncShaderFile { get => funcShaderFile; set => funcShaderFile = value; }
        public CFuncShader? GetFuncShader(GbxReadSettings settings = default, bool exceptions = false) => funcShaderFile?.GetNode(ref funcShader, settings, exceptions) ?? funcShader;

        private CPlugShaderPass[]? passes;
        [AppliedWithChunk<Chunk09002007>]
        [AppliedWithChunk<Chunk0900200E>]
        public CPlugShaderPass[]? Passes { get => passes; set => passes = value; }

        private ushort visibleIdFlags;
        [AppliedWithChunk<Chunk09002010>]
        [AppliedWithChunk<Chunk09002014>]
        [AppliedWithChunk<Chunk09002015>]
        [AppliedWithChunk<Chunk09002016>]
        public ushort VisibleIdFlags { get => visibleIdFlags; set => visibleIdFlags = value; }

        private ulong requirementFlags;
        [AppliedWithChunk<Chunk09002014>]
        [AppliedWithChunk<Chunk09002015>]
        [AppliedWithChunk<Chunk09002016>]
        public ulong RequirementFlags { get => requirementFlags; set => requirementFlags = value; }

        [Chunk(0x09002007)]
        public partial class Chunk09002007 : Chunk<CPlugShader>
        {
            public override uint Id => 0x09002007;

            public CMwNod? U01;

            public override void ReadWrite(CPlugShader n, GbxReaderWriter rw)
            {
                rw.NodeRef<CFuncShader>(ref n.funcShader, ref n.funcShaderFile);
                rw.ArrayNodeRef<CPlugShaderPass>(ref n.passes!);
                rw.NodeRef<CMwNod>(ref U01);
            }
        }

        [Chunk(0x0900200E)]
        public partial class Chunk0900200E : Chunk09002007
        {
            public override uint Id => 0x0900200E;

            public CMwNod[]? U02;

            public override void ReadWrite(CPlugShader n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.ArrayNodeRef<CMwNod>(ref U02!);
            }
        }

        [Chunk(0x09002010)]
        public partial class Chunk09002010 : Chunk<CPlugShader>
        {
            public override uint Id => 0x09002010;

            public ulong U01;
            public float U02;
            public CMwNod? U03;

            public override void ReadWrite(CPlugShader n, GbxReaderWriter rw)
            {
                rw.UInt64(ref U01); // SRequirementOld10 (old flags)
                rw.Single(ref U02);
                rw.NodeRef<CMwNod>(ref U03);
                rw.UInt16(ref n.visibleIdFlags);
            }
        }

        [Chunk(0x09002014)]
        public partial class Chunk09002014 : Chunk<CPlugShader>
        {
            public override uint Id => 0x09002014;

            public float U01;
            public CMwNod? U02;
        }

        [Chunk(0x09002015)]
        public partial class Chunk09002015 : Chunk<CPlugShader>
        {
            public override uint Id => 0x09002015;

            public float U01;
            public CMwNod? U02;

            public override void ReadWrite(CPlugShader n, GbxReaderWriter rw)
            {
                rw.DataUInt64(ref n.requirementFlags); // SRequirement
                rw.Single(ref U01);
                rw.NodeRef<CMwNod>(ref U02);
                rw.UInt16(ref n.visibleIdFlags);
            }
        }

        [Chunk(0x09002016, "flags, latest TMF")]
        public partial class Chunk09002016 : Chunk<CPlugShader>
        {
            public override uint Id => 0x09002016;

            public float U01;
            public CMwNod? U02;

            public override void ReadWrite(CPlugShader n, GbxReaderWriter rw)
            {
                rw.DataUInt64(ref n.requirementFlags); // SRequirement
                rw.Single(ref U01);
                rw.NodeRef<CMwNod>(ref U02);
                rw.UInt16(ref n.visibleIdFlags);
            }
        }

        [Chunk(0x09002018)]
        public partial class Chunk09002018 : Chunk<CPlugShader>
        {
            public override uint Id => 0x09002018;

            public uint U01;

            public override void ReadWrite(CPlugShader n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x09002019)]
        public partial class Chunk09002019 : Chunk<CPlugShader>
        {
            public override uint Id => 0x09002019;

            public UnknownStruct2[]? U01;

            public override void ReadWrite(CPlugShader n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<UnknownStruct2>(ref U01!);
            }
        }

        [Chunk(0x0900201B)]
        public partial class Chunk0900201B : Chunk<CPlugShader>, IVersionable
        {
            public override uint Id => 0x0900201B;

            public int Version { get; set; }

            public float U01;
            public float U02;

            public override void ReadWrite(CPlugShader n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x0900201C)]
        public partial class Chunk0900201C : Chunk<CPlugShader>, IVersionable
        {
            public override uint Id => 0x0900201C;

            public int Version { get; set; }

            public CPlugFileText? U01;
            public Components.GbxRefTableFile? U01File;
            public CMwNod? U02;
            public Components.GbxRefTableFile? U02File;

            public override void ReadWrite(CPlugShader n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugFileText>(ref U01, ref U01File);
                rw.NodeRef<CMwNod>(ref U02, ref U02File);
            }
        }

        [Chunk(0x0900201D)]
        public partial class Chunk0900201D : Chunk<CPlugShader>
        {
            public override uint Id => 0x0900201D;

            public uint U01;

            public override void ReadWrite(CPlugShader n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x0900201E)]
        public partial class Chunk0900201E : Chunk<CPlugShader>, IVersionable
        {
            public override uint Id => 0x0900201E;

            public int Version { get; set; }

            public uint U01;

            public override void ReadWrite(CPlugShader n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x0900201F)]
        public partial class Chunk0900201F : Chunk<CPlugShader>, IVersionable
        {
            public override uint Id => 0x0900201F;

            public int Version { get; set; }

            public UnknownStruct[]? U01;

            public override void ReadWrite(CPlugShader n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<UnknownStruct>(ref U01!);
            }
        }

        [Chunk(0x09002020)]
        public partial class Chunk09002020 : Chunk<CPlugShader>, IVersionable
        {
            public override uint Id => 0x09002020;

            public int Version { get; set; }

            public ulong U01;
            public float U02;
            public CPlugMaterialFx? U03;
            public short U04;

            public override void ReadWrite(CPlugShader n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.UInt64(ref U01);
                rw.Single(ref U02);
                rw.NodeRef<CPlugMaterialFx>(ref U03);
                rw.Int16(ref U04);
            }
        }

        public sealed partial class UnknownStruct : IReadableWritable
        {

            private CMwNod? u01;
            public CMwNod? U01 { get => u01File?.GetNode(ref u01) ?? u01; set => u01 = value; }
            private Components.GbxRefTableFile? u01File;
            public Components.GbxRefTableFile? U01File { get => u01File; set => u01File = value; }
            public CMwNod? GetU01(GbxReadSettings settings = default, bool exceptions = false) => u01File?.GetNode(ref u01, settings, exceptions) ?? u01;

            private bool u02;
            public bool U02 { get => u02; set => u02 = value; }

            private CMwNod? u03;
            public CMwNod? U03 { get => u03; set => u03 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.NodeRef<CMwNod>(ref u01, ref u01File);
                if (U01==null&&U01File==null)
                {
                    rw.Boolean(ref u02);
                    if (U02)
                    {
                        rw.NodeRef<CMwNod>(ref u03);
                    }
                }
            }
        }

        public sealed partial class UnknownStruct2 : IReadableWritable
        {

            private CMwNod? u01;
            public CMwNod? U01 { get => u01File?.GetNode(ref u01) ?? u01; set => u01 = value; }
            private Components.GbxRefTableFile? u01File;
            public Components.GbxRefTableFile? U01File { get => u01File; set => u01File = value; }
            public CMwNod? GetU01(GbxReadSettings settings = default, bool exceptions = false) => u01File?.GetNode(ref u01, settings, exceptions) ?? u01;

            private CMwNod? u02;
            public CMwNod? U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.NodeRef<CMwNod>(ref u01, ref u01File);
                if (U01==null&&U01File==null)
                {
                    rw.NodeRef<CMwNod>(ref u02);
                }
            }
        }

        public enum ESpriteColor0
        {
            Copy,
            NHalfDiagInWorld,
            TmFRallyTreeRGB,
        }

        public enum ESortPosition
        {
            Begining,
            BeforeAlpha01,
            BeforeTrans,
            Ending,
        }

        public enum EVertexSpace
        {
            None,
            Fixed,
            PlaneY,
        }

        public enum EFillMode
        {
            Solid,
            Wired,
            LineWired,
            SolidWired,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09002007 => new Chunk09002007(),
            0x0900200E => new Chunk0900200E(),
            0x09002010 => new Chunk09002010(),
            0x09002014 => new Chunk09002014(),
            0x09002015 => new Chunk09002015(),
            0x09002016 => new Chunk09002016(),
            0x09002018 => new Chunk09002018(),
            0x09002019 => new Chunk09002019(),
            0x0900201B => new Chunk0900201B(),
            0x0900201C => new Chunk0900201C(),
            0x0900201D => new Chunk0900201D(),
            0x0900201E => new Chunk0900201E(),
            0x0900201F => new Chunk0900201F(),
            0x09002020 => new Chunk09002020(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0905E000)]
    public partial class CPlugSoundSurface : CPlugSound, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0905E000;

        [Chunk(0x0905E002)]
        public partial class Chunk0905E002 : Chunk<CPlugSoundSurface>, IVersionable
        {
            public override uint Id => 0x0905E002;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public bool U05;

            public override void ReadWrite(CPlugSoundSurface n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                if (Version >= 2)
                {
                    rw.Boolean(ref U05);
                }
            }
        }

        [Chunk(0x0905E003)]
        public partial class Chunk0905E003 : Chunk<CPlugSoundSurface>
        {
            public override uint Id => 0x0905E003;

            public override bool Ignore => true;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0905E002 => new Chunk0905E002(),
            0x0905E003 => new Chunk0905E003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09057000)]
    public partial class CPlugIndexBuffer : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09057000;

        [Chunk(0x09057000)]
        public partial class Chunk09057000 : Chunk<CPlugIndexBuffer>
        {
            public override uint Id => 0x09057000;

        }

        [Chunk(0x09057001)]
        public partial class Chunk09057001 : Chunk<CPlugIndexBuffer>
        {
            public override uint Id => 0x09057001;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09057000 => new Chunk09057000(),
            0x09057001 => new Chunk09057001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090F4000)]
    public partial class CPlugGameSkin : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090F4000;

        private string? dirName;
        [AppliedWithChunk<HeaderChunk090F4000>]
        [AppliedWithChunk<Chunk090F4004>]
        public string? DirName { get => dirName; set => dirName = value; }

        private string? painterTextureName;
        [AppliedWithChunk<HeaderChunk090F4000>]
        [AppliedWithChunk<Chunk090F4003>]
        [AppliedWithChunk<Chunk090F4004>]
        public string? PainterTextureName { get => painterTextureName; set => painterTextureName = value; }

        private string? painterSceneId;
        [AppliedWithChunk<HeaderChunk090F4000>]
        [AppliedWithChunk<Chunk090F4003>]
        [AppliedWithChunk<Chunk090F4004>]
        public string? PainterSceneId { get => painterSceneId; set => painterSceneId = value; }

        private HeaderFid[]? headerFids;
        [AppliedWithChunk<HeaderChunk090F4000>]
        public HeaderFid[]? HeaderFids { get => headerFids; set => headerFids = value; }

        private string? dirNameAlt;
        [AppliedWithChunk<HeaderChunk090F4000>]
        [AppliedWithChunk<Chunk090F4004>]
        public string? DirNameAlt { get => dirNameAlt; set => dirNameAlt = value; }

        private Fid[]? customizableFids;
        [AppliedWithChunk<Chunk090F4004>]
        public Fid[]? CustomizableFids { get => customizableFids; set => customizableFids = value; }

        [Chunk(0x090F4000)]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4, 2, 4, 5, 5)]
        public partial class HeaderChunk090F4000 : HeaderChunk<CPlugGameSkin>, IVersionable
        {
            public override uint Id => 0x090F4000;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }

            public bool U01;
            public string? U02;
            public int U03;
            public byte U04;

            public override void ReadWrite(CPlugGameSkin n, GbxReaderWriter rw)
            {
                rw.VersionByte(this);
                rw.String(ref n.dirName);
                if (Version >= 1)
                {
                    rw.String(ref n.painterTextureName);
                    rw.String(ref n.painterSceneId);
                }
                rw.ArrayReadableWritable<HeaderFid>(ref n.headerFids!, version: Version, byteLengthPrefix: true);
                if (Version >= 4)
                {
                    rw.String(ref n.dirNameAlt);
                    if (Version >= 5)
                    {
                        rw.Boolean(ref U01); // something dialog?
                        if (Version >= 6)
                        {
                            rw.String(ref U02);
                            if (Version >= 7)
                            {
                                rw.Int32(ref U03);
                                if (Version >= 8)
                                {
                                    rw.Byte(ref U04);
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x090F4000)]
        public partial class Chunk090F4000 : Chunk<CPlugGameSkin>
        {
            public override uint Id => 0x090F4000;

        }

        [Chunk(0x090F4001)]
        public partial class Chunk090F4001 : Chunk<CPlugGameSkin>
        {
            public override uint Id => 0x090F4001;

        }

        [Chunk(0x090F4003)]
        public partial class Chunk090F4003 : Chunk<CPlugGameSkin>
        {
            public override uint Id => 0x090F4003;


            public override void ReadWrite(CPlugGameSkin n, GbxReaderWriter rw)
            {
                rw.String(ref n.painterTextureName);
                rw.String(ref n.painterSceneId);
            }
        }

        [Chunk(0x090F4004)]
        public partial class Chunk090F4004 : Chunk<CPlugGameSkin>, IVersionable
        {
            public override uint Id => 0x090F4004;

            public int Version { get; set; }

            public bool U01;
            public string? U02;
            public int U03;

            public override void ReadWrite(CPlugGameSkin n, GbxReaderWriter rw)
            {
                rw.VersionByte(this);
                rw.String(ref n.dirName);
                if (Version >= 1)
                {
                    rw.String(ref n.painterTextureName);
                    rw.String(ref n.painterSceneId);
                }
                rw.ArrayReadableWritable<Fid>(ref n.customizableFids!, version: Version, byteLengthPrefix: true);
                if (Version >= 4)
                {
                    rw.String(ref n.dirNameAlt);
                    if (Version >= 5)
                    {
                        rw.Boolean(ref U01); // something dialog?
                        if (Version >= 6)
                        {
                            rw.String(ref U02);
                            if (Version >= 7)
                            {
                                rw.Int32(ref U03);
                            }
                        }
                    }
                }
            }
        }

        public sealed partial class HeaderFid : IReadableWritable
        {

            private uint classId;
            public uint ClassId { get => classId; set => classId = value; }

            private string? name;
            public string? Name { get => name; set => name = value; }

            private string? directory;
            public string? Directory { get => directory; set => directory = value; }

            private bool mipMaps;
            public bool MipMaps { get => mipMaps; set => mipMaps = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.UInt32(ref classId);
                rw.String(ref name);
                rw.String(ref directory);
                if (v >= 2)
                {
                    rw.Boolean(ref mipMaps);
                }
            }
        }

        public sealed partial class Fid : IReadableWritable
        {
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090F4000 => new Chunk090F4000(),
            0x090F4001 => new Chunk090F4001(),
            0x090F4003 => new Chunk090F4003(),
            0x090F4004 => new Chunk090F4004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0913A000)]
    public partial class CPlugAnimSkelEditionPose : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0913A000;
    }

    [Class(0x09159000)]
    public partial class CPlugStaticObjectModel : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x09159000;

        private int version;
        public int Version { get => version; set => version = value; }

        private CPlugSolid2Model? mesh;
        public CPlugSolid2Model? Mesh { get => mesh; set => mesh = value; }

        private bool isMeshCollidable;
        public bool IsMeshCollidable { get => isMeshCollidable; set => isMeshCollidable = value; }

        private CPlugSurface? shape;
        public CPlugSurface? Shape { get => shape; set => shape = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.Int32(ref this.version);
            rw.NodeRef<CPlugSolid2Model>(ref mesh);
            rw.Boolean(ref isMeshCollidable, asByte: true);
            if (!IsMeshCollidable)
            {
                rw.NodeRef<CPlugSurface>(ref shape);
            }
        }
    }

    [Class(0x0914C000)]
    public partial class CPlugImageArray : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0914C000;

        private string? folder;
        [AppliedWithChunk<Chunk0914C000>]
        public string? Folder { get => folder; set => folder = value; }

        private Elem[]? layers;
        [AppliedWithChunk<Chunk0914C000>]
        public Elem[]? Layers { get => layers; set => layers = value; }

        private CMwNod? material_VId;
        [AppliedWithChunk<Chunk0914C000>]
        public CMwNod? Material_VId { get => material_VId; set => material_VId = value; }

        private float maskScale;
        [AppliedWithChunk<Chunk0914C000>]
        public float MaskScale { get => maskScale; set => maskScale = value; }

        private string? folder_TextureDecals;
        [AppliedWithChunk<Chunk0914C000>]
        public string? Folder_TextureDecals { get => folder_TextureDecals; set => folder_TextureDecals = value; }

        [Chunk(0x0914C000)]
        public partial class Chunk0914C000 : Chunk<CPlugImageArray>, IVersionable
        {
            public override uint Id => 0x0914C000;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CPlugImageArray n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref n.folder);
                rw.ArrayReadableWritable<Elem>(ref n.layers!, version: Version);
                if (Version >= 4)
                {
                    rw.NodeRef<CMwNod>(ref n.material_VId);
                    if (Version >= 5)
                    {
                        rw.Single(ref n.maskScale);
                        if (Version >= 6)
                        {
                            rw.String(ref n.folder_TextureDecals);
                            if (Version >= 7)
                            {
                                rw.Int32(ref U01);
                            }
                        }
                    }
                }
            }
        }

        public sealed partial class Elem : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            private float u06;
            public float U06 { get => u06; set => u06 = value; }

            private float u07;
            public float U07 { get => u07; set => u07 = value; }

            private float u08;
            public float U08 { get => u08; set => u08 = value; }

            private float u09;
            public float U09 { get => u09; set => u09 = value; }

            private float u10;
            public float U10 { get => u10; set => u10 = value; }

            private float u11;
            public float U11 { get => u11; set => u11 = value; }

            private float u12;
            public float U12 { get => u12; set => u12 = value; }

            private float u13;
            public float U13 { get => u13; set => u13 = value; }

            private float u14;
            public float U14 { get => u14; set => u14 = value; }

            private int u15;
            public int U15 { get => u15; set => u15 = value; }

            private int u16;
            public int U16 { get => u16; set => u16 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
                if (v >= 3)
                {
                    rw.Single(ref u06);
                    rw.Single(ref u07);
                    rw.Single(ref u08);
                    rw.Single(ref u09);
                }
                rw.Single(ref u10);
                if (v >= 1)
                {
                    rw.Single(ref u11);
                    rw.Single(ref u12);
                    rw.Single(ref u13);
                    rw.Single(ref u14);
                    if (v >= 2)
                    {
                        rw.Int32(ref u15);
                        rw.Int32(ref u16);
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0914C000 => new Chunk0914C000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0912B000)]
    public partial class CPlugAnimGraph : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0912B000;
    }

    [Class(0x09078000)]
    public partial class CPlugBitmapDecals : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09078000;

        private External<CPlugDecalModel>[]? decalModels;
        [AppliedWithChunk<Chunk09078000>]
        public External<CPlugDecalModel>[]? DecalModels { get => decalModels; set => decalModels = value; }

        private DecalSet[]? decalSets;
        [AppliedWithChunk<Chunk09078000>]
        public DecalSet[]? DecalSets { get => decalSets; set => decalSets = value; }

        private string? matterId;
        [AppliedWithChunk<Chunk09078000>]
        public string? MatterId { get => matterId; set => matterId = value; }

        [Chunk(0x09078000)]
        public partial class Chunk09078000 : Chunk<CPlugBitmapDecals>, IVersionable
        {
            public override uint Id => 0x09078000;

            public int Version { get; set; }


            public override void Read(CPlugBitmapDecals n, GbxReader r)
            {
                Version = r.ReadInt32();
                n.DecalModels = r.ReadArrayExternalNodeRef_deprec<CPlugDecalModel>();
                n.DecalSets = r.ReadArrayReadable<DecalSet>(version: Version);
                if (Version >= 4)
                {
                    n.MatterId = r.ReadId();
                }
            }

            public override void Write(CPlugBitmapDecals n, GbxWriter w)
            {
                w.Write(Version);
                w.WriteArrayExternalNodeRef_deprec<CPlugDecalModel>(n.DecalModels);
                w.WriteArrayWritable<DecalSet>(n.DecalSets, version: Version);
                if (Version >= 4)
                {
                    w.WriteIdAsString(n.MatterId);
                }
            }
        }

        [Chunk(0x09078001)]
        public partial class Chunk09078001 : Chunk<CPlugBitmapDecals>
        {
            public override uint Id => 0x09078001;

            public int U01;
            public int U02;
            public int U03;

            public override void ReadWrite(CPlugBitmapDecals n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
            }
        }

        public sealed partial class Decal : IReadable, IWritable
        {
            public int U01 { get; set; }
            public string? U02 { get; set; }
            public float U03 { get; set; }
            public float U04 { get; set; }
            public float U05 { get; set; }
            public float U06 { get; set; }
            public float U07 { get; set; }
            public float U08 { get; set; }
            public float U09 { get; set; }
            public float U10 { get; set; }
            public float U11 { get; set; }
            public float U12 { get; set; }
            public float U13 { get; set; }
            public float U14 { get; set; }
            public float U15 { get; set; }
            public float U16 { get; set; }
            public float U17 { get; set; }
            public bool U18 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                U01 = r.ReadInt32();
                U02 = r.ReadId();
                U03 = r.ReadSingle();
                U04 = r.ReadSingle();
                U05 = r.ReadSingle();
                U06 = r.ReadSingle();
                U07 = r.ReadSingle();
                U08 = r.ReadSingle();
                U09 = r.ReadSingle();
                U10 = r.ReadSingle();
                U11 = r.ReadSingle();
                U12 = r.ReadSingle();
                U13 = r.ReadSingle();
                U14 = r.ReadSingle();
                U15 = r.ReadSingle();
                U16 = r.ReadSingle();
                U17 = r.ReadSingle();
                if (v >= 2)
                {
                    U18 = r.ReadBoolean();
                }
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(U01);
                w.WriteIdAsString(U02);
                w.Write(U03);
                w.Write(U04);
                w.Write(U05);
                w.Write(U06);
                w.Write(U07);
                w.Write(U08);
                w.Write(U09);
                w.Write(U10);
                w.Write(U11);
                w.Write(U12);
                w.Write(U13);
                w.Write(U14);
                w.Write(U15);
                w.Write(U16);
                w.Write(U17);
                if (v >= 2)
                {
                    w.Write(U18);
                }
            }
        }

        public sealed partial class DecalSet : IReadable, IWritable
        {
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09078000 => new Chunk09078000(),
            0x09078001 => new Chunk09078001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x090E6000)]
    public partial class CPlugVehicleVisEmitterModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x090E6000;

        [Chunk(0x090E6002)]
        public partial class Chunk090E6002 : Chunk<CPlugVehicleVisEmitterModel>
        {
            public override uint Id => 0x090E6002;

            public bool U01;

            public override void ReadWrite(CPlugVehicleVisEmitterModel n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x090E6003)]
        public partial class Chunk090E6003 : Chunk<CPlugVehicleVisEmitterModel>
        {
            public override uint Id => 0x090E6003;

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;

            public override void ReadWrite(CPlugVehicleVisEmitterModel n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
            }
        }

        [Chunk(0x090E6004)]
        public partial class Chunk090E6004 : Chunk<CPlugVehicleVisEmitterModel>
        {
            public override uint Id => 0x090E6004;

            public int U01;
            public CPlugParticleEmitterModel? U02;
            public Components.GbxRefTableFile? U02File;
            public CPlugParticleEmitterModel? U03;
            public Components.GbxRefTableFile? U03File;
            public CPlugParticleEmitterModel? U04;
            public Components.GbxRefTableFile? U04File;
            public int U05;
            public int U06;
            public int U07;
            public bool U08;
            public bool U09;
            public bool U10;
            public Iso4 U11;
            public float U12;
            public float U13;
            public float U14;
            public float U15;
            public float U16;
            public float U17;
            public float U18;
            public float U19;
            public float U20;
            public float U21;
            public float U22;
            public float U23;
            public float U24;
            public float U25;

            public override void ReadWrite(CPlugVehicleVisEmitterModel n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.NodeRef<CPlugParticleEmitterModel>(ref U02, ref U02File);
                rw.NodeRef<CPlugParticleEmitterModel>(ref U03, ref U03File);
                rw.NodeRef<CPlugParticleEmitterModel>(ref U04, ref U04File);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
                rw.Int32(ref U07);
                rw.Boolean(ref U08);
                rw.Boolean(ref U09);
                rw.Boolean(ref U10);
                rw.Iso4(ref U11);
                rw.Single(ref U12);
                rw.Single(ref U13);
                rw.Single(ref U14);
                rw.Single(ref U15);
                rw.Single(ref U16);
                rw.Single(ref U17);
                rw.Single(ref U18);
                rw.Single(ref U19);
                rw.Single(ref U20);
                rw.Single(ref U21);
                rw.Single(ref U22);
                rw.Single(ref U23);
                rw.Single(ref U24);
                rw.Single(ref U25);
            }
        }

        [Chunk(0x090E6005)]
        public partial class Chunk090E6005 : Chunk<CPlugVehicleVisEmitterModel>
        {
            public override uint Id => 0x090E6005;

            public bool U01;

            public override void ReadWrite(CPlugVehicleVisEmitterModel n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x090E6006)]
        public partial class Chunk090E6006 : Chunk<CPlugVehicleVisEmitterModel>
        {
            public override uint Id => 0x090E6006;

            public CPlugParticleEmitterModel? U01;
            public Components.GbxRefTableFile? U01File;

            public override void ReadWrite(CPlugVehicleVisEmitterModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugParticleEmitterModel>(ref U01, ref U01File);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x090E6002 => new Chunk090E6002(),
            0x090E6003 => new Chunk090E6003(),
            0x090E6004 => new Chunk090E6004(),
            0x090E6005 => new Chunk090E6005(),
            0x090E6006 => new Chunk090E6006(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09138000)]
    public partial class CPlugAnimGraphStack : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09138000;
    }

    [Class(0x09047000)]
    public partial class CPlugBitmapAddress : CPlugBitmapSampler, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09047000;

        private BoxAligned? uVTransfoIso3;
        [AppliedWithChunk<Chunk09047007>]
        public BoxAligned? UVTransfoIso3 { get => uVTransfoIso3; set => uVTransfoIso3 = value; }

        private Mat4? uVTransfoMat4;
        [AppliedWithChunk<Chunk09047007>]
        public Mat4? UVTransfoMat4 { get => uVTransfoMat4; set => uVTransfoMat4 = value; }

        private float bumpEnvScale;
        [AppliedWithChunk<Chunk09047009>]
        public float BumpEnvScale { get => bumpEnvScale; set => bumpEnvScale = value; }

        [Chunk(0x09047002)]
        public partial class Chunk09047002 : Chunk<CPlugBitmapAddress>
        {
            public override uint Id => 0x09047002;

            public int U01;

            public override void ReadWrite(CPlugBitmapAddress n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01); // SBitmapElemToPack array?
            }
        }

        [Chunk(0x09047004)]
        public partial class Chunk09047004 : Chunk<CPlugBitmapAddress>
        {
            public override uint Id => 0x09047004;

            public int U01;
            public byte U02;
            public int U03;
            public bool U04;
            public bool U05;
            public bool U06;

            public override void ReadWrite(CPlugBitmapAddress n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Byte(ref U02);
                rw.Int32(ref U03);
                rw.Boolean(ref U04);
                rw.Boolean(ref U05);
                rw.Boolean(ref U06);
            }
        }

        [Chunk(0x09047005)]
        public partial class Chunk09047005 : Chunk09047004
        {
            public override uint Id => 0x09047005;

        }

        [Chunk(0x09047007)]
        public partial class Chunk09047007 : Chunk<CPlugBitmapAddress>
        {
            public override uint Id => 0x09047007;

            public uint U01;
            public int U02;
            public byte U03;

            public override void ReadWrite(CPlugBitmapAddress n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
                rw.Int32(ref U02);
                rw.Byte(ref U03);
                if (U03==1)
                {
                    rw.BoxAligned(ref n.uVTransfoIso3);
                }
                if (U03==2)
                {
                    rw.Mat4(ref n.uVTransfoMat4);
                }
            }
        }

        [Chunk(0x09047008)]
        public partial class Chunk09047008 : Chunk<CPlugBitmapAddress>
        {
            public override uint Id => 0x09047008;

            public int U01;
            public float U02;

            public override void ReadWrite(CPlugBitmapAddress n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x09047009)]
        public partial class Chunk09047009 : Chunk<CPlugBitmapAddress>
        {
            public override uint Id => 0x09047009;


            public override void ReadWrite(CPlugBitmapAddress n, GbxReaderWriter rw)
            {
                rw.Single(ref n.bumpEnvScale);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09047002 => new Chunk09047002(),
            0x09047004 => new Chunk09047004(),
            0x09047005 => new Chunk09047005(),
            0x09047007 => new Chunk09047007(),
            0x09047008 => new Chunk09047008(),
            0x09047009 => new Chunk09047009(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0901E000)]
    public partial class CPlugVisualIndexedTriangles : CPlugVisualIndexed, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0901E000;
    }

    [Class(0x0910B000)]
    public partial class CPlugCamShakeModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0910B000;

        [Chunk(0x0910B000)]
        public partial class Chunk0910B000 : Chunk<CPlugCamShakeModel>, IVersionable
        {
            public override uint Id => 0x0910B000;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float? U07;
            public int? U08;
            public int? U09;
            public float? U10;
            public float? U11;
            public float? U12;
            public float? U13;
            public float? U14;

            public override void ReadWrite(CPlugCamShakeModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                if (Version >= 2)
                {
                    rw.Single(ref U07);
                    if (Version >= 3)
                    {
                        rw.Int32(ref U08);
                        rw.Int32(ref U09);
                        rw.Single(ref U10);
                        rw.Single(ref U11);
                        rw.Single(ref U12);
                        rw.Single(ref U13);
                        rw.Single(ref U14);
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0910B000 => new Chunk0910B000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09003000)]
    public partial class CPlugCrystal : CPlugTreeGenerator, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09003000;

        private List<Material> materials = new List<Material>();
        [AppliedWithChunk<Chunk09003003>]
        public List<Material> Materials { get => materials; set => materials = value; }

        private float[]? smoothingGroups;
        [AppliedWithChunk<Chunk09003007>]
        public float[]? SmoothingGroups { get => smoothingGroups; set => smoothingGroups = value; }

        [Chunk(0x09003000, "one layer only")]
        public partial class Chunk09003000 : Chunk<CPlugCrystal>
        {
            public override uint Id => 0x09003000;

        }

        [Chunk(0x09003003, "materials")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020, 2, 2)]
        public partial class Chunk09003003 : Chunk<CPlugCrystal>, IVersionable
        {
            public override uint Id => 0x09003003;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CPlugCrystal n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<Material>(ref n.materials!);
            }
        }

        [Chunk(0x09003004)]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020, 1, 1)]
        public partial class Chunk09003004 : SkippableChunk<CPlugCrystal>, IVersionable
        {
            public override uint Id => 0x09003004;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public byte[]? U01;
            public int? U02;

            public override void ReadWrite(CPlugCrystal n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Data(ref U01);
                if (Version >= 1)
                {
                    rw.Int32(ref U02); // DoData
                }
            }
        }

        [Chunk(0x09003005, "layers")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk09003005 : Chunk<CPlugCrystal>
        {
            public override uint Id => 0x09003005;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x09003006, "lightmap UVs")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020, 0, 1)]
        public partial class Chunk09003006 : Chunk<CPlugCrystal>
        {
            public override uint Id => 0x09003006;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x09003007, "smoothing groups")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk09003007 : Chunk<CPlugCrystal>, IVersionable
        {
            public override uint Id => 0x09003007;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public int[]? U01;

            public override void ReadWrite(CPlugCrystal n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Array<float>(ref n.smoothingGroups!); // SCrystalSmoothingGroup array
                rw.Array<int>(ref U01!);
            }
        }

        public sealed partial class SpawnPositionLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int SpawnPositionVersion { get; set; }
            public Vec3 SpawnPosition { get; set; }
            public float HorizontalAngle { get; set; }
            public float VerticalAngle { get; set; }
            public float RollAngle { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                SpawnPositionVersion = r.ReadInt32();
                SpawnPosition = r.ReadVec3();
                HorizontalAngle = r.ReadSingle();
                VerticalAngle = r.ReadSingle();
                if (SpawnPositionVersion>=1)
                {
                    RollAngle = r.ReadSingle();
                }
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(SpawnPositionVersion);
                w.Write(SpawnPosition);
                w.Write(HorizontalAngle);
                w.Write(VerticalAngle);
                if (SpawnPositionVersion>=1)
                {
                    w.Write(RollAngle);
                }
            }
        }

        public sealed partial class SubdivideSmoothLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int SubdivideSmoothVersion { get; set; }
            public int Subdivisions { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                SubdivideSmoothVersion = r.ReadInt32();
                Subdivisions = r.ReadInt32();
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(SubdivideSmoothVersion);
                w.Write(Subdivisions);
            }
        }

        public sealed partial class MirrorLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int MirrorVersion { get; set; }
            public EAxis Axis { get; set; }
            public float Distance { get; set; }
            public bool Independently { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                MirrorVersion = r.ReadInt32();
                Axis = (EAxis)r.ReadInt32();
                Distance = r.ReadSingle();
                Independently = r.ReadBoolean();
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(MirrorVersion);
                w.Write((int)Axis);
                w.Write(Distance);
                w.Write(Independently);
            }
        }

        public sealed partial class RotationLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int RotationVersion { get; set; }
            public float Rotation { get; set; }
            public EAxis Axis { get; set; }
            public bool Independently { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                RotationVersion = r.ReadInt32();
                Rotation = r.ReadSingle(); // in radians
                Axis = (EAxis)r.ReadInt32();
                Independently = r.ReadBoolean();
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(RotationVersion);
                w.Write(Rotation); // in radians
                w.Write((int)Axis);
                w.Write(Independently);
            }
        }

        public sealed partial class Part : IReadable, IWritable
        {
            public int U01 { get; set; }
            public int U03 { get; set; }
            public string? Name { get; set; }
            public int U04 { get; set; }
            public int[]? U05 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                if (v >= 31)
                {
                    U01 = r.ReadInt32();
                }
                if (v >= 36)
                {
                    U02 = r.ReadByte();
                }
                if (v <= 35)
                {
                    U02 = r.ReadInt32();
                }
                U03 = r.ReadInt32();
                Name = r.ReadString();
                U04 = r.ReadInt32();
                U05 = r.ReadArray<int>();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                if (v >= 31)
                {
                    w.Write(U01);
                }
                if (v >= 36)
                {
                    w.Write((byte)U02);
                }
                if (v <= 35)
                {
                    w.Write(U02);
                }
                w.Write(U03);
                w.Write(Name);
                w.Write(U04);
                w.WriteArray<int>(U05);
            }
        }

        public sealed partial class ChaosLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int ChaosVersion { get; set; }
            public float MinDistance { get; set; }
            public int U01 { get; set; }
            public float MaxDistance { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                ChaosVersion = r.ReadInt32();
                MinDistance = r.ReadSingle();
                U01 = r.ReadInt32();
                if (ChaosVersion>=1)
                {
                    MaxDistance = r.ReadSingle();
                }
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(ChaosVersion);
                w.Write(MinDistance);
                w.Write(U01);
                if (ChaosVersion>=1)
                {
                    w.Write(MaxDistance);
                }
            }
        }

        public sealed partial class Crystal : IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
        }

        public sealed partial class LightPos : IReadable, IWritable
        {
            public int U01 { get; set; }
            public Iso4 U02 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                U01 = r.ReadInt32();
                U02 = r.ReadIso4();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(U01);
                w.Write(U02);
            }
        }

        public sealed partial class VoxelSpace : IReadable, IWritable
        {

            public void Read(GbxReader r, int v = 0)
            {
                throw new ("");
            }

            public void Write(GbxWriter w, int v = 0)
            {
                throw new ("");
            }
        }

        public sealed partial class DeformationLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int DeformationVersion { get; set; }
            public BoxAligned U01 { get; set; }
            public Iso4 U02 { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                DeformationVersion = r.ReadInt32();
                U01 = r.ReadBoxAligned();
                U02 = r.ReadIso4();
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(DeformationVersion);
                w.Write(U01);
                w.Write(U02);
            }
        }

        public sealed partial class TriggerLayer : Layer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int TriggerVersion { get; set; }
            public Crystal? Crystal { get; set; }
            public int[]? U01 { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                TriggerVersion = r.ReadInt32();
                Crystal = r.ReadReadable<Crystal, CPlugCrystal>(n);
                if (TriggerVersion>=1)
                {
                    U01 = r.ReadArray<int>();
                }
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(TriggerVersion);
                w.WriteWritable<Crystal, CPlugCrystal>(Crystal, n);
                if (TriggerVersion>=1)
                {
                    w.WriteArray<int>(U01);
                }
            }
        }

        public sealed partial class LightLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int LightVersion { get; set; }
            public CPlugLightUserModel[]? Lights { get; set; }
            public LightPos[]? LightPositions { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                LightVersion = r.ReadInt32();
                Lights = r.ReadArrayNodeRef<CPlugLightUserModel>();
                LightPositions = r.ReadArrayReadable<LightPos>();
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(LightVersion);
                w.WriteArrayNodeRef<CPlugLightUserModel>(Lights);
                w.WriteArrayWritable<LightPos>(LightPositions);
            }
        }

        public sealed partial class ScaleLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int ScaleVersion { get; set; }
            public Vec3 Scale { get; set; }
            public bool Independently { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                ScaleVersion = r.ReadInt32();
                Scale = r.ReadVec3();
                Independently = r.ReadBoolean();
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(ScaleVersion);
                w.Write(Scale);
                w.Write(Independently);
            }
        }

        public partial class ModifierLayer : Layer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int ModifierVersion { get; set; }
            public PartInLayer[]? Mask { get; set; }
        }

        public sealed partial class PartInLayer : IReadable, IWritable
        {
            public int GroupIndex { get; set; }
            public string? LayerId { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                GroupIndex = r.ReadInt32();
                LayerId = r.ReadId();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(GroupIndex);
                w.WriteIdAsString(LayerId);
            }
        }

        public partial class Layer : IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int Ver { get; set; }
            public bool CrystalEnabled { get; set; }
            public string? LayerId { get; set; }
            public string? LayerName { get; set; }
            public bool IsEnabled { get; set; } = true;

            public virtual void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                Ver = r.ReadInt32();
                CrystalEnabled = r.ReadBoolean();
                LayerId = r.ReadId();
                LayerName = r.ReadString();
                if (Ver>=1)
                {
                    IsEnabled = r.ReadBoolean();
                }
            }

            public virtual void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                w.Write(Ver);
                w.Write(CrystalEnabled);
                w.WriteIdAsString(LayerId);
                w.Write(LayerName);
                if (Ver>=1)
                {
                    w.Write(IsEnabled);
                }
            }
        }

        public sealed partial class TranslationLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int TranslationVersion { get; set; }
            public Vec3 Translation { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                TranslationVersion = r.ReadInt32();
                Translation = r.ReadVec3();
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(TranslationVersion);
                w.Write(Translation);
            }
        }

        public sealed partial class SmoothLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int SmoothVersion { get; set; }
            public float U01 { get; set; }
            public bool U02 { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                SmoothVersion = r.ReadInt32();
                U01 = r.ReadSingle(); // SmoothFactor?
                U02 = r.ReadBoolean(); // Independently
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(SmoothVersion);
                w.Write(U01); // SmoothFactor?
                w.Write(U02); // Independently
            }
        }

        public sealed partial class CubesLayer : Layer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int CubesVersion { get; set; }
            public VoxelSpace? Cubes { get; set; }
            public bool IsVisible { get; set; } = true;
            public bool Collidable { get; set; } = true;

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                CubesVersion = r.ReadInt32();
                Cubes = r.ReadReadable<VoxelSpace>();
                if (CubesVersion>=2)
                {
                    IsVisible = r.ReadBoolean();
                    Collidable = r.ReadBoolean();
                }
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(CubesVersion);
                w.WriteWritable<VoxelSpace>(Cubes);
                if (CubesVersion>=2)
                {
                    w.Write(IsVisible);
                    w.Write(Collidable);
                }
            }
        }

        public sealed partial class ExtrudeLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int ExtrudeVersion { get; set; }
            public Vec3 Size { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                ExtrudeVersion = r.ReadInt32();
                Size = r.ReadVec3();
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(ExtrudeVersion);
                w.Write(Size);
            }
        }

        public sealed partial class SubdivideLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int SubdivideVersion { get; set; }
            public int Subdivisions { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                SubdivideVersion = r.ReadInt32();
                Subdivisions = r.ReadInt32();
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(SubdivideVersion);
                w.Write(Subdivisions);
            }
        }

        public sealed partial class BorderTransitionLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int BorderTransitionVersion { get; set; }
            public float U01 { get; set; }
            public float U02 { get; set; }
            public CPlugVisual[]? U03 { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                BorderTransitionVersion = r.ReadInt32();
                U01 = r.ReadSingle();
                U02 = r.ReadSingle();
                U03 = r.ReadArrayNodeRef<CPlugVisual>(); // interesting, but not sure what it is
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(BorderTransitionVersion);
                w.Write(U01);
                w.Write(U02);
                w.WriteArrayNodeRef<CPlugVisual>(U03); // interesting, but not sure what it is
            }
        }

        public sealed partial class MoveToGroundLayer : ModifierLayer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int MoveToGroundVersion { get; set; }
            public bool U01 { get; set; }

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                MoveToGroundVersion = r.ReadInt32();
                U01 = r.ReadBoolean();
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(MoveToGroundVersion);
                w.Write(U01);
            }
        }

        public sealed partial class GeometryLayer : Layer, IReadable<CPlugCrystal>, IWritable<CPlugCrystal>
        {
            public int GeometryVersion { get; set; }
            public Crystal? Crystal { get; set; }
            public int[]? U02 { get; set; }
            public bool IsVisible { get; set; } = true;
            public bool Collidable { get; set; } = true;

            public override void Read(GbxReader r, CPlugCrystal n, int v = 0)
            {
                base.Read(r, n, v);
                GeometryVersion = r.ReadInt32();
                Crystal = r.ReadReadable<Crystal, CPlugCrystal>(n);
                U02 = r.ReadArray<int>(); // ID for each group?
                if (GeometryVersion>=1)
                {
                    IsVisible = r.ReadBoolean();
                    Collidable = r.ReadBoolean();
                }
            }

            public override void Write(GbxWriter w, CPlugCrystal n, int v = 0)
            {
                base.Write(w, n, v);
                w.Write(GeometryVersion);
                w.WriteWritable<Crystal, CPlugCrystal>(Crystal, n);
                w.WriteArray<int>(U02); // ID for each group?
                if (GeometryVersion>=1)
                {
                    w.Write(IsVisible);
                    w.Write(Collidable);
                }
            }
        }

        public sealed partial class Material : IReadableWritable
        {

            private string? materialName;
            public string? MaterialName { get => materialName; set => materialName = value; }

            private CPlugMaterialUserInst? materialUserInst;
            public CPlugMaterialUserInst? MaterialUserInst { get => materialUserInst; set => materialUserInst = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref materialName);
                if (MaterialName==null||MaterialName=="")
                {
                    rw.NodeRef<CPlugMaterialUserInst>(ref materialUserInst);
                }
            }
        }

        public sealed partial class AnchorInfo : IReadable, IWritable
        {
            public bool U01 { get; set; }
            public bool U02 { get; set; }
            public Iso4 U03 { get; set; }
            public string? U04 { get; set; }
            public int U05 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                U01 = r.ReadBoolean();
                U02 = r.ReadBoolean();
                U03 = r.ReadIso4();
                U04 = r.ReadString();
                U05 = r.ReadInt32();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(U01);
                w.Write(U02);
                w.Write(U03);
                w.Write(U04);
                w.Write(U05);
            }
        }

        public sealed partial class VisualLevel : IReadable, IWritable
        {
            public int U01 { get; set; }
            public float U02 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                U01 = r.ReadInt32();
                U02 = r.ReadSingle();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(U01);
                w.Write(U02);
            }
        }

        public enum ELayerType
        {
            Geometry,
            SubdivideSmooth,
            Translation,
            Rotation,
            Scale,
            Mirror,
            MoveToGround,
            Extrude,
            Subdivide,
            Chaos,
            Smooth,
            BorderTransition,
            Deformation,
            Cubes,
            Trigger,
            SpawnPosition,
            Light = 18,
        }

        public enum EAxis
        {
            X,
            Y,
            Z,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09003000 => new Chunk09003000(),
            0x09003003 => new Chunk09003003(),
            0x09003004 => new Chunk09003004(),
            0x09003005 => new Chunk09003005(),
            0x09003006 => new Chunk09003006(),
            0x09003007 => new Chunk09003007(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0911A000)]
    public partial class CPlugMoodBlender : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0911A000;
    }

    [Class(0x0911E000)]
    public partial class CPlugVehiclePhyModelCustom : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0911E000;

        private float accelCoef;
        [AppliedWithChunk<Chunk0911E000>]
        public float AccelCoef { get => accelCoef; set => accelCoef = value; }

        private float controlCoef;
        [AppliedWithChunk<Chunk0911E000>]
        public float ControlCoef { get => controlCoef; set => controlCoef = value; }

        private float gravityCoef;
        [AppliedWithChunk<Chunk0911E000>]
        public float GravityCoef { get => gravityCoef; set => gravityCoef = value; }

        [Chunk(0x0911E000)]
        public partial class Chunk0911E000 : Chunk<CPlugVehiclePhyModelCustom>, IVersionable
        {
            public override uint Id => 0x0911E000;

            public int Version { get; set; }


            public override void ReadWrite(CPlugVehiclePhyModelCustom n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref n.accelCoef);
                rw.Single(ref n.controlCoef);
                rw.Single(ref n.gravityCoef);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0911E000 => new Chunk0911E000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09001000)]
    public abstract partial class CPlugAudio : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09001000;

        [Chunk(0x09001001)]
        public partial class Chunk09001001 : Chunk<CPlugAudio>
        {
            public override uint Id => 0x09001001;

            public string? U01;

            public override void ReadWrite(CPlugAudio n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09001001 => new Chunk09001001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0902B000)]
    public partial class CPlug : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0902B000;
    }

    [Class(0x0910E000)]
    public partial class CPlugVehicleCarPhyShape : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0910E000;

        private CPlugSurface? moveShape;
        [AppliedWithChunk<Chunk0910E000>]
        public CPlugSurface? MoveShape { get => moveShapeFile?.GetNode(ref moveShape) ?? moveShape; set => moveShape = value; }
        private Components.GbxRefTableFile? moveShapeFile;
        public Components.GbxRefTableFile? MoveShapeFile { get => moveShapeFile; set => moveShapeFile = value; }
        public CPlugSurface? GetMoveShape(GbxReadSettings settings = default, bool exceptions = false) => moveShapeFile?.GetNode(ref moveShape, settings, exceptions) ?? moveShape;

        private BoxAligned carVsCarShapeBox;
        [AppliedWithChunk<Chunk0910E000>]
        public BoxAligned CarVsCarShapeBox { get => carVsCarShapeBox; set => carVsCarShapeBox = value; }

        [Chunk(0x0910E000)]
        public partial class Chunk0910E000 : Chunk<CPlugVehicleCarPhyShape>, IVersionable
        {
            public override uint Id => 0x0910E000;

            public int Version { get; set; }

            public float U01;
            public CPlugSolid? U02;
            public CPlugVehicleWheelPhyModel[]? U04;
            public BoxAligned U05;
            public bool U06;
            public float U07;
            public float U08;
            public float U09;
            public float U10;
            public float U11;
            public float U12;
            public float U13;
            public float U14;
            public float U15;
            public Vec4[]? U16;
            public bool U18;
            public bool U19;
            public float U20;
            public float U21;
            public bool U22;
            public float U23;
            public bool U24;
            public float U25;
            public bool U26;
            public float U27;
            public float U28;
            public float U29;
            public float U30;
            public float U31;
            public float U32;
            public string? U33;
            public CPlugSurface? U34;
            public Vec3[]? U35;
            public CPlugSurface? U36;
            public CPlugSurface? U37;
            public CPlugSurface? U38;

            public override void ReadWrite(CPlugVehicleCarPhyShape n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.NodeRef<CPlugSolid>(ref U02);
                if (Version >= 1)
                {
                    if (U02==null)
                    {
                        rw.NodeRef<CPlugSurface>(ref n.moveShape, ref n.moveShapeFile);
                    }
                }
                rw.ArrayReadableWritable<CPlugVehicleWheelPhyModel>(ref U04!);
                rw.BoxAligned(ref U05);
                rw.Boolean(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Single(ref U10);
                rw.Single(ref U11);
                rw.Single(ref U12);
                rw.Single(ref U13);
                rw.Single(ref U14);
                rw.Single(ref U15);
                rw.Array<Vec4>(ref U16!);
                rw.BoxAligned(ref n.carVsCarShapeBox);
                rw.Boolean(ref U18);
                rw.Boolean(ref U19);
                rw.Single(ref U20);
                rw.Single(ref U21);
                rw.Boolean(ref U22);
                rw.Single(ref U23);
                rw.Boolean(ref U24);
                rw.Single(ref U25);
                rw.Boolean(ref U26);
                rw.Single(ref U27);
                rw.Single(ref U28);
                rw.Single(ref U29);
                if (Version >= 2)
                {
                    rw.Single(ref U30);
                    rw.Single(ref U31);
                    rw.Single(ref U32);
                    if (Version >= 3)
                    {
                        rw.String(ref U33);
                        if (U33==null||U33=="")
                        {
                            rw.NodeRef<CPlugSurface>(ref U34);
                        }
                        if (Version >= 4)
                        {
                            rw.Array<Vec3>(ref U35!);
                            if (Version >= 5)
                            {
                                rw.NodeRef<CPlugSurface>(ref U36);
                                if (Version >= 6)
                                {
                                    rw.NodeRef<CPlugSurface>(ref U37);
                                    rw.NodeRef<CPlugSurface>(ref U38);
                                }
                            }
                        }
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0910E000 => new Chunk0910E000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x09144000)]
    public partial class CPlugDynaObjectModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09144000;
    }

    [Class(0x09020000)]
    public partial class CPlugFile : CPlug, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09020000;
    }

    [Class(0x09185000)]
    public partial class CPlugCurveSimpleNod : CFuncKeysReal, IClass
    {
        [Hexadecimal] public static new uint Id => 0x09185000;

        [Chunk(0x09185000)]
        public partial class Chunk09185000 : Chunk<CPlugCurveSimpleNod>
        {
            public override uint Id => 0x09185000;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x09185000 => new Chunk09185000(),
            _ => base.NewChunk(chunkId),
        };
    }

}
