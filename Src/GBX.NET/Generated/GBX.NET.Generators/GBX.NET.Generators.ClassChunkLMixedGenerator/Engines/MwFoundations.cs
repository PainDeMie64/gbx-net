namespace GBX.NET.Engines.MwFoundations
{
    [Class(0x01026000)]
    public partial class CMwRefBuffer : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x01026000;

        private uint nodClassId;
        [AppliedWithChunk<Chunk01026000>]
        public uint NodClassId { get => nodClassId; set => nodClassId = value; }

        private bool useAddRefRelease;
        [AppliedWithChunk<Chunk01026000>]
        public bool UseAddRefRelease { get => useAddRefRelease; set => useAddRefRelease = value; }

        private External<CMwNod>[]? nods;
        [AppliedWithChunk<Chunk01026000>]
        public External<CMwNod>[]? Nods { get => nods; set => nods = value; }

        private string? bufferId;
        [AppliedWithChunk<Chunk01026001>]
        public string? BufferId { get => bufferId; set => bufferId = value; }

        [Chunk(0x01026000)]
        public partial class Chunk01026000 : Chunk<CMwRefBuffer>
        {
            public override uint Id => 0x01026000;


            public override void ReadWrite(CMwRefBuffer n, GbxReaderWriter rw)
            {
                rw.UInt32(ref n.nodClassId);
                rw.Boolean(ref n.useAddRefRelease);
                rw.ArrayNodeRef_deprec<CMwNod>(ref n.nods!);
            }
        }

        [Chunk(0x01026001)]
        public partial class Chunk01026001 : Chunk<CMwRefBuffer>
        {
            public override uint Id => 0x01026001;


            public override void ReadWrite(CMwRefBuffer n, GbxReaderWriter rw)
            {
                rw.Id(ref n.bufferId);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x01026000 => new Chunk01026000(),
            0x01026001 => new Chunk01026001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x01005000)]
    public abstract partial class CMwCmd : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x01005000;
    }

    [Class(0x01032000)]
    public partial class CMwCmdAffectIdent : CMwCmdInst, IClass
    {
        [Hexadecimal] public static new uint Id => 0x01032000;

        private CMwCmdExp? value;
        [AppliedWithChunk<Chunk01032000>]
        public CMwCmdExp? Value { get => value; set => value = value; }

        [Chunk(0x01032000)]
        public partial class Chunk01032000 : Chunk<CMwCmdAffectIdent>
        {
            public override uint Id => 0x01032000;

            public string? U01;
            public bool U02;

            public override void ReadWrite(CMwCmdAffectIdent n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
                rw.NodeRef<CMwCmdExp>(ref n.value);
                rw.Boolean(ref U02);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x01032000 => new Chunk01032000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x01031000)]
    public partial class CMwCmdInst : CMwCmdScript, IClass
    {
        [Hexadecimal] public static new uint Id => 0x01031000;
    }

    [Class(0x01072000)]
    public partial class CMwCmdAffectIdentClass : CMwCmdAffectIdent, IClass
    {
        [Hexadecimal] public static new uint Id => 0x01072000;
    }

    [Class(0x01058000)]
    public partial class CMwCmdExpClassParam : CMwCmdExpClass, IClass
    {
        [Hexadecimal] public static new uint Id => 0x01058000;

        [Chunk(0x01058001)]
        public partial class Chunk01058001 : Chunk<CMwCmdExpClassParam>
        {
            public override uint Id => 0x01058001;

            public override bool Ignore => true;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x01058001 => new Chunk01058001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x01067000)]
    public partial class CMwCmdBlockMain : CMwCmdBlock, IClass
    {
        [Hexadecimal] public static new uint Id => 0x01067000;
    }

    [Class(0x01038000)]
    public partial class CMwCmdExp : CMwCmdScript, IClass
    {
        [Hexadecimal] public static new uint Id => 0x01038000;
    }

    [Class(0x01052000)]
    public partial class CMwCmdScript : CMwCmd, IClass
    {
        [Hexadecimal] public static new uint Id => 0x01052000;
    }

    [Class(0x01056000)]
    public partial class CMwCmdExpClass : CMwCmdExp, IClass
    {
        [Hexadecimal] public static new uint Id => 0x01056000;

        [Chunk(0x01056000)]
        public partial class Chunk01056000 : Chunk<CMwCmdExpClass>
        {
            public override uint Id => 0x01056000;

            public int U01;

            public override void ReadWrite(CMwCmdExpClass n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x01056000 => new Chunk01056000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x01093000)]
    public partial class CMwCmdContainer : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x01093000;
    }

    public partial class CMwNod
    {
        [Hexadecimal] public static new uint Id => 0x01001000;

        [Chunk(0x01001000)]
        public partial class Chunk01001000 : Chunk<CMwNod>
        {
            public override uint Id => 0x01001000;

            public string? U01;

            public override void ReadWrite(CMwNod n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
            }
        }
    }

    [Class(0x01030000)]
    public partial class CMwCmdBlock : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x01030000;

        private CMwCmdScript[]? cmds;
        [AppliedWithChunk<Chunk01030004>]
        public CMwCmdScript[]? Cmds { get => cmds; set => cmds = value; }

        [Chunk(0x01030004)]
        public partial class Chunk01030004 : Chunk<CMwCmdBlock>
        {
            public override uint Id => 0x01030004;


            public override void ReadWrite(CMwCmdBlock n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef<CMwCmdScript>(ref n.cmds!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x01030004 => new Chunk01030004(),
            _ => base.NewChunk(chunkId),
        };
    }

}
