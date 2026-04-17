namespace GBX.NET.Engines.Graphic
{
    [Class(0x0400B000)]
    public partial class GxLightSpot : GxLightBall, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0400B000;

        private float angleInner;
        [AppliedWithChunk<Chunk0400B001>]
        [AppliedWithChunk<Chunk0400B002>]
        [AppliedWithChunk<Chunk0400B003>]
        public float AngleInner { get => angleInner; set => angleInner = value; }

        private float angleOuter;
        [AppliedWithChunk<Chunk0400B001>]
        [AppliedWithChunk<Chunk0400B002>]
        [AppliedWithChunk<Chunk0400B003>]
        public float AngleOuter { get => angleOuter; set => angleOuter = value; }

        private float angleFlare;
        [AppliedWithChunk<Chunk0400B001>]
        [AppliedWithChunk<Chunk0400B002>]
        [AppliedWithChunk<Chunk0400B003>]
        public float AngleFlare { get => angleFlare; set => angleFlare = value; }

        private float falloffExponent;
        [AppliedWithChunk<Chunk0400B001>]
        [AppliedWithChunk<Chunk0400B002>]
        [AppliedWithChunk<Chunk0400B003>]
        public float FalloffExponent { get => falloffExponent; set => falloffExponent = value; }

        private uint flags;
        [AppliedWithChunk<Chunk0400B002>]
        [AppliedWithChunk<Chunk0400B003>]
        public uint Flags { get => flags; set => flags = value; }

        private float angleInnerShadow;
        [AppliedWithChunk<Chunk0400B002>]
        [AppliedWithChunk<Chunk0400B003>]
        public float AngleInnerShadow { get => angleInnerShadow; set => angleInnerShadow = value; }

        private float angleOuterShadow;
        [AppliedWithChunk<Chunk0400B002>]
        [AppliedWithChunk<Chunk0400B003>]
        public float AngleOuterShadow { get => angleOuterShadow; set => angleOuterShadow = value; }

        [Chunk(0x0400B001)]
        public partial class Chunk0400B001 : Chunk<GxLightSpot>
        {
            public override uint Id => 0x0400B001;


            public override void ReadWrite(GxLightSpot n, GbxReaderWriter rw)
            {
                rw.Single(ref n.angleInner);
                rw.Single(ref n.angleOuter);
                rw.Single(ref n.angleFlare);
                rw.Single(ref n.falloffExponent);
            }
        }

        [Chunk(0x0400B002)]
        public partial class Chunk0400B002 : Chunk<GxLightSpot>
        {
            public override uint Id => 0x0400B002;


            public override void ReadWrite(GxLightSpot n, GbxReaderWriter rw)
            {
                rw.UInt32(ref n.flags);
                rw.Single(ref n.angleInner);
                rw.Single(ref n.angleOuter);
                rw.Single(ref n.angleFlare);
                rw.Single(ref n.angleInnerShadow);
                rw.Single(ref n.angleOuterShadow);
                rw.Single(ref n.falloffExponent);
            }
        }

        [Chunk(0x0400B003)]
        public partial class Chunk0400B003 : Chunk<GxLightSpot>, IVersionable
        {
            public override uint Id => 0x0400B003;

            public int Version { get; set; }

            public byte U01;
            public byte U02;
            public int U03;

            public override void ReadWrite(GxLightSpot n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.UInt32(ref n.flags);
                rw.Single(ref n.angleInner);
                rw.Single(ref n.angleOuter);
                rw.Single(ref n.angleFlare);
                rw.Single(ref n.angleInnerShadow);
                rw.Single(ref n.angleOuterShadow);
                rw.Single(ref n.falloffExponent);
                if (Version >= 1)
                {
                    rw.Byte(ref U01);
                    rw.Byte(ref U02);
                }
                if (Version == 0)
                {
                    rw.Int32(ref U03);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0400B001 => new Chunk0400B001(),
            0x0400B002 => new Chunk0400B002(),
            0x0400B003 => new Chunk0400B003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x04005000)]
    public partial class GxLightAmbient : GxLight, IClass
    {
        [Hexadecimal] public static new uint Id => 0x04005000;

        private float shadeMinY;
        [AppliedWithChunk<Chunk04005000>]
        public float ShadeMinY { get => shadeMinY; set => shadeMinY = value; }

        private float shadeMaxY;
        [AppliedWithChunk<Chunk04005000>]
        public float ShadeMaxY { get => shadeMaxY; set => shadeMaxY = value; }

        [Chunk(0x04005000)]
        public partial class Chunk04005000 : Chunk<GxLightAmbient>
        {
            public override uint Id => 0x04005000;


            public override void ReadWrite(GxLightAmbient n, GbxReaderWriter rw)
            {
                rw.Single(ref n.shadeMinY);
                rw.Single(ref n.shadeMaxY);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x04005000 => new Chunk04005000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x04006000)]
    public partial class GxLightNotAmbient : GxLight, IClass
    {
        [Hexadecimal] public static new uint Id => 0x04006000;
    }

    [Class(0x04001000)]
    public partial class GxLight : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x04001000;

        private Vec3 color;
        [AppliedWithChunk<Chunk04001008>]
        [AppliedWithChunk<Chunk04001009>]
        [AppliedWithChunk<Chunk0400100A>]
        public Vec3 Color { get => color; set => color = value; }

        private float intensity;
        [AppliedWithChunk<Chunk04001008>]
        [AppliedWithChunk<Chunk04001009>]
        [AppliedWithChunk<Chunk0400100A>]
        public float Intensity { get => intensity; set => intensity = value; }

        private EFlags flags;
        [AppliedWithChunk<Chunk04001008>]
        [AppliedWithChunk<Chunk04001009>]
        [AppliedWithChunk<Chunk0400100A>]
        public EFlags Flags { get => flags; set => flags = value; }

        private float shadowIntensity;
        [AppliedWithChunk<Chunk04001008>]
        [AppliedWithChunk<Chunk04001009>]
        [AppliedWithChunk<Chunk0400100A>]
        public float ShadowIntensity { get => shadowIntensity; set => shadowIntensity = value; }

        private float flareIntensity;
        [AppliedWithChunk<Chunk04001008>]
        [AppliedWithChunk<Chunk04001009>]
        [AppliedWithChunk<Chunk0400100A>]
        public float FlareIntensity { get => flareIntensity; set => flareIntensity = value; }

        private Vec3 shadowRGB;
        [AppliedWithChunk<Chunk04001008>]
        [AppliedWithChunk<Chunk04001009>]
        [AppliedWithChunk<Chunk0400100A>]
        public Vec3 ShadowRGB { get => shadowRGB; set => shadowRGB = value; }

        private float diffuseIntensity;
        [AppliedWithChunk<Chunk04001009>]
        [AppliedWithChunk<Chunk0400100A>]
        public float DiffuseIntensity { get => diffuseIntensity; set => diffuseIntensity = value; }

        private float specularIntens;
        [AppliedWithChunk<Chunk04001009>]
        public float SpecularIntens { get => specularIntens; set => specularIntens = value; }

        private float specularPower;
        [AppliedWithChunk<Chunk04001009>]
        public float SpecularPower { get => specularPower; set => specularPower = value; }

        [Chunk(0x04001008)]
        public partial class Chunk04001008 : Chunk<GxLight>
        {
            public override uint Id => 0x04001008;


            public override void ReadWrite(GxLight n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.color);
                rw.Single(ref n.intensity);
                rw.EnumInt32<EFlags>(ref n.flags);
                rw.Single(ref n.shadowIntensity);
                rw.Single(ref n.flareIntensity);
                rw.Vec3(ref n.shadowRGB);
            }
        }

        [Chunk(0x04001009)]
        public partial class Chunk04001009 : Chunk<GxLight>
        {
            public override uint Id => 0x04001009;


            public override void ReadWrite(GxLight n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.color);
                rw.EnumInt32<EFlags>(ref n.flags);
                rw.Single(ref n.intensity);
                rw.Single(ref n.diffuseIntensity);
                rw.Single(ref n.specularIntens);
                rw.Single(ref n.specularPower);
                rw.Single(ref n.shadowIntensity);
                rw.Single(ref n.flareIntensity);
                rw.Vec3(ref n.shadowRGB);
            }
        }

        [Chunk(0x0400100A)]
        public partial class Chunk0400100A : Chunk<GxLight>, IVersionable
        {
            public override uint Id => 0x0400100A;

            public int Version { get; set; }


            public override void ReadWrite(GxLight n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Vec3(ref n.color);
                rw.EnumInt32<EFlags>(ref n.flags);
                rw.Single(ref n.intensity);
                rw.Single(ref n.diffuseIntensity);
                rw.Single(ref n.shadowIntensity);
                rw.Single(ref n.flareIntensity);
                rw.Vec3(ref n.shadowRGB);
            }
        }

        public enum EFlags
        {
            None,
            DoLighting,
            LightMapOnly,
            ShadowGen = 4,
            Specular = 8,
            LensFlare = 16,
            Sprite = 32,
            EnableGroup0 = 64,
            EnableGroup1 = 128,
            EnableGroup2 = 256,
            EnableGroup3 = 512,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x04001008 => new Chunk04001008(),
            0x04001009 => new Chunk04001009(),
            0x0400100A => new Chunk0400100A(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x04003000)]
    public partial class GxLightPoint : GxLightNotAmbient, IClass
    {
        [Hexadecimal] public static new uint Id => 0x04003000;

        private float flareSize;
        [AppliedWithChunk<Chunk04003003>]
        [AppliedWithChunk<Chunk04003004>]
        public float FlareSize { get => flareSize; set => flareSize = value; }

        private float flareBiasZ;
        [AppliedWithChunk<Chunk04003004>]
        public float FlareBiasZ { get => flareBiasZ; set => flareBiasZ = value; }

        [Chunk(0x04003003)]
        public partial class Chunk04003003 : Chunk<GxLightPoint>
        {
            public override uint Id => 0x04003003;


            public override void ReadWrite(GxLightPoint n, GbxReaderWriter rw)
            {
                rw.Single(ref n.flareSize);
            }
        }

        [Chunk(0x04003004)]
        public partial class Chunk04003004 : Chunk<GxLightPoint>
        {
            public override uint Id => 0x04003004;


            public override void ReadWrite(GxLightPoint n, GbxReaderWriter rw)
            {
                rw.Single(ref n.flareSize);
                rw.Single(ref n.flareBiasZ);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x04003003 => new Chunk04003003(),
            0x04003004 => new Chunk04003004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x04002000)]
    public partial class GxLightBall : GxLightPoint, IClass
    {
        [Hexadecimal] public static new uint Id => 0x04002000;

        private float radius;
        [AppliedWithChunk<Chunk04002002>]
        [AppliedWithChunk<Chunk04002006>]
        [AppliedWithChunk<Chunk04002008>]
        public float Radius { get => radius; set => radius = value; }

        private float attenuation1;
        [AppliedWithChunk<Chunk04002002>]
        [AppliedWithChunk<Chunk04002006>]
        public float Attenuation1 { get => attenuation1; set => attenuation1 = value; }

        private float attenuation2;
        [AppliedWithChunk<Chunk04002002>]
        [AppliedWithChunk<Chunk04002006>]
        public float Attenuation2 { get => attenuation2; set => attenuation2 = value; }

        private float emittingRadius;
        [AppliedWithChunk<Chunk04002002>]
        [AppliedWithChunk<Chunk04002006>]
        [AppliedWithChunk<Chunk04002008>]
        public float EmittingRadius { get => emittingRadius; set => emittingRadius = value; }

        private Vec3 ambientRGB;
        [AppliedWithChunk<Chunk04002002>]
        [AppliedWithChunk<Chunk04002006>]
        [AppliedWithChunk<Chunk04002008>]
        public Vec3 AmbientRGB { get => ambientRGB; set => ambientRGB = value; }

        private uint flags;
        [AppliedWithChunk<Chunk04002006>]
        [AppliedWithChunk<Chunk04002008>]
        public uint Flags { get => flags; set => flags = value; }

        private float radiusSpecular;
        [AppliedWithChunk<Chunk04002006>]
        [AppliedWithChunk<Chunk04002008>]
        public float RadiusSpecular { get => radiusSpecular; set => radiusSpecular = value; }

        private float radiusShadow;
        [AppliedWithChunk<Chunk04002006>]
        [AppliedWithChunk<Chunk04002008>]
        public float RadiusShadow { get => radiusShadow; set => radiusShadow = value; }

        private float radiusFlare;
        [AppliedWithChunk<Chunk04002006>]
        [AppliedWithChunk<Chunk04002008>]
        public float RadiusFlare { get => radiusFlare; set => radiusFlare = value; }

        private float emittingCylinderLenZ;
        [AppliedWithChunk<Chunk04002008>]
        public float EmittingCylinderLenZ { get => emittingCylinderLenZ; set => emittingCylinderLenZ = value; }

        private float attHTnLR;
        [AppliedWithChunk<Chunk04002008>]
        public float AttHTnLR { get => attHTnLR; set => attHTnLR = value; }

        private float attHTnLR2;
        [AppliedWithChunk<Chunk04002008>]
        public float AttHTnLR2 { get => attHTnLR2; set => attHTnLR2 = value; }

        private float attHyper2DerivAt0;
        [AppliedWithChunk<Chunk04002008>]
        public float AttHyper2DerivAt0 { get => attHyper2DerivAt0; set => attHyper2DerivAt0 = value; }

        private float attHyper2Tension;
        [AppliedWithChunk<Chunk04002008>]
        public float AttHyper2Tension { get => attHyper2Tension; set => attHyper2Tension = value; }

        [Chunk(0x04002002)]
        [ChunkGameVersion(GameVersion.TM10)]
        public partial class Chunk04002002 : Chunk<GxLightBall>
        {
            public override uint Id => 0x04002002;

            public override GameVersion GameVersion => GameVersion.TM10;


            public override void ReadWrite(GxLightBall n, GbxReaderWriter rw)
            {
                rw.Single(ref n.radius);
                rw.Single(ref n.attenuation1);
                rw.Single(ref n.attenuation2);
                rw.Single(ref n.emittingRadius);
                rw.Vec3(ref n.ambientRGB);
            }
        }

        [Chunk(0x04002006)]
        public partial class Chunk04002006 : Chunk<GxLightBall>
        {
            public override uint Id => 0x04002006;


            public override void ReadWrite(GxLightBall n, GbxReaderWriter rw)
            {
                rw.UInt32(ref n.flags);
                rw.Single(ref n.radius);
                rw.Single(ref n.radiusSpecular);
                rw.Single(ref n.radiusShadow);
                rw.Single(ref n.radiusFlare);
                rw.Single(ref n.emittingRadius);
                rw.Single(ref n.attenuation1);
                rw.Single(ref n.attenuation2);
                rw.Vec3(ref n.ambientRGB);
            }
        }

        [Chunk(0x04002008)]
        public partial class Chunk04002008 : Chunk<GxLightBall>
        {
            public override uint Id => 0x04002008;


            public override void ReadWrite(GxLightBall n, GbxReaderWriter rw)
            {
                rw.UInt32(ref n.flags);
                rw.Single(ref n.radius);
                rw.Single(ref n.radiusSpecular);
                rw.Single(ref n.radiusShadow);
                rw.Single(ref n.radiusFlare);
                rw.Single(ref n.emittingRadius);
                rw.Single(ref n.emittingCylinderLenZ);
                rw.Single(ref n.attHTnLR);
                rw.Single(ref n.attHTnLR2);
                rw.Vec3(ref n.ambientRGB);
                rw.Single(ref n.attHyper2DerivAt0);
                rw.Single(ref n.attHyper2Tension);
            }
        }

        [Chunk(0x04002009)]
        public partial class Chunk04002009 : Chunk<GxLightBall>
        {
            public override uint Id => 0x04002009;

            public float U01;

            public override void ReadWrite(GxLightBall n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x0400200A)]
        public partial class Chunk0400200A : Chunk<GxLightBall>
        {
            public override uint Id => 0x0400200A;

            public float U01;

            public override void ReadWrite(GxLightBall n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x04002002 => new Chunk04002002(),
            0x04002006 => new Chunk04002006(),
            0x04002008 => new Chunk04002008(),
            0x04002009 => new Chunk04002009(),
            0x0400200A => new Chunk0400200A(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x04007000)]
    public partial class GxLightDirectional : GxLightNotAmbient, IClass
    {
        [Hexadecimal] public static new uint Id => 0x04007000;

        private bool useBoundaryHint;
        [AppliedWithChunk<Chunk04007001>]
        [AppliedWithChunk<Chunk04007002>]
        public bool UseBoundaryHint { get => useBoundaryHint; set => useBoundaryHint = value; }

        private Vec3 boundaryHintPos;
        [AppliedWithChunk<Chunk04007001>]
        [AppliedWithChunk<Chunk04007002>]
        public Vec3 BoundaryHintPos { get => boundaryHintPos; set => boundaryHintPos = value; }

        private float dazzleAngleMax;
        [AppliedWithChunk<Chunk04007002>]
        public float DazzleAngleMax { get => dazzleAngleMax; set => dazzleAngleMax = value; }

        private float dazzleIntensity;
        [AppliedWithChunk<Chunk04007002>]
        public float DazzleIntensity { get => dazzleIntensity; set => dazzleIntensity = value; }

        private Vec3 dblSidedRGB;
        [AppliedWithChunk<Chunk04007003>]
        public Vec3 DblSidedRGB { get => dblSidedRGB; set => dblSidedRGB = value; }

        private Vec3 reverseRGB;
        [AppliedWithChunk<Chunk04007004>]
        public Vec3 ReverseRGB { get => reverseRGB; set => reverseRGB = value; }

        private float reverseIntens;
        [AppliedWithChunk<Chunk04007004>]
        public float ReverseIntens { get => reverseIntens; set => reverseIntens = value; }

        private float emittAngularSize;
        [AppliedWithChunk<Chunk04007005>]
        public float EmittAngularSize { get => emittAngularSize; set => emittAngularSize = value; }

        private float flareAngularSize;
        [AppliedWithChunk<Chunk04007005>]
        public float FlareAngularSize { get => flareAngularSize; set => flareAngularSize = value; }

        [Chunk(0x04007001)]
        public partial class Chunk04007001 : Chunk<GxLightDirectional>
        {
            public override uint Id => 0x04007001;


            public override void ReadWrite(GxLightDirectional n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.useBoundaryHint);
                rw.Vec3(ref n.boundaryHintPos);
            }
        }

        [Chunk(0x04007002)]
        public partial class Chunk04007002 : Chunk04007001
        {
            public override uint Id => 0x04007002;


            public override void ReadWrite(GxLightDirectional n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.Single(ref n.dazzleAngleMax);
                rw.Single(ref n.dazzleIntensity);
            }
        }

        [Chunk(0x04007003)]
        public partial class Chunk04007003 : Chunk<GxLightDirectional>
        {
            public override uint Id => 0x04007003;


            public override void ReadWrite(GxLightDirectional n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.dblSidedRGB);
            }
        }

        [Chunk(0x04007004)]
        public partial class Chunk04007004 : Chunk<GxLightDirectional>
        {
            public override uint Id => 0x04007004;


            public override void ReadWrite(GxLightDirectional n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.reverseRGB);
                rw.Single(ref n.reverseIntens);
            }
        }

        [Chunk(0x04007005)]
        public partial class Chunk04007005 : Chunk<GxLightDirectional>
        {
            public override uint Id => 0x04007005;


            public override void ReadWrite(GxLightDirectional n, GbxReaderWriter rw)
            {
                rw.Single(ref n.emittAngularSize);
                rw.Single(ref n.flareAngularSize);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x04007001 => new Chunk04007001(),
            0x04007002 => new Chunk04007002(),
            0x04007003 => new Chunk04007003(),
            0x04007004 => new Chunk04007004(),
            0x04007005 => new Chunk04007005(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0400A000)]
    public partial class GxLightFrustum : GxLightBall, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0400A000;

        [Chunk(0x0400A004)]
        public partial class Chunk0400A004 : Chunk<GxLightFrustum>
        {
            public override uint Id => 0x0400A004;

            public int U01;
            public int U02;
            public int U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public int U08;

            public override void ReadWrite(GxLightFrustum n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Int32(ref U08);
            }
        }

        [Chunk(0x0400A006)]
        public partial class Chunk0400A006 : Chunk<GxLightFrustum>
        {
            public override uint Id => 0x0400A006;

            public bool U01;
            public BoxAligned U02;
            public uint U03;

            public override void ReadWrite(GxLightFrustum n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.BoxAligned(ref U02);
                rw.UInt32(ref U03);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0400A004 => new Chunk0400A004(),
            0x0400A006 => new Chunk0400A006(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x04008000)]
    public partial class GxFogBlender : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x04008000;

        private List<Key>? keys;
        [AppliedWithChunk<Chunk04008000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x04008000)]
        public partial class Chunk04008000 : Chunk<GxFogBlender>
        {
            public override uint Id => 0x04008000;

            public bool U01;
            public int U02;

            public override void ReadWrite(GxFogBlender n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Int32(ref U02);
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        public sealed partial class Key : IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private GxFog? fog;
            public GxFog? Fog { get => fog; set => fog = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.NodeRef<GxFog>(ref fog);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x04008000 => new Chunk04008000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x04004000)]
    public partial class GxFog : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x04004000;

        [Chunk(0x04004000)]
        public partial class Chunk04004000 : Chunk<GxFog>
        {
            public override uint Id => 0x04004000;

            public bool U01;
            public int U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public float U07;
            public float U08;
            public float U09;
            public float U10;
            public float U11;

            public override void ReadWrite(GxFog n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Int32(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Single(ref U10);
                rw.Single(ref U11);
            }
        }

        [Chunk(0x04004001)]
        public partial class Chunk04004001 : Chunk<GxFog>, IVersionable
        {
            public override uint Id => 0x04004001;

            public int Version { get; set; }

            public Vec3 U01;

            public override void ReadWrite(GxFog n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Vec3(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x04004000 => new Chunk04004000(),
            0x04004001 => new Chunk04004001(),
            _ => base.NewChunk(chunkId),
        };
    }

}
