namespace GBX.NET.Engines.Script
{
    [Class(0x11002000)]
    public partial class CScriptTraitsMetadata : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x11002000;

        [Chunk(0x11001000)]
        public partial class Chunk11001000 : Chunk11002000
        {
            public override uint Id => 0x11001000;

        }

        [Chunk(0x11002000)]
        public partial class Chunk11002000 : Chunk<CScriptTraitsMetadata>
        {
            public override uint Id => 0x11002000;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x11001000 => new Chunk11001000(),
            0x11002000 => new Chunk11002000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x11001000)]
    public partial class CScriptTraitsPersistent : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x11001000;

        [Chunk(0x11001000)]
        public partial class Chunk11001000 : Chunk<CScriptTraitsPersistent>
        {
            public override uint Id => 0x11001000;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x11001000 => new Chunk11001000(),
            _ => base.NewChunk(chunkId),
        };
    }

}
