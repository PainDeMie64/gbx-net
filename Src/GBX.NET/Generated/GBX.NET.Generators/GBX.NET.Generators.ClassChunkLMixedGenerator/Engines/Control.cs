namespace GBX.NET.Engines.Control
{
    [Class(0x0700F000)]
    public partial class CControlList : CControlContainer, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0700F000;

        [Chunk(0x0700F007)]
        public partial class Chunk0700F007 : Chunk<CControlList>
        {
            public override uint Id => 0x0700F007;

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;
            public int U07;
            public Unknown[]? U08;

            public override void ReadWrite(CControlList n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
                rw.Int32(ref U07);
                rw.ArrayReadableWritable<Unknown>(ref U08!);
            }
        }

        [Chunk(0x0700F00A)]
        public partial class Chunk0700F00A : Chunk<CControlList>
        {
            public override uint Id => 0x0700F00A;

            public float U01;
            public float U02;
            public float U03;
            public int U04;
            public bool U05;
            public string? U06;
            public CMwNod? U07;
            public float U08;
            public float U09;
            public bool U10;

            public override void ReadWrite(CControlList n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Int32(ref U04);
                rw.Boolean(ref U05);
                rw.Id(ref U06);
                if (U06==null||U06=="")
                {
                    rw.NodeRef<CMwNod>(ref U07);
                }
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Boolean(ref U10);
            }
        }

        public sealed partial class Unknown : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private CMwNod? u03;
            public CMwNod? U03 { get => u03; set => u03 = value; }

            private string? u04;
            public string? U04 { get => u04; set => u04 = value; }

            private bool u05;
            public bool U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref u01);
                rw.Single(ref u02);
                rw.NodeRef<CMwNod>(ref u03);
                rw.Id(ref u04);
                rw.Boolean(ref u05);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0700F007 => new Chunk0700F007(),
            0x0700F00A => new Chunk0700F00A(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x07002000)]
    public partial class CControlContainer : CControlBase, IClass
    {
        [Hexadecimal] public static new uint Id => 0x07002000;

        private bool acceptOwnControls;
        [AppliedWithChunk<Chunk07002005>]
        public bool AcceptOwnControls { get => acceptOwnControls; set => acceptOwnControls = value; }

        private bool useScript;
        [AppliedWithChunk<Chunk07002005>]
        public bool UseScript { get => useScript; set => useScript = value; }

        [Chunk(0x07002005)]
        public partial class Chunk07002005 : Chunk<CControlContainer>
        {
            public override uint Id => 0x07002005;

            public int U01;
            public int U02;
            public int U03;

            public override void ReadWrite(CControlContainer n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.acceptOwnControls);
                rw.Boolean(ref n.useScript);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x07002005 => new Chunk07002005(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x07001000)]
    public partial class CControlBase : CSceneToy, IClass
    {
        [Hexadecimal] public static new uint Id => 0x07001000;

        private string? stackText;
        [AppliedWithChunk<Chunk0700100C>]
        public string? StackText { get => stackText; set => stackText = value; }

        private CControlLayout? layout;
        [AppliedWithChunk<Chunk0700100E>]
        public CControlLayout? Layout { get => layout; set => layout = value; }

        [Chunk(0x0700100C)]
        public partial class Chunk0700100C : Chunk<CControlBase>
        {
            public override uint Id => 0x0700100C;

            public int U01;
            public int U02;
            public int U03;
            public int U04;

            public override void ReadWrite(CControlBase n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.String(ref n.stackText);
            }
        }

        [Chunk(0x0700100E)]
        public partial class Chunk0700100E : Chunk<CControlBase>
        {
            public override uint Id => 0x0700100E;

            public BoxAligned U01;
            public int U02;
            public int U03;

            public override void ReadWrite(CControlBase n, GbxReaderWriter rw)
            {
                rw.BoxAligned(ref U01);
                rw.NodeRef<CControlLayout>(ref n.layout);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
            }
        }

        [Chunk(0x0700100F)]
        public partial class Chunk0700100F : Chunk<CControlBase>
        {
            public override uint Id => 0x0700100F;

            public string? U01;

            public override void ReadWrite(CControlBase n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
            }
        }

        [Chunk(0x07001010)]
        public partial class Chunk07001010 : Chunk<CControlBase>
        {
            public override uint Id => 0x07001010;

            public CMwNod? U01;
            public int? U02;

            public override void ReadWrite(CControlBase n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
                if (U01==null)
                {
                    rw.Int32(ref U02);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0700100C => new Chunk0700100C(),
            0x0700100E => new Chunk0700100E(),
            0x0700100F => new Chunk0700100F(),
            0x07001010 => new Chunk07001010(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x07010000)]
    public partial class CControlEffectSimi : CControlEffect, IClass
    {
        [Hexadecimal] public static new uint Id => 0x07010000;

        private List<Key>? keys;
        [AppliedWithChunk<Chunk07010001>]
        [AppliedWithChunk<Chunk07010002>]
        [AppliedWithChunk<Chunk07010004>]
        [AppliedWithChunk<Chunk07010005>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        private bool centered;
        [AppliedWithChunk<Chunk07010001>]
        [AppliedWithChunk<Chunk07010002>]
        [AppliedWithChunk<Chunk07010004>]
        [AppliedWithChunk<Chunk07010005>]
        public bool Centered { get => centered; set => centered = value; }

        private EColorBlendMode colorBlendMode;
        [AppliedWithChunk<Chunk07010004>]
        [AppliedWithChunk<Chunk07010005>]
        public EColorBlendMode ColorBlendMode { get => colorBlendMode; set => colorBlendMode = value; }

        private bool isContinousEffect;
        [AppliedWithChunk<Chunk07010004>]
        [AppliedWithChunk<Chunk07010005>]
        public bool IsContinousEffect { get => isContinousEffect; set => isContinousEffect = value; }

        private bool isInterpolated;
        [AppliedWithChunk<Chunk07010005>]
        public bool IsInterpolated { get => isInterpolated; set => isInterpolated = value; }

        [Chunk(0x07010001)]
        public partial class Chunk07010001 : Chunk<CControlEffectSimi>
        {
            public override uint Id => 0x07010001;


            public override void ReadWrite(CControlEffectSimi n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 1);
                rw.Boolean(ref n.centered);
            }
        }

        [Chunk(0x07010002)]
        public partial class Chunk07010002 : Chunk<CControlEffectSimi>
        {
            public override uint Id => 0x07010002;


            public override void ReadWrite(CControlEffectSimi n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 2);
                rw.Boolean(ref n.centered);
            }
        }

        [Chunk(0x07010004)]
        public partial class Chunk07010004 : Chunk<CControlEffectSimi>
        {
            public override uint Id => 0x07010004;


            public override void ReadWrite(CControlEffectSimi n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 4);
                rw.Boolean(ref n.centered);
                rw.EnumInt32<EColorBlendMode>(ref n.colorBlendMode);
                rw.Boolean(ref n.isContinousEffect);
            }
        }

        [Chunk(0x07010005)]
        public partial class Chunk07010005 : Chunk<CControlEffectSimi>
        {
            public override uint Id => 0x07010005;


            public override void ReadWrite(CControlEffectSimi n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 5);
                rw.Boolean(ref n.centered);
                rw.EnumInt32<EColorBlendMode>(ref n.colorBlendMode);
                rw.Boolean(ref n.isContinousEffect);
                rw.Boolean(ref n.isInterpolated);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private Vec2 position;
            public Vec2 Position { get => position; set => position = value; }

            private float rotation;
            public float Rotation { get => rotation; set => rotation = value; }

            private Vec2 scale;
            public Vec2 Scale { get => scale; set => scale = value; }

            private float opacity = 1;
            public float Opacity { get => opacity; set => opacity = value; }

            private float depth = 0.5f;
            public float Depth { get => depth; set => depth = value; }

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
                rw.TimeSingle(ref time);
                rw.Vec2(ref position);
                rw.Single(ref rotation);
                rw.Vec2(ref scale);
                if (v >= 1)
                {
                    rw.Single(ref opacity);
                    if (v >= 2)
                    {
                        rw.Single(ref depth);
                        if (v >= 3)
                        {
                            rw.Single(ref u01);
                            rw.Single(ref u02);
                            rw.Single(ref u03);
                            rw.Single(ref u04);
                        }
                    }
                }
            }
        }

        public enum EColorBlendMode
        {
            Set,
            Mult,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x07010001 => new Chunk07010001(),
            0x07010002 => new Chunk07010002(),
            0x07010004 => new Chunk07010004(),
            0x07010005 => new Chunk07010005(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x07005000)]
    public abstract partial class CControlEffect : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x07005000;
    }

    [Class(0x0700C000)]
    public partial class CControlLayout : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0700C000;
    }

}
