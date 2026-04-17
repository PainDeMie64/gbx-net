namespace GBX.NET.Engines.GameData
{
    [Class(0x2E025000)]
    public partial class CGameBlockItem : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E025000;

        [Chunk(0x2E025000)]
        public partial class Chunk2E025000 : Chunk<CGameBlockItem>
        {
            public override uint Id => 0x2E025000;

        }

        public sealed partial class MobilProperties : IReadableWritable
        {

            private byte flags;
            public byte Flags { get => flags; set => flags = value; }

            private CPlugStaticObjectModel? staticObject;
            public CPlugStaticObjectModel? StaticObject { get => staticObject; set => staticObject = value; }

            private CPlugSurface? shape;
            public CPlugSurface? Shape { get => shape; set => shape = value; }

            private BoxAligned u01;
            public BoxAligned U01 { get => u01; set => u01 = value; }

            private Vec3 u02;
            public Vec3 U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Byte(ref flags);
                if ((Flags&1)!=0)
                {
                    rw.NodeRef<CPlugStaticObjectModel>(ref staticObject);
                }
                if ((Flags&2)!=0)
                {
                    rw.NodeRef<CPlugSurface>(ref shape);
                }
                if ((Flags&4)!=0)
                {
                    rw.BoxAligned(ref u01);
                }
                if ((Flags&8)!=0)
                {
                    rw.Vec3(ref u02);
                }
            }
        }

        public sealed partial class Mobil : IReadableWritable
        {

            private int id;
            public int Id { get => id; set => id = value; }

            private CPlugCrystal? crystal;
            public CPlugCrystal? Crystal { get => crystal; set => crystal = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref id);
                rw.NodeRef<CPlugCrystal>(ref crystal);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E025000 => new Chunk2E025000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E008000)]
    public partial class CGameActionModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E008000;

        private bool useVehicleGuns;
        [AppliedWithChunk<Chunk2E008000>]
        public bool UseVehicleGuns { get => useVehicleGuns; set => useVehicleGuns = value; }

        private CPlugBulletModel[]? bulletModels_Nadeo;
        [AppliedWithChunk<Chunk2E008000>]
        public CPlugBulletModel[]? BulletModels_Nadeo { get => bulletModels_Nadeo; set => bulletModels_Nadeo = value; }

        private string? actionName;
        [AppliedWithChunk<Chunk2E008000>]
        [AppliedWithChunk<Chunk2E008000>]
        [AppliedWithChunk<Chunk2E008000>]
        public string? ActionName { get => actionName; set => actionName = value; }

        private int inventoryItemClass;
        [AppliedWithChunk<Chunk2E008000>]
        public int InventoryItemClass { get => inventoryItemClass; set => inventoryItemClass = value; }

        private int spriteBlockVersion;
        [AppliedWithChunk<Chunk2E008000>]
        public int SpriteBlockVersion { get => spriteBlockVersion; set => spriteBlockVersion = value; }

        private SpriteBlock[]? spriteBlocks;
        [AppliedWithChunk<Chunk2E008000>]
        public SpriteBlock[]? SpriteBlocks { get => spriteBlocks; set => spriteBlocks = value; }

        private string? description;
        [AppliedWithChunk<Chunk2E008000>]
        public string? Description { get => description; set => description = value; }

        private int beamVersion = 1;
        [AppliedWithChunk<Chunk2E008000>]
        public int BeamVersion { get => beamVersion; set => beamVersion = value; }

        private CPlugCustomBeamModel[]? beams;
        [AppliedWithChunk<Chunk2E008000>]
        public CPlugCustomBeamModel[]? Beams { get => beams; set => beams = value; }

        private ScriptParams? cooldown;
        [AppliedWithChunk<Chunk2E008000>]
        [AppliedWithChunk<Chunk2E008000>]
        public ScriptParams? Cooldown { get => cooldown; set => cooldown = value; }

        private int scriptParamsVersion = 2;
        [AppliedWithChunk<Chunk2E008000>]
        public int ScriptParamsVersion { get => scriptParamsVersion; set => scriptParamsVersion = value; }

        private int actionScriptEffectVersion;
        [AppliedWithChunk<Chunk2E008000>]
        public int ActionScriptEffectVersion { get => actionScriptEffectVersion; set => actionScriptEffectVersion = value; }

        private ActionScriptEffect[]? actionScriptEffects;
        [AppliedWithChunk<Chunk2E008000>]
        public ActionScriptEffect[]? ActionScriptEffects { get => actionScriptEffects; set => actionScriptEffects = value; }

        private int customBulletVersion;
        [AppliedWithChunk<Chunk2E008000>]
        public int CustomBulletVersion { get => customBulletVersion; set => customBulletVersion = value; }

        private CPlugCustomBulletModel[]? projectiles;
        [AppliedWithChunk<Chunk2E008000>]
        public CPlugCustomBulletModel[]? Projectiles { get => projectiles; set => projectiles = value; }

        private CPlugAnimFile? anim;
        [AppliedWithChunk<Chunk2E008000>]
        public CPlugAnimFile? Anim { get => anim; set => anim = value; }

        private CPlugScriptWithSettings? script;
        [AppliedWithChunk<Chunk2E008000>]
        [AppliedWithChunk<Chunk2E008000>]
        public CPlugScriptWithSettings? Script { get => script; set => script = value; }

        private string? icon;
        [AppliedWithChunk<Chunk2E008000>]
        public string? Icon { get => icon; set => icon = value; }

        private string? crosshair;
        [AppliedWithChunk<Chunk2E008000>]
        public string? Crosshair { get => crosshair; set => crosshair = value; }

        private ParticleBlock[]? particleBlocks;
        [AppliedWithChunk<Chunk2E008000>]
        public ParticleBlock[]? ParticleBlocks { get => particleBlocks; set => particleBlocks = value; }

        private SoundBlock[]? soundBlocks;
        [AppliedWithChunk<Chunk2E008000>]
        public SoundBlock[]? SoundBlocks { get => soundBlocks; set => soundBlocks = value; }

        [Chunk(0x2E008000)]
        public partial class Chunk2E008000 : SkippableChunk<CGameActionModel>, IVersionable
        {
            public override uint Id => 0x2E008000;

            public int Version { get; set; }

            public CPlugShieldModel? U01;
            public int U02;
            public int U03;
            public bool U04;
            public int U05;
            public string? U06;
            public int U07 = 2;
            public int U08 = 1;
            public string? U09;
            public CPlugBulletModel[]? U10;
            public CPlugFileTextScript? U11;
            public CPlugFileTextScript? U12;
            public CPlugBitmap? U13;
            public bool U14;
            public bool U99;
            public int U16;
            public float U17;
            public int U18;
            public bool U19;
            public int U20;
            public int U21;
            public bool U22;

            public override void ReadWrite(CGameActionModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 31)
                {
                    rw.Boolean(ref n.useVehicleGuns);
                }
                if (Version >= 30)
                {
                    rw.ArrayNodeRef_deprec<CPlugBulletModel>(ref n.bulletModels_Nadeo!);
                }
                if (Version >= 25)
                {
                    rw.NodeRef<CPlugShieldModel>(ref U01);
                }
                if (Version == 24)
                {
                    throw new (""); // shield model but directly
                }
                if (Version >= 23)
                {
                    rw.String(ref n.actionName);
                }
                if (Version >= 22)
                {
                    rw.Int32(ref n.inventoryItemClass);
                }
                if (Version >= 21)
                {
                    if (Version <= 23)
                    {
                        rw.Int32(ref U02);
                        rw.Int32(ref U03);
                    }
                }
                if (Version >= 19)
                {
                    rw.Int32(ref n.spriteBlockVersion);
                    rw.ArrayReadableWritable<SpriteBlock>(ref n.spriteBlocks!);
                }
                if (Version >= 17)
                {
                    rw.String(ref n.description);
                }
                if (Version >= 16)
                {
                    rw.Int32(ref n.beamVersion);
                    rw.ArrayReadableWritable<CPlugCustomBeamModel>(ref n.beams!, version: n.BeamVersion);
                }
                if (Version >= 15)
                {
                    rw.Boolean(ref U04);
                }
                if (Version >= 26)
                {
                    rw.String(ref n.actionName);
                }
                if (Version <= 25)
                {
                    if (Version >= 14)
                    {
                        rw.Id(ref n.actionName);
                    }
                }
                if (Version >= 13)
                {
                    rw.Int32(ref U05);
                }
                if (Version >= 9)
                {
                    rw.Id(ref U06);
                }
                if (Version <= 9)
                {
                    rw.ReadableWritable<ScriptParams>(ref n.cooldown, version: 2);
                }
                if (Version >= 10)
                {
                    rw.Int32(ref n.scriptParamsVersion);
                    rw.Int32(ref n.actionScriptEffectVersion);
                    rw.ReadableWritable<ScriptParams>(ref n.cooldown, version: n.ScriptParamsVersion);
                    rw.ArrayReadableWritable<ActionScriptEffect>(ref n.actionScriptEffects!, version: n.ActionScriptEffectVersion);
                }
                if (Version >= 7)
                {
                    rw.Int32(ref n.customBulletVersion);
                }
                if (Version >= 6)
                {
                    rw.ArrayReadableWritable<CPlugCustomBulletModel>(ref n.projectiles!, version: n.CustomBulletVersion);
                }
                if (Version >= 5)
                {
                    rw.Int32(ref U07);
                    rw.Int32(ref U08);
                }
                rw.String(ref U09);
                if (Version <= 5)
                {
                    rw.ArrayNodeRef<CPlugBulletModel>(ref U10!);
                }
                rw.NodeRef<CPlugAnimFile>(ref n.anim);
                if (Version <= 10)
                {
                    rw.NodeRef<CPlugFileTextScript>(ref U11);
                    rw.NodeRef<CPlugScriptWithSettings>(ref n.script);
                }
                if (Version >= 11)
                {
                    rw.NodeRef<CPlugScriptWithSettings>(ref n.script);
                    rw.NodeRef<CPlugFileTextScript>(ref U12);
                }
                if (Version <= 11)
                {
                    rw.NodeRef<CPlugBitmap>(ref U13);
                }
                if (Version >= 12)
                {
                    rw.String(ref n.icon);
                    rw.String(ref n.crosshair);
                }
                if (Version >= 1)
                {
                    rw.ArrayReadableWritable<ParticleBlock>(ref n.particleBlocks!, version: Version);
                    rw.ArrayReadableWritable<SoundBlock>(ref n.soundBlocks!, version: Version);
                }
                if (Version >= 20)
                {
                    rw.Boolean(ref U14);
                }
                if (Version == 28)
                {
                    rw.Boolean(ref U99);
                    if (U99)
                    {
                        rw.Int32(ref U16);
                        rw.Single(ref U17);
                        rw.Int32(ref U18);
                    }
                }
                if (Version == 27)
                {
                    rw.Boolean(ref U19);
                    rw.Int32(ref U20);
                    rw.Int32(ref U21);
                }
                if (Version >= 29)
                {
                    rw.Boolean(ref U22);
                }
            }
        }

        public sealed partial class SoundKey : IReadableWritable
        {

            private float u01;
            public float U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private bool u04 = true;
            public bool U04 { get => u04; set => u04 = value; }

            private bool u05 = true;
            public bool U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Single(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
                if (v >= 4)
                {
                    rw.Boolean(ref u04);
                    rw.Boolean(ref u05);
                }
            }
        }

        public sealed partial class ParticleKey : IReadableWritable
        {

            private float u01;
            public float U01 { get => u01; set => u01 = value; }

            private Iso4 u02;
            public Iso4 U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            private float u06;
            public float U06 { get => u06; set => u06 = value; }

            private bool u07;
            public bool U07 { get => u07; set => u07 = value; }

            private bool u08 = true;
            public bool U08 { get => u08; set => u08 = value; }

            private bool u09 = true;
            public bool U09 { get => u09; set => u09 = value; }

            private bool u10 = true;
            public bool U10 { get => u10; set => u10 = value; }

            private bool u11 = true;
            public bool U11 { get => u11; set => u11 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Single(ref u01);
                rw.Iso4(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
                rw.Single(ref u06);
                if (v >= 5)
                {
                    rw.Boolean(ref u07);
                    rw.Boolean(ref u08);
                    rw.Boolean(ref u09);
                }
                if (v >= 6)
                {
                    rw.Boolean(ref u10);
                    rw.Boolean(ref u11);
                }
            }
        }

        public sealed partial class SoundBlock : IReadableWritable
        {

            private SoundKey[]? keys;
            public SoundKey[]? Keys { get => keys; set => keys = value; }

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

            private bool u14;
            public bool U14 { get => u14; set => u14 = value; }

            private int u15;
            public int U15 { get => u15; set => u15 = value; }

            private bool u16 = true;
            public bool U16 { get => u16; set => u16 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.ArrayReadableWritable<SoundKey>(ref keys!);
                rw.Id(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
                rw.Single(ref u06);
                rw.Single(ref u07);
                rw.Single(ref u08);
                rw.Single(ref u09);
                rw.Single(ref u10);
                rw.Single(ref u11);
                rw.Single(ref u12);
                rw.Single(ref u13);
                if (v <= 2)
                {
                    rw.Boolean(ref u14);
                }
                if (v >= 1)
                {
                    rw.Int32(ref u15);
                }
                if (v >= 2)
                {
                    rw.Boolean(ref u16);
                }
            }
        }

        public sealed partial class BuffScriptEffect : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private string? u03;
            public string? U03 { get => u03; set => u03 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Int32(ref u02);
                rw.String(ref u03);
            }
        }

        public sealed partial class SpriteKey : IReadableWritable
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

        public sealed partial class ScriptParams : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private bool u04;
            public bool U04 { get => u04; set => u04 = value; }

            private bool u05;
            public bool U05 { get => u05; set => u05 = value; }

            private int u06;
            public int U06 { get => u06; set => u06 = value; }

            private bool u07;
            public bool U07 { get => u07; set => u07 = value; }

            private int u08;
            public int U08 { get => u08; set => u08 = value; }

            private int u09;
            public int U09 { get => u09; set => u09 = value; }

            private bool u10;
            public bool U10 { get => u10; set => u10 = value; }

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

            private float u16;
            public float U16 { get => u16; set => u16 = value; }

            private bool u17;
            public bool U17 { get => u17; set => u17 = value; }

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

            private int u24;
            public int U24 { get => u24; set => u24 = value; }

            private int u25;
            public int U25 { get => u25; set => u25 = value; }

            private int u26;
            public int U26 { get => u26; set => u26 = value; }

            private bool u27;
            public bool U27 { get => u27; set => u27 = value; }

            private bool u28;
            public bool U28 { get => u28; set => u28 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                if (v <= 2)
                {
                    rw.Int32(ref u01);
                    rw.Int32(ref u02);
                    rw.Int32(ref u03);
                    rw.Boolean(ref u04);
                    rw.Boolean(ref u05);
                    rw.Int32(ref u06);
                    rw.Boolean(ref u07);
                }
                if (v == 2)
                {
                    rw.Int32(ref u08);
                    rw.Int32(ref u09);
                    rw.Boolean(ref u10);
                    rw.Single(ref u11);
                    rw.Single(ref u12);
                    rw.Single(ref u13);
                    rw.Single(ref u14);
                    rw.Single(ref u15);
                    rw.Single(ref u16);
                    rw.Boolean(ref u17);
                    rw.Single(ref u18);
                    rw.Single(ref u19);
                    rw.Single(ref u20);
                    rw.Single(ref u21);
                    rw.Single(ref u22);
                    rw.Single(ref u23);
                }
                if (v >= 2)
                {
                    if (v >= 3)
                    {
                        rw.Int32(ref u24);
                        rw.Int32(ref u25);
                        rw.Int32(ref u26);
                        rw.Boolean(ref u27);
                        if (v >= 4)
                        {
                            rw.Boolean(ref u28);
                        }
                    }
                }
            }
        }

        public sealed partial class AnimScriptEffect : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private bool u02;
            public bool U02 { get => u02; set => u02 = value; }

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
                rw.Int32(ref u01);
                rw.Boolean(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
                rw.Single(ref u06);
                rw.Single(ref u07);
                rw.Single(ref u08);
            }
        }

        public sealed partial class ActionScriptEffect : IReadableWritable
        {

            private int type;
            public int Type { get => type; set => type = value; }

            private AnimScriptEffect? animEffect;
            public AnimScriptEffect? AnimEffect { get => animEffect; set => animEffect = value; }

            private EffectScriptEffect? effectEffect;
            public EffectScriptEffect? EffectEffect { get => effectEffect; set => effectEffect = value; }

            private BuffScriptEffect? buffEffect;
            public BuffScriptEffect? BuffEffect { get => buffEffect; set => buffEffect = value; }

            private ProjScriptEffect? projEffect;
            public ProjScriptEffect? ProjEffect { get => projEffect; set => projEffect = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref type);
                if (Type==0)
                {
                    rw.ReadableWritable<AnimScriptEffect>(ref animEffect);
                }
                if (Type==5)
                {
                    rw.ReadableWritable<EffectScriptEffect>(ref effectEffect);
                }
                if (Type==3)
                {
                    rw.ReadableWritable<BuffScriptEffect>(ref buffEffect);
                }
                if (Type!=0&&Type!=5&&Type!=3)
                {
                    rw.ReadableWritable<ProjScriptEffect>(ref projEffect);
                }
            }
        }

        public sealed partial class SpriteBlock : IReadableWritable
        {

            private SpriteKey[]? keys;
            public SpriteKey[]? Keys { get => keys; set => keys = value; }

            private bool u01;
            public bool U01 { get => u01; set => u01 = value; }

            private CPlugFileImg? u02;
            public CPlugFileImg? U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.ArrayReadableWritable<SpriteKey>(ref keys!);
                rw.Boolean(ref u01);
                if (v >= 1)
                {
                    rw.NodeRef<CPlugFileImg>(ref u02);
                }
            }
        }

        public sealed partial class ProjScriptEffect : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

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

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Int32(ref u02);
                rw.Boolean(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
                rw.Single(ref u06);
                rw.Single(ref u07);
                rw.Single(ref u08);
                rw.Single(ref u09);
            }
        }

        public sealed partial class ParticleBlock : IReadableWritable
        {

            private ParticleKey[]? keys;
            public ParticleKey[]? Keys { get => keys; set => keys = value; }

            private string[]? u01;
            public string[]? U01 { get => u01; set => u01 = value; }

            private bool u02;
            public bool U02 { get => u02; set => u02 = value; }

            private bool u03;
            public bool U03 { get => u03; set => u03 = value; }

            private bool u04;
            public bool U04 { get => u04; set => u04 = value; }

            private bool u05;
            public bool U05 { get => u05; set => u05 = value; }

            private bool u06;
            public bool U06 { get => u06; set => u06 = value; }

            private float u07;
            public float U07 { get => u07; set => u07 = value; }

            private CPlugParticleEmitterModel? particleEmitter;
            public CPlugParticleEmitterModel? ParticleEmitter { get => particleEmitter; set => particleEmitter = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.ArrayReadableWritable<ParticleKey>(ref keys!, version: v);
                rw.ArrayId(ref u01!);
                if (v <= 1)
                {
                    rw.Boolean(ref u02);
                    rw.Boolean(ref u03);
                }
                if (v >= 3)
                {
                    rw.Boolean(ref u04);
                }
                if (v >= 4)
                {
                    rw.Boolean(ref u05);
                }
                if (v >= 7)
                {
                    rw.Boolean(ref u06);
                }
                if (v >= 8)
                {
                    rw.Single(ref u07);
                }
                if (v >= 9)
                {
                    rw.NodeRef<CPlugParticleEmitterModel>(ref particleEmitter);
                }
            }
        }

        public sealed partial class EffectScriptEffect : IReadableWritable
        {

            private bool u01;
            public bool U01 { get => u01; set => u01 = value; }

            private bool u02;
            public bool U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private bool u04;
            public bool U04 { get => u04; set => u04 = value; }

            private bool u05;
            public bool U05 { get => u05; set => u05 = value; }

            private int u06;
            public int U06 { get => u06; set => u06 = value; }

            private int u07;
            public int U07 { get => u07; set => u07 = value; }

            private int u08;
            public int U08 { get => u08; set => u08 = value; }

            private int u09;
            public int U09 { get => u09; set => u09 = value; }

            private string? u10;
            public string? U10 { get => u10; set => u10 = value; }

            private bool u11;
            public bool U11 { get => u11; set => u11 = value; }

            private float u12;
            public float U12 { get => u12; set => u12 = value; }

            private float u13;
            public float U13 { get => u13; set => u13 = value; }

            private float u14;
            public float U14 { get => u14; set => u14 = value; }

            private float u15;
            public float U15 { get => u15; set => u15 = value; }

            private float u16;
            public float U16 { get => u16; set => u16 = value; }

            private float u17;
            public float U17 { get => u17; set => u17 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                if (v >= 2)
                {
                    rw.Boolean(ref u01);
                    rw.Boolean(ref u02);
                }
                if (v >= 1)
                {
                    rw.Single(ref u03);
                    rw.Boolean(ref u04);
                    rw.Boolean(ref u05);
                }
                rw.Int32(ref u06);
                rw.Int32(ref u07);
                rw.Int32(ref u08);
                rw.Int32(ref u09);
                rw.String(ref u10);
                rw.Boolean(ref u11);
                rw.Single(ref u12);
                rw.Single(ref u13);
                rw.Single(ref u14);
                if (v == 0)
                {
                    rw.Single(ref u15);
                    rw.Single(ref u16);
                    rw.Single(ref u17);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E008000 => new Chunk2E008000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E027000)]
    public partial class CGameCommonItemEntityModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E027000;

        private CMwNod? phyModel;
        [AppliedWithChunk<Chunk2E027000>]
        public CMwNod? PhyModel { get => phyModel; set => phyModel = value; }

        private CMwNod? visModel;
        [AppliedWithChunk<Chunk2E027000>]
        public CMwNod? VisModel { get => visModel; set => visModel = value; }

        private CPlugStaticObjectModel? staticObject;
        [AppliedWithChunk<Chunk2E027000>]
        public CPlugStaticObjectModel? StaticObject { get => staticObject; set => staticObject = value; }

        private CMwNod? triggerShape;
        [AppliedWithChunk<Chunk2E027000>]
        public CMwNod? TriggerShape { get => triggerShape; set => triggerShape = value; }

        [Chunk(0x2E027000)]
        public partial class Chunk2E027000 : Chunk<CGameCommonItemEntityModel>, IVersionable
        {
            public override uint Id => 0x2E027000;

            public int Version { get; set; }

            public string? U01;
            public string? U02;
            public Iso4 U03;
            public CPlugParticleEmitterModel? U04;
            public CGameActionModel[]? U05;
            public CMwNod? U06;
            public string? U07;
            public string? U08;
            public string? U09;
            public string? U10;
            public string? U11;
            public Iso4 U12;
            public int U13;
            public byte U14;

            public override void ReadWrite(CGameCommonItemEntityModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version == 0)
                {
                    rw.NodeRef<CMwNod>(ref n.phyModel);
                    rw.NodeRef<CMwNod>(ref n.visModel);
                }
                if (Version == 3)
                {
                    rw.String(ref U01);
                    rw.String(ref U02);
                }
                if (Version >= 4)
                {
                    rw.NodeRef<CPlugStaticObjectModel>(ref n.staticObject);
                }
                if (Version >= 2)
                {
                    rw.NodeRef<CMwNod>(ref n.triggerShape);
                    rw.Iso4(ref U03);
                    rw.NodeRef<CPlugParticleEmitterModel>(ref U04);
                    rw.ArrayNodeRef<CGameActionModel>(ref U05!);
                    if (Version <= 5)
                    {
                        rw.NodeRef<CMwNod>(ref U06);
                    }
                    rw.String(ref U07);
                    rw.String(ref U08);
                    rw.String(ref U09);
                    rw.String(ref U10);
                    rw.String(ref U11);
                    rw.Iso4(ref U12);
                    rw.Int32(ref U13); // ExprValidator
                    if (Version >= 5)
                    {
                        rw.Byte(ref U14);
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E027000 => new Chunk2E027000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E020000)]
    public partial class CGameItemPlacementParam : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E020000;

        private short flags;
        [AppliedWithChunk<Chunk2E020000>]
        public short Flags { get => flags; set => flags = value; }

        private Vec3 cubeCenter;
        [AppliedWithChunk<Chunk2E020000>]
        public Vec3 CubeCenter { get => cubeCenter; set => cubeCenter = value; }

        private float cubeSize;
        [AppliedWithChunk<Chunk2E020000>]
        public float CubeSize { get => cubeSize; set => cubeSize = value; }

        private float gridSnapHStep;
        [AppliedWithChunk<Chunk2E020000>]
        public float GridSnapHStep { get => gridSnapHStep; set => gridSnapHStep = value; }

        private float gridSnapVStep;
        [AppliedWithChunk<Chunk2E020000>]
        public float GridSnapVStep { get => gridSnapVStep; set => gridSnapVStep = value; }

        private float gridSnapHOffset;
        [AppliedWithChunk<Chunk2E020000>]
        public float GridSnapHOffset { get => gridSnapHOffset; set => gridSnapHOffset = value; }

        private float gridSnapVOffset;
        [AppliedWithChunk<Chunk2E020000>]
        public float GridSnapVOffset { get => gridSnapVOffset; set => gridSnapVOffset = value; }

        private float flyVStep;
        [AppliedWithChunk<Chunk2E020000>]
        public float FlyVStep { get => flyVStep; set => flyVStep = value; }

        private float flyVOffset;
        [AppliedWithChunk<Chunk2E020000>]
        public float FlyVOffset { get => flyVOffset; set => flyVOffset = value; }

        private float pivotSnapDistance;
        [AppliedWithChunk<Chunk2E020000>]
        public float PivotSnapDistance { get => pivotSnapDistance; set => pivotSnapDistance = value; }

        private Vec3[]? pivotPositions;
        [AppliedWithChunk<Chunk2E020001>]
        public Vec3[]? PivotPositions { get => pivotPositions; set => pivotPositions = value; }

        private Quat[]? pivotRotations;
        [AppliedWithChunk<Chunk2E020001>]
        public Quat[]? PivotRotations { get => pivotRotations; set => pivotRotations = value; }

        private NPlugItemPlacement_SClass? placementClass;
        [AppliedWithChunk<Chunk2E020005>]
        public NPlugItemPlacement_SClass? PlacementClass { get => placementClass; set => placementClass = value; }

        [Chunk(0x2E020000)]
        public partial class Chunk2E020000 : SkippableChunk<CGameItemPlacementParam>, IVersionable
        {
            public override uint Id => 0x2E020000;

            public int Version { get; set; }


            public override void ReadWrite(CGameItemPlacementParam n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int16(ref n.flags);
                rw.Vec3(ref n.cubeCenter);
                rw.Single(ref n.cubeSize);
                rw.Single(ref n.gridSnapHStep);
                rw.Single(ref n.gridSnapVStep);
                rw.Single(ref n.gridSnapHOffset);
                rw.Single(ref n.gridSnapVOffset);
                rw.Single(ref n.flyVStep);
                rw.Single(ref n.flyVOffset);
                rw.Single(ref n.pivotSnapDistance);
            }
        }

        [Chunk(0x2E020001, "pivot positions")]
        public partial class Chunk2E020001 : SkippableChunk<CGameItemPlacementParam>
        {
            public override uint Id => 0x2E020001;


            public override void ReadWrite(CGameItemPlacementParam n, GbxReaderWriter rw)
            {
                rw.Array<Vec3>(ref n.pivotPositions!);
                rw.Array<Quat>(ref n.pivotRotations!);
            }
        }

        [Chunk(0x2E020003, "PlacementClass")]
        public partial class Chunk2E020003 : SkippableChunk<CGameItemPlacementParam>, IVersionable
        {
            public override uint Id => 0x2E020003;

            public override bool Ignore => true;

            public int Version { get; set; }


            public override void ReadWrite(CGameItemPlacementParam n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
            }
        }

        [Chunk(0x2E020004)]
        public partial class Chunk2E020004 : SkippableChunk<CGameItemPlacementParam>
        {
            public override uint Id => 0x2E020004;

            public override bool Ignore => true;

        }

        [Chunk(0x2E020005)]
        public partial class Chunk2E020005 : SkippableChunk<CGameItemPlacementParam>
        {
            public override uint Id => 0x2E020005;


            public override void ReadWrite(CGameItemPlacementParam n, GbxReaderWriter rw)
            {
                rw.NodeRef<NPlugItemPlacement_SClass>(ref n.placementClass);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E020000 => new Chunk2E020000(),
            0x2E020001 => new Chunk2E020001(),
            0x2E020003 => new Chunk2E020003(),
            0x2E020004 => new Chunk2E020004(),
            0x2E020005 => new Chunk2E020005(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E001000)]
    public partial class CGameCtnCollector : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E001000;

        private Ident ident = Ident.Empty;
        [AppliedWithChunk<HeaderChunk2E001003>]
        [AppliedWithChunk<Chunk2E001002>]
        [AppliedWithChunk<Chunk2E00100B>]
        public Ident Ident { get => ident; set => ident = value; }

        private string? pageName;
        [AppliedWithChunk<HeaderChunk2E001003>]
        public string? PageName { get => pageName; set => pageName = value; }

        private string? parentCollectorId;
        [AppliedWithChunk<HeaderChunk2E001003>]
        public string? ParentCollectorId { get => parentCollectorId; set => parentCollectorId = value; }

        private ECollectorFlags flags;
        [AppliedWithChunk<HeaderChunk2E001003>]
        public ECollectorFlags Flags { get => flags; set => flags = value; }

        private int copperPrice;
        [AppliedWithChunk<HeaderChunk2E001003>]
        [AppliedWithChunk<Chunk2E001007>]
        public int CopperPrice { get => copperPrice; set => copperPrice = value; }

        private string? name;
        [AppliedWithChunk<HeaderChunk2E001003>]
        [AppliedWithChunk<Chunk2E00100C>]
        public string? Name { get => name; set => name = value; }

        private EProdState prodState;
        [AppliedWithChunk<HeaderChunk2E001003>]
        [AppliedWithChunk<Chunk2E001011>]
        public EProdState ProdState { get => prodState; set => prodState = value; }

        private DateTime? lightmapComputeTime;
        [AppliedWithChunk<HeaderChunk2E001006>]
        public DateTime? LightmapComputeTime { get => lightmapComputeTime; set => lightmapComputeTime = value; }

        private string? defaultSkinName;
        [AppliedWithChunk<HeaderChunk2E001008>]
        public string? DefaultSkinName { get => defaultSkinName; set => defaultSkinName = value; }

        private ESkinKind skinKind;
        [AppliedWithChunk<Chunk2E001006>]
        public ESkinKind SkinKind { get => skinKind; set => skinKind = value; }

        private bool isInternal;
        [AppliedWithChunk<Chunk2E001007>]
        [AppliedWithChunk<Chunk2E001011>]
        public bool IsInternal { get => isInternal; set => isInternal = value; }

        private bool needUnlock;
        [AppliedWithChunk<Chunk2E001007>]
        public bool NeedUnlock { get => needUnlock; set => needUnlock = value; }

        private string? description;
        [AppliedWithChunk<Chunk2E00100D>]
        public string? Description { get => description; set => description = value; }

        private bool iconUseAutoRender;
        [AppliedWithChunk<Chunk2E00100E>]
        public bool IconUseAutoRender { get => iconUseAutoRender; set => iconUseAutoRender = value; }

        private int iconQuarterRotationY;
        [AppliedWithChunk<Chunk2E00100E>]
        public int IconQuarterRotationY { get => iconQuarterRotationY; set => iconQuarterRotationY = value; }

        private CPlugFileZip? defaultSkin;
        [AppliedWithChunk<Chunk2E001010>]
        public CPlugFileZip? DefaultSkin { get => defaultSkinFile?.GetNode(ref defaultSkin) ?? defaultSkin; set => defaultSkin = value; }
        private Components.GbxRefTableFile? defaultSkinFile;
        public Components.GbxRefTableFile? DefaultSkinFile { get => defaultSkinFile; set => defaultSkinFile = value; }
        public CPlugFileZip? GetDefaultSkin(GbxReadSettings settings = default, bool exceptions = false) => defaultSkinFile?.GetNode(ref defaultSkin, settings, exceptions) ?? defaultSkin;

        private string? skinDirectory;
        [AppliedWithChunk<Chunk2E001010>]
        public string? SkinDirectory { get => skinDirectory; set => skinDirectory = value; }

        private bool isAdvanced;
        [AppliedWithChunk<Chunk2E001011>]
        public bool IsAdvanced { get => isAdvanced; set => isAdvanced = value; }

        [Chunk(0x2E001003, "desc")]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020, 3, 4, 5, 8, 8, 8)]
        public partial class HeaderChunk2E001003 : HeaderChunk<CGameCtnCollector>, IVersionable
        {
            public override uint Id => 0x2E001003;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public string? U01;

            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.Ident(ref n.ident);
                rw.VersionInt32(this);
                rw.String(ref n.pageName);
                if (Version == 5)
                {
                    rw.Id(ref U01);
                }
                if (Version >= 4)
                {
                    rw.Id(ref n.parentCollectorId);
                }
                if (Version >= 3)
                {
                    rw.EnumInt32<ECollectorFlags>(ref n.flags);
                    rw.Int16(ref n.catalogPosition);
                    if (Version <= 5)
                    {
                        rw.Byte(ref n.nbAvailableMin);
                        rw.Int32(ref n.copperPrice);
                        rw.Int16(ref n.nbAvailableMax);
                    }
                    if (Version >= 7)
                    {
                        rw.String(ref n.name);
                        if (Version >= 8)
                        {
                            rw.EnumByte<EProdState>(ref n.prodState);
                        }
                    }
                }
            }
        }

        [Chunk(0x2E001004, "icon")]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class HeaderChunk2E001004 : HeaderChunk<CGameCtnCollector>
        {
            public override uint Id => 0x2E001004;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x2E001006, "lightmap compute time")]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class HeaderChunk2E001006 : HeaderChunk<CGameCtnCollector>
        {
            public override uint Id => 0x2E001006;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.FileTime(ref n.lightmapComputeTime);
            }
        }

        [Chunk(0x2E001008, "default skin")]
        public partial class HeaderChunk2E001008 : HeaderChunk<CGameCtnCollector>, IVersionable
        {
            public override uint Id => 0x2E001008;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.VersionByte(this);
                rw.String(ref n.defaultSkinName);
            }
        }

        [Chunk(0x2E001002, "Ident")]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX)]
        public partial class Chunk2E001002 : Chunk<CGameCtnCollector>
        {
            public override uint Id => 0x2E001002;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX;


            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.Ident(ref n.ident);
            }
        }

        [Chunk(0x2E001006)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF)]
        public partial class Chunk2E001006 : Chunk<CGameCtnCollector>
        {
            public override uint Id => 0x2E001006;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF;


            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.EnumInt32<ESkinKind>(ref n.skinKind);
            }
        }

        [Chunk(0x2E001007)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF)]
        public partial class Chunk2E001007 : Chunk<CGameCtnCollector>
        {
            public override uint Id => 0x2E001007;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF;


            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isInternal);
                rw.Boolean(ref n.needUnlock);
                rw.Int32(ref n.catalogPosition);
                rw.Int32(ref n.nbAvailableMin);
                rw.Int32(ref n.copperPrice);
                rw.Int32(ref n.nbAvailableMax);
            }
        }

        [Chunk(0x2E001008)]
        public partial class Chunk2E001008 : Chunk<CGameCtnCollector>
        {
            public override uint Id => 0x2E001008;

            public CPlugGameSkin? U01;

            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugGameSkin>(ref U01);
            }
        }

        [Chunk(0x2E001009)]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk2E001009 : Chunk<CGameCtnCollector>
        {
            public override uint Id => 0x2E001009;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x2E00100A)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk2E00100A : Chunk<CGameCtnCollector>
        {
            public override uint Id => 0x2E00100A;

            public override GameVersion GameVersion => GameVersion.TMF;

            public string? U01;

            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        [Chunk(0x2E00100B, "ident")]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk2E00100B : Chunk<CGameCtnCollector>
        {
            public override uint Id => 0x2E00100B;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.Ident(ref n.ident);
            }
        }

        [Chunk(0x2E00100C, "collector name")]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk2E00100C : Chunk<CGameCtnCollector>
        {
            public override uint Id => 0x2E00100C;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.String(ref n.name);
            }
        }

        [Chunk(0x2E00100D, "description")]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk2E00100D : Chunk<CGameCtnCollector>
        {
            public override uint Id => 0x2E00100D;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.String(ref n.description);
            }
        }

        [Chunk(0x2E00100E, "icon render")]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk2E00100E : Chunk<CGameCtnCollector>
        {
            public override uint Id => 0x2E00100E;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.iconUseAutoRender);
                rw.Int32(ref n.iconQuarterRotationY);
            }
        }

        [Chunk(0x2E001010)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020, 2, 2, 4)]
        public partial class Chunk2E001010 : Chunk<CGameCtnCollector>, IVersionable
        {
            public override uint Id => 0x2E001010;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public CMwNod? U01;

            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugFileZip>(ref n.defaultSkin, ref n.defaultSkinFile);
                rw.String(ref n.skinDirectory);
                if (Version >= 2)
                {
                    if (n.SkinDirectory==null||n.SkinDirectory=="")
                    {
                        rw.NodeRef<CMwNod>(ref U01);
                    }
                }
            }
        }

        [Chunk(0x2E001011)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020, 1, 1, 1)]
        public partial class Chunk2E001011 : Chunk<CGameCtnCollector>, IVersionable
        {
            public override uint Id => 0x2E001011;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref n.isInternal);
                rw.Boolean(ref n.isAdvanced);
                rw.Int32(ref n.catalogPosition);
                if (Version >= 1)
                {
                    rw.EnumByte<EProdState>(ref n.prodState);
                }
            }
        }

        [Chunk(0x2E001012)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk2E001012 : Chunk<CGameCtnCollector>
        {
            public override uint Id => 0x2E001012;

            public override GameVersion GameVersion => GameVersion.TM2020;

            public int U01;
            public int U02;
            public int U03;
            public int U04;

            public override void ReadWrite(CGameCtnCollector n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
            }
        }

        public enum EProdState
        {
            Aborted,
            GameBox,
            DevBuild,
            Release,
        }

        public enum ECollectorFlags
        {
            None,
            UnknownValue,
            IsInternal,
            IsAdvanced = 4,
        }

        public enum ESkinKind
        {
            None,
            Text,
            Image,
            Vehicle,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E001002 => new Chunk2E001002(),
            0x2E001006 => new Chunk2E001006(),
            0x2E001007 => new Chunk2E001007(),
            0x2E001008 => new Chunk2E001008(),
            0x2E001009 => new Chunk2E001009(),
            0x2E00100A => new Chunk2E00100A(),
            0x2E00100B => new Chunk2E00100B(),
            0x2E00100C => new Chunk2E00100C(),
            0x2E00100D => new Chunk2E00100D(),
            0x2E00100E => new Chunk2E00100E(),
            0x2E001010 => new Chunk2E001010(),
            0x2E001011 => new Chunk2E001011(),
            0x2E001012 => new Chunk2E001012(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E002000)]
    public partial class CGameItemModel : CGameCtnCollector, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E002000;

        private EItemType itemType;
        [AppliedWithChunk<HeaderChunk2E002000>]
        public EItemType ItemType { get => itemType; set => itemType = value; }

        private CSceneMobil? vehicle;
        [AppliedWithChunk<Chunk2E002000>]
        public CSceneMobil? Vehicle { get => vehicleFile?.GetNode(ref vehicle) ?? vehicle; set => vehicle = value; }
        private Components.GbxRefTableFile? vehicleFile;
        public Components.GbxRefTableFile? VehicleFile { get => vehicleFile; set => vehicleFile = value; }
        public CSceneMobil? GetVehicle(GbxReadSettings settings = default, bool exceptions = false) => vehicleFile?.GetNode(ref vehicle, settings, exceptions) ?? vehicle;

        private CPlugGameSkin? gameSkin;
        [AppliedWithChunk<Chunk2E002001>]
        public CPlugGameSkin? GameSkin { get => gameSkin; set => gameSkin = value; }

        private CScene2d? raceInterfaceFid;
        [AppliedWithChunk<Chunk2E002002>]
        [AppliedWithChunk<Chunk2E00200C>]
        public CScene2d? RaceInterfaceFid { get => raceInterfaceFid; set => raceInterfaceFid = value; }

        private CPlugSolid? lowQualitySolid;
        [AppliedWithChunk<Chunk2E002003>]
        public CPlugSolid? LowQualitySolid { get => lowQualitySolidFile?.GetNode(ref lowQualitySolid) ?? lowQualitySolid; set => lowQualitySolid = value; }
        private Components.GbxRefTableFile? lowQualitySolidFile;
        public Components.GbxRefTableFile? LowQualitySolidFile { get => lowQualitySolidFile; set => lowQualitySolidFile = value; }
        public CPlugSolid? GetLowQualitySolid(GbxReadSettings settings = default, bool exceptions = false) => lowQualitySolidFile?.GetNode(ref lowQualitySolid, settings, exceptions) ?? lowQualitySolid;

        private int defaultCamIndex;
        [AppliedWithChunk<Chunk2E002006>]
        public int DefaultCamIndex { get => defaultCamIndex; set => defaultCamIndex = value; }

        private CPlugMaterial? materialSkin;
        [AppliedWithChunk<Chunk2E002007>]
        [AppliedWithChunk<Chunk2E00200E>]
        [AppliedWithChunk<Chunk2E002011>]
        public CPlugMaterial? MaterialSkin { get => materialSkinFile?.GetNode(ref materialSkin) ?? materialSkin; set => materialSkin = value; }
        private Components.GbxRefTableFile? materialSkinFile;
        public Components.GbxRefTableFile? MaterialSkinFile { get => materialSkinFile; set => materialSkinFile = value; }
        public CPlugMaterial? GetMaterialSkin(GbxReadSettings settings = default, bool exceptions = false) => materialSkinFile?.GetNode(ref materialSkin, settings, exceptions) ?? materialSkin;

        private CPlugMaterial? materialGlass;
        [AppliedWithChunk<Chunk2E002007>]
        [AppliedWithChunk<Chunk2E00200E>]
        [AppliedWithChunk<Chunk2E002011>]
        public CPlugMaterial? MaterialGlass { get => materialGlassFile?.GetNode(ref materialGlass) ?? materialGlass; set => materialGlass = value; }
        private Components.GbxRefTableFile? materialGlassFile;
        public Components.GbxRefTableFile? MaterialGlassFile { get => materialGlassFile; set => materialGlassFile = value; }
        public CPlugMaterial? GetMaterialGlass(GbxReadSettings settings = default, bool exceptions = false) => materialGlassFile?.GetNode(ref materialGlass, settings, exceptions) ?? materialGlass;

        private CPlugMaterial? materialDetails;
        [AppliedWithChunk<Chunk2E002007>]
        [AppliedWithChunk<Chunk2E00200E>]
        [AppliedWithChunk<Chunk2E002011>]
        public CPlugMaterial? MaterialDetails { get => materialDetailsFile?.GetNode(ref materialDetails) ?? materialDetails; set => materialDetails = value; }
        private Components.GbxRefTableFile? materialDetailsFile;
        public Components.GbxRefTableFile? MaterialDetailsFile { get => materialDetailsFile; set => materialDetailsFile = value; }
        public CPlugMaterial? GetMaterialDetails(GbxReadSettings settings = default, bool exceptions = false) => materialDetailsFile?.GetNode(ref materialDetails, settings, exceptions) ?? materialDetails;

        private External<CMwNod>?[]? nadeoSkinFids;
        [AppliedWithChunk<Chunk2E002008>]
        public External<CMwNod>?[]? NadeoSkinFids { get => nadeoSkinFids; set => nadeoSkinFids = value; }

        private External<CMwNod>[]? cameras;
        [AppliedWithChunk<Chunk2E002009>]
        public External<CMwNod>[]? Cameras { get => cameras; set => cameras = value; }

        private CPlugDecoratorSolid? decoratorSolid;
        [AppliedWithChunk<Chunk2E00200A>]
        public CPlugDecoratorSolid? DecoratorSolid { get => decoratorSolidFile?.GetNode(ref decoratorSolid) ?? decoratorSolid; set => decoratorSolid = value; }
        private Components.GbxRefTableFile? decoratorSolidFile;
        public Components.GbxRefTableFile? DecoratorSolidFile { get => decoratorSolidFile; set => decoratorSolidFile = value; }
        public CPlugDecoratorSolid? GetDecoratorSolid(GbxReadSettings settings = default, bool exceptions = false) => decoratorSolidFile?.GetNode(ref decoratorSolid, settings, exceptions) ?? decoratorSolid;

        private CPlugMaterial? stemMaterial;
        [AppliedWithChunk<Chunk2E00200B>]
        public CPlugMaterial? StemMaterial { get => stemMaterialFile?.GetNode(ref stemMaterial) ?? stemMaterial; set => stemMaterial = value; }
        private Components.GbxRefTableFile? stemMaterialFile;
        public Components.GbxRefTableFile? StemMaterialFile { get => stemMaterialFile; set => stemMaterialFile = value; }
        public CPlugMaterial? GetStemMaterial(GbxReadSettings settings = default, bool exceptions = false) => stemMaterialFile?.GetNode(ref stemMaterial, settings, exceptions) ?? stemMaterial;

        private CPlugMaterial? stemBumpMaterial;
        [AppliedWithChunk<Chunk2E00200B>]
        public CPlugMaterial? StemBumpMaterial { get => stemBumpMaterialFile?.GetNode(ref stemBumpMaterial) ?? stemBumpMaterial; set => stemBumpMaterial = value; }
        private Components.GbxRefTableFile? stemBumpMaterialFile;
        public Components.GbxRefTableFile? StemBumpMaterialFile { get => stemBumpMaterialFile; set => stemBumpMaterialFile = value; }
        public CPlugMaterial? GetStemBumpMaterial(GbxReadSettings settings = default, bool exceptions = false) => stemBumpMaterialFile?.GetNode(ref stemBumpMaterial, settings, exceptions) ?? stemBumpMaterial;

        private CMwNod[]? forcedSkinsFids;
        [AppliedWithChunk<Chunk2E00200D>]
        public CMwNod[]? ForcedSkinsFids { get => forcedSkinsFids; set => forcedSkinsFids = value; }

        private CPlugMaterial? materialPilot;
        [AppliedWithChunk<Chunk2E00200E>]
        [AppliedWithChunk<Chunk2E002011>]
        public CPlugMaterial? MaterialPilot { get => materialPilotFile?.GetNode(ref materialPilot) ?? materialPilot; set => materialPilot = value; }
        private Components.GbxRefTableFile? materialPilotFile;
        public Components.GbxRefTableFile? MaterialPilotFile { get => materialPilotFile; set => materialPilotFile = value; }
        public CPlugMaterial? GetMaterialPilot(GbxReadSettings settings = default, bool exceptions = false) => materialPilotFile?.GetNode(ref materialPilot, settings, exceptions) ?? materialPilot;

        private CPlugBitmap? bannerProfileFid;
        [AppliedWithChunk<Chunk2E002010>]
        public CPlugBitmap? BannerProfileFid { get => bannerProfileFidFile?.GetNode(ref bannerProfileFid) ?? bannerProfileFid; set => bannerProfileFid = value; }
        private Components.GbxRefTableFile? bannerProfileFidFile;
        public Components.GbxRefTableFile? BannerProfileFidFile { get => bannerProfileFidFile; set => bannerProfileFidFile = value; }
        public CPlugBitmap? GetBannerProfileFid(GbxReadSettings settings = default, bool exceptions = false) => bannerProfileFidFile?.GetNode(ref bannerProfileFid, settings, exceptions) ?? bannerProfileFid;

        private CPlugLight? frontLight;
        [AppliedWithChunk<Chunk2E002011>]
        public CPlugLight? FrontLight { get => frontLightFile?.GetNode(ref frontLight) ?? frontLight; set => frontLight = value; }
        private Components.GbxRefTableFile? frontLightFile;
        public Components.GbxRefTableFile? FrontLightFile { get => frontLightFile; set => frontLightFile = value; }
        public CPlugLight? GetFrontLight(GbxReadSettings settings = default, bool exceptions = false) => frontLightFile?.GetNode(ref frontLight, settings, exceptions) ?? frontLight;

        private CPlugLight? frontLightSmall;
        [AppliedWithChunk<Chunk2E002011>]
        public CPlugLight? FrontLightSmall { get => frontLightSmallFile?.GetNode(ref frontLightSmall) ?? frontLightSmall; set => frontLightSmall = value; }
        private Components.GbxRefTableFile? frontLightSmallFile;
        public Components.GbxRefTableFile? FrontLightSmallFile { get => frontLightSmallFile; set => frontLightSmallFile = value; }
        public CPlugLight? GetFrontLightSmall(GbxReadSettings settings = default, bool exceptions = false) => frontLightSmallFile?.GetNode(ref frontLightSmall, settings, exceptions) ?? frontLightSmall;

        private CPlugLight? rearLight;
        [AppliedWithChunk<Chunk2E002011>]
        public CPlugLight? RearLight { get => rearLightFile?.GetNode(ref rearLight) ?? rearLight; set => rearLight = value; }
        private Components.GbxRefTableFile? rearLightFile;
        public Components.GbxRefTableFile? RearLightFile { get => rearLightFile; set => rearLightFile = value; }
        public CPlugLight? GetRearLight(GbxReadSettings settings = default, bool exceptions = false) => rearLightFile?.GetNode(ref rearLight, settings, exceptions) ?? rearLight;

        private CPlugLight? projShadow;
        [AppliedWithChunk<Chunk2E002011>]
        public CPlugLight? ProjShadow { get => projShadowFile?.GetNode(ref projShadow) ?? projShadow; set => projShadow = value; }
        private Components.GbxRefTableFile? projShadowFile;
        public Components.GbxRefTableFile? ProjShadowFile { get => projShadowFile; set => projShadowFile = value; }
        public CPlugLight? GetProjShadow(GbxReadSettings settings = default, bool exceptions = false) => projShadowFile?.GetNode(ref projShadow, settings, exceptions) ?? projShadow;

        private CPlugLight? projFront;
        [AppliedWithChunk<Chunk2E002011>]
        public CPlugLight? ProjFront { get => projFrontFile?.GetNode(ref projFront) ?? projFront; set => projFront = value; }
        private Components.GbxRefTableFile? projFrontFile;
        public Components.GbxRefTableFile? ProjFrontFile { get => projFrontFile; set => projFrontFile = value; }
        public CPlugLight? GetProjFront(GbxReadSettings settings = default, bool exceptions = false) => projFrontFile?.GetNode(ref projFront, settings, exceptions) ?? projFront;

        private Vec3 groundPoint;
        [AppliedWithChunk<Chunk2E002012>]
        public Vec3 GroundPoint { get => groundPoint; set => groundPoint = value; }

        private float painterGroundMargin;
        [AppliedWithChunk<Chunk2E002012>]
        public float PainterGroundMargin { get => painterGroundMargin; set => painterGroundMargin = value; }

        private float orbitalCenterHeightFromGround;
        [AppliedWithChunk<Chunk2E002012>]
        public float OrbitalCenterHeightFromGround { get => orbitalCenterHeightFromGround; set => orbitalCenterHeightFromGround = value; }

        private float orbitalRadiusBase;
        [AppliedWithChunk<Chunk2E002012>]
        public float OrbitalRadiusBase { get => orbitalRadiusBase; set => orbitalRadiusBase = value; }

        private float orbitalPreviewAngle;
        [AppliedWithChunk<Chunk2E002012>]
        public float OrbitalPreviewAngle { get => orbitalPreviewAngle; set => orbitalPreviewAngle = value; }

        private CPlugAudioEnvironment? audioEnvironmentInCar;
        [AppliedWithChunk<Chunk2E002013>]
        public CPlugAudioEnvironment? AudioEnvironmentInCar { get => audioEnvironmentInCarFile?.GetNode(ref audioEnvironmentInCar) ?? audioEnvironmentInCar; set => audioEnvironmentInCar = value; }
        private Components.GbxRefTableFile? audioEnvironmentInCarFile;
        public Components.GbxRefTableFile? AudioEnvironmentInCarFile { get => audioEnvironmentInCarFile; set => audioEnvironmentInCarFile = value; }
        public CPlugAudioEnvironment? GetAudioEnvironmentInCar(GbxReadSettings settings = default, bool exceptions = false) => audioEnvironmentInCarFile?.GetNode(ref audioEnvironmentInCar, settings, exceptions) ?? audioEnvironmentInCar;

        private EItemType itemTypeE;
        [AppliedWithChunk<Chunk2E002015>]
        public EItemType ItemTypeE { get => itemTypeE; set => itemTypeE = value; }

        private CGameItemPlacementParam? defaultPlacement;
        [AppliedWithChunk<Chunk2E00201C>]
        public CGameItemPlacementParam? DefaultPlacement { get => defaultPlacementFile?.GetNode(ref defaultPlacement) ?? defaultPlacement; set => defaultPlacement = value; }
        private Components.GbxRefTableFile? defaultPlacementFile;
        public Components.GbxRefTableFile? DefaultPlacementFile { get => defaultPlacementFile; set => defaultPlacementFile = value; }
        public CGameItemPlacementParam? GetDefaultPlacement(GbxReadSettings settings = default, bool exceptions = false) => defaultPlacementFile?.GetNode(ref defaultPlacement, settings, exceptions) ?? defaultPlacement;

        private string? archetypeRef;
        [AppliedWithChunk<Chunk2E00201E>]
        public string? ArchetypeRef { get => archetypeRef; set => archetypeRef = value; }

        private CGameItemModel? archetypeFid;
        [AppliedWithChunk<Chunk2E00201E>]
        public CGameItemModel? ArchetypeFid { get => archetypeFid; set => archetypeFid = value; }

        private EWaypointType waypointType;
        [AppliedWithChunk<Chunk2E00201F>]
        public EWaypointType WaypointType { get => waypointType; set => waypointType = value; }

        private bool disableLightmap;
        [AppliedWithChunk<Chunk2E00201F>]
        public bool DisableLightmap { get => disableLightmap; set => disableLightmap = value; }

        private string? iconFid;
        [AppliedWithChunk<Chunk2E002020>]
        public string? IconFid { get => iconFid; set => iconFid = value; }

        private ItemGroupElement[]? itemGroupElements;
        [AppliedWithChunk<Chunk2E002021>]
        public ItemGroupElement[]? ItemGroupElements { get => itemGroupElements; set => itemGroupElements = value; }

        [Chunk(0x2E002000, "item type")]
        public partial class HeaderChunk2E002000 : HeaderChunk<CGameItemModel>
        {
            public override uint Id => 0x2E002000;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EItemType>(ref n.itemType);
            }
        }

        [Chunk(0x2E002001, "file version")]
        public partial class HeaderChunk2E002001 : HeaderChunk<CGameItemModel>, IVersionable
        {
            public override uint Id => 0x2E002001;

            public int Version { get; set; }


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
            }
        }

        [Chunk(0x2E002000)]
        public partial class Chunk2E002000 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002000;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CSceneMobil>(ref n.vehicle, ref n.vehicleFile);
            }
        }

        [Chunk(0x2E002001)]
        public partial class Chunk2E002001 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002001;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugGameSkin>(ref n.gameSkin);
            }
        }

        [Chunk(0x2E002002, "old race interface fid")]
        public partial class Chunk2E002002 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002002;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CScene2d>(ref n.raceInterfaceFid);
            }
        }

        [Chunk(0x2E002003, "LowQualitySolid")]
        public partial class Chunk2E002003 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002003;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugSolid>(ref n.lowQualitySolid, ref n.lowQualitySolidFile);
            }
        }

        [Chunk(0x2E002004)]
        public partial class Chunk2E002004 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002004;

            public CMwNod? U01;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
            }
        }

        [Chunk(0x2E002006, "DefaultCamIndex")]
        public partial class Chunk2E002006 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002006;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.defaultCamIndex);
            }
        }

        [Chunk(0x2E002007, "old materials")]
        public partial class Chunk2E002007 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002007;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugMaterial>(ref n.materialSkin, ref n.materialSkinFile);
                rw.NodeRef<CPlugMaterial>(ref n.materialGlass, ref n.materialGlassFile);
                rw.NodeRef<CPlugMaterial>(ref n.materialDetails, ref n.materialDetailsFile);
            }
        }

        [Chunk(0x2E002008, "Nadeo skin fids")]
        public partial class Chunk2E002008 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002008;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef<CMwNod>(ref n.nadeoSkinFids);
            }
        }

        [Chunk(0x2E002009, "Cameras")]
        public partial class Chunk2E002009 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002009;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CMwNod>(ref n.cameras!);
            }
        }

        [Chunk(0x2E00200A, "DecoratorSolid")]
        public partial class Chunk2E00200A : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E00200A;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugDecoratorSolid>(ref n.decoratorSolid, ref n.decoratorSolidFile);
            }
        }

        [Chunk(0x2E00200B, "stem materials")]
        public partial class Chunk2E00200B : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E00200B;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugMaterial>(ref n.stemMaterial, ref n.stemMaterialFile);
                rw.NodeRef<CPlugMaterial>(ref n.stemBumpMaterial, ref n.stemBumpMaterialFile);
            }
        }

        [Chunk(0x2E00200C, "race interface fid")]
        public partial class Chunk2E00200C : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E00200C;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CScene2d>(ref n.raceInterfaceFid);
            }
        }

        [Chunk(0x2E00200D)]
        public partial class Chunk2E00200D : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E00200D;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef<CMwNod>(ref n.forcedSkinsFids!);
            }
        }

        [Chunk(0x2E00200E, "StadiumCar materials")]
        public partial class Chunk2E00200E : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E00200E;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugMaterial>(ref n.materialSkin, ref n.materialSkinFile);
                rw.NodeRef<CPlugMaterial>(ref n.materialGlass, ref n.materialGlassFile);
                rw.NodeRef<CPlugMaterial>(ref n.materialDetails, ref n.materialDetailsFile);
                rw.NodeRef<CPlugMaterial>(ref n.materialPilot, ref n.materialPilotFile);
            }
        }

        [Chunk(0x2E002010)]
        public partial class Chunk2E002010 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002010;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugBitmap>(ref n.bannerProfileFid, ref n.bannerProfileFidFile);
            }
        }

        [Chunk(0x2E002011, "materials")]
        public partial class Chunk2E002011 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002011;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugMaterial>(ref n.materialSkin, ref n.materialSkinFile);
                rw.NodeRef<CPlugMaterial>(ref n.materialGlass, ref n.materialGlassFile);
                rw.NodeRef<CPlugMaterial>(ref n.materialDetails, ref n.materialDetailsFile);
                rw.NodeRef<CPlugMaterial>(ref n.materialPilot, ref n.materialPilotFile);
                rw.NodeRef<CPlugLight>(ref n.frontLight, ref n.frontLightFile);
                rw.NodeRef<CPlugLight>(ref n.frontLightSmall, ref n.frontLightSmallFile);
                rw.NodeRef<CPlugLight>(ref n.rearLight, ref n.rearLightFile);
                rw.NodeRef<CPlugLight>(ref n.projShadow, ref n.projShadowFile);
                rw.NodeRef<CPlugLight>(ref n.projFront, ref n.projFrontFile);
            }
        }

        [Chunk(0x2E002012)]
        public partial class Chunk2E002012 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002012;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.groundPoint);
                rw.Single(ref n.painterGroundMargin);
                rw.Single(ref n.orbitalCenterHeightFromGround);
                rw.Single(ref n.orbitalRadiusBase);
                rw.Single(ref n.orbitalPreviewAngle);
            }
        }

        [Chunk(0x2E002013)]
        public partial class Chunk2E002013 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002013;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugAudioEnvironment>(ref n.audioEnvironmentInCar, ref n.audioEnvironmentInCarFile);
            }
        }

        [Chunk(0x2E002014)]
        public partial class Chunk2E002014 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002014;

            public CMwNod? U01;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
            }
        }

        [Chunk(0x2E002015, "ItemTypeE")]
        public partial class Chunk2E002015 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002015;


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EItemType>(ref n.itemTypeE);
            }
        }

        [Chunk(0x2E002019, "model")]
        public partial class Chunk2E002019 : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E002019;

        }

        [Chunk(0x2E00201A)]
        public partial class Chunk2E00201A : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E00201A;

            public CMwNod? U01;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
            }
        }

        [Chunk(0x2E00201B)]
        public partial class Chunk2E00201B : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E00201B;

            public CMwNod? U01;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
            }
        }

        [Chunk(0x2E00201C, "default placement")]
        public partial class Chunk2E00201C : Chunk<CGameItemModel>, IVersionable
        {
            public override uint Id => 0x2E00201C;

            public int Version { get; set; }

            public Vec3[]? U01;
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
            public float U15;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 5)
                {
                    rw.NodeRef<CGameItemPlacementParam>(ref n.defaultPlacement, ref n.defaultPlacementFile);
                    return;
                }
                rw.Array<Vec3>(ref U01!);
                if (Version >= 1)
                {
                    rw.Single(ref U02);
                    rw.Single(ref U03);
                    rw.Single(ref U04);
                    rw.Single(ref U05);
                    rw.Single(ref U06);
                    rw.Single(ref U07);
                    if (Version >= 2)
                    {
                        rw.Single(ref U08);
                        rw.Single(ref U09);
                        rw.Single(ref U10);
                        rw.Single(ref U11);
                        rw.Single(ref U12);
                        if (Version >= 3)
                        {
                            rw.Single(ref U13);
                            rw.Single(ref U14);
                            if (Version >= 4)
                            {
                                rw.Single(ref U15);
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x2E00201D)]
        public partial class Chunk2E00201D : Chunk<CGameItemModel>
        {
            public override uint Id => 0x2E00201D;

            public short U01;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.Int16(ref U01);
            }
        }

        [Chunk(0x2E00201E)]
        public partial class Chunk2E00201E : Chunk<CGameItemModel>, IVersionable
        {
            public override uint Id => 0x2E00201E;

            public int Version { get; set; }

            public string? U01;
            public int U02;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 2)
                {
                    rw.String(ref n.archetypeRef);
                    if (Version >= 5)
                    {
                        if (n.ArchetypeRef==null||n.ArchetypeRef=="")
                        {
                            rw.NodeRef<CGameItemModel>(ref n.archetypeFid);
                        }
                        if (Version >= 6)
                        {
                            rw.String(ref U01); // SkinDirNameCustom
                            if (Version >= 7)
                            {
                                rw.Int32(ref U02); // -1
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x2E00201F)]
        public partial class Chunk2E00201F : Chunk<CGameItemModel>, IVersionable
        {
            public override uint Id => 0x2E00201F;

            public int Version { get; set; }

            public string? U01;
            public string? U02;
            public int? U03;
            public int? U04;
            public short? U05;
            public Iso4 U06;
            public CMwNod? U07;
            public byte? U08;
            public int? U09;
            public int? U10;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 6)
                {
                    if (Version >= 5)
                    {
                        rw.String(ref U01);
                        rw.String(ref U02);
                        rw.Int32(ref U03);
                    }
                    if (Version >= 4)
                    {
                        rw.Int32(ref U04);
                    }
                    if (Version <= 2)
                    {
                        rw.Int16(ref U05);
                    }
                }
                rw.EnumInt32<EWaypointType>(ref n.waypointType);
                if (Version <= 7)
                {
                    rw.Iso4(ref U06);
                }
                if (Version >= 6)
                {
                    rw.Boolean(ref n.disableLightmap);
                    if (Version >= 9)
                    {
                        if (Version <= 12)
                        {
                            rw.NodeRef<CMwNod>(ref U07);
                        }
                        if (Version >= 11)
                        {
                            rw.Byte(ref U08);
                            if (Version >= 12)
                            {
                                rw.Int32(ref U09);
                                rw.Int32(ref U10);
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x2E002020)]
        public partial class Chunk2E002020 : Chunk<CGameItemModel>, IVersionable
        {
            public override uint Id => 0x2E002020;

            public int Version { get; set; }

            public string? U01;
            public CMwNod? U02;
            public bool U03;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 1)
                {
                    rw.String(ref U01);
                    rw.NodeRef<CMwNod>(ref U02); // CPlugFileImg
                    return;
                }
                rw.String(ref n.iconFid);
                if (Version >= 3)
                {
                    rw.Boolean(ref U03, asByte: true); // ArticlePtr? xD
                }
            }
        }

        [Chunk(0x2E002021)]
        public partial class Chunk2E002021 : Chunk<CGameItemModel>, IVersionable
        {
            public override uint Id => 0x2E002021;

            public int Version { get; set; }


            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<ItemGroupElement>(ref n.itemGroupElements!);
            }
        }

        [Chunk(0x2E002022)]
        public partial class Chunk2E002022 : SkippableChunk<CGameItemModel>, IVersionable
        {
            public override uint Id => 0x2E002022;

            public int Version { get; set; }

            public int U01;
            public string[]? U02;
            public int U03;
            public ushort[]? U04;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.ArrayId(ref U02!);
                rw.Int32(ref U03);
                rw.Array<ushort>(ref U04!);
            }
        }

        [Chunk(0x2E002023)]
        public partial class Chunk2E002023 : Chunk<CGameItemModel>, IVersionable
        {
            public override uint Id => 0x2E002023;

            public int Version { get; set; }

            public byte U01;
            public int U02;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Byte(ref U01);
                rw.Int32(ref U02);
            }
        }

        [Chunk(0x2E002024)]
        public partial class Chunk2E002024 : SkippableChunk<CGameItemModel>, IVersionable
        {
            public override uint Id => 0x2E002024;

            public int Version { get; set; }

            public Vec2[]? U01;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Array<Vec2>(ref U01!);
            }
        }

        [Chunk(0x2E002025)]
        public partial class Chunk2E002025 : SkippableChunk<CGameItemModel>, IVersionable
        {
            public override uint Id => 0x2E002025;

            public int Version { get; set; }

            public bool U01;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x2E002026)]
        public partial class Chunk2E002026 : SkippableChunk<CGameItemModel>, IVersionable
        {
            public override uint Id => 0x2E002026;

            public int Version { get; set; }

            public Vec3[]? U01;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Array<Vec3>(ref U01!);
            }
        }

        [Chunk(0x2E002027)]
        public partial class Chunk2E002027 : SkippableChunk<CGameItemModel>, IVersionable
        {
            public override uint Id => 0x2E002027;

            public int Version { get; set; }

            public float U01;

            public override void ReadWrite(CGameItemModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
            }
        }

        public sealed partial class ItemGroupElement : IReadableWritable
        {

            private Iso4 location;
            public Iso4 Location { get => location; set => location = value; }

            private string? itemRef;
            public string? ItemRef { get => itemRef; set => itemRef = value; }

            private CGameItemModel? item;
            public CGameItemModel? Item { get => item; set => item = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Iso4(ref location);
                rw.String(ref itemRef);
                if (ItemRef==null||ItemRef=="")
                {
                    rw.NodeRef<CGameItemModel>(ref item);
                }
            }
        }

        public enum EDefaultCam
        {
            None,
            Default,
            Free,
            Spectator,
            Behind,
            Close,
            Internal,
            Helico,
            FirstPerson,
            ThirdPerson,
            ThirdPersonTop,
            Iso,
            IsoFocus,
            Dia3,
            Board,
            MonoScreen,
            Rear,
            Debug,
            _1,
            _2,
            _3,
            Alt1,
            Orbital,
            Decals,
            Snap,
        }

        public enum EWaypointType
        {
            Start,
            Finish,
            Checkpoint,
            None,
            StartFinish,
            Dispenser,
        }

        public enum EItemType
        {
            Undefined,
            Ornament,
            PickUp,
            Character,
            Vehicle,
            Spot,
            Cannon,
            Group,
            Decal,
            Turret,
            Wagon,
            Block,
            EntitySpawner,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E002000 => new Chunk2E002000(),
            0x2E002001 => new Chunk2E002001(),
            0x2E002002 => new Chunk2E002002(),
            0x2E002003 => new Chunk2E002003(),
            0x2E002004 => new Chunk2E002004(),
            0x2E002006 => new Chunk2E002006(),
            0x2E002007 => new Chunk2E002007(),
            0x2E002008 => new Chunk2E002008(),
            0x2E002009 => new Chunk2E002009(),
            0x2E00200A => new Chunk2E00200A(),
            0x2E00200B => new Chunk2E00200B(),
            0x2E00200C => new Chunk2E00200C(),
            0x2E00200D => new Chunk2E00200D(),
            0x2E00200E => new Chunk2E00200E(),
            0x2E002010 => new Chunk2E002010(),
            0x2E002011 => new Chunk2E002011(),
            0x2E002012 => new Chunk2E002012(),
            0x2E002013 => new Chunk2E002013(),
            0x2E002014 => new Chunk2E002014(),
            0x2E002015 => new Chunk2E002015(),
            0x2E002019 => new Chunk2E002019(),
            0x2E00201A => new Chunk2E00201A(),
            0x2E00201B => new Chunk2E00201B(),
            0x2E00201C => new Chunk2E00201C(),
            0x2E00201D => new Chunk2E00201D(),
            0x2E00201E => new Chunk2E00201E(),
            0x2E00201F => new Chunk2E00201F(),
            0x2E002020 => new Chunk2E002020(),
            0x2E002021 => new Chunk2E002021(),
            0x2E002022 => new Chunk2E002022(),
            0x2E002023 => new Chunk2E002023(),
            0x2E002024 => new Chunk2E002024(),
            0x2E002025 => new Chunk2E002025(),
            0x2E002026 => new Chunk2E002026(),
            0x2E002027 => new Chunk2E002027(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E00D000)]
    public partial class CGameArmorModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E00D000;

        private int armorMax;
        [AppliedWithChunk<Chunk2E00D000>]
        public int ArmorMax { get => armorMax; set => armorMax = value; }

        private int replenishDelayAfterDamage;
        [AppliedWithChunk<Chunk2E00D000>]
        public int ReplenishDelayAfterDamage { get => replenishDelayAfterDamage; set => replenishDelayAfterDamage = value; }

        [Chunk(0x2E00D000)]
        public partial class Chunk2E00D000 : Chunk<CGameArmorModel>, IVersionable
        {
            public override uint Id => 0x2E00D000;

            public int Version { get; set; }


            public override void ReadWrite(CGameArmorModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.armorMax);
                rw.Int32(ref n.replenishDelayAfterDamage);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E00D000 => new Chunk2E00D000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E006000)]
    public partial class CGameObjectPhyModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E006000;

        [Chunk(0x2E006001)]
        public partial class Chunk2E006001 : Chunk<CGameObjectPhyModel>
        {
            public override uint Id => 0x2E006001;

        }

        [Chunk(0x2E006003)]
        public partial class Chunk2E006003 : Chunk<CGameObjectPhyModel>
        {
            public override uint Id => 0x2E006003;

            public bool U01;

            public override void ReadWrite(CGameObjectPhyModel n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                if (U01)
                {
                    throw new ("");
                }
            }
        }

        public enum EProgram
        {
            None,
            Target,
            Turret,
        }

        public enum EPersistence
        {
            OnPlayerUnspawn,
            OnPlayerRemoved,
            NeverRemove,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E006001 => new Chunk2E006001(),
            0x2E006003 => new Chunk2E006003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E00E000)]
    public partial class CGameSpawnModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E00E000;

        private Iso4 loc;
        [AppliedWithChunk<Chunk2E00E000>]
        public Iso4 Loc { get => loc; set => loc = value; }

        private bool underground;
        [AppliedWithChunk<Chunk2E00E000>]
        public bool Underground { get => underground; set => underground = value; }

        private float torqueX;
        [AppliedWithChunk<Chunk2E00E000>]
        public float TorqueX { get => torqueX; set => torqueX = value; }

        private int torqueDuration;
        [AppliedWithChunk<Chunk2E00E000>]
        public int TorqueDuration { get => torqueDuration; set => torqueDuration = value; }

        private Vec3 defaultGravitySpawn;
        [AppliedWithChunk<Chunk2E00E000>]
        public Vec3 DefaultGravitySpawn { get => defaultGravitySpawn; set => defaultGravitySpawn = value; }

        [Chunk(0x2E00E000)]
        public partial class Chunk2E00E000 : Chunk<CGameSpawnModel>, IVersionable
        {
            public override uint Id => 0x2E00E000;

            public int Version { get; set; }


            public override void ReadWrite(CGameSpawnModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Iso4(ref n.loc);
                rw.Boolean(ref n.underground);
                if (Version >= 1)
                {
                    rw.Single(ref n.torqueX);
                    if (Version >= 2)
                    {
                        rw.Int32(ref n.torqueDuration);
                        if (Version >= 3)
                        {
                            rw.Vec3(ref n.defaultGravitySpawn);
                        }
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E00E000 => new Chunk2E00E000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E026000)]
    public partial class CGameCommonItemEntityModelEdition : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E026000;

        private EItemType itemType;
        [AppliedWithChunk<Chunk2E026000>]
        public EItemType ItemType { get => itemType; set => itemType = value; }

        private CPlugCrystal? meshCrystal;
        [AppliedWithChunk<Chunk2E026000>]
        public CPlugCrystal? MeshCrystal { get => meshCrystal; set => meshCrystal = value; }

        private SpriteParam[]? spriteParams;
        [AppliedWithChunk<Chunk2E026000>]
        public SpriteParam[]? SpriteParams { get => spriteParams; set => spriteParams = value; }

        private float mass;
        [AppliedWithChunk<Chunk2E026000>]
        public float Mass { get => mass; set => mass = value; }

        private string? inventoryName;
        [AppliedWithChunk<Chunk2E026000>]
        public string? InventoryName { get => inventoryName; set => inventoryName = value; }

        private string? inventoryDescription;
        [AppliedWithChunk<Chunk2E026000>]
        public string? InventoryDescription { get => inventoryDescription; set => inventoryDescription = value; }

        private int inventoryItemClass;
        [AppliedWithChunk<Chunk2E026000>]
        public int InventoryItemClass { get => inventoryItemClass; set => inventoryItemClass = value; }

        private int inventoryOccupation;
        [AppliedWithChunk<Chunk2E026000>]
        public int InventoryOccupation { get => inventoryOccupation; set => inventoryOccupation = value; }

        [Chunk(0x2E026000)]
        public partial class Chunk2E026000 : Chunk<CGameCommonItemEntityModelEdition>, IVersionable
        {
            public override uint Id => 0x2E026000;

            public int Version { get; set; }

            public string? U01;
            public CPlugSolid? U02;
            public CPlugFileImg[]? U03;
            public CPlugParticleEmitterModel? U04;
            public CPlugAnimLocSimple? U05;
            public LightBallStateSimple[]? U06;
            public float U07;
            public float U08;
            public float U09;
            public float U10;
            public float U11;
            public float U12;
            public float U13;
            public Iso4 U14;
            public bool U15;
            public CPlugCrystal? U16;
            public bool U17;
            public int? U18;
            public Iso4? U19;
            public int U20;
            public CMwNod? U21;
            public bool U22;

            public override void ReadWrite(CGameCommonItemEntityModelEdition n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.EnumInt32<EItemType>(ref n.itemType);
                rw.NodeRef<CPlugCrystal>(ref n.meshCrystal);
                rw.String(ref U01);
                rw.NodeRef<CPlugSolid>(ref U02); // if U01 is empty probably
                rw.ArrayNodeRef<CPlugFileImg>(ref U03!);
                rw.ArrayReadableWritable<SpriteParam>(ref n.spriteParams!);
                rw.NodeRef<CPlugParticleEmitterModel>(ref U04);
                rw.NodeRef<CPlugAnimLocSimple>(ref U05);
                rw.ArrayReadableWritable<LightBallStateSimple>(ref U06!);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Single(ref U10);
                rw.Single(ref U11);
                rw.Single(ref U12);
                rw.Single(ref U13);
                rw.Iso4(ref U14);
                if (Version >= 3)
                {
                    if (n.ItemType==EItemType.PickUp)
                    {
                        rw.Single(ref n.mass);
                    }
                }
                rw.Boolean(ref U15);
                if (!U15)
                {
                    rw.NodeRef<CPlugCrystal>(ref U16);
                }
                if (n.ItemType!=EItemType.Ornament)
                {
                    throw new ("");
                }
                rw.Boolean(ref U17);
                if (U17)
                {
                    rw.Int32(ref U18);
                    rw.Iso4(ref U19);
                }
                rw.Int32(ref U20);
                if (Version >= 1)
                {
                    rw.String(ref n.inventoryName);
                    rw.String(ref n.inventoryDescription);
                    rw.Int32(ref n.inventoryItemClass);
                    rw.Int32(ref n.inventoryOccupation);
                    if (Version >= 6)
                    {
                        if (Version <= 7)
                        {
                            rw.NodeRef<CMwNod>(ref U21);
                        }
                        if (Version >= 7)
                        {
                            if (n.ItemType==EItemType.PickUp)
                            {
                                rw.Boolean(ref U22);
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x2E026001)]
        public partial class Chunk2E026001 : SkippableChunk<CGameCommonItemEntityModelEdition>
        {
            public override uint Id => 0x2E026001;

            public override bool Ignore => true;

        }

        public sealed partial class LightBallStateSimple : IReadableWritable
        {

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

            private float u06;
            public float U06 { get => u06; set => u06 = value; }

            private float u07;
            public float U07 { get => u07; set => u07 = value; }

            private float u08;
            public float U08 { get => u08; set => u08 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
                rw.Single(ref u06);
                rw.Single(ref u07);
                rw.Single(ref u08);
            }
        }

        public sealed partial class SpriteParam : IReadableWritable
        {

            private Vec3 u01;
            public Vec3 U01 { get => u01; set => u01 = value; }

            private bool u02;
            public bool U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Vec3(ref u01);
                rw.Boolean(ref u02);
                rw.Single(ref u03);
            }
        }

        public enum EItemType
        {
            Undefined,
            Ornament,
            PickUp,
            Character,
            Vehicle,
            Spot,
            Cannon,
            Group,
            Decal,
            Turret,
            Wagon,
            Block,
            EntitySpawner,
            DeprecV,
            Procedural,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E026000 => new Chunk2E026000(),
            0x2E026001 => new Chunk2E026001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E007000)]
    public partial class CGameObjectVisModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E007000;

        private string? soundRefSpawn;
        [AppliedWithChunk<Chunk2E007002>]
        public string? SoundRefSpawn { get => soundRefSpawn; set => soundRefSpawn = value; }

        private string? soundRefUnspawn;
        [AppliedWithChunk<Chunk2E007002>]
        public string? SoundRefUnspawn { get => soundRefUnspawn; set => soundRefUnspawn = value; }

        private string? soundRefGrab;
        [AppliedWithChunk<Chunk2E007002>]
        public string? SoundRefGrab { get => soundRefGrab; set => soundRefGrab = value; }

        private string? soundRefSmashed;
        [AppliedWithChunk<Chunk2E007002>]
        public string? SoundRefSmashed { get => soundRefSmashed; set => soundRefSmashed = value; }

        private string? soundRefPermanent;
        [AppliedWithChunk<Chunk2E007002>]
        public string? SoundRefPermanent { get => soundRefPermanent; set => soundRefPermanent = value; }

        private Iso4 soundLocPermanent;
        [AppliedWithChunk<Chunk2E007002>]
        public Iso4 SoundLocPermanent { get => soundLocPermanent; set => soundLocPermanent = value; }

        [Chunk(0x2E007001)]
        public partial class Chunk2E007001 : Chunk<CGameObjectVisModel>
        {
            public override uint Id => 0x2E007001;

        }

        [Chunk(0x2E007002)]
        public partial class Chunk2E007002 : SkippableChunk<CGameObjectVisModel>, IVersionable
        {
            public override uint Id => 0x2E007002;

            public int Version { get; set; }


            public override void ReadWrite(CGameObjectVisModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref n.soundRefSpawn);
                rw.String(ref n.soundRefUnspawn);
                rw.String(ref n.soundRefGrab);
                rw.String(ref n.soundRefSmashed);
                rw.String(ref n.soundRefPermanent);
                rw.Iso4(ref n.soundLocPermanent);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E007001 => new Chunk2E007001(),
            0x2E007002 => new Chunk2E007002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E00F000)]
    public partial class CGameCaptureZoneModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E00F000;
    }

    [Class(0x2E01D000)]
    public partial class CGameObjectModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E01D000;

        private CGameObjectPhyModel? phy;
        [AppliedWithChunk<Chunk2E01D000>]
        public CGameObjectPhyModel? Phy { get => phy; set => phy = value; }

        private CGameObjectVisModel? vis;
        [AppliedWithChunk<Chunk2E01D000>]
        public CGameObjectVisModel? Vis { get => visFile?.GetNode(ref vis) ?? vis; set => vis = value; }
        private Components.GbxRefTableFile? visFile;
        public Components.GbxRefTableFile? VisFile { get => visFile; set => visFile = value; }
        public CGameObjectVisModel? GetVis(GbxReadSettings settings = default, bool exceptions = false) => visFile?.GetNode(ref vis, settings, exceptions) ?? vis;

        private string? inventoryName;
        [AppliedWithChunk<Chunk2E01D000>]
        public string? InventoryName { get => inventoryName; set => inventoryName = value; }

        private string? inventoryDescription;
        [AppliedWithChunk<Chunk2E01D000>]
        public string? InventoryDescription { get => inventoryDescription; set => inventoryDescription = value; }

        private EGameInventoryItemClass inventoryItemClass;
        [AppliedWithChunk<Chunk2E01D000>]
        public EGameInventoryItemClass InventoryItemClass { get => inventoryItemClass; set => inventoryItemClass = value; }

        private int? inventoryOccupation;
        [AppliedWithChunk<Chunk2E01D000>]
        public int? InventoryOccupation { get => inventoryOccupation; set => inventoryOccupation = value; }

        private CGameObjectModel? slaveHealDome;
        [AppliedWithChunk<Chunk2E01D000>]
        public CGameObjectModel? SlaveHealDome { get => slaveHealDome; set => slaveHealDome = value; }

        private CGameObjectModel? slaveShieldDome;
        [AppliedWithChunk<Chunk2E01D000>]
        public CGameObjectModel? SlaveShieldDome { get => slaveShieldDome; set => slaveShieldDome = value; }

        private string? scriptId;
        [AppliedWithChunk<Chunk2E01D000>]
        public string? ScriptId { get => scriptId; set => scriptId = value; }

        [Chunk(0x2E01D000)]
        public partial class Chunk2E01D000 : Chunk<CGameObjectModel>, IVersionable
        {
            public override uint Id => 0x2E01D000;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameObjectModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CGameObjectPhyModel>(ref n.phy);
                rw.NodeRef<CGameObjectVisModel>(ref n.vis, ref n.visFile);
                if (Version >= 1)
                {
                    rw.Int32(ref U01);
                    rw.String(ref n.inventoryName);
                    rw.String(ref n.inventoryDescription);
                    rw.EnumInt32<EGameInventoryItemClass>(ref n.inventoryItemClass);
                    rw.Int32(ref n.inventoryOccupation);
                    if (Version >= 2)
                    {
                        rw.NodeRef<CGameObjectModel>(ref n.slaveHealDome);
                        if (Version >= 3)
                        {
                            rw.NodeRef<CGameObjectModel>(ref n.slaveShieldDome);
                            if (Version >= 4)
                            {
                                rw.String(ref n.scriptId);
                            }
                        }
                    }
                }
            }
        }

        public enum EGameInventoryItemClass
        {
            Weapon,
            Movement,
            Consumable,
            Armor,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E01D000 => new Chunk2E01D000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E01C000)]
    public partial class CGameVehicleModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E01C000;

        private CPlugVehiclePhyModel? phyModel;
        [AppliedWithChunk<Chunk2E01C000>]
        public CPlugVehiclePhyModel? PhyModel { get => phyModelFile?.GetNode(ref phyModel) ?? phyModel; set => phyModel = value; }
        private Components.GbxRefTableFile? phyModelFile;
        public Components.GbxRefTableFile? PhyModelFile { get => phyModelFile; set => phyModelFile = value; }
        public CPlugVehiclePhyModel? GetPhyModel(GbxReadSettings settings = default, bool exceptions = false) => phyModelFile?.GetNode(ref phyModel, settings, exceptions) ?? phyModel;

        private CPlugVehicleVisModel? visModel;
        [AppliedWithChunk<Chunk2E01C000>]
        public CPlugVehicleVisModel? VisModel { get => visModelFile?.GetNode(ref visModel) ?? visModel; set => visModel = value; }
        private Components.GbxRefTableFile? visModelFile;
        public Components.GbxRefTableFile? VisModelFile { get => visModelFile; set => visModelFile = value; }
        public CPlugVehicleVisModel? GetVisModel(GbxReadSettings settings = default, bool exceptions = false) => visModelFile?.GetNode(ref visModel, settings, exceptions) ?? visModel;

        private ItemOccupantSlotModel[]? itemOccupantSlotModels;
        [AppliedWithChunk<Chunk2E01C000>]
        public ItemOccupantSlotModel[]? ItemOccupantSlotModels { get => itemOccupantSlotModels; set => itemOccupantSlotModels = value; }

        [Chunk(0x2E01C000)]
        public partial class Chunk2E01C000 : Chunk<CGameVehicleModel>, IVersionable
        {
            public override uint Id => 0x2E01C000;

            public int Version { get; set; }

            public CGameObjectModel[]? U01;
            public CMwNod? U02;

            public override void ReadWrite(CGameVehicleModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugVehiclePhyModel>(ref n.phyModel, ref n.phyModelFile);
                rw.NodeRef<CPlugVehicleVisModel>(ref n.visModel, ref n.visModelFile);
                rw.ArrayReadableWritable<ItemOccupantSlotModel>(ref n.itemOccupantSlotModels!);
                if (Version >= 1)
                {
                    rw.ArrayNodeRef<CGameObjectModel>(ref U01!);
                    if (Version == 2)
                    {
                        rw.NodeRef<CMwNod>(ref U02);
                    }
                }
            }
        }

        public sealed partial class ItemOccupantSlotModel : IReadableWritable
        {

            private string? id;
            public string? Id { get => id; set => id = value; }

            private CGameActionModel[]? actions;
            public CGameActionModel[]? Actions { get => actions; set => actions = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref id);
                rw.ArrayNodeRef<CGameActionModel>(ref actions!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E01C000 => new Chunk2E01C000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E009000)]
    public partial class CGameWaypointSpecialProperty : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E009000;

        private int spawn;
        [AppliedWithChunk<Chunk2E009000>]
        public int Spawn { get => spawn; set => spawn = value; }

        private int order;
        [AppliedWithChunk<Chunk2E009000>]
        [AppliedWithChunk<Chunk2E009000>]
        public int Order { get => order; set => order = value; }

        private string? tag;
        [AppliedWithChunk<Chunk2E009000>]
        public string? Tag { get => tag; set => tag = value; }

        [Chunk(0x2E009000)]
        public partial class Chunk2E009000 : Chunk<CGameWaypointSpecialProperty>, IVersionable
        {
            public override uint Id => 0x2E009000;

            public int Version { get; set; }


            public override void ReadWrite(CGameWaypointSpecialProperty n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version == 1)
                {
                    rw.Int32(ref n.spawn);
                    rw.Int32(ref n.order);
                }
                if (Version == 2)
                {
                    rw.String(ref n.tag);
                    rw.Int32(ref n.order);
                }
            }
        }

        [Chunk(0x2E009001)]
        public partial class Chunk2E009001 : SkippableChunk<CGameWaypointSpecialProperty>
        {
            public override uint Id => 0x2E009001;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E009000 => new Chunk2E009000(),
            0x2E009001 => new Chunk2E009001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E00C000)]
    public partial class CGameTeleporterModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E00C000;

        private Iso4 spawnLoc;
        [AppliedWithChunk<Chunk2E00C000>]
        public Iso4 SpawnLoc { get => spawnLoc; set => spawnLoc = value; }

        private CGameSpawnModel? spawn;
        [AppliedWithChunk<Chunk2E00C000>]
        public CGameSpawnModel? Spawn { get => spawn; set => spawn = value; }

        private CPlugSurface? triggerShape;
        [AppliedWithChunk<Chunk2E00C000>]
        public CPlugSurface? TriggerShape { get => triggerShapeFile?.GetNode(ref triggerShape) ?? triggerShape; set => triggerShape = value; }
        private Components.GbxRefTableFile? triggerShapeFile;
        public Components.GbxRefTableFile? TriggerShapeFile { get => triggerShapeFile; set => triggerShapeFile = value; }
        public CPlugSurface? GetTriggerShape(GbxReadSettings settings = default, bool exceptions = false) => triggerShapeFile?.GetNode(ref triggerShape, settings, exceptions) ?? triggerShape;

        private Vec3 centerPos;
        [AppliedWithChunk<Chunk2E00C000>]
        public Vec3 CenterPos { get => centerPos; set => centerPos = value; }

        [Chunk(0x2E00C000)]
        public partial class Chunk2E00C000 : Chunk<CGameTeleporterModel>, IVersionable
        {
            public override uint Id => 0x2E00C000;

            public int Version { get; set; }


            public override void ReadWrite(CGameTeleporterModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version == 0)
                {
                    rw.Iso4(ref n.spawnLoc);
                }
                if (Version >= 1)
                {
                    rw.NodeRef<CGameSpawnModel>(ref n.spawn);
                }
                rw.NodeRef<CPlugSurface>(ref n.triggerShape, ref n.triggerShapeFile);
                if (Version >= 2)
                {
                    rw.Vec3(ref n.centerPos);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E00C000 => new Chunk2E00C000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E010000)]
    public partial class CGameTurbineModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E010000;

        private Iso4 loc;
        [AppliedWithChunk<Chunk2E010000>]
        public Iso4 Loc { get => loc; set => loc = value; }

        private float silencerBubble_RadiusMute;
        [AppliedWithChunk<Chunk2E010000>]
        public float SilencerBubble_RadiusMute { get => silencerBubble_RadiusMute; set => silencerBubble_RadiusMute = value; }

        private float silencerBubble_RadiusFade;
        [AppliedWithChunk<Chunk2E010000>]
        public float SilencerBubble_RadiusFade { get => silencerBubble_RadiusFade; set => silencerBubble_RadiusFade = value; }

        private bool silencerBubble_OnlyPlayerSounds;
        [AppliedWithChunk<Chunk2E010000>]
        public bool SilencerBubble_OnlyPlayerSounds { get => silencerBubble_OnlyPlayerSounds; set => silencerBubble_OnlyPlayerSounds = value; }

        [Chunk(0x2E010000)]
        public partial class Chunk2E010000 : Chunk<CGameTurbineModel>, IVersionable
        {
            public override uint Id => 0x2E010000;

            public int Version { get; set; }


            public override void ReadWrite(CGameTurbineModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Iso4(ref n.loc);
                rw.Single(ref n.silencerBubble_RadiusMute);
                rw.Single(ref n.silencerBubble_RadiusFade);
                rw.Boolean(ref n.silencerBubble_OnlyPlayerSounds);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E010000 => new Chunk2E010000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x2E02A000)]
    public partial class CGameObjectPhyCompoundModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E02A000;
    }

    [Class(0x2E00B000)]
    public partial class CGameGateModel : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x2E00B000;

        private CGameArmorModel? armor;
        [AppliedWithChunk<Chunk2E00B000>]
        public CGameArmorModel? Armor { get => armorFile?.GetNode(ref armor) ?? armor; set => armor = value; }
        private Components.GbxRefTableFile? armorFile;
        public Components.GbxRefTableFile? ArmorFile { get => armorFile; set => armorFile = value; }
        public CGameArmorModel? GetArmor(GbxReadSettings settings = default, bool exceptions = false) => armorFile?.GetNode(ref armor, settings, exceptions) ?? armor;

        private CPlugSurface? shape;
        [AppliedWithChunk<Chunk2E00B000>]
        public CPlugSurface? Shape { get => shapeFile?.GetNode(ref shape) ?? shape; set => shape = value; }
        private Components.GbxRefTableFile? shapeFile;
        public Components.GbxRefTableFile? ShapeFile { get => shapeFile; set => shapeFile = value; }
        public CPlugSurface? GetShape(GbxReadSettings settings = default, bool exceptions = false) => shapeFile?.GetNode(ref shape, settings, exceptions) ?? shape;

        private CPlugSound? gateOpenSound;
        [AppliedWithChunk<Chunk2E00B001>]
        public CPlugSound? GateOpenSound { get => gateOpenSoundFile?.GetNode(ref gateOpenSound) ?? gateOpenSound; set => gateOpenSound = value; }
        private Components.GbxRefTableFile? gateOpenSoundFile;
        public Components.GbxRefTableFile? GateOpenSoundFile { get => gateOpenSoundFile; set => gateOpenSoundFile = value; }
        public CPlugSound? GetGateOpenSound(GbxReadSettings settings = default, bool exceptions = false) => gateOpenSoundFile?.GetNode(ref gateOpenSound, settings, exceptions) ?? gateOpenSound;

        private CPlugSound? gateCloseSound;
        [AppliedWithChunk<Chunk2E00B001>]
        public CPlugSound? GateCloseSound { get => gateCloseSoundFile?.GetNode(ref gateCloseSound) ?? gateCloseSound; set => gateCloseSound = value; }
        private Components.GbxRefTableFile? gateCloseSoundFile;
        public Components.GbxRefTableFile? GateCloseSoundFile { get => gateCloseSoundFile; set => gateCloseSoundFile = value; }
        public CPlugSound? GetGateCloseSound(GbxReadSettings settings = default, bool exceptions = false) => gateCloseSoundFile?.GetNode(ref gateCloseSound, settings, exceptions) ?? gateCloseSound;

        private CPlugSound? gateSound;
        [AppliedWithChunk<Chunk2E00B001>]
        public CPlugSound? GateSound { get => gateSoundFile?.GetNode(ref gateSound) ?? gateSound; set => gateSound = value; }
        private Components.GbxRefTableFile? gateSoundFile;
        public Components.GbxRefTableFile? GateSoundFile { get => gateSoundFile; set => gateSoundFile = value; }
        public CPlugSound? GetGateSound(GbxReadSettings settings = default, bool exceptions = false) => gateSoundFile?.GetNode(ref gateSound, settings, exceptions) ?? gateSound;

        [Chunk(0x2E00B000)]
        public partial class Chunk2E00B000 : Chunk<CGameGateModel>, IVersionable
        {
            public override uint Id => 0x2E00B000;

            public int Version { get; set; }


            public override void ReadWrite(CGameGateModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CGameArmorModel>(ref n.armor, ref n.armorFile);
                rw.NodeRef<CPlugSurface>(ref n.shape, ref n.shapeFile);
            }
        }

        [Chunk(0x2E00B001)]
        public partial class Chunk2E00B001 : Chunk<CGameGateModel>, IVersionable
        {
            public override uint Id => 0x2E00B001;

            public int Version { get; set; }


            public override void ReadWrite(CGameGateModel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugSound>(ref n.gateOpenSound, ref n.gateOpenSoundFile);
                rw.NodeRef<CPlugSound>(ref n.gateCloseSound, ref n.gateCloseSoundFile);
                if (Version >= 1)
                {
                    rw.NodeRef<CPlugSound>(ref n.gateSound, ref n.gateSoundFile);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2E00B000 => new Chunk2E00B000(),
            0x2E00B001 => new Chunk2E00B001(),
            _ => base.NewChunk(chunkId),
        };
    }

}
