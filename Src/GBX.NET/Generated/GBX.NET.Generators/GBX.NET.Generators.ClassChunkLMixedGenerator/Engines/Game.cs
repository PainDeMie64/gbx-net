namespace GBX.NET.Engines.Game
{
    [Class(0x03121000)]
    public partial class CGameCtnSolidDecals : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03121000;

        private string? name;
        [AppliedWithChunk<Chunk03121002>]
        public string? Name { get => name; set => name = value; }

        private string? typeId;
        [AppliedWithChunk<Chunk03121003>]
        public string? TypeId { get => typeId; set => typeId = value; }

        private int typeIntensity;
        [AppliedWithChunk<Chunk03121003>]
        public int TypeIntensity { get => typeIntensity; set => typeIntensity = value; }

        private int decalFrequency;
        [AppliedWithChunk<Chunk03121004>]
        public int DecalFrequency { get => decalFrequency; set => decalFrequency = value; }

        [Chunk(0x03121001)]
        public partial class Chunk03121001 : Chunk<CGameCtnSolidDecals>
        {
            public override uint Id => 0x03121001;

            public int U01;
            public byte[]? U02;

            public override void ReadWrite(CGameCtnSolidDecals n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Data(ref U02);
            }
        }

        [Chunk(0x03121002)]
        public partial class Chunk03121002 : Chunk<CGameCtnSolidDecals>
        {
            public override uint Id => 0x03121002;


            public override void ReadWrite(CGameCtnSolidDecals n, GbxReaderWriter rw)
            {
                rw.String(ref n.name);
            }
        }

        [Chunk(0x03121003)]
        public partial class Chunk03121003 : Chunk<CGameCtnSolidDecals>
        {
            public override uint Id => 0x03121003;


            public override void ReadWrite(CGameCtnSolidDecals n, GbxReaderWriter rw)
            {
                rw.Id(ref n.typeId);
                rw.Int32(ref n.typeIntensity);
            }
        }

        [Chunk(0x03121004)]
        public partial class Chunk03121004 : Chunk<CGameCtnSolidDecals>
        {
            public override uint Id => 0x03121004;


            public override void ReadWrite(CGameCtnSolidDecals n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.decalFrequency);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03121001 => new Chunk03121001(),
            0x03121002 => new Chunk03121002(),
            0x03121003 => new Chunk03121003(),
            0x03121004 => new Chunk03121004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0335B000)]
    public partial class CGameCtnBlockInfoClipHorizontal : CGameCtnBlockInfoClip, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0335B000;

        private string? horizontalClipGroupId;
        [AppliedWithChunk<Chunk0335B000>]
        public string? HorizontalClipGroupId { get => horizontalClipGroupId; set => horizontalClipGroupId = value; }

        [Chunk(0x0335B000)]
        public partial class Chunk0335B000 : Chunk<CGameCtnBlockInfoClipHorizontal>, IVersionable
        {
            public override uint Id => 0x0335B000;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnBlockInfoClipHorizontal n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Id(ref n.horizontalClipGroupId);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0335B000 => new Chunk0335B000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03139000)]
    public partial class CGameCtnMediaBlockFxCameraMap : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x03139000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk03139000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk03139000>]
        public TimeSingle End { get => end; set => end = value; }

        [Chunk(0x03139000)]
        public partial class Chunk03139000 : Chunk<CGameCtnMediaBlockFxCameraMap>
        {
            public override uint Id => 0x03139000;


            public override void ReadWrite(CGameCtnMediaBlockFxCameraMap n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
            }
        }

        [Chunk(0x03139001)]
        public partial class Chunk03139001 : Chunk<CGameCtnMediaBlockFxCameraMap>
        {
            public override uint Id => 0x03139001;

            public float U01;
            public int U02;
            public float U03;
            public float U04;
            public float U05;
            public int U06;
            public float U07;
            public float U08;
            public float U09;
            public int U10;
            public float U11;
            public float U12;
            public byte U13;
            public int U14;
            public int U15;
            public int U16;
            public PackDesc? U17;

            public override void ReadWrite(CGameCtnMediaBlockFxCameraMap n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Int32(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Int32(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Int32(ref U10);
                rw.Single(ref U11);
                rw.Single(ref U12);
                rw.Byte(ref U13);
                rw.Int32(ref U14);
                rw.Int32(ref U15);
                rw.Int32(ref U16);
                rw.PackDesc(ref U17);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03139000 => new Chunk03139000(),
            0x03139001 => new Chunk03139001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03140000)]
    public partial class CGamePlayerProfileChunk_PackagesInfos : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03140000;

        private PackageInfo[]? packagesInfos;
        [AppliedWithChunk<Chunk03140000>]
        public PackageInfo[]? PackagesInfos { get => packagesInfos; set => packagesInfos = value; }

        [Chunk(0x03140000)]
        public partial class Chunk03140000 : SkippableChunk<CGamePlayerProfileChunk_PackagesInfos>, IVersionable
        {
            public override uint Id => 0x03140000;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_PackagesInfos n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<PackageInfo>(ref n.packagesInfos!);
            }
        }

        public sealed partial class PackageInfo : IReadableWritable
        {

            private byte[]? checksum;
            public byte[]? Checksum { get => checksum; set => checksum = value; }

            private string? key;
            public string? Key { get => key; set => key = value; }

            private DateTimeOffset? startTimestamp;
            public DateTimeOffset? StartTimestamp { get => startTimestamp; set => startTimestamp = value; }

            private DateTimeOffset? endTimestamp;
            public DateTimeOffset? EndTimestamp { get => endTimestamp; set => endTimestamp = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Data(ref checksum!, 32);
                rw.String(ref key);
                rw.UnixTime(ref startTimestamp);
                rw.UnixTime(ref endTimestamp);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03140000 => new Chunk03140000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03055000)]
    public partial class CGameCtnBlockInfoPylon : CGameCtnBlockInfo, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03055000;

        private float pylonOffset;
        [AppliedWithChunk<Chunk03055002>]
        public float PylonOffset { get => pylonOffset; set => pylonOffset = value; }

        private EPylonAmount pylonAmount;
        [AppliedWithChunk<Chunk03055002>]
        public EPylonAmount PylonAmount { get => pylonAmount; set => pylonAmount = value; }

        private EPylonPlacement pylonPlacement;
        [AppliedWithChunk<Chunk03055002>]
        public EPylonPlacement PylonPlacement { get => pylonPlacement; set => pylonPlacement = value; }

        private int blockHeightOffset;
        [AppliedWithChunk<Chunk03055002>]
        public int BlockHeightOffset { get => blockHeightOffset; set => blockHeightOffset = value; }

        [Chunk(0x03055000)]
        public partial class Chunk03055000 : Chunk<CGameCtnBlockInfoPylon>
        {
            public override uint Id => 0x03055000;

            public CMwNod? U01;
            public CMwNod? U02;
            public CMwNod? U03;

            public override void ReadWrite(CGameCtnBlockInfoPylon n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
                rw.NodeRef<CMwNod>(ref U02);
                rw.NodeRef<CMwNod>(ref U03);
            }
        }

        [Chunk(0x03055002)]
        public partial class Chunk03055002 : Chunk<CGameCtnBlockInfoPylon>
        {
            public override uint Id => 0x03055002;


            public override void ReadWrite(CGameCtnBlockInfoPylon n, GbxReaderWriter rw)
            {
                rw.Single(ref n.pylonOffset);
                rw.EnumInt32<EPylonAmount>(ref n.pylonAmount);
                rw.EnumInt32<EPylonPlacement>(ref n.pylonPlacement);
                rw.Int32(ref n.blockHeightOffset);
            }
        }

        public enum EPylonAmount
        {
            PylonsX4,
            PylonsX8,
        }

        public enum EPylonPlacement
        {
            SustainRoadCore,
            SustainRoadExterior,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03055000 => new Chunk03055000(),
            0x03055002 => new Chunk03055002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0312E000)]
    public partial class CGamePlayerProfileChunk_InterfaceSettings : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0312E000;

        private string? menuLeagueFilter;
        [AppliedWithChunk<Chunk0312E000>]
        public string? MenuLeagueFilter { get => menuLeagueFilter; set => menuLeagueFilter = value; }

        private SCampaignSettings[]? campaignSettings;
        [AppliedWithChunk<Chunk0312E004>]
        public SCampaignSettings[]? CampaignSettings { get => campaignSettings; set => campaignSettings = value; }

        [Chunk(0x0312E000)]
        public partial class Chunk0312E000 : SkippableChunk<CGamePlayerProfileChunk_InterfaceSettings>, IVersionable
        {
            public override uint Id => 0x0312E000;

            public int Version { get; set; }

            public byte U01;
            public byte U02;

            public override void ReadWrite(CGamePlayerProfileChunk_InterfaceSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref n.menuLeagueFilter);
                rw.Byte(ref U01);
                rw.Byte(ref U02);
            }
        }

        [Chunk(0x0312E002)]
        public partial class Chunk0312E002 : SkippableChunk<CGamePlayerProfileChunk_InterfaceSettings>, IVersionable
        {
            public override uint Id => 0x0312E002;

            public int Version { get; set; }

            public int U01;
            public Pair[]? U02;

            public override void ReadWrite(CGamePlayerProfileChunk_InterfaceSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.ArrayReadableWritable<Pair>(ref U02!);
            }
        }

        [Chunk(0x0312E003)]
        public partial class Chunk0312E003 : SkippableChunk<CGamePlayerProfileChunk_InterfaceSettings>, IVersionable
        {
            public override uint Id => 0x0312E003;

            public int Version { get; set; }

            public Vec3 U01;
            public Vec3 U02;
            public Vec3 U03;
            public Vec3 U04;
            public Vec3 U05;

            public override void ReadWrite(CGamePlayerProfileChunk_InterfaceSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Vec3(ref U01);
                rw.Vec3(ref U02);
                rw.Vec3(ref U03);
                rw.Vec3(ref U04);
                rw.Vec3(ref U05);
            }
        }

        [Chunk(0x0312E004)]
        public partial class Chunk0312E004 : SkippableChunk<CGamePlayerProfileChunk_InterfaceSettings>, IVersionable
        {
            public override uint Id => 0x0312E004;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_InterfaceSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<SCampaignSettings>(ref n.campaignSettings!);
            }
        }

        [Chunk(0x0312E005)]
        public partial class Chunk0312E005 : SkippableChunk<CGamePlayerProfileChunk_InterfaceSettings>, IVersionable
        {
            public override uint Id => 0x0312E005;

            public int Version { get; set; }

            public string? U01;
            public string? U02;
            public string? U03;
            public string? U04;
            public string? U05;
            public string? U06;

            public override void ReadWrite(CGamePlayerProfileChunk_InterfaceSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
                rw.String(ref U02);
                rw.String(ref U03);
                rw.String(ref U04);
                rw.String(ref U05);
                rw.String(ref U06);
            }
        }

        [Chunk(0x0312E006)]
        public partial class Chunk0312E006 : SkippableChunk<CGamePlayerProfileChunk_InterfaceSettings>, IVersionable
        {
            public override uint Id => 0x0312E006;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public Unknown[]? U03;
            public bool U04;

            public override void ReadWrite(CGamePlayerProfileChunk_InterfaceSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.ArrayReadableWritable<Unknown>(ref U03!, version: U02);
                rw.Boolean(ref U04);
            }
        }

        public sealed partial class Unknown : IReadableWritable
        {

            private Ident? u01;
            public Ident? U01 { get => u01; set => u01 = value; }

            private byte[]? u02;
            public byte[]? U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private string? u04;
            public string? U04 { get => u04; set => u04 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Ident(ref u01);
                if (v == 0)
                {
                    rw.Data(ref u02);
                }
                rw.Int32(ref u03);
                rw.String(ref u04);
            }
        }

        public sealed partial class Pair : IReadableWritable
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

        public sealed partial class SCampaignSettings : IReadableWritable
        {

            private byte u01;
            public byte U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private SSoloChallengesCurrentPage[]? soloChallengesCurrentPages;
            public SSoloChallengesCurrentPage[]? SoloChallengesCurrentPages { get => soloChallengesCurrentPages; set => soloChallengesCurrentPages = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Byte(ref u01);
                rw.Id(ref u02);
                rw.Int32(ref u03);
                rw.ArrayReadableWritable<SSoloChallengesCurrentPage>(ref soloChallengesCurrentPages!);
            }
        }

        public sealed partial class SSoloChallengesCurrentPage : IReadableWritable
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
            0x0312E000 => new Chunk0312E000(),
            0x0312E002 => new Chunk0312E002(),
            0x0312E003 => new Chunk0312E003(),
            0x0312E004 => new Chunk0312E004(),
            0x0312E005 => new Chunk0312E005(),
            0x0312E006 => new Chunk0312E006(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03008000)]
    public partial class CGameNod : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03008000;

        private string? name;
        [AppliedWithChunk<Chunk03008000>]
        public string? Name { get => name; set => name = value; }

        [Chunk(0x03008000)]
        public partial class Chunk03008000 : Chunk<CGameNod>
        {
            public override uint Id => 0x03008000;


            public override void ReadWrite(CGameNod n, GbxReaderWriter rw)
            {
                rw.Id(ref n.name);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03008000 => new Chunk03008000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03294000)]
    public partial class CGameCtnMediaBlockTurret : CGameCtnMediaBlock, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03294000;

        private CPlugDataTape? dataTape;
        [AppliedWithChunk<Chunk03294000>]
        public CPlugDataTape? DataTape { get => dataTape; set => dataTape = value; }

        [Chunk(0x03294000)]
        public partial class Chunk03294000 : Chunk<CGameCtnMediaBlockTurret>, IVersionable
        {
            public override uint Id => 0x03294000;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockTurret n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugDataTape>(ref n.dataTape);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03294000 => new Chunk03294000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0301B000)]
    public partial class CGameCtnCollectorList : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0301B000;

        private List<SCollectorStock>? collectorStock;
        [AppliedWithChunk<Chunk0301B000>]
        public List<SCollectorStock>? CollectorStock { get => collectorStock; set => collectorStock = value; }

        [Chunk(0x0301B000)]
        public partial class Chunk0301B000 : Chunk<CGameCtnCollectorList>
        {
            public override uint Id => 0x0301B000;


            public override void ReadWrite(CGameCtnCollectorList n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<SCollectorStock>(ref n.collectorStock!);
            }
        }

        public sealed partial class SCollectorStock : IReadableWritable
        {

            private Ident? blockModel;
            public Ident? BlockModel { get => blockModel; set => blockModel = value; }

            private int count;
            public int Count { get => count; set => count = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Ident(ref blockModel);
                rw.Int32(ref count);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0301B000 => new Chunk0301B000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03145000)]
    public partial class CGameCtnMediaBlockShoot : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x03145000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk03145000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk03145000>]
        public TimeSingle End { get => end; set => end = value; }

        [Chunk(0x03145000)]
        public partial class Chunk03145000 : Chunk<CGameCtnMediaBlockShoot>
        {
            public override uint Id => 0x03145000;


            public override void ReadWrite(CGameCtnMediaBlockShoot n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03145000 => new Chunk03145000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03060000)]
    public partial class CGameCtnMediaShootParams : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03060000;

        private int videoFps;
        [AppliedWithChunk<Chunk03060001>]
        [AppliedWithChunk<Chunk03060002>]
        public int VideoFps { get => videoFps; set => videoFps = value; }

        private int sizeX;
        [AppliedWithChunk<Chunk03060001>]
        [AppliedWithChunk<Chunk03060002>]
        public int SizeX { get => sizeX; set => sizeX = value; }

        private int sizeY;
        [AppliedWithChunk<Chunk03060001>]
        [AppliedWithChunk<Chunk03060002>]
        public int SizeY { get => sizeY; set => sizeY = value; }

        private bool hq;
        [AppliedWithChunk<Chunk03060001>]
        [AppliedWithChunk<Chunk03060002>]
        public bool Hq { get => hq; set => hq = value; }

        private int hqSampleCountPerAxe;
        [AppliedWithChunk<Chunk03060001>]
        [AppliedWithChunk<Chunk03060002>]
        public int HqSampleCountPerAxe { get => hqSampleCountPerAxe; set => hqSampleCountPerAxe = value; }

        private bool hqSoftShadows;
        [AppliedWithChunk<Chunk03060001>]
        [AppliedWithChunk<Chunk03060002>]
        public bool HqSoftShadows { get => hqSoftShadows; set => hqSoftShadows = value; }

        private bool hqAmbientOcc;
        [AppliedWithChunk<Chunk03060001>]
        [AppliedWithChunk<Chunk03060002>]
        public bool HqAmbientOcc { get => hqAmbientOcc; set => hqAmbientOcc = value; }

        private bool isAudioStream;
        [AppliedWithChunk<Chunk03060001>]
        [AppliedWithChunk<Chunk03060002>]
        public bool IsAudioStream { get => isAudioStream; set => isAudioStream = value; }

        private EStereo3d stereo3d;
        [AppliedWithChunk<Chunk03060001>]
        [AppliedWithChunk<Chunk03060002>]
        public EStereo3d Stereo3d { get => stereo3d; set => stereo3d = value; }

        private VideoEnc? videoEncoding;
        [AppliedWithChunk<Chunk03060002>]
        public VideoEnc? VideoEncoding { get => videoEncoding; set => videoEncoding = value; }

        private AudioEnc? audioEncoding;
        [AppliedWithChunk<Chunk03060002>]
        public AudioEnc? AudioEncoding { get => audioEncoding; set => audioEncoding = value; }

        [Chunk(0x03060001)]
        public partial class Chunk03060001 : Chunk<CGameCtnMediaShootParams>
        {
            public override uint Id => 0x03060001;

            public bool U01;

            public override void ReadWrite(CGameCtnMediaShootParams n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.videoFps);
                rw.Int32(ref n.sizeX);
                rw.Int32(ref n.sizeY);
                rw.Boolean(ref n.hq);
                rw.Int32(ref n.hqSampleCountPerAxe);
                rw.Boolean(ref U01);
                rw.Boolean(ref n.hqSoftShadows);
                rw.Boolean(ref n.hqAmbientOcc);
                rw.Boolean(ref n.isAudioStream);
                rw.EnumInt32<EStereo3d>(ref n.stereo3d);
            }
        }

        [Chunk(0x03060002)]
        public partial class Chunk03060002 : Chunk<CGameCtnMediaShootParams>, IVersionable
        {
            public override uint Id => 0x03060002;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public bool U03;
            public bool U04;
            public bool U05;
            public bool U06;
            public int U07;
            public int U08;
            public bool U09;
            public int U10;

            public override void ReadWrite(CGameCtnMediaShootParams n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.videoFps);
                rw.Int32(ref n.sizeX);
                rw.Int32(ref n.sizeY);
                rw.Boolean(ref n.hq);
                rw.Int32(ref n.hqSampleCountPerAxe);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Boolean(ref U03);
                rw.Boolean(ref U04);
                rw.Boolean(ref U05);
                rw.Boolean(ref U06);
                rw.Boolean(ref n.hqSoftShadows);
                rw.Boolean(ref n.hqAmbientOcc);
                rw.Boolean(ref n.isAudioStream);
                rw.EnumInt32<EStereo3d>(ref n.stereo3d);
                rw.Int32(ref U07);
                rw.Int32(ref U08);
                rw.Boolean(ref U09);
                rw.Int32(ref U10);
                rw.ReadableWritable<VideoEnc>(ref n.videoEncoding);
                rw.ReadableWritable<AudioEnc>(ref n.audioEncoding);
            }
        }

        public sealed partial class VideoEnc : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private int u04;
            public int U04 { get => u04; set => u04 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                rw.Int32(ref u01);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
                rw.Int32(ref u04);
            }
        }

        public sealed partial class AudioEnc : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private float u01;
            public float U01 { get => u01; set => u01 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                rw.Single(ref u01);
            }
        }

        public enum EStereo3d
        {
            None,
            RedNCyan,
            LeftNRight,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03060001 => new Chunk03060001(),
            0x03060002 => new Chunk03060002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x031CC000)]
    public partial class CGameUserProfile : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x031CC000;

        private Sticker[]? stickers;
        [AppliedWithChunk<Chunk031CC000>]
        public Sticker[]? Stickers { get => stickers; set => stickers = value; }

        private string[]? layers;
        [AppliedWithChunk<Chunk031CC000>]
        public string[]? Layers { get => layers; set => layers = value; }

        private string? clubTag;
        [AppliedWithChunk<Chunk031CC000>]
        public string? ClubTag { get => clubTag; set => clubTag = value; }

        private ContextTime[]? contextTimes;
        [AppliedWithChunk<Chunk031CC004>]
        public ContextTime[]? ContextTimes { get => contextTimes; set => contextTimes = value; }

        private ContextMapRecordForProfile[]? contextMapRecordsForProfile;
        [AppliedWithChunk<Chunk031CC006>]
        public ContextMapRecordForProfile[]? ContextMapRecordsForProfile { get => contextMapRecordsForProfile; set => contextMapRecordsForProfile = value; }

        private bool editor_ShowHelp;
        [AppliedWithChunk<Chunk031CC00B>]
        public bool Editor_ShowHelp { get => editor_ShowHelp; set => editor_ShowHelp = value; }

        private Unknown5[]? unknowns5;
        [AppliedWithChunk<Chunk031CC00C>]
        public Unknown5[]? Unknowns5 { get => unknowns5; set => unknowns5 = value; }

        [Chunk(0x031CC000)]
        public partial class Chunk031CC000 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC000;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public int U05;
            public string? U06;
            public string? U07;
            public string? U08;
            public bool U09;
            public string? U10;
            public string? U11;
            public string? U12;
            public byte U13;
            public string? U14;
            public string? U15;
            public float U16;
            public string? U17;
            public string? U18;
            public float U19;
            public int U20;
            public int U21;
            public int U22;
            public int U23;
            public byte U24;
            public float U25;
            public float U26;
            public int U27;
            public int U28;
            public string? U29;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                if (Version == 0)
                {
                    rw.Single(ref U04);
                }
                if (Version <= 3)
                {
                    rw.Int32(ref U05);
                    rw.String(ref U06);
                }
                if (Version <= 2)
                {
                    rw.String(ref U07);
                    if (Version == 2)
                    {
                        rw.String(ref U08);
                    }
                }
                if (Version >= 3)
                {
                    rw.ArrayReadableWritable<Sticker>(ref n.stickers!);
                    rw.ArrayString(ref n.layers!);
                    if (Version >= 4)
                    {
                        rw.Boolean(ref U09);
                        rw.String(ref U10);
                    }
                    if (Version >= 5)
                    {
                        rw.String(ref U11);
                        rw.String(ref U12);
                    }
                    if (Version >= 6)
                    {
                        rw.Byte(ref U13);
                    }
                    if (Version >= 7)
                    {
                        rw.String(ref n.clubTag);
                    }
                    if (Version >= 8)
                    {
                        rw.String(ref U14);
                        rw.String(ref U15);
                        rw.Single(ref U16);
                        rw.String(ref U17);
                        rw.String(ref U18);
                        rw.Single(ref U19);
                        rw.Int32(ref U20);
                        rw.Int32(ref U21);
                    }
                    if (Version >= 10)
                    {
                        rw.Int32(ref U22);
                    }
                    if (Version >= 11)
                    {
                        rw.Int32(ref U23);
                    }
                    if (Version >= 12)
                    {
                        rw.Byte(ref U24);
                    }
                    if (Version >= 13)
                    {
                        rw.Single(ref U25);
                        rw.Single(ref U26);
                    }
                    if (Version >= 14)
                    {
                        rw.Int32(ref U27);
                    }
                    if (Version >= 15)
                    {
                        rw.Int32(ref U28);
                    }
                    if (Version >= 16)
                    {
                        rw.String(ref U29);
                    }
                }
            }
        }

        [Chunk(0x031CC001)]
        public partial class Chunk031CC001 : SkippableChunk<CGameUserProfile>
        {
            public override uint Id => 0x031CC001;

        }

        [Chunk(0x031CC002)]
        public partial class Chunk031CC002 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC002;

            public int Version { get; set; }

            public byte[]? U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Data(ref U01);
            }
        }

        [Chunk(0x031CC003)]
        public partial class Chunk031CC003 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC003;

            public int Version { get; set; }

            public byte[]? U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Data(ref U01);
            }
        }

        [Chunk(0x031CC004)]
        public partial class Chunk031CC004 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC004;

            public int Version { get; set; }


            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<ContextTime>(ref n.contextTimes!);
            }
        }

        [Chunk(0x031CC005)]
        public partial class Chunk031CC005 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC005;

            public int Version { get; set; }

            public string? U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
            }
        }

        [Chunk(0x031CC006)]
        public partial class Chunk031CC006 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC006;

            public int Version { get; set; }


            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<ContextMapRecordForProfile>(ref n.contextMapRecordsForProfile!, version: Version);
            }
        }

        [Chunk(0x031CC007)]
        public partial class Chunk031CC007 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC007;

            public int Version { get; set; }

            public CInputBindingsConfig? U01;
            public CInputBindingsConfig[]? U02;
            public float U03;
            public float U04;
            public bool U05;
            public int U06;
            public bool U07;
            public float U08;
            public float U09;
            public float U10;
            public bool U11;
            public float U12;
            public float U13;
            public Unknown[]? U14;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version == 1)
                {
                    rw.NodeRef<CInputBindingsConfig>(ref U01);
                }
                if (Version >= 2)
                {
                    rw.ArrayNodeRef<CInputBindingsConfig>(ref U02!);
                }
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Boolean(ref U05);
                rw.Int32(ref U06);
                rw.Boolean(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Single(ref U10);
                rw.Boolean(ref U11);
                rw.Single(ref U12);
                rw.Single(ref U13);
                if (Version <= 2)
                {
                    rw.ArrayReadableWritable<Unknown>(ref U14!);
                }
            }
        }

        [Chunk(0x031CC008)]
        public partial class Chunk031CC008 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC008;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x031CC009)]
        public partial class Chunk031CC009 : SkippableChunk<CGameUserProfile>
        {
            public override uint Id => 0x031CC009;

        }

        [Chunk(0x031CC00A)]
        public partial class Chunk031CC00A : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC00A;

            public int Version { get; set; }

            public Unknown2[]? U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;
            public int U07;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<Unknown2>(ref U01!);
                if (Version >= 2)
                {
                    rw.Int32(ref U02);
                    rw.Int32(ref U03);
                    rw.Int32(ref U04);
                    rw.Int32(ref U05);
                    rw.Int32(ref U06);
                }
                if (Version >= 3)
                {
                    rw.Int32(ref U07);
                }
            }
        }

        [Chunk(0x031CC00B)]
        public partial class Chunk031CC00B : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC00B;

            public int Version { get; set; }

            public string? U01;
            public string? U02;
            public string? U03;
            public string? U04;
            public string? U05;
            public string? U06;
            public Int3 U07;
            public Int3 U08;
            public Int3 U09;
            public Int3 U10;
            public Int3 U11;
            public Int3 U12;
            public Int3 U13;
            public Int3 U14;
            public Int3 U15;
            public Int3 U16;
            public Int3 U17;
            public Unknown4[]? U18;
            public int U19;
            public int U20;
            public int U21;
            public int U22;
            public byte U23;
            public int U24;
            public int U25;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref n.editor_ShowHelp);
                if (Version >= 1)
                {
                    rw.String(ref U01);
                    rw.String(ref U02);
                    rw.String(ref U03);
                    rw.String(ref U04);
                    rw.String(ref U05);
                    rw.String(ref U06);
                }
                if (Version >= 2)
                {
                    if (Version <= 3)
                    {
                        rw.Int3(ref U07);
                        rw.Int3(ref U08);
                        rw.Int3(ref U09);
                        rw.Int3(ref U10);
                        rw.Int3(ref U11);
                    }
                }
                if (Version >= 4)
                {
                    rw.Int3(ref U12);
                    rw.Int3(ref U13);
                    rw.Int3(ref U14);
                    rw.Int3(ref U15);
                    rw.Int3(ref U16);
                    rw.Int3(ref U17);
                }
                if (Version >= 5)
                {
                    rw.ArrayReadableWritable<Unknown4>(ref U18!);
                    rw.Int32(ref U19);
                }
                if (Version >= 6)
                {
                    rw.Int32(ref U20);
                    rw.Int32(ref U21);
                    if (Version == 6)
                    {
                        rw.Int32(ref U22);
                    }
                    if (Version >= 7)
                    {
                        rw.Byte(ref U23);
                    }
                    rw.Int32(ref U24);
                }
                if (Version >= 8)
                {
                    rw.Int32(ref U25);
                }
            }
        }

        [Chunk(0x031CC00C)]
        public partial class Chunk031CC00C : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC00C;

            public int Version { get; set; }


            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<Unknown5>(ref n.unknowns5!);
            }
        }

        [Chunk(0x031CC00D)]
        public partial class Chunk031CC00D : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC00D;

            public int Version { get; set; }

            public int U01;
            public int U02;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                if (Version >= 1)
                {
                    rw.Int32(ref U02);
                }
            }
        }

        [Chunk(0x031CC00E)]
        public partial class Chunk031CC00E : SkippableChunk<CGameUserProfile>
        {
            public override uint Id => 0x031CC00E;

            public override bool Ignore => true;

        }

        [Chunk(0x031CC00F)]
        public partial class Chunk031CC00F : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC00F;

            public int Version { get; set; }

            public Unknown6? U01;
            public byte U02;
            public int U03;
            public int U04;
            public int U05;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ReadableWritable<Unknown6>(ref U01);
                if (Version >= 2)
                {
                    rw.Byte(ref U02);
                }
                if (Version >= 3)
                {
                    rw.Int32(ref U03);
                }
                if (Version >= 4)
                {
                    rw.Int32(ref U04);
                    rw.Int32(ref U05);
                }
            }
        }

        [Chunk(0x031CC010)]
        public partial class Chunk031CC010 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC010;

            public int Version { get; set; }

            public Unknown7[]? U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<Unknown7>(ref U01!);
            }
        }

        [Chunk(0x031CC011)]
        public partial class Chunk031CC011 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC011;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public ulong U03;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.UInt64(ref U03);
            }
        }

        [Chunk(0x031CC012)]
        public partial class Chunk031CC012 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC012;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x031CC014)]
        public partial class Chunk031CC014 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC014;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x031CC015)]
        public partial class Chunk031CC015 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC015;

            public int Version { get; set; }

            public Unknown8? U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ReadableWritable<Unknown8>(ref U01, version: Version);
            }
        }

        [Chunk(0x031CC016)]
        public partial class Chunk031CC016 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC016;

            public int Version { get; set; }

            public byte U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Byte(ref U01);
            }
        }

        [Chunk(0x031CC017)]
        public partial class Chunk031CC017 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC017;

            public int Version { get; set; }

            public Unknown8? U01;
            public ulong U02;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ReadableWritable<Unknown8>(ref U01, version: 5);
                if (Version >= 6)
                {
                    rw.UInt64(ref U02);
                }
            }
        }

        [Chunk(0x031CC018)]
        public partial class Chunk031CC018 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC018;

            public int Version { get; set; }

            public byte U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Byte(ref U01);
            }
        }

        [Chunk(0x031CC019)]
        public partial class Chunk031CC019 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC019;

            public int Version { get; set; }

            public string? U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
            }
        }

        [Chunk(0x031CC01A)]
        public partial class Chunk031CC01A : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC01A;

            public int Version { get; set; }

            public string? U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
            }
        }

        [Chunk(0x031CC01B)]
        public partial class Chunk031CC01B : SkippableChunk<CGameUserProfile>
        {
            public override uint Id => 0x031CC01B;

        }

        [Chunk(0x031CC01C)]
        public partial class Chunk031CC01C : SkippableChunk<CGameUserProfile>
        {
            public override uint Id => 0x031CC01C;

            public int U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x031CC01D)]
        public partial class Chunk031CC01D : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC01D;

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

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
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
                rw.Int32(ref U09);
                rw.Int32(ref U10);
                rw.Int32(ref U11);
                rw.Int32(ref U12);
            }
        }

        [Chunk(0x031CC01E)]
        public partial class Chunk031CC01E : SkippableChunk<CGameUserProfile>
        {
            public override uint Id => 0x031CC01E;

            public int U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x031CC01F)]
        public partial class Chunk031CC01F : SkippableChunk<CGameUserProfile>
        {
            public override uint Id => 0x031CC01F;

            public int U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x031CC020)]
        public partial class Chunk031CC020 : SkippableChunk<CGameUserProfile>, IVersionable
        {
            public override uint Id => 0x031CC020;

            public int Version { get; set; }

            public Unknown8? U01;
            public ulong U02;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ReadableWritable<Unknown8>(ref U01, version: Version);
                rw.UInt64(ref U02);
            }
        }

        [Chunk(0x031CC021)]
        public partial class Chunk031CC021 : SkippableChunk<CGameUserProfile>
        {
            public override uint Id => 0x031CC021;

        }

        [Chunk(0x031CC022)]
        public partial class Chunk031CC022 : SkippableChunk<CGameUserProfile>
        {
            public override uint Id => 0x031CC022;

            public byte[]? U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.Data(ref U01!, 20);
            }
        }

        [Chunk(0x031CC023)]
        public partial class Chunk031CC023 : SkippableChunk<CGameUserProfile>
        {
            public override uint Id => 0x031CC023;

            public int U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x031CC024)]
        public partial class Chunk031CC024 : SkippableChunk<CGameUserProfile>
        {
            public override uint Id => 0x031CC024;

            public int U01;

            public override void ReadWrite(CGameUserProfile n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        public sealed partial class Sticker : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref u01);
                rw.String(ref u02);
            }
        }

        public sealed partial class Unknown : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private bool u04;
            public bool U04 { get => u04; set => u04 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
                rw.Boolean(ref u04);
            }
        }

        public sealed partial class Unknown5 : IReadableWritable
        {

            private Ident? u01;
            public Ident? U01 { get => u01; set => u01 = value; }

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

            private string? u08;
            public string? U08 { get => u08; set => u08 = value; }

            private string? u09;
            public string? U09 { get => u09; set => u09 = value; }

            private int u10;
            public int U10 { get => u10; set => u10 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Ident(ref u01);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
                rw.Int32(ref u04);
                rw.Int32(ref u05);
                rw.Int32(ref u06);
                rw.Int32(ref u07);
                rw.String(ref u08);
                rw.String(ref u09);
                rw.Int32(ref u10);
            }
        }

        public sealed partial class Unknown8 : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private int u04;
            public int U04 { get => u04; set => u04 = value; }

            private byte u05;
            public byte U05 { get => u05; set => u05 = value; }

            private string? u06;
            public string? U06 { get => u06; set => u06 = value; }

            private string? u07;
            public string? U07 { get => u07; set => u07 = value; }

            private int u08;
            public int U08 { get => u08; set => u08 = value; }

            private int u09;
            public int U09 { get => u09; set => u09 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                if (v >= 1)
                {
                    if (v <= 4)
                    {
                        rw.Int32(ref u01);
                    }
                    if (v >= 5)
                    {
                        rw.Int32(ref u02);
                    }
                    rw.Int32(ref u03);
                }
                if (v >= 2)
                {
                    if (v <= 5)
                    {
                        rw.Int32(ref u04);
                    }
                    if (v <= 3)
                    {
                        rw.Byte(ref u05);
                    }
                    if (v == 2)
                    {
                        rw.String(ref u06);
                        rw.String(ref u07);
                    }
                }
                if (v >= 7)
                {
                    rw.Int32(ref u08);
                }
                if (v >= 8)
                {
                    rw.Int32(ref u09);
                }
            }
        }

        public sealed partial class ContextMapRecordForProfile : IReadableWritable
        {

            private string? titleId;
            public string? TitleId { get => titleId; set => titleId = value; }

            private string? mapUid;
            public string? MapUid { get => mapUid; set => mapUid = value; }

            private int personalBest;
            public int PersonalBest { get => personalBest; set => personalBest = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private string? u03;
            public string? U03 { get => u03; set => u03 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                if (v <= 2)
                {
                    rw.Id(ref titleId);
                }
                rw.Id(ref mapUid);
                rw.Int32(ref personalBest);
                if (v >= 2)
                {
                    rw.Int32(ref u01);
                    rw.Int32(ref u02);
                    if (v >= 3)
                    {
                        rw.String(ref u03);
                    }
                }
            }
        }

        public sealed partial class Unknown7 : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private string? u03;
            public string? U03 { get => u03; set => u03 = value; }

            private string? u04;
            public string? U04 { get => u04; set => u04 = value; }

            private string? u05;
            public string? U05 { get => u05; set => u05 = value; }

            private string? u06;
            public string? U06 { get => u06; set => u06 = value; }

            private byte[]? u07;
            public byte[]? U07 { get => u07; set => u07 = value; }

            private int u08;
            public int U08 { get => u08; set => u08 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref u01);
                rw.String(ref u02);
                rw.String(ref u03);
                rw.String(ref u04);
                rw.String(ref u05);
                rw.String(ref u06);
                rw.Data(ref u07!, 32);
                rw.Int32(ref u08);
            }
        }

        public sealed partial class ContextTime : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref u01);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
            }
        }

        public sealed partial class Unknown2 : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private string? u03;
            public string? U03 { get => u03; set => u03 = value; }

            private string? u04;
            public string? U04 { get => u04; set => u04 = value; }

            private Unknown3[]? innerData;
            public Unknown3[]? InnerData { get => innerData; set => innerData = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.String(ref u02);
                rw.String(ref u03);
                rw.String(ref u04);
                rw.ArrayReadableWritable<Unknown3>(ref innerData!);
            }
        }

        public sealed partial class Unknown6 : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private Quat[]? u02;
            public Quat[]? U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                if (Version>=1)
                {
                    rw.Int32(ref u01);
                    rw.Array<Quat>(ref u02!);
                }
            }
        }

        public sealed partial class Unknown4 : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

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

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.String(ref u02);
                rw.Int32(ref u03);
                rw.Int32(ref u04);
                rw.Int32(ref u05);
                rw.Int32(ref u06);
            }
        }

        public sealed partial class Unknown3 : IReadableWritable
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

            private int u06;
            public int U06 { get => u06; set => u06 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
                rw.Int32(ref u04);
                rw.Int32(ref u05);
                rw.Int32(ref u06);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x031CC000 => new Chunk031CC000(),
            0x031CC001 => new Chunk031CC001(),
            0x031CC002 => new Chunk031CC002(),
            0x031CC003 => new Chunk031CC003(),
            0x031CC004 => new Chunk031CC004(),
            0x031CC005 => new Chunk031CC005(),
            0x031CC006 => new Chunk031CC006(),
            0x031CC007 => new Chunk031CC007(),
            0x031CC008 => new Chunk031CC008(),
            0x031CC009 => new Chunk031CC009(),
            0x031CC00A => new Chunk031CC00A(),
            0x031CC00B => new Chunk031CC00B(),
            0x031CC00C => new Chunk031CC00C(),
            0x031CC00D => new Chunk031CC00D(),
            0x031CC00E => new Chunk031CC00E(),
            0x031CC00F => new Chunk031CC00F(),
            0x031CC010 => new Chunk031CC010(),
            0x031CC011 => new Chunk031CC011(),
            0x031CC012 => new Chunk031CC012(),
            0x031CC014 => new Chunk031CC014(),
            0x031CC015 => new Chunk031CC015(),
            0x031CC016 => new Chunk031CC016(),
            0x031CC017 => new Chunk031CC017(),
            0x031CC018 => new Chunk031CC018(),
            0x031CC019 => new Chunk031CC019(),
            0x031CC01A => new Chunk031CC01A(),
            0x031CC01B => new Chunk031CC01B(),
            0x031CC01C => new Chunk031CC01C(),
            0x031CC01D => new Chunk031CC01D(),
            0x031CC01E => new Chunk031CC01E(),
            0x031CC01F => new Chunk031CC01F(),
            0x031CC020 => new Chunk031CC020(),
            0x031CC021 => new Chunk031CC021(),
            0x031CC022 => new Chunk031CC022(),
            0x031CC023 => new Chunk031CC023(),
            0x031CC024 => new Chunk031CC024(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03122000)]
    public partial class CGameCtnBlockInfoMobil : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03122000;

        private CGameCtnSolidDecals[]? solidDecals;
        [AppliedWithChunk<Chunk03122002>]
        public CGameCtnSolidDecals[]? SolidDecals { get => solidDecals; set => solidDecals = value; }

        private int solidFrequency;
        [AppliedWithChunk<Chunk03122003>]
        public int SolidFrequency { get => solidFrequency; set => solidFrequency = value; }

        private bool hasGeomTransformation;
        [AppliedWithChunk<Chunk03122003>]
        public bool HasGeomTransformation { get => hasGeomTransformation; set => hasGeomTransformation = value; }

        private Vec3 geomTranslation;
        [AppliedWithChunk<Chunk03122003>]
        public Vec3 GeomTranslation { get => geomTranslation; set => geomTranslation = value; }

        private Vec3 geomRotation;
        [AppliedWithChunk<Chunk03122003>]
        public Vec3 GeomRotation { get => geomRotation; set => geomRotation = value; }

        private CPlugSolid? solidFid;
        [AppliedWithChunk<Chunk03122003>]
        public CPlugSolid? SolidFid { get => solidFidFile?.GetNode(ref solidFid) ?? solidFid; set => solidFid = value; }
        private Components.GbxRefTableFile? solidFidFile;
        public Components.GbxRefTableFile? SolidFidFile { get => solidFidFile; set => solidFidFile = value; }
        public CPlugSolid? GetSolidFid(GbxReadSettings settings = default, bool exceptions = false) => solidFidFile?.GetNode(ref solidFid, settings, exceptions) ?? solidFid;

        private CSceneMobil? oldMobil;
        [AppliedWithChunk<Chunk03122003>]
        public CSceneMobil? OldMobil { get => oldMobil; set => oldMobil = value; }

        private CPlugPrefab? prefabFid;
        [AppliedWithChunk<Chunk03122003>]
        public CPlugPrefab? PrefabFid { get => prefabFidFile?.GetNode(ref prefabFid) ?? prefabFid; set => prefabFid = value; }
        private Components.GbxRefTableFile? prefabFidFile;
        public Components.GbxRefTableFile? PrefabFidFile { get => prefabFidFile; set => prefabFidFile = value; }
        public CPlugPrefab? GetPrefabFid(GbxReadSettings settings = default, bool exceptions = false) => prefabFidFile?.GetNode(ref prefabFid, settings, exceptions) ?? prefabFid;

        private CPlugSolid? oldSolidAggreg;
        [AppliedWithChunk<Chunk03122003>]
        public CPlugSolid? OldSolidAggreg { get => oldSolidAggregFile?.GetNode(ref oldSolidAggreg) ?? oldSolidAggreg; set => oldSolidAggreg = value; }
        private Components.GbxRefTableFile? oldSolidAggregFile;
        public Components.GbxRefTableFile? OldSolidAggregFile { get => oldSolidAggregFile; set => oldSolidAggregFile = value; }
        public CPlugSolid? GetOldSolidAggreg(GbxReadSettings settings = default, bool exceptions = false) => oldSolidAggregFile?.GetNode(ref oldSolidAggreg, settings, exceptions) ?? oldSolidAggreg;

        private CPlugPath? railPath;
        [AppliedWithChunk<Chunk03122003>]
        public CPlugPath? RailPath { get => railPathFile?.GetNode(ref railPath) ?? railPath; set => railPath = value; }
        private Components.GbxRefTableFile? railPathFile;
        public Components.GbxRefTableFile? RailPathFile { get => railPathFile; set => railPathFile = value; }
        public CPlugPath? GetRailPath(GbxReadSettings settings = default, bool exceptions = false) => railPathFile?.GetNode(ref railPath, settings, exceptions) ?? railPath;

        private CPlugPath? trafficPath;
        [AppliedWithChunk<Chunk03122003>]
        public CPlugPath? TrafficPath { get => trafficPathFile?.GetNode(ref trafficPath) ?? trafficPath; set => trafficPath = value; }
        private Components.GbxRefTableFile? trafficPathFile;
        public Components.GbxRefTableFile? TrafficPathFile { get => trafficPathFile; set => trafficPathFile = value; }
        public CPlugPath? GetTrafficPath(GbxReadSettings settings = default, bool exceptions = false) => trafficPathFile?.GetNode(ref trafficPath, settings, exceptions) ?? trafficPath;

        private CPlugRoadChunk[]? roadChunks;
        [AppliedWithChunk<Chunk03122003>]
        [AppliedWithChunk<Chunk03122003>]
        public CPlugRoadChunk[]? RoadChunks { get => roadChunks; set => roadChunks = value; }

        private CPlugPath? citizenNetworkPath;
        [AppliedWithChunk<Chunk03122003>]
        public CPlugPath? CitizenNetworkPath { get => citizenNetworkPath; set => citizenNetworkPath = value; }

        private CMwNod? vFXs;
        [AppliedWithChunk<Chunk03122003>]
        public CMwNod? VFXs { get => vFXs; set => vFXs = value; }

        private CGameCtnBlockInfoMobilLink[]? dynaLinks;
        [AppliedWithChunk<Chunk03122004>]
        public CGameCtnBlockInfoMobilLink[]? DynaLinks { get => dynaLinks; set => dynaLinks = value; }

        [Chunk(0x03122002)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk03122002 : Chunk<CGameCtnBlockInfoMobil>
        {
            public override uint Id => 0x03122002;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int U01;

            public override void ReadWrite(CGameCtnBlockInfoMobil n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CGameCtnSolidDecals>(ref n.solidDecals!);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03122003)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 3, 6)]
        public partial class Chunk03122003 : Chunk<CGameCtnBlockInfoMobil>, IVersionable
        {
            public override uint Id => 0x03122003;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }

            public bool U01;
            public CPlugPolyLine3[]? U02;
            public bool U03;
            public CMwNod? U04;
            public int U05;
            public int U06;
            public int U07;
            public CMwNod[]? U08;
            public byte U09;
            public float U10;
            public float U11;
            public Iso4 U12;
            public Vec3 U13;
            public Vec3 U14;
            public float U15;
            public CMwNod[]? U16;
            public CMwNod? U17;

            public override void ReadWrite(CGameCtnBlockInfoMobil n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 1)
                {
                    rw.Boolean(ref U01);
                    throw new ("");
                }
                rw.Int32(ref n.solidFrequency);
                if (Version >= 1)
                {
                    rw.Boolean(ref n.hasGeomTransformation, asByte: true);
                    if (n.HasGeomTransformation)
                    {
                        rw.Vec3(ref n.geomTranslation);
                        rw.Vec3(ref n.geomRotation);
                    }
                    if (Version >= 2)
                    {
                        rw.NodeRef<CPlugSolid>(ref n.solidFid, ref n.solidFidFile);
                        if (n.SolidFid==null&&n.SolidFidFile==null)
                        {
                            rw.NodeRef<CSceneMobil>(ref n.oldMobil);
                        }
                        if (Version >= 14)
                        {
                            rw.NodeRef<CPlugPrefab>(ref n.prefabFid, ref n.prefabFidFile);
                        }
                        if (Version >= 3)
                        {
                            rw.NodeRef<CPlugSolid>(ref n.oldSolidAggreg, ref n.oldSolidAggregFile);
                            if (Version >= 4)
                            {
                                if (Version >= 5)
                                {
                                    if (Version == 5)
                                    {
                                        rw.ArrayNodeRef<CPlugPolyLine3>(ref U02!);
                                    }
                                    if (Version <= 10)
                                    {
                                        rw.Boolean(ref U03);
                                    }
                                    if (Version >= 6)
                                    {
                                        rw.NodeRef<CPlugPath>(ref n.railPath, ref n.railPathFile);
                                        if (Version >= 7)
                                        {
                                            if (Version <= 22)
                                            {
                                                rw.NodeRef<CPlugPath>(ref n.trafficPath, ref n.trafficPathFile);
                                            }
                                            if (Version >= 15)
                                            {
                                                rw.NodeRef<CMwNod>(ref U04);
                                            }
                                            if (Version >= 8)
                                            {
                                                if (Version <= 12)
                                                {
                                                    rw.Int32(ref U05);
                                                }
                                                if (Version >= 9)
                                                {
                                                    if (Version <= 22)
                                                    {
                                                        rw.ArrayNodeRef_deprec<CPlugRoadChunk>(ref n.roadChunks!);
                                                    }
                                                    if (Version >= 23)
                                                    {
                                                        rw.ArrayNodeRef<CPlugRoadChunk>(ref n.roadChunks!);
                                                    }
                                                    if (Version >= 10)
                                                    {
                                                        if (Version <= 12)
                                                        {
                                                            rw.Int32(ref U06);
                                                            if (Version == 12)
                                                            {
                                                                rw.Int32(ref U07);
                                                            }
                                                        }
                                                        if (Version >= 16)
                                                        {
                                                            if (Version <= 22)
                                                            {
                                                                rw.NodeRef<CPlugPath>(ref n.citizenNetworkPath); // QuestMania confirmed
                                                            }
                                                            if (Version >= 17)
                                                            {
                                                                rw.ArrayNodeRef<CMwNod>(ref U08!);
                                                                if (Version >= 18)
                                                                {
                                                                    rw.NodeRef<CMwNod>(ref n.vFXs);
                                                                    rw.Byte(ref U09);
                                                                    if (U09==0)
                                                                    {
                                                                        rw.Single(ref U10);
                                                                    }
                                                                    if (U09==1)
                                                                    {
                                                                        rw.Single(ref U11);
                                                                    }
                                                                    if (Version == 18)
                                                                    {
                                                                        rw.Iso4(ref U12);
                                                                    }
                                                                    if (Version >= 19)
                                                                    {
                                                                        rw.Vec3(ref U13);
                                                                        rw.Vec3(ref U14);
                                                                    }
                                                                    rw.Single(ref U15);
                                                                    if (Version >= 20)
                                                                    {
                                                                        rw.ArrayNodeRef<CMwNod>(ref U16!);
                                                                        if (Version >= 21)
                                                                        {
                                                                            rw.NodeRef<CMwNod>(ref U17);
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

        [Chunk(0x03122004)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk03122004 : Chunk<CGameCtnBlockInfoMobil>, IVersionable
        {
            public override uint Id => 0x03122004;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnBlockInfoMobil n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayNodeRef_deprec<CGameCtnBlockInfoMobilLink>(ref n.dynaLinks!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03122002 => new Chunk03122002(),
            0x03122003 => new Chunk03122003(),
            0x03122004 => new Chunk03122004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0314A000)]
    public partial class CGameCtnMediaBlockSkel : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x0314A000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk0314A000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x0314A000)]
        public partial class Chunk0314A000 : Chunk<CGameCtnMediaBlockSkel>, IVersionable
        {
            public override uint Id => 0x0314A000;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public float U03 = 100;
            public float U04 = 1;
            public float U05 = 100;
            public float U06 = 1;
            public float U07;

            public override void ReadWrite(CGameCtnMediaBlockSkel n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<Key>(ref n.keys!);
                if (Version >= 1)
                {
                    rw.Int32(ref U01);
                    if (Version == 4)
                    {
                        rw.Int32(ref U02);
                    }
                    if (Version >= 3)
                    {
                        rw.Single(ref U03);
                        rw.Single(ref U04);
                        rw.Single(ref U05);
                        rw.Single(ref U06);
                        if (Version >= 4)
                        {
                            rw.Single(ref U07);
                        }
                    }
                }
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float u01;
            public float U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private TransQuat[]? u05;
            public TransQuat[]? U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                if (v >= 2)
                {
                    rw.Single(ref u01);
                    rw.Single(ref u02);
                    rw.Single(ref u03);
                    rw.Single(ref u04);
                }
                rw.Array<TransQuat>(ref u05!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0314A000 => new Chunk0314A000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0303F000)]
    public partial class CGameGhost : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0303F000;

        private uint? savedMobilClassId;
        [AppliedWithChunk<Chunk0303F004>]
        public uint? SavedMobilClassId { get => savedMobilClassId; set => savedMobilClassId = value; }

        private bool isReplaying;
        [AppliedWithChunk<Chunk0303F006>]
        public bool IsReplaying { get => isReplaying; set => isReplaying = value; }

        [Chunk(0x0303F003)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk0303F003 : Chunk<CGameGhost>
        {
            public override uint Id => 0x0303F003;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC;

        }

        [Chunk(0x0303F004)]
        [ChunkGameVersion(GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk0303F004 : Chunk<CGameGhost>
        {
            public override uint Id => 0x0303F004;

            public override GameVersion GameVersion => GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC;


            public override void ReadWrite(CGameGhost n, GbxReaderWriter rw)
            {
                rw.UInt32(ref n.savedMobilClassId);
            }
        }

        [Chunk(0x0303F005)]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.TMF)]
        public partial class Chunk0303F005 : Chunk<CGameGhost>
        {
            public override uint Id => 0x0303F005;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.TMF;

        }

        [Chunk(0x0303F006)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0303F006 : Chunk0303F005
        {
            public override uint Id => 0x0303F006;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameGhost n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isReplaying);
                base.ReadWrite(n, rw);
            }
        }

        [Chunk(0x0303F007)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0303F007 : SkippableChunk<CGameGhost>
        {
            public override uint Id => 0x0303F007;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0303F003 => new Chunk0303F003(),
            0x0303F004 => new Chunk0303F004(),
            0x0303F005 => new Chunk0303F005(),
            0x0303F006 => new Chunk0303F006(),
            0x0303F007 => new Chunk0303F007(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x030A0000)]
    public partial class CGameCtnMediaBlockCameraOrbital : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x030A0000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk030A0000>]
        [AppliedWithChunk<Chunk030A0001>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x030A0000)]
        public partial class Chunk030A0000 : Chunk<CGameCtnMediaBlockCameraOrbital>
        {
            public override uint Id => 0x030A0000;


            public override void ReadWrite(CGameCtnMediaBlockCameraOrbital n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: -1);
            }
        }

        [Chunk(0x030A0001)]
        public partial class Chunk030A0001 : Chunk<CGameCtnMediaBlockCameraOrbital>, IVersionable
        {
            public override uint Id => 0x030A0001;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockCameraOrbital n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<Key>(ref n.keys!, version: Version);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private byte u01;
            public byte U01 { get => u01; set => u01 = value; }

            private float radius;
            public float Radius { get => radius; set => radius = value; }

            private float longitude;
            public float Longitude { get => longitude; set => longitude = value; }

            private float latitude;
            public float Latitude { get => latitude; set => latitude = value; }

            private Vec3 targetPosition;
            public Vec3 TargetPosition { get => targetPosition; set => targetPosition = value; }

            private float fov;
            public float Fov { get => fov; set => fov = value; }

            private float minRenderDistance;
            public float MinRenderDistance { get => minRenderDistance; set => minRenderDistance = value; }

            private float maxRenderDistance;
            public float MaxRenderDistance { get => maxRenderDistance; set => maxRenderDistance = value; }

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

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Byte(ref u01);
                rw.Single(ref radius);
                rw.Single(ref longitude);
                rw.Single(ref latitude);
                rw.Vec3(ref targetPosition);
                rw.Single(ref fov);
                rw.Single(ref minRenderDistance);
                rw.Single(ref maxRenderDistance);
                if (v >= 0)
                {
                    rw.Int32(ref u02);
                    if (v >= 1)
                    {
                        rw.Int32(ref u03);
                        rw.Int32(ref u04);
                        rw.Int32(ref u05);
                        rw.Int32(ref u06);
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030A0000 => new Chunk030A0000(),
            0x030A0001 => new Chunk030A0001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x030C0000)]
    public partial class CGameCtnMediaBlockLightmap : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x030C0000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk030C0000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk030C0000>]
        public TimeSingle End { get => end; set => end = value; }

        [Chunk(0x030C0000)]
        public partial class Chunk030C0000 : Chunk<CGameCtnMediaBlockLightmap>, IVersionable
        {
            public override uint Id => 0x030C0000;

            public int Version { get; set; }

            public float U01;

            public override void ReadWrite(CGameCtnMediaBlockLightmap n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                if (Version >= 1)
                {
                    rw.Single(ref U01);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030C0000 => new Chunk030C0000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0312C000)]
    public partial class CGamePlayerProfileChunk_AccountSettings : CGamePlayerProfileChunk, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x0312C000;

        private int eulaVersion;
        [AppliedWithChunk<Chunk0312C000>]
        public int EulaVersion { get => eulaVersion; set => eulaVersion = value; }

        private byte flags;
        [AppliedWithChunk<Chunk0312C000>]
        public byte Flags { get => flags; set => flags = value; }

        private string? onlineLogin;
        [AppliedWithChunk<Chunk0312C000>]
        public string? OnlineLogin { get => onlineLogin; set => onlineLogin = value; }

        private string? onlinePassword;
        [AppliedWithChunk<Chunk0312C000>]
        public string? OnlinePassword { get => onlinePassword; set => onlinePassword = value; }

        private string? onlineValidationKey;
        [AppliedWithChunk<Chunk0312C000>]
        public string? OnlineValidationKey { get => onlineValidationKey; set => onlineValidationKey = value; }

        private string? onlineSupportKey;
        [AppliedWithChunk<Chunk0312C000>]
        public string? OnlineSupportKey { get => onlineSupportKey; set => onlineSupportKey = value; }

        private string? lastUsedMSAddress;
        [AppliedWithChunk<Chunk0312C000>]
        public string? LastUsedMSAddress { get => lastUsedMSAddress; set => lastUsedMSAddress = value; }

        private string? lastUsedMSPath;
        [AppliedWithChunk<Chunk0312C000>]
        public string? LastUsedMSPath { get => lastUsedMSPath; set => lastUsedMSPath = value; }

        private string? lastSessionId;
        [AppliedWithChunk<Chunk0312C000>]
        public string? LastSessionId { get => lastSessionId; set => lastSessionId = value; }

        private string? league;
        [AppliedWithChunk<Chunk0312C000>]
        public string? League { get => league; set => league = value; }

        private int onlineRemainingNickNamesChangesCount;
        [AppliedWithChunk<Chunk0312C000>]
        public int OnlineRemainingNickNamesChangesCount { get => onlineRemainingNickNamesChangesCount; set => onlineRemainingNickNamesChangesCount = value; }

        private int onlinePlanets;
        [AppliedWithChunk<Chunk0312C000>]
        public int OnlinePlanets { get => onlinePlanets; set => onlinePlanets = value; }

        private string? rSAPublicKey;
        [AppliedWithChunk<Chunk0312C000>]
        public string? RSAPublicKey { get => rSAPublicKey; set => rSAPublicKey = value; }

        private string? rSAPrivateKey;
        [AppliedWithChunk<Chunk0312C000>]
        public string? RSAPrivateKey { get => rSAPrivateKey; set => rSAPrivateKey = value; }

        private int privacyPolicyVersion;
        [AppliedWithChunk<Chunk0312C000>]
        public int PrivacyPolicyVersion { get => privacyPolicyVersion; set => privacyPolicyVersion = value; }

        private int age;
        [AppliedWithChunk<Chunk0312C000>]
        public int Age { get => age; set => age = value; }

        private string? avatarName;
        [AppliedWithChunk<Chunk0312C001>]
        public string? AvatarName { get => avatarName; set => avatarName = value; }

        private SPlayerTagsConfig? playerTagsConfig;
        [AppliedWithChunk<Chunk0312C001>]
        public SPlayerTagsConfig? PlayerTagsConfig { get => playerTagsConfig; set => playerTagsConfig = value; }

        private string? trigram;
        [AppliedWithChunk<Chunk0312C001>]
        public string? Trigram { get => trigram; set => trigram = value; }

        private bool receiveNews;
        [AppliedWithChunk<Chunk0312C002>]
        public bool ReceiveNews { get => receiveNews; set => receiveNews = value; }

        private CGameBuddy[]? buddies;
        [AppliedWithChunk<Chunk0312C003>]
        public CGameBuddy[]? Buddies { get => buddies; set => buddies = value; }

        private byte flags2;
        [AppliedWithChunk<Chunk0312C006>]
        public byte Flags2 { get => flags2; set => flags2 = value; }

        private string? clubLinkUrl;
        [AppliedWithChunk<Chunk0312C008>]
        public string? ClubLinkUrl { get => clubLinkUrl; set => clubLinkUrl = value; }

        private byte fameStars;
        [AppliedWithChunk<Chunk0312C009>]
        public byte FameStars { get => fameStars; set => fameStars = value; }

        private YoutubeUpload[]? youtubeUploads;
        [AppliedWithChunk<Chunk0312C00C>]
        public YoutubeUpload[]? YoutubeUploads { get => youtubeUploads; set => youtubeUploads = value; }

        private int u01;
        public int U01 { get => u01; set => u01 = value; }

        private ulong u02;
        public ulong U02 { get => u02; set => u02 = value; }

        private int u03;
        public int U03 { get => u03; set => u03 = value; }

        private ulong u04;
        public ulong U04 { get => u04; set => u04 = value; }

        private CGameNetOnlineMessage[]? inboxMessages;
        public CGameNetOnlineMessage[]? InboxMessages { get => inboxMessages; set => inboxMessages = value; }

        private CGameNetOnlineMessage[]? readMessages;
        public CGameNetOnlineMessage[]? ReadMessages { get => readMessages; set => readMessages = value; }

        private CGameNetOnlineMessage[]? outboxMessages;
        public CGameNetOnlineMessage[]? OutboxMessages { get => outboxMessages; set => outboxMessages = value; }

        private string? u05;
        public string? U05 { get => u05; set => u05 = value; }

        private int u06;
        public int U06 { get => u06; set => u06 = value; }

        private int u07;
        public int U07 { get => u07; set => u07 = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.String(ref description);
            rw.String(ref nickName);
            rw.Byte(ref flags);
            if ((Flags&1)!=0)
            {
                rw.String(ref onlineLogin);
                rw.String(ref onlinePassword);
                rw.String(ref onlineValidationKey);
                rw.String(ref onlineSupportKey);
                rw.String(ref lastUsedMSAddress);
                rw.String(ref lastUsedMSPath);
                rw.String(ref lastSessionId);
                rw.String(ref league);
                if (v <= 3)
                {
                    rw.Int32(ref u01);
                }
                rw.Int32(ref onlineRemainingNickNamesChangesCount);
                rw.Int32(ref onlinePlanets);
                if (v >= 1)
                {
                    rw.String(ref rSAPublicKey);
                }
            }
            rw.String(ref rSAPrivateKey);
            rw.UInt64(ref u02);
            rw.Int32(ref u03);
            rw.ArrayReadableWritable<CGameBuddy>(ref buddies!);
            rw.UInt64(ref u04);
            rw.ArrayNodeRef_deprec<CGameNetOnlineMessage>(ref inboxMessages!);
            rw.ArrayNodeRef_deprec<CGameNetOnlineMessage>(ref readMessages!);
            rw.ArrayNodeRef_deprec<CGameNetOnlineMessage>(ref outboxMessages!);
            rw.Byte(ref flags2);
            if (v >= 3)
            {
                rw.String(ref u05);
            }
            rw.String(ref avatarName);
            rw.ReadableWritable<SPlayerTagsConfig>(ref playerTagsConfig);
            rw.Boolean(ref receiveNews, asByte: true);
            if (v <= 1)
            {
                rw.Int32(ref u06);
            }
            if (v >= 5)
            {
                rw.Int32(ref eulaVersion);
                if (v >= 8)
                {
                    rw.Int32(ref u07);
                    rw.ArrayReadableWritable<CGameBuddy>(ref buddies!);
                }
            }
        }

        [Chunk(0x0312C000)]
        public partial class Chunk0312C000 : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C000;

            public int Version { get; set; }

            public ulong U01;
            public bool U02;

            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.eulaVersion);
                rw.String(ref n.nickName);
                rw.Byte(ref n.flags);
                if (n.LoginValidated)
                {
                    rw.String(ref n.onlineLogin);
                    rw.String(ref n.onlinePassword);
                    rw.String(ref n.onlineValidationKey);
                    rw.String(ref n.onlineSupportKey);
                    rw.String(ref n.lastUsedMSAddress);
                    rw.String(ref n.lastUsedMSPath);
                    rw.String(ref n.lastSessionId);
                    rw.String(ref n.league);
                    rw.Int32(ref n.onlineRemainingNickNamesChangesCount);
                    rw.Int32(ref n.onlinePlanets);
                    rw.String(ref n.rSAPublicKey);
                }
                rw.String(ref n.rSAPrivateKey);
                rw.UInt64(ref U01);
                if (Version >= 2)
                {
                    rw.Boolean(ref U02);
                    if (Version >= 3)
                    {
                        rw.Int32(ref n.privacyPolicyVersion);
                        rw.Int32(ref n.age);
                    }
                }
            }
        }

        [Chunk(0x0312C001)]
        public partial class Chunk0312C001 : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C001;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref n.description);
                rw.String(ref n.avatarName);
                rw.ReadableWritable<SPlayerTagsConfig>(ref n.playerTagsConfig);
                if (Version >= 2)
                {
                    rw.String(ref n.trigram);
                }
            }
        }

        [Chunk(0x0312C002)]
        public partial class Chunk0312C002 : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C002;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref n.receiveNews, asByte: true);
            }
        }

        [Chunk(0x0312C003)]
        public partial class Chunk0312C003 : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C003;

            public int Version { get; set; }

            public int U01;
            public string? U02;
            public string[]? U03;
            public byte[]? U04;
            public byte[]? U05;

            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.ArrayReadableWritable<CGameBuddy>(ref n.buddies!);
                if (Version >= 3)
                {
                    rw.String(ref U02);
                    if (Version == 4)
                    {
                        rw.ArrayString(ref U03!);
                    }
                    if (Version >= 6)
                    {
                        rw.Data(ref U04);
                        if (Version >= 7)
                        {
                            rw.Data(ref U05);
                        }
                    }
                }
            }
        }

        [Chunk(0x0312C004)]
        public partial class Chunk0312C004 : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C004;

            public int Version { get; set; }

            public string? U01;

            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
            }
        }

        [Chunk(0x0312C005)]
        public partial class Chunk0312C005 : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>
        {
            public override uint Id => 0x0312C005;

        }

        [Chunk(0x0312C006)]
        public partial class Chunk0312C006 : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C006;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Byte(ref n.flags2);
            }
        }

        [Chunk(0x0312C007)]
        public partial class Chunk0312C007 : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C007;

            public int Version { get; set; }

            public string? U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;
            public int U07;
            public bool U08;
            public float U09;
            public float U10;
            public string? U11;

            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
                rw.Int32(ref U07);
                rw.Boolean(ref U08);
                rw.Single(ref U09);
                rw.Single(ref U10);
                rw.String(ref U11);
            }
        }

        [Chunk(0x0312C008)]
        public partial class Chunk0312C008 : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C008;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref n.clubLinkUrl);
            }
        }

        [Chunk(0x0312C009)]
        public partial class Chunk0312C009 : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C009;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Byte(ref n.fameStars);
            }
        }

        [Chunk(0x0312C00A)]
        public partial class Chunk0312C00A : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C00A;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public bool U03;
            public float U04;
            public bool U05;
            public bool U06;
            public float U07;
            public float U08;
            public bool U09;
            public float U10;
            public float U11;
            public float U12;

            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref U02);
                if (Version >= 2)
                {
                    rw.Boolean(ref U03);
                }
                rw.Single(ref U04);
                rw.Boolean(ref U05);
                rw.Boolean(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Boolean(ref U09);
                if (Version >= 3)
                {
                    rw.Single(ref U10);
                }
                rw.Single(ref U11);
                rw.Single(ref U12);
            }
        }

        [Chunk(0x0312C00B)]
        public partial class Chunk0312C00B : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C00B;

            public int Version { get; set; }

            public int U01;
            public float U02;

            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                if (Version >= 1)
                {
                    rw.Single(ref U02);
                }
            }
        }

        [Chunk(0x0312C00C)]
        public partial class Chunk0312C00C : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C00C;

            public int Version { get; set; }

            public string? U01;

            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
                rw.ArrayReadableWritable<YoutubeUpload>(ref n.youtubeUploads!);
            }
        }

        [Chunk(0x0312C00D)]
        public partial class Chunk0312C00D : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C00D;

            public int Version { get; set; }

            public int U01;
            public int U02;

            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
            }
        }

        [Chunk(0x0312C00E)]
        public partial class Chunk0312C00E : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C00E;

            public int Version { get; set; }

            public ulong U01;
            public bool U02;

            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.UInt64(ref U01);
                rw.Boolean(ref U02);
            }
        }

        [Chunk(0x0312C00F)]
        public partial class Chunk0312C00F : SkippableChunk<CGamePlayerProfileChunk_AccountSettings>, IVersionable
        {
            public override uint Id => 0x0312C00F;

            public int Version { get; set; }

            public string? U01;

            public override void ReadWrite(CGamePlayerProfileChunk_AccountSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
            }
        }

        public sealed partial class PlayerTagConfig : IReadableWritable
        {

            private string? tagId;
            public string? TagId { get => tagId; set => tagId = value; }

            private bool isVisibleByOtherPlayers;
            public bool IsVisibleByOtherPlayers { get => isVisibleByOtherPlayers; set => isVisibleByOtherPlayers = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref tagId);
                rw.Boolean(ref isVisibleByOtherPlayers);
            }
        }

        public sealed partial class YoutubeUpload : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref u01);
                rw.String(ref u02);
            }
        }

        public sealed partial class SPlayerTagsConfig : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private PlayerTagConfig[]? playerTags;
            public PlayerTagConfig[]? PlayerTags { get => playerTags; set => playerTags = value; }

            private int[]? u02;
            public int[]? U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.ArrayReadableWritable<PlayerTagConfig>(ref playerTags!);
                rw.Array<int>(ref u02!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0312C000 => new Chunk0312C000(),
            0x0312C001 => new Chunk0312C001(),
            0x0312C002 => new Chunk0312C002(),
            0x0312C003 => new Chunk0312C003(),
            0x0312C004 => new Chunk0312C004(),
            0x0312C005 => new Chunk0312C005(),
            0x0312C006 => new Chunk0312C006(),
            0x0312C007 => new Chunk0312C007(),
            0x0312C008 => new Chunk0312C008(),
            0x0312C009 => new Chunk0312C009(),
            0x0312C00A => new Chunk0312C00A(),
            0x0312C00B => new Chunk0312C00B(),
            0x0312C00C => new Chunk0312C00C(),
            0x0312C00D => new Chunk0312C00D(),
            0x0312C00E => new Chunk0312C00E(),
            0x0312C00F => new Chunk0312C00F(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03052000)]
    public partial class CGameCtnBlockInfoRoad : CGameCtnBlockInfo, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03052000;

        private CGameCtnBlockInfoSlope? slope;
        [AppliedWithChunk<Chunk03052000>]
        public CGameCtnBlockInfoSlope? Slope { get => slopeFile?.GetNode(ref slope) ?? slope; set => slope = value; }
        private Components.GbxRefTableFile? slopeFile;
        public Components.GbxRefTableFile? SlopeFile { get => slopeFile; set => slopeFile = value; }
        public CGameCtnBlockInfoSlope? GetSlope(GbxReadSettings settings = default, bool exceptions = false) => slopeFile?.GetNode(ref slope, settings, exceptions) ?? slope;

        [Chunk(0x03052000)]
        public partial class Chunk03052000 : Chunk<CGameCtnBlockInfoRoad>
        {
            public override uint Id => 0x03052000;


            public override void ReadWrite(CGameCtnBlockInfoRoad n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnBlockInfoSlope>(ref n.slope, ref n.slopeFile);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03052000 => new Chunk03052000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03054000)]
    public partial class CGameCtnBlockInfoSlope : CGameCtnBlockInfo, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03054000;
    }

    [Class(0x03093000)]
    public partial class CGameCtnReplayRecord : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03093000;

        [Chunk(0x03093000, "basic")]
        [ChunkGameVersion(GameVersion.TMPU | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020, 1, 4, 4, 6, 7, 8, 8, 8, 8)]
        public partial class HeaderChunk03093000 : HeaderChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093000;

            public override GameVersion GameVersion => GameVersion.TMPU | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03093001, "xml")]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class HeaderChunk03093001 : HeaderChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093001;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03093002, "author")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class HeaderChunk03093002 : HeaderChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093002;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03093002, "track")]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03093002 : Chunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093002;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03093003, "validation TM1.0")]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU)]
        public partial class Chunk03093003 : Chunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093003;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU;

        }

        [Chunk(0x03093004, "ghosts")]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU)]
        public partial class Chunk03093004 : Chunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093004;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU;

        }

        [Chunk(0x03093005)]
        [ChunkGameVersion(GameVersion.TM10)]
        public partial class Chunk03093005 : Chunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093005;

            public override GameVersion GameVersion => GameVersion.TM10;

        }

        [Chunk(0x03093007)]
        [ChunkGameVersion(GameVersion.TMPU | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT)]
        public partial class Chunk03093007 : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093007;

            public override GameVersion GameVersion => GameVersion.TMPU | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT;

        }

        [Chunk(0x03093008, "game")]
        [ChunkGameVersion(GameVersion.TMPU | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk03093008 : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093008;

            public override GameVersion GameVersion => GameVersion.TMPU | GameVersion.TMSX | GameVersion.TMNESWC;

        }

        [Chunk(0x0309300C, "clip")]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU)]
        public partial class Chunk0309300C : Chunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x0309300C;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU;

        }

        [Chunk(0x0309300D, "validation")]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk0309300D : Chunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x0309300D;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC;

        }

        [Chunk(0x0309300E, "events")]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU)]
        public partial class Chunk0309300E : Chunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x0309300E;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU;

        }

        [Chunk(0x0309300F)]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk0309300F : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x0309300F;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC;

        }

        [Chunk(0x03093010, "simple events display")]
        public partial class Chunk03093010 : Chunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093010;

        }

        [Chunk(0x03093011)]
        [ChunkGameVersion(GameVersion.TMNESWC | GameVersion.TMU)]
        public partial class Chunk03093011 : Chunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093011;

            public override GameVersion GameVersion => GameVersion.TMNESWC | GameVersion.TMU;

        }

        [Chunk(0x03093013)]
        [ChunkGameVersion(GameVersion.TMU)]
        public partial class Chunk03093013 : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093013;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.TMU;

        }

        [Chunk(0x03093014, "ghosts")]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03093014 : Chunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093014;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03093015, "clip")]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03093015 : Chunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093015;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03093018, "author")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03093018 : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093018;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x0309301A, "scenery vortex key")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309301A : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x0309301A;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x0309301B, "player of interest")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309301B : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x0309301B;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x0309301C)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309301C : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x0309301C;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x0309301D, "InterfaceScriptInfos")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309301D : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x0309301D;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x0309301E, "actions")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309301E : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x0309301E;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x0309301F, "AnchoredObjectInfos")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309301F : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x0309301F;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03093020, "item skins and names")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03093020 : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093020;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03093021)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03093021 : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093021;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03093022, "TimedCamVal")]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk03093022 : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093022;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

        }

        [Chunk(0x03093023, "BonusBumpKey")]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk03093023 : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093023;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

        }

        [Chunk(0x03093024, "record data")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020, 1, 1)]
        public partial class Chunk03093024 : Chunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093024;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03093025)]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03093025 : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093025;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03093026, "EntDataSceneUIdsToGhost")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03093026 : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093026;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03093027)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk03093027 : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093027;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x03093028)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk03093028 : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093028;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x03093029)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk03093029 : SkippableChunk<CGameCtnReplayRecord>
        {
            public override uint Id => 0x03093029;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        public sealed partial class InterfaceScriptInfo : IReadable, IWritable
        {
            public string[]? U01 { get; set; }
            public int U02 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                U01 = r.ReadArrayString();
                U02 = r.ReadInt32();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.WriteArray(U01);
                w.Write(U02);
            }
        }

        public sealed partial class EntDataSceneUIdsToGhost : IReadable, IWritable
        {
            public int U01 { get; set; }
            public int U02 { get; set; }
            public int U03 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                U01 = r.ReadInt32();
                U02 = r.ReadInt32();
                U03 = r.ReadInt32();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(U01);
                w.Write(U02);
                w.Write(U03);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03093002 => new Chunk03093002(),
            0x03093003 => new Chunk03093003(),
            0x03093004 => new Chunk03093004(),
            0x03093005 => new Chunk03093005(),
            0x03093007 => new Chunk03093007(),
            0x03093008 => new Chunk03093008(),
            0x0309300C => new Chunk0309300C(),
            0x0309300D => new Chunk0309300D(),
            0x0309300E => new Chunk0309300E(),
            0x0309300F => new Chunk0309300F(),
            0x03093010 => new Chunk03093010(),
            0x03093011 => new Chunk03093011(),
            0x03093013 => new Chunk03093013(),
            0x03093014 => new Chunk03093014(),
            0x03093015 => new Chunk03093015(),
            0x03093018 => new Chunk03093018(),
            0x0309301A => new Chunk0309301A(),
            0x0309301B => new Chunk0309301B(),
            0x0309301C => new Chunk0309301C(),
            0x0309301D => new Chunk0309301D(),
            0x0309301E => new Chunk0309301E(),
            0x0309301F => new Chunk0309301F(),
            0x03093020 => new Chunk03093020(),
            0x03093021 => new Chunk03093021(),
            0x03093022 => new Chunk03093022(),
            0x03093023 => new Chunk03093023(),
            0x03093024 => new Chunk03093024(),
            0x03093025 => new Chunk03093025(),
            0x03093026 => new Chunk03093026(),
            0x03093027 => new Chunk03093027(),
            0x03093028 => new Chunk03093028(),
            0x03093029 => new Chunk03093029(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x030A9000)]
    public partial class CGameCtnMediaBlockTrails : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x030A9000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk030A9000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk030A9000>]
        public TimeSingle End { get => end; set => end = value; }

        [Chunk(0x030A9000)]
        public partial class Chunk030A9000 : Chunk<CGameCtnMediaBlockTrails>
        {
            public override uint Id => 0x030A9000;


            public override void ReadWrite(CGameCtnMediaBlockTrails n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030A9000 => new Chunk030A9000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0312B000)]
    public partial class CGamePlayerProfileChunk : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0312B000;
    }

    [Class(0x03148000)]
    public partial class CGamePlayerProfileChunk_ChallengesStats : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03148000;

        private SChallengeStats[]? challengeStats;
        [AppliedWithChunk<Chunk03148001>]
        public SChallengeStats[]? ChallengeStats { get => challengeStats; set => challengeStats = value; }

        [Chunk(0x03148000)]
        public partial class Chunk03148000 : SkippableChunk<CGamePlayerProfileChunk_ChallengesStats>, IVersionable
        {
            public override uint Id => 0x03148000;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGamePlayerProfileChunk_ChallengesStats n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03148001)]
        public partial class Chunk03148001 : SkippableChunk<CGamePlayerProfileChunk_ChallengesStats>, IVersionable
        {
            public override uint Id => 0x03148001;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_ChallengesStats n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<SChallengeStats>(ref n.challengeStats!, version: Version);
            }
        }

        public sealed partial class SChallengeStats : IReadableWritable
        {

            private Ident? u01;
            public Ident? U01 { get => u01; set => u01 = value; }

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

            private int u15;
            public int U15 { get => u15; set => u15 = value; }

            private int u16;
            public int U16 { get => u16; set => u16 = value; }

            private bool u17;
            public bool U17 { get => u17; set => u17 = value; }

            private bool needsSynchro;
            public bool NeedsSynchro { get => needsSynchro; set => needsSynchro = value; }

            private int u18;
            public int U18 { get => u18; set => u18 = value; }

            private int u19;
            public int U19 { get => u19; set => u19 = value; }

            private int u20;
            public int U20 { get => u20; set => u20 = value; }

            private int u21;
            public int U21 { get => u21; set => u21 = value; }

            private int u22;
            public int U22 { get => u22; set => u22 = value; }

            private int u23;
            public int U23 { get => u23; set => u23 = value; }

            private int u24;
            public int U24 { get => u24; set => u24 = value; }

            private int u25;
            public int U25 { get => u25; set => u25 = value; }

            private int u26;
            public int U26 { get => u26; set => u26 = value; }

            private int u27;
            public int U27 { get => u27; set => u27 = value; }

            private int u28;
            public int U28 { get => u28; set => u28 = value; }

            private int u29;
            public int U29 { get => u29; set => u29 = value; }

            private int u30;
            public int U30 { get => u30; set => u30 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Ident(ref u01);
                if (v >= 2)
                {
                    rw.String(ref u02);
                    rw.Int32(ref u03);
                }
                rw.Int32(ref u04);
                rw.Int32(ref u05);
                rw.Int32(ref u06);
                rw.Int32(ref u07);
                rw.Int32(ref u08);
                rw.Int32(ref u09);
                rw.Int32(ref u10);
                rw.Int32(ref u11);
                rw.Int32(ref u12);
                rw.Int32(ref u13);
                rw.Int32(ref u14);
                rw.Int32(ref u15);
                rw.Int32(ref u16);
                rw.Boolean(ref u17);
                rw.Boolean(ref needsSynchro);
                if (NeedsSynchro)
                {
                    rw.Int32(ref u18);
                    rw.Int32(ref u19);
                    rw.Int32(ref u20);
                    rw.Int32(ref u21);
                    rw.Int32(ref u22);
                    rw.Int32(ref u23);
                    rw.Int32(ref u24);
                    rw.Int32(ref u25);
                    rw.Int32(ref u26);
                    rw.Int32(ref u27);
                    rw.Int32(ref u28);
                    rw.Int32(ref u29);
                    rw.Int32(ref u30);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03148000 => new Chunk03148000(),
            0x03148001 => new Chunk03148001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x030A4000)]
    public partial class CGameCtnMediaBlockCameraEffectShake : CGameCtnMediaBlockCameraEffect, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x030A4000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk030A4000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x030A4000)]
        public partial class Chunk030A4000 : Chunk<CGameCtnMediaBlockCameraEffectShake>
        {
            public override uint Id => 0x030A4000;


            public override void ReadWrite(CGameCtnMediaBlockCameraEffectShake n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float intensity;
            public float Intensity { get => intensity; set => intensity = value; }

            private float speed;
            public float Speed { get => speed; set => speed = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref intensity);
                rw.Single(ref speed);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030A4000 => new Chunk030A4000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03081000)]
    public partial class CGameCtnMediaBlockFxBlurDepth : CGameCtnMediaBlockFx, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03081000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03081001>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x03081001)]
        public partial class Chunk03081001 : Chunk<CGameCtnMediaBlockFxBlurDepth>
        {
            public override uint Id => 0x03081001;


            public override void ReadWrite(CGameCtnMediaBlockFxBlurDepth n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float lensSize;
            public float LensSize { get => lensSize; set => lensSize = value; }

            private bool forceFocus;
            public bool ForceFocus { get => forceFocus; set => forceFocus = value; }

            private float focusZ;
            public float FocusZ { get => focusZ; set => focusZ = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref lensSize);
                rw.Boolean(ref forceFocus);
                rw.Single(ref focusZ);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03081001 => new Chunk03081001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0314C000)]
    public partial class CGameCtnBlockInfoTransition : CGameCtnBlockInfo, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0314C000;
    }

    [Class(0x0303C000)]
    public partial class CGameCtnDecorationTerrainModifier : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0303C000;

        private CPlugGameSkin? remapping;
        [AppliedWithChunk<Chunk0303C000>]
        public CPlugGameSkin? Remapping { get => remappingFile?.GetNode(ref remapping) ?? remapping; set => remapping = value; }
        private Components.GbxRefTableFile? remappingFile;
        public Components.GbxRefTableFile? RemappingFile { get => remappingFile; set => remappingFile = value; }
        public CPlugGameSkin? GetRemapping(GbxReadSettings settings = default, bool exceptions = false) => remappingFile?.GetNode(ref remapping, settings, exceptions) ?? remapping;

        private string? remapFolder;
        [AppliedWithChunk<Chunk0303C000>]
        public string? RemapFolder { get => remapFolder; set => remapFolder = value; }

        private string? idName;
        [AppliedWithChunk<Chunk0303C001>]
        public string? IdName { get => idName; set => idName = value; }

        [Chunk(0x0303C000)]
        public partial class Chunk0303C000 : Chunk<CGameCtnDecorationTerrainModifier>
        {
            public override uint Id => 0x0303C000;


            public override void ReadWrite(CGameCtnDecorationTerrainModifier n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugGameSkin>(ref n.remapping, ref n.remappingFile);
                rw.String(ref n.remapFolder);
            }
        }

        [Chunk(0x0303C001)]
        public partial class Chunk0303C001 : Chunk<CGameCtnDecorationTerrainModifier>
        {
            public override uint Id => 0x0303C001;


            public override void ReadWrite(CGameCtnDecorationTerrainModifier n, GbxReaderWriter rw)
            {
                rw.Id(ref n.idName);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0303C000 => new Chunk0303C000(),
            0x0303C001 => new Chunk0303C001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x031AA000)]
    public partial class CGameCtnMediaBlockDecal2d : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x031AA000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk031AA000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk031AA000>]
        public TimeSingle End { get => end; set => end = value; }

        private PackDesc[]? images;
        [AppliedWithChunk<Chunk031AA000>]
        public PackDesc[]? Images { get => images; set => images = value; }

        private List<Decal>? decals;
        [AppliedWithChunk<Chunk031AA000>]
        public List<Decal>? Decals { get => decals; set => decals = value; }

        [Chunk(0x031AA000)]
        public partial class Chunk031AA000 : Chunk<CGameCtnMediaBlockDecal2d>
        {
            public override uint Id => 0x031AA000;


            public override void ReadWrite(CGameCtnMediaBlockDecal2d n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                rw.ArrayPackDesc(ref n.images!);
                rw.ListReadableWritable<Decal>(ref n.decals!);
            }
        }

        public sealed partial class Decal : IReadableWritable
        {

            private Iso4 u01;
            public Iso4 U01 { get => u01; set => u01 = value; }

            private Vec3 scale;
            public Vec3 Scale { get => scale; set => scale = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private bool u03;
            public bool U03 { get => u03; set => u03 = value; }

            private int u04;
            public int U04 { get => u04; set => u04 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Iso4(ref u01);
                rw.Vec3(ref scale);
                rw.Single(ref u02);
                rw.Boolean(ref u03);
                rw.Int32(ref u04);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x031AA000 => new Chunk031AA000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0306E000)]
    public partial class CGameControlCameraOrbital3d : CGameControlCameraTarget, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0306E000;

        private Vec3 radiusScale;
        [AppliedWithChunk<Chunk0306E001>]
        [AppliedWithChunk<Chunk0306E005>]
        public Vec3 RadiusScale { get => radiusScale; set => radiusScale = value; }

        private Vec2 rotateSpeed;
        [AppliedWithChunk<Chunk0306E001>]
        [AppliedWithChunk<Chunk0306E005>]
        public Vec2 RotateSpeed { get => rotateSpeed; set => rotateSpeed = value; }

        private bool occlusionIsEnable;
        [AppliedWithChunk<Chunk0306E001>]
        [AppliedWithChunk<Chunk0306E005>]
        public bool OcclusionIsEnable { get => occlusionIsEnable; set => occlusionIsEnable = value; }

        private float mouseBorderMoveSize;
        [AppliedWithChunk<Chunk0306E001>]
        [AppliedWithChunk<Chunk0306E005>]
        public float MouseBorderMoveSize { get => mouseBorderMoveSize; set => mouseBorderMoveSize = value; }

        private float occlusionTargetRadius;
        [AppliedWithChunk<Chunk0306E001>]
        [AppliedWithChunk<Chunk0306E005>]
        public float OcclusionTargetRadius { get => occlusionTargetRadius; set => occlusionTargetRadius = value; }

        private float occlusionDistFromHit;
        [AppliedWithChunk<Chunk0306E001>]
        [AppliedWithChunk<Chunk0306E005>]
        public float OcclusionDistFromHit { get => occlusionDistFromHit; set => occlusionDistFromHit = value; }

        private float radius;
        [AppliedWithChunk<Chunk0306E001>]
        [AppliedWithChunk<Chunk0306E005>]
        public float Radius { get => radius; set => radius = value; }

        private float latitude;
        [AppliedWithChunk<Chunk0306E001>]
        [AppliedWithChunk<Chunk0306E005>]
        public float Latitude { get => latitude; set => latitude = value; }

        private float longitude;
        [AppliedWithChunk<Chunk0306E001>]
        [AppliedWithChunk<Chunk0306E005>]
        public float Longitude { get => longitude; set => longitude = value; }

        private float radiusMin;
        [AppliedWithChunk<Chunk0306E001>]
        [AppliedWithChunk<Chunk0306E005>]
        public float RadiusMin { get => radiusMin; set => radiusMin = value; }

        private float radiusMax;
        [AppliedWithChunk<Chunk0306E001>]
        [AppliedWithChunk<Chunk0306E005>]
        public float RadiusMax { get => radiusMax; set => radiusMax = value; }

        private float latitudeMin;
        [AppliedWithChunk<Chunk0306E001>]
        [AppliedWithChunk<Chunk0306E005>]
        public float LatitudeMin { get => latitudeMin; set => latitudeMin = value; }

        private float latitudeMax;
        [AppliedWithChunk<Chunk0306E001>]
        [AppliedWithChunk<Chunk0306E005>]
        public float LatitudeMax { get => latitudeMax; set => latitudeMax = value; }

        private float wheelSensitivity;
        [AppliedWithChunk<Chunk0306E003>]
        [AppliedWithChunk<Chunk0306E005>]
        public float WheelSensitivity { get => wheelSensitivity; set => wheelSensitivity = value; }

        private float fovKeySensitivity;
        [AppliedWithChunk<Chunk0306E004>]
        [AppliedWithChunk<Chunk0306E005>]
        public float FovKeySensitivity { get => fovKeySensitivity; set => fovKeySensitivity = value; }

        private float zoomKeySensitivity;
        [AppliedWithChunk<Chunk0306E006>]
        public float ZoomKeySensitivity { get => zoomKeySensitivity; set => zoomKeySensitivity = value; }

        private float defaultRadius;
        [AppliedWithChunk<Chunk0306E007>]
        public float DefaultRadius { get => defaultRadius; set => defaultRadius = value; }

        [Chunk(0x0306E001)]
        public partial class Chunk0306E001 : Chunk<CGameControlCameraOrbital3d>
        {
            public override uint Id => 0x0306E001;

            public bool U01;
            public bool U02;
            public float U03;
            public float U04;

            public override void ReadWrite(CGameControlCameraOrbital3d n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.radiusScale);
                rw.Vec2(ref n.rotateSpeed);
                rw.Boolean(ref n.occlusionIsEnable);
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
                rw.Single(ref n.mouseBorderMoveSize);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref n.occlusionTargetRadius);
                rw.Single(ref n.occlusionDistFromHit);
                rw.Single(ref n.radius);
                rw.Single(ref n.latitude);
                rw.Single(ref n.longitude);
                rw.Single(ref n.radiusMin);
                rw.Single(ref n.radiusMax);
                rw.Single(ref n.latitudeMin);
                rw.Single(ref n.latitudeMax);
            }
        }

        [Chunk(0x0306E002)]
        public partial class Chunk0306E002 : Chunk<CGameControlCameraOrbital3d>
        {
            public override uint Id => 0x0306E002;

            public float U01;

            public override void ReadWrite(CGameControlCameraOrbital3d n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x0306E003)]
        public partial class Chunk0306E003 : Chunk<CGameControlCameraOrbital3d>
        {
            public override uint Id => 0x0306E003;


            public override void ReadWrite(CGameControlCameraOrbital3d n, GbxReaderWriter rw)
            {
                rw.Single(ref n.wheelSensitivity);
            }
        }

        [Chunk(0x0306E004)]
        public partial class Chunk0306E004 : Chunk<CGameControlCameraOrbital3d>
        {
            public override uint Id => 0x0306E004;


            public override void ReadWrite(CGameControlCameraOrbital3d n, GbxReaderWriter rw)
            {
                rw.Single(ref n.fovKeySensitivity);
            }
        }

        [Chunk(0x0306E005)]
        public partial class Chunk0306E005 : Chunk<CGameControlCameraOrbital3d>
        {
            public override uint Id => 0x0306E005;

            public bool U01;
            public bool U02;
            public float U03;

            public override void ReadWrite(CGameControlCameraOrbital3d n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.radiusScale);
                rw.Vec2(ref n.rotateSpeed);
                rw.Boolean(ref n.occlusionIsEnable);
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
                rw.Single(ref n.mouseBorderMoveSize);
                rw.Single(ref n.occlusionTargetRadius);
                rw.Single(ref n.occlusionDistFromHit);
                rw.Single(ref n.radius);
                rw.Single(ref n.latitude);
                rw.Single(ref n.longitude);
                rw.Single(ref n.radiusMin);
                rw.Single(ref n.radiusMax);
                rw.Single(ref n.latitudeMin);
                rw.Single(ref n.latitudeMax);
                rw.Single(ref U03);
                rw.Single(ref n.wheelSensitivity);
                rw.Single(ref n.fovKeySensitivity);
            }
        }

        [Chunk(0x0306E006)]
        public partial class Chunk0306E006 : Chunk<CGameControlCameraOrbital3d>
        {
            public override uint Id => 0x0306E006;


            public override void ReadWrite(CGameControlCameraOrbital3d n, GbxReaderWriter rw)
            {
                rw.Single(ref n.zoomKeySensitivity);
            }
        }

        [Chunk(0x0306E007)]
        public partial class Chunk0306E007 : Chunk<CGameControlCameraOrbital3d>
        {
            public override uint Id => 0x0306E007;


            public override void ReadWrite(CGameControlCameraOrbital3d n, GbxReaderWriter rw)
            {
                rw.Single(ref n.defaultRadius);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0306E001 => new Chunk0306E001(),
            0x0306E002 => new Chunk0306E002(),
            0x0306E003 => new Chunk0306E003(),
            0x0306E004 => new Chunk0306E004(),
            0x0306E005 => new Chunk0306E005(),
            0x0306E006 => new Chunk0306E006(),
            0x0306E007 => new Chunk0306E007(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0303A000)]
    public partial class CGameCtnDecorationMood : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0303A000;

        private float latitude;
        [AppliedWithChunk<Chunk0303A000>]
        public float Latitude { get => latitude; set => latitude = value; }

        private float longitude;
        [AppliedWithChunk<Chunk0303A000>]
        public float Longitude { get => longitude; set => longitude = value; }

        private float deltaGMT;
        [AppliedWithChunk<Chunk0303A000>]
        public float DeltaGMT { get => deltaGMT; set => deltaGMT = value; }

        private TimeInt32 timeSunRise;
        [AppliedWithChunk<Chunk0303A000>]
        public TimeInt32 TimeSunRise { get => timeSunRise; set => timeSunRise = value; }

        private TimeInt32 timeSunFall;
        [AppliedWithChunk<Chunk0303A000>]
        public TimeInt32 TimeSunFall { get => timeSunFall; set => timeSunFall = value; }

        private float remappedStartDayTime;
        [AppliedWithChunk<Chunk0303A001>]
        [AppliedWithChunk<Chunk0303A012>]
        public float RemappedStartDayTime { get => remappedStartDayTime; set => remappedStartDayTime = value; }

        private CPlugGameSkin? remapping;
        [AppliedWithChunk<Chunk0303A001>]
        [AppliedWithChunk<Chunk0303A012>]
        public CPlugGameSkin? Remapping { get => remappingFile?.GetNode(ref remapping) ?? remapping; set => remapping = value; }
        private Components.GbxRefTableFile? remappingFile;
        public Components.GbxRefTableFile? RemappingFile { get => remappingFile; set => remappingFile = value; }
        public CPlugGameSkin? GetRemapping(GbxReadSettings settings = default, bool exceptions = false) => remappingFile?.GetNode(ref remapping, settings, exceptions) ?? remapping;

        private string? remapFolder;
        [AppliedWithChunk<Chunk0303A001>]
        [AppliedWithChunk<Chunk0303A012>]
        public string? RemapFolder { get => remapFolder; set => remapFolder = value; }

        private int shadowCountCarHuman;
        [AppliedWithChunk<Chunk0303A002>]
        public int ShadowCountCarHuman { get => shadowCountCarHuman; set => shadowCountCarHuman = value; }

        private int shadowCountCarOpponent;
        [AppliedWithChunk<Chunk0303A002>]
        public int ShadowCountCarOpponent { get => shadowCountCarOpponent; set => shadowCountCarOpponent = value; }

        private float shadowCarIntensity;
        [AppliedWithChunk<Chunk0303A002>]
        public float ShadowCarIntensity { get => shadowCarIntensity; set => shadowCarIntensity = value; }

        private bool shadowScene;
        [AppliedWithChunk<Chunk0303A002>]
        public bool ShadowScene { get => shadowScene; set => shadowScene = value; }

        private bool backgroundIsLocallyLighted;
        [AppliedWithChunk<Chunk0303A002>]
        public bool BackgroundIsLocallyLighted { get => backgroundIsLocallyLighted; set => backgroundIsLocallyLighted = value; }

        private bool solidLightAreSkinned;
        [AppliedWithChunk<Chunk0303A003>]
        public bool SolidLightAreSkinned { get => solidLightAreSkinned; set => solidLightAreSkinned = value; }

        private CHmsLightMap? hmsLightMap;
        [AppliedWithChunk<Chunk0303A004>]
        public CHmsLightMap? HmsLightMap { get => hmsLightMapFile?.GetNode(ref hmsLightMap) ?? hmsLightMap; set => hmsLightMap = value; }
        private Components.GbxRefTableFile? hmsLightMapFile;
        public Components.GbxRefTableFile? HmsLightMapFile { get => hmsLightMapFile; set => hmsLightMapFile = value; }
        public CHmsLightMap? GetHmsLightMap(GbxReadSettings settings = default, bool exceptions = false) => hmsLightMapFile?.GetNode(ref hmsLightMap, settings, exceptions) ?? hmsLightMap;

        private CHmsAmbientOcc? hmsAmbientOcc;
        [AppliedWithChunk<Chunk0303A005>]
        public CHmsAmbientOcc? HmsAmbientOcc { get => hmsAmbientOccFile?.GetNode(ref hmsAmbientOcc) ?? hmsAmbientOcc; set => hmsAmbientOcc = value; }
        private Components.GbxRefTableFile? hmsAmbientOccFile;
        public Components.GbxRefTableFile? HmsAmbientOccFile { get => hmsAmbientOccFile; set => hmsAmbientOccFile = value; }
        public CHmsAmbientOcc? GetHmsAmbientOcc(GbxReadSettings settings = default, bool exceptions = false) => hmsAmbientOccFile?.GetNode(ref hmsAmbientOcc, settings, exceptions) ?? hmsAmbientOcc;

        private float sunMoonIntensity;
        [AppliedWithChunk<Chunk0303A006>]
        [AppliedWithChunk<Chunk0303A007>]
        public float SunMoonIntensity { get => sunMoonIntensity; set => sunMoonIntensity = value; }

        private float localLightScale;
        [AppliedWithChunk<Chunk0303A007>]
        public float LocalLightScale { get => localLightScale; set => localLightScale = value; }

        private float toneMapExposureStaticBase;
        [AppliedWithChunk<Chunk0303A00C>]
        public float ToneMapExposureStaticBase { get => toneMapExposureStaticBase; set => toneMapExposureStaticBase = value; }

        private int toneMapFilmCurve;
        [AppliedWithChunk<Chunk0303A00C>]
        public int ToneMapFilmCurve { get => toneMapFilmCurve; set => toneMapFilmCurve = value; }

        private CFuncKeysReal? toneMapAutoExp_FidAvgLumiToKeyValue;
        [AppliedWithChunk<Chunk0303A00C>]
        public CFuncKeysReal? ToneMapAutoExp_FidAvgLumiToKeyValue { get => toneMapAutoExp_FidAvgLumiToKeyValue; set => toneMapAutoExp_FidAvgLumiToKeyValue = value; }

        private Vec3 tech3SpecularFake_ExpScaleMax;
        [AppliedWithChunk<Chunk0303A00F>]
        public Vec3 Tech3SpecularFake_ExpScaleMax { get => tech3SpecularFake_ExpScaleMax; set => tech3SpecularFake_ExpScaleMax = value; }

        private Vec2 tech3SpecularLocal;
        [AppliedWithChunk<Chunk0303A00F>]
        public Vec2 Tech3SpecularLocal { get => tech3SpecularLocal; set => tech3SpecularLocal = value; }

        private Vec3 tech3Bloom;
        [AppliedWithChunk<Chunk0303A00F>]
        public Vec3 Tech3Bloom { get => tech3Bloom; set => tech3Bloom = value; }

        private Vec4 tech3ToneMapAutoExp;
        [AppliedWithChunk<Chunk0303A00F>]
        public Vec4 Tech3ToneMapAutoExp { get => tech3ToneMapAutoExp; set => tech3ToneMapAutoExp = value; }

        private CFuncKeysReal? fxBloom_FidFuncIntensAtHdrNorm;
        [AppliedWithChunk<Chunk0303A00F>]
        public CFuncKeysReal? FxBloom_FidFuncIntensAtHdrNorm { get => fxBloom_FidFuncIntensAtHdrNorm; set => fxBloom_FidFuncIntensAtHdrNorm = value; }

        private bool waterReflectFakeCube;
        [AppliedWithChunk<Chunk0303A00F>]
        public bool WaterReflectFakeCube { get => waterReflectFakeCube; set => waterReflectFakeCube = value; }

        private CPlugFxHdrScales_Tech3? fxHdrScalesT3;
        [AppliedWithChunk<Chunk0303A00F>]
        public CPlugFxHdrScales_Tech3? FxHdrScalesT3 { get => fxHdrScalesT3File?.GetNode(ref fxHdrScalesT3) ?? fxHdrScalesT3; set => fxHdrScalesT3 = value; }
        private Components.GbxRefTableFile? fxHdrScalesT3File;
        public Components.GbxRefTableFile? FxHdrScalesT3File { get => fxHdrScalesT3File; set => fxHdrScalesT3File = value; }
        public CPlugFxHdrScales_Tech3? GetFxHdrScalesT3(GbxReadSettings settings = default, bool exceptions = false) => fxHdrScalesT3File?.GetNode(ref fxHdrScalesT3, settings, exceptions) ?? fxHdrScalesT3;

        private CPlugMoodBlender? moodBlender;
        [AppliedWithChunk<Chunk0303A00F>]
        public CPlugMoodBlender? MoodBlender { get => moodBlenderFile?.GetNode(ref moodBlender) ?? moodBlender; set => moodBlender = value; }
        private Components.GbxRefTableFile? moodBlenderFile;
        public Components.GbxRefTableFile? MoodBlenderFile { get => moodBlenderFile; set => moodBlenderFile = value; }
        public CPlugMoodBlender? GetMoodBlender(GbxReadSettings settings = default, bool exceptions = false) => moodBlenderFile?.GetNode(ref moodBlender, settings, exceptions) ?? moodBlender;

        private bool enableStars;
        [AppliedWithChunk<Chunk0303A012>]
        public bool EnableStars { get => enableStars; set => enableStars = value; }

        private CFuncCloudsSolids? cloudsSolids;
        [AppliedWithChunk<Chunk0303A012>]
        public CFuncCloudsSolids? CloudsSolids { get => cloudsSolidsFile?.GetNode(ref cloudsSolids) ?? cloudsSolids; set => cloudsSolids = value; }
        private Components.GbxRefTableFile? cloudsSolidsFile;
        public Components.GbxRefTableFile? CloudsSolidsFile { get => cloudsSolidsFile; set => cloudsSolidsFile = value; }
        public CFuncCloudsSolids? GetCloudsSolids(GbxReadSettings settings = default, bool exceptions = false) => cloudsSolidsFile?.GetNode(ref cloudsSolids, settings, exceptions) ?? cloudsSolids;

        private CPlugFxLightning? fxLightning;
        [AppliedWithChunk<Chunk0303A012>]
        public CPlugFxLightning? FxLightning { get => fxLightningFile?.GetNode(ref fxLightning) ?? fxLightning; set => fxLightning = value; }
        private Components.GbxRefTableFile? fxLightningFile;
        public Components.GbxRefTableFile? FxLightningFile { get => fxLightningFile; set => fxLightningFile = value; }
        public CPlugFxLightning? GetFxLightning(GbxReadSettings settings = default, bool exceptions = false) => fxLightningFile?.GetNode(ref fxLightning, settings, exceptions) ?? fxLightning;

        private CPlugFxWindOnDecal? fxWindOnDecal;
        [AppliedWithChunk<Chunk0303A012>]
        public CPlugFxWindOnDecal? FxWindOnDecal { get => fxWindOnDecalFile?.GetNode(ref fxWindOnDecal) ?? fxWindOnDecal; set => fxWindOnDecal = value; }
        private Components.GbxRefTableFile? fxWindOnDecalFile;
        public Components.GbxRefTableFile? FxWindOnDecalFile { get => fxWindOnDecalFile; set => fxWindOnDecalFile = value; }
        public CPlugFxWindOnDecal? GetFxWindOnDecal(GbxReadSettings settings = default, bool exceptions = false) => fxWindOnDecalFile?.GetNode(ref fxWindOnDecal, settings, exceptions) ?? fxWindOnDecal;

        private CPlugFxWindOnTreeSprite? fxWindOnTreeSprite;
        [AppliedWithChunk<Chunk0303A012>]
        public CPlugFxWindOnTreeSprite? FxWindOnTreeSprite { get => fxWindOnTreeSpriteFile?.GetNode(ref fxWindOnTreeSprite) ?? fxWindOnTreeSprite; set => fxWindOnTreeSprite = value; }
        private Components.GbxRefTableFile? fxWindOnTreeSpriteFile;
        public Components.GbxRefTableFile? FxWindOnTreeSpriteFile { get => fxWindOnTreeSpriteFile; set => fxWindOnTreeSpriteFile = value; }
        public CPlugFxWindOnTreeSprite? GetFxWindOnTreeSprite(GbxReadSettings settings = default, bool exceptions = false) => fxWindOnTreeSpriteFile?.GetNode(ref fxWindOnTreeSprite, settings, exceptions) ?? fxWindOnTreeSprite;

        private float editorHelperHdrScale;
        [AppliedWithChunk<Chunk0303A013>]
        public float EditorHelperHdrScale { get => editorHelperHdrScale; set => editorHelperHdrScale = value; }

        [Chunk(0x0303A000)]
        public partial class Chunk0303A000 : Chunk<CGameCtnDecorationMood>
        {
            public override uint Id => 0x0303A000;


            public override void ReadWrite(CGameCtnDecorationMood n, GbxReaderWriter rw)
            {
                rw.Single(ref n.latitude);
                rw.Single(ref n.longitude);
                rw.Single(ref n.deltaGMT);
                rw.TimeInt32(ref n.timeSunRise);
                rw.TimeInt32(ref n.timeSunFall);
            }
        }

        [Chunk(0x0303A001)]
        public partial class Chunk0303A001 : Chunk<CGameCtnDecorationMood>
        {
            public override uint Id => 0x0303A001;


            public override void ReadWrite(CGameCtnDecorationMood n, GbxReaderWriter rw)
            {
                rw.Single(ref n.remappedStartDayTime);
                rw.NodeRef<CPlugGameSkin>(ref n.remapping, ref n.remappingFile);
                rw.String(ref n.remapFolder);
            }
        }

        [Chunk(0x0303A002)]
        public partial class Chunk0303A002 : Chunk<CGameCtnDecorationMood>
        {
            public override uint Id => 0x0303A002;


            public override void ReadWrite(CGameCtnDecorationMood n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.shadowCountCarHuman);
                rw.Int32(ref n.shadowCountCarOpponent);
                rw.Single(ref n.shadowCarIntensity);
                rw.Boolean(ref n.shadowScene);
                rw.Boolean(ref n.backgroundIsLocallyLighted);
            }
        }

        [Chunk(0x0303A003)]
        public partial class Chunk0303A003 : Chunk<CGameCtnDecorationMood>
        {
            public override uint Id => 0x0303A003;


            public override void ReadWrite(CGameCtnDecorationMood n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.solidLightAreSkinned);
            }
        }

        [Chunk(0x0303A004)]
        public partial class Chunk0303A004 : Chunk<CGameCtnDecorationMood>
        {
            public override uint Id => 0x0303A004;


            public override void ReadWrite(CGameCtnDecorationMood n, GbxReaderWriter rw)
            {
                rw.NodeRef<CHmsLightMap>(ref n.hmsLightMap, ref n.hmsLightMapFile);
            }
        }

        [Chunk(0x0303A005)]
        public partial class Chunk0303A005 : Chunk<CGameCtnDecorationMood>
        {
            public override uint Id => 0x0303A005;


            public override void ReadWrite(CGameCtnDecorationMood n, GbxReaderWriter rw)
            {
                rw.NodeRef<CHmsAmbientOcc>(ref n.hmsAmbientOcc, ref n.hmsAmbientOccFile);
            }
        }

        [Chunk(0x0303A006)]
        public partial class Chunk0303A006 : Chunk<CGameCtnDecorationMood>
        {
            public override uint Id => 0x0303A006;


            public override void ReadWrite(CGameCtnDecorationMood n, GbxReaderWriter rw)
            {
                rw.Single(ref n.sunMoonIntensity);
            }
        }

        [Chunk(0x0303A007)]
        public partial class Chunk0303A007 : Chunk<CGameCtnDecorationMood>
        {
            public override uint Id => 0x0303A007;


            public override void ReadWrite(CGameCtnDecorationMood n, GbxReaderWriter rw)
            {
                rw.Single(ref n.sunMoonIntensity);
                rw.Single(ref n.localLightScale);
            }
        }

        [Chunk(0x0303A00C)]
        public partial class Chunk0303A00C : Chunk<CGameCtnDecorationMood>
        {
            public override uint Id => 0x0303A00C;

            public Vec3 U01;

            public override void ReadWrite(CGameCtnDecorationMood n, GbxReaderWriter rw)
            {
                rw.Vec3(ref U01);
                rw.Single(ref n.toneMapExposureStaticBase);
                rw.Int32(ref n.toneMapFilmCurve);
                rw.NodeRef<CFuncKeysReal>(ref n.toneMapAutoExp_FidAvgLumiToKeyValue);
            }
        }

        [Chunk(0x0303A00F)]
        public partial class Chunk0303A00F : Chunk<CGameCtnDecorationMood>, IVersionable
        {
            public override uint Id => 0x0303A00F;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnDecorationMood n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Vec3(ref n.tech3SpecularFake_ExpScaleMax);
                rw.Vec2(ref n.tech3SpecularLocal);
                rw.Vec3(ref n.tech3Bloom);
                rw.Vec4(ref n.tech3ToneMapAutoExp);
                rw.NodeRef<CFuncKeysReal>(ref n.fxBloom_FidFuncIntensAtHdrNorm);
                if (Version >= 1)
                {
                    rw.Boolean(ref n.waterReflectFakeCube);
                    if (Version >= 2)
                    {
                        rw.NodeRef<CPlugFxHdrScales_Tech3>(ref n.fxHdrScalesT3, ref n.fxHdrScalesT3File);
                        if (Version >= 3)
                        {
                            rw.NodeRef<CPlugMoodBlender>(ref n.moodBlender, ref n.moodBlenderFile);
                        }
                    }
                }
            }
        }

        [Chunk(0x0303A012)]
        public partial class Chunk0303A012 : Chunk<CGameCtnDecorationMood>, IVersionable
        {
            public override uint Id => 0x0303A012;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnDecorationMood n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref n.remappedStartDayTime);
                rw.Boolean(ref n.isNight);
                rw.NodeRef<CPlugGameSkin>(ref n.remapping, ref n.remappingFile);
                rw.String(ref n.remapFolder);
                rw.Boolean(ref n.enableStars);
                rw.NodeRef<CFuncCloudsSolids>(ref n.cloudsSolids, ref n.cloudsSolidsFile);
                rw.NodeRef<CPlugFxLightning>(ref n.fxLightning, ref n.fxLightningFile);
                rw.NodeRef<CPlugFxWindOnDecal>(ref n.fxWindOnDecal, ref n.fxWindOnDecalFile);
                if (Version >= 1)
                {
                    rw.NodeRef<CPlugFxWindOnTreeSprite>(ref n.fxWindOnTreeSprite, ref n.fxWindOnTreeSpriteFile);
                }
            }
        }

        [Chunk(0x0303A013)]
        public partial class Chunk0303A013 : Chunk<CGameCtnDecorationMood>, IVersionable
        {
            public override uint Id => 0x0303A013;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnDecorationMood n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref n.editorHelperHdrScale);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0303A000 => new Chunk0303A000(),
            0x0303A001 => new Chunk0303A001(),
            0x0303A002 => new Chunk0303A002(),
            0x0303A003 => new Chunk0303A003(),
            0x0303A004 => new Chunk0303A004(),
            0x0303A005 => new Chunk0303A005(),
            0x0303A006 => new Chunk0303A006(),
            0x0303A007 => new Chunk0303A007(),
            0x0303A00C => new Chunk0303A00C(),
            0x0303A00F => new Chunk0303A00F(),
            0x0303A012 => new Chunk0303A012(),
            0x0303A013 => new Chunk0303A013(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0309F000)]
    public partial class CGameCtnMediaBlockCameraSimple : CGameCtnMediaBlockCamera, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x0309F000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk030A1000>]
        [AppliedWithChunk<Chunk030A1002>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x030A1000)]
        public partial class Chunk030A1000 : Chunk<CGameCtnMediaBlockCameraSimple>
        {
            public override uint Id => 0x030A1000;


            public override void ReadWrite(CGameCtnMediaBlockCameraSimple n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        [Chunk(0x030A1001)]
        public partial class Chunk030A1001 : Chunk<CGameCtnMediaBlockCameraSimple>
        {
            public override uint Id => 0x030A1001;

            public int U01;

            public override void ReadWrite(CGameCtnMediaBlockCameraSimple n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x030A1002)]
        public partial class Chunk030A1002 : Chunk<CGameCtnMediaBlockCameraSimple>, IVersionable
        {
            public override uint Id => 0x030A1002;

            public int Version { get; set; }

            public int U01;
            public int U02;
            public bool U03;

            public override void ReadWrite(CGameCtnMediaBlockCameraSimple n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<Key>(ref n.keys!);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                if (Version >= 2)
                {
                    rw.Boolean(ref U03);
                }
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private byte u01;
            public byte U01 { get => u01; set => u01 = value; }

            private Iso4 u02;
            public Iso4 U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Byte(ref u01);
                rw.Iso4(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030A1000 => new Chunk030A1000(),
            0x030A1001 => new Chunk030A1001(),
            0x030A1002 => new Chunk030A1002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03180000)]
    public partial class CGamePlayerProfileChunk_ManiaPlanetStations : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03180000;

        private OldGameStationDesc[]? oldStations;
        [AppliedWithChunk<Chunk03180000>]
        public OldGameStationDesc[]? OldStations { get => oldStations; set => oldStations = value; }

        private DisplayInfo[]? displayInfos;
        [AppliedWithChunk<Chunk03180001>]
        public DisplayInfo[]? DisplayInfos { get => displayInfos; set => displayInfos = value; }

        private bool isFirstLaunch;
        [AppliedWithChunk<Chunk03180001>]
        public bool IsFirstLaunch { get => isFirstLaunch; set => isFirstLaunch = value; }

        private string? latestTitleIdLoaded;
        [AppliedWithChunk<Chunk03180003>]
        public string? LatestTitleIdLoaded { get => latestTitleIdLoaded; set => latestTitleIdLoaded = value; }

        [Chunk(0x03180000, "OldStations")]
        public partial class Chunk03180000 : SkippableChunk<CGamePlayerProfileChunk_ManiaPlanetStations>, IVersionable
        {
            public override uint Id => 0x03180000;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_ManiaPlanetStations n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<OldGameStationDesc>(ref n.oldStations!, version: Version);
            }
        }

        [Chunk(0x03180001)]
        public partial class Chunk03180001 : SkippableChunk<CGamePlayerProfileChunk_ManiaPlanetStations>, IVersionable
        {
            public override uint Id => 0x03180001;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGamePlayerProfileChunk_ManiaPlanetStations n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<DisplayInfo>(ref n.displayInfos!);
                if (Version >= 2)
                {
                    rw.Boolean(ref n.isFirstLaunch);
                    if (Version >= 3)
                    {
                        rw.Int32(ref U01);
                    }
                }
            }
        }

        [Chunk(0x03180002, "Stations")]
        public partial class Chunk03180002 : SkippableChunk<CGamePlayerProfileChunk_ManiaPlanetStations>
        {
            public override uint Id => 0x03180002;

        }

        [Chunk(0x03180003, "LatestTitleIdLoaded")]
        public partial class Chunk03180003 : SkippableChunk<CGamePlayerProfileChunk_ManiaPlanetStations>, IVersionable
        {
            public override uint Id => 0x03180003;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_ManiaPlanetStations n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Id(ref n.latestTitleIdLoaded);
            }
        }

        public sealed partial class DisplayInfo : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private int u04;
            public int U04 { get => u04; set => u04 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
                rw.Int32(ref u04);
            }
        }

        public sealed partial class GameStationDesc : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private string? titleId;
            public string? TitleId { get => titleId; set => titleId = value; }

            private byte[]? checksum;
            public byte[]? Checksum { get => checksum; set => checksum = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private int u04;
            public int U04 { get => u04; set => u04 = value; }

            private int u05;
            public int U05 { get => u05; set => u05 = value; }

            private int u06;
            public int U06 { get => u06; set => u06 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Int32(ref u02);
                rw.Id(ref titleId);
                rw.Data(ref checksum!, 32);
                rw.Int32(ref u03);
                rw.Int32(ref u04);
                rw.Int32(ref u05);
                rw.Int32(ref u06);
            }
        }

        public sealed partial class OldGameStationDesc : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private string? u03;
            public string? U03 { get => u03; set => u03 = value; }

            private int u04;
            public int U04 { get => u04; set => u04 = value; }

            private int u05;
            public int U05 { get => u05; set => u05 = value; }

            private int u06;
            public int U06 { get => u06; set => u06 = value; }

            private int u07;
            public int U07 { get => u07; set => u07 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Int32(ref u02);
                rw.Id(ref u03);
                if (v >= 3)
                {
                    rw.Int32(ref u04);
                }
                if (v <= 2)
                {
                    rw.Int32(ref u05);
                    rw.Int32(ref u06);
                    rw.Int32(ref u07);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03180000 => new Chunk03180000(),
            0x03180001 => new Chunk03180001(),
            0x03180002 => new Chunk03180002(),
            0x03180003 => new Chunk03180003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03101000)]
    public partial class CGameCtnAnchoredObject : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03101000;

        private Ident itemModel = Ident.Empty;
        [AppliedWithChunk<Chunk03101002>]
        public Ident ItemModel { get => itemModel; set => itemModel = value; }

        private Vec3 yawPitchRoll;
        [AppliedWithChunk<Chunk03101002>]
        public Vec3 YawPitchRoll { get => yawPitchRoll; set => yawPitchRoll = value; }

        private Byte3 blockUnitCoord;
        [AppliedWithChunk<Chunk03101002>]
        public Byte3 BlockUnitCoord { get => blockUnitCoord; set => blockUnitCoord = value; }

        private string? anchorTreeId;
        [AppliedWithChunk<Chunk03101002>]
        public string? AnchorTreeId { get => anchorTreeId; set => anchorTreeId = value; }

        private Vec3 absolutePositionInMap;
        [AppliedWithChunk<Chunk03101002>]
        public Vec3 AbsolutePositionInMap { get => absolutePositionInMap; set => absolutePositionInMap = value; }

        private CGameWaypointSpecialProperty? waypointSpecialProperty;
        [AppliedWithChunk<Chunk03101002>]
        public CGameWaypointSpecialProperty? WaypointSpecialProperty { get => waypointSpecialProperty; set => waypointSpecialProperty = value; }

        private short flags;
        [AppliedWithChunk<Chunk03101002>]
        public short Flags { get => flags; set => flags = value; }

        private Vec3 pivotPosition;
        [AppliedWithChunk<Chunk03101002>]
        public Vec3 PivotPosition { get => pivotPosition; set => pivotPosition = value; }

        private float scale;
        [AppliedWithChunk<Chunk03101002>]
        public float Scale { get => scale; set => scale = value; }

        private PackDesc? packDesc;
        [AppliedWithChunk<Chunk03101002>]
        public PackDesc? PackDesc { get => packDesc; set => packDesc = value; }

        [Chunk(0x03101002)]
        public partial class Chunk03101002 : Chunk<CGameCtnAnchoredObject>, IVersionable
        {
            public override uint Id => 0x03101002;

            public int Version { get; set; }

            public int U01;
            public Vec3? U02;
            public Vec3? U03;

            public override void ReadWrite(CGameCtnAnchoredObject n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Ident(ref n.itemModel);
                rw.Vec3(ref n.yawPitchRoll);
                rw.Byte3(ref n.blockUnitCoord);
                rw.Id(ref n.anchorTreeId);
                rw.Vec3(ref n.absolutePositionInMap);
                rw.NodeRef<CGameWaypointSpecialProperty>(ref n.waypointSpecialProperty);
                if (Version <= 4)
                {
                    rw.Int32(ref U01);
                }
                if (Version >= 4)
                {
                    rw.Int16(ref n.flags);
                    if (Version >= 5)
                    {
                        rw.Vec3(ref n.pivotPosition);
                        if (Version >= 6)
                        {
                            rw.Single(ref n.scale);
                            if (Version >= 7)
                            {
                                if ((n.Flags&4)!=0)
                                {
                                    rw.PackDesc(ref n.packDesc);
                                }
                                if (Version >= 8)
                                {
                                    rw.Vec3(ref U02);
                                    rw.Vec3(ref U03);
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x03101004)]
        public partial class Chunk03101004 : SkippableChunk<CGameCtnAnchoredObject>, IVersionable
        {
            public override uint Id => 0x03101004;

            public int Version { get; set; }

            public int U01 = -1;

            public override void ReadWrite(CGameCtnAnchoredObject n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03101005)]
        public partial class Chunk03101005 : SkippableChunk<CGameCtnAnchoredObject>
        {
            public override uint Id => 0x03101005;

            public override bool Ignore => true;

        }

        public enum EPhaseOffset
        {
            None,
            One8th,
            Two8th,
            Three8th,
            Four8th,
            Five8th,
            Six8th,
            Seven8th,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03101002 => new Chunk03101002(),
            0x03101004 => new Chunk03101004(),
            0x03101005 => new Chunk03101005(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0314D000)]
    public partial class CGameCtnZoneTransition : CGameCtnZone, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0314D000;

        private CGameCtnBlockInfoTransition? blockInfoTransition;
        [AppliedWithChunk<Chunk0314D000>]
        public CGameCtnBlockInfoTransition? BlockInfoTransition { get => blockInfoTransitionFile?.GetNode(ref blockInfoTransition) ?? blockInfoTransition; set => blockInfoTransition = value; }
        private Components.GbxRefTableFile? blockInfoTransitionFile;
        public Components.GbxRefTableFile? BlockInfoTransitionFile { get => blockInfoTransitionFile; set => blockInfoTransitionFile = value; }
        public CGameCtnBlockInfoTransition? GetBlockInfoTransition(GbxReadSettings settings = default, bool exceptions = false) => blockInfoTransitionFile?.GetNode(ref blockInfoTransition, settings, exceptions) ?? blockInfoTransition;

        private string? replacementZoneId;
        [AppliedWithChunk<Chunk0314D005>]
        public string? ReplacementZoneId { get => replacementZoneId; set => replacementZoneId = value; }

        private EBorderType border_North;
        [AppliedWithChunk<Chunk0314D008>]
        public EBorderType Border_North { get => border_North; set => border_North = value; }

        private CGameCtnZoneGenealogy? genealogy_North;
        [AppliedWithChunk<Chunk0314D008>]
        public CGameCtnZoneGenealogy? Genealogy_North { get => genealogy_North; set => genealogy_North = value; }

        private EBorderType border_East;
        [AppliedWithChunk<Chunk0314D008>]
        public EBorderType Border_East { get => border_East; set => border_East = value; }

        private CGameCtnZoneGenealogy? genealogy_East;
        [AppliedWithChunk<Chunk0314D008>]
        public CGameCtnZoneGenealogy? Genealogy_East { get => genealogy_East; set => genealogy_East = value; }

        private EBorderType border_South;
        [AppliedWithChunk<Chunk0314D008>]
        public EBorderType Border_South { get => border_South; set => border_South = value; }

        private CGameCtnZoneGenealogy? genealogy_South;
        [AppliedWithChunk<Chunk0314D008>]
        public CGameCtnZoneGenealogy? Genealogy_South { get => genealogy_South; set => genealogy_South = value; }

        private EBorderType border_West;
        [AppliedWithChunk<Chunk0314D008>]
        public EBorderType Border_West { get => border_West; set => border_West = value; }

        private CGameCtnZoneGenealogy? genealogy_West;
        [AppliedWithChunk<Chunk0314D008>]
        public CGameCtnZoneGenealogy? Genealogy_West { get => genealogy_West; set => genealogy_West = value; }

        [Chunk(0x0314D000)]
        public partial class Chunk0314D000 : Chunk<CGameCtnZoneTransition>
        {
            public override uint Id => 0x0314D000;


            public override void ReadWrite(CGameCtnZoneTransition n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnBlockInfoTransition>(ref n.blockInfoTransition, ref n.blockInfoTransitionFile);
            }
        }

        [Chunk(0x0314D005)]
        public partial class Chunk0314D005 : Chunk<CGameCtnZoneTransition>, IVersionable
        {
            public override uint Id => 0x0314D005;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnZoneTransition n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Id(ref n.replacementZoneId);
            }
        }

        [Chunk(0x0314D006)]
        public partial class Chunk0314D006 : Chunk<CGameCtnZoneTransition>, IVersionable
        {
            public override uint Id => 0x0314D006;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameCtnZoneTransition n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0314D007)]
        public partial class Chunk0314D007 : Chunk<CGameCtnZoneTransition>, IVersionable
        {
            public override uint Id => 0x0314D007;

            public int Version { get; set; }

            public string? U01;
            public string? U02;
            public string? U03;

            public override void ReadWrite(CGameCtnZoneTransition n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Id(ref U01);
                rw.Id(ref U02);
                rw.Id(ref U03);
            }
        }

        [Chunk(0x0314D008)]
        public partial class Chunk0314D008 : Chunk<CGameCtnZoneTransition>, IVersionable
        {
            public override uint Id => 0x0314D008;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnZoneTransition n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.EnumInt32<EBorderType>(ref n.border_North);
                rw.Node<CGameCtnZoneGenealogy>(ref n.genealogy_North);
                rw.EnumInt32<EBorderType>(ref n.border_East);
                rw.Node<CGameCtnZoneGenealogy>(ref n.genealogy_East);
                rw.EnumInt32<EBorderType>(ref n.border_South);
                rw.Node<CGameCtnZoneGenealogy>(ref n.genealogy_South);
                rw.EnumInt32<EBorderType>(ref n.border_West);
                rw.Node<CGameCtnZoneGenealogy>(ref n.genealogy_West);
            }
        }

        public enum EBorderType
        {
            Parent,
            ParentToChild,
            ChildToParent,
            Straight,
            Child,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0314D000 => new Chunk0314D000(),
            0x0314D005 => new Chunk0314D005(),
            0x0314D006 => new Chunk0314D006(),
            0x0314D007 => new Chunk0314D007(),
            0x0314D008 => new Chunk0314D008(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0307F000)]
    public abstract partial class CGameCtnMediaBlockFxBlur : CGameCtnMediaBlockFx, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0307F000;
    }

    [Class(0x0308C000)]
    public partial class CGamePlayerProfile : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0308C000;

        private string? onlineLogin;
        [AppliedWithChunk<HeaderChunk0308C000>]
        public string? OnlineLogin { get => onlineLogin; set => onlineLogin = value; }

        private string? onlineSupportKey;
        [AppliedWithChunk<HeaderChunk0308C000>]
        public string? OnlineSupportKey { get => onlineSupportKey; set => onlineSupportKey = value; }

        private string? currentSoloPlaylistName;
        [AppliedWithChunk<Chunk0308C038>]
        public string? CurrentSoloPlaylistName { get => currentSoloPlaylistName; set => currentSoloPlaylistName = value; }

        private string? currentSoloPlaylistPath;
        [AppliedWithChunk<Chunk0308C038>]
        public string? CurrentSoloPlaylistPath { get => currentSoloPlaylistPath; set => currentSoloPlaylistPath = value; }

        private bool autoConnect;
        [AppliedWithChunk<Chunk0308C041>]
        public bool AutoConnect { get => autoConnect; set => autoConnect = value; }

        private VehicleProfile[]? vehicleProfiles;
        [AppliedWithChunk<Chunk0308C043>]
        public VehicleProfile[]? VehicleProfiles { get => vehicleProfiles; set => vehicleProfiles = value; }

        private bool isShowPlayerGhost;
        [AppliedWithChunk<Chunk0308C044>]
        public bool IsShowPlayerGhost { get => isShowPlayerGhost; set => isShowPlayerGhost = value; }

        private CInputBindingsConfig? bindingsConfig;
        [AppliedWithChunk<Chunk0308C04B>]
        public CInputBindingsConfig? BindingsConfig { get => bindingsConfig; set => bindingsConfig = value; }

        private CGameLeague[]? leagues;
        [AppliedWithChunk<Chunk0308C04C>]
        public CGameLeague[]? Leagues { get => leagues; set => leagues = value; }

        private CGameBuddy[]? buddies;
        [AppliedWithChunk<Chunk0308C056>]
        public CGameBuddy[]? Buddies { get => buddies; set => buddies = value; }

        private bool askOpponents;
        [AppliedWithChunk<Chunk0308C058>]
        public bool AskOpponents { get => askOpponents; set => askOpponents = value; }

        private bool lockHigherDifficulties;
        [AppliedWithChunk<Chunk0308C059>]
        public bool LockHigherDifficulties { get => lockHigherDifficulties; set => lockHigherDifficulties = value; }

        private string? profileName;
        [AppliedWithChunk<Chunk0308C05B>]
        public string? ProfileName { get => profileName; set => profileName = value; }

        private CGameCtnMediaShootParams? shootParams;
        [AppliedWithChunk<Chunk0308C05E>]
        public CGameCtnMediaShootParams? ShootParams { get => shootParams; set => shootParams = value; }

        private CInputBindingsConfig? bindingsForCompatConfig;
        [AppliedWithChunk<Chunk0308C062>]
        public CInputBindingsConfig? BindingsForCompatConfig { get => bindingsForCompatConfig; set => bindingsForCompatConfig = value; }

        private bool enableChat;
        [AppliedWithChunk<Chunk0308C063>]
        public bool EnableChat { get => enableChat; set => enableChat = value; }

        private bool enableAvatars;
        [AppliedWithChunk<Chunk0308C063>]
        public bool EnableAvatars { get => enableAvatars; set => enableAvatars = value; }

        private bool enableCarSkinGeom;
        [AppliedWithChunk<Chunk0308C063>]
        public bool EnableCarSkinGeom { get => enableCarSkinGeom; set => enableCarSkinGeom = value; }

        private bool enableUnlimitedHorns;
        [AppliedWithChunk<Chunk0308C063>]
        public bool EnableUnlimitedHorns { get => enableUnlimitedHorns; set => enableUnlimitedHorns = value; }

        private bool unlockAllCheat;
        [AppliedWithChunk<Chunk0308C063>]
        public bool UnlockAllCheat { get => unlockAllCheat; set => unlockAllCheat = value; }

        private PlayerTagConfig[]? playerTags;
        [AppliedWithChunk<Chunk0308C064>]
        public PlayerTagConfig[]? PlayerTags { get => playerTags; set => playerTags = value; }

        private ChallengeOpponent[]? challengeOpponents;
        [AppliedWithChunk<Chunk240B5006>]
        public ChallengeOpponent[]? ChallengeOpponents { get => challengeOpponents; set => challengeOpponents = value; }

        private CampaignUnlock[]? campaignUnlocks;
        [AppliedWithChunk<Chunk240B5007>]
        public CampaignUnlock[]? CampaignUnlocks { get => campaignUnlocks; set => campaignUnlocks = value; }

        [Chunk(0x0308C000)]
        public partial class HeaderChunk0308C000 : HeaderChunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C000;


            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.String(ref n.onlineLogin);
                rw.String(ref n.onlineSupportKey); // Has AllowUnprintableStrings around it, so it can contain any odd character.
            }
        }

        [Chunk(0x0308C038)]
        public partial class Chunk0308C038 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C038;

            public bool U01;
            public Vec3 U02;
            public Vec3 U03;
            public Vec3 U04;
            public Vec3 U05;
            public Vec3 U06;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.String(ref n.currentSoloPlaylistName);
                rw.String(ref n.currentSoloPlaylistPath);
                rw.Boolean(ref U01);
                rw.Vec3(ref U02);
                rw.Vec3(ref U03);
                rw.Vec3(ref U04);
                rw.Vec3(ref U05);
                rw.Vec3(ref U06);
            }
        }

        [Chunk(0x0308C03B, "crypted")]
        public partial class Chunk0308C03B : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C03B;

            public byte U01;
            public byte U02;
            public int U03;
            public int U04;
            public bool U05;
            public int U06;
            public bool U07;
            public int U08;
            public bool U09;
            public int U10;
            public bool U11;
            public bool U12;
            public bool U13;
            public bool U14;
            public bool U15;
            public bool U16;
            public int U17;
            public bool U18;
            public string? U19;
            public bool U20;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Byte(ref U01);
                rw.Byte(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Boolean(ref U05);
                rw.Int32(ref U06);
                rw.Boolean(ref U07);
                rw.Int32(ref U08);
                rw.Boolean(ref U09);
                rw.Int32(ref U10);
                rw.Boolean(ref U11);
                rw.Boolean(ref U12);
                rw.Boolean(ref U13);
                rw.Boolean(ref U14);
                rw.Boolean(ref U15);
                rw.Boolean(ref U16);
                rw.Int32(ref U17);
                rw.Boolean(ref U18);
                rw.String(ref U19);
                rw.Boolean(ref U20);
            }
        }

        [Chunk(0x0308C040)]
        public partial class Chunk0308C040 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C040;

            public DateTime? U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.SystemTime(ref U01);
            }
        }

        [Chunk(0x0308C041)]
        public partial class Chunk0308C041 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C041;


            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.autoConnect);
            }
        }

        [Chunk(0x0308C043)]
        public partial class Chunk0308C043 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C043;


            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<VehicleProfile>(ref n.vehicleProfiles!);
            }
        }

        [Chunk(0x0308C044)]
        public partial class Chunk0308C044 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C044;


            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isShowPlayerGhost);
            }
        }

        [Chunk(0x0308C047)]
        public partial class Chunk0308C047 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C047;


            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CGameNetOnlineMessage>(ref n.inboxMessages!);
                rw.ArrayNodeRef_deprec<CGameNetOnlineMessage>(ref n.readMessages!);
                rw.ArrayNodeRef_deprec<CGameNetOnlineMessage>(ref n.outboxMessages!);
            }
        }

        [Chunk(0x0308C04A)]
        public partial class Chunk0308C04A : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C04A;

            public CSceneMobil[]? U01;
            public int U02;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef<CSceneMobil>(ref U01!); // might be false
                rw.Int32(ref U02);
            }
        }

        [Chunk(0x0308C04B)]
        public partial class Chunk0308C04B : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C04B;


            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.NodeRef<CInputBindingsConfig>(ref n.bindingsConfig);
            }
        }

        [Chunk(0x0308C04C, "LeagueManager")]
        public partial class Chunk0308C04C : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C04C;

            public byte U01;
            public int U02;
            public bool U03;
            public DateTime? U04;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Byte(ref U01);
                rw.Int32(ref U02);
                rw.Boolean(ref U03);
                if (U03)
                {
                    rw.SystemTime(ref U04);
                    rw.ArrayNodeRef_deprec<CGameLeague>(ref n.leagues!);
                }
            }
        }

        [Chunk(0x0308C04D)]
        public partial class Chunk0308C04D : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C04D;

            public DateTime? U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.SystemTime(ref U01);
            }
        }

        [Chunk(0x0308C050)]
        public partial class Chunk0308C050 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C050;

            public int U01;
            public int U02;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
            }
        }

        [Chunk(0x0308C052)]
        public partial class Chunk0308C052 : SkippableChunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C052;

            public string? U01;
            public string? U02;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
                rw.String(ref U02);
            }
        }

        [Chunk(0x0308C053)]
        public partial class Chunk0308C053 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C053;

            public string? U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
            }
        }

        [Chunk(0x0308C054)]
        public partial class Chunk0308C054 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C054;

            public bool U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0308C056)]
        public partial class Chunk0308C056 : Chunk<CGamePlayerProfile>, IVersionable
        {
            public override uint Id => 0x0308C056;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<CGameBuddy>(ref n.buddies!);
            }
        }

        [Chunk(0x0308C058)]
        public partial class Chunk0308C058 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C058;


            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.askOpponents);
            }
        }

        [Chunk(0x0308C059)]
        public partial class Chunk0308C059 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C059;


            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.lockHigherDifficulties);
            }
        }

        [Chunk(0x0308C05A)]
        public partial class Chunk0308C05A : SkippableChunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C05A;

            public float U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x0308C05B)]
        public partial class Chunk0308C05B : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C05B;

            public string? U01;
            public int U02;
            public int U03;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.String(ref n.profileName);
                rw.String(ref n.nickName);
                rw.Id(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
            }
        }

        [Chunk(0x0308C05E)]
        public partial class Chunk0308C05E : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C05E;


            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnMediaShootParams>(ref n.shootParams);
            }
        }

        [Chunk(0x0308C05F)]
        public partial class Chunk0308C05F : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C05F;

            public int U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0308C060)]
        public partial class Chunk0308C060 : SkippableChunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C060;

            public float U01;
            public float U02 = 1;
            public float U03;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
            }
        }

        [Chunk(0x0308C061)]
        public partial class Chunk0308C061 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C061;

            public string? U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
            }
        }

        [Chunk(0x0308C062, "ArchiveBindingsForCompat")]
        public partial class Chunk0308C062 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C062;

            public int U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.NodeRef<CInputBindingsConfig>(ref n.bindingsForCompatConfig);
            }
        }

        [Chunk(0x0308C063)]
        public partial class Chunk0308C063 : SkippableChunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C063;

            public float U01;
            public float U02;
            public float U03;
            public bool U04;
            public bool U05;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.enableChat);
                rw.Boolean(ref n.enableAvatars);
                rw.Boolean(ref n.enableCarSkinGeom);
                rw.Boolean(ref n.enableUnlimitedHorns);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Boolean(ref U04);
                rw.Boolean(ref n.unlockAllCheat);
                rw.Boolean(ref U05);
            }
        }

        [Chunk(0x0308C064, "PlayerTagsConfig")]
        public partial class Chunk0308C064 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C064;

            public int U01;
            public int[]? U02;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.ArrayReadableWritable<PlayerTagConfig>(ref n.playerTags!);
                rw.Array<int>(ref U02!);
            }
        }

        [Chunk(0x0308C065)]
        public partial class Chunk0308C065 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C065;

            public int U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0308C066)]
        public partial class Chunk0308C066 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C066;

            public bool U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0308C068)]
        public partial class Chunk0308C068 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C068;

        }

        [Chunk(0x0308C069)]
        public partial class Chunk0308C069 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C069;

        }

        [Chunk(0x0308C06A)]
        public partial class Chunk0308C06A : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C06A;

            public bool U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0308C06B)]
        public partial class Chunk0308C06B : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C06B;

            public bool U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0308C06C)]
        public partial class Chunk0308C06C : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C06C;

            public int U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0308C07C)]
        public partial class Chunk0308C07C : SkippableChunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C07C;

        }

        [Chunk(0x0308C07E)]
        public partial class Chunk0308C07E : SkippableChunk<CGamePlayerProfile>
        {
            public override uint Id => 0x0308C07E;

        }

        [Chunk(0x240B5003)]
        public partial class Chunk240B5003 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B5003;

            public string? U01;
            public string? U02;
            public string? U03;
            public string? U04;
            public string? U05;
            public string? U06;
            public string? U07;
            public string? U08;
            public string? U09;
            public string? U10;
            public string? U11;
            public string? U12;
            public string? U13;
            public string? U14;
            public string? U15;
            public string? U16;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
                rw.String(ref U02);
                rw.String(ref U03);
                rw.String(ref U04);
                rw.String(ref U05);
                rw.String(ref U06);
                rw.String(ref U07);
                rw.String(ref U08);
                rw.Id(ref U09);
                rw.Id(ref U10);
                rw.Id(ref U11);
                rw.Id(ref U12);
                rw.Id(ref U13);
                rw.Id(ref U14);
                rw.Id(ref U15);
                rw.Id(ref U16);
            }
        }

        [Chunk(0x240B5004)]
        public partial class Chunk240B5004 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B5004;

            public CGameCtnChallenge[]? U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef<CGameCtnChallenge>(ref U01!);
            }
        }

        [Chunk(0x240B5006)]
        public partial class Chunk240B5006 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B5006;


            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<ChallengeOpponent>(ref n.challengeOpponents!);
            }
        }

        [Chunk(0x240B5007)]
        public partial class Chunk240B5007 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B5007;


            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<CampaignUnlock>(ref n.campaignUnlocks!);
            }
        }

        [Chunk(0x240B5009)]
        public partial class Chunk240B5009 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B5009;

            public bool U01;
            public bool U02;
            public int U03;
            public byte[]? U04;
            public byte[]? U05;
            public byte U06;
            public byte U07;
            public byte U08;
            public byte U09;
            public byte U10;
            public int U11;
            public int U12;
            public bool U13;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
                rw.Int32(ref U03);
                if (U03<5)
                {
                    rw.Data(ref U04!, 44);
                    if (U03==1)
                    {
                        rw.Data(ref U05!, 42);
                    }
                }
                rw.Byte(ref U06);
                rw.Byte(ref U07);
                rw.Byte(ref U08);
                rw.Byte(ref U09);
                rw.Byte(ref U10);
                rw.Int32(ref U11);
                rw.Int32(ref U12);
                rw.Boolean(ref U13);
            }
        }

        [Chunk(0x240B500B)]
        public partial class Chunk240B500B : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B500B;

            public CGameCtnCampaign[]? U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CGameCtnCampaign>(ref U01!);
            }
        }

        [Chunk(0x240B500C)]
        public partial class Chunk240B500C : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B500C;

            public Ident[]? U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.ArrayIdent(ref U01!);
            }
        }

        [Chunk(0x240B500D)]
        public partial class Chunk240B500D : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B500D;

            public bool U01;
            public bool U02;
            public bool U03;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
                rw.Boolean(ref U03);
            }
        }

        [Chunk(0x240B500E)]
        public partial class Chunk240B500E : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B500E;

            public int U01;
            public int U02;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
            }
        }

        [Chunk(0x240B500F)]
        public partial class Chunk240B500F : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B500F;

            public int[]? U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Array<int>(ref U01!);
            }
        }

        [Chunk(0x240B5010)]
        public partial class Chunk240B5010 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B5010;

            public bool U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x240B5011)]
        public partial class Chunk240B5011 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B5011;

            public int[]? U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Array<int>(ref U01!);
            }
        }

        [Chunk(0x240B5012)]
        public partial class Chunk240B5012 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B5012;

            public bool U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x240B5013)]
        public partial class Chunk240B5013 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B5013;

            public bool U01;
            public bool U02;
            public bool U03;
            public bool U04;
            public bool U05;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
                rw.Boolean(ref U03);
                rw.Boolean(ref U04);
                rw.Boolean(ref U05);
            }
        }

        [Chunk(0x240B5014)]
        public partial class Chunk240B5014 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B5014;

            public int U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x240B5015)]
        public partial class Chunk240B5015 : Chunk<CGamePlayerProfile>
        {
            public override uint Id => 0x240B5015;

            public SoloChallengesCurrentPage[]? U01;

            public override void ReadWrite(CGamePlayerProfile n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<SoloChallengesCurrentPage>(ref U01!);
            }
        }

        public sealed partial class VehicleProfile : IReadableWritable
        {

            private Ident? u01;
            public Ident? U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

#if NET7_0_OR_GREATER
            private UInt128 u03;
            public UInt128 U03 { get => u03; set => u03 = value; }

#endif
            private int u04;
            public int U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            private float u06;
            public float U06 { get => u06; set => u06 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Ident(ref u01);
                rw.String(ref u02);
#if NET7_0_OR_GREATER
                rw.UInt128(ref u03);
#endif
                rw.Int32(ref u04);
                rw.Single(ref u05);
                rw.Single(ref u06);
            }
        }

        public sealed partial class SoloChallengesCurrentPage : IReadableWritable
        {

            private Int3 u01;
            public Int3 U01 { get => u01; set => u01 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int3(ref u01);
            }
        }

        public sealed partial class CampaignUnlock : IReadableWritable
        {

            private byte u01;
            public byte U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private string? u03;
            public string? U03 { get => u03; set => u03 = value; }

            private bool u04;
            public bool U04 { get => u04; set => u04 = value; }

            private bool u05;
            public bool U05 { get => u05; set => u05 = value; }

            private bool u06;
            public bool U06 { get => u06; set => u06 = value; }

            private bool u07;
            public bool U07 { get => u07; set => u07 = value; }

            private bool u08;
            public bool U08 { get => u08; set => u08 = value; }

            private bool u09;
            public bool U09 { get => u09; set => u09 = value; }

            private int u10;
            public int U10 { get => u10; set => u10 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Byte(ref u01);
                rw.Id(ref u02);
                rw.String(ref u03);
                if (U01==0)
                {
                    rw.Boolean(ref u04);
                    rw.Boolean(ref u05);
                    rw.Boolean(ref u06);
                    rw.Boolean(ref u07);
                    rw.Boolean(ref u08);
                    rw.Boolean(ref u09);
                }
                if (U01!=0)
                {
                    rw.Int32(ref u10);
                }
            }
        }

        public sealed partial class PlayerTagConfig : IReadableWritable
        {

            private string? tagId;
            public string? TagId { get => tagId; set => tagId = value; }

            private bool isVisibleByOtherPlayers;
            public bool IsVisibleByOtherPlayers { get => isVisibleByOtherPlayers; set => isVisibleByOtherPlayers = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref tagId);
                rw.Boolean(ref isVisibleByOtherPlayers);
            }
        }

        public sealed partial class ChallengeOpponent : IReadableWritable
        {

            private byte u01;
            public byte U01 { get => u01; set => u01 = value; }

            private Ident? u02;
            public Ident? U02 { get => u02; set => u02 = value; }

            private int[]? u03;
            public int[]? U03 { get => u03; set => u03 = value; }

            private string[]? u04;
            public string[]? U04 { get => u04; set => u04 = value; }

            private int u05;
            public int U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Byte(ref u01);
                if (U01<2)
                {
                    rw.Ident(ref u02);
                    rw.Array<int>(ref u03!);
                    return;
                }
                rw.Ident(ref u02);
                rw.ArrayId(ref u04!);
                if (U01>=3)
                {
                    rw.Int32(ref u05);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0308C038 => new Chunk0308C038(),
            0x0308C03B => new Chunk0308C03B(),
            0x0308C040 => new Chunk0308C040(),
            0x0308C041 => new Chunk0308C041(),
            0x0308C043 => new Chunk0308C043(),
            0x0308C044 => new Chunk0308C044(),
            0x0308C047 => new Chunk0308C047(),
            0x0308C04A => new Chunk0308C04A(),
            0x0308C04B => new Chunk0308C04B(),
            0x0308C04C => new Chunk0308C04C(),
            0x0308C04D => new Chunk0308C04D(),
            0x0308C050 => new Chunk0308C050(),
            0x0308C052 => new Chunk0308C052(),
            0x0308C053 => new Chunk0308C053(),
            0x0308C054 => new Chunk0308C054(),
            0x0308C056 => new Chunk0308C056(),
            0x0308C058 => new Chunk0308C058(),
            0x0308C059 => new Chunk0308C059(),
            0x0308C05A => new Chunk0308C05A(),
            0x0308C05B => new Chunk0308C05B(),
            0x0308C05E => new Chunk0308C05E(),
            0x0308C05F => new Chunk0308C05F(),
            0x0308C060 => new Chunk0308C060(),
            0x0308C061 => new Chunk0308C061(),
            0x0308C062 => new Chunk0308C062(),
            0x0308C063 => new Chunk0308C063(),
            0x0308C064 => new Chunk0308C064(),
            0x0308C065 => new Chunk0308C065(),
            0x0308C066 => new Chunk0308C066(),
            0x0308C068 => new Chunk0308C068(),
            0x0308C069 => new Chunk0308C069(),
            0x0308C06A => new Chunk0308C06A(),
            0x0308C06B => new Chunk0308C06B(),
            0x0308C06C => new Chunk0308C06C(),
            0x0308C07C => new Chunk0308C07C(),
            0x0308C07E => new Chunk0308C07E(),
            0x240B5003 => new Chunk240B5003(),
            0x240B5004 => new Chunk240B5004(),
            0x240B5006 => new Chunk240B5006(),
            0x240B5007 => new Chunk240B5007(),
            0x240B5009 => new Chunk240B5009(),
            0x240B500B => new Chunk240B500B(),
            0x240B500C => new Chunk240B500C(),
            0x240B500D => new Chunk240B500D(),
            0x240B500E => new Chunk240B500E(),
            0x240B500F => new Chunk240B500F(),
            0x240B5010 => new Chunk240B5010(),
            0x240B5011 => new Chunk240B5011(),
            0x240B5012 => new Chunk240B5012(),
            0x240B5013 => new Chunk240B5013(),
            0x240B5014 => new Chunk240B5014(),
            0x240B5015 => new Chunk240B5015(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0306B000)]
    public partial class CGameControlCamera : CSceneController, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0306B000;

        private Vec3 relativeTargetPos;
        [AppliedWithChunk<Chunk0306B001>]
        public Vec3 RelativeTargetPos { get => relativeTargetPos; set => relativeTargetPos = value; }

        private bool isFirstPerson;
        [AppliedWithChunk<Chunk0306B001>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public bool IsFirstPerson { get => isFirstPerson; set => isFirstPerson = value; }

        private bool canCameraMove;
        [AppliedWithChunk<Chunk0306B001>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public bool CanCameraMove { get => canCameraMove; set => canCameraMove = value; }

        private bool isFollowing;
        [AppliedWithChunk<Chunk0306B001>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public bool IsFollowing { get => isFollowing; set => isFollowing = value; }

        private float maxSpeed;
        [AppliedWithChunk<Chunk0306B001>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float MaxSpeed { get => maxSpeed; set => maxSpeed = value; }

        private float planeDist;
        [AppliedWithChunk<Chunk0306B001>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float PlaneDist { get => planeDist; set => planeDist = value; }

        private float minDist;
        [AppliedWithChunk<Chunk0306B001>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float MinDist { get => minDist; set => minDist = value; }

        private float maxDist;
        [AppliedWithChunk<Chunk0306B001>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float MaxDist { get => maxDist; set => maxDist = value; }

        private float fov;
        [AppliedWithChunk<Chunk0306B001>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float Fov { get => fov; set => fov = value; }

        private float defaultFov;
        [AppliedWithChunk<Chunk0306B001>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float DefaultFov { get => defaultFov; set => defaultFov = value; }

        private bool useForcedLocation;
        [AppliedWithChunk<Chunk0306B001>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public bool UseForcedLocation { get => useForcedLocation; set => useForcedLocation = value; }

        private Iso4 forcedLocation;
        [AppliedWithChunk<Chunk0306B001>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public Iso4 ForcedLocation { get => forcedLocation; set => forcedLocation = value; }

        private bool useOnlyFollowedMobilPosition;
        [AppliedWithChunk<Chunk0306B002>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public bool UseOnlyFollowedMobilPosition { get => useOnlyFollowedMobilPosition; set => useOnlyFollowedMobilPosition = value; }

        private string? name;
        [AppliedWithChunk<Chunk0306B003>]
        [AppliedWithChunk<Chunk0306B004>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00A>]
        public string? Name { get => name; set => name = value; }

        private Vec3 relativeFollowedPos;
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public Vec3 RelativeFollowedPos { get => relativeFollowedPos; set => relativeFollowedPos = value; }

        private float minFov;
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float MinFov { get => minFov; set => minFov = value; }

        private float maxFov;
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float MaxFov { get => maxFov; set => maxFov = value; }

        private bool useForcedUp;
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public bool UseForcedUp { get => useForcedUp; set => useForcedUp = value; }

        private Vec3 forcedUp;
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public Vec3 ForcedUp { get => forcedUp; set => forcedUp = value; }

        private float defaultNearZ;
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float DefaultNearZ { get => defaultNearZ; set => defaultNearZ = value; }

        private float minNearZ;
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float MinNearZ { get => minNearZ; set => minNearZ = value; }

        private float maxNearZ;
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float MaxNearZ { get => maxNearZ; set => maxNearZ = value; }

        private float defaultFarZ;
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float DefaultFarZ { get => defaultFarZ; set => defaultFarZ = value; }

        private float minFarZ;
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float MinFarZ { get => minFarZ; set => minFarZ = value; }

        private float maxFarZ;
        [AppliedWithChunk<Chunk0306B009>]
        [AppliedWithChunk<Chunk0306B00B>]
        public float MaxFarZ { get => maxFarZ; set => maxFarZ = value; }

        [Chunk(0x0306B001)]
        public partial class Chunk0306B001 : Chunk<CGameControlCamera>
        {
            public override uint Id => 0x0306B001;


            public override void ReadWrite(CGameControlCamera n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.relativeTargetPos);
                rw.Boolean(ref n.isFirstPerson);
                rw.Boolean(ref n.canCameraMove);
                rw.Boolean(ref n.isFollowing);
                rw.Single(ref n.maxSpeed);
                rw.Single(ref n.planeDist);
                rw.Single(ref n.minDist);
                rw.Single(ref n.maxDist);
                rw.Single(ref n.fov);
                rw.Single(ref n.defaultFov);
                rw.Boolean(ref n.useForcedLocation);
                rw.Iso4(ref n.forcedLocation);
            }
        }

        [Chunk(0x0306B002)]
        public partial class Chunk0306B002 : Chunk<CGameControlCamera>
        {
            public override uint Id => 0x0306B002;


            public override void ReadWrite(CGameControlCamera n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.useOnlyFollowedMobilPosition);
            }
        }

        [Chunk(0x0306B003)]
        public partial class Chunk0306B003 : Chunk<CGameControlCamera>
        {
            public override uint Id => 0x0306B003;


            public override void ReadWrite(CGameControlCamera n, GbxReaderWriter rw)
            {
                rw.Id(ref n.name);
            }
        }

        [Chunk(0x0306B004)]
        public partial class Chunk0306B004 : Chunk<CGameControlCamera>
        {
            public override uint Id => 0x0306B004;


            public override void ReadWrite(CGameControlCamera n, GbxReaderWriter rw)
            {
                rw.String(ref n.name);
            }
        }

        [Chunk(0x0306B009)]
        public partial class Chunk0306B009 : Chunk<CGameControlCamera>
        {
            public override uint Id => 0x0306B009;

            public bool U01;

            public override void ReadWrite(CGameControlCamera n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.relativeFollowedPos);
                rw.Boolean(ref n.isFirstPerson);
                rw.Boolean(ref n.canCameraMove);
                rw.Boolean(ref n.isFollowing);
                rw.Single(ref n.maxSpeed);
                rw.Single(ref n.planeDist);
                rw.Single(ref n.minDist);
                rw.Single(ref n.maxDist);
                rw.Single(ref n.fov);
                rw.Single(ref n.defaultFov);
                rw.Boolean(ref n.useForcedLocation);
                rw.Iso4(ref n.forcedLocation);
                rw.Boolean(ref n.useOnlyFollowedMobilPosition);
                rw.Id(ref n.name);
                rw.String(ref n.name);
                rw.Single(ref n.minFov);
                rw.Single(ref n.maxFov);
                rw.Boolean(ref n.useForcedUp);
                rw.Vec3(ref n.forcedUp);
                rw.Single(ref n.defaultNearZ);
                rw.Single(ref n.minNearZ);
                rw.Single(ref n.maxNearZ);
                rw.Single(ref n.defaultFarZ);
                rw.Single(ref n.minFarZ);
                rw.Single(ref n.maxFarZ);
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0306B00A)]
        public partial class Chunk0306B00A : Chunk<CGameControlCamera>
        {
            public override uint Id => 0x0306B00A;


            public override void ReadWrite(CGameControlCamera n, GbxReaderWriter rw)
            {
                rw.Id(ref n.name);
            }
        }

        [Chunk(0x0306B00B)]
        public partial class Chunk0306B00B : Chunk<CGameControlCamera>
        {
            public override uint Id => 0x0306B00B;

            public bool U01;

            public override void ReadWrite(CGameControlCamera n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.relativeFollowedPos);
                rw.Boolean(ref n.isFirstPerson);
                rw.Boolean(ref n.canCameraMove);
                rw.Boolean(ref n.isFollowing);
                rw.Single(ref n.maxSpeed);
                rw.Single(ref n.planeDist);
                rw.Single(ref n.minDist);
                rw.Single(ref n.maxDist);
                rw.Single(ref n.fov);
                rw.Single(ref n.defaultFov);
                rw.Boolean(ref n.useForcedLocation);
                rw.Iso4(ref n.forcedLocation);
                rw.Boolean(ref n.useOnlyFollowedMobilPosition);
                rw.Single(ref n.minFov);
                rw.Single(ref n.maxFov);
                rw.Boolean(ref n.useForcedUp);
                rw.Vec3(ref n.forcedUp);
                rw.Single(ref n.defaultNearZ);
                rw.Single(ref n.minNearZ);
                rw.Single(ref n.maxNearZ);
                rw.Single(ref n.defaultFarZ);
                rw.Single(ref n.minFarZ);
                rw.Single(ref n.maxFarZ);
                rw.Boolean(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0306B001 => new Chunk0306B001(),
            0x0306B002 => new Chunk0306B002(),
            0x0306B003 => new Chunk0306B003(),
            0x0306B004 => new Chunk0306B004(),
            0x0306B009 => new Chunk0306B009(),
            0x0306B00A => new Chunk0306B00A(),
            0x0306B00B => new Chunk0306B00B(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03133000)]
    public partial class CGameCtnMediaBlockVehicleLight : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x03133000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk03133000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk03133000>]
        public TimeSingle End { get => end; set => end = value; }

        private int target;
        [AppliedWithChunk<Chunk03133001>]
        public int Target { get => target; set => target = value; }

        [Chunk(0x03133000)]
        public partial class Chunk03133000 : Chunk<CGameCtnMediaBlockVehicleLight>
        {
            public override uint Id => 0x03133000;


            public override void ReadWrite(CGameCtnMediaBlockVehicleLight n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
            }
        }

        [Chunk(0x03133001, "target")]
        public partial class Chunk03133001 : Chunk<CGameCtnMediaBlockVehicleLight>
        {
            public override uint Id => 0x03133001;


            public override void ReadWrite(CGameCtnMediaBlockVehicleLight n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.target);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03133000 => new Chunk03133000(),
            0x03133001 => new Chunk03133001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0307E000)]
    public abstract partial class CGameCtnMediaBlockFx : CGameCtnMediaBlock, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0307E000;
    }

    [Class(0x03147000)]
    public partial class CGamePlayerProfileChunk_GameStats : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03147000;

        private int totalTimePlay;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimePlay { get => totalTimePlay; set => totalTimePlay = value; }

        private int totalTimeInSolo;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInSolo { get => totalTimeInSolo; set => totalTimeInSolo = value; }

        private int totalTimeInSoloRace;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInSoloRace { get => totalTimeInSoloRace; set => totalTimeInSoloRace = value; }

        private int totalTimeInSoloPuzzle;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInSoloPuzzle { get => totalTimeInSoloPuzzle; set => totalTimeInSoloPuzzle = value; }

        private int totalTimeInSoloPlatform;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInSoloPlatform { get => totalTimeInSoloPlatform; set => totalTimeInSoloPlatform = value; }

        private int totalTimeInSoloScript;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInSoloScript { get => totalTimeInSoloScript; set => totalTimeInSoloScript = value; }

        private int totalTimeInSplitScreen;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInSplitScreen { get => totalTimeInSplitScreen; set => totalTimeInSplitScreen = value; }

        private int totalTimeInHotSeat;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInHotSeat { get => totalTimeInHotSeat; set => totalTimeInHotSeat = value; }

        private int totalTimeInNetwork;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInNetwork { get => totalTimeInNetwork; set => totalTimeInNetwork = value; }

        private int totalTimeInNetworkTimeAttack;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInNetworkTimeAttack { get => totalTimeInNetworkTimeAttack; set => totalTimeInNetworkTimeAttack = value; }

        private int totalTimeInNetworkRounds;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInNetworkRounds { get => totalTimeInNetworkRounds; set => totalTimeInNetworkRounds = value; }

        private int totalTimeInNetworkLaps;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInNetworkLaps { get => totalTimeInNetworkLaps; set => totalTimeInNetworkLaps = value; }

        private int totalTimeInNetworkStunts;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInNetworkStunts { get => totalTimeInNetworkStunts; set => totalTimeInNetworkStunts = value; }

        private int totalTimeInNetworkCup;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInNetworkCup { get => totalTimeInNetworkCup; set => totalTimeInNetworkCup = value; }

        private int totalTimeInNetworkScript;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInNetworkScript { get => totalTimeInNetworkScript; set => totalTimeInNetworkScript = value; }

        private int totalTimeInEditChallenge;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInEditChallenge { get => totalTimeInEditChallenge; set => totalTimeInEditChallenge = value; }

        private int totalTimeInEditReplay;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInEditReplay { get => totalTimeInEditReplay; set => totalTimeInEditReplay = value; }

        private int totalTimeInEditSkin;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInEditSkin { get => totalTimeInEditSkin; set => totalTimeInEditSkin = value; }

        private int totalTimeInManiaLink;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalTimeInManiaLink { get => totalTimeInManiaLink; set => totalTimeInManiaLink = value; }

        private int totalNbReset;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalNbReset { get => totalNbReset; set => totalNbReset = value; }

        private int totalNbFinish;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalNbFinish { get => totalNbFinish; set => totalNbFinish = value; }

        private int totalNbChallenges;
        [AppliedWithChunk<Chunk03147000>]
        public int TotalNbChallenges { get => totalNbChallenges; set => totalNbChallenges = value; }

        private int averageTimePlay;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimePlay { get => averageTimePlay; set => averageTimePlay = value; }

        private int averageTimeInSolo;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInSolo { get => averageTimeInSolo; set => averageTimeInSolo = value; }

        private int averageTimeInSoloRace;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInSoloRace { get => averageTimeInSoloRace; set => averageTimeInSoloRace = value; }

        private int averageTimeInSoloPuzzle;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInSoloPuzzle { get => averageTimeInSoloPuzzle; set => averageTimeInSoloPuzzle = value; }

        private int averageTimeInSoloPlatform;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInSoloPlatform { get => averageTimeInSoloPlatform; set => averageTimeInSoloPlatform = value; }

        private int averageTimeInSoloScript;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInSoloScript { get => averageTimeInSoloScript; set => averageTimeInSoloScript = value; }

        private int averageTimeInSplitScreen;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInSplitScreen { get => averageTimeInSplitScreen; set => averageTimeInSplitScreen = value; }

        private int averageTimeInHotSeat;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInHotSeat { get => averageTimeInHotSeat; set => averageTimeInHotSeat = value; }

        private int averageTimeInNetwork;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInNetwork { get => averageTimeInNetwork; set => averageTimeInNetwork = value; }

        private int averageTimeInNetworkTimeAttack;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInNetworkTimeAttack { get => averageTimeInNetworkTimeAttack; set => averageTimeInNetworkTimeAttack = value; }

        private int averageTimeInNetworkRounds;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInNetworkRounds { get => averageTimeInNetworkRounds; set => averageTimeInNetworkRounds = value; }

        private int averageTimeInNetworkLaps;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInNetworkLaps { get => averageTimeInNetworkLaps; set => averageTimeInNetworkLaps = value; }

        private int averageTimeInNetworkStunts;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInNetworkStunts { get => averageTimeInNetworkStunts; set => averageTimeInNetworkStunts = value; }

        private int averageTimeInNetworkCup;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInNetworkCup { get => averageTimeInNetworkCup; set => averageTimeInNetworkCup = value; }

        private int averageTimeInNetworkScript;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInNetworkScript { get => averageTimeInNetworkScript; set => averageTimeInNetworkScript = value; }

        private int averageTimeInEditChallenge;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageTimeInEditChallenge { get => averageTimeInEditChallenge; set => averageTimeInEditChallenge = value; }

        private int averageNbReset;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageNbReset { get => averageNbReset; set => averageNbReset = value; }

        private int averageNbFinish;
        [AppliedWithChunk<Chunk03147000>]
        public int AverageNbFinish { get => averageNbFinish; set => averageNbFinish = value; }

        private int maxTimePlay;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimePlay { get => maxTimePlay; set => maxTimePlay = value; }

        private int maxTimeInSolo;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInSolo { get => maxTimeInSolo; set => maxTimeInSolo = value; }

        private int maxTimeInSoloRace;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInSoloRace { get => maxTimeInSoloRace; set => maxTimeInSoloRace = value; }

        private int maxTimeInSoloPuzzle;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInSoloPuzzle { get => maxTimeInSoloPuzzle; set => maxTimeInSoloPuzzle = value; }

        private int maxTimeInSoloPlatform;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInSoloPlatform { get => maxTimeInSoloPlatform; set => maxTimeInSoloPlatform = value; }

        private int maxTimeInSoloScript;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInSoloScript { get => maxTimeInSoloScript; set => maxTimeInSoloScript = value; }

        private int maxTimeInSplitScreen;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInSplitScreen { get => maxTimeInSplitScreen; set => maxTimeInSplitScreen = value; }

        private int maxTimeInHotSeat;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInHotSeat { get => maxTimeInHotSeat; set => maxTimeInHotSeat = value; }

        private int maxTimeInNetwork;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInNetwork { get => maxTimeInNetwork; set => maxTimeInNetwork = value; }

        private int maxTimeInNetworkTimeAttack;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInNetworkTimeAttack { get => maxTimeInNetworkTimeAttack; set => maxTimeInNetworkTimeAttack = value; }

        private int maxTimeInNetworkRounds;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInNetworkRounds { get => maxTimeInNetworkRounds; set => maxTimeInNetworkRounds = value; }

        private int maxTimeInNetworkLaps;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInNetworkLaps { get => maxTimeInNetworkLaps; set => maxTimeInNetworkLaps = value; }

        private int maxTimeInNetworkStunts;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInNetworkStunts { get => maxTimeInNetworkStunts; set => maxTimeInNetworkStunts = value; }

        private int maxTimeInNetworkCup;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInNetworkCup { get => maxTimeInNetworkCup; set => maxTimeInNetworkCup = value; }

        private int maxTimeInNetworkScript;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInNetworkScript { get => maxTimeInNetworkScript; set => maxTimeInNetworkScript = value; }

        private int maxTimeInEditChallenge;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxTimeInEditChallenge { get => maxTimeInEditChallenge; set => maxTimeInEditChallenge = value; }

        private int maxNbReset;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxNbReset { get => maxNbReset; set => maxNbReset = value; }

        private int maxNbFinish;
        [AppliedWithChunk<Chunk03147000>]
        public int MaxNbFinish { get => maxNbFinish; set => maxNbFinish = value; }

        private string? mostPlayed;
        [AppliedWithChunk<Chunk03147000>]
        public string? MostPlayed { get => mostPlayed; set => mostPlayed = value; }

        private string? mostRaced;
        [AppliedWithChunk<Chunk03147000>]
        public string? MostRaced { get => mostRaced; set => mostRaced = value; }

        private string? mostEdited;
        [AppliedWithChunk<Chunk03147000>]
        public string? MostEdited { get => mostEdited; set => mostEdited = value; }

        private string? mostNetted;
        [AppliedWithChunk<Chunk03147000>]
        public string? MostNetted { get => mostNetted; set => mostNetted = value; }

        [Chunk(0x03147000)]
        public partial class Chunk03147000 : SkippableChunk<CGamePlayerProfileChunk_GameStats>, IVersionable
        {
            public override uint Id => 0x03147000;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGamePlayerProfileChunk_GameStats n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.totalTimePlay);
                rw.Int32(ref n.totalTimeInSolo);
                rw.Int32(ref n.totalTimeInSoloRace);
                rw.Int32(ref n.totalTimeInSoloPuzzle);
                rw.Int32(ref n.totalTimeInSoloPlatform);
                rw.Int32(ref n.totalTimeInSoloScript);
                rw.Int32(ref n.totalTimeInSplitScreen);
                rw.Int32(ref n.totalTimeInHotSeat);
                rw.Int32(ref n.totalTimeInNetwork);
                rw.Int32(ref n.totalTimeInNetworkTimeAttack);
                rw.Int32(ref n.totalTimeInNetworkRounds);
                rw.Int32(ref n.totalTimeInNetworkLaps);
                rw.Int32(ref n.totalTimeInNetworkStunts);
                rw.Int32(ref n.totalTimeInNetworkCup);
                rw.Int32(ref n.totalTimeInNetworkScript);
                rw.Int32(ref n.totalTimeInEditChallenge);
                rw.Int32(ref n.totalTimeInEditReplay);
                rw.Int32(ref n.totalTimeInEditSkin);
                rw.Int32(ref n.totalTimeInManiaLink);
                rw.Int32(ref n.totalNbReset);
                rw.Int32(ref n.totalNbFinish);
                rw.Int32(ref n.totalNbChallenges);
                if (Version >= 2)
                {
                    rw.Int32(ref U01);
                }
                rw.Int32(ref n.averageTimePlay);
                rw.Int32(ref n.averageTimeInSolo);
                rw.Int32(ref n.averageTimeInSoloRace);
                rw.Int32(ref n.averageTimeInSoloPuzzle);
                rw.Int32(ref n.averageTimeInSoloPlatform);
                rw.Int32(ref n.averageTimeInSoloScript);
                rw.Int32(ref n.averageTimeInSplitScreen);
                rw.Int32(ref n.averageTimeInHotSeat);
                rw.Int32(ref n.averageTimeInNetwork);
                rw.Int32(ref n.averageTimeInNetworkTimeAttack);
                rw.Int32(ref n.averageTimeInNetworkRounds);
                rw.Int32(ref n.averageTimeInNetworkLaps);
                rw.Int32(ref n.averageTimeInNetworkStunts);
                rw.Int32(ref n.averageTimeInNetworkCup);
                rw.Int32(ref n.averageTimeInNetworkScript);
                rw.Int32(ref n.averageTimeInEditChallenge);
                rw.Int32(ref n.averageNbReset);
                rw.Int32(ref n.averageNbFinish);
                rw.Int32(ref n.maxTimePlay);
                rw.Int32(ref n.maxTimeInSolo);
                rw.Int32(ref n.maxTimeInSoloRace);
                rw.Int32(ref n.maxTimeInSoloPuzzle);
                rw.Int32(ref n.maxTimeInSoloPlatform);
                rw.Int32(ref n.maxTimeInSoloScript);
                rw.Int32(ref n.maxTimeInSplitScreen);
                rw.Int32(ref n.maxTimeInHotSeat);
                rw.Int32(ref n.maxTimeInNetwork);
                rw.Int32(ref n.maxTimeInNetworkTimeAttack);
                rw.Int32(ref n.maxTimeInNetworkRounds);
                rw.Int32(ref n.maxTimeInNetworkLaps);
                rw.Int32(ref n.maxTimeInNetworkStunts);
                rw.Int32(ref n.maxTimeInNetworkCup);
                rw.Int32(ref n.maxTimeInNetworkScript);
                rw.Int32(ref n.maxTimeInEditChallenge);
                rw.Int32(ref n.maxNbReset);
                rw.Int32(ref n.maxNbFinish);
                rw.String(ref n.mostPlayed);
                rw.String(ref n.mostRaced);
                rw.String(ref n.mostEdited);
                rw.String(ref n.mostNetted);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03147000 => new Chunk03147000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03128000)]
    public partial class CGameCtnMediaBlockBloomHdr : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03128000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03128000>]
        [AppliedWithChunk<Chunk03128001>]
        [AppliedWithChunk<Chunk03128002>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x03128000)]
        public partial class Chunk03128000 : Chunk<CGameCtnMediaBlockBloomHdr>
        {
            public override uint Id => 0x03128000;


            public override void ReadWrite(CGameCtnMediaBlockBloomHdr n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        [Chunk(0x03128001)]
        public partial class Chunk03128001 : Chunk03128000
        {
            public override uint Id => 0x03128001;

        }

        [Chunk(0x03128002)]
        public partial class Chunk03128002 : Chunk03128000
        {
            public override uint Id => 0x03128002;

        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float intensity;
            public float Intensity { get => intensity; set => intensity = value; }

            private float streaksIntensity;
            public float StreaksIntensity { get => streaksIntensity; set => streaksIntensity = value; }

            private float streaksAttenuation;
            public float StreaksAttenuation { get => streaksAttenuation; set => streaksAttenuation = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref intensity);
                rw.Single(ref streaksIntensity);
                rw.Single(ref streaksAttenuation);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03128000 => new Chunk03128000(),
            0x03128001 => new Chunk03128001(),
            0x03128002 => new Chunk03128002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x030AB000)]
    public partial class CGameCtnMediaBlockTransitionFade : CGameCtnMediaBlockTransition, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x030AB000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk030AB000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        private Vec3 color;
        [AppliedWithChunk<Chunk030AB000>]
        public Vec3 Color { get => color; set => color = value; }

        [Chunk(0x030AB000)]
        public partial class Chunk030AB000 : Chunk<CGameCtnMediaBlockTransitionFade>
        {
            public override uint Id => 0x030AB000;

            public float U01;

            public override void ReadWrite(CGameCtnMediaBlockTransitionFade n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
                rw.Vec3(ref n.color);
                rw.Single(ref U01);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float opacity;
            public float Opacity { get => opacity; set => opacity = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref opacity);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030AB000 => new Chunk030AB000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0304F000)]
    public partial class CGameCtnBlockInfoFlat : CGameCtnBlockInfo, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0304F000;
    }

    [Class(0x0304B000)]
    public partial class CGameCtnMediaBlockTriangles2D : CGameCtnMediaBlockTriangles, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0304B000;
    }

    [Class(0x030A3000)]
    public abstract partial class CGameCtnMediaBlockCameraEffect : CGameCtnMediaBlock, IClass
    {
        [Hexadecimal] public static new uint Id => 0x030A3000;
    }

    [Class(0x03340000)]
    public partial class CGameCtnBlockInfoClipVertical : CGameCtnBlockInfoClip, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03340000;

        private string? verticalClipGroupId;
        [AppliedWithChunk<Chunk03340000>]
        public string? VerticalClipGroupId { get => verticalClipGroupId; set => verticalClipGroupId = value; }

        [Chunk(0x03340000)]
        public partial class Chunk03340000 : Chunk<CGameCtnBlockInfoClipVertical>, IVersionable
        {
            public override uint Id => 0x03340000;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnBlockInfoClipVertical n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Id(ref n.verticalClipGroupId);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03340000 => new Chunk03340000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0315D000)]
    public partial class CGameCtnBlockInfoVariantAir : CGameCtnBlockInfoVariant, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0315D000;
    }

    [Class(0x030E5000)]
    public partial class CGameCtnMediaBlockGhost : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x030E5000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private TimeSingle start;
        [AppliedWithChunk<Chunk030E5001>]
        [AppliedWithChunk<Chunk030E5002>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk030E5001>]
        [AppliedWithChunk<Chunk030E5002>]
        public TimeSingle End { get => end; set => end = value; }

        private CGameCtnGhost? ghostModel;
        [AppliedWithChunk<Chunk030E5001>]
        [AppliedWithChunk<Chunk030E5002>]
        public CGameCtnGhost? GhostModel { get => ghostModel; set => ghostModel = value; }

        private float startOffset;
        [AppliedWithChunk<Chunk030E5001>]
        [AppliedWithChunk<Chunk030E5002>]
        public float StartOffset { get => startOffset; set => startOffset = value; }

        private List<Key>? keys;
        [AppliedWithChunk<Chunk030E5002>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        private bool noDamage;
        [AppliedWithChunk<Chunk030E5002>]
        public bool NoDamage { get => noDamage; set => noDamage = value; }

        private bool forceLight;
        [AppliedWithChunk<Chunk030E5002>]
        public bool ForceLight { get => forceLight; set => forceLight = value; }

        private bool forceHue;
        [AppliedWithChunk<Chunk030E5002>]
        public bool ForceHue { get => forceHue; set => forceHue = value; }

        [Chunk(0x030E5001)]
        public partial class Chunk030E5001 : Chunk<CGameCtnMediaBlockGhost>
        {
            public override uint Id => 0x030E5001;


            public override void ReadWrite(CGameCtnMediaBlockGhost n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                rw.NodeRef<CGameCtnGhost>(ref n.ghostModel);
                rw.Single(ref n.startOffset);
            }
        }

        [Chunk(0x030E5002)]
        public partial class Chunk030E5002 : Chunk<CGameCtnMediaBlockGhost>, IVersionable
        {
            public override uint Id => 0x030E5002;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockGhost n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 3)
                {
                    rw.ListReadableWritable<Key>(ref n.keys!);
                }
                if (Version <= 2)
                {
                    rw.TimeSingle(ref n.start);
                    rw.TimeSingle(ref n.end);
                }
                rw.NodeRef<CGameCtnGhost>(ref n.ghostModel);
                rw.Single(ref n.startOffset);
                rw.Boolean(ref n.noDamage);
                rw.Boolean(ref n.forceLight);
                rw.Boolean(ref n.forceHue);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float lightIntensity;
            public float LightIntensity { get => lightIntensity; set => lightIntensity = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref lightIntensity);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030E5001 => new Chunk030E5001(),
            0x030E5002 => new Chunk030E5002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03161000)]
    public partial class CGameCtnMediaBlockCameraEffectScript : CGameCtnMediaBlockCameraEffect, IClass, CGameCtnMediaBlock.IHasTwoKeys, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03161000;
        TimeSingle IHasTwoKeys.Start { get => Start.GetValueOrDefault(); set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End.GetValueOrDefault(); set => End = value; }
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private string script = string.Empty;
        [AppliedWithChunk<Chunk03161000>]
        public string Script { get => script; set => script = value; }

        private TimeSingle? start;
        [AppliedWithChunk<Chunk03161000>]
        public TimeSingle? Start { get => start; set => start = value; }

        private TimeSingle? end;
        [AppliedWithChunk<Chunk03161000>]
        public TimeSingle? End { get => end; set => end = value; }

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03161000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x03161000)]
        public partial class Chunk03161000 : Chunk<CGameCtnMediaBlockCameraEffectScript>, IVersionable
        {
            public override uint Id => 0x03161000;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockCameraEffectScript n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref n.script);
                if (Version == 0)
                {
                    rw.TimeSingleNullable(ref n.start);
                    rw.TimeSingleNullable(ref n.end);
                }
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float a;
            public float A { get => a; set => a = value; }

            private float b;
            public float B { get => b; set => b = value; }

            private float c;
            public float C { get => c; set => c = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref a);
                rw.Single(ref b);
                rw.Single(ref c);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03161000 => new Chunk03161000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03095000)]
    public partial class CGamePlayerOfficialScores : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03095000;

        private TransactionalNatural? globalScore;
        [AppliedWithChunk<Chunk03095000>]
        [AppliedWithChunk<Chunk03095001>]
        public TransactionalNatural? GlobalScore { get => globalScore; set => globalScore = value; }

        private FilteredPlayerRank[]? filteredPlayerRanks;
        [AppliedWithChunk<Chunk03095000>]
        [AppliedWithChunk<Chunk03095001>]
        public FilteredPlayerRank[]? FilteredPlayerRanks { get => filteredPlayerRanks; set => filteredPlayerRanks = value; }

        [Chunk(0x03095000)]
        public partial class Chunk03095000 : Chunk<CGamePlayerOfficialScores>
        {
            public override uint Id => 0x03095000;


            public override void ReadWrite(CGamePlayerOfficialScores n, GbxReaderWriter rw)
            {
                rw.ReadableWritable<TransactionalNatural>(ref n.globalScore);
                rw.ArrayReadableWritable<FilteredPlayerRank>(ref n.filteredPlayerRanks!);
            }
        }

        [Chunk(0x03095001)]
        public partial class Chunk03095001 : Chunk<CGamePlayerOfficialScores>
        {
            public override uint Id => 0x03095001;

            public bool U02;
            public DateTime? U03;
            public byte U04;
            public DateTime? U05;

            public override void ReadWrite(CGamePlayerOfficialScores n, GbxReaderWriter rw)
            {
                rw.ReadableWritable<TransactionalNatural>(ref n.globalScore);
                rw.Boolean(ref U02, asByte: true);
                if (U02)
                {
                    rw.SystemTime(ref U03);
                    rw.Byte(ref U04);
                }
                rw.SystemTime(ref U05);
                rw.ArrayReadableWritable<FilteredPlayerRank>(ref n.filteredPlayerRanks!);
            }
        }

        public sealed partial class TransactionalNatural : IReadableWritable
        {

            private bool u01;
            public bool U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int value;
            public int Value { get => value; set => value = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private bool u04;
            public bool U04 { get => u04; set => u04 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Boolean(ref u01, asByte: true);
                if (U01)
                {
                    rw.Int32(ref u02);
                    rw.Int32(ref value);
                    rw.Int32(ref u03);
                    rw.Boolean(ref u04);
                }
            }
        }

        public sealed partial class FilteredPlayerRank : IReadableWritable
        {

            private string? zone;
            public string? Zone { get => zone; set => zone = value; }

            private bool u01;
            public bool U01 { get => u01; set => u01 = value; }

            private CGameHighScore? score;
            public CGameHighScore? Score { get => score; set => score = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref zone);
                rw.Boolean(ref u01);
                rw.NodeRef<CGameHighScore>(ref score);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03095000 => new Chunk03095000(),
            0x03095001 => new Chunk03095001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0305E000)]
    public partial class CGameCtnZoneFrontier : CGameCtnZone, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0305E000;

        private CGameCtnBlockInfoFrontier? blockInfoFrontier;
        [AppliedWithChunk<Chunk0305E001>]
        public CGameCtnBlockInfoFrontier? BlockInfoFrontier { get => blockInfoFrontierFile?.GetNode(ref blockInfoFrontier) ?? blockInfoFrontier; set => blockInfoFrontier = value; }
        private Components.GbxRefTableFile? blockInfoFrontierFile;
        public Components.GbxRefTableFile? BlockInfoFrontierFile { get => blockInfoFrontierFile; set => blockInfoFrontierFile = value; }
        public CGameCtnBlockInfoFrontier? GetBlockInfoFrontier(GbxReadSettings settings = default, bool exceptions = false) => blockInfoFrontierFile?.GetNode(ref blockInfoFrontier, settings, exceptions) ?? blockInfoFrontier;

        private string? parentZoneId;
        [AppliedWithChunk<Chunk0305E001>]
        public string? ParentZoneId { get => parentZoneId; set => parentZoneId = value; }

        private string? childZoneId;
        [AppliedWithChunk<Chunk0305E001>]
        public string? ChildZoneId { get => childZoneId; set => childZoneId = value; }

        private int blockYOffsetFromParent;
        [AppliedWithChunk<Chunk0305E002>]
        public int BlockYOffsetFromParent { get => blockYOffsetFromParent; set => blockYOffsetFromParent = value; }

        private bool frontierParentBorder_AcceptPylons;
        [AppliedWithChunk<Chunk0305E003>]
        [AppliedWithChunk<Chunk0305E004>]
        public bool FrontierParentBorder_AcceptPylons { get => frontierParentBorder_AcceptPylons; set => frontierParentBorder_AcceptPylons = value; }

        private bool frontierChildBorder_AcceptPylons;
        [AppliedWithChunk<Chunk0305E003>]
        [AppliedWithChunk<Chunk0305E004>]
        public bool FrontierChildBorder_AcceptPylons { get => frontierChildBorder_AcceptPylons; set => frontierChildBorder_AcceptPylons = value; }

        private bool frontierTransitionMiddle_AcceptPylons;
        [AppliedWithChunk<Chunk0305E004>]
        public bool FrontierTransitionMiddle_AcceptPylons { get => frontierTransitionMiddle_AcceptPylons; set => frontierTransitionMiddle_AcceptPylons = value; }

        private bool frontierStraightMiddle_AcceptPylons;
        [AppliedWithChunk<Chunk0305E004>]
        public bool FrontierStraightMiddle_AcceptPylons { get => frontierStraightMiddle_AcceptPylons; set => frontierStraightMiddle_AcceptPylons = value; }

        private CGameCtnZoneFusionInfo[]? compatibleZones;
        [AppliedWithChunk<Chunk0305E005>]
        public CGameCtnZoneFusionInfo[]? CompatibleZones { get => compatibleZones; set => compatibleZones = value; }

        [Chunk(0x0305E001)]
        public partial class Chunk0305E001 : Chunk<CGameCtnZoneFrontier>
        {
            public override uint Id => 0x0305E001;


            public override void ReadWrite(CGameCtnZoneFrontier n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnBlockInfoFrontier>(ref n.blockInfoFrontier, ref n.blockInfoFrontierFile);
                rw.Id(ref n.parentZoneId);
                rw.Id(ref n.childZoneId);
            }
        }

        [Chunk(0x0305E002)]
        public partial class Chunk0305E002 : Chunk<CGameCtnZoneFrontier>
        {
            public override uint Id => 0x0305E002;

            public int U01;

            public override void ReadWrite(CGameCtnZoneFrontier n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref n.blockYOffsetFromParent);
            }
        }

        [Chunk(0x0305E003)]
        public partial class Chunk0305E003 : Chunk<CGameCtnZoneFrontier>
        {
            public override uint Id => 0x0305E003;


            public override void ReadWrite(CGameCtnZoneFrontier n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.frontierParentBorder_AcceptPylons);
                rw.Boolean(ref n.frontierChildBorder_AcceptPylons);
            }
        }

        [Chunk(0x0305E004)]
        public partial class Chunk0305E004 : Chunk0305E003
        {
            public override uint Id => 0x0305E004;


            public override void ReadWrite(CGameCtnZoneFrontier n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.Boolean(ref n.frontierTransitionMiddle_AcceptPylons);
                rw.Boolean(ref n.frontierStraightMiddle_AcceptPylons);
            }
        }

        [Chunk(0x0305E005)]
        public partial class Chunk0305E005 : SkippableChunk<CGameCtnZoneFrontier>
        {
            public override uint Id => 0x0305E005;


            public override void ReadWrite(CGameCtnZoneFrontier n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CGameCtnZoneFusionInfo>(ref n.compatibleZones!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0305E001 => new Chunk0305E001(),
            0x0305E002 => new Chunk0305E002(),
            0x0305E003 => new Chunk0305E003(),
            0x0305E004 => new Chunk0305E004(),
            0x0305E005 => new Chunk0305E005(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0307C000)]
    public abstract partial class CGameCtnMediaBlockCamera : CGameCtnMediaBlock, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0307C000;
    }

    [Class(0x03033000)]
    public partial class CGameCtnCollection : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03033000;

        private bool needUnlock;
        [AppliedWithChunk<HeaderChunk03033001>]
        [AppliedWithChunk<Chunk03033009>]
        public bool NeedUnlock { get => needUnlock; set => needUnlock = value; }

        private string? iconFullName;
        [AppliedWithChunk<HeaderChunk03033001>]
        public string? IconFullName { get => iconFullName; set => iconFullName = value; }

        private string? iconSmallFullName;
        [AppliedWithChunk<HeaderChunk03033001>]
        public string? IconSmallFullName { get => iconSmallFullName; set => iconSmallFullName = value; }

        private int sortIndex;
        [AppliedWithChunk<HeaderChunk03033001>]
        [AppliedWithChunk<Chunk0303300E>]
        public int SortIndex { get => sortIndex; set => sortIndex = value; }

        private string? defaultZoneId;
        [AppliedWithChunk<HeaderChunk03033001>]
        public string? DefaultZoneId { get => defaultZoneId; set => defaultZoneId = value; }

        private Ident? vehicle;
        [AppliedWithChunk<HeaderChunk03033001>]
        [AppliedWithChunk<Chunk03033009>]
        public Ident? Vehicle { get => vehicle; set => vehicle = value; }

        private string? mapFullName;
        [AppliedWithChunk<HeaderChunk03033001>]
        public string? MapFullName { get => mapFullName; set => mapFullName = value; }

        private Rect mapRect;
        [AppliedWithChunk<HeaderChunk03033001>]
        [AppliedWithChunk<Chunk03033018>]
        [AppliedWithChunk<Chunk0303301A>]
        public Rect MapRect { get => mapRect; set => mapRect = value; }

        private Vec2 mapCoordElem;
        [AppliedWithChunk<HeaderChunk03033001>]
        [AppliedWithChunk<HeaderChunk03033001>]
        [AppliedWithChunk<Chunk03033018>]
        [AppliedWithChunk<Chunk0303301A>]
        public Vec2 MapCoordElem { get => mapCoordElem; set => mapCoordElem = value; }

        private Vec2 mapCoordIcon;
        [AppliedWithChunk<HeaderChunk03033001>]
        [AppliedWithChunk<HeaderChunk03033001>]
        [AppliedWithChunk<Chunk03033018>]
        [AppliedWithChunk<Chunk0303301A>]
        public Vec2 MapCoordIcon { get => mapCoordIcon; set => mapCoordIcon = value; }

        private string? loadScreen;
        [AppliedWithChunk<HeaderChunk03033001>]
        public string? LoadScreen { get => loadScreen; set => loadScreen = value; }

        private Vec2 mapCoordDesc;
        [AppliedWithChunk<HeaderChunk03033001>]
        [AppliedWithChunk<Chunk0303301A>]
        public Vec2 MapCoordDesc { get => mapCoordDesc; set => mapCoordDesc = value; }

        private string? longDesc;
        [AppliedWithChunk<HeaderChunk03033001>]
        [AppliedWithChunk<Chunk0303301A>]
        public string? LongDesc { get => longDesc; set => longDesc = value; }

        private string? displayName;
        [AppliedWithChunk<HeaderChunk03033001>]
        [AppliedWithChunk<Chunk03033021>]
        public string? DisplayName { get => displayName; set => displayName = value; }

        private bool isEditable;
        [AppliedWithChunk<HeaderChunk03033001>]
        [AppliedWithChunk<Chunk0303300C>]
        public bool IsEditable { get => isEditable; set => isEditable = value; }

        private string? folderBlockInfo;
        [AppliedWithChunk<HeaderChunk03033002>]
        [AppliedWithChunk<Chunk03033020>]
        public string? FolderBlockInfo { get => folderBlockInfo; set => folderBlockInfo = value; }

        private string? folderItem;
        [AppliedWithChunk<HeaderChunk03033002>]
        [AppliedWithChunk<Chunk03033020>]
        public string? FolderItem { get => folderItem; set => folderItem = value; }

        private string? folderDecoration;
        [AppliedWithChunk<HeaderChunk03033002>]
        [AppliedWithChunk<Chunk03033020>]
        public string? FolderDecoration { get => folderDecoration; set => folderDecoration = value; }

        private string? folderCardEventInfo;
        [AppliedWithChunk<HeaderChunk03033002>]
        public string? FolderCardEventInfo { get => folderCardEventInfo; set => folderCardEventInfo = value; }

        private string? folderMacroBlockInfo;
        [AppliedWithChunk<HeaderChunk03033002>]
        public string? FolderMacroBlockInfo { get => folderMacroBlockInfo; set => folderMacroBlockInfo = value; }

        private string? folderMacroDecals;
        [AppliedWithChunk<HeaderChunk03033002>]
        [AppliedWithChunk<Chunk03033031>]
        public string? FolderMacroDecals { get => folderMacroDecals; set => folderMacroDecals = value; }

        private string? folderMenusIcons;
        [AppliedWithChunk<HeaderChunk03033003>]
        [AppliedWithChunk<Chunk03033020>]
        public string? FolderMenusIcons { get => folderMenusIcons; set => folderMenusIcons = value; }

        private CGameCtnDecoration? defaultDecoration;
        [AppliedWithChunk<Chunk03033008>]
        [AppliedWithChunk<Chunk03033011>]
        public CGameCtnDecoration? DefaultDecoration { get => defaultDecorationFile?.GetNode(ref defaultDecoration) ?? defaultDecoration; set => defaultDecoration = value; }
        private Components.GbxRefTableFile? defaultDecorationFile;
        public Components.GbxRefTableFile? DefaultDecorationFile { get => defaultDecorationFile; set => defaultDecorationFile = value; }
        public CGameCtnDecoration? GetDefaultDecoration(GbxReadSettings settings = default, bool exceptions = false) => defaultDecorationFile?.GetNode(ref defaultDecoration, settings, exceptions) ?? defaultDecoration;

        private External<CGameCtnZone>[]? completeListZoneList;
        [AppliedWithChunk<Chunk03033009>]
        public External<CGameCtnZone>[]? CompleteListZoneList { get => completeListZoneList; set => completeListZoneList = value; }

        private CGameCtnZone? defaultZone;
        [AppliedWithChunk<Chunk03033009>]
        public CGameCtnZone? DefaultZone { get => defaultZoneFile?.GetNode(ref defaultZone) ?? defaultZone; set => defaultZone = value; }
        private Components.GbxRefTableFile? defaultZoneFile;
        public Components.GbxRefTableFile? DefaultZoneFile { get => defaultZoneFile; set => defaultZoneFile = value; }
        public CGameCtnZone? GetDefaultZone(GbxReadSettings settings = default, bool exceptions = false) => defaultZoneFile?.GetNode(ref defaultZone, settings, exceptions) ?? defaultZone;

        private float squareSize;
        [AppliedWithChunk<Chunk03033009>]
        public float SquareSize { get => squareSize; set => squareSize = value; }

        private float squareHeight;
        [AppliedWithChunk<Chunk03033009>]
        public float SquareHeight { get => squareHeight; set => squareHeight = value; }

        private int blocksShadow;
        [AppliedWithChunk<Chunk0303300B>]
        [AppliedWithChunk<Chunk03033016>]
        [AppliedWithChunk<Chunk0303301B>]
        [AppliedWithChunk<Chunk03033024>]
        public int BlocksShadow { get => blocksShadow; set => blocksShadow = value; }

        private ECollectionType collectionType;
        [AppliedWithChunk<Chunk0303300C>]
        public ECollectionType CollectionType { get => collectionType; set => collectionType = value; }

        private float waterTop;
        [AppliedWithChunk<Chunk03033013>]
        [AppliedWithChunk<Chunk0303301E>]
        public float WaterTop { get => waterTop; set => waterTop = value; }

        private float waterBottom;
        [AppliedWithChunk<Chunk03033013>]
        [AppliedWithChunk<Chunk0303301E>]
        public float WaterBottom { get => waterBottom; set => waterBottom = value; }

        private float cameraMinHeight;
        [AppliedWithChunk<Chunk03033013>]
        [AppliedWithChunk<Chunk0303301E>]
        [AppliedWithChunk<Chunk03033038>]
        public float CameraMinHeight { get => cameraMinHeight; set => cameraMinHeight = value; }

        private bool shadowCastBack;
        [AppliedWithChunk<Chunk03033016>]
        [AppliedWithChunk<Chunk0303301B>]
        [AppliedWithChunk<Chunk03033024>]
        public bool ShadowCastBack { get => shadowCastBack; set => shadowCastBack = value; }

        private EBackgroundShadow backgroundShadow;
        [AppliedWithChunk<Chunk03033016>]
        [AppliedWithChunk<Chunk0303301B>]
        [AppliedWithChunk<Chunk03033024>]
        [AppliedWithChunk<Chunk0303303A>]
        public EBackgroundShadow BackgroundShadow { get => backgroundShadow; set => backgroundShadow = value; }

        private float shadowSoftSizeInWorld;
        [AppliedWithChunk<Chunk03033016>]
        [AppliedWithChunk<Chunk0303301B>]
        [AppliedWithChunk<Chunk03033024>]
        [AppliedWithChunk<Chunk0303303A>]
        public float ShadowSoftSizeInWorld { get => shadowSoftSizeInWorld; set => shadowSoftSizeInWorld = value; }

        private EVertexLighting vertexLighting;
        [AppliedWithChunk<Chunk03033016>]
        [AppliedWithChunk<Chunk0303301B>]
        [AppliedWithChunk<Chunk03033024>]
        [AppliedWithChunk<Chunk0303303A>]
        public EVertexLighting VertexLighting { get => vertexLighting; set => vertexLighting = value; }

        private float colorVertexMin;
        [AppliedWithChunk<Chunk03033016>]
        [AppliedWithChunk<Chunk0303301B>]
        [AppliedWithChunk<Chunk03033024>]
        [AppliedWithChunk<Chunk0303303A>]
        public float ColorVertexMin { get => colorVertexMin; set => colorVertexMin = value; }

        private float colorVertexMax;
        [AppliedWithChunk<Chunk03033016>]
        [AppliedWithChunk<Chunk0303301B>]
        [AppliedWithChunk<Chunk03033024>]
        [AppliedWithChunk<Chunk0303303A>]
        public float ColorVertexMax { get => colorVertexMax; set => colorVertexMax = value; }

        private CPlugBitmap? mapFid;
        [AppliedWithChunk<Chunk03033018>]
        [AppliedWithChunk<Chunk0303301A>]
        public CPlugBitmap? MapFid { get => mapFid; set => mapFid = value; }

        private CPlugBitmap? loadScreenFid;
        [AppliedWithChunk<Chunk03033019>]
        public CPlugBitmap? LoadScreenFid { get => loadScreenFidFile?.GetNode(ref loadScreenFid) ?? loadScreenFid; set => loadScreenFid = value; }
        private Components.GbxRefTableFile? loadScreenFidFile;
        public Components.GbxRefTableFile? LoadScreenFidFile { get => loadScreenFidFile; set => loadScreenFidFile = value; }
        public CPlugBitmap? GetLoadScreenFid(GbxReadSettings settings = default, bool exceptions = false) => loadScreenFidFile?.GetNode(ref loadScreenFid, settings, exceptions) ?? loadScreenFid;

        private ZoneString[]? zoneStrings;
        [AppliedWithChunk<Chunk0303301D>]
        public ZoneString[]? ZoneStrings { get => zoneStrings; set => zoneStrings = value; }

        private External<CGameCtnDecorationTerrainModifier>[]? replacementTerrainModifiers;
        [AppliedWithChunk<Chunk0303301D>]
        public External<CGameCtnDecorationTerrainModifier>[]? ReplacementTerrainModifiers { get => replacementTerrainModifiers; set => replacementTerrainModifiers = value; }

        private bool isWaterOutsidePlayField;
        [AppliedWithChunk<Chunk0303301E>]
        public bool IsWaterOutsidePlayField { get => isWaterOutsidePlayField; set => isWaterOutsidePlayField = value; }

        private int[]? particleEmitterModelsFids;
        [AppliedWithChunk<Chunk0303301F>]
        public int[]? ParticleEmitterModelsFids { get => particleEmitterModelsFids; set => particleEmitterModelsFids = value; }

        private bool isWaterMultiHeight;
        [AppliedWithChunk<Chunk03033022>]
        [AppliedWithChunk<Chunk03033038>]
        public bool IsWaterMultiHeight { get => isWaterMultiHeight; set => isWaterMultiHeight = value; }

        private bool? carCanBeDirty;
        [AppliedWithChunk<Chunk03033023>]
        public bool? CarCanBeDirty { get => carCanBeDirty; set => carCanBeDirty = value; }

        private float boardSquareHeight;
        [AppliedWithChunk<Chunk03033027>]
        public float BoardSquareHeight { get => boardSquareHeight; set => boardSquareHeight = value; }

        private float boardSquareBorder;
        [AppliedWithChunk<Chunk03033027>]
        public float BoardSquareBorder { get => boardSquareBorder; set => boardSquareBorder = value; }

        private string? folderAdditionalItem1;
        [AppliedWithChunk<Chunk03033028>]
        public string? FolderAdditionalItem1 { get => folderAdditionalItem1; set => folderAdditionalItem1 = value; }

        private string? folderAdditionalItem2;
        [AppliedWithChunk<Chunk03033029>]
        public string? FolderAdditionalItem2 { get => folderAdditionalItem2; set => folderAdditionalItem2 = value; }

        private string? folderDecalModels;
        [AppliedWithChunk<Chunk0303302A>]
        public string? FolderDecalModels { get => folderDecalModels; set => folderDecalModels = value; }

        private Vec3? tech3TunnelSpecularExpScaleMax;
        [AppliedWithChunk<Chunk0303302F>]
        public Vec3? Tech3TunnelSpecularExpScaleMax { get => tech3TunnelSpecularExpScaleMax; set => tech3TunnelSpecularExpScaleMax = value; }

        private int decalFadeCBlockFullDensity;
        [AppliedWithChunk<Chunk03033033>]
        public int DecalFadeCBlockFullDensity { get => decalFadeCBlockFullDensity; set => decalFadeCBlockFullDensity = value; }

        private CFuncShaderLayerUV? fidFuncShaderCloudsX2;
        [AppliedWithChunk<Chunk03033034>]
        public CFuncShaderLayerUV? FidFuncShaderCloudsX2 { get => fidFuncShaderCloudsX2File?.GetNode(ref fidFuncShaderCloudsX2) ?? fidFuncShaderCloudsX2; set => fidFuncShaderCloudsX2 = value; }
        private Components.GbxRefTableFile? fidFuncShaderCloudsX2File;
        public Components.GbxRefTableFile? FidFuncShaderCloudsX2File { get => fidFuncShaderCloudsX2File; set => fidFuncShaderCloudsX2File = value; }
        public CFuncShaderLayerUV? GetFidFuncShaderCloudsX2(GbxReadSettings settings = default, bool exceptions = false) => fidFuncShaderCloudsX2File?.GetNode(ref fidFuncShaderCloudsX2, settings, exceptions) ?? fidFuncShaderCloudsX2;

        private CPlugBitmap? fidPlugBitmapCloudsX2;
        [AppliedWithChunk<Chunk03033034>]
        public CPlugBitmap? FidPlugBitmapCloudsX2 { get => fidPlugBitmapCloudsX2File?.GetNode(ref fidPlugBitmapCloudsX2) ?? fidPlugBitmapCloudsX2; set => fidPlugBitmapCloudsX2 = value; }
        private Components.GbxRefTableFile? fidPlugBitmapCloudsX2File;
        public Components.GbxRefTableFile? FidPlugBitmapCloudsX2File { get => fidPlugBitmapCloudsX2File; set => fidPlugBitmapCloudsX2File = value; }
        public CPlugBitmap? GetFidPlugBitmapCloudsX2(GbxReadSettings settings = default, bool exceptions = false) => fidPlugBitmapCloudsX2File?.GetNode(ref fidPlugBitmapCloudsX2, settings, exceptions) ?? fidPlugBitmapCloudsX2;

        private CPlugBitmap? vehicleEnvLayerFidBitmap;
        [AppliedWithChunk<Chunk03033034>]
        public CPlugBitmap? VehicleEnvLayerFidBitmap { get => vehicleEnvLayerFidBitmapFile?.GetNode(ref vehicleEnvLayerFidBitmap) ?? vehicleEnvLayerFidBitmap; set => vehicleEnvLayerFidBitmap = value; }
        private Components.GbxRefTableFile? vehicleEnvLayerFidBitmapFile;
        public Components.GbxRefTableFile? VehicleEnvLayerFidBitmapFile { get => vehicleEnvLayerFidBitmapFile; set => vehicleEnvLayerFidBitmapFile = value; }
        public CPlugBitmap? GetVehicleEnvLayerFidBitmap(GbxReadSettings settings = default, bool exceptions = false) => vehicleEnvLayerFidBitmapFile?.GetNode(ref vehicleEnvLayerFidBitmap, settings, exceptions) ?? vehicleEnvLayerFidBitmap;

        private EVehicleEnvLayer vehicleEnvLayer;
        [AppliedWithChunk<Chunk03033034>]
        public EVehicleEnvLayer VehicleEnvLayer { get => vehicleEnvLayer; set => vehicleEnvLayer = value; }

        private CPlugFogMatter? offZoneFogMatter;
        [AppliedWithChunk<Chunk03033036>]
        public CPlugFogMatter? OffZoneFogMatter { get => offZoneFogMatterFile?.GetNode(ref offZoneFogMatter) ?? offZoneFogMatter; set => offZoneFogMatter = value; }
        private Components.GbxRefTableFile? offZoneFogMatterFile;
        public Components.GbxRefTableFile? OffZoneFogMatterFile { get => offZoneFogMatterFile; set => offZoneFogMatterFile = value; }
        public CPlugFogMatter? GetOffZoneFogMatter(GbxReadSettings settings = default, bool exceptions = false) => offZoneFogMatterFile?.GetNode(ref offZoneFogMatter, settings, exceptions) ?? offZoneFogMatter;

        private float terrainHeightOffset;
        [AppliedWithChunk<Chunk03033037>]
        public float TerrainHeightOffset { get => terrainHeightOffset; set => terrainHeightOffset = value; }

        private Water? water1;
        [AppliedWithChunk<Chunk03033038>]
        [AppliedWithChunk<Chunk03033038>]
        [AppliedWithChunk<Chunk03033038>]
        public Water? Water1 { get => water1; set => water1 = value; }

        private Water? water2;
        [AppliedWithChunk<Chunk03033038>]
        [AppliedWithChunk<Chunk03033038>]
        public Water? Water2 { get => water2; set => water2 = value; }

        private Water? water3;
        [AppliedWithChunk<Chunk03033038>]
        public Water? Water3 { get => water3; set => water3 = value; }

        private Water? water4;
        [AppliedWithChunk<Chunk03033038>]
        public Water? Water4 { get => water4; set => water4 = value; }

        private CPlugMaterialWaterArray? waterArray;
        [AppliedWithChunk<Chunk03033038>]
        public CPlugMaterialWaterArray? WaterArray { get => waterArray; set => waterArray = value; }

        private CPlugBitmap? waterGBitmapNormal;
        [AppliedWithChunk<Chunk03033038>]
        public CPlugBitmap? WaterGBitmapNormal { get => waterGBitmapNormalFile?.GetNode(ref waterGBitmapNormal) ?? waterGBitmapNormal; set => waterGBitmapNormal = value; }
        private Components.GbxRefTableFile? waterGBitmapNormalFile;
        public Components.GbxRefTableFile? WaterGBitmapNormalFile { get => waterGBitmapNormalFile; set => waterGBitmapNormalFile = value; }
        public CPlugBitmap? GetWaterGBitmapNormal(GbxReadSettings settings = default, bool exceptions = false) => waterGBitmapNormalFile?.GetNode(ref waterGBitmapNormal, settings, exceptions) ?? waterGBitmapNormal;

        private float waterGBumpSpeedUV;
        [AppliedWithChunk<Chunk03033038>]
        public float WaterGBumpSpeedUV { get => waterGBumpSpeedUV; set => waterGBumpSpeedUV = value; }

        private float waterGBumpScaleUV;
        [AppliedWithChunk<Chunk03033038>]
        public float WaterGBumpScaleUV { get => waterGBumpScaleUV; set => waterGBumpScaleUV = value; }

        private float waterGBumpScale;
        [AppliedWithChunk<Chunk03033038>]
        public float WaterGBumpScale { get => waterGBumpScale; set => waterGBumpScale = value; }

        private float waterGRefracPertub;
        [AppliedWithChunk<Chunk03033038>]
        public float WaterGRefracPertub { get => waterGRefracPertub; set => waterGRefracPertub = value; }

        private float waterFogClampAboveDist;
        [AppliedWithChunk<Chunk03033038>]
        public float WaterFogClampAboveDist { get => waterFogClampAboveDist; set => waterFogClampAboveDist = value; }

        private CMwNod? itemPlacementGroups;
        [AppliedWithChunk<Chunk03033039>]
        public CMwNod? ItemPlacementGroups { get => itemPlacementGroupsFile?.GetNode(ref itemPlacementGroups) ?? itemPlacementGroups; set => itemPlacementGroups = value; }
        private Components.GbxRefTableFile? itemPlacementGroupsFile;
        public Components.GbxRefTableFile? ItemPlacementGroupsFile { get => itemPlacementGroupsFile; set => itemPlacementGroupsFile = value; }
        public CMwNod? GetItemPlacementGroups(GbxReadSettings settings = default, bool exceptions = false) => itemPlacementGroupsFile?.GetNode(ref itemPlacementGroups, settings, exceptions) ?? itemPlacementGroups;

        private CMwNod? adnRandomGenList;
        [AppliedWithChunk<Chunk03033039>]
        public CMwNod? AdnRandomGenList { get => adnRandomGenList; set => adnRandomGenList = value; }

        private CMwNod? fidBlockInfoGroups;
        [AppliedWithChunk<Chunk03033039>]
        public CMwNod? FidBlockInfoGroups { get => fidBlockInfoGroupsFile?.GetNode(ref fidBlockInfoGroups) ?? fidBlockInfoGroups; set => fidBlockInfoGroups = value; }
        private Components.GbxRefTableFile? fidBlockInfoGroupsFile;
        public Components.GbxRefTableFile? FidBlockInfoGroupsFile { get => fidBlockInfoGroupsFile; set => fidBlockInfoGroupsFile = value; }
        public CMwNod? GetFidBlockInfoGroups(GbxReadSettings settings = default, bool exceptions = false) => fidBlockInfoGroupsFile?.GetNode(ref fidBlockInfoGroups, settings, exceptions) ?? fidBlockInfoGroups;

        private CMwNod? fidBlockInfoInventory;
        [AppliedWithChunk<Chunk03033039>]
        public CMwNod? FidBlockInfoInventory { get => fidBlockInfoInventoryFile?.GetNode(ref fidBlockInfoInventory) ?? fidBlockInfoInventory; set => fidBlockInfoInventory = value; }
        private Components.GbxRefTableFile? fidBlockInfoInventoryFile;
        public Components.GbxRefTableFile? FidBlockInfoInventoryFile { get => fidBlockInfoInventoryFile; set => fidBlockInfoInventoryFile = value; }
        public CMwNod? GetFidBlockInfoInventory(GbxReadSettings settings = default, bool exceptions = false) => fidBlockInfoInventoryFile?.GetNode(ref fidBlockInfoInventory, settings, exceptions) ?? fidBlockInfoInventory;

        private CMwNod? fidItemModelInventory;
        [AppliedWithChunk<Chunk03033039>]
        public CMwNod? FidItemModelInventory { get => fidItemModelInventoryFile?.GetNode(ref fidItemModelInventory) ?? fidItemModelInventory; set => fidItemModelInventory = value; }
        private Components.GbxRefTableFile? fidItemModelInventoryFile;
        public Components.GbxRefTableFile? FidItemModelInventoryFile { get => fidItemModelInventoryFile; set => fidItemModelInventoryFile = value; }
        public CMwNod? GetFidItemModelInventory(GbxReadSettings settings = default, bool exceptions = false) => fidItemModelInventoryFile?.GetNode(ref fidItemModelInventory, settings, exceptions) ?? fidItemModelInventory;

        private CPlugFileImg? blockSkins_Default_FidAdvertisement1x1;
        [AppliedWithChunk<Chunk03033039>]
        public CPlugFileImg? BlockSkins_Default_FidAdvertisement1x1 { get => blockSkins_Default_FidAdvertisement1x1File?.GetNode(ref blockSkins_Default_FidAdvertisement1x1) ?? blockSkins_Default_FidAdvertisement1x1; set => blockSkins_Default_FidAdvertisement1x1 = value; }
        private Components.GbxRefTableFile? blockSkins_Default_FidAdvertisement1x1File;
        public Components.GbxRefTableFile? BlockSkins_Default_FidAdvertisement1x1File { get => blockSkins_Default_FidAdvertisement1x1File; set => blockSkins_Default_FidAdvertisement1x1File = value; }
        public CPlugFileImg? GetBlockSkins_Default_FidAdvertisement1x1(GbxReadSettings settings = default, bool exceptions = false) => blockSkins_Default_FidAdvertisement1x1File?.GetNode(ref blockSkins_Default_FidAdvertisement1x1, settings, exceptions) ?? blockSkins_Default_FidAdvertisement1x1;

        private CPlugFileImg? blockSkins_Default_FidAdvertisement2x1;
        [AppliedWithChunk<Chunk03033039>]
        public CPlugFileImg? BlockSkins_Default_FidAdvertisement2x1 { get => blockSkins_Default_FidAdvertisement2x1File?.GetNode(ref blockSkins_Default_FidAdvertisement2x1) ?? blockSkins_Default_FidAdvertisement2x1; set => blockSkins_Default_FidAdvertisement2x1 = value; }
        private Components.GbxRefTableFile? blockSkins_Default_FidAdvertisement2x1File;
        public Components.GbxRefTableFile? BlockSkins_Default_FidAdvertisement2x1File { get => blockSkins_Default_FidAdvertisement2x1File; set => blockSkins_Default_FidAdvertisement2x1File = value; }
        public CPlugFileImg? GetBlockSkins_Default_FidAdvertisement2x1(GbxReadSettings settings = default, bool exceptions = false) => blockSkins_Default_FidAdvertisement2x1File?.GetNode(ref blockSkins_Default_FidAdvertisement2x1, settings, exceptions) ?? blockSkins_Default_FidAdvertisement2x1;

        private CPlugFileImg? blockSkins_Default_FidAdvertisement2x3;
        [AppliedWithChunk<Chunk03033039>]
        public CPlugFileImg? BlockSkins_Default_FidAdvertisement2x3 { get => blockSkins_Default_FidAdvertisement2x3File?.GetNode(ref blockSkins_Default_FidAdvertisement2x3) ?? blockSkins_Default_FidAdvertisement2x3; set => blockSkins_Default_FidAdvertisement2x3 = value; }
        private Components.GbxRefTableFile? blockSkins_Default_FidAdvertisement2x3File;
        public Components.GbxRefTableFile? BlockSkins_Default_FidAdvertisement2x3File { get => blockSkins_Default_FidAdvertisement2x3File; set => blockSkins_Default_FidAdvertisement2x3File = value; }
        public CPlugFileImg? GetBlockSkins_Default_FidAdvertisement2x3(GbxReadSettings settings = default, bool exceptions = false) => blockSkins_Default_FidAdvertisement2x3File?.GetNode(ref blockSkins_Default_FidAdvertisement2x3, settings, exceptions) ?? blockSkins_Default_FidAdvertisement2x3;

        private CPlugFileImg? blockSkins_Default_FidAdvertisement4x1;
        [AppliedWithChunk<Chunk03033039>]
        public CPlugFileImg? BlockSkins_Default_FidAdvertisement4x1 { get => blockSkins_Default_FidAdvertisement4x1File?.GetNode(ref blockSkins_Default_FidAdvertisement4x1) ?? blockSkins_Default_FidAdvertisement4x1; set => blockSkins_Default_FidAdvertisement4x1 = value; }
        private Components.GbxRefTableFile? blockSkins_Default_FidAdvertisement4x1File;
        public Components.GbxRefTableFile? BlockSkins_Default_FidAdvertisement4x1File { get => blockSkins_Default_FidAdvertisement4x1File; set => blockSkins_Default_FidAdvertisement4x1File = value; }
        public CPlugFileImg? GetBlockSkins_Default_FidAdvertisement4x1(GbxReadSettings settings = default, bool exceptions = false) => blockSkins_Default_FidAdvertisement4x1File?.GetNode(ref blockSkins_Default_FidAdvertisement4x1, settings, exceptions) ?? blockSkins_Default_FidAdvertisement4x1;

        private CPlugFileImg? blockSkins_Default_FidItemFlag;
        [AppliedWithChunk<Chunk03033039>]
        public CPlugFileImg? BlockSkins_Default_FidItemFlag { get => blockSkins_Default_FidItemFlagFile?.GetNode(ref blockSkins_Default_FidItemFlag) ?? blockSkins_Default_FidItemFlag; set => blockSkins_Default_FidItemFlag = value; }
        private Components.GbxRefTableFile? blockSkins_Default_FidItemFlagFile;
        public Components.GbxRefTableFile? BlockSkins_Default_FidItemFlagFile { get => blockSkins_Default_FidItemFlagFile; set => blockSkins_Default_FidItemFlagFile = value; }
        public CPlugFileImg? GetBlockSkins_Default_FidItemFlag(GbxReadSettings settings = default, bool exceptions = false) => blockSkins_Default_FidItemFlagFile?.GetNode(ref blockSkins_Default_FidItemFlag, settings, exceptions) ?? blockSkins_Default_FidItemFlag;

        private CPlugFileImg? blockSkins_Default_FidAdvertisement16x9;
        [AppliedWithChunk<Chunk03033039>]
        public CPlugFileImg? BlockSkins_Default_FidAdvertisement16x9 { get => blockSkins_Default_FidAdvertisement16x9File?.GetNode(ref blockSkins_Default_FidAdvertisement16x9) ?? blockSkins_Default_FidAdvertisement16x9; set => blockSkins_Default_FidAdvertisement16x9 = value; }
        private Components.GbxRefTableFile? blockSkins_Default_FidAdvertisement16x9File;
        public Components.GbxRefTableFile? BlockSkins_Default_FidAdvertisement16x9File { get => blockSkins_Default_FidAdvertisement16x9File; set => blockSkins_Default_FidAdvertisement16x9File = value; }
        public CPlugFileImg? GetBlockSkins_Default_FidAdvertisement16x9(GbxReadSettings settings = default, bool exceptions = false) => blockSkins_Default_FidAdvertisement16x9File?.GetNode(ref blockSkins_Default_FidAdvertisement16x9, settings, exceptions) ?? blockSkins_Default_FidAdvertisement16x9;

        private CMwNod? fidMacroBlockInfoInventory;
        [AppliedWithChunk<Chunk03033039>]
        public CMwNod? FidMacroBlockInfoInventory { get => fidMacroBlockInfoInventoryFile?.GetNode(ref fidMacroBlockInfoInventory) ?? fidMacroBlockInfoInventory; set => fidMacroBlockInfoInventory = value; }
        private Components.GbxRefTableFile? fidMacroBlockInfoInventoryFile;
        public Components.GbxRefTableFile? FidMacroBlockInfoInventoryFile { get => fidMacroBlockInfoInventoryFile; set => fidMacroBlockInfoInventoryFile = value; }
        public CMwNod? GetFidMacroBlockInfoInventory(GbxReadSettings settings = default, bool exceptions = false) => fidMacroBlockInfoInventoryFile?.GetNode(ref fidMacroBlockInfoInventory, settings, exceptions) ?? fidMacroBlockInfoInventory;

        private CPlugMediaClipList? defaultSpawnClipList;
        [AppliedWithChunk<Chunk03033039>]
        public CPlugMediaClipList? DefaultSpawnClipList { get => defaultSpawnClipListFile?.GetNode(ref defaultSpawnClipList) ?? defaultSpawnClipList; set => defaultSpawnClipList = value; }
        private Components.GbxRefTableFile? defaultSpawnClipListFile;
        public Components.GbxRefTableFile? DefaultSpawnClipListFile { get => defaultSpawnClipListFile; set => defaultSpawnClipListFile = value; }
        public CPlugMediaClipList? GetDefaultSpawnClipList(GbxReadSettings settings = default, bool exceptions = false) => defaultSpawnClipListFile?.GetNode(ref defaultSpawnClipList, settings, exceptions) ?? defaultSpawnClipList;

        private Ident? vehicleTransform_CarSnow;
        [AppliedWithChunk<Chunk03033039>]
        public Ident? VehicleTransform_CarSnow { get => vehicleTransform_CarSnow; set => vehicleTransform_CarSnow = value; }

        private Ident? vehicleTransform_CarRally;
        [AppliedWithChunk<Chunk03033039>]
        public Ident? VehicleTransform_CarRally { get => vehicleTransform_CarRally; set => vehicleTransform_CarRally = value; }

        private Ident? vehicleTransform_CarDesert;
        [AppliedWithChunk<Chunk03033039>]
        public Ident? VehicleTransform_CarDesert { get => vehicleTransform_CarDesert; set => vehicleTransform_CarDesert = value; }

        private float? visMeshLodDistScale;
        [AppliedWithChunk<Chunk0303303A>]
        public float? VisMeshLodDistScale { get => visMeshLodDistScale; set => visMeshLodDistScale = value; }

        private uint? turboColorRoulette1;
        [AppliedWithChunk<Chunk0303303B>]
        public uint? TurboColorRoulette1 { get => turboColorRoulette1; set => turboColorRoulette1 = value; }

        private uint? turboColorRoulette2;
        [AppliedWithChunk<Chunk0303303B>]
        public uint? TurboColorRoulette2 { get => turboColorRoulette2; set => turboColorRoulette2 = value; }

        private uint? turboColorRoulette3;
        [AppliedWithChunk<Chunk0303303B>]
        public uint? TurboColorRoulette3 { get => turboColorRoulette3; set => turboColorRoulette3 = value; }

        private uint? turboColorTurbo;
        [AppliedWithChunk<Chunk0303303B>]
        public uint? TurboColorTurbo { get => turboColorTurbo; set => turboColorTurbo = value; }

        private uint? turboColorTurbo2;
        [AppliedWithChunk<Chunk0303303B>]
        public uint? TurboColorTurbo2 { get => turboColorTurbo2; set => turboColorTurbo2 = value; }

        private CPlugBitmap? bitmapDisplayControlDefaultTVProgram16x9;
        [AppliedWithChunk<Chunk0303303D>]
        public CPlugBitmap? BitmapDisplayControlDefaultTVProgram16x9 { get => bitmapDisplayControlDefaultTVProgram16x9File?.GetNode(ref bitmapDisplayControlDefaultTVProgram16x9) ?? bitmapDisplayControlDefaultTVProgram16x9; set => bitmapDisplayControlDefaultTVProgram16x9 = value; }
        private Components.GbxRefTableFile? bitmapDisplayControlDefaultTVProgram16x9File;
        public Components.GbxRefTableFile? BitmapDisplayControlDefaultTVProgram16x9File { get => bitmapDisplayControlDefaultTVProgram16x9File; set => bitmapDisplayControlDefaultTVProgram16x9File = value; }
        public CPlugBitmap? GetBitmapDisplayControlDefaultTVProgram16x9(GbxReadSettings settings = default, bool exceptions = false) => bitmapDisplayControlDefaultTVProgram16x9File?.GetNode(ref bitmapDisplayControlDefaultTVProgram16x9, settings, exceptions) ?? bitmapDisplayControlDefaultTVProgram16x9;

        private CPlugBitmap? bitmapDisplayControlDefaultTVProgram64x10A;
        [AppliedWithChunk<Chunk0303303D>]
        public CPlugBitmap? BitmapDisplayControlDefaultTVProgram64x10A { get => bitmapDisplayControlDefaultTVProgram64x10AFile?.GetNode(ref bitmapDisplayControlDefaultTVProgram64x10A) ?? bitmapDisplayControlDefaultTVProgram64x10A; set => bitmapDisplayControlDefaultTVProgram64x10A = value; }
        private Components.GbxRefTableFile? bitmapDisplayControlDefaultTVProgram64x10AFile;
        public Components.GbxRefTableFile? BitmapDisplayControlDefaultTVProgram64x10AFile { get => bitmapDisplayControlDefaultTVProgram64x10AFile; set => bitmapDisplayControlDefaultTVProgram64x10AFile = value; }
        public CPlugBitmap? GetBitmapDisplayControlDefaultTVProgram64x10A(GbxReadSettings settings = default, bool exceptions = false) => bitmapDisplayControlDefaultTVProgram64x10AFile?.GetNode(ref bitmapDisplayControlDefaultTVProgram64x10A, settings, exceptions) ?? bitmapDisplayControlDefaultTVProgram64x10A;

        private CPlugBitmap? bitmapDisplayControlDefaultTVProgram64x10B;
        [AppliedWithChunk<Chunk0303303D>]
        public CPlugBitmap? BitmapDisplayControlDefaultTVProgram64x10B { get => bitmapDisplayControlDefaultTVProgram64x10BFile?.GetNode(ref bitmapDisplayControlDefaultTVProgram64x10B) ?? bitmapDisplayControlDefaultTVProgram64x10B; set => bitmapDisplayControlDefaultTVProgram64x10B = value; }
        private Components.GbxRefTableFile? bitmapDisplayControlDefaultTVProgram64x10BFile;
        public Components.GbxRefTableFile? BitmapDisplayControlDefaultTVProgram64x10BFile { get => bitmapDisplayControlDefaultTVProgram64x10BFile; set => bitmapDisplayControlDefaultTVProgram64x10BFile = value; }
        public CPlugBitmap? GetBitmapDisplayControlDefaultTVProgram64x10B(GbxReadSettings settings = default, bool exceptions = false) => bitmapDisplayControlDefaultTVProgram64x10BFile?.GetNode(ref bitmapDisplayControlDefaultTVProgram64x10B, settings, exceptions) ?? bitmapDisplayControlDefaultTVProgram64x10B;

        private CPlugBitmap? bitmapDisplayControlDefaultTVProgram64x10C;
        [AppliedWithChunk<Chunk0303303D>]
        public CPlugBitmap? BitmapDisplayControlDefaultTVProgram64x10C { get => bitmapDisplayControlDefaultTVProgram64x10CFile?.GetNode(ref bitmapDisplayControlDefaultTVProgram64x10C) ?? bitmapDisplayControlDefaultTVProgram64x10C; set => bitmapDisplayControlDefaultTVProgram64x10C = value; }
        private Components.GbxRefTableFile? bitmapDisplayControlDefaultTVProgram64x10CFile;
        public Components.GbxRefTableFile? BitmapDisplayControlDefaultTVProgram64x10CFile { get => bitmapDisplayControlDefaultTVProgram64x10CFile; set => bitmapDisplayControlDefaultTVProgram64x10CFile = value; }
        public CPlugBitmap? GetBitmapDisplayControlDefaultTVProgram64x10C(GbxReadSettings settings = default, bool exceptions = false) => bitmapDisplayControlDefaultTVProgram64x10CFile?.GetNode(ref bitmapDisplayControlDefaultTVProgram64x10C, settings, exceptions) ?? bitmapDisplayControlDefaultTVProgram64x10C;

        private CPlugBitmap? bitmapDisplayControlDefaultTVProgram2x3;
        [AppliedWithChunk<Chunk0303303D>]
        public CPlugBitmap? BitmapDisplayControlDefaultTVProgram2x3 { get => bitmapDisplayControlDefaultTVProgram2x3File?.GetNode(ref bitmapDisplayControlDefaultTVProgram2x3) ?? bitmapDisplayControlDefaultTVProgram2x3; set => bitmapDisplayControlDefaultTVProgram2x3 = value; }
        private Components.GbxRefTableFile? bitmapDisplayControlDefaultTVProgram2x3File;
        public Components.GbxRefTableFile? BitmapDisplayControlDefaultTVProgram2x3File { get => bitmapDisplayControlDefaultTVProgram2x3File; set => bitmapDisplayControlDefaultTVProgram2x3File = value; }
        public CPlugBitmap? GetBitmapDisplayControlDefaultTVProgram2x3(GbxReadSettings settings = default, bool exceptions = false) => bitmapDisplayControlDefaultTVProgram2x3File?.GetNode(ref bitmapDisplayControlDefaultTVProgram2x3, settings, exceptions) ?? bitmapDisplayControlDefaultTVProgram2x3;

        private CPlugGameSkinAndFolder? colorBlindnessModifier;
        [AppliedWithChunk<Chunk03033040>]
        public CPlugGameSkinAndFolder? ColorBlindnessModifier { get => colorBlindnessModifierFile?.GetNode(ref colorBlindnessModifier) ?? colorBlindnessModifier; set => colorBlindnessModifier = value; }
        private Components.GbxRefTableFile? colorBlindnessModifierFile;
        public Components.GbxRefTableFile? ColorBlindnessModifierFile { get => colorBlindnessModifierFile; set => colorBlindnessModifierFile = value; }
        public CPlugGameSkinAndFolder? GetColorBlindnessModifier(GbxReadSettings settings = default, bool exceptions = false) => colorBlindnessModifierFile?.GetNode(ref colorBlindnessModifier, settings, exceptions) ?? colorBlindnessModifier;

        private CPlugGameSkinAndFolder? globalMaterialModifier;
        [AppliedWithChunk<Chunk03033044>]
        public CPlugGameSkinAndFolder? GlobalMaterialModifier { get => globalMaterialModifierFile?.GetNode(ref globalMaterialModifier) ?? globalMaterialModifier; set => globalMaterialModifier = value; }
        private Components.GbxRefTableFile? globalMaterialModifierFile;
        public Components.GbxRefTableFile? GlobalMaterialModifierFile { get => globalMaterialModifierFile; set => globalMaterialModifierFile = value; }
        public CPlugGameSkinAndFolder? GetGlobalMaterialModifier(GbxReadSettings settings = default, bool exceptions = false) => globalMaterialModifierFile?.GetNode(ref globalMaterialModifier, settings, exceptions) ?? globalMaterialModifier;

        [Chunk(0x03033000, "old header")]
        public partial class HeaderChunk03033000 : HeaderChunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033000;

            public string? U01;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        [Chunk(0x03033001, "desc")]
        public partial class HeaderChunk03033001 : HeaderChunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x03033001;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionByte(this);
                rw.Id(ref n.collection);
                rw.Boolean(ref n.needUnlock);
                if (Version >= 1)
                {
                    rw.String(ref n.iconFullName);
                    rw.String(ref n.iconSmallFullName);
                    if (Version >= 2)
                    {
                        rw.Int32(ref n.sortIndex);
                        if (Version >= 3)
                        {
                            rw.Id(ref n.defaultZoneId);
                            if (Version >= 4)
                            {
                                rw.Ident(ref n.vehicle);
                                if (Version >= 5)
                                {
                                    rw.String(ref n.mapFullName);
                                    rw.Rect(ref n.mapRect);
                                    if (Version <= 7)
                                    {
                                        rw.Vec2(ref n.mapCoordElem);
                                        if (Version >= 6)
                                        {
                                            rw.Vec2(ref n.mapCoordIcon);
                                        }
                                    }
                                    if (Version >= 7)
                                    {
                                        rw.String(ref n.loadScreen);
                                        if (Version >= 8)
                                        {
                                            rw.Vec2(ref n.mapCoordElem);
                                            rw.Vec2(ref n.mapCoordIcon);
                                            rw.Vec2(ref n.mapCoordDesc);
                                            rw.String(ref n.longDesc);
                                            if (Version >= 9)
                                            {
                                                rw.String(ref n.displayName);
                                                if (Version >= 10)
                                                {
                                                    rw.Boolean(ref n.isEditable);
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

        [Chunk(0x03033002)]
        public partial class HeaderChunk03033002 : HeaderChunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x03033002;

            public int Version { get; set; }

            public string? U01;
            public string? U02;
            public string? U03;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionByte(this);
                rw.String(ref n.folderBlockInfo);
                rw.String(ref n.folderItem);
                rw.String(ref n.folderDecoration);
                if (Version >= 1)
                {
                    if (Version <= 2)
                    {
                        rw.String(ref U01);
                    }
                    if (Version >= 2)
                    {
                        rw.String(ref n.folderCardEventInfo);
                        if (Version >= 3)
                        {
                            rw.String(ref n.folderMacroBlockInfo);
                            if (Version >= 4)
                            {
                                rw.String(ref n.folderMacroDecals);
                                if (Version >= 5)
                                {
                                    rw.String(ref U02);
                                    if (Version >= 6)
                                    {
                                        rw.String(ref U03);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x03033003)]
        public partial class HeaderChunk03033003 : HeaderChunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x03033003;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionByte(this);
                rw.String(ref n.folderMenusIcons);
            }
        }

        [Chunk(0x03033008, "DefaultDecoration")]
        public partial class Chunk03033008 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033008;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnDecoration>(ref n.defaultDecoration, ref n.defaultDecorationFile);
            }
        }

        [Chunk(0x03033009)]
        public partial class Chunk03033009 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033009;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Id(ref n.collection);
                rw.ArrayNodeRef_deprec<CGameCtnZone>(ref n.completeListZoneList!);
                rw.NodeRef<CGameCtnZone>(ref n.defaultZone, ref n.defaultZoneFile);
                rw.Boolean(ref n.needUnlock);
                rw.Single(ref n.squareSize);
                rw.Single(ref n.squareHeight);
                rw.Ident(ref n.vehicle);
            }
        }

        [Chunk(0x0303300B)]
        public partial class Chunk0303300B : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x0303300B;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.blocksShadow);
            }
        }

        [Chunk(0x0303300C)]
        public partial class Chunk0303300C : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x0303300C;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isEditable);
                rw.EnumInt32<ECollectionType>(ref n.collectionType);
            }
        }

        [Chunk(0x0303300D, "IconFid, IconSmallFid")]
        public partial class Chunk0303300D : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x0303300D;

        }

        [Chunk(0x0303300E)]
        public partial class Chunk0303300E : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x0303300E;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.sortIndex);
            }
        }

        [Chunk(0x03033011)]
        public partial class Chunk03033011 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033011;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnDecoration>(ref n.defaultDecoration, ref n.defaultDecorationFile);
            }
        }

        [Chunk(0x03033013)]
        public partial class Chunk03033013 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033013;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Single(ref n.waterTop);
                rw.Single(ref n.waterBottom);
                rw.Single(ref n.cameraMinHeight);
            }
        }

        [Chunk(0x03033016)]
        public partial class Chunk03033016 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033016;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.blocksShadow);
                rw.Boolean(ref n.shadowCastBack);
                rw.EnumInt32<EBackgroundShadow>(ref n.backgroundShadow);
                rw.Single(ref n.shadowSoftSizeInWorld);
                rw.EnumInt32<EVertexLighting>(ref n.vertexLighting);
                rw.Single(ref n.colorVertexMin);
                rw.Single(ref n.colorVertexMax);
            }
        }

        [Chunk(0x03033018)]
        public partial class Chunk03033018 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033018;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugBitmap>(ref n.mapFid);
                rw.Rect(ref n.mapRect);
                rw.Vec2(ref n.mapCoordElem);
                rw.Vec2(ref n.mapCoordIcon);
            }
        }

        [Chunk(0x03033019, "LoadScreenFid")]
        public partial class Chunk03033019 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033019;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugBitmap>(ref n.loadScreenFid, ref n.loadScreenFidFile);
            }
        }

        [Chunk(0x0303301A)]
        public partial class Chunk0303301A : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x0303301A;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugBitmap>(ref n.mapFid);
                rw.Rect(ref n.mapRect);
                rw.Vec2(ref n.mapCoordElem);
                rw.Vec2(ref n.mapCoordIcon);
                rw.Vec2(ref n.mapCoordDesc);
                rw.String(ref n.longDesc);
            }
        }

        [Chunk(0x0303301B)]
        public partial class Chunk0303301B : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x0303301B;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.blocksShadow);
                rw.Boolean(ref n.shadowCastBack);
                rw.EnumInt32<EBackgroundShadow>(ref n.backgroundShadow);
                rw.Single(ref n.shadowSoftSizeInWorld);
                rw.EnumInt32<EVertexLighting>(ref n.vertexLighting);
                rw.Single(ref n.colorVertexMin);
                rw.Single(ref n.colorVertexMax);
            }
        }

        [Chunk(0x0303301D)]
        public partial class Chunk0303301D : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x0303301D;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<ZoneString>(ref n.zoneStrings!);
                rw.ArrayNodeRef_deprec<CGameCtnDecorationTerrainModifier>(ref n.replacementTerrainModifiers!);
            }
        }

        [Chunk(0x0303301E, "camera")]
        public partial class Chunk0303301E : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x0303301E;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Single(ref n.waterTop);
                rw.Single(ref n.waterBottom);
                rw.Single(ref n.cameraMinHeight);
                rw.Boolean(ref n.isWaterOutsidePlayField);
            }
        }

        [Chunk(0x0303301F, "ParticleEmitterModelsFids")]
        public partial class Chunk0303301F : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x0303301F;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Array<int>(ref n.particleEmitterModelsFids!);
            }
        }

        [Chunk(0x03033020, "folders")]
        public partial class Chunk03033020 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033020;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.String(ref n.folderBlockInfo);
                rw.String(ref n.folderItem);
                rw.String(ref n.folderDecoration);
                rw.String(ref n.folderMenusIcons);
            }
        }

        [Chunk(0x03033021, "display name")]
        public partial class Chunk03033021 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033021;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.String(ref n.displayName);
            }
        }

        [Chunk(0x03033022, "is water multi-height")]
        public partial class Chunk03033022 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033022;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isWaterMultiHeight);
            }
        }

        [Chunk(0x03033023, "CarCanBeDirty")]
        public partial class Chunk03033023 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033023;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.carCanBeDirty);
            }
        }

        [Chunk(0x03033024)]
        public partial class Chunk03033024 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033024;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.blocksShadow);
                rw.EnumInt32<EBackgroundShadow>(ref n.backgroundShadow);
                rw.Boolean(ref n.shadowCastBack);
                rw.Single(ref n.shadowSoftSizeInWorld);
                rw.EnumInt32<EVertexLighting>(ref n.vertexLighting);
                rw.Single(ref n.colorVertexMin);
                rw.Single(ref n.colorVertexMax);
            }
        }

        [Chunk(0x03033027, "board square")]
        public partial class Chunk03033027 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033027;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Single(ref n.boardSquareHeight);
                rw.Single(ref n.boardSquareBorder);
            }
        }

        [Chunk(0x03033028, "FolderAdditionalItem1")]
        public partial class Chunk03033028 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033028;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.String(ref n.folderAdditionalItem1);
            }
        }

        [Chunk(0x03033029, "FolderAdditionalItem2")]
        public partial class Chunk03033029 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033029;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.String(ref n.folderAdditionalItem2);
            }
        }

        [Chunk(0x0303302A, "FolderDecalModels")]
        public partial class Chunk0303302A : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x0303302A;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.String(ref n.folderDecalModels);
            }
        }

        [Chunk(0x0303302C)]
        public partial class Chunk0303302C : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x0303302C;

#if NET7_0_OR_GREATER
            public Int128 U01;

#endif
            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
#if NET7_0_OR_GREATER
                rw.Int128(ref U01);
#endif
            }
        }

        [Chunk(0x0303302F, "Tech3TunnelSpecularExpScaleMax")]
        public partial class Chunk0303302F : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x0303302F;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.tech3TunnelSpecularExpScaleMax);
            }
        }

        [Chunk(0x03033030)]
        public partial class Chunk03033030 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033030;

            public int U01;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03033031, "FolderMacroDecals")]
        public partial class Chunk03033031 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033031;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.String(ref n.folderMacroDecals);
            }
        }

        [Chunk(0x03033033)]
        public partial class Chunk03033033 : Chunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x03033033;

            public int Version { get; set; }

            public string[]? U01;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayId(ref U01!);
                if (Version >= 1)
                {
                    rw.Int32(ref n.decalFadeCBlockFullDensity);
                }
            }
        }

        [Chunk(0x03033034)]
        public partial class Chunk03033034 : Chunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x03033034;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CFuncShaderLayerUV>(ref n.fidFuncShaderCloudsX2, ref n.fidFuncShaderCloudsX2File);
                rw.NodeRef<CPlugBitmap>(ref n.fidPlugBitmapCloudsX2, ref n.fidPlugBitmapCloudsX2File);
                if (Version >= 1)
                {
                    rw.NodeRef<CPlugBitmap>(ref n.vehicleEnvLayerFidBitmap, ref n.vehicleEnvLayerFidBitmapFile);
                    rw.EnumInt32<EVehicleEnvLayer>(ref n.vehicleEnvLayer);
                }
            }
        }

        [Chunk(0x03033036, "OffZone_FogMatter")]
        public partial class Chunk03033036 : Chunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x03033036;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugFogMatter>(ref n.offZoneFogMatter, ref n.offZoneFogMatterFile);
            }
        }

        [Chunk(0x03033037, "TerrainHeightOffset")]
        public partial class Chunk03033037 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033037;


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Single(ref n.terrainHeightOffset);
            }
        }

        [Chunk(0x03033038)]
        public partial class Chunk03033038 : Chunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x03033038;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public float U03;
            public int U04;
            public int U05;
            public bool U06;
            public float U07;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 7)
                {
                    if (Version <= 3)
                    {
                        rw.Single(ref U01);
                        if (Version == 0)
                        {
                            rw.Single(ref U02);
                            rw.Single(ref U03);
                        }
                        if (Version >= 1)
                        {
                            rw.ReadableWritable<Water>(ref n.water1, version: Version);
                            rw.ReadableWritable<Water>(ref n.water2, version: Version);
                        }
                    }
                    if (Version >= 4)
                    {
                        rw.ReadableWritable<Water>(ref n.water1, version: Version);
                        rw.ReadableWritable<Water>(ref n.water2, version: Version);
                        rw.ReadableWritable<Water>(ref n.water3, version: Version);
                        rw.ReadableWritable<Water>(ref n.water4, version: Version);
                    }
                }
                if (Version >= 8)
                {
                    rw.NodeRef<CPlugMaterialWaterArray>(ref n.waterArray);
                    if (n.WaterArray==null)
                    {
                        rw.Int32(ref U04);
                        rw.ReadableWritable<Water>(ref n.water1, version: Version);
                    }
                }
                if (Version >= 5)
                {
                    rw.NodeRef<CPlugBitmap>(ref n.waterGBitmapNormal, ref n.waterGBitmapNormalFile);
                    rw.Single(ref n.waterGBumpSpeedUV);
                    rw.Single(ref n.waterGBumpScaleUV);
                    rw.Single(ref n.waterGBumpScale);
                    rw.Single(ref n.waterGRefracPertub);
                    if (Version >= 7)
                    {
                        rw.Int32(ref U05); // not seen in code
                    }
                }
                rw.Single(ref n.cameraMinHeight);
                if (Version <= 3)
                {
                    rw.Boolean(ref U06); // CSystemFidsFolder something?
                }
                rw.Boolean(ref n.isWaterMultiHeight);
                if (Version <= 2)
                {
                    rw.Single(ref U07);
                }
                rw.Single(ref n.waterFogClampAboveDist);
            }
        }

        [Chunk(0x03033039)]
        public partial class Chunk03033039 : Chunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x03033039;

            public int Version { get; set; }

            public float? U01;
            public float? U02;
            public float? U03;
            public int? U04;
            public CMwNod? U05;
            public CMwNod? U06;
            public CMwNod? U07;
            public CPlugBitmap? U08;
            public Components.GbxRefTableFile? U08File;
            public CPlugBitmap? U09;
            public Components.GbxRefTableFile? U09File;
            public CPlugBitmap? U10;
            public Components.GbxRefTableFile? U10File;
            public CPlugBitmap? U11;
            public Components.GbxRefTableFile? U11File;
            public CPlugBitmap? U12;
            public Components.GbxRefTableFile? U12File;
            public CMwNod? U13;
            public Components.GbxRefTableFile? U13File;
            public CMwNod? U14;
            public CMwNod? U15;
            public CMwNod? U16;
            public CMwNod? U17;
            public CMwNod? U18;
            public int U19;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version == 0)
                {
                    rw.Single(ref U01);
                    rw.Single(ref U02);
                    rw.Single(ref U03);
                }
                if (Version >= 1)
                {
                    rw.Int32(ref U04); // VehicleStyles?
                    if (Version >= 2)
                    {
                        rw.NodeRef<CMwNod>(ref n.itemPlacementGroups, ref n.itemPlacementGroupsFile);
                        if (Version >= 3)
                        {
                            rw.NodeRef<CMwNod>(ref n.adnRandomGenList);
                            if (Version >= 4)
                            {
                                rw.NodeRef<CMwNod>(ref n.fidBlockInfoGroups, ref n.fidBlockInfoGroupsFile);
                                if (Version <= 10)
                                {
                                    rw.NodeRef<CMwNod>(ref U05);
                                    if (Version >= 8)
                                    {
                                        rw.NodeRef<CMwNod>(ref U06);
                                    }
                                }
                                if (Version >= 6)
                                {
                                    rw.NodeRef<CMwNod>(ref n.fidBlockInfoInventory, ref n.fidBlockInfoInventoryFile);
                                }
                                if (Version <= 8)
                                {
                                    rw.NodeRef<CMwNod>(ref U07);
                                }
                                if (Version >= 10)
                                {
                                    rw.NodeRef<CMwNod>(ref n.fidItemModelInventory, ref n.fidItemModelInventoryFile);
                                    if (Version >= 12)
                                    {
                                        rw.NodeRef<CPlugBitmap>(ref U08, ref U08File);
                                    }
                                    if (Version >= 11)
                                    {
                                        rw.NodeRef<CPlugBitmap>(ref U09, ref U09File);
                                        rw.NodeRef<CPlugBitmap>(ref U10, ref U10File);
                                        rw.NodeRef<CPlugBitmap>(ref U11, ref U11File);
                                        rw.NodeRef<CPlugBitmap>(ref U12, ref U12File);
                                        rw.NodeRef<CMwNod>(ref U13, ref U13File);
                                        if (Version >= 20)
                                        {
                                            rw.NodeRef<CMwNod>(ref U14);
                                            if (Version >= 21)
                                            {
                                                rw.NodeRef<CMwNod>(ref U15);
                                                rw.NodeRef<CMwNod>(ref U16);
                                                rw.NodeRef<CMwNod>(ref U17);
                                                rw.NodeRef<CMwNod>(ref U18);
                                                if (Version >= 22)
                                                {
                                                    rw.NodeRef<CPlugFileImg>(ref n.blockSkins_Default_FidAdvertisement1x1, ref n.blockSkins_Default_FidAdvertisement1x1File);
                                                    rw.NodeRef<CPlugFileImg>(ref n.blockSkins_Default_FidAdvertisement2x1, ref n.blockSkins_Default_FidAdvertisement2x1File);
                                                    rw.NodeRef<CPlugFileImg>(ref n.blockSkins_Default_FidAdvertisement2x3, ref n.blockSkins_Default_FidAdvertisement2x3File);
                                                    rw.NodeRef<CPlugFileImg>(ref n.blockSkins_Default_FidAdvertisement4x1, ref n.blockSkins_Default_FidAdvertisement4x1File);
                                                    rw.NodeRef<CPlugFileImg>(ref n.blockSkins_Default_FidItemFlag, ref n.blockSkins_Default_FidItemFlagFile);
                                                    rw.NodeRef<CPlugFileImg>(ref n.blockSkins_Default_FidAdvertisement16x9, ref n.blockSkins_Default_FidAdvertisement16x9File);
                                                }
                                            }
                                        }
                                        if (Version >= 13)
                                        {
                                            rw.NodeRef<CMwNod>(ref n.fidMacroBlockInfoInventory, ref n.fidMacroBlockInfoInventoryFile);
                                            if (Version >= 14)
                                            {
                                                rw.NodeRef<CPlugMediaClipList>(ref n.defaultSpawnClipList, ref n.defaultSpawnClipListFile);
                                                if (Version >= 16)
                                                {
                                                    rw.Ident(ref n.vehicleTransform_CarSnow);
                                                    if (Version >= 17)
                                                    {
                                                        rw.Ident(ref n.vehicleTransform_CarRally);
                                                        if (Version >= 18)
                                                        {
                                                            rw.Ident(ref n.vehicleTransform_CarDesert);
                                                            if (Version >= 19)
                                                            {
                                                                rw.Int32(ref U19);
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

        [Chunk(0x0303303A)]
        public partial class Chunk0303303A : Chunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x0303303A;

            public int Version { get; set; }

            public int U01;
            public bool U02;
            public int U03;
            public int U04;
            public int U05;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.EnumInt32<EBackgroundShadow>(ref n.backgroundShadow);
                rw.Boolean(ref U02);
                rw.Single(ref n.shadowSoftSizeInWorld);
                rw.EnumInt32<EVertexLighting>(ref n.vertexLighting);
                rw.Single(ref n.colorVertexMin);
                rw.Single(ref n.colorVertexMax);
                rw.Int32(ref U03);
                rw.Single(ref n.visMeshLodDistScale);
                if (Version == 1)
                {
                    rw.Int32(ref U04);
                }
                if (Version >= 3)
                {
                    rw.Int32(ref U05);
                }
            }
        }

        [Chunk(0x0303303B, "turbo color")]
        public partial class Chunk0303303B : Chunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x0303303B;

            public int Version { get; set; }

            public int? U01;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.UInt32(ref n.turboColorRoulette1);
                rw.UInt32(ref n.turboColorRoulette2);
                rw.UInt32(ref n.turboColorRoulette3);
                if (Version >= 1)
                {
                    rw.UInt32(ref n.turboColorTurbo);
                    rw.UInt32(ref n.turboColorTurbo2);
                    if (Version >= 2)
                    {
                        rw.Int32(ref U01);
                    }
                }
            }
        }

        [Chunk(0x0303303C)]
        public partial class Chunk0303303C : Chunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x0303303C;

            public int Version { get; set; }

            public string? U01;
            public int? U02;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
                if (Version >= 1)
                {
                    rw.Int32(ref U02);
                }
            }
        }

        [Chunk(0x0303303D, "BitmapDisplayControlDefaultTVProgram")]
        public partial class Chunk0303303D : Chunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x0303303D;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapDisplayControlDefaultTVProgram16x9, ref n.bitmapDisplayControlDefaultTVProgram16x9File);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapDisplayControlDefaultTVProgram64x10A, ref n.bitmapDisplayControlDefaultTVProgram64x10AFile);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapDisplayControlDefaultTVProgram64x10B, ref n.bitmapDisplayControlDefaultTVProgram64x10BFile);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapDisplayControlDefaultTVProgram64x10C, ref n.bitmapDisplayControlDefaultTVProgram64x10CFile);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapDisplayControlDefaultTVProgram2x3, ref n.bitmapDisplayControlDefaultTVProgram2x3File);
            }
        }

        [Chunk(0x0303303E)]
        public partial class Chunk0303303E : Chunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x0303303E;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0303303F)]
        public partial class Chunk0303303F : Chunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x0303303F;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03033040, "ColorBlindnessModifier")]
        public partial class Chunk03033040 : Chunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x03033040;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugGameSkinAndFolder>(ref n.colorBlindnessModifier, ref n.colorBlindnessModifierFile);
            }
        }

        [Chunk(0x03033041)]
        public partial class Chunk03033041 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033041;

            public string? U01;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
            }
        }

        [Chunk(0x03033042)]
        public partial class Chunk03033042 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033042;

            public int U01;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03033043)]
        public partial class Chunk03033043 : Chunk<CGameCtnCollection>
        {
            public override uint Id => 0x03033043;

            public string? U01;

            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
            }
        }

        [Chunk(0x03033044, "GlobalMaterialModifier")]
        public partial class Chunk03033044 : Chunk<CGameCtnCollection>, IVersionable
        {
            public override uint Id => 0x03033044;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnCollection n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugGameSkinAndFolder>(ref n.globalMaterialModifier, ref n.globalMaterialModifierFile);
            }
        }

        public sealed partial class Water : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float? u04;
            public float? U04 { get => u04; set => u04 = value; }

            private CMwNod? u05;
            public CMwNod? U05 { get => u05File?.GetNode(ref u05) ?? u05; set => u05 = value; }
            private Components.GbxRefTableFile? u05File;
            public Components.GbxRefTableFile? U05File { get => u05File; set => u05File = value; }
            public CMwNod? GetU05(GbxReadSettings settings = default, bool exceptions = false) => u05File?.GetNode(ref u05, settings, exceptions) ?? u05;

            private int? u06;
            public int? U06 { get => u06; set => u06 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
                if (v >= 3)
                {
                    rw.Single(ref u04);
                }
                if (v >= 2)
                {
                    rw.NodeRef<CMwNod>(ref u05, ref u05File);
                    if (v >= 7)
                    {
                        rw.Int32(ref u06); // not seen in code
                    }
                }
            }
        }

        public sealed partial class ZoneString : IReadableWritable
        {

            private string? @base;
            public string? Base { get => @base; set => @base = value; }

            private string? replacement;
            public string? Replacement { get => replacement; set => replacement = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref @base);
                rw.Id(ref replacement);
            }
        }

        public enum EBackgroundShadow
        {
            None,
            Receive,
            CastAndReceive,
        }

        public enum ECollectionType
        {
            Environment,
            Car,
        }

        public enum EVehicleEnvLayer
        {
            Dirt,
            Mud,
        }

        public enum EVertexLighting
        {
            None,
            Sunrise,
            Nations,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03033008 => new Chunk03033008(),
            0x03033009 => new Chunk03033009(),
            0x0303300B => new Chunk0303300B(),
            0x0303300C => new Chunk0303300C(),
            0x0303300D => new Chunk0303300D(),
            0x0303300E => new Chunk0303300E(),
            0x03033011 => new Chunk03033011(),
            0x03033013 => new Chunk03033013(),
            0x03033016 => new Chunk03033016(),
            0x03033018 => new Chunk03033018(),
            0x03033019 => new Chunk03033019(),
            0x0303301A => new Chunk0303301A(),
            0x0303301B => new Chunk0303301B(),
            0x0303301D => new Chunk0303301D(),
            0x0303301E => new Chunk0303301E(),
            0x0303301F => new Chunk0303301F(),
            0x03033020 => new Chunk03033020(),
            0x03033021 => new Chunk03033021(),
            0x03033022 => new Chunk03033022(),
            0x03033023 => new Chunk03033023(),
            0x03033024 => new Chunk03033024(),
            0x03033027 => new Chunk03033027(),
            0x03033028 => new Chunk03033028(),
            0x03033029 => new Chunk03033029(),
            0x0303302A => new Chunk0303302A(),
            0x0303302C => new Chunk0303302C(),
            0x0303302F => new Chunk0303302F(),
            0x03033030 => new Chunk03033030(),
            0x03033031 => new Chunk03033031(),
            0x03033033 => new Chunk03033033(),
            0x03033034 => new Chunk03033034(),
            0x03033036 => new Chunk03033036(),
            0x03033037 => new Chunk03033037(),
            0x03033038 => new Chunk03033038(),
            0x03033039 => new Chunk03033039(),
            0x0303303A => new Chunk0303303A(),
            0x0303303B => new Chunk0303303B(),
            0x0303303C => new Chunk0303303C(),
            0x0303303D => new Chunk0303303D(),
            0x0303303E => new Chunk0303303E(),
            0x0303303F => new Chunk0303303F(),
            0x03033040 => new Chunk03033040(),
            0x03033041 => new Chunk03033041(),
            0x03033042 => new Chunk03033042(),
            0x03033043 => new Chunk03033043(),
            0x03033044 => new Chunk03033044(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0329F000)]
    public partial class CGameCtnMediaBlockEntity : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x0329F000;
        TimeSingle IHasTwoKeys.Start { get => Start.GetValueOrDefault(); set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End.GetValueOrDefault(); set => End = value; }
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private CPlugEntRecordData? recordData;
        [AppliedWithChunk<Chunk0329F000>]
        public CPlugEntRecordData? RecordData { get => recordData; set => recordData = value; }

        private TimeSingle? start;
        [AppliedWithChunk<Chunk0329F000>]
        public TimeSingle? Start { get => start; set => start = value; }

        private TimeSingle? end;
        [AppliedWithChunk<Chunk0329F000>]
        public TimeSingle? End { get => end; set => end = value; }

        private TimeSingle startOffset;
        [AppliedWithChunk<Chunk0329F000>]
        public TimeSingle StartOffset { get => startOffset; set => startOffset = value; }

        private int[]? noticeRecords;
        [AppliedWithChunk<Chunk0329F000>]
        public int[]? NoticeRecords { get => noticeRecords; set => noticeRecords = value; }

        private bool noDamage;
        [AppliedWithChunk<Chunk0329F000>]
        public bool NoDamage { get => noDamage; set => noDamage = value; }

        private bool forceLight;
        [AppliedWithChunk<Chunk0329F000>]
        public bool ForceLight { get => forceLight; set => forceLight = value; }

        private bool forceHue;
        [AppliedWithChunk<Chunk0329F000>]
        public bool ForceHue { get => forceHue; set => forceHue = value; }

        private Vec3 lightTrailColor;
        [AppliedWithChunk<Chunk0329F000>]
        public Vec3 LightTrailColor { get => lightTrailColor; set => lightTrailColor = value; }

        private Ident playerModel = Ident.Empty;
        [AppliedWithChunk<Chunk0329F000>]
        public Ident PlayerModel { get => playerModel; set => playerModel = value; }

        private List<PackDesc>? skinNames;
        [AppliedWithChunk<Chunk0329F000>]
        public List<PackDesc>? SkinNames { get => skinNames; set => skinNames = value; }

        private bool hasBadges;
        [AppliedWithChunk<Chunk0329F000>]
        public bool HasBadges { get => hasBadges; set => hasBadges = value; }

        private SBadge? badge;
        [AppliedWithChunk<Chunk0329F000>]
        public SBadge? Badge { get => badge; set => badge = value; }

        private string? skinOptions;
        [AppliedWithChunk<Chunk0329F000>]
        [AppliedWithChunk<Chunk0329F002>]
        public string? SkinOptions { get => skinOptions; set => skinOptions = value; }

        private List<Key>? keys;
        [AppliedWithChunk<Chunk0329F000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        private string? ghostName;
        [AppliedWithChunk<Chunk0329F000>]
        public string? GhostName { get => ghostName; set => ghostName = value; }

        [Chunk(0x0329F000)]
        public partial class Chunk0329F000 : Chunk<CGameCtnMediaBlockEntity>, IVersionable
        {
            public override uint Id => 0x0329F000;

            public int Version { get; set; }

            public bool U01;
            public int U02;
            public Vec3? U03;
            public float U04;
            public int U05;
            public int U06;
            public int U07;

            public override void ReadWrite(CGameCtnMediaBlockEntity n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugEntRecordData>(ref n.recordData);
                if (Version <= 3)
                {
                    rw.TimeSingleNullable(ref n.start);
                    rw.TimeSingleNullable(ref n.end);
                }
                rw.TimeSingle(ref n.startOffset);
                rw.Array<int>(ref n.noticeRecords!); // SPlugEntRecord array
                if (Version >= 2)
                {
                    rw.Boolean(ref n.noDamage);
                    rw.Boolean(ref U01);
                    rw.Boolean(ref n.forceLight);
                    rw.Boolean(ref n.forceHue);
                    if (Version <= 5)
                    {
                        rw.Vec3(ref n.lightTrailColor);
                    }
                    if (Version >= 3)
                    {
                        if (Version >= 11)
                        {
                            rw.Int32(ref U02);
                        }
                        rw.Ident(ref n.playerModel);
                        rw.Vec3(ref U03); // some rgb, new light trail color?
                        rw.ListPackDesc(ref n.skinNames!); // name assumed from getter
                        rw.Boolean(ref n.hasBadges);
                        if (n.HasBadges)
                        {
                            rw.ReadableWritable<SBadge>(ref n.badge);
                        }
                        if (Version >= 4)
                        {
                            if (Version >= 11)
                            {
                                rw.String(ref n.skinOptions);
                            }
                            rw.ListReadableWritable<Key>(ref n.keys!, version: Version);
                            if (Version == 5)
                            {
                                rw.Single(ref U04);
                            }
                            if (Version >= 7)
                            {
                                rw.String(ref n.ghostName);
                                if (Version >= 8)
                                {
                                    rw.Int32(ref U05);
                                    if (Version >= 11)
                                    {
                                        rw.Int32(ref U06);
                                        rw.Int32(ref U07);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x0329F002, "SkinOptions")]
        public partial class Chunk0329F002 : Chunk<CGameCtnMediaBlockEntity>
        {
            public override uint Id => 0x0329F002;


            public override void ReadWrite(CGameCtnMediaBlockEntity n, GbxReaderWriter rw)
            {
                rw.String(ref n.skinOptions);
            }
        }

        public sealed partial class SSticker : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref u01);
                rw.String(ref u02);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private ELights lights;
            public ELights Lights { get => lights; set => lights = value; }

            private float? u01;
            public float? U01 { get => u01; set => u01 = value; }

            private int? u02;
            public int? U02 { get => u02; set => u02 = value; }

            private int? u03;
            public int? U03 { get => u03; set => u03 = value; }

            private float trailIntensity;
            public float TrailIntensity { get => trailIntensity; set => trailIntensity = value; }

            private float selfIllumIntensity;
            public float SelfIllumIntensity { get => selfIllumIntensity; set => selfIllumIntensity = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.EnumInt32<ELights>(ref lights);
                if (v >= 6)
                {
                    rw.Single(ref u01);
                    rw.Int32(ref u02);
                    rw.Int32(ref u03);
                    rw.Single(ref trailIntensity);
                    if (v >= 9)
                    {
                        rw.Single(ref selfIllumIntensity);
                    }
                }
            }
        }

        public sealed partial class SBadge : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private Vec3 color;
            public Vec3 Color { get => color; set => color = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private List<SSticker>? stickers;
            public List<SSticker>? Stickers { get => stickers; set => stickers = value; }

            private List<string>? layers;
            public List<string>? Layers { get => layers; set => layers = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                rw.Vec3(ref color);
                if (v == 0)
                {
                    rw.Int32(ref u01);
                    rw.String(ref u02);
                }
                rw.ListReadableWritable<SSticker>(ref stickers!);
                rw.ListString(ref layers!);
            }
        }

        public enum ELights
        {
            Auto,
            On,
            Off,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0329F000 => new Chunk0329F000(),
            0x0329F002 => new Chunk0329F002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03129000)]
    public partial class CGameCtnMediaBlockTimeSpeed : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03129000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03085000>]
        [AppliedWithChunk<Chunk03129000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x03085000)]
        public partial class Chunk03085000 : Chunk<CGameCtnMediaBlockTimeSpeed>
        {
            public override uint Id => 0x03085000;


            public override void ReadWrite(CGameCtnMediaBlockTimeSpeed n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        [Chunk(0x03129000)]
        public partial class Chunk03129000 : Chunk<CGameCtnMediaBlockTimeSpeed>
        {
            public override uint Id => 0x03129000;


            public override void ReadWrite(CGameCtnMediaBlockTimeSpeed n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float speed;
            public float Speed { get => speed; set => speed = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref speed);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03085000 => new Chunk03085000(),
            0x03129000 => new Chunk03129000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03271000)]
    public partial class CGameCtnDecorationMaterialModifiers : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03271000;
    }

    [Class(0x0325E000)]
    public partial class CGameCtnMediaBlockCheatEmptyCars : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x0325E000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk0325E000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk0325E000>]
        public TimeSingle End { get => end; set => end = value; }

        private CPlugDataTape? dataTape;
        [AppliedWithChunk<Chunk0325E000>]
        public CPlugDataTape? DataTape { get => dataTape; set => dataTape = value; }

        [Chunk(0x0325E000)]
        public partial class Chunk0325E000 : Chunk<CGameCtnMediaBlockCheatEmptyCars>
        {
            public override uint Id => 0x0325E000;


            public override void ReadWrite(CGameCtnMediaBlockCheatEmptyCars n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                rw.NodeRef<CPlugDataTape>(ref n.dataTape);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0325E000 => new Chunk0325E000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03120000)]
    public partial class CGameCtnAutoTerrain : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03120000;

        private Int3 offset;
        [AppliedWithChunk<Chunk03120001>]
        public Int3 Offset { get => offset; set => offset = value; }

        private CGameCtnZoneGenealogy? genealogy;
        [AppliedWithChunk<Chunk03120001>]
        public CGameCtnZoneGenealogy? Genealogy { get => genealogy; set => genealogy = value; }

        [Chunk(0x03120001)]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03120001 : Chunk<CGameCtnAutoTerrain>
        {
            public override uint Id => 0x03120001;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnAutoTerrain n, GbxReaderWriter rw)
            {
                rw.Int3(ref n.offset);
                rw.NodeRef<CGameCtnZoneGenealogy>(ref n.genealogy);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03120001 => new Chunk03120001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03126000)]
    public partial class CGameCtnMediaBlockDOF : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03126000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03126000>]
        [AppliedWithChunk<Chunk03126001>]
        [AppliedWithChunk<Chunk03126002>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x03126000)]
        public partial class Chunk03126000 : Chunk<CGameCtnMediaBlockDOF>
        {
            public override uint Id => 0x03126000;


            public override void ReadWrite(CGameCtnMediaBlockDOF n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 0);
            }
        }

        [Chunk(0x03126001)]
        public partial class Chunk03126001 : Chunk<CGameCtnMediaBlockDOF>
        {
            public override uint Id => 0x03126001;


            public override void ReadWrite(CGameCtnMediaBlockDOF n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 1);
            }
        }

        [Chunk(0x03126002)]
        public partial class Chunk03126002 : Chunk<CGameCtnMediaBlockDOF>
        {
            public override uint Id => 0x03126002;


            public override void ReadWrite(CGameCtnMediaBlockDOF n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 2);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float zFocus;
            public float ZFocus { get => zFocus; set => zFocus = value; }

            private float lensSize;
            public float LensSize { get => lensSize; set => lensSize = value; }

            private int? target;
            public int? Target { get => target; set => target = value; }

            private Vec3? targetPosition;
            public Vec3? TargetPosition { get => targetPosition; set => targetPosition = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref zFocus);
                rw.Single(ref lensSize);
                if (v >= 1)
                {
                    rw.Int32(ref target);
                    if (v >= 2)
                    {
                        rw.Vec3(ref targetPosition);
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03126000 => new Chunk03126000(),
            0x03126001 => new Chunk03126001(),
            0x03126002 => new Chunk03126002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03056000)]
    public partial class CGameCtnBlockInfoRectAsym : CGameCtnBlockInfo, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03056000;
    }

    [Class(0x03092000)]
    public partial class CGameCtnGhost : CGameGhost, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03092000;

        private int appearanceVersion;
        [AppliedWithChunk<Chunk03092000>]
        public int AppearanceVersion { get => appearanceVersion; set => appearanceVersion = value; }

        private Ident? playerModel;
        [AppliedWithChunk<Chunk03092000>]
        [AppliedWithChunk<Chunk03092003>]
        [AppliedWithChunk<Chunk03092006>]
        [AppliedWithChunk<Chunk0309200D>]
        [AppliedWithChunk<Chunk03092018>]
        public Ident? PlayerModel { get => playerModel; set => playerModel = value; }

        private Vec3 lightTrailColor;
        [AppliedWithChunk<Chunk03092000>]
        [AppliedWithChunk<Chunk03092007>]
        [AppliedWithChunk<Chunk03092009>]
        public Vec3 LightTrailColor { get => lightTrailColor; set => lightTrailColor = value; }

        private List<PackDesc>? skinPackDescs;
        [AppliedWithChunk<Chunk03092000>]
        [AppliedWithChunk<Chunk03092017>]
        public List<PackDesc>? SkinPackDescs { get => skinPackDescs; set => skinPackDescs = value; }

        private bool hasBadges;
        [AppliedWithChunk<Chunk03092000>]
        public bool HasBadges { get => hasBadges; set => hasBadges = value; }

        private SBadge? badge;
        [AppliedWithChunk<Chunk03092000>]
        public SBadge? Badge { get => badge; set => badge = value; }

        private string? ghostAvatarName;
        [AppliedWithChunk<Chunk03092000>]
        [AppliedWithChunk<Chunk03092017>]
        public string? GhostAvatarName { get => ghostAvatarName; set => ghostAvatarName = value; }

        private string? recordingContext;
        [AppliedWithChunk<Chunk03092000>]
        public string? RecordingContext { get => recordingContext; set => recordingContext = value; }

        private CPlugEntRecordData? recordData;
        [AppliedWithChunk<Chunk03092000>]
        public CPlugEntRecordData? RecordData { get => recordData; set => recordData = value; }

        private string? ghostTrigram;
        [AppliedWithChunk<Chunk03092000>]
        public string? GhostTrigram { get => ghostTrigram; set => ghostTrigram = value; }

        private string? ghostZone;
        [AppliedWithChunk<Chunk03092000>]
        public string? GhostZone { get => ghostZone; set => ghostZone = value; }

        private string? skinFile;
        [AppliedWithChunk<Chunk03092003>]
        [AppliedWithChunk<Chunk03092006>]
        [AppliedWithChunk<Chunk0309200D>]
        public string? SkinFile { get => skinFile; set => skinFile = value; }

        private Checkpoint[]? checkpoints;
        [AppliedWithChunk<Chunk03092004>]
        [AppliedWithChunk<Chunk0309200B>]
        public Checkpoint[]? Checkpoints { get => checkpoints; set => checkpoints = value; }

        private TimeInt32? raceTime;
        [AppliedWithChunk<Chunk03092005>]
        public TimeInt32? RaceTime { get => raceTime; set => raceTime = value; }

        private int? respawns;
        [AppliedWithChunk<Chunk03092008>]
        public int? Respawns { get => respawns; set => respawns = value; }

        private int? stuntScore;
        [AppliedWithChunk<Chunk0309200A>]
        public int? StuntScore { get => stuntScore; set => stuntScore = value; }

        private string? ghostLogin;
        [AppliedWithChunk<Chunk0309200F>]
        public string? GhostLogin { get => ghostLogin; set => ghostLogin = value; }

        private string? validate_ChallengeUid;
        [AppliedWithChunk<Chunk03092010>]
        public string? Validate_ChallengeUid { get => validate_ChallengeUid; set => validate_ChallengeUid = value; }

        private PlayerInputData[]? playerInputs;
        [AppliedWithChunk<Chunk0309201D>]
        public PlayerInputData[]? PlayerInputs { get => playerInputs; set => playerInputs = value; }

        private OldSettingsInfos[]? oldSettings;
        [AppliedWithChunk<Chunk03092022>]
        public OldSettingsInfos[]? OldSettings { get => oldSettings; set => oldSettings = value; }

        private SettingsInfos[]? settings;
        [AppliedWithChunk<Chunk03092022>]
        public SettingsInfos[]? Settings { get => settings; set => settings = value; }

        private MatchReplaySeparator[]? matchReplaySeparators;
        [AppliedWithChunk<Chunk03092024>]
        public MatchReplaySeparator[]? MatchReplaySeparators { get => matchReplaySeparators; set => matchReplaySeparators = value; }

        private DateTimeOffset? walltimeStartTimestamp;
        [AppliedWithChunk<Chunk0309202C>]
        public DateTimeOffset? WalltimeStartTimestamp { get => walltimeStartTimestamp; set => walltimeStartTimestamp = value; }

        private DateTimeOffset? walltimeEndTimestamp;
        [AppliedWithChunk<Chunk0309202C>]
        public DateTimeOffset? WalltimeEndTimestamp { get => walltimeEndTimestamp; set => walltimeEndTimestamp = value; }

        [Chunk(0x0304F001, "TMCP")]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk0304F001 : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x0304F001;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.TMF;

        }

        [Chunk(0x03092000)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020, 2, 2, 9)]
        public partial class Chunk03092000 : SkippableChunk<CGameCtnGhost>, IVersionable
        {
            public override uint Id => 0x03092000;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public string? U01;
            public bool U02;
            public int[]? U03;

            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 9)
                {
                    rw.Int32(ref n.appearanceVersion);
                }
                rw.Ident(ref n.playerModel);
                rw.Vec3(ref n.lightTrailColor);
                rw.ListPackDesc(ref n.skinPackDescs!);
                rw.Boolean(ref n.hasBadges); // boolnode?
                if (n.HasBadges)
                {
                    rw.ReadableWritable<SBadge>(ref n.badge);
                }
                if (n.AppearanceVersion>=1)
                {
                    rw.String(ref U01);
                }
                n.GhostNickname = rw.String(n.GhostNickname);
                rw.String(ref n.ghostAvatarName);
                if (Version >= 2)
                {
                    rw.String(ref n.recordingContext);
                    if (Version >= 4)
                    {
                        rw.Boolean(ref U02);
                        if (Version >= 5)
                        {
                            rw.NodeRef<CPlugEntRecordData>(ref n.recordData);
                            rw.Array<int>(ref U03!);
                            if (Version >= 6)
                            {
                                rw.String(ref n.ghostTrigram);
                                if (Version >= 7)
                                {
                                    rw.String(ref n.ghostZone);
                                    if (Version >= 8)
                                    {
                                        n.GhostClubTag = rw.String(n.GhostClubTag);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x03092003)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU)]
        public partial class Chunk03092003 : Chunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092003;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU;


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.Ident(ref n.playerModel);
                rw.String(ref n.skinFile);
                n.GhostNickname = rw.String(n.GhostNickname);
            }
        }

        [Chunk(0x03092004)]
        [ChunkGameVersion(GameVersion.TMPU)]
        public partial class Chunk03092004 : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092004;

            public override GameVersion GameVersion => GameVersion.TMPU;


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<Checkpoint>(ref n.checkpoints!);
            }
        }

        [Chunk(0x03092005, "race time")]
        [ChunkGameVersion(GameVersion.TMPU | GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03092005 : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092005;

            public override GameVersion GameVersion => GameVersion.TMPU | GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.TimeInt32Nullable(ref n.raceTime);
            }
        }

        [Chunk(0x03092006)]
        [ChunkGameVersion(GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk03092006 : Chunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092006;

            public override GameVersion GameVersion => GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC;

            public int U01;

            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.Ident(ref n.playerModel);
                rw.String(ref n.skinFile);
                rw.Int32(ref U01);
                n.GhostNickname = rw.String(n.GhostNickname);
            }
        }

        [Chunk(0x03092007, "old light trail color")]
        public partial class Chunk03092007 : Chunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092007;


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.lightTrailColor);
            }
        }

        [Chunk(0x03092008, "respawns")]
        [ChunkGameVersion(GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03092008 : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092008;

            public override GameVersion GameVersion => GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.respawns);
            }
        }

        [Chunk(0x03092009, "light trail color")]
        [ChunkGameVersion(GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3)]
        public partial class Chunk03092009 : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092009;

            public override GameVersion GameVersion => GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3;


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.lightTrailColor);
            }
        }

        [Chunk(0x0309200A, "stunt score")]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309200A : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309200A;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.stuntScore);
            }
        }

        [Chunk(0x0309200B, "checkpoint times")]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309200B : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309200B;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<Checkpoint>(ref n.checkpoints!, version: 1);
            }
        }

        [Chunk(0x0309200C)]
        [ChunkGameVersion(GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309200C : Chunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309200C;

            public override GameVersion GameVersion => GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int U01;

            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0309200D)]
        [ChunkGameVersion(GameVersion.TMU)]
        public partial class Chunk0309200D : Chunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309200D;

            public override GameVersion GameVersion => GameVersion.TMU;

            public int U01;
            public int U02;
            public int U03;
            public int U04;

            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.Ident(ref n.playerModel);
                rw.String(ref n.skinFile);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                n.GhostNickname = rw.String(n.GhostNickname);
            }
        }

        [Chunk(0x0309200E, "GhostUid")]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309200E : Chunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309200E;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x0309200F, "ghost login")]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309200F : Chunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309200F;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.String(ref n.ghostLogin);
            }
        }

        [Chunk(0x03092010, "validation map UID")]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03092010 : Chunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092010;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.Id(ref n.validate_ChallengeUid);
            }
        }

        [Chunk(0x03092011, "validation TMU")]
        [ChunkGameVersion(GameVersion.TMU)]
        public partial class Chunk03092011 : Chunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092011;

            public override GameVersion GameVersion => GameVersion.TMU;

        }

        [Chunk(0x03092012)]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.TMF)]
        public partial class Chunk03092012 : Chunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092012;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.TMF;

            public uint U01;
#if NET7_0_OR_GREATER
            public UInt128 U02;

#endif
            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
#if NET7_0_OR_GREATER
                rw.UInt128(ref U02);
#endif
            }
        }

        [Chunk(0x03092013)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03092013 : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092013;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int U01;
            public int U02;

            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
            }
        }

        [Chunk(0x03092014)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03092014 : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092014;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int U01;

            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03092015, "ghost nickname")]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk03092015 : Chunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092015;

            public override GameVersion GameVersion => GameVersion.TMF;


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                n.GhostNickname = rw.Id(n.GhostNickname);
            }
        }

        [Chunk(0x03092017, "ghost metadata")]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3)]
        public partial class Chunk03092017 : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092017;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3;


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.ListPackDesc(ref n.skinPackDescs!);
                n.GhostNickname = rw.String(n.GhostNickname);
                rw.String(ref n.ghostAvatarName);
            }
        }

        [Chunk(0x03092018)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3)]
        public partial class Chunk03092018 : Chunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092018;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3;


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.Ident(ref n.playerModel);
            }
        }

        [Chunk(0x03092019, "validation TMUF")]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk03092019 : Chunk03092011
        {
            public override uint Id => 0x03092019;

            public override GameVersion GameVersion => GameVersion.TMF;

        }

        [Chunk(0x0309201A, "checkpoint count")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309201A : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309201A;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x0309201B, "race result")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309201B : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309201B;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x0309201C)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0309201C : Chunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309201C;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public UInt256 U01;

            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.UInt256(ref U01);
            }
        }

        [Chunk(0x0309201D, "player input data")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020, 3, 3, 3, 4)]
        public partial class Chunk0309201D : SkippableChunk<CGameCtnGhost>, IVersionable
        {
            public override uint Id => 0x0309201D;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<PlayerInputData>(ref n.playerInputs!, version: Version);
            }
        }

        [Chunk(0x0309201F, "OldColorHistory")]
        [ChunkGameVersion(GameVersion.MP4)]
        public partial class Chunk0309201F : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309201F;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.MP4;

        }

        [Chunk(0x03092021, "OldKeyStrokes")]
        public partial class Chunk03092021 : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092021;

            public override bool Ignore => true;

        }

        [Chunk(0x03092022, "settings info")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03092022 : SkippableChunk<CGameCtnGhost>, IVersionable
        {
            public override uint Id => 0x03092022;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 1)
                {
                    rw.ArrayReadableWritable<OldSettingsInfos>(ref n.oldSettings!);
                }
                if (Version >= 2)
                {
                    rw.ArrayReadableWritable<SettingsInfos>(ref n.settings!);
                }
            }
        }

        [Chunk(0x03092023, "anticheat data")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03092023 : SkippableChunk<CGameCtnGhost>, IVersionable
        {
            public override uint Id => 0x03092023;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public string? U01;
            public int U02;
            public string? U03;
            public int U04;
            public int U05;
            public string? U06;
            public int U07;
            public string? U08;
            public byte U09;
            public int U10;
            public int U11;
            public byte U12;
            public byte U13;

            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
                rw.Int32(ref U02);
                rw.String(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.String(ref U06);
                rw.Int32(ref U07);
                rw.String(ref U08);
                if (Version >= 2)
                {
                    rw.Byte(ref U09);
                    rw.Int32(ref U10);
                    rw.Int32(ref U11);
                    if (Version >= 3)
                    {
                        rw.Byte(ref U12);
                        rw.Byte(ref U13);
                    }
                }
            }
        }

        [Chunk(0x03092024, "match replay separators")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03092024 : SkippableChunk<CGameCtnGhost>, IVersionable
        {
            public override uint Id => 0x03092024;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<MatchReplaySeparator>(ref n.matchReplaySeparators!);
            }
        }

        [Chunk(0x03092025, "validation TM2")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020, 0, 0, 0, 1)]
        public partial class Chunk03092025 : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092025;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03092026)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03092026 : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092026;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

#if NET7_0_OR_GREATER
            public UInt128 U01;

#endif
            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
#if NET7_0_OR_GREATER
                rw.UInt128(ref U01);
#endif
            }
        }

        [Chunk(0x03092027, "timed pixel array")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03092027 : SkippableChunk<CGameCtnGhost>, IVersionable
        {
            public override uint Id => 0x03092027;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public CPlugTimedPixelArray[]? U01;
            public int[]? U02;
            public CPlugTimedPixelArray[]? U03;

            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayNodeRef<CPlugTimedPixelArray>(ref U01!);
                if (Version >= 1)
                {
                    rw.Array<int>(ref U02!);
                    if (Version >= 3)
                    {
                        rw.ArrayNodeRef<CPlugTimedPixelArray>(ref U03!);
                    }
                }
            }
        }

        [Chunk(0x03092028, "title id")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03092028 : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x03092028;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03092029)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk03092029 : SkippableChunk<CGameCtnGhost>, IVersionable
        {
            public override uint Id => 0x03092029;

            public override GameVersion GameVersion => GameVersion.TM2020;

            public int Version { get; set; }

            public int U01;
            public string? U02;
            public string? U03;
            public string? U04;

            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.String(ref U02);
                rw.String(ref U03);
                rw.String(ref U04);
            }
        }

        [Chunk(0x0309202A)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0309202A : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309202A;

            public override GameVersion GameVersion => GameVersion.TM2020;

            public int U01;
            public int U02;

            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
            }
        }

        [Chunk(0x0309202B)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0309202B : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309202B;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x0309202C)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0309202C : SkippableChunk<CGameCtnGhost>, IVersionable
        {
            public override uint Id => 0x0309202C;

            public override GameVersion GameVersion => GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.UnixTime(ref n.walltimeStartTimestamp);
                rw.UnixTime(ref n.walltimeEndTimestamp);
            }
        }

        [Chunk(0x0309202D)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0309202D : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309202D;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x0309202E)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0309202E : SkippableChunk<CGameCtnGhost>
        {
            public override uint Id => 0x0309202E;

            public override GameVersion GameVersion => GameVersion.TM2020;

            public string? U01;

            public override void ReadWrite(CGameCtnGhost n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
            }
        }

        public sealed partial class Checkpoint : IReadableWritable
        {

            private TimeInt32? time;
            public TimeInt32? Time { get => time; set => time = value; }

            private float? speed;
            public float? Speed { get => speed; set => speed = value; }

            private int? stuntsScore;
            public int? StuntsScore { get => stuntsScore; set => stuntsScore = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeInt32Nullable(ref time);
                if (v == 0)
                {
                    rw.Single(ref speed);
                }
                if (v == 1)
                {
                    rw.Int32(ref stuntsScore);
                }
            }
        }

        public sealed partial class PlayerInputData : IReadableWritable
        {

            private EVersion version;
            public EVersion Version { get => version; set => version = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private TimeInt32? startOffset;
            public TimeInt32? StartOffset { get => startOffset; set => startOffset = value; }

            private int ticks;
            public int Ticks { get => ticks; set => ticks = value; }

            private byte[]? data;
            public byte[]? Data { get => data; set => data = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.EnumInt32<EVersion>(ref this.version); // 8 in ShootMania, 12 in TM2020
                rw.Int32(ref u01);
                if (v >= 4)
                {
                    rw.TimeInt32Nullable(ref startOffset);
                }
                rw.Int32(ref ticks);
                rw.Data(ref data);
            }
        }

        public sealed partial class MatchReplaySeparator : IReadableWritable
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

        public sealed partial class SSticker : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref u01);
                rw.String(ref u02);
            }
        }

        public sealed partial class OldSettingsInfos : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
            }
        }

        public sealed partial class SBadge : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private Vec3 color;
            public Vec3 Color { get => color; set => color = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private List<SSticker>? stickers;
            public List<SSticker>? Stickers { get => stickers; set => stickers = value; }

            private List<string>? layers;
            public List<string>? Layers { get => layers; set => layers = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                rw.Vec3(ref color);
                if (Version==0)
                {
                    rw.Int32(ref u01);
                    rw.String(ref u02);
                }
                rw.ListReadableWritable<SSticker>(ref stickers!);
                rw.ListString(ref layers!);
            }
        }

        public sealed partial class SettingsInfos : IReadableWritable
        {

            private bool u01;
            public bool U01 { get => u01; set => u01 = value; }

            private bool u02;
            public bool U02 { get => u02; set => u02 = value; }

            private byte u03;
            public byte U03 { get => u03; set => u03 = value; }

            private bool u04;
            public bool U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            private bool u06;
            public bool U06 { get => u06; set => u06 = value; }

            private float u07;
            public float U07 { get => u07; set => u07 = value; }

            private float[]? u08;
            public float[]? U08 { get => u08; set => u08 = value; }

            private string? u09;
            public string? U09 { get => u09; set => u09 = value; }

            private Int3 u10;
            public Int3 U10 { get => u10; set => u10 = value; }

            private float u11;
            public float U11 { get => u11; set => u11 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Boolean(ref u01);
                rw.Boolean(ref u02);
                rw.Byte(ref u03);
                rw.Boolean(ref u04);
                rw.Single(ref u05);
                rw.Boolean(ref u06);
                rw.Single(ref u07);
                rw.Array<float>(ref u08!);
                rw.String(ref u09);
                if (v >= 3)
                {
                    rw.Int3(ref u10);
                    if (v >= 4)
                    {
                        rw.Single(ref u11);
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0304F001 => new Chunk0304F001(),
            0x03092000 => new Chunk03092000(),
            0x03092003 => new Chunk03092003(),
            0x03092004 => new Chunk03092004(),
            0x03092005 => new Chunk03092005(),
            0x03092006 => new Chunk03092006(),
            0x03092007 => new Chunk03092007(),
            0x03092008 => new Chunk03092008(),
            0x03092009 => new Chunk03092009(),
            0x0309200A => new Chunk0309200A(),
            0x0309200B => new Chunk0309200B(),
            0x0309200C => new Chunk0309200C(),
            0x0309200D => new Chunk0309200D(),
            0x0309200E => new Chunk0309200E(),
            0x0309200F => new Chunk0309200F(),
            0x03092010 => new Chunk03092010(),
            0x03092011 => new Chunk03092011(),
            0x03092012 => new Chunk03092012(),
            0x03092013 => new Chunk03092013(),
            0x03092014 => new Chunk03092014(),
            0x03092015 => new Chunk03092015(),
            0x03092017 => new Chunk03092017(),
            0x03092018 => new Chunk03092018(),
            0x03092019 => new Chunk03092019(),
            0x0309201A => new Chunk0309201A(),
            0x0309201B => new Chunk0309201B(),
            0x0309201C => new Chunk0309201C(),
            0x0309201D => new Chunk0309201D(),
            0x0309201F => new Chunk0309201F(),
            0x03092021 => new Chunk03092021(),
            0x03092022 => new Chunk03092022(),
            0x03092023 => new Chunk03092023(),
            0x03092024 => new Chunk03092024(),
            0x03092025 => new Chunk03092025(),
            0x03092026 => new Chunk03092026(),
            0x03092027 => new Chunk03092027(),
            0x03092028 => new Chunk03092028(),
            0x03092029 => new Chunk03092029(),
            0x0309202A => new Chunk0309202A(),
            0x0309202B => new Chunk0309202B(),
            0x0309202C => new Chunk0309202C(),
            0x0309202D => new Chunk0309202D(),
            0x0309202E => new Chunk0309202E(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03050000)]
    public partial class CGameCtnBlockInfoFrontier : CGameCtnBlockInfo, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03050000;

        [Chunk(0x03050000)]
        public partial class Chunk03050000 : Chunk<CGameCtnBlockInfoFrontier>
        {
            public override uint Id => 0x03050000;

            public bool U01;

            public override void ReadWrite(CGameCtnBlockInfoFrontier n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03050000 => new Chunk03050000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x030A1000)]
    public partial class CGameCtnMediaBlockCameraPath : CGameCtnMediaBlockCamera, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x030A1000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk030A1000>]
        [AppliedWithChunk<Chunk030A1001>]
        [AppliedWithChunk<Chunk030A1002>]
        [AppliedWithChunk<Chunk030A1003>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x030A1000)]
        public partial class Chunk030A1000 : Chunk<CGameCtnMediaBlockCameraPath>
        {
            public override uint Id => 0x030A1000;


            public override void ReadWrite(CGameCtnMediaBlockCameraPath n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 0);
            }
        }

        [Chunk(0x030A1001)]
        public partial class Chunk030A1001 : Chunk<CGameCtnMediaBlockCameraPath>
        {
            public override uint Id => 0x030A1001;


            public override void ReadWrite(CGameCtnMediaBlockCameraPath n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 1);
            }
        }

        [Chunk(0x030A1002)]
        public partial class Chunk030A1002 : Chunk<CGameCtnMediaBlockCameraPath>
        {
            public override uint Id => 0x030A1002;


            public override void ReadWrite(CGameCtnMediaBlockCameraPath n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 2);
            }
        }

        [Chunk(0x030A1003)]
        public partial class Chunk030A1003 : Chunk<CGameCtnMediaBlockCameraPath>, IVersionable
        {
            public override uint Id => 0x030A1003;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockCameraPath n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<Key>(ref n.keys!, version: Version);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private Vec3 position;
            public Vec3 Position { get => position; set => position = value; }

            private Vec3 pitchYawRoll;
            public Vec3 PitchYawRoll { get => pitchYawRoll; set => pitchYawRoll = value; }

            private float fov;
            public float Fov { get => fov; set => fov = value; }

            private float nearZ;
            public float NearZ { get => nearZ; set => nearZ = value; }

            private bool anchorRot;
            public bool AnchorRot { get => anchorRot; set => anchorRot = value; }

            private int anchor;
            public int Anchor { get => anchor; set => anchor = value; }

            private bool anchorVis;
            public bool AnchorVis { get => anchorVis; set => anchorVis = value; }

            private int target;
            public int Target { get => target; set => target = value; }

            private Vec3 targetPosition;
            public Vec3 TargetPosition { get => targetPosition; set => targetPosition = value; }

            private float weight;
            public float Weight { get => weight; set => weight = value; }

            private Quat u01;
            public Quat U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Vec3(ref position);
                rw.Vec3(ref pitchYawRoll); // Pitch, yaw and roll in radians.
                rw.Single(ref fov);
                if (v >= 3)
                {
                    rw.Single(ref nearZ);
                }
                rw.Boolean(ref anchorRot);
                rw.Int32(ref anchor);
                rw.Boolean(ref anchorVis);
                rw.Int32(ref target);
                rw.Vec3(ref targetPosition);
                rw.Single(ref weight);
                rw.Quat(ref u01); // some rotation (yaw + pitch + roll + squad)
                if (v >= 4)
                {
                    rw.Int32(ref u02); // 5 or -1, on v4 related to NSceneEntityIdAllocator::GetClientIdFromSceneUId
                    rw.Int32(ref u03); // 1699124 or -1, on v4 related to NSceneEntityIdAllocator::GetClientIdFromSceneUId
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030A1000 => new Chunk030A1000(),
            0x030A1001 => new Chunk030A1001(),
            0x030A1002 => new Chunk030A1002(),
            0x030A1003 => new Chunk030A1003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03079000)]
    public partial class CGameCtnMediaClip : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03079000;

        private CSceneLayout? scene;
        [AppliedWithChunk<Chunk03079004>]
        public CSceneLayout? Scene { get => scene; set => scene = value; }

        private int localPlayerClipEntIndex = -1 ;
        [AppliedWithChunk<Chunk03079007>]
        [AppliedWithChunk<Chunk0307900D>]
        public int LocalPlayerClipEntIndex { get => localPlayerClipEntIndex; set => localPlayerClipEntIndex = value; }

        private bool stopWhenLeave;
        [AppliedWithChunk<Chunk0307900A>]
        [AppliedWithChunk<Chunk0307900D>]
        public bool StopWhenLeave { get => stopWhenLeave; set => stopWhenLeave = value; }

        private bool stopWhenRespawn;
        [AppliedWithChunk<Chunk0307900D>]
        public bool StopWhenRespawn { get => stopWhenRespawn; set => stopWhenRespawn = value; }

        [Chunk(0x03079002, "tracks")]
        public partial class Chunk03079002 : Chunk<CGameCtnMediaClip>
        {
            public override uint Id => 0x03079002;

            public bool U01;

            public override void ReadWrite(CGameCtnMediaClip n, GbxReaderWriter rw)
            {
                rw.ListNodeRef_deprec<CGameCtnMediaTrack>(ref n.tracks!);
                rw.String(ref n.name);
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x03079003, "tracks with sorting")]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU)]
        public partial class Chunk03079003 : Chunk<CGameCtnMediaClip>
        {
            public override uint Id => 0x03079003;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU;


            public override void ReadWrite(CGameCtnMediaClip n, GbxReaderWriter rw)
            {
                rw.ListNodeRef_deprec<CGameCtnMediaTrack>(ref n.tracks!);
                rw.String(ref n.name);
            }
        }

        [Chunk(0x03079004, "Scene")]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.TMF)]
        public partial class Chunk03079004 : Chunk<CGameCtnMediaClip>
        {
            public override uint Id => 0x03079004;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.TMF;


            public override void ReadWrite(CGameCtnMediaClip n, GbxReaderWriter rw)
            {
                rw.NodeRef<CSceneLayout>(ref n.scene);
            }
        }

        [Chunk(0x03079005, "tracks without sorting")]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3)]
        public partial class Chunk03079005 : Chunk03079003
        {
            public override uint Id => 0x03079005;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3;

        }

        [Chunk(0x03079007, "LocalPlayerClipEntIndex")]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3)]
        public partial class Chunk03079007 : Chunk<CGameCtnMediaClip>
        {
            public override uint Id => 0x03079007;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3;


            public override void ReadWrite(CGameCtnMediaClip n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.localPlayerClipEntIndex); // also called LocalPlayerGhostId
            }
        }

        [Chunk(0x03079008)]
        [ChunkGameVersion(GameVersion.MP3)]
        public partial class Chunk03079008 : Chunk<CGameCtnMediaClip>
        {
            public override uint Id => 0x03079008;

            public override GameVersion GameVersion => GameVersion.MP3;

            public float U01 = 0.2f;

            public override void ReadWrite(CGameCtnMediaClip n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        [Chunk(0x03079009)]
        [ChunkGameVersion(GameVersion.MP3)]
        public partial class Chunk03079009 : Chunk<CGameCtnMediaClip>
        {
            public override uint Id => 0x03079009;

            public override GameVersion GameVersion => GameVersion.MP3;

            public string? U01;

            public override void ReadWrite(CGameCtnMediaClip n, GbxReaderWriter rw)
            {
                rw.String(ref U01); // same as 0x00D U02
            }
        }

        [Chunk(0x0307900A, "StopWhenLeave")]
        [ChunkGameVersion(GameVersion.MP3)]
        public partial class Chunk0307900A : Chunk<CGameCtnMediaClip>
        {
            public override uint Id => 0x0307900A;

            public override GameVersion GameVersion => GameVersion.MP3;


            public override void ReadWrite(CGameCtnMediaClip n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.stopWhenLeave);
            }
        }

        [Chunk(0x0307900B)]
        [ChunkGameVersion(GameVersion.MP3)]
        public partial class Chunk0307900B : Chunk<CGameCtnMediaClip>
        {
            public override uint Id => 0x0307900B;

            public override GameVersion GameVersion => GameVersion.MP3;

            public bool U01;

            public override void ReadWrite(CGameCtnMediaClip n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01); // probably NOT StopWhenRespawn
            }
        }

        [Chunk(0x0307900C)]
        public partial class Chunk0307900C : Chunk<CGameCtnMediaClip>
        {
            public override uint Id => 0x0307900C;

            public int U01;

            public override void ReadWrite(CGameCtnMediaClip n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0307900D, "MP tracks")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020, 0, 1)]
        public partial class Chunk0307900D : Chunk<CGameCtnMediaClip>, IVersionable
        {
            public override uint Id => 0x0307900D;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public bool U01;
            public string? U02;
            public float U03;

            public override void ReadWrite(CGameCtnMediaClip n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListNodeRef_deprec<CGameCtnMediaTrack>(ref n.tracks!);
                rw.String(ref n.name);
                rw.Boolean(ref n.stopWhenLeave);
                rw.Boolean(ref U01);
                rw.Boolean(ref n.stopWhenRespawn);
                rw.String(ref U02); // Same as 0x009 U01
                rw.Single(ref U03);
                rw.Int32(ref n.localPlayerClipEntIndex); // = -1
            }
        }

        [Chunk(0x0307900E)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0307900E : SkippableChunk<CGameCtnMediaClip>, IVersionable
        {
            public override uint Id => 0x0307900E;

            public override GameVersion GameVersion => GameVersion.TM2020;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameCtnMediaClip n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03079002 => new Chunk03079002(),
            0x03079003 => new Chunk03079003(),
            0x03079004 => new Chunk03079004(),
            0x03079005 => new Chunk03079005(),
            0x03079007 => new Chunk03079007(),
            0x03079008 => new Chunk03079008(),
            0x03079009 => new Chunk03079009(),
            0x0307900A => new Chunk0307900A(),
            0x0307900B => new Chunk0307900B(),
            0x0307900C => new Chunk0307900C(),
            0x0307900D => new Chunk0307900D(),
            0x0307900E => new Chunk0307900E(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03057000)]
    public partial class CGameCtnBlock : CMwNod, IClass, IReadable, IWritable
    {
        [Hexadecimal] public static new uint Id => 0x03057000;
        public string? Author { get; set; }
        public CPlugCharPhySpecialProperty? PhyCharSpecialProperty { get; set; }
        public SSquareCardEventIds[]? SquareCardEventIds { get; set; }
        public int DecalIntensity { get; set; } = 1;
        public int DecalVariant { get; set; } = -1;

        public void Read(GbxReader r, int v = 0)
        {
            Name = r.ReadId();
            Direction = (Direction)r.ReadByte();
            Coord = r.ReadByte3();
            if (v == 0)
            {
                Flags = r.ReadInt16();
            }
            if (v >= 1)
            {
                Flags = r.ReadInt32();
            }
            if ((Flags&(1<<15))!=0)
            {
                Author = r.ReadId();
                Skin = r.ReadNodeRef<CGameCtnBlockSkin>();
            }
            if (v >= 2)
            {
                if ((Flags&(1<<19))!=0)
                {
                    PhyCharSpecialProperty = r.ReadNodeRef<CPlugCharPhySpecialProperty>();
                }
                if ((Flags&(1<<20))!=0)
                {
                    WaypointSpecialProperty = r.ReadNodeRef<CGameWaypointSpecialProperty>();
                }
                if ((Flags&(1<<18))!=0)
                {
                    SquareCardEventIds = r.ReadArrayReadable<SSquareCardEventIds>();
                }
                if ((Flags&(1<<17))!=0)
                {
                    DecalId = r.ReadId();
                    DecalIntensity = r.ReadInt32();
                    DecalVariant = r.ReadInt32();
                }
            }
        }

        public void Write(GbxWriter w, int v = 0)
        {
            w.WriteIdAsString(Name);
            w.Write((byte)Direction);
            w.Write((Byte3)Coord);
            if (v == 0)
            {
                w.Write((short)Flags);
            }
            if (v >= 1)
            {
                w.Write(Flags);
            }
            if ((Flags&(1<<15))!=0)
            {
                w.WriteIdAsString(Author);
                w.WriteNodeRef<CGameCtnBlockSkin>(Skin);
            }
            if (v >= 2)
            {
                if ((Flags&(1<<19))!=0)
                {
                    w.WriteNodeRef<CPlugCharPhySpecialProperty>(PhyCharSpecialProperty);
                }
                if ((Flags&(1<<20))!=0)
                {
                    w.WriteNodeRef<CGameWaypointSpecialProperty>(WaypointSpecialProperty);
                }
                if ((Flags&(1<<18))!=0)
                {
                    w.WriteArrayWritable<SSquareCardEventIds>(SquareCardEventIds);
                }
                if ((Flags&(1<<17))!=0)
                {
                    w.WriteIdAsString(DecalId);
                    w.Write(DecalIntensity);
                    w.Write(DecalVariant);
                }
            }
        }

        [Chunk(0x03057002)]
        [ChunkGameVersion(GameVersion.TM10)]
        public partial class Chunk03057002 : Chunk<CGameCtnBlock>
        {
            public override uint Id => 0x03057002;

            public override GameVersion GameVersion => GameVersion.TM10;


            public override void Read(CGameCtnBlock n, GbxReader r)
            {
                n.BlockModel = r.ReadIdent();
                n.Direction = (Direction)r.ReadByte(); // Facing direction of the block.
                n.Coord = r.ReadByte3(); // Position of the block on the map in block coordination.
                n.Flags = r.ReadInt32(); // Flags of the block. If the chunk version is null, this value can be presented as <see cref="short"/>.
            }

            public override void Write(CGameCtnBlock n, GbxWriter w)
            {
                w.Write(n.BlockModel);
                w.Write((byte)n.Direction); // Facing direction of the block.
                w.Write((Byte3)n.Coord); // Position of the block on the map in block coordination.
                w.Write(n.Flags); // Flags of the block. If the chunk version is null, this value can be presented as <see cref="short"/>.
            }
        }

        public sealed partial class SSquareCardEventIds : IReadable, IWritable
        {
            public int U01 { get; set; }
            public int U02 { get; set; }
            public Ident[]? U03 { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                U01 = r.ReadInt32();
                U02 = r.ReadInt32();
                U03 = r.ReadArrayIdent();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(U01);
                w.Write(U02);
                w.WriteArray(U03);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03057002 => new Chunk03057002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0316C000)]
    public partial class CGameCtnMediaBlockColoringCapturable : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x0316C000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk0316C000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        private int capturableIndex;
        [AppliedWithChunk<Chunk0316C000>]
        public int CapturableIndex { get => capturableIndex; set => capturableIndex = value; }

        [Chunk(0x0316C000)]
        public partial class Chunk0316C000 : Chunk<CGameCtnMediaBlockColoringCapturable>, IVersionable
        {
            public override uint Id => 0x0316C000;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameCtnMediaBlockColoringCapturable n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.ListReadableWritable<Key>(ref n.keys!);
                if (Version >= 1)
                {
                    rw.Int32(ref n.capturableIndex);
                }
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float hue;
            public float Hue { get => hue; set => hue = value; }

            private float gauge;
            public float Gauge { get => gauge; set => gauge = value; }

            private int emblem;
            public int Emblem { get => emblem; set => emblem = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref hue);
                rw.Single(ref gauge);
                rw.Int32(ref emblem);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0316C000 => new Chunk0316C000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0316D000)]
    public partial class CGameCtnMediaBlockFxCameraBlend : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x0316D000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk0316D000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x0316D000)]
        public partial class Chunk0316D000 : Chunk<CGameCtnMediaBlockFxCameraBlend>, IVersionable
        {
            public override uint Id => 0x0316D000;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockFxCameraBlend n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float captureWeight;
            public float CaptureWeight { get => captureWeight; set => captureWeight = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref captureWeight);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0316D000 => new Chunk0316D000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0308E000)]
    public partial class CGameLeague : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0308E000;

        private string? path;
        [AppliedWithChunk<Chunk0308E001>]
        public string? Path { get => path; set => path = value; }

        private string? name;
        [AppliedWithChunk<Chunk0308E001>]
        public string? Name { get => name; set => name = value; }

        private string? description;
        [AppliedWithChunk<Chunk0308E001>]
        public string? Description { get => description; set => description = value; }

        private string? login;
        [AppliedWithChunk<Chunk0308E001>]
        public string? Login { get => login; set => login = value; }

        private string? flagUrl;
        [AppliedWithChunk<Chunk0308E001>]
        public string? FlagUrl { get => flagUrl; set => flagUrl = value; }

        [Chunk(0x0308E001)]
        public partial class Chunk0308E001 : Chunk<CGameLeague>
        {
            public override uint Id => 0x0308E001;

            public byte U01;

            public override void ReadWrite(CGameLeague n, GbxReaderWriter rw)
            {
                rw.String(ref n.path);
                rw.String(ref n.name);
                rw.String(ref n.description);
                rw.String(ref n.login);
                rw.Byte(ref U01);
                rw.String(ref n.flagUrl);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0308E001 => new Chunk0308E001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03188000)]
    public partial class CGameCtnMediaBlockScenery : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03188000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03188000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        private CPlugDataTape? dataTape;
        [AppliedWithChunk<Chunk03188001>]
        public CPlugDataTape? DataTape { get => dataTape; set => dataTape = value; }

        [Chunk(0x03188000)]
        public partial class Chunk03188000 : Chunk<CGameCtnMediaBlockScenery>, IVersionable
        {
            public override uint Id => 0x03188000;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockScenery n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<Key>(ref n.keys!, version: Version);
            }
        }

        [Chunk(0x03188001)]
        public partial class Chunk03188001 : Chunk<CGameCtnMediaBlockScenery>, IVersionable
        {
            public override uint Id => 0x03188001;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameCtnMediaBlockScenery n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.NodeRef<CPlugDataTape>(ref n.dataTape);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float u01;
            public float U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03188000 => new Chunk03188000(),
            0x03188001 => new Chunk03188001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03172000)]
    public partial class CGameCtnMediaBlockColoringBase : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03172000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03172000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        private int baseIndex;
        [AppliedWithChunk<Chunk03172000>]
        public int BaseIndex { get => baseIndex; set => baseIndex = value; }

        [Chunk(0x03172000)]
        public partial class Chunk03172000 : Chunk<CGameCtnMediaBlockColoringBase>, IVersionable
        {
            public override uint Id => 0x03172000;

            public int Version { get; set; }

            public int U01 = 2;

            public override void ReadWrite(CGameCtnMediaBlockColoringBase n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 2)
                {
                    rw.Int32(ref U01);
                }
                rw.ListReadableWritable<Key>(ref n.keys!, version: Version);
                if (Version >= 1)
                {
                    rw.Int32(ref n.baseIndex);
                }
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float hue;
            public float Hue { get => hue; set => hue = value; }

            private float intensity;
            public float Intensity { get => intensity; set => intensity = value; }

            private short u01;
            public short U01 { get => u01; set => u01 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref hue);
                if (v >= 1)
                {
                    rw.Single(ref intensity);
                    if (v >= 2)
                    {
                        rw.Int16(ref u01);
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03172000 => new Chunk03172000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03199000)]
    public partial class CGameCtnMediaBlockFog : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03199000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03199000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x03199000)]
        public partial class Chunk03199000 : Chunk<CGameCtnMediaBlockFog>, IVersionable
        {
            public override uint Id => 0x03199000;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockFog n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<Key>(ref n.keys!, version: Version);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float intensity;
            public float Intensity { get => intensity; set => intensity = value; }

            private float skyIntensity;
            public float SkyIntensity { get => skyIntensity; set => skyIntensity = value; }

            private float distance;
            public float Distance { get => distance; set => distance = value; }

            private float? coefficient;
            public float? Coefficient { get => coefficient; set => coefficient = value; }

            private Vec3? color;
            public Vec3? Color { get => color; set => color = value; }

            private float? cloudsOpacity;
            public float? CloudsOpacity { get => cloudsOpacity; set => cloudsOpacity = value; }

            private float? cloudsSpeed;
            public float? CloudsSpeed { get => cloudsSpeed; set => cloudsSpeed = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref intensity);
                rw.Single(ref skyIntensity);
                rw.Single(ref distance);
                if (v >= 1)
                {
                    rw.Single(ref coefficient);
                    rw.Vec3(ref color);
                    if (v >= 2)
                    {
                        rw.Single(ref cloudsOpacity);
                        rw.Single(ref cloudsSpeed);
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03199000 => new Chunk03199000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03059000)]
    public partial class CGameCtnBlockSkin : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03059000;

        private string? text;
        [AppliedWithChunk<Chunk03059000>]
        [AppliedWithChunk<Chunk03059001>]
        [AppliedWithChunk<Chunk03059002>]
        public string? Text { get => text; set => text = value; }

        private PackDesc? packDesc;
        [AppliedWithChunk<Chunk03059001>]
        [AppliedWithChunk<Chunk03059002>]
        public PackDesc? PackDesc { get => packDesc; set => packDesc = value; }

        private PackDesc? parentPackDesc;
        [AppliedWithChunk<Chunk03059002>]
        public PackDesc? ParentPackDesc { get => parentPackDesc; set => parentPackDesc = value; }

        private PackDesc? foregroundPackDesc;
        [AppliedWithChunk<Chunk03059003>]
        public PackDesc? ForegroundPackDesc { get => foregroundPackDesc; set => foregroundPackDesc = value; }

        [Chunk(0x03059000, "text")]
        public partial class Chunk03059000 : Chunk<CGameCtnBlockSkin>
        {
            public override uint Id => 0x03059000;

            public string? U01;

            public override void ReadWrite(CGameCtnBlockSkin n, GbxReaderWriter rw)
            {
                rw.String(ref n.text);
                rw.String(ref U01);
            }
        }

        [Chunk(0x03059001, "skin")]
        public partial class Chunk03059001 : Chunk<CGameCtnBlockSkin>
        {
            public override uint Id => 0x03059001;


            public override void ReadWrite(CGameCtnBlockSkin n, GbxReaderWriter rw)
            {
                rw.String(ref n.text);
                rw.PackDesc(ref n.packDesc);
            }
        }

        [Chunk(0x03059002, "skin + parent skin")]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk03059002 : Chunk<CGameCtnBlockSkin>
        {
            public override uint Id => 0x03059002;

            public override GameVersion GameVersion => GameVersion.TMF;


            public override void ReadWrite(CGameCtnBlockSkin n, GbxReaderWriter rw)
            {
                rw.String(ref n.text);
                rw.PackDesc(ref n.packDesc);
                rw.PackDesc(ref n.parentPackDesc);
            }
        }

        [Chunk(0x03059003, "secondary skin")]
        public partial class Chunk03059003 : Chunk<CGameCtnBlockSkin>, IVersionable
        {
            public override uint Id => 0x03059003;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnBlockSkin n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.PackDesc(ref n.foregroundPackDesc);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03059000 => new Chunk03059000(),
            0x03059001 => new Chunk03059001(),
            0x03059002 => new Chunk03059002(),
            0x03059003 => new Chunk03059003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03039000)]
    public partial class CGameCtnDecorationAudio : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03039000;

        private CPlugAudioEnvironment? audioEnvOutsideOpen;
        [AppliedWithChunk<Chunk03039001>]
        [AppliedWithChunk<Chunk03039004>]
        public CPlugAudioEnvironment? AudioEnvOutsideOpen { get => audioEnvOutsideOpenFile?.GetNode(ref audioEnvOutsideOpen) ?? audioEnvOutsideOpen; set => audioEnvOutsideOpen = value; }
        private Components.GbxRefTableFile? audioEnvOutsideOpenFile;
        public Components.GbxRefTableFile? AudioEnvOutsideOpenFile { get => audioEnvOutsideOpenFile; set => audioEnvOutsideOpenFile = value; }
        public CPlugAudioEnvironment? GetAudioEnvOutsideOpen(GbxReadSettings settings = default, bool exceptions = false) => audioEnvOutsideOpenFile?.GetNode(ref audioEnvOutsideOpen, settings, exceptions) ?? audioEnvOutsideOpen;

        private CPlugAudioEnvironment? audioEnvOutsideEnclosed;
        [AppliedWithChunk<Chunk03039001>]
        [AppliedWithChunk<Chunk03039004>]
        public CPlugAudioEnvironment? AudioEnvOutsideEnclosed { get => audioEnvOutsideEnclosedFile?.GetNode(ref audioEnvOutsideEnclosed) ?? audioEnvOutsideEnclosed; set => audioEnvOutsideEnclosed = value; }
        private Components.GbxRefTableFile? audioEnvOutsideEnclosedFile;
        public Components.GbxRefTableFile? AudioEnvOutsideEnclosedFile { get => audioEnvOutsideEnclosedFile; set => audioEnvOutsideEnclosedFile = value; }
        public CPlugAudioEnvironment? GetAudioEnvOutsideEnclosed(GbxReadSettings settings = default, bool exceptions = false) => audioEnvOutsideEnclosedFile?.GetNode(ref audioEnvOutsideEnclosed, settings, exceptions) ?? audioEnvOutsideEnclosed;

        private float soundAttenuationInEditor;
        [AppliedWithChunk<Chunk03039002>]
        public float SoundAttenuationInEditor { get => soundAttenuationInEditor; set => soundAttenuationInEditor = value; }

        private CPlugAudioBalance? audioBalance_PlaygroundLoud;
        [AppliedWithChunk<Chunk03039003>]
        [AppliedWithChunk<Chunk03039003>]
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_PlaygroundLoud { get => audioBalance_PlaygroundLoudFile?.GetNode(ref audioBalance_PlaygroundLoud) ?? audioBalance_PlaygroundLoud; set => audioBalance_PlaygroundLoud = value; }
        private Components.GbxRefTableFile? audioBalance_PlaygroundLoudFile;
        public Components.GbxRefTableFile? AudioBalance_PlaygroundLoudFile { get => audioBalance_PlaygroundLoudFile; set => audioBalance_PlaygroundLoudFile = value; }
        public CPlugAudioBalance? GetAudioBalance_PlaygroundLoud(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_PlaygroundLoudFile?.GetNode(ref audioBalance_PlaygroundLoud, settings, exceptions) ?? audioBalance_PlaygroundLoud;

        private CPlugAudioBalance? audioBalance_ReplayLoud;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_ReplayLoud { get => audioBalance_ReplayLoudFile?.GetNode(ref audioBalance_ReplayLoud) ?? audioBalance_ReplayLoud; set => audioBalance_ReplayLoud = value; }
        private Components.GbxRefTableFile? audioBalance_ReplayLoudFile;
        public Components.GbxRefTableFile? AudioBalance_ReplayLoudFile { get => audioBalance_ReplayLoudFile; set => audioBalance_ReplayLoudFile = value; }
        public CPlugAudioBalance? GetAudioBalance_ReplayLoud(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_ReplayLoudFile?.GetNode(ref audioBalance_ReplayLoud, settings, exceptions) ?? audioBalance_ReplayLoud;

        private CPlugAudioBalance? audioBalance_Podium;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_Podium { get => audioBalance_PodiumFile?.GetNode(ref audioBalance_Podium) ?? audioBalance_Podium; set => audioBalance_Podium = value; }
        private Components.GbxRefTableFile? audioBalance_PodiumFile;
        public Components.GbxRefTableFile? AudioBalance_PodiumFile { get => audioBalance_PodiumFile; set => audioBalance_PodiumFile = value; }
        public CPlugAudioBalance? GetAudioBalance_Podium(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_PodiumFile?.GetNode(ref audioBalance_Podium, settings, exceptions) ?? audioBalance_Podium;

        private CPlugAudioBalance? audioBalance_PlaygroundSoft;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_PlaygroundSoft { get => audioBalance_PlaygroundSoftFile?.GetNode(ref audioBalance_PlaygroundSoft) ?? audioBalance_PlaygroundSoft; set => audioBalance_PlaygroundSoft = value; }
        private Components.GbxRefTableFile? audioBalance_PlaygroundSoftFile;
        public Components.GbxRefTableFile? AudioBalance_PlaygroundSoftFile { get => audioBalance_PlaygroundSoftFile; set => audioBalance_PlaygroundSoftFile = value; }
        public CPlugAudioBalance? GetAudioBalance_PlaygroundSoft(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_PlaygroundSoftFile?.GetNode(ref audioBalance_PlaygroundSoft, settings, exceptions) ?? audioBalance_PlaygroundSoft;

        private CPlugAudioBalance? audioBalance_ReplaySoft;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_ReplaySoft { get => audioBalance_ReplaySoftFile?.GetNode(ref audioBalance_ReplaySoft) ?? audioBalance_ReplaySoft; set => audioBalance_ReplaySoft = value; }
        private Components.GbxRefTableFile? audioBalance_ReplaySoftFile;
        public Components.GbxRefTableFile? AudioBalance_ReplaySoftFile { get => audioBalance_ReplaySoftFile; set => audioBalance_ReplaySoftFile = value; }
        public CPlugAudioBalance? GetAudioBalance_ReplaySoft(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_ReplaySoftFile?.GetNode(ref audioBalance_ReplaySoft, settings, exceptions) ?? audioBalance_ReplaySoft;

        private CPlugAudioBalance? audioBalance_TM_EvtStartLine;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_TM_EvtStartLine { get => audioBalance_TM_EvtStartLineFile?.GetNode(ref audioBalance_TM_EvtStartLine) ?? audioBalance_TM_EvtStartLine; set => audioBalance_TM_EvtStartLine = value; }
        private Components.GbxRefTableFile? audioBalance_TM_EvtStartLineFile;
        public Components.GbxRefTableFile? AudioBalance_TM_EvtStartLineFile { get => audioBalance_TM_EvtStartLineFile; set => audioBalance_TM_EvtStartLineFile = value; }
        public CPlugAudioBalance? GetAudioBalance_TM_EvtStartLine(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_TM_EvtStartLineFile?.GetNode(ref audioBalance_TM_EvtStartLine, settings, exceptions) ?? audioBalance_TM_EvtStartLine;

        private CPlugAudioBalance? audioBalance_TM_EvtCheckpoint;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_TM_EvtCheckpoint { get => audioBalance_TM_EvtCheckpointFile?.GetNode(ref audioBalance_TM_EvtCheckpoint) ?? audioBalance_TM_EvtCheckpoint; set => audioBalance_TM_EvtCheckpoint = value; }
        private Components.GbxRefTableFile? audioBalance_TM_EvtCheckpointFile;
        public Components.GbxRefTableFile? AudioBalance_TM_EvtCheckpointFile { get => audioBalance_TM_EvtCheckpointFile; set => audioBalance_TM_EvtCheckpointFile = value; }
        public CPlugAudioBalance? GetAudioBalance_TM_EvtCheckpoint(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_TM_EvtCheckpointFile?.GetNode(ref audioBalance_TM_EvtCheckpoint, settings, exceptions) ?? audioBalance_TM_EvtCheckpoint;

        private CPlugAudioBalance? audioBalance_TM_EvtRespawn;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_TM_EvtRespawn { get => audioBalance_TM_EvtRespawnFile?.GetNode(ref audioBalance_TM_EvtRespawn) ?? audioBalance_TM_EvtRespawn; set => audioBalance_TM_EvtRespawn = value; }
        private Components.GbxRefTableFile? audioBalance_TM_EvtRespawnFile;
        public Components.GbxRefTableFile? AudioBalance_TM_EvtRespawnFile { get => audioBalance_TM_EvtRespawnFile; set => audioBalance_TM_EvtRespawnFile = value; }
        public CPlugAudioBalance? GetAudioBalance_TM_EvtRespawn(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_TM_EvtRespawnFile?.GetNode(ref audioBalance_TM_EvtRespawn, settings, exceptions) ?? audioBalance_TM_EvtRespawn;

        private CPlugAudioBalance? audioBalance_TM_EvtCrash;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_TM_EvtCrash { get => audioBalance_TM_EvtCrashFile?.GetNode(ref audioBalance_TM_EvtCrash) ?? audioBalance_TM_EvtCrash; set => audioBalance_TM_EvtCrash = value; }
        private Components.GbxRefTableFile? audioBalance_TM_EvtCrashFile;
        public Components.GbxRefTableFile? AudioBalance_TM_EvtCrashFile { get => audioBalance_TM_EvtCrashFile; set => audioBalance_TM_EvtCrashFile = value; }
        public CPlugAudioBalance? GetAudioBalance_TM_EvtCrash(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_TM_EvtCrashFile?.GetNode(ref audioBalance_TM_EvtCrash, settings, exceptions) ?? audioBalance_TM_EvtCrash;

        private CPlugAudioBalance? audioBalance_TM_EvtFlying;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_TM_EvtFlying { get => audioBalance_TM_EvtFlyingFile?.GetNode(ref audioBalance_TM_EvtFlying) ?? audioBalance_TM_EvtFlying; set => audioBalance_TM_EvtFlying = value; }
        private Components.GbxRefTableFile? audioBalance_TM_EvtFlyingFile;
        public Components.GbxRefTableFile? AudioBalance_TM_EvtFlyingFile { get => audioBalance_TM_EvtFlyingFile; set => audioBalance_TM_EvtFlyingFile = value; }
        public CPlugAudioBalance? GetAudioBalance_TM_EvtFlying(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_TM_EvtFlyingFile?.GetNode(ref audioBalance_TM_EvtFlying, settings, exceptions) ?? audioBalance_TM_EvtFlying;

        private CPlugAudioBalance? audioBalance_TM_EvtSwimming;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_TM_EvtSwimming { get => audioBalance_TM_EvtSwimmingFile?.GetNode(ref audioBalance_TM_EvtSwimming) ?? audioBalance_TM_EvtSwimming; set => audioBalance_TM_EvtSwimming = value; }
        private Components.GbxRefTableFile? audioBalance_TM_EvtSwimmingFile;
        public Components.GbxRefTableFile? AudioBalance_TM_EvtSwimmingFile { get => audioBalance_TM_EvtSwimmingFile; set => audioBalance_TM_EvtSwimmingFile = value; }
        public CPlugAudioBalance? GetAudioBalance_TM_EvtSwimming(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_TM_EvtSwimmingFile?.GetNode(ref audioBalance_TM_EvtSwimming, settings, exceptions) ?? audioBalance_TM_EvtSwimming;

        private CPlugAudioBalance? audioBalance_SM_EvtSpawn;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_SM_EvtSpawn { get => audioBalance_SM_EvtSpawnFile?.GetNode(ref audioBalance_SM_EvtSpawn) ?? audioBalance_SM_EvtSpawn; set => audioBalance_SM_EvtSpawn = value; }
        private Components.GbxRefTableFile? audioBalance_SM_EvtSpawnFile;
        public Components.GbxRefTableFile? AudioBalance_SM_EvtSpawnFile { get => audioBalance_SM_EvtSpawnFile; set => audioBalance_SM_EvtSpawnFile = value; }
        public CPlugAudioBalance? GetAudioBalance_SM_EvtSpawn(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_SM_EvtSpawnFile?.GetNode(ref audioBalance_SM_EvtSpawn, settings, exceptions) ?? audioBalance_SM_EvtSpawn;

        private CPlugAudioBalance? audioBalance_Overlay_Underground;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_Overlay_Underground { get => audioBalance_Overlay_UndergroundFile?.GetNode(ref audioBalance_Overlay_Underground) ?? audioBalance_Overlay_Underground; set => audioBalance_Overlay_Underground = value; }
        private Components.GbxRefTableFile? audioBalance_Overlay_UndergroundFile;
        public Components.GbxRefTableFile? AudioBalance_Overlay_UndergroundFile { get => audioBalance_Overlay_UndergroundFile; set => audioBalance_Overlay_UndergroundFile = value; }
        public CPlugAudioBalance? GetAudioBalance_Overlay_Underground(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_Overlay_UndergroundFile?.GetNode(ref audioBalance_Overlay_Underground, settings, exceptions) ?? audioBalance_Overlay_Underground;

        private CPlugAudioBalance? audioBalance_Overlay_Far;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_Overlay_Far { get => audioBalance_Overlay_FarFile?.GetNode(ref audioBalance_Overlay_Far) ?? audioBalance_Overlay_Far; set => audioBalance_Overlay_Far = value; }
        private Components.GbxRefTableFile? audioBalance_Overlay_FarFile;
        public Components.GbxRefTableFile? AudioBalance_Overlay_FarFile { get => audioBalance_Overlay_FarFile; set => audioBalance_Overlay_FarFile = value; }
        public CPlugAudioBalance? GetAudioBalance_Overlay_Far(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_Overlay_FarFile?.GetNode(ref audioBalance_Overlay_Far, settings, exceptions) ?? audioBalance_Overlay_Far;

        private CPlugAudioBalance? audioBalance_SM_EvtUnspawn;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_SM_EvtUnspawn { get => audioBalance_SM_EvtUnspawnFile?.GetNode(ref audioBalance_SM_EvtUnspawn) ?? audioBalance_SM_EvtUnspawn; set => audioBalance_SM_EvtUnspawn = value; }
        private Components.GbxRefTableFile? audioBalance_SM_EvtUnspawnFile;
        public Components.GbxRefTableFile? AudioBalance_SM_EvtUnspawnFile { get => audioBalance_SM_EvtUnspawnFile; set => audioBalance_SM_EvtUnspawnFile = value; }
        public CPlugAudioBalance? GetAudioBalance_SM_EvtUnspawn(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_SM_EvtUnspawnFile?.GetNode(ref audioBalance_SM_EvtUnspawn, settings, exceptions) ?? audioBalance_SM_EvtUnspawn;

        private CPlugAudioBalance? audioBalance_SM_EvtHit;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_SM_EvtHit { get => audioBalance_SM_EvtHitFile?.GetNode(ref audioBalance_SM_EvtHit) ?? audioBalance_SM_EvtHit; set => audioBalance_SM_EvtHit = value; }
        private Components.GbxRefTableFile? audioBalance_SM_EvtHitFile;
        public Components.GbxRefTableFile? AudioBalance_SM_EvtHitFile { get => audioBalance_SM_EvtHitFile; set => audioBalance_SM_EvtHitFile = value; }
        public CPlugAudioBalance? GetAudioBalance_SM_EvtHit(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_SM_EvtHitFile?.GetNode(ref audioBalance_SM_EvtHit, settings, exceptions) ?? audioBalance_SM_EvtHit;

        private CPlugAudioBalance? audioBalance_SM_EvtFire;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_SM_EvtFire { get => audioBalance_SM_EvtFireFile?.GetNode(ref audioBalance_SM_EvtFire) ?? audioBalance_SM_EvtFire; set => audioBalance_SM_EvtFire = value; }
        private Components.GbxRefTableFile? audioBalance_SM_EvtFireFile;
        public Components.GbxRefTableFile? AudioBalance_SM_EvtFireFile { get => audioBalance_SM_EvtFireFile; set => audioBalance_SM_EvtFireFile = value; }
        public CPlugAudioBalance? GetAudioBalance_SM_EvtFire(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_SM_EvtFireFile?.GetNode(ref audioBalance_SM_EvtFire, settings, exceptions) ?? audioBalance_SM_EvtFire;

        private CPlugAudioBalance? audioBalance_SM_EvtHitEliminated;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_SM_EvtHitEliminated { get => audioBalance_SM_EvtHitEliminatedFile?.GetNode(ref audioBalance_SM_EvtHitEliminated) ?? audioBalance_SM_EvtHitEliminated; set => audioBalance_SM_EvtHitEliminated = value; }
        private Components.GbxRefTableFile? audioBalance_SM_EvtHitEliminatedFile;
        public Components.GbxRefTableFile? AudioBalance_SM_EvtHitEliminatedFile { get => audioBalance_SM_EvtHitEliminatedFile; set => audioBalance_SM_EvtHitEliminatedFile = value; }
        public CPlugAudioBalance? GetAudioBalance_SM_EvtHitEliminated(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_SM_EvtHitEliminatedFile?.GetNode(ref audioBalance_SM_EvtHitEliminated, settings, exceptions) ?? audioBalance_SM_EvtHitEliminated;

        private CPlugAudioBalance? audioBalance_SM_EvtBulletTime;
        [AppliedWithChunk<Chunk03039003>]
        public CPlugAudioBalance? AudioBalance_SM_EvtBulletTime { get => audioBalance_SM_EvtBulletTimeFile?.GetNode(ref audioBalance_SM_EvtBulletTime) ?? audioBalance_SM_EvtBulletTime; set => audioBalance_SM_EvtBulletTime = value; }
        private Components.GbxRefTableFile? audioBalance_SM_EvtBulletTimeFile;
        public Components.GbxRefTableFile? AudioBalance_SM_EvtBulletTimeFile { get => audioBalance_SM_EvtBulletTimeFile; set => audioBalance_SM_EvtBulletTimeFile = value; }
        public CPlugAudioBalance? GetAudioBalance_SM_EvtBulletTime(GbxReadSettings settings = default, bool exceptions = false) => audioBalance_SM_EvtBulletTimeFile?.GetNode(ref audioBalance_SM_EvtBulletTime, settings, exceptions) ?? audioBalance_SM_EvtBulletTime;

        private CPlugAudioEnvironment? audioEnvUndergroundOpen;
        [AppliedWithChunk<Chunk03039004>]
        public CPlugAudioEnvironment? AudioEnvUndergroundOpen { get => audioEnvUndergroundOpenFile?.GetNode(ref audioEnvUndergroundOpen) ?? audioEnvUndergroundOpen; set => audioEnvUndergroundOpen = value; }
        private Components.GbxRefTableFile? audioEnvUndergroundOpenFile;
        public Components.GbxRefTableFile? AudioEnvUndergroundOpenFile { get => audioEnvUndergroundOpenFile; set => audioEnvUndergroundOpenFile = value; }
        public CPlugAudioEnvironment? GetAudioEnvUndergroundOpen(GbxReadSettings settings = default, bool exceptions = false) => audioEnvUndergroundOpenFile?.GetNode(ref audioEnvUndergroundOpen, settings, exceptions) ?? audioEnvUndergroundOpen;

        private CPlugAudioEnvironment? audioEnvUndergroundEnclosed;
        [AppliedWithChunk<Chunk03039004>]
        public CPlugAudioEnvironment? AudioEnvUndergroundEnclosed { get => audioEnvUndergroundEnclosedFile?.GetNode(ref audioEnvUndergroundEnclosed) ?? audioEnvUndergroundEnclosed; set => audioEnvUndergroundEnclosed = value; }
        private Components.GbxRefTableFile? audioEnvUndergroundEnclosedFile;
        public Components.GbxRefTableFile? AudioEnvUndergroundEnclosedFile { get => audioEnvUndergroundEnclosedFile; set => audioEnvUndergroundEnclosedFile = value; }
        public CPlugAudioEnvironment? GetAudioEnvUndergroundEnclosed(GbxReadSettings settings = default, bool exceptions = false) => audioEnvUndergroundEnclosedFile?.GetNode(ref audioEnvUndergroundEnclosed, settings, exceptions) ?? audioEnvUndergroundEnclosed;

        private float cameraWooshMinSpeedKmh;
        [AppliedWithChunk<Chunk03039005>]
        public float CameraWooshMinSpeedKmh { get => cameraWooshMinSpeedKmh; set => cameraWooshMinSpeedKmh = value; }

        private float reverbMinBlockDist;
        [AppliedWithChunk<Chunk03039005>]
        public float ReverbMinBlockDist { get => reverbMinBlockDist; set => reverbMinBlockDist = value; }

        private float reverbMaxBlockDist;
        [AppliedWithChunk<Chunk03039005>]
        public float ReverbMaxBlockDist { get => reverbMaxBlockDist; set => reverbMaxBlockDist = value; }

        private float[]? reverbMaterialGains;
        [AppliedWithChunk<Chunk03039005>]
        public float[]? ReverbMaterialGains { get => reverbMaterialGains; set => reverbMaterialGains = value; }

        private CPlugFileText? modifierXmlFile;
        [AppliedWithChunk<Chunk03039006>]
        public CPlugFileText? ModifierXmlFile { get => modifierXmlFileFile?.GetNode(ref modifierXmlFile) ?? modifierXmlFile; set => modifierXmlFile = value; }
        private Components.GbxRefTableFile? modifierXmlFileFile;
        public Components.GbxRefTableFile? ModifierXmlFileFile { get => modifierXmlFileFile; set => modifierXmlFileFile = value; }
        public CPlugFileText? GetModifierXmlFile(GbxReadSettings settings = default, bool exceptions = false) => modifierXmlFileFile?.GetNode(ref modifierXmlFile, settings, exceptions) ?? modifierXmlFile;

        [Chunk(0x03039000)]
        public partial class Chunk03039000 : Chunk<CGameCtnDecorationAudio>
        {
            public override uint Id => 0x03039000;

        }

        [Chunk(0x03039001)]
        public partial class Chunk03039001 : Chunk<CGameCtnDecorationAudio>
        {
            public override uint Id => 0x03039001;


            public override void ReadWrite(CGameCtnDecorationAudio n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugAudioEnvironment>(ref n.audioEnvOutsideOpen, ref n.audioEnvOutsideOpenFile);
                rw.NodeRef<CPlugAudioEnvironment>(ref n.audioEnvOutsideEnclosed, ref n.audioEnvOutsideEnclosedFile);
            }
        }

        [Chunk(0x03039002)]
        public partial class Chunk03039002 : Chunk<CGameCtnDecorationAudio>
        {
            public override uint Id => 0x03039002;


            public override void ReadWrite(CGameCtnDecorationAudio n, GbxReaderWriter rw)
            {
                rw.Single(ref n.soundAttenuationInEditor);
            }
        }

        [Chunk(0x03039003)]
        public partial class Chunk03039003 : Chunk<CGameCtnDecorationAudio>, IVersionable
        {
            public override uint Id => 0x03039003;

            public int Version { get; set; }

            public CPlugAudioBalance? U01;
            public CPlugAudioBalance? U02;
            public CPlugAudioBalance? U03;
            public CPlugAudioBalance? U04;
            public CPlugAudioBalance? U05;
            public CPlugAudioBalance? U06;
            public CPlugAudioBalance? U07;

            public override void ReadWrite(CGameCtnDecorationAudio n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 1)
                {
                    if (Version <= 3)
                    {
                        rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_PlaygroundLoud, ref n.audioBalance_PlaygroundLoudFile);
                        rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_PlaygroundLoud, ref n.audioBalance_PlaygroundLoudFile);
                    }
                }
                rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_PlaygroundLoud, ref n.audioBalance_PlaygroundLoudFile);
                rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_ReplayLoud, ref n.audioBalance_ReplayLoudFile);
                rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_Podium, ref n.audioBalance_PodiumFile);
                if (Version >= 6)
                {
                    rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_PlaygroundSoft, ref n.audioBalance_PlaygroundSoftFile);
                    rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_ReplaySoft, ref n.audioBalance_ReplaySoftFile);
                }
                rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_TM_EvtStartLine, ref n.audioBalance_TM_EvtStartLineFile);
                rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_TM_EvtCheckpoint, ref n.audioBalance_TM_EvtCheckpointFile);
                rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_TM_EvtRespawn, ref n.audioBalance_TM_EvtRespawnFile);
                rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_TM_EvtCrash, ref n.audioBalance_TM_EvtCrashFile);
                rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_TM_EvtFlying, ref n.audioBalance_TM_EvtFlyingFile);
                if (Version >= 7)
                {
                    rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_TM_EvtSwimming, ref n.audioBalance_TM_EvtSwimmingFile);
                }
                rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_SM_EvtSpawn, ref n.audioBalance_SM_EvtSpawnFile);
                if (Version >= 2)
                {
                    rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_Overlay_Underground, ref n.audioBalance_Overlay_UndergroundFile);
                    rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_Overlay_Far, ref n.audioBalance_Overlay_FarFile);
                    rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_SM_EvtUnspawn, ref n.audioBalance_SM_EvtUnspawnFile);
                    rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_SM_EvtHit, ref n.audioBalance_SM_EvtHitFile);
                    if (Version >= 3)
                    {
                        rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_SM_EvtFire, ref n.audioBalance_SM_EvtFireFile);
                        if (Version >= 4)
                        {
                            rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_SM_EvtHitEliminated, ref n.audioBalance_SM_EvtHitEliminatedFile);
                            if (Version >= 5)
                            {
                                if (Version == 5)
                                {
                                    rw.NodeRef<CPlugAudioBalance>(ref U01);
                                    rw.NodeRef<CPlugAudioBalance>(ref U02);
                                    rw.NodeRef<CPlugAudioBalance>(ref U03);
                                    rw.NodeRef<CPlugAudioBalance>(ref U04);
                                    rw.NodeRef<CPlugAudioBalance>(ref U05);
                                    rw.NodeRef<CPlugAudioBalance>(ref U06);
                                }
                                if (Version >= 6)
                                {
                                    rw.NodeRef<CPlugAudioBalance>(ref U07);
                                    if (Version >= 8)
                                    {
                                        rw.NodeRef<CPlugAudioBalance>(ref n.audioBalance_SM_EvtBulletTime, ref n.audioBalance_SM_EvtBulletTimeFile);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x03039004)]
        public partial class Chunk03039004 : Chunk<CGameCtnDecorationAudio>, IVersionable
        {
            public override uint Id => 0x03039004;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnDecorationAudio n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugAudioEnvironment>(ref n.audioEnvOutsideOpen, ref n.audioEnvOutsideOpenFile);
                rw.NodeRef<CPlugAudioEnvironment>(ref n.audioEnvOutsideEnclosed, ref n.audioEnvOutsideEnclosedFile);
                rw.NodeRef<CPlugAudioEnvironment>(ref n.audioEnvUndergroundOpen, ref n.audioEnvUndergroundOpenFile);
                rw.NodeRef<CPlugAudioEnvironment>(ref n.audioEnvUndergroundEnclosed, ref n.audioEnvUndergroundEnclosedFile);
            }
        }

        [Chunk(0x03039005)]
        public partial class Chunk03039005 : Chunk<CGameCtnDecorationAudio>, IVersionable
        {
            public override uint Id => 0x03039005;

            public int Version { get; set; }

            public float U01;

            public override void ReadWrite(CGameCtnDecorationAudio n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Single(ref n.cameraWooshMinSpeedKmh);
                rw.Single(ref n.reverbMinBlockDist);
                rw.Single(ref n.reverbMaxBlockDist);
                rw.Array<float>(ref n.reverbMaterialGains!);
            }
        }

        [Chunk(0x03039006)]
        public partial class Chunk03039006 : Chunk<CGameCtnDecorationAudio>, IVersionable
        {
            public override uint Id => 0x03039006;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnDecorationAudio n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugFileText>(ref n.modifierXmlFile, ref n.modifierXmlFileFile);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03039000 => new Chunk03039000(),
            0x03039001 => new Chunk03039001(),
            0x03039002 => new Chunk03039002(),
            0x03039003 => new Chunk03039003(),
            0x03039004 => new Chunk03039004(),
            0x03039005 => new Chunk03039005(),
            0x03039006 => new Chunk03039006(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03163000)]
    public partial class CGamePlayerProfileChunk_EditorSettings : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03163000;

        private PluginInfo[]? pluginInfos;
        [AppliedWithChunk<Chunk03163000>]
        public PluginInfo[]? PluginInfos { get => pluginInfos; set => pluginInfos = value; }

        private int mapEditorCoppersLimit;
        [AppliedWithChunk<Chunk03163001>]
        public int MapEditorCoppersLimit { get => mapEditorCoppersLimit; set => mapEditorCoppersLimit = value; }

        [Chunk(0x03163000)]
        public partial class Chunk03163000 : SkippableChunk<CGamePlayerProfileChunk_EditorSettings>, IVersionable
        {
            public override uint Id => 0x03163000;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_EditorSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<PluginInfo>(ref n.pluginInfos!);
            }
        }

        [Chunk(0x03163001)]
        public partial class Chunk03163001 : SkippableChunk<CGamePlayerProfileChunk_EditorSettings>, IVersionable
        {
            public override uint Id => 0x03163001;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_EditorSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.mapEditorCoppersLimit);
            }
        }

        [Chunk(0x03163002)]
        public partial class Chunk03163002 : SkippableChunk<CGamePlayerProfileChunk_EditorSettings>
        {
            public override uint Id => 0x03163002;

            public bool U01;

            public override void ReadWrite(CGamePlayerProfileChunk_EditorSettings n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        public sealed partial class PluginInfo : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private bool u05;
            public bool U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                rw.String(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Boolean(ref u05);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03163000 => new Chunk03163000(),
            0x03163001 => new Chunk03163001(),
            0x03163002 => new Chunk03163002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03078000)]
    public partial class CGameCtnMediaTrack : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03078000;

        private string? name;
        [AppliedWithChunk<Chunk03078001>]
        public string? Name { get => name; set => name = value; }

        private bool isKeepPlaying;
        [AppliedWithChunk<Chunk03078002>]
        [AppliedWithChunk<Chunk03078004>]
        [AppliedWithChunk<Chunk03078005>]
        public bool IsKeepPlaying { get => isKeepPlaying; set => isKeepPlaying = value; }

        private bool isReadOnly;
        [AppliedWithChunk<Chunk03078003>]
        [AppliedWithChunk<Chunk03078004>]
        [AppliedWithChunk<Chunk03078005>]
        public bool IsReadOnly { get => isReadOnly; set => isReadOnly = value; }

        private bool isCycling;
        [AppliedWithChunk<Chunk03078005>]
        public bool IsCycling { get => isCycling; set => isCycling = value; }

        private TimeSingle? repeatingSegmentStart;
        [AppliedWithChunk<Chunk03078005>]
        public TimeSingle? RepeatingSegmentStart { get => repeatingSegmentStart; set => repeatingSegmentStart = value; }

        private TimeSingle? repeatingSegmentEnd;
        [AppliedWithChunk<Chunk03078005>]
        public TimeSingle? RepeatingSegmentEnd { get => repeatingSegmentEnd; set => repeatingSegmentEnd = value; }

        [Chunk(0x03078001, "name and blocks")]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03078001 : Chunk<CGameCtnMediaTrack>
        {
            public override uint Id => 0x03078001;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4 | GameVersion.TM2020;

            public int U01 = -1;

            public override void ReadWrite(CGameCtnMediaTrack n, GbxReaderWriter rw)
            {
                rw.String(ref n.name);
                rw.ListNodeRef_deprec<CGameCtnMediaBlock>(ref n.blocks!);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03078002, "TMS/TMU IsKeepPlaying")]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU)]
        public partial class Chunk03078002 : Chunk<CGameCtnMediaTrack>
        {
            public override uint Id => 0x03078002;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU;


            public override void ReadWrite(CGameCtnMediaTrack n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isKeepPlaying);
            }
        }

        [Chunk(0x03078003, "TMS/TMU IsReadOnly")]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU)]
        public partial class Chunk03078003 : Chunk<CGameCtnMediaTrack>
        {
            public override uint Id => 0x03078003;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU;


            public override void ReadWrite(CGameCtnMediaTrack n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isReadOnly);
            }
        }

        [Chunk(0x03078004, "TMF parameters")]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk03078004 : Chunk<CGameCtnMediaTrack>
        {
            public override uint Id => 0x03078004;

            public override GameVersion GameVersion => GameVersion.TMF;


            public override void ReadWrite(CGameCtnMediaTrack n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isKeepPlaying);
                rw.Boolean(ref n.isReadOnly);
            }
        }

        [Chunk(0x03078005, "MP parameters")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4 | GameVersion.TM2020, 1, 1, 1)]
        public partial class Chunk03078005 : Chunk<CGameCtnMediaTrack>, IVersionable
        {
            public override uint Id => 0x03078005;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaTrack n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref n.isKeepPlaying);
                rw.Boolean(ref n.isReadOnly);
                rw.Boolean(ref n.isCycling);
                if (Version >= 1)
                {
                    rw.TimeSingleNullable(ref n.repeatingSegmentStart);
                    rw.TimeSingleNullable(ref n.repeatingSegmentEnd);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03078001 => new Chunk03078001(),
            0x03078002 => new Chunk03078002(),
            0x03078003 => new Chunk03078003(),
            0x03078004 => new Chunk03078004(),
            0x03078005 => new Chunk03078005(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03151000)]
    public partial class CGameCtnZoneFusionInfo : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03151000;

        private string? compatibleZoneId;
        [AppliedWithChunk<Chunk03151000>]
        public string? CompatibleZoneId { get => compatibleZoneId; set => compatibleZoneId = value; }

        private int fusionType;
        [AppliedWithChunk<Chunk03151000>]
        public int FusionType { get => fusionType; set => fusionType = value; }

        private string? mergedZoneId;
        [AppliedWithChunk<Chunk03151001>]
        public string? MergedZoneId { get => mergedZoneId; set => mergedZoneId = value; }

        [Chunk(0x03151000)]
        public partial class Chunk03151000 : Chunk<CGameCtnZoneFusionInfo>
        {
            public override uint Id => 0x03151000;


            public override void ReadWrite(CGameCtnZoneFusionInfo n, GbxReaderWriter rw)
            {
                rw.Id(ref n.compatibleZoneId);
                rw.Int32(ref n.fusionType);
            }
        }

        [Chunk(0x03151001)]
        public partial class Chunk03151001 : Chunk<CGameCtnZoneFusionInfo>, IVersionable
        {
            public override uint Id => 0x03151001;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnZoneFusionInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Id(ref n.mergedZoneId);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03151000 => new Chunk03151000(),
            0x03151001 => new Chunk03151001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x030A6000)]
    public partial class CGameCtnMediaBlockMusicEffect : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x030A6000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk030A6000>]
        [AppliedWithChunk<Chunk030A6001>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x030A6000)]
        public partial class Chunk030A6000 : Chunk<CGameCtnMediaBlockMusicEffect>
        {
            public override uint Id => 0x030A6000;


            public override void ReadWrite(CGameCtnMediaBlockMusicEffect n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        [Chunk(0x030A6001)]
        public partial class Chunk030A6001 : Chunk<CGameCtnMediaBlockMusicEffect>
        {
            public override uint Id => 0x030A6001;


            public override void ReadWrite(CGameCtnMediaBlockMusicEffect n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 1);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float musicVolume;
            public float MusicVolume { get => musicVolume; set => musicVolume = value; }

            private float soundVolume;
            public float SoundVolume { get => soundVolume; set => soundVolume = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref musicVolume);
                if (v >= 1)
                {
                    rw.Single(ref soundVolume);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030A6000 => new Chunk030A6000(),
            0x030A6001 => new Chunk030A6001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x031B7000)]
    public partial class CGameUserFileList : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x031B7000;

        private FileInfo[]? files;
        [AppliedWithChunk<Chunk031B7000>]
        public FileInfo[]? Files { get => files; set => files = value; }

        [Chunk(0x031B7000)]
        public partial class Chunk031B7000 : Chunk<CGameUserFileList>, IVersionable
        {
            public override uint Id => 0x031B7000;

            public int Version { get; set; }


            public override void ReadWrite(CGameUserFileList n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<FileInfo>(ref n.files!, version: Version);
            }
        }

        public sealed partial class FileInfo : IReadableWritable
        {
        }

        public enum FileType
        {
            Map,
            Ghost,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x031B7000 => new Chunk031B7000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03179000)]
    public partial class CGamePlayerProfileChunk_GlobalInterfaceSettings : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03179000;

        private SPluginSettings[]? pluginSettings;
        [AppliedWithChunk<Chunk03179001>]
        public SPluginSettings[]? PluginSettings { get => pluginSettings; set => pluginSettings = value; }

        private bool openWebLinksInSteamOverlay;
        [AppliedWithChunk<Chunk03179004>]
        public bool OpenWebLinksInSteamOverlay { get => openWebLinksInSteamOverlay; set => openWebLinksInSteamOverlay = value; }

        private bool synchonizeSteamWorkshopFiles;
        [AppliedWithChunk<Chunk03179004>]
        public bool SynchonizeSteamWorkshopFiles { get => synchonizeSteamWorkshopFiles; set => synchonizeSteamWorkshopFiles = value; }

        private bool preferSteamScreenshots;
        [AppliedWithChunk<Chunk03179004>]
        public bool PreferSteamScreenshots { get => preferSteamScreenshots; set => preferSteamScreenshots = value; }

        [Chunk(0x03179001)]
        public partial class Chunk03179001 : SkippableChunk<CGamePlayerProfileChunk_GlobalInterfaceSettings>, IVersionable
        {
            public override uint Id => 0x03179001;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_GlobalInterfaceSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<SPluginSettings>(ref n.pluginSettings!);
            }
        }

        [Chunk(0x03179002)]
        public partial class Chunk03179002 : SkippableChunk<CGamePlayerProfileChunk_GlobalInterfaceSettings>, IVersionable
        {
            public override uint Id => 0x03179002;

            public int Version { get; set; }

            public byte U01;

            public override void ReadWrite(CGamePlayerProfileChunk_GlobalInterfaceSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Byte(ref U01);
            }
        }

        [Chunk(0x03179003)]
        public partial class Chunk03179003 : SkippableChunk<CGamePlayerProfileChunk_GlobalInterfaceSettings>, IVersionable
        {
            public override uint Id => 0x03179003;

            public int Version { get; set; }

            public byte U01;

            public override void ReadWrite(CGamePlayerProfileChunk_GlobalInterfaceSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Byte(ref U01);
            }
        }

        [Chunk(0x03179004)]
        public partial class Chunk03179004 : SkippableChunk<CGamePlayerProfileChunk_GlobalInterfaceSettings>, IVersionable
        {
            public override uint Id => 0x03179004;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_GlobalInterfaceSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref n.openWebLinksInSteamOverlay);
                if (Version >= 1)
                {
                    rw.Boolean(ref n.synchonizeSteamWorkshopFiles);
                    if (Version >= 2)
                    {
                        rw.Boolean(ref n.preferSteamScreenshots);
                    }
                }
            }
        }

        [Chunk(0x03179005)]
        public partial class Chunk03179005 : SkippableChunk<CGamePlayerProfileChunk_GlobalInterfaceSettings>, IVersionable
        {
            public override uint Id => 0x03179005;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGamePlayerProfileChunk_GlobalInterfaceSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        public sealed partial class SPluginSettings : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.String(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03179001 => new Chunk03179001(),
            0x03179002 => new Chunk03179002(),
            0x03179003 => new Chunk03179003(),
            0x03179004 => new Chunk03179004(),
            0x03179005 => new Chunk03179005(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03130000)]
    public partial class CGamePlayerProfileChunk_VehiclesSettings : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03130000;

        private VehicleProfile[]? vehicleProfiles;
        [AppliedWithChunk<Chunk03130002>]
        public VehicleProfile[]? VehicleProfiles { get => vehicleProfiles; set => vehicleProfiles = value; }

        [Chunk(0x03130000)]
        public partial class Chunk03130000 : SkippableChunk<CGamePlayerProfileChunk_VehiclesSettings>, IVersionable
        {
            public override uint Id => 0x03130000;

            public int Version { get; set; }

            public string? U01;
            public byte[]? U02;

            public override void ReadWrite(CGamePlayerProfileChunk_VehiclesSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
                rw.Data(ref U02!, 32);
            }
        }

        [Chunk(0x03130001)]
        public partial class Chunk03130001 : SkippableChunk<CGamePlayerProfileChunk_VehiclesSettings>, IVersionable
        {
            public override uint Id => 0x03130001;

            public int Version { get; set; }

            public Vec3 U01;
            public float U02 = 1;

            public override void ReadWrite(CGamePlayerProfileChunk_VehiclesSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Vec3(ref U01);
                if (Version >= 2)
                {
                    rw.Single(ref U02);
                }
            }
        }

        [Chunk(0x03130002, "VehicleProfiles")]
        public partial class Chunk03130002 : SkippableChunk<CGamePlayerProfileChunk_VehiclesSettings>, IVersionable
        {
            public override uint Id => 0x03130002;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_VehiclesSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<VehicleProfile>(ref n.vehicleProfiles!, version: Version);
            }
        }

        [Chunk(0x03130003)]
        public partial class Chunk03130003 : SkippableChunk<CGamePlayerProfileChunk_VehiclesSettings>, IVersionable
        {
            public override uint Id => 0x03130003;

            public int Version { get; set; }

            public TransQuat[]? U01;
            public byte[]? U02;
            public byte[]? U03;
            public TransQuat[]? U04;
            public byte[]? U05;
            public byte[]? U06;
#if NET7_0_OR_GREATER
            public UInt128 U07;
            public UInt128 U08;
#endif
            public ushort[]? U09;
            public ushort[]? U10;
            public TransQuat[]? U11;
            public TransQuat[]? U12;

            public override void ReadWrite(CGamePlayerProfileChunk_VehiclesSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Array<TransQuat>(ref U01!);
                if (Version >= 2)
                {
                    if (Version <= 4)
                    {
                        rw.Data(ref U02!, 32);
                        rw.Data(ref U03!, 32);
                    }
                    if (Version >= 3)
                    {
                        rw.Array<TransQuat>(ref U04!);
                        if (Version == 4)
                        {
                            rw.Data(ref U05!, 32);
                            rw.Data(ref U06!, 32);
                        }
                        if (Version >= 5)
                        {
                            if (Version == 5)
                            {
#if NET7_0_OR_GREATER
                                rw.UInt128(ref U07);
                                rw.UInt128(ref U08);
#endif
                            }
                            if (Version == 6)
                            {
                                rw.Array<ushort>(ref U09!);
                                rw.Array<ushort>(ref U10!);
                                rw.Array<TransQuat>(ref U11!);
                                rw.Array<TransQuat>(ref U12!);
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x03130004)]
        public partial class Chunk03130004 : SkippableChunk<CGamePlayerProfileChunk_VehiclesSettings>, IVersionable
        {
            public override uint Id => 0x03130004;

            public int Version { get; set; }

            public Unknown[]? U01;

            public override void ReadWrite(CGamePlayerProfileChunk_VehiclesSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<Unknown>(ref U01!);
            }
        }

        public sealed partial class VehicleProfile : IReadableWritable
        {

            private Ident? playerModel;
            public Ident? PlayerModel { get => playerModel; set => playerModel = value; }

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private byte[]? u03;
            public byte[]? U03 { get => u03; set => u03 = value; }

            private int gameCamera;
            public int GameCamera { get => gameCamera; set => gameCamera = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            private bool u06;
            public bool U06 { get => u06; set => u06 = value; }

            private bool u07;
            public bool U07 { get => u07; set => u07 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Ident(ref playerModel);
                rw.String(ref u01);
                rw.String(ref u02);
                rw.Data(ref u03!, 32);
                rw.Int32(ref gameCamera);
                rw.Single(ref u04);
                rw.Single(ref u05);
                if (v >= 2)
                {
                    rw.Boolean(ref u06);
                    if (v >= 3)
                    {
                        rw.Boolean(ref u07);
                    }
                }
            }
        }

        public sealed partial class Unknown : IReadableWritable
        {

            private Ident? u01;
            public Ident? U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private string? u03;
            public string? U03 { get => u03; set => u03 = value; }

            private byte[]? u04;
            public byte[]? U04 { get => u04; set => u04 = value; }

            private bool u05;
            public bool U05 { get => u05; set => u05 = value; }

            private int u06;
            public int U06 { get => u06; set => u06 = value; }

            private float u07;
            public float U07 { get => u07; set => u07 = value; }

            private float u08;
            public float U08 { get => u08; set => u08 = value; }

            private bool u09;
            public bool U09 { get => u09; set => u09 = value; }

            private float u10;
            public float U10 { get => u10; set => u10 = value; }

            private float u11;
            public float U11 { get => u11; set => u11 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Ident(ref u01);
                rw.String(ref u02);
                rw.String(ref u03);
                rw.Data(ref u04!, 32);
                rw.Boolean(ref u05);
                rw.Int32(ref u06);
                rw.Single(ref u07);
                rw.Single(ref u08);
                rw.Boolean(ref u09);
                rw.Single(ref u10);
                rw.Single(ref u11);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03130000 => new Chunk03130000(),
            0x03130001 => new Chunk03130001(),
            0x03130002 => new Chunk03130002(),
            0x03130003 => new Chunk03130003(),
            0x03130004 => new Chunk03130004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03170000)]
    public partial class CGamePlayerProfileChunk_ScriptPersistentTraits : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03170000;

        [Chunk(0x03170000)]
        public partial class Chunk03170000 : SkippableChunk<CGamePlayerProfileChunk_ScriptPersistentTraits>
        {
            public override uint Id => 0x03170000;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03170000 => new Chunk03170000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03077000)]
    public abstract partial class CGameCtnMediaBlock : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03077000;
    }

    [Class(0x030AA000)]
    public abstract partial class CGameCtnMediaBlockTransition : CGameCtnMediaBlock, IClass
    {
        [Hexadecimal] public static new uint Id => 0x030AA000;
    }

    [Class(0x0312D000)]
    public partial class CGamePlayerProfileChunk_GameSettings : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0312D000;

        private int opponentsVersionLast;
        [AppliedWithChunk<Chunk0312D000>]
        public int OpponentsVersionLast { get => opponentsVersionLast; set => opponentsVersionLast = value; }

        private SChallengeOpponents[]? challengeOpponents;
        [AppliedWithChunk<Chunk0312D000>]
        public SChallengeOpponents[]? ChallengeOpponents { get => challengeOpponents; set => challengeOpponents = value; }

        private string? serverName;
        [AppliedWithChunk<Chunk0312D002>]
        public string? ServerName { get => serverName; set => serverName = value; }

        private string? serverComment;
        [AppliedWithChunk<Chunk0312D002>]
        public string? ServerComment { get => serverComment; set => serverComment = value; }

        private int networkGameMode;
        [AppliedWithChunk<Chunk0312D002>]
        public int NetworkGameMode { get => networkGameMode; set => networkGameMode = value; }

        private byte maxSpectatorCount;
        [AppliedWithChunk<Chunk0312D002>]
        public byte MaxSpectatorCount { get => maxSpectatorCount; set => maxSpectatorCount = value; }

        private byte opponentVisibility;
        [AppliedWithChunk<Chunk0312D002>]
        public byte OpponentVisibility { get => opponentVisibility; set => opponentVisibility = value; }

        private bool editorHelp;
        [AppliedWithChunk<Chunk0312D003>]
        public bool EditorHelp { get => editorHelp; set => editorHelp = value; }

        private float mouseSensitivity_Default;
        [AppliedWithChunk<Chunk0312D004>]
        [AppliedWithChunk<Chunk0312D004>]
        public float MouseSensitivity_Default { get => mouseSensitivity_Default; set => mouseSensitivity_Default = value; }

        private float mouseAccelQuantity;
        [AppliedWithChunk<Chunk0312D004>]
        public float MouseAccelQuantity { get => mouseAccelQuantity; set => mouseAccelQuantity = value; }

        private float stereoscopyStrength01;
        [AppliedWithChunk<Chunk0312D005>]
        public float StereoscopyStrength01 { get => stereoscopyStrength01; set => stereoscopyStrength01 = value; }

        private float stereoscopyAdvancedScreenDist;
        [AppliedWithChunk<Chunk0312D005>]
        public float StereoscopyAdvancedScreenDist { get => stereoscopyAdvancedScreenDist; set => stereoscopyAdvancedScreenDist = value; }

        private CGameCtnMediaShootParams? shootParamsVideo;
        [AppliedWithChunk<Chunk0312D005>]
        public CGameCtnMediaShootParams? ShootParamsVideo { get => shootParamsVideo; set => shootParamsVideo = value; }

        [Chunk(0x0312D000)]
        public partial class Chunk0312D000 : SkippableChunk<CGamePlayerProfileChunk_GameSettings>, IVersionable
        {
            public override uint Id => 0x0312D000;

            public int Version { get; set; }

            public bool U01;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.opponentsVersionLast);
                rw.ArrayReadableWritable<SChallengeOpponents>(ref n.challengeOpponents!, version: n.OpponentsVersionLast);
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0312D001)]
        public partial class Chunk0312D001 : SkippableChunk<CGamePlayerProfileChunk_GameSettings>, IVersionable
        {
            public override uint Id => 0x0312D001;

            public int Version { get; set; }

            public string? U01;
            public string? U02;
            public string? U03;
            public string? U04;
            public string? U05;
            public string? U06;
            public string? U07;
            public string? U08;
            public string? U09;
            public string? U10;
            public string? U11;
            public string? U12;
            public string? U13;
            public string? U14;
            public string? U15;
            public string? U16;
            public byte U17;
            public byte U18;
            public byte U19;
            public byte U20;
            public byte U21;
            public int U22;
            public int U23;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
                rw.String(ref U02);
                rw.String(ref U03);
                rw.String(ref U04);
                rw.String(ref U05);
                rw.String(ref U06);
                rw.String(ref U07);
                rw.String(ref U08);
                rw.String(ref U09);
                rw.String(ref U10);
                rw.String(ref U11);
                rw.String(ref U12);
                rw.String(ref U13);
                rw.String(ref U14);
                rw.String(ref U15);
                rw.String(ref U16);
                rw.Byte(ref U17);
                rw.Byte(ref U18);
                rw.Byte(ref U19);
                rw.Byte(ref U20);
                rw.Byte(ref U21);
                rw.Int32(ref U22);
                rw.Int32(ref U23);
            }
        }

        [Chunk(0x0312D002)]
        public partial class Chunk0312D002 : SkippableChunk<CGamePlayerProfileChunk_GameSettings>, IVersionable
        {
            public override uint Id => 0x0312D002;

            public int Version { get; set; }

            public byte U01;
            public byte U02;
            public byte U03;
            public byte U04;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref n.serverName);
                rw.String(ref n.serverComment);
                rw.Int32(ref n.networkGameMode);
                rw.Byte(ref n.maxSpectatorCount);
                rw.Byte(ref U01);
                rw.Byte(ref U02);
                rw.Byte(ref U03);
                rw.Byte(ref U04);
                if (Version >= 3)
                {
                    rw.Byte(ref n.opponentVisibility);
                }
            }
        }

        [Chunk(0x0312D003)]
        public partial class Chunk0312D003 : SkippableChunk<CGamePlayerProfileChunk_GameSettings>, IVersionable
        {
            public override uint Id => 0x0312D003;

            public int Version { get; set; }

            public byte U01;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Byte(ref U01);
                if (Version >= 2)
                {
                    rw.Boolean(ref n.editorHelp);
                }
            }
        }

        [Chunk(0x0312D004)]
        public partial class Chunk0312D004 : SkippableChunk<CGamePlayerProfileChunk_GameSettings>, IVersionable
        {
            public override uint Id => 0x0312D004;

            public int Version { get; set; }

            public float U01;
            public bool U02;
            public bool U03;
            public float U04;
            public bool U05;
            public float U06;
            public float U07;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
                rw.Boolean(ref U02);
                if (Version <= 2)
                {
                    rw.Single(ref n.mouseSensitivity_Default);
                }
                rw.Boolean(ref U03);
                rw.Single(ref n.mouseAccelQuantity);
                if (Version >= 2)
                {
                    rw.Single(ref U04);
                    if (Version >= 3)
                    {
                        rw.Boolean(ref U05);
                        rw.Single(ref n.mouseSensitivity_Default);
                        rw.Single(ref U06);
                        if (Version >= 4)
                        {
                            rw.Single(ref U07);
                        }
                    }
                }
            }
        }

        [Chunk(0x0312D005)]
        public partial class Chunk0312D005 : SkippableChunk<CGamePlayerProfileChunk_GameSettings>, IVersionable
        {
            public override uint Id => 0x0312D005;

            public int Version { get; set; }

            public float U01;
            public CGameCtnMediaShootParams? U02;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref n.stereoscopyStrength01);
                rw.Single(ref U01);
                rw.Single(ref n.stereoscopyAdvancedScreenDist);
                rw.Node<CGameCtnMediaShootParams>(ref n.shootParamsVideo);
                rw.Node<CGameCtnMediaShootParams>(ref U02);
            }
        }

        [Chunk(0x0312D006)]
        public partial class Chunk0312D006 : SkippableChunk<CGamePlayerProfileChunk_GameSettings>, IVersionable
        {
            public override uint Id => 0x0312D006;

            public int Version { get; set; }

            public byte U01;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Byte(ref U01);
            }
        }

        [Chunk(0x0312D007)]
        public partial class Chunk0312D007 : SkippableChunk<CGamePlayerProfileChunk_GameSettings>, IVersionable
        {
            public override uint Id => 0x0312D007;

            public int Version { get; set; }

            public bool U01;
            public float U02;
            public float U03;
            public float U04;
            public string? U05;
            public bool U06;
            public float U07;
            public bool U08;
            public float U09;
            public float U10;
            public float U11;
            public float U12;
            public float U13;
            public float U14;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                if (Version >= 1)
                {
                    rw.String(ref U05);
                    if (Version >= 2)
                    {
                        rw.Boolean(ref U06);
                        rw.Single(ref U07);
                        rw.Boolean(ref U08);
                        rw.Single(ref U09);
                        if (Version >= 3)
                        {
                            rw.Single(ref U10);
                            if (Version >= 4)
                            {
                                rw.Single(ref U11);
                                rw.Single(ref U12);
                                if (Version >= 5)
                                {
                                    rw.Single(ref U13);
                                    if (Version >= 6)
                                    {
                                        rw.Single(ref U14);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x0312D008)]
        public partial class Chunk0312D008 : SkippableChunk<CGamePlayerProfileChunk_GameSettings>, IVersionable
        {
            public override uint Id => 0x0312D008;

            public int Version { get; set; }

            public int U01;
            public float U02;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                if (Version >= 1)
                {
                    rw.Single(ref U02);
                }
            }
        }

        [Chunk(0x0312D009)]
        public partial class Chunk0312D009 : SkippableChunk<CGamePlayerProfileChunk_GameSettings>, IVersionable
        {
            public override uint Id => 0x0312D009;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0312D00A)]
        public partial class Chunk0312D00A : SkippableChunk<CGamePlayerProfileChunk_GameSettings>, IVersionable
        {
            public override uint Id => 0x0312D00A;

            public int Version { get; set; }

            public float U01;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Single(ref U01);
            }
        }

        [Chunk(0x0312D00B)]
        public partial class Chunk0312D00B : SkippableChunk<CGamePlayerProfileChunk_GameSettings>, IVersionable
        {
            public override uint Id => 0x0312D00B;

            public int Version { get; set; }

            public int U01;
            public Unknown[]? U02;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.ArrayReadableWritable<Unknown>(ref U02!);
            }
        }

        [Chunk(0x0312D00C)]
        public partial class Chunk0312D00C : SkippableChunk<CGamePlayerProfileChunk_GameSettings>, IVersionable
        {
            public override uint Id => 0x0312D00C;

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
            public float U15;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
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
                rw.Single(ref U11);
                rw.Single(ref U12);
                rw.Single(ref U13);
                rw.Single(ref U14);
                rw.Single(ref U15);
            }
        }

        [Chunk(0x0312D00D)]
        public partial class Chunk0312D00D : SkippableChunk<CGamePlayerProfileChunk_GameSettings>
        {
            public override uint Id => 0x0312D00D;

            public uint U01;
            public int U02;
            public string? U03;

            public override void ReadWrite(CGamePlayerProfileChunk_GameSettings n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
                rw.Int32(ref U02);
                rw.String(ref U03);
            }
        }

        public sealed partial class Unknown : IReadableWritable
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

        public sealed partial class SChallengeOpponents : IReadableWritable
        {

            private Ident? u01;
            public Ident? U01 { get => u01; set => u01 = value; }

            private string[]? u02;
            public string[]? U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private string? u04;
            public string? U04 { get => u04; set => u04 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Ident(ref u01);
                if (v == 0)
                {
                    rw.ArrayId(ref u02!);
                }
                rw.Int32(ref u03);
                rw.String(ref u04);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0312D000 => new Chunk0312D000(),
            0x0312D001 => new Chunk0312D001(),
            0x0312D002 => new Chunk0312D002(),
            0x0312D003 => new Chunk0312D003(),
            0x0312D004 => new Chunk0312D004(),
            0x0312D005 => new Chunk0312D005(),
            0x0312D006 => new Chunk0312D006(),
            0x0312D007 => new Chunk0312D007(),
            0x0312D008 => new Chunk0312D008(),
            0x0312D009 => new Chunk0312D009(),
            0x0312D00A => new Chunk0312D00A(),
            0x0312D00B => new Chunk0312D00B(),
            0x0312D00C => new Chunk0312D00C(),
            0x0312D00D => new Chunk0312D00D(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03165000)]
    public partial class CGameCtnMediaBlockDirtyLens : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03165000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03165000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x03165000)]
        public partial class Chunk03165000 : Chunk<CGameCtnMediaBlockDirtyLens>, IVersionable
        {
            public override uint Id => 0x03165000;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockDirtyLens n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float intensity;
            public float Intensity { get => intensity; set => intensity = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref intensity);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03165000 => new Chunk03165000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x031A8000)]
    public partial class CGameReplayObjectVisData : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x031A8000;

        private List<ObjectVisKey>? keys;
        [AppliedWithChunk<Chunk031A8000>]
        public List<ObjectVisKey>? Keys { get => keys; set => keys = value; }

        private List<ObjectVis>? visList;
        [AppliedWithChunk<Chunk031A8000>]
        public List<ObjectVis>? VisList { get => visList; set => visList = value; }

        [Chunk(0x031A8000)]
        public partial class Chunk031A8000 : Chunk<CGameReplayObjectVisData>, IVersionable
        {
            public override uint Id => 0x031A8000;

            public int Version { get; set; }


            public override void ReadWrite(CGameReplayObjectVisData n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<ObjectVisKey>(ref n.keys!);
                rw.ListReadableWritable<ObjectVis>(ref n.visList!);
            }
        }

        public sealed partial class ObjectVisKey : IReadableWritable
        {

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

            private int u09;
            public int U09 { get => u09; set => u09 = value; }

            private int u10;
            public int U10 { get => u10; set => u10 = value; }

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
                rw.Int32(ref u09);
                rw.Int32(ref u10);
            }
        }

        public sealed partial class ObjectVis : IReadableWritable
        {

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

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
                rw.Int32(ref u04);
                rw.Int32(ref u05);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x031A8000 => new Chunk031A8000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03153000)]
    public partial class CGameBuddy : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x03153000;

        private int version;
        public int Version { get => version; set => version = value; }

        private string? login;
        public string? Login { get => login; set => login = value; }

        private int u03;
        public int U03 { get => u03; set => u03 = value; }

        private DateTime? u04;
        public DateTime? U04 { get => u04; set => u04 = value; }

        private int u07;
        public int U07 { get => u07; set => u07 = value; }

        private int u08;
        public int U08 { get => u08; set => u08 = value; }

        private int skillsRank;
        public int SkillsRank { get => skillsRank; set => skillsRank = value; }

        private int skillsPoints;
        public int SkillsPoints { get => skillsPoints; set => skillsPoints = value; }

        private int ladderRank;
        public int LadderRank { get => ladderRank; set => ladderRank = value; }

        private int ladderPoints;
        public int LadderPoints { get => ladderPoints; set => ladderPoints = value; }

        private PackDesc? u13;
        public PackDesc? U13 { get => u13; set => u13 = value; }

        private bool invited;
        public bool Invited { get => invited; set => invited = value; }

        private bool waitingConfimation;
        public bool WaitingConfimation { get => waitingConfimation; set => waitingConfimation = value; }

        private CampaignMedal[]? campaignMedals;
        public CampaignMedal[]? CampaignMedals { get => campaignMedals; set => campaignMedals = value; }

        private string? path;
        public string? Path { get => path; set => path = value; }

        private bool canReceiveMessages;
        public bool CanReceiveMessages { get => canReceiveMessages; set => canReceiveMessages = value; }

        public void ReadWrite(GbxReaderWriter rw, int v = 0)
        {
            rw.Int32(ref this.version);
            if (Version==0)
            {
                rw.String(ref login);
                rw.Int32(ref u03);
                rw.FileTime(ref u04);
            }
            if (Version>=1)
            {
                rw.String(ref login);
                rw.String(ref nickName);
                rw.Int32(ref u07);
                rw.Int32(ref u08);
                rw.Int32(ref skillsRank);
                rw.Int32(ref skillsPoints);
                rw.Int32(ref ladderRank);
                rw.Int32(ref ladderPoints);
                rw.PackDesc(ref u13);
                if (Version>=2)
                {
                    rw.Boolean(ref invited);
                    rw.Boolean(ref waitingConfimation);
                    if (Version>=3)
                    {
                        rw.ArrayReadableWritable<CampaignMedal>(ref campaignMedals!);
                        if (Version>=4)
                        {
                            rw.String(ref path);
                            if (Version>=5)
                            {
                                rw.Boolean(ref canReceiveMessages);
                            }
                        }
                    }
                }
            }
        }

        public sealed partial class CampaignMedal : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
            }
        }
    }

    [Class(0x03080000)]
    public partial class CGameCtnMediaBlockFxColors : CGameCtnMediaBlockFx, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03080000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03080000>]
        [AppliedWithChunk<Chunk03080001>]
        [AppliedWithChunk<Chunk03080002>]
        [AppliedWithChunk<Chunk03080003>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x03080000)]
        public partial class Chunk03080000 : Chunk<CGameCtnMediaBlockFxColors>
        {
            public override uint Id => 0x03080000;


            public override void ReadWrite(CGameCtnMediaBlockFxColors n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        [Chunk(0x03080001)]
        public partial class Chunk03080001 : Chunk03080000
        {
            public override uint Id => 0x03080001;

        }

        [Chunk(0x03080002)]
        public partial class Chunk03080002 : Chunk03080000
        {
            public override uint Id => 0x03080002;

        }

        [Chunk(0x03080003)]
        public partial class Chunk03080003 : Chunk03080000
        {
            public override uint Id => 0x03080003;

        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float intensity;
            public float Intensity { get => intensity; set => intensity = value; }

            private float blendZ;
            public float BlendZ { get => blendZ; set => blendZ = value; }

            private float distance;
            public float Distance { get => distance; set => distance = value; }

            private float farDistance;
            public float FarDistance { get => farDistance; set => farDistance = value; }

            private float inverse;
            public float Inverse { get => inverse; set => inverse = value; }

            private float hue;
            public float Hue { get => hue; set => hue = value; }

            private float saturation;
            public float Saturation { get => saturation; set => saturation = value; }

            private float brightness;
            public float Brightness { get => brightness; set => brightness = value; }

            private float contrast;
            public float Contrast { get => contrast; set => contrast = value; }

            private Vec3 rgb;
            public Vec3 Rgb { get => rgb; set => rgb = value; }

            private float u01;
            public float U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private float farInverse;
            public float FarInverse { get => farInverse; set => farInverse = value; }

            private float farHue;
            public float FarHue { get => farHue; set => farHue = value; }

            private float farSaturation;
            public float FarSaturation { get => farSaturation; set => farSaturation = value; }

            private float farBrightness;
            public float FarBrightness { get => farBrightness; set => farBrightness = value; }

            private float farContrast;
            public float FarContrast { get => farContrast; set => farContrast = value; }

            private Vec3 farRgb;
            public Vec3 FarRgb { get => farRgb; set => farRgb = value; }

            private float farU01;
            public float FarU01 { get => farU01; set => farU01 = value; }

            private float farU02;
            public float FarU02 { get => farU02; set => farU02 = value; }

            private float farU03;
            public float FarU03 { get => farU03; set => farU03 = value; }

            private float farU04;
            public float FarU04 { get => farU04; set => farU04 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref intensity);
                rw.Single(ref blendZ);
                rw.Single(ref distance);
                rw.Single(ref farDistance);
                rw.Single(ref inverse);
                rw.Single(ref hue);
                rw.Single(ref saturation); // from center
                rw.Single(ref brightness); // from center
                rw.Single(ref contrast); // from center
                rw.Vec3(ref rgb);
                rw.Single(ref u01);
                rw.Single(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Single(ref farInverse);
                rw.Single(ref farHue);
                rw.Single(ref farSaturation); // from center
                rw.Single(ref farBrightness); // from center
                rw.Single(ref farContrast); // from center
                rw.Vec3(ref farRgb);
                rw.Single(ref farU01);
                rw.Single(ref farU02);
                rw.Single(ref farU03);
                rw.Single(ref farU04);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03080000 => new Chunk03080000(),
            0x03080001 => new Chunk03080001(),
            0x03080002 => new Chunk03080002(),
            0x03080003 => new Chunk03080003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x030A8000)]
    public partial class CGameCtnMediaBlockText : CGameCtnMediaBlock, IClass
    {
        [Hexadecimal] public static new uint Id => 0x030A8000;

        private string? text;
        [AppliedWithChunk<Chunk030A8001>]
        public string? Text { get => text; set => text = value; }

        private CControlEffectSimi? effect;
        [AppliedWithChunk<Chunk030A8001>]
        public CControlEffectSimi? Effect { get => effect; set => effect = value; }

        private Vec3 color;
        [AppliedWithChunk<Chunk030A8002>]
        public Vec3 Color { get => color; set => color = value; }

        [Chunk(0x030A8001, "text")]
        public partial class Chunk030A8001 : Chunk<CGameCtnMediaBlockText>
        {
            public override uint Id => 0x030A8001;


            public override void ReadWrite(CGameCtnMediaBlockText n, GbxReaderWriter rw)
            {
                rw.String(ref n.text);
                rw.NodeRef<CControlEffectSimi>(ref n.effect);
            }
        }

        [Chunk(0x030A8002, "color")]
        public partial class Chunk030A8002 : Chunk<CGameCtnMediaBlockText>
        {
            public override uint Id => 0x030A8002;


            public override void ReadWrite(CGameCtnMediaBlockText n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.color);
            }
        }

        [Chunk(0x030A8003)]
        public partial class Chunk030A8003 : Chunk<CGameCtnMediaBlockText>
        {
            public override uint Id => 0x030A8003;

            public float U01 = 0.2f;

            public override void ReadWrite(CGameCtnMediaBlockText n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030A8001 => new Chunk030A8001(),
            0x030A8002 => new Chunk030A8002(),
            0x030A8003 => new Chunk030A8003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0338B000)]
    public partial class CGameCtnMediaBlockOpponentVisibility : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x0338B000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk0338B000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk0338B000>]
        public TimeSingle End { get => end; set => end = value; }

        private EVisibility visibility;
        [AppliedWithChunk<Chunk0338B001>]
        public EVisibility Visibility { get => visibility; set => visibility = value; }

        [Chunk(0x0338B000)]
        public partial class Chunk0338B000 : Chunk<CGameCtnMediaBlockOpponentVisibility>
        {
            public override uint Id => 0x0338B000;


            public override void ReadWrite(CGameCtnMediaBlockOpponentVisibility n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
            }
        }

        [Chunk(0x0338B001)]
        public partial class Chunk0338B001 : Chunk<CGameCtnMediaBlockOpponentVisibility>
        {
            public override uint Id => 0x0338B001;


            public override void ReadWrite(CGameCtnMediaBlockOpponentVisibility n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EVisibility>(ref n.visibility);
            }
        }

        public enum EVisibility
        {
            Hidden,
            Ghost,
            Opaque,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0338B000 => new Chunk0338B000(),
            0x0338B001 => new Chunk0338B001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03127000)]
    public partial class CGameCtnMediaBlockToneMapping : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03127000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03127000>]
        [AppliedWithChunk<Chunk03127001>]
        [AppliedWithChunk<Chunk03127002>]
        [AppliedWithChunk<Chunk03127003>]
        [AppliedWithChunk<Chunk03127004>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x03127000)]
        public partial class Chunk03127000 : Chunk<CGameCtnMediaBlockToneMapping>
        {
            public override uint Id => 0x03127000;


            public override void ReadWrite(CGameCtnMediaBlockToneMapping n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        [Chunk(0x03127001)]
        public partial class Chunk03127001 : Chunk03127000
        {
            public override uint Id => 0x03127001;

        }

        [Chunk(0x03127002)]
        public partial class Chunk03127002 : Chunk03127000
        {
            public override uint Id => 0x03127002;

        }

        [Chunk(0x03127003)]
        public partial class Chunk03127003 : Chunk03127000
        {
            public override uint Id => 0x03127003;

        }

        [Chunk(0x03127004)]
        public partial class Chunk03127004 : Chunk03127000
        {
            public override uint Id => 0x03127004;

        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float exposure;
            public float Exposure { get => exposure; set => exposure = value; }

            private float maxHDR;
            public float MaxHDR { get => maxHDR; set => maxHDR = value; }

            private float lightTrailScale;
            public float LightTrailScale { get => lightTrailScale; set => lightTrailScale = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref exposure);
                rw.Single(ref maxHDR);
                rw.Single(ref lightTrailScale);
                rw.Int32(ref u01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03127000 => new Chunk03127000(),
            0x03127001 => new Chunk03127001(),
            0x03127002 => new Chunk03127002(),
            0x03127003 => new Chunk03127003(),
            0x03127004 => new Chunk03127004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03195000)]
    public partial class CGameCtnMediaBlockInterface : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x03195000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk03195000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk03195000>]
        public TimeSingle End { get => end; set => end = value; }

        private bool showInterface;
        [AppliedWithChunk<Chunk03195000>]
        public bool ShowInterface { get => showInterface; set => showInterface = value; }

        private string? manialink;
        [AppliedWithChunk<Chunk03195000>]
        public string? Manialink { get => manialink; set => manialink = value; }

        [Chunk(0x03195000)]
        public partial class Chunk03195000 : Chunk<CGameCtnMediaBlockInterface>, IVersionable
        {
            public override uint Id => 0x03195000;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockInterface n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                rw.Boolean(ref n.showInterface);
                rw.String(ref n.manialink);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03195000 => new Chunk03195000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03146000)]
    public partial class CGamePlayerProfileChunk_GameScores : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03146000;

        private STrainingMedalsScores[]? trainingMedalsScores;
        [AppliedWithChunk<Chunk03146000>]
        public STrainingMedalsScores[]? TrainingMedalsScores { get => trainingMedalsScores; set => trainingMedalsScores = value; }

        private LadderMatchResult[]? ladderMatchResults;
        [AppliedWithChunk<Chunk03146005>]
        public LadderMatchResult[]? LadderMatchResults { get => ladderMatchResults; set => ladderMatchResults = value; }

        [Chunk(0x03146000)]
        public partial class Chunk03146000 : SkippableChunk<CGamePlayerProfileChunk_GameScores>, IVersionable
        {
            public override uint Id => 0x03146000;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_GameScores n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<STrainingMedalsScores>(ref n.trainingMedalsScores!);
            }
        }

        [Chunk(0x03146001)]
        public partial class Chunk03146001 : SkippableChunk<CGamePlayerProfileChunk_GameScores>
        {
            public override uint Id => 0x03146001;

        }

        [Chunk(0x03146004)]
        public partial class Chunk03146004 : SkippableChunk<CGamePlayerProfileChunk_GameScores>
        {
            public override uint Id => 0x03146004;

        }

        [Chunk(0x03146005)]
        public partial class Chunk03146005 : SkippableChunk<CGamePlayerProfileChunk_GameScores>, IVersionable
        {
            public override uint Id => 0x03146005;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_GameScores n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<LadderMatchResult>(ref n.ladderMatchResults!);
            }
        }

        public sealed partial class STrainingMedalsScores : IReadableWritable
        {
        }

        public sealed partial class LadderMatchResult : IReadableWritable
        {

            private DateTime? u01;
            public DateTime? U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.SystemTime(ref u01);
                rw.Single(ref u02);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03146000 => new Chunk03146000(),
            0x03146001 => new Chunk03146001(),
            0x03146004 => new Chunk03146004(),
            0x03146005 => new Chunk03146005(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0303B000)]
    public partial class CGameCtnDecorationSize : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0303B000;

        private Vec2 editionZoneMin;
        [AppliedWithChunk<Chunk0303B000>]
        public Vec2 EditionZoneMin { get => editionZoneMin; set => editionZoneMin = value; }

        private Vec2 editionZoneMax;
        [AppliedWithChunk<Chunk0303B000>]
        public Vec2 EditionZoneMax { get => editionZoneMax; set => editionZoneMax = value; }

        private int baseHeightBase;
        [AppliedWithChunk<Chunk0303B001>]
        [AppliedWithChunk<Chunk0303B002>]
        public int BaseHeightBase { get => baseHeightBase; set => baseHeightBase = value; }

        private Int3 size;
        [AppliedWithChunk<Chunk0303B001>]
        [AppliedWithChunk<Chunk0303B002>]
        public Int3 Size { get => size; set => size = value; }

        private CSceneLayout? scene;
        [AppliedWithChunk<Chunk0303B001>]
        [AppliedWithChunk<Chunk0303B002>]
        public CSceneLayout? Scene { get => sceneFile?.GetNode(ref scene) ?? scene; set => scene = value; }
        private Components.GbxRefTableFile? sceneFile;
        public Components.GbxRefTableFile? SceneFile { get => sceneFile; set => sceneFile = value; }
        public CSceneLayout? GetScene(GbxReadSettings settings = default, bool exceptions = false) => sceneFile?.GetNode(ref scene, settings, exceptions) ?? scene;

        private bool offsetBlockY;
        [AppliedWithChunk<Chunk0303B002>]
        public bool OffsetBlockY { get => offsetBlockY; set => offsetBlockY = value; }

        private int baseHeightOffset;
        [AppliedWithChunk<Chunk0303B003>]
        public int BaseHeightOffset { get => baseHeightOffset; set => baseHeightOffset = value; }

        [Chunk(0x0303B000)]
        public partial class Chunk0303B000 : Chunk<CGameCtnDecorationSize>
        {
            public override uint Id => 0x0303B000;

            public float U01;

            public override void ReadWrite(CGameCtnDecorationSize n, GbxReaderWriter rw)
            {
                rw.Vec2(ref n.editionZoneMin);
                rw.Vec2(ref n.editionZoneMax);
                rw.Single(ref U01);
            }
        }

        [Chunk(0x0303B001)]
        public partial class Chunk0303B001 : Chunk<CGameCtnDecorationSize>
        {
            public override uint Id => 0x0303B001;


            public override void ReadWrite(CGameCtnDecorationSize n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.baseHeightBase);
                rw.Int3(ref n.size);
                rw.NodeRef<CSceneLayout>(ref n.scene, ref n.sceneFile);
            }
        }

        [Chunk(0x0303B002)]
        public partial class Chunk0303B002 : Chunk<CGameCtnDecorationSize>
        {
            public override uint Id => 0x0303B002;


            public override void ReadWrite(CGameCtnDecorationSize n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.baseHeightBase);
                rw.Int3(ref n.size);
                rw.Boolean(ref n.offsetBlockY);
                rw.NodeRef<CSceneLayout>(ref n.scene, ref n.sceneFile);
            }
        }

        [Chunk(0x0303B003)]
        public partial class Chunk0303B003 : SkippableChunk<CGameCtnDecorationSize>, IVersionable
        {
            public override uint Id => 0x0303B003;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnDecorationSize n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.baseHeightOffset);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0303B000 => new Chunk0303B000(),
            0x0303B001 => new Chunk0303B001(),
            0x0303B002 => new Chunk0303B002(),
            0x0303B003 => new Chunk0303B003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03053000)]
    public partial class CGameCtnBlockInfoClip : CGameCtnBlockInfo, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03053000;

        private string? aSymmetricalClipId;
        [AppliedWithChunk<Chunk03053002>]
        public string? ASymmetricalClipId { get => aSymmetricalClipId; set => aSymmetricalClipId = value; }

        private bool isFullFreeClip;
        [AppliedWithChunk<Chunk03053004>]
        public bool IsFullFreeClip { get => isFullFreeClip; set => isFullFreeClip = value; }

        private bool isExclusiveFreeClip;
        [AppliedWithChunk<Chunk03053004>]
        public bool IsExclusiveFreeClip { get => isExclusiveFreeClip; set => isExclusiveFreeClip = value; }

        private EClipType clipType;
        [AppliedWithChunk<Chunk03053005>]
        public EClipType ClipType { get => clipType; set => clipType = value; }

        private bool canBeDeletedByFullFreeClip;
        [AppliedWithChunk<Chunk03053006>]
        public bool CanBeDeletedByFullFreeClip { get => canBeDeletedByFullFreeClip; set => canBeDeletedByFullFreeClip = value; }

        private EMultiDir topBottomMultiDir;
        [AppliedWithChunk<Chunk03053006>]
        public EMultiDir TopBottomMultiDir { get => topBottomMultiDir; set => topBottomMultiDir = value; }

        private bool hasPassingPoint;
        [AppliedWithChunk<Chunk03053007>]
        public bool HasPassingPoint { get => hasPassingPoint; set => hasPassingPoint = value; }

        private Vec2 passingPointPos;
        [AppliedWithChunk<Chunk03053007>]
        public Vec2 PassingPointPos { get => passingPointPos; set => passingPointPos = value; }

        private float passingPointRoll;
        [AppliedWithChunk<Chunk03053007>]
        public float PassingPointRoll { get => passingPointRoll; set => passingPointRoll = value; }

        private float passingPointPitch;
        [AppliedWithChunk<Chunk03053007>]
        public float PassingPointPitch { get => passingPointPitch; set => passingPointPitch = value; }

        private string? clipGroupId;
        [AppliedWithChunk<Chunk03053008>]
        public string? ClipGroupId { get => clipGroupId; set => clipGroupId = value; }

        private string? symmetricalClipGroupId;
        [AppliedWithChunk<Chunk03053008>]
        public string? SymmetricalClipGroupId { get => symmetricalClipGroupId; set => symmetricalClipGroupId = value; }

        [Chunk(0x03053002)]
        public partial class Chunk03053002 : Chunk<CGameCtnBlockInfoClip>
        {
            public override uint Id => 0x03053002;


            public override void ReadWrite(CGameCtnBlockInfoClip n, GbxReaderWriter rw)
            {
                rw.Id(ref n.aSymmetricalClipId);
            }
        }

        [Chunk(0x03053004)]
        public partial class Chunk03053004 : Chunk<CGameCtnBlockInfoClip>
        {
            public override uint Id => 0x03053004;


            public override void ReadWrite(CGameCtnBlockInfoClip n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isFullFreeClip);
                rw.Boolean(ref n.isExclusiveFreeClip);
            }
        }

        [Chunk(0x03053005)]
        public partial class Chunk03053005 : Chunk<CGameCtnBlockInfoClip>
        {
            public override uint Id => 0x03053005;


            public override void ReadWrite(CGameCtnBlockInfoClip n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EClipType>(ref n.clipType);
            }
        }

        [Chunk(0x03053006)]
        public partial class Chunk03053006 : Chunk<CGameCtnBlockInfoClip>, IVersionable
        {
            public override uint Id => 0x03053006;

            public int Version { get; set; }

            public byte? U01;
            public byte? U02;
            public byte? U03;

            public override void ReadWrite(CGameCtnBlockInfoClip n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref n.canBeDeletedByFullFreeClip);
                if (Version >= 1)
                {
                    rw.EnumInt32<EMultiDir>(ref n.topBottomMultiDir);
                    if (Version >= 2)
                    {
                        rw.Byte(ref U01);
                        if (Version >= 3)
                        {
                            rw.Byte(ref U02);
                            if (Version >= 4)
                            {
                                rw.Byte(ref U03);
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x03053007)]
        public partial class Chunk03053007 : Chunk<CGameCtnBlockInfoClip>, IVersionable
        {
            public override uint Id => 0x03053007;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnBlockInfoClip n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref n.hasPassingPoint);
                if (n.HasPassingPoint)
                {
                    rw.Vec2(ref n.passingPointPos);
                    rw.Single(ref n.passingPointRoll);
                    rw.Single(ref n.passingPointPitch);
                }
            }
        }

        [Chunk(0x03053008)]
        public partial class Chunk03053008 : SkippableChunk<CGameCtnBlockInfoClip>, IVersionable
        {
            public override uint Id => 0x03053008;

            public int Version { get; set; }

            public string? U01;
            public string? U02;

            public override void ReadWrite(CGameCtnBlockInfoClip n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Id(ref n.clipGroupId);
                rw.Id(ref n.symmetricalClipGroupId);
                if (Version >= 1)
                {
                    rw.Id(ref U01);
                    rw.Id(ref U02);
                }
            }
        }

        public enum EClipType
        {
            ClassicClip,
            FreeClipSide,
            FreeClipTop,
            FreeClipBottom,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03053002 => new Chunk03053002(),
            0x03053004 => new Chunk03053004(),
            0x03053005 => new Chunk03053005(),
            0x03053006 => new Chunk03053006(),
            0x03053007 => new Chunk03053007(),
            0x03053008 => new Chunk03053008(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03149000)]
    public partial class CGamePlayerProfileChunk_ChallengesScores : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03149000;

        private SContextMapRecordForProfile[]? contextMapRecordsForProfile;
        [AppliedWithChunk<Chunk03149002>]
        public SContextMapRecordForProfile[]? ContextMapRecordsForProfile { get => contextMapRecordsForProfile; set => contextMapRecordsForProfile = value; }

        [Chunk(0x03149000)]
        public partial class Chunk03149000 : SkippableChunk<CGamePlayerProfileChunk_ChallengesScores>, IVersionable
        {
            public override uint Id => 0x03149000;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGamePlayerProfileChunk_ChallengesScores n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03149002)]
        public partial class Chunk03149002 : SkippableChunk<CGamePlayerProfileChunk_ChallengesScores>, IVersionable
        {
            public override uint Id => 0x03149002;

            public int Version { get; set; }


            public override void ReadWrite(CGamePlayerProfileChunk_ChallengesScores n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<SContextMapRecordForProfile>(ref n.contextMapRecordsForProfile!, version: Version);
            }
        }

        public sealed partial class SContextMapRecordForProfile : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private string? u03;
            public string? U03 { get => u03; set => u03 = value; }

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

            private int u15;
            public int U15 { get => u15; set => u15 = value; }

            private int u16;
            public int U16 { get => u16; set => u16 = value; }

            private bool u17;
            public bool U17 { get => u17; set => u17 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                if (v >= 2)
                {
                    rw.String(ref u01);
                }
                if (v <= 1)
                {
                    rw.Id(ref u02);
                }
                rw.Id(ref u03);
                rw.Int32(ref u04);
                rw.Int32(ref u05);
                rw.Int32(ref u06);
                rw.Int32(ref u07);
                rw.Int32(ref u08);
                rw.Int32(ref u09);
                rw.Int32(ref u10);
                rw.Int32(ref u11);
                rw.Int32(ref u12);
                rw.Int32(ref u13);
                rw.Int32(ref u14);
                rw.Int32(ref u15);
                rw.Int32(ref u16);
                rw.Boolean(ref u17);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03149000 => new Chunk03149000(),
            0x03149002 => new Chunk03149002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x032AC000)]
    public partial class CGameObjectVis : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x032AC000;
    }

    [Class(0x0304E000)]
    public abstract partial class CGameCtnBlockInfo : CGameCtnCollector, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0304E000;

        private bool isPillar;
        [AppliedWithChunk<Chunk0304E009>]
        [AppliedWithChunk<Chunk0304E02F>]
        public bool IsPillar { get => isPillar; set => isPillar = value; }

        private CSceneMobil? groundHelperMobil;
        [AppliedWithChunk<Chunk0304E00B>]
        [AppliedWithChunk<Chunk0304E00E>]
        public CSceneMobil? GroundHelperMobil { get => groundHelperMobil; set => groundHelperMobil = value; }

        private CSceneMobil? airHelperMobil;
        [AppliedWithChunk<Chunk0304E00B>]
        [AppliedWithChunk<Chunk0304E00E>]
        public CSceneMobil? AirHelperMobil { get => airHelperMobil; set => airHelperMobil = value; }

        private CSceneMobil? constructionModeHelperMobil;
        [AppliedWithChunk<Chunk0304E00B>]
        [AppliedWithChunk<Chunk0304E00E>]
        public CSceneMobil? ConstructionModeHelperMobil { get => constructionModeHelperMobil; set => constructionModeHelperMobil = value; }

        private Iso4? spawnLocGround;
        [AppliedWithChunk<Chunk0304E00C>]
        public Iso4? SpawnLocGround { get => spawnLocGround; set => spawnLocGround = value; }

        private Iso4? spawnLocAir;
        [AppliedWithChunk<Chunk0304E00C>]
        public Iso4? SpawnLocAir { get => spawnLocAir; set => spawnLocAir = value; }

        private bool isReplacement;
        [AppliedWithChunk<Chunk0304E00D>]
        public bool IsReplacement { get => isReplacement; set => isReplacement = value; }

        private EWayPointType wayPointType;
        [AppliedWithChunk<Chunk0304E00E>]
        [AppliedWithChunk<Chunk0304E026>]
        public EWayPointType WayPointType { get => wayPointType; set => wayPointType = value; }

        private bool noRespawn;
        [AppliedWithChunk<Chunk0304E00F>]
        public bool NoRespawn { get => noRespawn; set => noRespawn = value; }

        private bool iconAutoUseGround;
        [AppliedWithChunk<Chunk0304E013>]
        public bool IconAutoUseGround { get => iconAutoUseGround; set => iconAutoUseGround = value; }

        private CPlugCharPhySpecialProperty? charPhySpecialProperty;
        [AppliedWithChunk<Chunk0304E020>]
        public CPlugCharPhySpecialProperty? CharPhySpecialProperty { get => charPhySpecialProperty; set => charPhySpecialProperty = value; }

        private CMwNod? podiumInfo;
        [AppliedWithChunk<Chunk0304E020>]
        public CMwNod? PodiumInfo { get => podiumInfo; set => podiumInfo = value; }

        private CMwNod? introInfo;
        [AppliedWithChunk<Chunk0304E020>]
        public CMwNod? IntroInfo { get => introInfo; set => introInfo = value; }

        private bool charPhySpecialPropertyCustomizable;
        [AppliedWithChunk<Chunk0304E020>]
        public bool CharPhySpecialPropertyCustomizable { get => charPhySpecialPropertyCustomizable; set => charPhySpecialPropertyCustomizable = value; }

        private CGameCtnBlockInfoVariantGround? variantBaseGround;
        [AppliedWithChunk<Chunk0304E023>]
        public CGameCtnBlockInfoVariantGround? VariantBaseGround { get => variantBaseGround; set => variantBaseGround = value; }

        private CGameCtnBlockInfoVariantAir? variantBaseAir;
        [AppliedWithChunk<Chunk0304E023>]
        public CGameCtnBlockInfoVariantAir? VariantBaseAir { get => variantBaseAir; set => variantBaseAir = value; }

        private CGameCtnBlockInfoVariantGround[]? additionalVariantsGround;
        [AppliedWithChunk<Chunk0304E027>]
        public CGameCtnBlockInfoVariantGround[]? AdditionalVariantsGround { get => additionalVariantsGround; set => additionalVariantsGround = value; }

        private string? symmetricalBlockInfoId;
        [AppliedWithChunk<Chunk0304E028>]
        public string? SymmetricalBlockInfoId { get => symmetricalBlockInfoId; set => symmetricalBlockInfoId = value; }

        private Direction dir;
        [AppliedWithChunk<Chunk0304E028>]
        public Direction Dir { get => dir; set => dir = value; }

        private CPlugFogVolumeBox? fogVolumeBox;
        [AppliedWithChunk<Chunk0304E029>]
        public CPlugFogVolumeBox? FogVolumeBox { get => fogVolumeBoxFile?.GetNode(ref fogVolumeBox) ?? fogVolumeBox; set => fogVolumeBox = value; }
        private Components.GbxRefTableFile? fogVolumeBoxFile;
        public Components.GbxRefTableFile? FogVolumeBoxFile { get => fogVolumeBoxFile; set => fogVolumeBoxFile = value; }
        public CPlugFogVolumeBox? GetFogVolumeBox(GbxReadSettings settings = default, bool exceptions = false) => fogVolumeBoxFile?.GetNode(ref fogVolumeBox, settings, exceptions) ?? fogVolumeBox;

        private CPlugSound? sound1;
        [AppliedWithChunk<Chunk0304E02A>]
        public CPlugSound? Sound1 { get => sound1File?.GetNode(ref sound1) ?? sound1; set => sound1 = value; }
        private Components.GbxRefTableFile? sound1File;
        public Components.GbxRefTableFile? Sound1File { get => sound1File; set => sound1File = value; }
        public CPlugSound? GetSound1(GbxReadSettings settings = default, bool exceptions = false) => sound1File?.GetNode(ref sound1, settings, exceptions) ?? sound1;

        private CPlugSound? sound2;
        [AppliedWithChunk<Chunk0304E02A>]
        public CPlugSound? Sound2 { get => sound2File?.GetNode(ref sound2) ?? sound2; set => sound2 = value; }
        private Components.GbxRefTableFile? sound2File;
        public Components.GbxRefTableFile? Sound2File { get => sound2File; set => sound2File = value; }
        public CPlugSound? GetSound2(GbxReadSettings settings = default, bool exceptions = false) => sound2File?.GetNode(ref sound2, settings, exceptions) ?? sound2;

        private Iso4 sound1Loc;
        [AppliedWithChunk<Chunk0304E02A>]
        [AppliedWithChunk<Chunk0304E02A>]
        public Iso4 Sound1Loc { get => sound1Loc; set => sound1Loc = value; }

        private Iso4 sound2Loc;
        [AppliedWithChunk<Chunk0304E02A>]
        [AppliedWithChunk<Chunk0304E02A>]
        public Iso4 Sound2Loc { get => sound2Loc; set => sound2Loc = value; }

        private EBaseType baseType;
        [AppliedWithChunk<Chunk0304E02B>]
        public EBaseType BaseType { get => baseType; set => baseType = value; }

        private CGameCtnBlockInfoVariantAir[]? additionalVariantsAir;
        [AppliedWithChunk<Chunk0304E02C>]
        public CGameCtnBlockInfoVariantAir[]? AdditionalVariantsAir { get => additionalVariantsAir; set => additionalVariantsAir = value; }

        private EMultiDir pillarShapeMultiDir;
        [AppliedWithChunk<Chunk0304E02F>]
        public EMultiDir PillarShapeMultiDir { get => pillarShapeMultiDir; set => pillarShapeMultiDir = value; }

        private CPlugGameSkinAndFolder? materialModifier;
        [AppliedWithChunk<Chunk0304E031>]
        public CPlugGameSkinAndFolder? MaterialModifier { get => materialModifierFile?.GetNode(ref materialModifier) ?? materialModifier; set => materialModifier = value; }
        private Components.GbxRefTableFile? materialModifierFile;
        public Components.GbxRefTableFile? MaterialModifierFile { get => materialModifierFile; set => materialModifierFile = value; }
        public CPlugGameSkinAndFolder? GetMaterialModifier(GbxReadSettings settings = default, bool exceptions = false) => materialModifierFile?.GetNode(ref materialModifier, settings, exceptions) ?? materialModifier;

        private CPlugGameSkinAndFolder? materialModifier2;
        [AppliedWithChunk<Chunk0304E031>]
        public CPlugGameSkinAndFolder? MaterialModifier2 { get => materialModifier2File?.GetNode(ref materialModifier2) ?? materialModifier2; set => materialModifier2 = value; }
        private Components.GbxRefTableFile? materialModifier2File;
        public Components.GbxRefTableFile? MaterialModifier2File { get => materialModifier2File; set => materialModifier2File = value; }
        public CPlugGameSkinAndFolder? GetMaterialModifier2(GbxReadSettings settings = default, bool exceptions = false) => materialModifier2File?.GetNode(ref materialModifier2, settings, exceptions) ?? materialModifier2;

        [Chunk(0x0304E005)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF)]
        public partial class Chunk0304E005 : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E005;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF;

        }

        [Chunk(0x0304E009)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT)]
        public partial class Chunk0304E009 : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E009;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT;


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isPillar);
            }
        }

        [Chunk(0x0304E00B)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX)]
        public partial class Chunk0304E00B : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E00B;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX;

            public int U01;

            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.NodeRef<CSceneMobil>(ref n.groundHelperMobil);
                rw.NodeRef<CSceneMobil>(ref n.airHelperMobil);
                rw.NodeRef<CSceneMobil>(ref n.constructionModeHelperMobil);
            }
        }

        [Chunk(0x0304E00C)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF)]
        public partial class Chunk0304E00C : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E00C;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF;


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.Iso4(ref n.spawnLocGround);
                rw.Iso4(ref n.spawnLocAir);
            }
        }

        [Chunk(0x0304E00D)]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMF)]
        public partial class Chunk0304E00D : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E00D;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMF;


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isReplacement);
            }
        }

        [Chunk(0x0304E00E)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk0304E00E : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E00E;

            public override GameVersion GameVersion => GameVersion.TMF;


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EWayPointType>(ref n.wayPointType);
                rw.NodeRef<CSceneMobil>(ref n.groundHelperMobil);
                rw.NodeRef<CSceneMobil>(ref n.airHelperMobil);
                rw.NodeRef<CSceneMobil>(ref n.constructionModeHelperMobil);
            }
        }

        [Chunk(0x0304E00F)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0304E00F : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E00F;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.noRespawn);
            }
        }

        [Chunk(0x0304E013)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0304E013 : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E013;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.iconAutoUseGround);
            }
        }

        [Chunk(0x0304E015)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0304E015 : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E015;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int U01;
            public Iso4 U02;

            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01); // node ref
                rw.Iso4(ref U02);
            }
        }

        [Chunk(0x0304E017)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0304E017 : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E017;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public bool U01;

            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0304E020)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 5, 6)]
        public partial class Chunk0304E020 : Chunk<CGameCtnBlockInfo>, IVersionable
        {
            public override uint Id => 0x0304E020;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }

            public CGameWaypointSpecialProperty? U01;
            public bool U02;
            public bool U03;
            public string? U04;
            public string? U05;

            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugCharPhySpecialProperty>(ref n.charPhySpecialProperty);
                if (Version <= 6)
                {
                    rw.NodeRef<CGameWaypointSpecialProperty>(ref U01);
                }
                if (Version >= 2)
                {
                    rw.NodeRef<CMwNod>(ref n.podiumInfo); // CGamePodiumInfo or CPlugMediaClipList
                    if (Version >= 3)
                    {
                        rw.NodeRef<CMwNod>(ref n.introInfo); // CGamePodiumInfo or CPlugMediaClipList
                        if (Version >= 4)
                        {
                            rw.Boolean(ref n.charPhySpecialPropertyCustomizable);
                            if (Version == 5)
                            {
                                rw.Boolean(ref U02);
                            }
                            if (Version >= 8)
                            {
                                rw.Boolean(ref U03);
                                if (U03)
                                {
                                    rw.String(ref U04); // MatModifier
                                    rw.String(ref U05); // Grass
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x0304E023)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0304E023 : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E023;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.Node<CGameCtnBlockInfoVariantGround>(ref n.variantBaseGround);
                rw.Node<CGameCtnBlockInfoVariantAir>(ref n.variantBaseAir);
            }
        }

        [Chunk(0x0304E026)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0304E026 : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E026;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EWayPointType>(ref n.wayPointType);
            }
        }

        [Chunk(0x0304E027)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0304E027 : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E027;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CGameCtnBlockInfoVariantGround>(ref n.additionalVariantsGround!);
            }
        }

        [Chunk(0x0304E028)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0304E028 : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E028;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.Id(ref n.symmetricalBlockInfoId);
                rw.EnumInt32<Direction>(ref n.dir);
            }
        }

        [Chunk(0x0304E029)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0304E029 : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E029;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugFogVolumeBox>(ref n.fogVolumeBox, ref n.fogVolumeBoxFile);
            }
        }

        [Chunk(0x0304E02A)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 1, 2)]
        public partial class Chunk0304E02A : Chunk<CGameCtnBlockInfo>, IVersionable
        {
            public override uint Id => 0x0304E02A;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugSound>(ref n.sound1, ref n.sound1File);
                rw.NodeRef<CPlugSound>(ref n.sound2, ref n.sound2File);
                if (Version <= 2)
                {
                    rw.Iso4(ref n.sound1Loc);
                    rw.Iso4(ref n.sound2Loc);
                }
                if (Version >= 3)
                {
                    if (n.Sound1!=null||n.Sound1File!=null)
                    {
                        rw.Iso4(ref n.sound1Loc);
                    }
                    if (n.Sound2!=null||n.Sound2File!=null)
                    {
                        rw.Iso4(ref n.sound2Loc);
                    }
                }
            }
        }

        [Chunk(0x0304E02B)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 1, 1)]
        public partial class Chunk0304E02B : Chunk<CGameCtnBlockInfo>, IVersionable
        {
            public override uint Id => 0x0304E02B;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.EnumInt32<EBaseType>(ref n.baseType);
                if (Version == 0)
                {
                    throw new ("");
                }
            }
        }

        [Chunk(0x0304E02C)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0304E02C : Chunk<CGameCtnBlockInfo>
        {
            public override uint Id => 0x0304E02C;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CGameCtnBlockInfoVariantAir>(ref n.additionalVariantsAir!);
            }
        }

        [Chunk(0x0304E02F)]
        [ChunkGameVersion(GameVersion.MP4, 0)]
        public partial class Chunk0304E02F : Chunk<CGameCtnBlockInfo>, IVersionable
        {
            public override uint Id => 0x0304E02F;

            public override GameVersion GameVersion => GameVersion.MP4;

            public int Version { get; set; }

            public byte U01;

            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref n.isPillar, asByte: true);
                rw.EnumByte<EMultiDir>(ref n.pillarShapeMultiDir);
                if (Version >= 1)
                {
                    rw.Byte(ref U01);
                }
            }
        }

        [Chunk(0x0304E031)]
        public partial class Chunk0304E031 : Chunk<CGameCtnBlockInfo>, IVersionable
        {
            public override uint Id => 0x0304E031;

            public int Version { get; set; }

            public CMwNod? U01;
            public Components.GbxRefTableFile? U01File;

            public override void ReadWrite(CGameCtnBlockInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CMwNod>(ref U01, ref U01File);
                rw.NodeRef<CPlugGameSkinAndFolder>(ref n.materialModifier, ref n.materialModifierFile);
                if (Version >= 1)
                {
                    rw.NodeRef<CPlugGameSkinAndFolder>(ref n.materialModifier2, ref n.materialModifier2File); // not verified
                }
            }
        }

        public enum EWayPointType
        {
            Start,
            Finish,
            Checkpoint,
            None,
            StartFinish,
            Dispenser,
        }

        public enum EBaseType
        {
            None,
            Conductor,
            Generator,
            Collector,
        }

        public enum EMultiDir
        {
            SameDir,
            SymmetricalDirs,
            AllDir,
            OpposedDirOnly,
            PerpendicularDirsOnly,
            NextDirOnly,
            PreviousDirOnly,
        }

        public enum ESelection
        {
            Random,
            Obsolete,
            AutoRotate,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0304E005 => new Chunk0304E005(),
            0x0304E009 => new Chunk0304E009(),
            0x0304E00B => new Chunk0304E00B(),
            0x0304E00C => new Chunk0304E00C(),
            0x0304E00D => new Chunk0304E00D(),
            0x0304E00E => new Chunk0304E00E(),
            0x0304E00F => new Chunk0304E00F(),
            0x0304E013 => new Chunk0304E013(),
            0x0304E015 => new Chunk0304E015(),
            0x0304E017 => new Chunk0304E017(),
            0x0304E020 => new Chunk0304E020(),
            0x0304E023 => new Chunk0304E023(),
            0x0304E026 => new Chunk0304E026(),
            0x0304E027 => new Chunk0304E027(),
            0x0304E028 => new Chunk0304E028(),
            0x0304E029 => new Chunk0304E029(),
            0x0304E02A => new Chunk0304E02A(),
            0x0304E02B => new Chunk0304E02B(),
            0x0304E02C => new Chunk0304E02C(),
            0x0304E02F => new Chunk0304E02F(),
            0x0304E031 => new Chunk0304E031(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03051000)]
    public partial class CGameCtnBlockInfoClassic : CGameCtnBlockInfo, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03051000;
    }

    [Class(0x03043000)]
    public partial class CGameCtnChallenge : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03043000;

        private bool needUnlock;
        [AppliedWithChunk<HeaderChunk03043002>]
        [AppliedWithChunk<Chunk0304300F>]
        public bool NeedUnlock { get => needUnlock; set => needUnlock = value; }

        private int cost;
        [AppliedWithChunk<HeaderChunk03043002>]
        public int Cost { get => cost; set => cost = value; }

        private bool isLapRace;
        [AppliedWithChunk<HeaderChunk03043002>]
        [AppliedWithChunk<Chunk03043018>]
        public bool IsLapRace { get => isLapRace; set => isLapRace = value; }

        private PlayMode mode;
        [AppliedWithChunk<HeaderChunk03043002>]
        [AppliedWithChunk<Chunk0304301C>]
        public PlayMode Mode { get => mode; set => mode = value; }

        private bool hasClones;
        [AppliedWithChunk<HeaderChunk03043002>]
        public bool HasClones { get => hasClones; set => hasClones = value; }

        private EditorMode editor;
        [AppliedWithChunk<HeaderChunk03043002>]
        public EditorMode Editor { get => editor; set => editor = value; }

        private int nbCheckpoints;
        [AppliedWithChunk<HeaderChunk03043002>]
        public int NbCheckpoints { get => nbCheckpoints; set => nbCheckpoints = value; }

        private int nbLaps;
        [AppliedWithChunk<HeaderChunk03043002>]
        [AppliedWithChunk<Chunk03043018>]
        public int NbLaps { get => nbLaps; set => nbLaps = value; }

        private MapKind kindInHeader;
        [AppliedWithChunk<HeaderChunk03043003>]
        public MapKind KindInHeader { get => kindInHeader; set => kindInHeader = value; }

        private string? password;
        [AppliedWithChunk<HeaderChunk03043003>]
        [AppliedWithChunk<Chunk03043014>]
        public string? Password { get => password; set => password = value; }

        private Vec2 mapCoordOrigin;
        [AppliedWithChunk<HeaderChunk03043003>]
        [AppliedWithChunk<Chunk03043023>]
        [AppliedWithChunk<Chunk03043025>]
        public Vec2 MapCoordOrigin { get => mapCoordOrigin; set => mapCoordOrigin = value; }

        private Vec2 mapCoordTarget;
        [AppliedWithChunk<HeaderChunk03043003>]
        [AppliedWithChunk<Chunk03043025>]
        public Vec2 MapCoordTarget { get => mapCoordTarget; set => mapCoordTarget = value; }

#if NET7_0_OR_GREATER
        private UInt128 packMask;
        [AppliedWithChunk<HeaderChunk03043003>]
        public UInt128 PackMask { get => packMask; set => packMask = value; }

#endif
        private ulong lightmapCacheUid;
        [AppliedWithChunk<HeaderChunk03043003>]
        public ulong LightmapCacheUid { get => lightmapCacheUid; set => lightmapCacheUid = value; }

        private string? titleId;
        [AppliedWithChunk<HeaderChunk03043003>]
        [AppliedWithChunk<Chunk03043051>]
        public string? TitleId { get => titleId; set => titleId = value; }

        private string? xml;
        [AppliedWithChunk<HeaderChunk03043005>]
        public string? Xml { get => xml; set => xml = value; }

        private int authorVersion;
        [AppliedWithChunk<HeaderChunk03043008>]
        [AppliedWithChunk<Chunk03043042>]
        public int AuthorVersion { get => authorVersion; set => authorVersion = value; }

        private string? authorZone;
        [AppliedWithChunk<HeaderChunk03043008>]
        [AppliedWithChunk<Chunk03043042>]
        public string? AuthorZone { get => authorZone; set => authorZone = value; }

        private string? authorExtraInfo;
        [AppliedWithChunk<HeaderChunk03043008>]
        [AppliedWithChunk<Chunk03043042>]
        public string? AuthorExtraInfo { get => authorExtraInfo; set => authorExtraInfo = value; }

        private Ident? playerModel;
        [AppliedWithChunk<Chunk0304300D>]
        public Ident? PlayerModel { get => playerModel; set => playerModel = value; }

        private CGameCtnCollectorList? blockStock;
        [AppliedWithChunk<Chunk03043011>]
        public CGameCtnCollectorList? BlockStock { get => blockStock; set => blockStock = value; }

        private CGameCtnChallengeParameters? challengeParameters;
        [AppliedWithChunk<Chunk03043011>]
        public CGameCtnChallengeParameters? ChallengeParameters { get => challengeParameters; set => challengeParameters = value; }

        private MapKind kind;
        [AppliedWithChunk<Chunk03043011>]
        public MapKind Kind { get => kind; set => kind = value; }

        private List<Int3>? checkpoints;
        [AppliedWithChunk<Chunk03043017>]
        public List<Int3>? Checkpoints { get => checkpoints; set => checkpoints = value; }

        private PackDesc? modPackDesc;
        [AppliedWithChunk<Chunk03043019>]
        public PackDesc? ModPackDesc { get => modPackDesc; set => modPackDesc = value; }

        private CGameCtnMediaClip? clipIntro;
        [AppliedWithChunk<Chunk03043020>]
        [AppliedWithChunk<Chunk03043021>]
        [AppliedWithChunk<Chunk03043049>]
        public CGameCtnMediaClip? ClipIntro { get => clipIntro; set => clipIntro = value; }

        private CGameCtnMediaClipGroup? clipGroupInGame;
        [AppliedWithChunk<Chunk03043020>]
        [AppliedWithChunk<Chunk03043021>]
        [AppliedWithChunk<Chunk03043049>]
        public CGameCtnMediaClipGroup? ClipGroupInGame { get => clipGroupInGame; set => clipGroupInGame = value; }

        private CGameCtnMediaClipGroup? clipGroupEndRace;
        [AppliedWithChunk<Chunk03043020>]
        [AppliedWithChunk<Chunk03043021>]
        [AppliedWithChunk<Chunk03043049>]
        public CGameCtnMediaClipGroup? ClipGroupEndRace { get => clipGroupEndRace; set => clipGroupEndRace = value; }

        private PackDesc? customMusicPackDesc;
        [AppliedWithChunk<Chunk03043024>]
        public PackDesc? CustomMusicPackDesc { get => customMusicPackDesc; set => customMusicPackDesc = value; }

        private CGameCtnMediaClip? clipGlobal;
        [AppliedWithChunk<Chunk03043026>]
        public CGameCtnMediaClip? ClipGlobal { get => clipGlobal; set => clipGlobal = value; }

        private Mat3? thumbnailRotationMatrix;
        [AppliedWithChunk<Chunk03043027>]
        [AppliedWithChunk<Chunk03043028>]
        public Mat3? ThumbnailRotationMatrix { get => thumbnailRotationMatrix; set => thumbnailRotationMatrix = value; }

        private uint crc32;
        [AppliedWithChunk<Chunk03043029>]
        public uint Crc32 { get => crc32; set => crc32 = value; }

        private byte[]? challengeDecals;
        [AppliedWithChunk<Chunk03043034>]
        public byte[]? ChallengeDecals { get => challengeDecals; set => challengeDecals = value; }

        private SChallengeCardEventIds[]? challengeCardEventIds;
        [AppliedWithChunk<Chunk03043038>]
        public SChallengeCardEventIds[]? ChallengeCardEventIds { get => challengeCardEventIds; set => challengeCardEventIds = value; }

        private CSceneVehicleCarMarksSamples[]? carMarksBuffer;
        [AppliedWithChunk<Chunk0304303E>]
        public CSceneVehicleCarMarksSamples[]? CarMarksBuffer { get => carMarksBuffer; set => carMarksBuffer = value; }

        private CGameCtnMediaClip? clipPodium;
        [AppliedWithChunk<Chunk03043049>]
        public CGameCtnMediaClip? ClipPodium { get => clipPodium; set => clipPodium = value; }

        private CGameCtnMediaClip? clipAmbiance;
        [AppliedWithChunk<Chunk03043049>]
        public CGameCtnMediaClip? ClipAmbiance { get => clipAmbiance; set => clipAmbiance = value; }

        private Int3 clipTriggerSize = (1, 1, 1);
        [AppliedWithChunk<Chunk03043049>]
        public Int3 ClipTriggerSize { get => clipTriggerSize; set => clipTriggerSize = value; }

        private string? objectiveTextAuthor;
        [AppliedWithChunk<Chunk0304304B>]
        public string? ObjectiveTextAuthor { get => objectiveTextAuthor; set => objectiveTextAuthor = value; }

        private string? objectiveTextGold;
        [AppliedWithChunk<Chunk0304304B>]
        public string? ObjectiveTextGold { get => objectiveTextGold; set => objectiveTextGold = value; }

        private string? objectiveTextSilver;
        [AppliedWithChunk<Chunk0304304B>]
        public string? ObjectiveTextSilver { get => objectiveTextSilver; set => objectiveTextSilver = value; }

        private string? objectiveTextBronze;
        [AppliedWithChunk<Chunk0304304B>]
        public string? ObjectiveTextBronze { get => objectiveTextBronze; set => objectiveTextBronze = value; }

        private Int3 offzoneTriggerSize;
        [AppliedWithChunk<Chunk03043050>]
        public Int3 OffzoneTriggerSize { get => offzoneTriggerSize; set => offzoneTriggerSize = value; }

        private List<BoxInt3>? offzones;
        [AppliedWithChunk<Chunk03043050>]
        public List<BoxInt3>? Offzones { get => offzones; set => offzones = value; }

        private string? buildVersion;
        [AppliedWithChunk<Chunk03043051>]
        public string? BuildVersion { get => buildVersion; set => buildVersion = value; }

        private int decoBaseHeightOffset;
        [AppliedWithChunk<Chunk03043052>]
        public int DecoBaseHeightOffset { get => decoBaseHeightOffset; set => decoBaseHeightOffset = value; }

        private List<BotPath>? botPaths;
        [AppliedWithChunk<Chunk03043053>]
        public List<BotPath>? BotPaths { get => botPaths; set => botPaths = value; }

        private TimeSpan? dayTime;
        [AppliedWithChunk<Chunk03043056>]
        [AppliedWithChunk<Chunk0304306B>]
        public TimeSpan? DayTime { get => dayTime; set => dayTime = value; }

        private bool dynamicDaylight;
        [AppliedWithChunk<Chunk03043056>]
        [AppliedWithChunk<Chunk0304306B>]
        public bool DynamicDaylight { get => dynamicDaylight; set => dynamicDaylight = value; }

        private TimeInt32? dayDuration;
        [AppliedWithChunk<Chunk03043056>]
        [AppliedWithChunk<Chunk0304306B>]
        public TimeInt32? DayDuration { get => dayDuration; set => dayDuration = value; }

        private Vec3 worldDistortion;
        [AppliedWithChunk<Chunk03043059>]
        public Vec3 WorldDistortion { get => worldDistortion; set => worldDistortion = value; }

        private PaletteColor palette;
        [AppliedWithChunk<Chunk0304306C>]
        public PaletteColor Palette { get => palette; set => palette = value; }

        [Chunk(0x03043002, "description")]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020, 3, 4, 7, 7, 10, 10, 10, 11, 13, 13, 13, 13)]
        public partial class HeaderChunk03043002 : HeaderChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043002;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public byte U02;
            public int U05;
        }

        [Chunk(0x03043003, "common")]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020, 0, 1, 1, 1, 4, 4, 5, 5, 11, 11, 11, 11)]
        public partial class HeaderChunk03043003 : HeaderChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043003;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public uint U01;
            public int U02;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionByte(this);
                rw.Ident(ref n.mapInfo);
                rw.String(ref n.mapName);
                rw.EnumByte<MapKind>(ref n.kindInHeader);
                if (Version >= 1)
                {
                    rw.UInt32(ref U01);
                    rw.String(ref n.password);
                    if (Version >= 2)
                    {
                        rw.Ident(ref n.decoration);
                        if (Version >= 3)
                        {
                            rw.Vec2(ref n.mapCoordOrigin);
                            if (Version >= 4)
                            {
                                rw.Vec2(ref n.mapCoordTarget);
                                if (Version >= 5)
                                {
#if NET7_0_OR_GREATER
                                    rw.UInt128(ref n.packMask);
#endif
                                    if (Version >= 6)
                                    {
                                        rw.String(ref n.mapType);
                                        rw.String(ref n.mapStyle);
                                        if (Version <= 8)
                                        {
                                            rw.Int32(ref U02);
                                        }
                                        if (Version >= 8)
                                        {
                                            rw.UInt64(ref n.lightmapCacheUid);
                                            if (Version >= 9)
                                            {
                                                n.LightmapVersion = rw.Byte(n.LightmapVersion);
                                                if (Version >= 11)
                                                {
                                                    rw.Id(ref n.titleId);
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

        [Chunk(0x03043004, "version")]
        [ChunkGameVersion(GameVersion.TMPU | GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020, 2, 4, 4, 5, 5, 6, 6, 6, 6, 6, 6)]
        public partial class HeaderChunk03043004 : HeaderChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043004;

            public override GameVersion GameVersion => GameVersion.TMPU | GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
            }
        }

        [Chunk(0x03043005, "xml")]
        [ChunkGameVersion(GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class HeaderChunk03043005 : HeaderChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043005;

            public override GameVersion GameVersion => GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.String(ref n.xml);
            }
        }

        [Chunk(0x03043007, "thumbnail")]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class HeaderChunk03043007 : HeaderChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043007;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03043008, "author info")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class HeaderChunk03043008 : HeaderChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043008;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.authorVersion);
                rw.String(ref n.authorLogin);
                rw.String(ref n.authorNickname);
                rw.String(ref n.authorZone);
                rw.String(ref n.authorExtraInfo);
            }
        }

        [Chunk(0x0304300D, "vehicle")]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0304300D : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304300D;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Ident(ref n.playerModel);
            }
        }

        [Chunk(0x0304300F, "TM1.0 block data")]
        [ChunkGameVersion(GameVersion.TM10)]
        public partial class Chunk0304300F : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304300F;

            public override GameVersion GameVersion => GameVersion.TM10;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Ident(ref n.mapInfo);
                rw.Int3(ref n.size);
                rw.ListNodeRef_deprec<CGameCtnBlock>(ref n.blocks!);
                rw.Boolean(ref n.needUnlock);
                rw.Ident(ref n.decoration);
            }
        }

        [Chunk(0x03043011, "parameters")]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043011 : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043011;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnCollectorList>(ref n.blockStock);
                rw.NodeRef<CGameCtnChallengeParameters>(ref n.challengeParameters);
                rw.EnumInt32<MapKind>(ref n.kind);
            }
        }

        [Chunk(0x03043012, "TM1.0 map name")]
        [ChunkGameVersion(GameVersion.TM10)]
        public partial class Chunk03043012 : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043012;

            public override GameVersion GameVersion => GameVersion.TM10;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.String(ref n.mapName);
            }
        }

        [Chunk(0x03043013, "legacy block data")]
        [ChunkGameVersion(GameVersion.TMPU)]
        public partial class Chunk03043013 : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043013;

            public override GameVersion GameVersion => GameVersion.TMPU;

            public bool U01;

            public override void Read(CGameCtnChallenge n, GbxReader r)
            {
                n.MapInfo = r.ReadIdent();
                n.MapName = r.ReadString();
                n.Decoration = r.ReadIdent();
                n.Size = r.ReadInt3();
                U01 = r.ReadBoolean();
                n.Blocks = r.ReadListReadable<CGameCtnBlock>();
            }

            public override void Write(CGameCtnChallenge n, GbxWriter w)
            {
                w.Write(n.MapInfo);
                w.Write(n.MapName);
                w.Write(n.Decoration);
                w.Write(n.Size);
                w.Write(U01);
                w.WriteListWritable<CGameCtnBlock>(n.Blocks);
            }
        }

        [Chunk(0x03043014, "legacy password")]
        [ChunkGameVersion(GameVersion.TMPU | GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU)]
        public partial class Chunk03043014 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043014;

            public override GameVersion GameVersion => GameVersion.TMPU | GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU;

            public int U01;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.String(ref n.password);
            }
        }

        [Chunk(0x03043016)]
        [ChunkGameVersion(GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk03043016 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043016;

            public override GameVersion GameVersion => GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC;

            public int U01;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01); // code says DoBool, likely IsPlatform (Mode == 1), but maps yield something like 1698004
            }
        }

        [Chunk(0x03043017, "checkpoints")]
        [ChunkGameVersion(GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF)]
        public partial class Chunk03043017 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043017;

            public override GameVersion GameVersion => GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.List<Int3>(ref n.checkpoints!);
            }
        }

        [Chunk(0x03043018, "laps")]
        [ChunkGameVersion(GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043018 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043018;

            public override GameVersion GameVersion => GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isLapRace);
                rw.Int32(ref n.nbLaps);
            }
        }

        [Chunk(0x03043019, "mod")]
        [ChunkGameVersion(GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043019 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043019;

            public override GameVersion GameVersion => GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.PackDesc(ref n.modPackDesc);
            }
        }

        [Chunk(0x0304301A)]
        public partial class Chunk0304301A : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304301A;

            public CMwNod? U01;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01); // assert: '!ReplayRecord || !ReplayRecord->m_Challenge' failed.
            }
        }

        [Chunk(0x0304301B, "OldIgs")]
        public partial class Chunk0304301B : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304301B;

            public int U01;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                if (U01>0)
                {
                    throw new NotSupportedException("SOldIgs count > 0");
                }
            }
        }

        [Chunk(0x0304301C, "play mode")]
        [ChunkGameVersion(GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF)]
        public partial class Chunk0304301C : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304301C;

            public override GameVersion GameVersion => GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.EnumInt32<PlayMode>(ref n.mode);
            }
        }

        [Chunk(0x0304301D)]
        public partial class Chunk0304301D : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304301D;

            public CMwNod? U01;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01); // assert: '!ReplayRecord || !ReplayRecord->m_Challenge' failed.
            }
        }

        [Chunk(0x0304301F, "block data")]
        [ChunkGameVersion(GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020, 1, 1, 1, 1, 1, 1, 6, 6, 6, 6)]
        public partial class Chunk0304301F : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304301F;

            public override GameVersion GameVersion => GameVersion.TMS | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03043020, "legacy legacy mediatracker")]
        public partial class Chunk03043020 : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043020;

            public CGameCtnMediaClip? U01;
            public CGameCtnMediaClip? U02;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnMediaClip>(ref n.clipIntro);
                rw.NodeRef<CGameCtnMediaClip>(ref U01);
                rw.NodeRef<CGameCtnMediaClip>(ref U02);
                rw.NodeRef<CGameCtnMediaClipGroup>(ref n.clipGroupInGame);
                rw.NodeRef<CGameCtnMediaClipGroup>(ref n.clipGroupEndRace);
            }
        }

        [Chunk(0x03043021, "legacy mediatracker")]
        [ChunkGameVersion(GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF)]
        public partial class Chunk03043021 : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043021;

            public override GameVersion GameVersion => GameVersion.TMS | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnMediaClip>(ref n.clipIntro);
                rw.NodeRef<CGameCtnMediaClipGroup>(ref n.clipGroupInGame);
                rw.NodeRef<CGameCtnMediaClipGroup>(ref n.clipGroupEndRace);
            }
        }

        [Chunk(0x03043022)]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043022 : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043022;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int U01 = 1;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03043023, "map origin")]
        public partial class Chunk03043023 : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043023;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Vec2(ref n.mapCoordOrigin);
            }
        }

        [Chunk(0x03043024, "music")]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043024 : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043024;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.PackDesc(ref n.customMusicPackDesc);
            }
        }

        [Chunk(0x03043025, "map origin and target")]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043025 : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043025;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Vec2(ref n.mapCoordOrigin);
                rw.Vec2(ref n.mapCoordTarget);
            }
        }

        [Chunk(0x03043026, "clip global")]
        [ChunkGameVersion(GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043026 : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043026;

            public override GameVersion GameVersion => GameVersion.TMNESWC | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnMediaClip>(ref n.clipGlobal);
            }
        }

        [Chunk(0x03043027, "old realtime thumbnail")]
        public partial class Chunk03043027 : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043027;

            public byte U01;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.hasCustomCamThumbnail);
                if (!n.HasCustomCamThumbnail)
                {
                    return;
                }
                rw.Byte(ref U01);
                rw.Mat3(ref n.thumbnailRotationMatrix);
                rw.Vec3(ref n.thumbnailPosition);
                rw.Single(ref n.thumbnailFov);
                rw.Single(ref n.thumbnailNearClipPlane);
                rw.Single(ref n.thumbnailFarClipPlane);
            }
        }

        [Chunk(0x03043028, "old realtime thumbnail + comments")]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043028 : Chunk03043027
        {
            public override uint Id => 0x03043028;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.String(ref n.comments);
            }
        }

        [Chunk(0x03043029, "password")]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043029 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043029;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
#if NET7_0_OR_GREATER
                rw.UInt128(ref n.hashedPassword);
#endif
                rw.UInt32(ref n.crc32);
            }
        }

        [Chunk(0x0304302A, "CreatedWithSimpleEditor")]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0304302A : Chunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304302A;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                n.CreatedWithSimpleEditor = rw.Boolean(n.CreatedWithSimpleEditor);
            }
        }

        [Chunk(0x0304302D, "realtime thumbnail + comments")]
        public partial class Chunk0304302D : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304302D;

            public float U01;
            public float U02;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Vec3(ref n.thumbnailPosition);
                rw.Vec3(ref n.thumbnailPitchYawRoll);
                rw.Single(ref n.thumbnailFov);
                rw.Single(ref U01); // always 10
                rw.Single(ref U02); // depth? 0 or 0.02
                rw.Single(ref n.thumbnailNearClipPlane);
                rw.Single(ref n.thumbnailFarClipPlane);
                rw.String(ref n.comments);
            }
        }

        [Chunk(0x03043034, "ChallengeDecals")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043034 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043034;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Data(ref n.challengeDecals);
            }
        }

        [Chunk(0x03043036, "realtime thumbnail + comments")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043036 : Chunk0304302D
        {
            public override uint Id => 0x03043036;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03043038, "ChallengeCardEventIds")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043038 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043038;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<SChallengeCardEventIds>(ref n.challengeCardEventIds!);
            }
        }

        [Chunk(0x0304303A)]
        public partial class Chunk0304303A : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304303A;

            public override bool Ignore => true;

        }

        [Chunk(0x0304303D, "lightmaps")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0304303D : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304303D;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4;

        }

        [Chunk(0x0304303E, "CarMarksBuffer")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0304303E : SkippableChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x0304303E;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 1)
                {
                    throw new ("");
                }
                rw.ArrayNodeRef_deprec<CSceneVehicleCarMarksSamples>(ref n.carMarksBuffer!);
            }
        }

        [Chunk(0x03043040, "items")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020, 2, 4, 4, 7)]
        public partial class Chunk03043040 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043040;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03043041)]
        public partial class Chunk03043041 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043041;

            public override bool Ignore => true;

        }

        [Chunk(0x03043042, "author")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043042 : SkippableChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043042;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; } = 1;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.authorVersion);
                rw.String(ref n.authorLogin);
                rw.String(ref n.authorNickname);
                rw.String(ref n.authorZone);
                rw.String(ref n.authorExtraInfo);
            }
        }

        [Chunk(0x03043043, "genealogies")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043043 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043043;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03043044, "metadata")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043044 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043044;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03043047)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT)]
        public partial class Chunk03043047 : SkippableChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043047;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT;

            public int Version { get; set; }

            public string? U01;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
                if (Version >= 1)
                {
                    throw new ("");
                }
            }
        }

        [Chunk(0x03043048, "baked blocks")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043048 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043048;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03043049, "mediatracker")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043049 : Chunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043049;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; } = 2;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CGameCtnMediaClip>(ref n.clipIntro);
                rw.NodeRef<CGameCtnMediaClip>(ref n.clipPodium);
                rw.NodeRef<CGameCtnMediaClipGroup>(ref n.clipGroupInGame);
                rw.NodeRef<CGameCtnMediaClipGroup>(ref n.clipGroupEndRace);
                if (Version >= 2)
                {
                    rw.NodeRef<CGameCtnMediaClip>(ref n.clipAmbiance);
                }
                if (Version >= 1)
                {
                    rw.Int3(ref n.clipTriggerSize);
                }
            }
        }

        [Chunk(0x0304304B, "objectives")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0304304B : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304304B;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.String(ref n.objectiveTextAuthor);
                rw.String(ref n.objectiveTextGold);
                rw.String(ref n.objectiveTextSilver);
                rw.String(ref n.objectiveTextBronze);
            }
        }

        [Chunk(0x0304304D)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0304304D : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304304D;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4;

        }

        [Chunk(0x0304304E)]
        public partial class Chunk0304304E : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304304E;

            public override bool Ignore => true;

        }

        [Chunk(0x0304304F)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0304304F : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304304F;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03043050, "offzones")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043050 : SkippableChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043050;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int3(ref n.offzoneTriggerSize);
                rw.List<BoxInt3>(ref n.offzones!);
            }
        }

        [Chunk(0x03043051, "title info")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043051 : SkippableChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043051;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Id(ref n.titleId);
                rw.String(ref n.buildVersion);
            }
        }

        [Chunk(0x03043052, "deco height")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043052 : SkippableChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043052;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.decoBaseHeightOffset);
            }
        }

        [Chunk(0x03043053, "bot paths")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043053 : SkippableChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043053;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<BotPath>(ref n.botPaths!);
            }
        }

        [Chunk(0x03043054, "embedded objects")]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043054 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043054;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03043055)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043055 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043055;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.TMT | GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03043056, "light settings")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043056 : SkippableChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043056;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; } = 3;

            public int U01;
            public int U02;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.TimeOfDay(ref n.dayTime);
                rw.Int32(ref U02);
                rw.Boolean(ref n.dynamicDaylight);
                rw.TimeInt32Nullable(ref n.dayDuration);
            }
        }

        [Chunk(0x03043057)]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043057 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043057;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x03043058, "SubMapsInfos")]
        [ChunkGameVersion(GameVersion.MP4)]
        public partial class Chunk03043058 : SkippableChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043058;

            public override GameVersion GameVersion => GameVersion.MP4;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                if (U01>0)
                {
                    throw new ("");
                }
            }
        }

        [Chunk(0x03043059, "world distortion")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk03043059 : SkippableChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043059;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public CPlugBitmap? U01;
            public bool U02;
            public int U03;
            public int U04;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Vec3(ref n.worldDistortion);
                if (Version == 0)
                {
                    rw.NodeRef<CPlugBitmap>(ref U01);
                }
                if (Version >= 1)
                {
                    rw.Boolean(ref U02);
                    if (U02)
                    {
                        throw new ("");
                    }
                    if (Version >= 3)
                    {
                        rw.Int32(ref U03);
                        rw.Int32(ref U04);
                    }
                }
            }
        }

        [Chunk(0x0304305A)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0304305A : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304305A;

            public override GameVersion GameVersion => GameVersion.TM2020;

            public int U01;
            public int U02;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
            }
        }

        [Chunk(0x0304305B, "lightmaps TM2020")]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0304305B : Chunk0304303D
        {
            public override uint Id => 0x0304305B;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x0304305C)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0304305C : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304305C;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x0304305D)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0304305D : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304305D;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x0304305E)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0304305E : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304305E;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x0304305F, "free blocks")]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0304305F : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304305F;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x03043060)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk03043060 : SkippableChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x03043060;

            public override GameVersion GameVersion => GameVersion.TM2020;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03043061)]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk03043061 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043061;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x03043062, "MapElemColor")]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk03043062 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043062;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x03043063, "AnimPhaseOffset")]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk03043063 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043063;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x03043064, "MT groups?")]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk03043064 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043064;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x03043065, "foreground pack desc")]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk03043065 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043065;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x03043067, "launched checkpoints")]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk03043067 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043067;

            public override bool Ignore => true;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x03043068, "MapElemLmQuality")]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk03043068 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043068;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x03043069, "macroblock instances")]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk03043069 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x03043069;

            public override GameVersion GameVersion => GameVersion.TM2020;

        }

        [Chunk(0x0304306B, "light settings 2")]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0304306B : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x0304306B;

            public override GameVersion GameVersion => GameVersion.TM2020;

            public int U01;
            public int U02;

            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.TimeOfDay(ref n.dayTime);
                rw.Int32(ref U02);
                rw.Boolean(ref n.dynamicDaylight);
                rw.TimeInt32Nullable(ref n.dayDuration);
            }
        }

        [Chunk(0x0304306C, "color palette")]
        [ChunkGameVersion(GameVersion.TM2020)]
        public partial class Chunk0304306C : SkippableChunk<CGameCtnChallenge>, IVersionable
        {
            public override uint Id => 0x0304306C;

            public override GameVersion GameVersion => GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnChallenge n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.EnumByte<PaletteColor>(ref n.palette);
            }
        }

        [Chunk(0x3F001000)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk3F001000 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x3F001000;

            public override GameVersion GameVersion => GameVersion.TMF;

        }

        [Chunk(0x3F001001)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk3F001001 : SkippableChunk<CGameCtnChallenge>
        {
            public override uint Id => 0x3F001001;

            public override GameVersion GameVersion => GameVersion.TMF;

        }

        [Chunk(0x3F001002)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk3F001002 : Chunk3F001001
        {
            public override uint Id => 0x3F001002;

            public override GameVersion GameVersion => GameVersion.TMF;

        }

        [Chunk(0x3F001003)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk3F001003 : Chunk3F001001
        {
            public override uint Id => 0x3F001003;

            public override GameVersion GameVersion => GameVersion.TMF;

        }

        public sealed partial class SChallengeCardEventIds : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private Ident[]? u03;
            public Ident[]? U03 { get => u03; set => u03 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.Id(ref u02);
                rw.ArrayIdent(ref u03!);
            }
        }

        public sealed partial class BotPath : IReadableWritable
        {

            private int clan;
            public int Clan { get => clan; set => clan = value; }

            private List<Vec3>? path;
            public List<Vec3>? Path { get => path; set => path = value; }

            private bool isFlying;
            public bool IsFlying { get => isFlying; set => isFlying = value; }

            private CGameWaypointSpecialProperty? waypointSpecialProperty;
            public CGameWaypointSpecialProperty? WaypointSpecialProperty { get => waypointSpecialProperty; set => waypointSpecialProperty = value; }

            private bool isAutonomous;
            public bool IsAutonomous { get => isAutonomous; set => isAutonomous = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref clan);
                rw.List<Vec3>(ref path!);
                rw.Boolean(ref isFlying);
                rw.NodeRef<CGameWaypointSpecialProperty>(ref waypointSpecialProperty);
                rw.Boolean(ref isAutonomous);
            }
        }

        public sealed partial class SBakedClipsAdditionalData : IReadable, IWritable
        {
            public Ident? Clip1 { get; set; }
            public Ident? Clip2 { get; set; }
            public Ident? Clip3 { get; set; }
            public Ident? Clip4 { get; set; }
            public Int3 Coord { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                Clip1 = r.ReadIdent();
                Clip2 = r.ReadIdent();
                Clip3 = r.ReadIdent();
                Clip4 = r.ReadIdent();
                Coord = r.ReadInt3();
            }

            public void Write(GbxWriter w, int v = 0)
            {
                w.Write(Clip1);
                w.Write(Clip2);
                w.Write(Clip3);
                w.Write(Clip4);
                w.Write(Coord);
            }
        }

        public enum PlayMode
        {
            Race,
            Platform,
            Puzzle,
            Crazy,
            Shortcut,
            Stunts,
            Script,
        }

        public enum MapKind
        {
            EndMarker,
            Campaign,
            Puzzle,
            Retro,
            TimeAttack,
            Rounds,
            InProgress,
            Campaign_7,
            Multi,
            Solo,
            Site,
            SoloNadeo,
            MultiNadeo,
        }

        public enum EditorMode
        {
            Advanced,
            Simple,
            HasGhostBlocks,
            Gamepad = 4,
        }

        public enum PaletteColor
        {
            Classic,
            Stunt,
            Red,
            Orange,
            Yellow,
            Lime,
            Green,
            Cyan,
            Blue,
            Purple,
            Pink,
            White,
            Black,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0304300D => new Chunk0304300D(),
            0x0304300F => new Chunk0304300F(),
            0x03043011 => new Chunk03043011(),
            0x03043012 => new Chunk03043012(),
            0x03043013 => new Chunk03043013(),
            0x03043014 => new Chunk03043014(),
            0x03043016 => new Chunk03043016(),
            0x03043017 => new Chunk03043017(),
            0x03043018 => new Chunk03043018(),
            0x03043019 => new Chunk03043019(),
            0x0304301A => new Chunk0304301A(),
            0x0304301B => new Chunk0304301B(),
            0x0304301C => new Chunk0304301C(),
            0x0304301D => new Chunk0304301D(),
            0x0304301F => new Chunk0304301F(),
            0x03043020 => new Chunk03043020(),
            0x03043021 => new Chunk03043021(),
            0x03043022 => new Chunk03043022(),
            0x03043023 => new Chunk03043023(),
            0x03043024 => new Chunk03043024(),
            0x03043025 => new Chunk03043025(),
            0x03043026 => new Chunk03043026(),
            0x03043027 => new Chunk03043027(),
            0x03043028 => new Chunk03043028(),
            0x03043029 => new Chunk03043029(),
            0x0304302A => new Chunk0304302A(),
            0x0304302D => new Chunk0304302D(),
            0x03043034 => new Chunk03043034(),
            0x03043036 => new Chunk03043036(),
            0x03043038 => new Chunk03043038(),
            0x0304303A => new Chunk0304303A(),
            0x0304303D => new Chunk0304303D(),
            0x0304303E => new Chunk0304303E(),
            0x03043040 => new Chunk03043040(),
            0x03043041 => new Chunk03043041(),
            0x03043042 => new Chunk03043042(),
            0x03043043 => new Chunk03043043(),
            0x03043044 => new Chunk03043044(),
            0x03043047 => new Chunk03043047(),
            0x03043048 => new Chunk03043048(),
            0x03043049 => new Chunk03043049(),
            0x0304304B => new Chunk0304304B(),
            0x0304304D => new Chunk0304304D(),
            0x0304304E => new Chunk0304304E(),
            0x0304304F => new Chunk0304304F(),
            0x03043050 => new Chunk03043050(),
            0x03043051 => new Chunk03043051(),
            0x03043052 => new Chunk03043052(),
            0x03043053 => new Chunk03043053(),
            0x03043054 => new Chunk03043054(),
            0x03043055 => new Chunk03043055(),
            0x03043056 => new Chunk03043056(),
            0x03043057 => new Chunk03043057(),
            0x03043058 => new Chunk03043058(),
            0x03043059 => new Chunk03043059(),
            0x0304305A => new Chunk0304305A(),
            0x0304305B => new Chunk0304305B(),
            0x0304305C => new Chunk0304305C(),
            0x0304305D => new Chunk0304305D(),
            0x0304305E => new Chunk0304305E(),
            0x0304305F => new Chunk0304305F(),
            0x03043060 => new Chunk03043060(),
            0x03043061 => new Chunk03043061(),
            0x03043062 => new Chunk03043062(),
            0x03043063 => new Chunk03043063(),
            0x03043064 => new Chunk03043064(),
            0x03043065 => new Chunk03043065(),
            0x03043067 => new Chunk03043067(),
            0x03043068 => new Chunk03043068(),
            0x03043069 => new Chunk03043069(),
            0x0304306B => new Chunk0304306B(),
            0x0304306C => new Chunk0304306C(),
            0x3F001000 => new Chunk3F001000(),
            0x3F001001 => new Chunk3F001001(),
            0x3F001002 => new Chunk3F001002(),
            0x3F001003 => new Chunk3F001003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03196000)]
    public partial class CGameCtnMediaBlockObject : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x03196000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk03196000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk03196000>]
        public TimeSingle End { get => end; set => end = value; }

        private AnchoredObjectInfo[]? anchoredObjectInfos;
        [AppliedWithChunk<Chunk03196000>]
        public AnchoredObjectInfo[]? AnchoredObjectInfos { get => anchoredObjectInfos; set => anchoredObjectInfos = value; }

        private CGameReplayObjectVisData? visData;
        [AppliedWithChunk<Chunk03196000>]
        public CGameReplayObjectVisData? VisData { get => visData; set => visData = value; }

        [Chunk(0x03196000)]
        public partial class Chunk03196000 : Chunk<CGameCtnMediaBlockObject>, IVersionable
        {
            public override uint Id => 0x03196000;

            public int Version { get; set; } = 1;


            public override void ReadWrite(CGameCtnMediaBlockObject n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                if (Version == 0)
                {
                    rw.ArrayReadableWritable<AnchoredObjectInfo>(ref n.anchoredObjectInfos!);
                }
                if (Version >= 1)
                {
                    rw.NodeRef<CGameReplayObjectVisData>(ref n.visData);
                }
            }
        }

        public sealed partial class AnchoredObjectInfo : IReadableWritable
        {

            private bool u01;
            public bool U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private float u03;
            public float U03 { get => u03; set => u03 = value; }

            private float u04;
            public float U04 { get => u04; set => u04 = value; }

            private float u05;
            public float U05 { get => u05; set => u05 = value; }

            private int u06;
            public int U06 { get => u06; set => u06 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Boolean(ref u01);
                rw.Int32(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
                rw.Int32(ref u06);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03196000 => new Chunk03196000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0315C000)]
    public partial class CGameCtnBlockInfoVariantGround : CGameCtnBlockInfoVariant, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0315C000;

        private CGameCtnAutoTerrain[]? autoTerrains;
        [AppliedWithChunk<Chunk0315C001>]
        public CGameCtnAutoTerrain[]? AutoTerrains { get => autoTerrains; set => autoTerrains = value; }

        private int autoTerrainHeightOffset;
        [AppliedWithChunk<Chunk0315C001>]
        public int AutoTerrainHeightOffset { get => autoTerrainHeightOffset; set => autoTerrainHeightOffset = value; }

        private EAutoTerrainPlaceType autoTerrainPlaceType;
        [AppliedWithChunk<Chunk0315C001>]
        public EAutoTerrainPlaceType AutoTerrainPlaceType { get => autoTerrainPlaceType; set => autoTerrainPlaceType = value; }

        [Chunk(0x0315C001)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 0, 2)]
        public partial class Chunk0315C001 : Chunk<CGameCtnBlockInfoVariantGround>, IVersionable
        {
            public override uint Id => 0x0315C001;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnBlockInfoVariantGround n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayNodeRef_deprec<CGameCtnAutoTerrain>(ref n.autoTerrains!);
                rw.Int32(ref n.autoTerrainHeightOffset);
                rw.EnumInt32<EAutoTerrainPlaceType>(ref n.autoTerrainPlaceType);
            }
        }

        public enum EAutoTerrainPlaceType
        {
            Auto,
            Force,
            DoNotPlace,
            DoNotDestroy,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0315C001 => new Chunk0315C001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0305D000)]
    public partial class CGameCtnZoneFlat : CGameCtnZone, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0305D000;

        private CGameCtnBlockInfoFlat? blockInfoFlat;
        [AppliedWithChunk<Chunk0305D001>]
        public CGameCtnBlockInfoFlat? BlockInfoFlat { get => blockInfoFlatFile?.GetNode(ref blockInfoFlat) ?? blockInfoFlat; set => blockInfoFlat = value; }
        private Components.GbxRefTableFile? blockInfoFlatFile;
        public Components.GbxRefTableFile? BlockInfoFlatFile { get => blockInfoFlatFile; set => blockInfoFlatFile = value; }
        public CGameCtnBlockInfoFlat? GetBlockInfoFlat(GbxReadSettings settings = default, bool exceptions = false) => blockInfoFlatFile?.GetNode(ref blockInfoFlat, settings, exceptions) ?? blockInfoFlat;

        private CGameCtnBlockInfoClip? blockInfoClip;
        [AppliedWithChunk<Chunk0305D001>]
        public CGameCtnBlockInfoClip? BlockInfoClip { get => blockInfoClipFile?.GetNode(ref blockInfoClip) ?? blockInfoClip; set => blockInfoClip = value; }
        private Components.GbxRefTableFile? blockInfoClipFile;
        public Components.GbxRefTableFile? BlockInfoClipFile { get => blockInfoClipFile; set => blockInfoClipFile = value; }
        public CGameCtnBlockInfoClip? GetBlockInfoClip(GbxReadSettings settings = default, bool exceptions = false) => blockInfoClipFile?.GetNode(ref blockInfoClip, settings, exceptions) ?? blockInfoClip;

        private CGameCtnBlockInfoRoad? blockInfoRoad;
        [AppliedWithChunk<Chunk0305D001>]
        public CGameCtnBlockInfoRoad? BlockInfoRoad { get => blockInfoRoadFile?.GetNode(ref blockInfoRoad) ?? blockInfoRoad; set => blockInfoRoad = value; }
        private Components.GbxRefTableFile? blockInfoRoadFile;
        public Components.GbxRefTableFile? BlockInfoRoadFile { get => blockInfoRoadFile; set => blockInfoRoadFile = value; }
        public CGameCtnBlockInfoRoad? GetBlockInfoRoad(GbxReadSettings settings = default, bool exceptions = false) => blockInfoRoadFile?.GetNode(ref blockInfoRoad, settings, exceptions) ?? blockInfoRoad;

        private CGameCtnBlockInfoPylon? blockInfoPylon;
        [AppliedWithChunk<Chunk0305D001>]
        public CGameCtnBlockInfoPylon? BlockInfoPylon { get => blockInfoPylonFile?.GetNode(ref blockInfoPylon) ?? blockInfoPylon; set => blockInfoPylon = value; }
        private Components.GbxRefTableFile? blockInfoPylonFile;
        public Components.GbxRefTableFile? BlockInfoPylonFile { get => blockInfoPylonFile; set => blockInfoPylonFile = value; }
        public CGameCtnBlockInfoPylon? GetBlockInfoPylon(GbxReadSettings settings = default, bool exceptions = false) => blockInfoPylonFile?.GetNode(ref blockInfoPylon, settings, exceptions) ?? blockInfoPylon;

        private bool groundOnly;
        [AppliedWithChunk<Chunk0305D002>]
        public bool GroundOnly { get => groundOnly; set => groundOnly = value; }

        private bool autoSimplifyGenealogy;
        [AppliedWithChunk<Chunk0305D003>]
        public bool AutoSimplifyGenealogy { get => autoSimplifyGenealogy; set => autoSimplifyGenealogy = value; }

        [Chunk(0x0305D001)]
        public partial class Chunk0305D001 : Chunk<CGameCtnZoneFlat>
        {
            public override uint Id => 0x0305D001;


            public override void ReadWrite(CGameCtnZoneFlat n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnBlockInfoFlat>(ref n.blockInfoFlat, ref n.blockInfoFlatFile);
                rw.NodeRef<CGameCtnBlockInfoClip>(ref n.blockInfoClip, ref n.blockInfoClipFile);
                rw.NodeRef<CGameCtnBlockInfoRoad>(ref n.blockInfoRoad, ref n.blockInfoRoadFile);
                rw.NodeRef<CGameCtnBlockInfoPylon>(ref n.blockInfoPylon, ref n.blockInfoPylonFile);
            }
        }

        [Chunk(0x0305D002)]
        public partial class Chunk0305D002 : SkippableChunk<CGameCtnZoneFlat>
        {
            public override uint Id => 0x0305D002;

            public int U01;
            public bool U02;

            public override void ReadWrite(CGameCtnZoneFlat n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Boolean(ref n.groundOnly);
                rw.Boolean(ref U02);
            }
        }

        [Chunk(0x0305D003)]
        public partial class Chunk0305D003 : SkippableChunk<CGameCtnZoneFlat>
        {
            public override uint Id => 0x0305D003;


            public override void ReadWrite(CGameCtnZoneFlat n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.autoSimplifyGenealogy);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0305D001 => new Chunk0305D001(),
            0x0305D002 => new Chunk0305D002(),
            0x0305D003 => new Chunk0305D003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03072000)]
    public partial class CGameControlCameraTarget : CGameControlCamera, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03072000;

        private Iso4 location;
        [AppliedWithChunk<Chunk03072001>]
        public Iso4 Location { get => location; set => location = value; }

        private bool isUpLinked;
        [AppliedWithChunk<Chunk03072001>]
        public bool IsUpLinked { get => isUpLinked; set => isUpLinked = value; }

        private bool interpolate;
        [AppliedWithChunk<Chunk03072001>]
        public bool Interpolate { get => interpolate; set => interpolate = value; }

        private float lookAtFactor;
        [AppliedWithChunk<Chunk03072001>]
        public float LookAtFactor { get => lookAtFactor; set => lookAtFactor = value; }

        private bool canUseRelativeTargetLocation;
        [AppliedWithChunk<Chunk03072002>]
        public bool CanUseRelativeTargetLocation { get => canUseRelativeTargetLocation; set => canUseRelativeTargetLocation = value; }

        [Chunk(0x03072001)]
        public partial class Chunk03072001 : Chunk<CGameControlCameraTarget>
        {
            public override uint Id => 0x03072001;


            public override void ReadWrite(CGameControlCameraTarget n, GbxReaderWriter rw)
            {
                rw.Iso4(ref n.location);
                rw.Boolean(ref n.isUpLinked);
                rw.Boolean(ref n.interpolate);
                rw.Single(ref n.lookAtFactor);
            }
        }

        [Chunk(0x03072002)]
        public partial class Chunk03072002 : Chunk<CGameControlCameraTarget>
        {
            public override uint Id => 0x03072002;


            public override void ReadWrite(CGameControlCameraTarget n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.canUseRelativeTargetLocation);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03072001 => new Chunk03072001(),
            0x03072002 => new Chunk03072002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03186000)]
    public partial class CGameCtnMediaBlockColorGrading : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03186000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private PackDesc? image;
        [AppliedWithChunk<Chunk03186000>]
        public PackDesc? Image { get => image; set => image = value; }

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03186001>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x03186000)]
        public partial class Chunk03186000 : Chunk<CGameCtnMediaBlockColorGrading>
        {
            public override uint Id => 0x03186000;


            public override void ReadWrite(CGameCtnMediaBlockColorGrading n, GbxReaderWriter rw)
            {
                rw.PackDesc(ref n.image);
            }
        }

        [Chunk(0x03186001)]
        public partial class Chunk03186001 : Chunk<CGameCtnMediaBlockColorGrading>
        {
            public override uint Id => 0x03186001;


            public override void ReadWrite(CGameCtnMediaBlockColorGrading n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float intensity;
            public float Intensity { get => intensity; set => intensity = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref intensity);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03186000 => new Chunk03186000(),
            0x03186001 => new Chunk03186001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x032E3000)]
    public partial class CGameSlotVis : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x032E3000;
    }

    [Class(0x03029000)]
    public partial class CGameCtnMediaBlockTriangles : CGameCtnMediaBlock, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03029000;

        [Chunk(0x03029001)]
        public partial class Chunk03029001 : Chunk<CGameCtnMediaBlockTriangles>
        {
            public override uint Id => 0x03029001;

        }

        [Chunk(0x03029002)]
        public partial class Chunk03029002 : SkippableChunk<CGameCtnMediaBlockTriangles>
        {
            public override uint Id => 0x03029002;

            public int U01;

            public override void ReadWrite(CGameCtnMediaBlockTriangles n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03029001 => new Chunk03029001(),
            0x03029002 => new Chunk03029002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x030A2000)]
    public partial class CGameCtnMediaBlockCameraCustom : CGameCtnMediaBlockCamera, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x030A2000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk030A2001>]
        [AppliedWithChunk<Chunk030A2002>]
        [AppliedWithChunk<Chunk030A2005>]
        [AppliedWithChunk<Chunk030A2006>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x030A2001)]
        public partial class Chunk030A2001 : Chunk<CGameCtnMediaBlockCameraCustom>
        {
            public override uint Id => 0x030A2001;


            public override void ReadWrite(CGameCtnMediaBlockCameraCustom n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 1);
            }
        }

        [Chunk(0x030A2002)]
        public partial class Chunk030A2002 : Chunk<CGameCtnMediaBlockCameraCustom>
        {
            public override uint Id => 0x030A2002;


            public override void ReadWrite(CGameCtnMediaBlockCameraCustom n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 2);
            }
        }

        [Chunk(0x030A2005, "TMUF")]
        public partial class Chunk030A2005 : Chunk<CGameCtnMediaBlockCameraCustom>
        {
            public override uint Id => 0x030A2005;


            public override void ReadWrite(CGameCtnMediaBlockCameraCustom n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!, version: 5);
            }
        }

        [Chunk(0x030A2006, "ManiaPlanet")]
        public partial class Chunk030A2006 : Chunk<CGameCtnMediaBlockCameraCustom>, IVersionable
        {
            public override uint Id => 0x030A2006;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockCameraCustom n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<Key>(ref n.keys!, version: 6 + Version);
            }
        }

        public sealed partial class InterpVal : IReadableWritable
        {

            private Vec3 position;
            public Vec3 Position { get => position; set => position = value; }

            private Vec3? pitchYawRoll;
            public Vec3? PitchYawRoll { get => pitchYawRoll; set => pitchYawRoll = value; }

            private int? u01;
            public int? U01 { get => u01; set => u01 = value; }

            private float? fov;
            public float? Fov { get => fov; set => fov = value; }

            private Vec3? targetPosition;
            public Vec3? TargetPosition { get => targetPosition; set => targetPosition = value; }

            private float? nearZ;
            public float? NearZ { get => nearZ; set => nearZ = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Vec3(ref position);
                if (v <= 5)
                {
                    return;
                }
                rw.Vec3(ref pitchYawRoll);
                if (v >= 10)
                {
                    rw.Int32(ref u01);
                }
                rw.Single(ref fov);
                rw.Vec3(ref targetPosition);
                if (v >= 7)
                {
                    rw.Single(ref nearZ);
                }
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private Interpolation interpolation;
            public Interpolation Interpolation { get => interpolation; set => interpolation = value; }

            private int? u01;
            public int? U01 { get => u01; set => u01 = value; }

            private int? u02;
            public int? U02 { get => u02; set => u02 = value; }

            private Vec3 position;
            public Vec3 Position { get => position; set => position = value; }

            private Vec3 pitchYawRoll;
            public Vec3 PitchYawRoll { get => pitchYawRoll; set => pitchYawRoll = value; }

            private float fov;
            public float Fov { get => fov; set => fov = value; }

            private bool anchorRot;
            public bool AnchorRot { get => anchorRot; set => anchorRot = value; }

            private int anchor;
            public int Anchor { get => anchor; set => anchor = value; }

            private bool anchorVis;
            public bool AnchorVis { get => anchorVis; set => anchorVis = value; }

            private int target;
            public int Target { get => target; set => target = value; }

            private Vec3 targetPosition;
            public Vec3 TargetPosition { get => targetPosition; set => targetPosition = value; }

            private float? u03;
            public float? U03 { get => u03; set => u03 = value; }

            private float? u04;
            public float? U04 { get => u04; set => u04 = value; }

            private InterpVal? leftTangent;
            public InterpVal? LeftTangent { get => leftTangent; set => leftTangent = value; }

            private InterpVal? rightTangent;
            public InterpVal? RightTangent { get => rightTangent; set => rightTangent = value; }

            private float? u05;
            public float? U05 { get => u05; set => u05 = value; }

            private Quat? u06;
            public Quat? U06 { get => u06; set => u06 = value; }

            private float? nearZ;
            public float? NearZ { get => nearZ; set => nearZ = value; }

            private int? u07;
            public int? U07 { get => u07; set => u07 = value; }

            private int? u08;
            public int? U08 { get => u08; set => u08 = value; }

            private int? u09;
            public int? U09 { get => u09; set => u09 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.EnumInt32<Interpolation>(ref interpolation);
                if (v <= 5)
                {
                    rw.Int32(ref u01);
                    rw.Int32(ref u02);
                    rw.Vec3(ref position);
                    rw.Vec3(ref pitchYawRoll); // Pitch, yaw and roll in radians.
                    rw.Single(ref fov);
                }
                rw.Boolean(ref anchorRot);
                rw.Int32(ref anchor); // -1, entity number (SGameClipEntityId) or Id if 0x004
                rw.Boolean(ref anchorVis);
                rw.Int32(ref target); // -1, entity number (SGameClipEntityId) or Id if 0x004
                if (v <= 5)
                {
                    rw.Vec3(ref targetPosition);
                    if (v == 1)
                    {
                        rw.Single(ref u03); // 60
                        rw.Single(ref u04); // 30
                        return;
                    }
                    rw.ReadableWritable<InterpVal>(ref leftTangent, version: v);
                    rw.ReadableWritable<InterpVal>(ref rightTangent, version: v);
                    if (v == 3)
                    {
                        rw.Single(ref u05);
                        rw.Quat(ref u06);
                    }
                }
                if (v >= 6)
                {
                    rw.Vec3(ref position);
                    rw.Vec3(ref pitchYawRoll);
                    rw.Single(ref fov);
                    rw.Vec3(ref targetPosition);
                    if (v >= 7)
                    {
                        rw.Single(ref nearZ);
                    }
                    rw.ReadableWritable<InterpVal>(ref leftTangent, version: v);
                    rw.ReadableWritable<InterpVal>(ref rightTangent, version: v);
                    if (v == 8)
                    {
                        rw.Int32(ref u07);
                        rw.Int32(ref u08);
                    }
                    if (v >= 10)
                    {
                        rw.Int32(ref u09);
                    }
                }
            }
        }

        public enum Interpolation
        {
            None,
            Hermite,
            Linear,
            FixedTangent,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030A2001 => new Chunk030A2001(),
            0x030A2002 => new Chunk030A2002(),
            0x030A2005 => new Chunk030A2005(),
            0x030A2006 => new Chunk030A2006(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x032CB000)]
    public partial class CGameArenaPlayer : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x032CB000;
    }

    [Class(0x030EB000)]
    public partial class CGameCtnMediaBlockSpectators : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x030EB000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk030EB000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x030EB000)]
        public partial class Chunk030EB000 : Chunk<CGameCtnMediaBlockSpectators>, IVersionable
        {
            public override uint Id => 0x030EB000;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockSpectators n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float spectators;
            public float Spectators { get => spectators; set => spectators = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref spectators);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030EB000 => new Chunk030EB000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0311D000)]
    public partial class CGameCtnZoneGenealogy : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0311D000;

        private int currentIndex;
        [AppliedWithChunk<Chunk0311D001>]
        [AppliedWithChunk<Chunk0311D002>]
        public int CurrentIndex { get => currentIndex; set => currentIndex = value; }

        private Direction dir;
        [AppliedWithChunk<Chunk0311D001>]
        [AppliedWithChunk<Chunk0311D002>]
        public Direction Dir { get => dir; set => dir = value; }

        private string[]? zoneIds;
        [AppliedWithChunk<Chunk0311D002>]
        public string[]? ZoneIds { get => zoneIds; set => zoneIds = value; }

        private string? currentZoneId;
        [AppliedWithChunk<Chunk0311D002>]
        public string? CurrentZoneId { get => currentZoneId; set => currentZoneId = value; }

        [Chunk(0x0311D001)]
        public partial class Chunk0311D001 : Chunk<CGameCtnZoneGenealogy>
        {
            public override uint Id => 0x0311D001;


            public override void ReadWrite(CGameCtnZoneGenealogy n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.currentIndex);
                rw.EnumInt32<Direction>(ref n.dir);
            }
        }

        [Chunk(0x0311D002)]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0311D002 : Chunk<CGameCtnZoneGenealogy>
        {
            public override uint Id => 0x0311D002;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnZoneGenealogy n, GbxReaderWriter rw)
            {
                rw.ArrayId(ref n.zoneIds!);
                rw.Int32(ref n.currentIndex);
                rw.EnumInt32<Direction>(ref n.dir);
                rw.Id(ref n.currentZoneId);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0311D001 => new Chunk0311D001(),
            0x0311D002 => new Chunk0311D002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0308D000)]
    public partial class CGamePlayerScore : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0308D000;

        private string? playerName;
        [AppliedWithChunk<Chunk0308D003>]
        [AppliedWithChunk<Chunk0308D004>]
        public string? PlayerName { get => playerName; set => playerName = value; }

        private string? nickName;
        [AppliedWithChunk<Chunk0308D003>]
        [AppliedWithChunk<Chunk0308D004>]
        public string? NickName { get => nickName; set => nickName = value; }

        private int scoresVersion;
        [AppliedWithChunk<Chunk0308D003>]
        [AppliedWithChunk<Chunk0308D004>]
        public int ScoresVersion { get => scoresVersion; set => scoresVersion = value; }

        private Score[]? scores;
        [AppliedWithChunk<Chunk0308D003>]
        [AppliedWithChunk<Chunk0308D004>]
        public Score[]? Scores { get => scores; set => scores = value; }

        private int survivalScoresVersion;
        [AppliedWithChunk<Chunk0308D006>]
        public int SurvivalScoresVersion { get => survivalScoresVersion; set => survivalScoresVersion = value; }

        private SurvivalScore[]? survivalScores;
        [AppliedWithChunk<Chunk0308D006>]
        public SurvivalScore[]? SurvivalScores { get => survivalScores; set => survivalScores = value; }

        private CGamePlayerOfficialScores? playerOfficialScores;
        [AppliedWithChunk<Chunk0308D00F>]
        public CGamePlayerOfficialScores? PlayerOfficialScores { get => playerOfficialScores; set => playerOfficialScores = value; }

        private TrainingMedalsScore[]? trainingMedalsScores;
        [AppliedWithChunk<Chunk0308D00F>]
        public TrainingMedalsScore[]? TrainingMedalsScores { get => trainingMedalsScores; set => trainingMedalsScores = value; }

        private CGameCampaignPlayerScores[]? campaignPlayerScores;
        [AppliedWithChunk<Chunk0308D00F>]
        public CGameCampaignPlayerScores[]? CampaignPlayerScores { get => campaignPlayerScores; set => campaignPlayerScores = value; }

        private CampaignRecordsState[]? campaignRecordsStates;
        [AppliedWithChunk<Chunk0308D010>]
        public CampaignRecordsState[]? CampaignRecordsStates { get => campaignRecordsStates; set => campaignRecordsStates = value; }

        private LadderMatchResult[]? ladderMatchResults;
        [AppliedWithChunk<Chunk0308D012>]
        public LadderMatchResult[]? LadderMatchResults { get => ladderMatchResults; set => ladderMatchResults = value; }

        [Chunk(0x0308D003)]
        public partial class Chunk0308D003 : Chunk<CGamePlayerScore>
        {
            public override uint Id => 0x0308D003;

            public string? U01;

            public override void ReadWrite(CGamePlayerScore n, GbxReaderWriter rw)
            {
                rw.String(ref n.playerName);
                rw.String(ref n.nickName);
                rw.Id(ref U01);
                rw.Int32(ref n.scoresVersion);
                rw.ArrayReadableWritable<Score>(ref n.scores!, version: n.ScoresVersion);
            }
        }

        [Chunk(0x0308D004)]
        public partial class Chunk0308D004 : Chunk<CGamePlayerScore>
        {
            public override uint Id => 0x0308D004;

            public string? U01;

            public override void ReadWrite(CGamePlayerScore n, GbxReaderWriter rw)
            {
                rw.String(ref n.playerName);
                rw.String(ref n.nickName);
                rw.Id(ref U01);
                rw.Int32(ref n.scoresVersion);
                rw.ArrayReadableWritable<Score>(ref n.scores!, version: n.ScoresVersion);
            }
        }

        [Chunk(0x0308D006)]
        public partial class Chunk0308D006 : Chunk<CGamePlayerScore>
        {
            public override uint Id => 0x0308D006;


            public override void ReadWrite(CGamePlayerScore n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.survivalScoresVersion);
                rw.ArrayReadableWritable<SurvivalScore>(ref n.survivalScores!, version: n.SurvivalScoresVersion);
            }
        }

        [Chunk(0x0308D00F)]
        public partial class Chunk0308D00F : Chunk<CGamePlayerScore>
        {
            public override uint Id => 0x0308D00F;


            public override void ReadWrite(CGamePlayerScore n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGamePlayerOfficialScores>(ref n.playerOfficialScores);
                rw.ArrayReadableWritable<TrainingMedalsScore>(ref n.trainingMedalsScores!);
                rw.ArrayNodeRef_deprec<CGameCampaignPlayerScores>(ref n.campaignPlayerScores!);
            }
        }

        [Chunk(0x0308D010)]
        public partial class Chunk0308D010 : Chunk<CGamePlayerScore>
        {
            public override uint Id => 0x0308D010;

            public byte U01;

            public override void ReadWrite(CGamePlayerScore n, GbxReaderWriter rw)
            {
                rw.Byte(ref U01);
                rw.ArrayReadableWritable<CampaignRecordsState>(ref n.campaignRecordsStates!);
            }
        }

        [Chunk(0x0308D011)]
        public partial class Chunk0308D011 : Chunk<CGamePlayerScore>
        {
            public override uint Id => 0x0308D011;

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
            public int U15;
            public int U16;
            public int U17;
            public int U18;
            public int U19;
            public int U20;
            public int U21;
            public int U22;
            public int U23;
            public int U24;
            public int U25;
            public int U26;
            public int U27;
            public int U28;
            public int U29;
            public int U30;
            public int U31;
            public int U32;
            public int U33;
            public int U34;

            public override void ReadWrite(CGamePlayerScore n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
                rw.Int32(ref U07);
                rw.Int32(ref U08);
                rw.Int32(ref U09);
                rw.Int32(ref U10);
                rw.Int32(ref U11);
                rw.Int32(ref U12);
                rw.Int32(ref U13);
                rw.Int32(ref U14);
                rw.Int32(ref U15);
                rw.Int32(ref U16);
                rw.Int32(ref U17);
                rw.Int32(ref U18);
                rw.Int32(ref U19);
                rw.Int32(ref U20);
                rw.Int32(ref U21);
                rw.Int32(ref U22);
                rw.Int32(ref U23);
                rw.Int32(ref U24);
                rw.Int32(ref U25);
                rw.Int32(ref U26);
                rw.Int32(ref U27);
                rw.Int32(ref U28);
                rw.Int32(ref U29);
                rw.Int32(ref U30);
                rw.Int32(ref U31);
                rw.Int32(ref U32);
                rw.Int32(ref U33);
                rw.Int32(ref U34);
            }
        }

        [Chunk(0x0308D012)]
        public partial class Chunk0308D012 : Chunk<CGamePlayerScore>
        {
            public override uint Id => 0x0308D012;


            public override void ReadWrite(CGamePlayerScore n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<LadderMatchResult>(ref n.ladderMatchResults!);
            }
        }

        public sealed partial class TrainingMedalsScore : IReadableWritable
        {

            private string? campaignId;
            public string? CampaignId { get => campaignId; set => campaignId = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private CGamePlayerOfficialScores? score;
            public CGamePlayerOfficialScores? Score { get => score; set => score = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref campaignId);
                rw.Int32(ref u01);
                rw.NodeRef<CGamePlayerOfficialScores>(ref score);
            }
        }

        public sealed partial class CampaignRecordsState : IReadableWritable
        {

            private string? campaignId;
            public string? CampaignId { get => campaignId; set => campaignId = value; }

            private DateTime? u01;
            public DateTime? U01 { get => u01; set => u01 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref campaignId);
                rw.SystemTime(ref u01);
            }
        }

        public sealed partial class SurvivalScore : IReadableWritable
        {

            private string? mapUid;
            public string? MapUid { get => mapUid; set => mapUid = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private int u04;
            public int U04 { get => u04; set => u04 = value; }

            private int u05 = -1;
            public int U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref mapUid);
                rw.Int32(ref u01);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
                rw.Int32(ref u04);
                if (v >= 2)
                {
                    rw.Int32(ref u05);
                }
            }
        }

        public sealed partial class LadderMatchResult : IReadableWritable
        {

            private DateTime? u01;
            public DateTime? U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private byte u03;
            public byte U03 { get => u03; set => u03 = value; }

            private byte u04;
            public byte U04 { get => u04; set => u04 = value; }

            private byte u05;
            public byte U05 { get => u05; set => u05 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.SystemTime(ref u01);
                rw.Single(ref u02);
                rw.Byte(ref u03);
                rw.Byte(ref u04);
                rw.Byte(ref u05);
            }
        }

        public sealed partial class Score : IReadableWritable
        {

            private Ident? mapInfo;
            public Ident? MapInfo { get => mapInfo; set => mapInfo = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private TimeInt32 personalBest;
            public TimeInt32 PersonalBest { get => personalBest; set => personalBest = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private bool u03;
            public bool U03 { get => u03; set => u03 = value; }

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

            private int u09;
            public int U09 { get => u09; set => u09 = value; }

            private int u10;
            public int U10 { get => u10; set => u10 = value; }

            private int u11;
            public int U11 { get => u11; set => u11 = value; }

            private short u12;
            public short U12 { get => u12; set => u12 = value; }

            private short u13;
            public short U13 { get => u13; set => u13 = value; }

            private int u14;
            public int U14 { get => u14; set => u14 = value; }

            private int u15;
            public int U15 { get => u15; set => u15 = value; }

            private int u16;
            public int U16 { get => u16; set => u16 = value; }

            private DateTime? u17;
            public DateTime? U17 { get => u17; set => u17 = value; }

            private DateTime? u18;
            public DateTime? U18 { get => u18; set => u18 = value; }

            private DeprecatedChallengeLeagueScore[]? deprecatedChallengeLeagueScores;
            public DeprecatedChallengeLeagueScore[]? DeprecatedChallengeLeagueScores { get => deprecatedChallengeLeagueScores; set => deprecatedChallengeLeagueScores = value; }

            private int u19;
            public int U19 { get => u19; set => u19 = value; }

            private int u20;
            public int U20 { get => u20; set => u20 = value; }

            private int u21;
            public int U21 { get => u21; set => u21 = value; }

            private byte u22;
            public byte U22 { get => u22; set => u22 = value; }

            private string? mapName;
            public string? MapName { get => mapName; set => mapName = value; }

            private int u23;
            public int U23 { get => u23; set => u23 = value; }

            private int u24;
            public int U24 { get => u24; set => u24 = value; }

            private int u25;
            public int U25 { get => u25; set => u25 = value; }

            private int u26;
            public int U26 { get => u26; set => u26 = value; }

            private int u27;
            public int U27 { get => u27; set => u27 = value; }

            private int u28;
            public int U28 { get => u28; set => u28 = value; }

            private int u29;
            public int U29 { get => u29; set => u29 = value; }

            private int u30;
            public int U30 { get => u30; set => u30 = value; }

            private int u31;
            public int U31 { get => u31; set => u31 = value; }

            private short u32;
            public short U32 { get => u32; set => u32 = value; }

            private short u33;
            public short U33 { get => u33; set => u33 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Ident(ref mapInfo);
                if (v == 0)
                {
                    rw.Int32(ref u01);
                }
                rw.TimeInt32(ref personalBest);
                if (v <= 4)
                {
                    if (v >= 1)
                    {
                        rw.Int32(ref u02);
                        rw.Boolean(ref u03);
                    }
                    if (v >= 2)
                    {
                        rw.Int32(ref u04);
                        rw.Int32(ref u05);
                        rw.Int32(ref u06);
                    }
                    if (v >= 3)
                    {
                        rw.Int32(ref u07);
                    }
                    if (v == 4)
                    {
                        rw.Int32(ref u08);
                    }
                }
                if (v >= 5)
                {
                    rw.Int32(ref u09);
                    rw.Int32(ref u10);
                    rw.Int32(ref u11);
                    rw.Int16(ref u12);
                    rw.Int16(ref u13);
                }
                if (v >= 6)
                {
                    rw.Int32(ref u14);
                }
                if (v >= 7)
                {
                    rw.Int32(ref u15);
                }
                if (v >= 8)
                {
                    rw.Int32(ref u16);
                }
                if (v >= 9)
                {
                    rw.SystemTime(ref u17);
                    rw.SystemTime(ref u18);
                    if (v <= 15)
                    {
                        rw.ArrayReadableWritable<DeprecatedChallengeLeagueScore>(ref deprecatedChallengeLeagueScores!);
                    }
                }
                if (v >= 10)
                {
                    rw.Int32(ref u19);
                }
                if (v >= 11)
                {
                    rw.Int32(ref u20);
                }
                if (v >= 12)
                {
                    rw.Int32(ref u21);
                }
                if (v >= 13)
                {
                    rw.Byte(ref u22);
                    rw.String(ref mapName);
                }
                if (v >= 14)
                {
                    rw.Int32(ref u23);
                }
                if (v >= 15)
                {
                    rw.Int32(ref u24);
                }
                if (v >= 17)
                {
                    rw.Int32(ref u25);
                    rw.Int32(ref u26);
                    rw.Int32(ref u27);
                    rw.Int32(ref u28);
                }
                if (v >= 18)
                {
                    rw.Int32(ref u29);
                    rw.Int32(ref u30);
                    rw.Int32(ref u31);
                    rw.Int16(ref u32);
                    rw.Int16(ref u33);
                }
            }
        }

        public sealed partial class DeprecatedChallengeLeagueScore : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private CMwNod? u01;
            public CMwNod? U01 { get => u01; set => u01 = value; }

            private CMwNod? u02;
            public CMwNod? U02 { get => u02; set => u02 = value; }

            private CMwNod? u03;
            public CMwNod? U03 { get => u03; set => u03 = value; }

            private CMwNod? u04;
            public CMwNod? U04 { get => u04; set => u04 = value; }

            private CGameHighScore[]? u05;
            public CGameHighScore[]? U05 { get => u05; set => u05 = value; }

            private int u06;
            public int U06 { get => u06; set => u06 = value; }

            private int u07;
            public int U07 { get => u07; set => u07 = value; }

            private string? u08;
            public string? U08 { get => u08; set => u08 = value; }

            private CMwNod[]? u09;
            public CMwNod[]? U09 { get => u09; set => u09 = value; }

            private CGameHighScore[]? u10;
            public CGameHighScore[]? U10 { get => u10; set => u10 = value; }

            private string? u11;
            public string? U11 { get => u11; set => u11 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                if (Version>=5)
                {
                    rw.NodeRef<CMwNod>(ref u01);
                    rw.NodeRef<CMwNod>(ref u02);
                }
                if (Version==4)
                {
                    rw.NodeRef<CMwNod>(ref u03);
                    rw.NodeRef<CMwNod>(ref u04);
                    rw.ArrayNodeRef<CGameHighScore>(ref u05!);
                }
                if (Version<4)
                {
                    rw.Int32(ref u06);
                    rw.Int32(ref u07);
                    rw.String(ref u08);
                    if (Version<2)
                    {
                        rw.ArrayNodeRef<CMwNod>(ref u09!);
                    }
                    if (Version>=2)
                    {
                        rw.ArrayNodeRef<CGameHighScore>(ref u10!);
                    }
                    if (Version>=3)
                    {
                        rw.String(ref u11);
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0308D003 => new Chunk0308D003(),
            0x0308D004 => new Chunk0308D004(),
            0x0308D006 => new Chunk0308D006(),
            0x0308D00F => new Chunk0308D00F(),
            0x0308D010 => new Chunk0308D010(),
            0x0308D011 => new Chunk0308D011(),
            0x0308D012 => new Chunk0308D012(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03024000)]
    public partial class CGameCtnMediaBlock3dStereo : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03024000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03024000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x03024000)]
        public partial class Chunk03024000 : Chunk<CGameCtnMediaBlock3dStereo>
        {
            public override uint Id => 0x03024000;


            public override void ReadWrite(CGameCtnMediaBlock3dStereo n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float upToMax;
            public float UpToMax { get => upToMax; set => upToMax = value; }

            private float screenDist;
            public float ScreenDist { get => screenDist; set => screenDist = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref upToMax);
                rw.Single(ref screenDist);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03024000 => new Chunk03024000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0312F000)]
    public partial class CGamePlayerProfileChunk_InputBindingsConfig : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0312F000;

        [Chunk(0x0312F000)]
        public partial class Chunk0312F000 : SkippableChunk<CGamePlayerProfileChunk_InputBindingsConfig>
        {
            public override uint Id => 0x0312F000;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0312F000 => new Chunk0312F000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03166000)]
    public partial class CGameCtnMediaBlockCameraEffectInertialTracking : CGameCtnMediaBlockCameraEffect, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x03166000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk03166000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk03166000>]
        public TimeSingle End { get => end; set => end = value; }

        private bool tracking;
        [AppliedWithChunk<Chunk03166000>]
        public bool Tracking { get => tracking; set => tracking = value; }

        private bool autoZoom;
        [AppliedWithChunk<Chunk03166000>]
        public bool AutoZoom { get => autoZoom; set => autoZoom = value; }

        private bool autoFocus;
        [AppliedWithChunk<Chunk03166000>]
        public bool AutoFocus { get => autoFocus; set => autoFocus = value; }

        [Chunk(0x03166000)]
        public partial class Chunk03166000 : Chunk<CGameCtnMediaBlockCameraEffectInertialTracking>, IVersionable
        {
            public override uint Id => 0x03166000;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockCameraEffectInertialTracking n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                rw.Boolean(ref n.tracking);
                rw.Boolean(ref n.autoZoom);
                rw.Boolean(ref n.autoFocus);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03166000 => new Chunk03166000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03047000)]
    public partial class CGameHighScore : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03047000;

        [Chunk(0x03047002)]
        public partial class Chunk03047002 : Chunk<CGameHighScore>
        {
            public override uint Id => 0x03047002;

            public int U01;
            public int U02;
            public int U03;
            public string? U04;
            public string? U05;
            public string? U06;

            public override void ReadWrite(CGameHighScore n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.String(ref U04);
                rw.String(ref U05);
                rw.String(ref U06);
            }
        }

        [Chunk(0x03047004)]
        public partial class Chunk03047004 : SkippableChunk<CGameHighScore>
        {
            public override uint Id => 0x03047004;

            public string? U01;
            public string? U02;

            public override void ReadWrite(CGameHighScore n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
                rw.String(ref U02);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03047002 => new Chunk03047002(),
            0x03047004 => new Chunk03047004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x030A5000)]
    public partial class CGameCtnMediaBlockImage : CGameCtnMediaBlock, IClass
    {
        [Hexadecimal] public static new uint Id => 0x030A5000;

        private CControlEffectSimi? effect;
        [AppliedWithChunk<Chunk030A5000>]
        public CControlEffectSimi? Effect { get => effect; set => effect = value; }

        private PackDesc? image;
        [AppliedWithChunk<Chunk030A5000>]
        public PackDesc? Image { get => image; set => image = value; }

        [Chunk(0x030A5000)]
        public partial class Chunk030A5000 : Chunk<CGameCtnMediaBlockImage>
        {
            public override uint Id => 0x030A5000;


            public override void ReadWrite(CGameCtnMediaBlockImage n, GbxReaderWriter rw)
            {
                rw.NodeRef<CControlEffectSimi>(ref n.effect);
                rw.PackDesc(ref n.image);
            }
        }

        [Chunk(0x030A5001)]
        public partial class Chunk030A5001 : Chunk<CGameCtnMediaBlockImage>
        {
            public override uint Id => 0x030A5001;

            public float U01 = 0.2f;

            public override void ReadWrite(CGameCtnMediaBlockImage n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030A5000 => new Chunk030A5000(),
            0x030A5001 => new Chunk030A5001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0304C000)]
    public partial class CGameCtnMediaBlockTriangles3D : CGameCtnMediaBlockTriangles, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0304C000;
    }

    [Class(0x03036000)]
    public partial class CGameCtnBlockUnitInfo : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03036000;

        private int placePylons;
        [AppliedWithChunk<Chunk03036000>]
        public int PlacePylons { get => placePylons; set => placePylons = value; }

        private Int3 relativeOffset;
        [AppliedWithChunk<Chunk03036000>]
        public Int3 RelativeOffset { get => relativeOffset; set => relativeOffset = value; }

        private External<CGameCtnBlockInfoClip>[]? clips;
        [AppliedWithChunk<Chunk03036000>]
        public External<CGameCtnBlockInfoClip>[]? Clips { get => clips; set => clips = value; }

        private string? surface;
        [AppliedWithChunk<Chunk03036001>]
        public string? Surface { get => surface; set => surface = value; }

        private int frontier;
        [AppliedWithChunk<Chunk03036001>]
        public int Frontier { get => frontier; set => frontier = value; }

        private Direction dir;
        [AppliedWithChunk<Chunk03036001>]
        public Direction Dir { get => dir; set => dir = value; }

        private bool underground;
        [AppliedWithChunk<Chunk03036002>]
        public bool Underground { get => underground; set => underground = value; }

        private CGameCtnBlockInfo? replacementBlockInfo;
        [AppliedWithChunk<Chunk03036003>]
        public CGameCtnBlockInfo? ReplacementBlockInfo { get => replacementBlockInfoFile?.GetNode(ref replacementBlockInfo) ?? replacementBlockInfo; set => replacementBlockInfo = value; }
        private Components.GbxRefTableFile? replacementBlockInfoFile;
        public Components.GbxRefTableFile? ReplacementBlockInfoFile { get => replacementBlockInfoFile; set => replacementBlockInfoFile = value; }
        public CGameCtnBlockInfo? GetReplacementBlockInfo(GbxReadSettings settings = default, bool exceptions = false) => replacementBlockInfoFile?.GetNode(ref replacementBlockInfo, settings, exceptions) ?? replacementBlockInfo;

        private string? replacementId;
        [AppliedWithChunk<Chunk03036003>]
        public string? ReplacementId { get => replacementId; set => replacementId = value; }

        private ReplacementDir multiDir;
        [AppliedWithChunk<Chunk03036003>]
        public ReplacementDir MultiDir { get => multiDir; set => multiDir = value; }

        private int acceptPylons;
        [AppliedWithChunk<Chunk03036004>]
        public int AcceptPylons { get => acceptPylons; set => acceptPylons = value; }

        private string? terrainModifierId;
        [AppliedWithChunk<Chunk03036005>]
        public string? TerrainModifierId { get => terrainModifierId; set => terrainModifierId = value; }

        private CGameCtnBlockInfoPylon? pylonNorth;
        [AppliedWithChunk<Chunk03036007>]
        public CGameCtnBlockInfoPylon? PylonNorth { get => pylonNorthFile?.GetNode(ref pylonNorth) ?? pylonNorth; set => pylonNorth = value; }
        private Components.GbxRefTableFile? pylonNorthFile;
        public Components.GbxRefTableFile? PylonNorthFile { get => pylonNorthFile; set => pylonNorthFile = value; }
        public CGameCtnBlockInfoPylon? GetPylonNorth(GbxReadSettings settings = default, bool exceptions = false) => pylonNorthFile?.GetNode(ref pylonNorth, settings, exceptions) ?? pylonNorth;

        private CGameCtnBlockInfoPylon? pylonEast;
        [AppliedWithChunk<Chunk03036007>]
        public CGameCtnBlockInfoPylon? PylonEast { get => pylonEastFile?.GetNode(ref pylonEast) ?? pylonEast; set => pylonEast = value; }
        private Components.GbxRefTableFile? pylonEastFile;
        public Components.GbxRefTableFile? PylonEastFile { get => pylonEastFile; set => pylonEastFile = value; }
        public CGameCtnBlockInfoPylon? GetPylonEast(GbxReadSettings settings = default, bool exceptions = false) => pylonEastFile?.GetNode(ref pylonEast, settings, exceptions) ?? pylonEast;

        private CGameCtnBlockInfoPylon? pylonSouth;
        [AppliedWithChunk<Chunk03036007>]
        public CGameCtnBlockInfoPylon? PylonSouth { get => pylonSouthFile?.GetNode(ref pylonSouth) ?? pylonSouth; set => pylonSouth = value; }
        private Components.GbxRefTableFile? pylonSouthFile;
        public Components.GbxRefTableFile? PylonSouthFile { get => pylonSouthFile; set => pylonSouthFile = value; }
        public CGameCtnBlockInfoPylon? GetPylonSouth(GbxReadSettings settings = default, bool exceptions = false) => pylonSouthFile?.GetNode(ref pylonSouth, settings, exceptions) ?? pylonSouth;

        private CGameCtnBlockInfoPylon? pylonWest;
        [AppliedWithChunk<Chunk03036007>]
        public CGameCtnBlockInfoPylon? PylonWest { get => pylonWestFile?.GetNode(ref pylonWest) ?? pylonWest; set => pylonWest = value; }
        private Components.GbxRefTableFile? pylonWestFile;
        public Components.GbxRefTableFile? PylonWestFile { get => pylonWestFile; set => pylonWestFile = value; }
        public CGameCtnBlockInfoPylon? GetPylonWest(GbxReadSettings settings = default, bool exceptions = false) => pylonWestFile?.GetNode(ref pylonWest, settings, exceptions) ?? pylonWest;

        private CGameCtnBlockInfoClip? bottomClip;
        [AppliedWithChunk<Chunk03036008>]
        [AppliedWithChunk<Chunk0303600B>]
        public CGameCtnBlockInfoClip? BottomClip { get => bottomClipFile?.GetNode(ref bottomClip) ?? bottomClip; set => bottomClip = value; }
        private Components.GbxRefTableFile? bottomClipFile;
        public Components.GbxRefTableFile? BottomClipFile { get => bottomClipFile; set => bottomClipFile = value; }
        public CGameCtnBlockInfoClip? GetBottomClip(GbxReadSettings settings = default, bool exceptions = false) => bottomClipFile?.GetNode(ref bottomClip, settings, exceptions) ?? bottomClip;

        private CGameCtnBlockInfoClip? topClip;
        [AppliedWithChunk<Chunk03036008>]
        [AppliedWithChunk<Chunk0303600B>]
        public CGameCtnBlockInfoClip? TopClip { get => topClipFile?.GetNode(ref topClip) ?? topClip; set => topClip = value; }
        private Components.GbxRefTableFile? topClipFile;
        public Components.GbxRefTableFile? TopClipFile { get => topClipFile; set => topClipFile = value; }
        public CGameCtnBlockInfoClip? GetTopClip(GbxReadSettings settings = default, bool exceptions = false) => topClipFile?.GetNode(ref topClip, settings, exceptions) ?? topClip;

        private Direction? bottomClipDir;
        [AppliedWithChunk<Chunk0303600B>]
        public Direction? BottomClipDir { get => bottomClipDir; set => bottomClipDir = value; }

        private Direction? topClipDir;
        [AppliedWithChunk<Chunk0303600B>]
        public Direction? TopClipDir { get => topClipDir; set => topClipDir = value; }

        [Chunk(0x03036000)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk03036000 : Chunk<CGameCtnBlockUnitInfo>
        {
            public override uint Id => 0x03036000;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;

            public bool U01;
            public bool U02;

            public override void ReadWrite(CGameCtnBlockUnitInfo n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.placePylons);
                rw.Boolean(ref U01); // AcceptPylons? true = 255, false = 0?
                rw.Boolean(ref U02);
                rw.Int3(ref n.relativeOffset);
                rw.ArrayNodeRef<CGameCtnBlockInfoClip>(ref n.clips!); // also called Junctions
            }
        }

        [Chunk(0x03036001)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk03036001 : Chunk<CGameCtnBlockUnitInfo>
        {
            public override uint Id => 0x03036001;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockUnitInfo n, GbxReaderWriter rw)
            {
                rw.Id(ref n.surface);
                rw.Int32(ref n.frontier);
                rw.EnumInt32<Direction>(ref n.dir);
            }
        }

        [Chunk(0x03036002, "Underground")]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk03036002 : SkippableChunk<CGameCtnBlockUnitInfo>
        {
            public override uint Id => 0x03036002;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockUnitInfo n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.underground);
            }
        }

        [Chunk(0x03036003)]
        [ChunkGameVersion(GameVersion.TMSX | GameVersion.TMF)]
        public partial class Chunk03036003 : Chunk<CGameCtnBlockUnitInfo>
        {
            public override uint Id => 0x03036003;

            public override GameVersion GameVersion => GameVersion.TMSX | GameVersion.TMF;

            public int U01;

            public override void ReadWrite(CGameCtnBlockUnitInfo n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnBlockInfo>(ref n.replacementBlockInfo, ref n.replacementBlockInfoFile);
                rw.Id(ref n.replacementId);
                rw.EnumInt32<ReplacementDir>(ref n.multiDir);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03036004, "AcceptPylons")]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk03036004 : Chunk<CGameCtnBlockUnitInfo>
        {
            public override uint Id => 0x03036004;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockUnitInfo n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.acceptPylons);
            }
        }

        [Chunk(0x03036005, "TerrainModifierId")]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk03036005 : Chunk<CGameCtnBlockUnitInfo>
        {
            public override uint Id => 0x03036005;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockUnitInfo n, GbxReaderWriter rw)
            {
                rw.Id(ref n.terrainModifierId);
            }
        }

        [Chunk(0x03036006)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk03036006 : Chunk<CGameCtnBlockUnitInfo>
        {
            public override uint Id => 0x03036006;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public bool U01;
            public bool U02;
            public int U03;
            public bool U04;
            public int U05;
            public bool U06;
            public int U07;
            public bool U08;
            public int U09;

            public override void ReadWrite(CGameCtnBlockUnitInfo n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
                rw.Int32(ref U03);
                rw.Boolean(ref U04);
                rw.Int32(ref U05);
                rw.Boolean(ref U06);
                rw.Int32(ref U07);
                rw.Boolean(ref U08);
                rw.Int32(ref U09);
            }
        }

        [Chunk(0x03036007)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk03036007 : Chunk<CGameCtnBlockUnitInfo>
        {
            public override uint Id => 0x03036007;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockUnitInfo n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnBlockInfoPylon>(ref n.pylonNorth, ref n.pylonNorthFile);
                rw.NodeRef<CGameCtnBlockInfoPylon>(ref n.pylonEast, ref n.pylonEastFile);
                rw.NodeRef<CGameCtnBlockInfoPylon>(ref n.pylonSouth, ref n.pylonSouthFile);
                rw.NodeRef<CGameCtnBlockInfoPylon>(ref n.pylonWest, ref n.pylonWestFile);
            }
        }

        [Chunk(0x03036008, "bottom+top clip")]
        public partial class Chunk03036008 : Chunk<CGameCtnBlockUnitInfo>
        {
            public override uint Id => 0x03036008;


            public override void ReadWrite(CGameCtnBlockUnitInfo n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnBlockInfoClip>(ref n.bottomClip, ref n.bottomClipFile);
                rw.NodeRef<CGameCtnBlockInfoClip>(ref n.topClip, ref n.topClipFile);
            }
        }

        [Chunk(0x03036009)]
        [ChunkGameVersion(GameVersion.TMT, 0)]
        public partial class Chunk03036009 : Chunk<CGameCtnBlockUnitInfo>, IVersionable
        {
            public override uint Id => 0x03036009;

            public override GameVersion GameVersion => GameVersion.TMT;

            public int Version { get; set; }

            public CMwNod? U01;
            public Components.GbxRefTableFile? U01File;
            public int U02;
            public int U03;
            public byte U04;

            public override void ReadWrite(CGameCtnBlockUnitInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CMwNod>(ref U01, ref U01File); // pillar stuff?
                rw.Int32(ref U02);
                if (Version == 0)
                {
                    rw.Int32(ref U03);
                }
                if (Version == 2)
                {
                    rw.Byte(ref U04);
                }
            }
        }

        [Chunk(0x0303600A)]
        [ChunkGameVersion(GameVersion.TMT, 0)]
        public partial class Chunk0303600A : Chunk<CGameCtnBlockUnitInfo>, IVersionable
        {
            public override uint Id => 0x0303600A;

            public override GameVersion GameVersion => GameVersion.TMT;

            public int Version { get; set; }

            public CMwNod? U01;
            public Components.GbxRefTableFile? U01File;
            public int U02;

            public override void ReadWrite(CGameCtnBlockUnitInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CMwNod>(ref U01, ref U01File); // pillar stuff?
                rw.Int32(ref U02);
            }
        }

        [Chunk(0x0303600B, "bottom+top clip with dir")]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 0, 0)]
        public partial class Chunk0303600B : Chunk<CGameCtnBlockUnitInfo>, IVersionable
        {
            public override uint Id => 0x0303600B;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnBlockUnitInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CGameCtnBlockInfoClip>(ref n.bottomClip, ref n.bottomClipFile);
                rw.NodeRef<CGameCtnBlockInfoClip>(ref n.topClip, ref n.topClipFile);
                rw.EnumInt32<Direction>(ref n.bottomClipDir);
                rw.EnumInt32<Direction>(ref n.topClipDir);
            }
        }

        [Chunk(0x0303600C)]
        public partial class Chunk0303600C : Chunk<CGameCtnBlockUnitInfo>
        {
            public override uint Id => 0x0303600C;

        }

        [Chunk(0x0303600D)]
        public partial class Chunk0303600D : Chunk<CGameCtnBlockUnitInfo>, IVersionable
        {
            public override uint Id => 0x0303600D;

            public int Version { get; set; }

            public byte[]? U01;

            public override void ReadWrite(CGameCtnBlockUnitInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Data(ref U01);
            }
        }

        public enum EFrontier
        {
            DeadEnd,
            Corner,
            Straight,
            TShaped,
            Cross,
        }

        public enum ReplacementDir
        {
            Simple,
            Symetrical,
            All,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03036000 => new Chunk03036000(),
            0x03036001 => new Chunk03036001(),
            0x03036002 => new Chunk03036002(),
            0x03036003 => new Chunk03036003(),
            0x03036004 => new Chunk03036004(),
            0x03036005 => new Chunk03036005(),
            0x03036006 => new Chunk03036006(),
            0x03036007 => new Chunk03036007(),
            0x03036008 => new Chunk03036008(),
            0x03036009 => new Chunk03036009(),
            0x0303600A => new Chunk0303600A(),
            0x0303600B => new Chunk0303600B(),
            0x0303600C => new Chunk0303600C(),
            0x0303600D => new Chunk0303600D(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03262000)]
    public partial class CGameSaveLaunchedCheckpoints : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03262000;

        [Chunk(0x03262000)]
        public partial class Chunk03262000 : Chunk<CGameSaveLaunchedCheckpoints>
        {
            public override uint Id => 0x03262000;

            public override bool Ignore => true;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03262000 => new Chunk03262000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03192000)]
    public partial class CGameCtnBlockInfoMobilLink : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03192000;
    }

    [Class(0x03083000)]
    public partial class CGameCtnMediaBlockFxBloom : CGameCtnMediaBlockFx, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03083000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03083001>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x03083001)]
        public partial class Chunk03083001 : Chunk<CGameCtnMediaBlockFxBloom>
        {
            public override uint Id => 0x03083001;


            public override void ReadWrite(CGameCtnMediaBlockFxBloom n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float intensity;
            public float Intensity { get => intensity; set => intensity = value; }

            private float sensitivity;
            public float Sensitivity { get => sensitivity; set => sensitivity = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref intensity);
                rw.Single(ref sensitivity);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03083001 => new Chunk03083001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0316A000)]
    public partial class CGameCtnMediaBlockCharVis : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x0316A000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk0316A000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk0316A000>]
        public TimeSingle End { get => end; set => end = value; }

        private CPlugDataTape? dataTape;
        [AppliedWithChunk<Chunk0316A000>]
        public CPlugDataTape? DataTape { get => dataTape; set => dataTape = value; }

        [Chunk(0x0316A000)]
        public partial class Chunk0316A000 : Chunk<CGameCtnMediaBlockCharVis>
        {
            public override uint Id => 0x0316A000;


            public override void ReadWrite(CGameCtnMediaBlockCharVis n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                rw.NodeRef<CPlugDataTape>(ref n.dataTape);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0316A000 => new Chunk0316A000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03082000)]
    public partial class CGameCtnMediaBlockFxBlurMotion : CGameCtnMediaBlockFxBlur, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x03082000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk03082000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk03082000>]
        public TimeSingle End { get => end; set => end = value; }

        [Chunk(0x03082000)]
        public partial class Chunk03082000 : Chunk<CGameCtnMediaBlockFxBlurMotion>
        {
            public override uint Id => 0x03082000;


            public override void ReadWrite(CGameCtnMediaBlockFxBlurMotion n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03082000 => new Chunk03082000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0312A000)]
    public partial class CGameCtnMediaBlockManialink : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x0312A000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk0312A001>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk0312A001>]
        public TimeSingle End { get => end; set => end = value; }

        private string? manialinkUrl;
        [AppliedWithChunk<Chunk0312A001>]
        public string? ManialinkUrl { get => manialinkUrl; set => manialinkUrl = value; }

        [Chunk(0x0312A001)]
        public partial class Chunk0312A001 : Chunk<CGameCtnMediaBlockManialink>, IVersionable
        {
            public override uint Id => 0x0312A001;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockManialink n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                rw.String(ref n.manialinkUrl);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0312A001 => new Chunk0312A001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0315B000)]
    public partial class CGameCtnBlockInfoVariant : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0315B000;

        private EMultiDir multiDir;
        [AppliedWithChunk<Chunk0315B002>]
        public EMultiDir MultiDir { get => multiDir; set => multiDir = value; }

        private int symmetricalVariantIndex;
        [AppliedWithChunk<Chunk0315B003>]
        public int SymmetricalVariantIndex { get => symmetricalVariantIndex; set => symmetricalVariantIndex = value; }

        private ECardinalDir cardinalDir;
        [AppliedWithChunk<Chunk0315B003>]
        [AppliedWithChunk<Chunk0315B003>]
        public ECardinalDir CardinalDir { get => cardinalDir; set => cardinalDir = value; }

        private EVariantBaseType variantBaseType;
        [AppliedWithChunk<Chunk0315B003>]
        public EVariantBaseType VariantBaseType { get => variantBaseType; set => variantBaseType = value; }

        private byte noPillarBelowIndex;
        [AppliedWithChunk<Chunk0315B003>]
        public byte NoPillarBelowIndex { get => noPillarBelowIndex; set => noPillarBelowIndex = value; }

        private CMwNod? screenInteractionTriggerSolid;
        [AppliedWithChunk<Chunk0315B006>]
        public CMwNod? ScreenInteractionTriggerSolid { get => screenInteractionTriggerSolidFile?.GetNode(ref screenInteractionTriggerSolid) ?? screenInteractionTriggerSolid; set => screenInteractionTriggerSolid = value; }
        private Components.GbxRefTableFile? screenInteractionTriggerSolidFile;
        public Components.GbxRefTableFile? ScreenInteractionTriggerSolidFile { get => screenInteractionTriggerSolidFile; set => screenInteractionTriggerSolidFile = value; }
        public CMwNod? GetScreenInteractionTriggerSolid(GbxReadSettings settings = default, bool exceptions = false) => screenInteractionTriggerSolidFile?.GetNode(ref screenInteractionTriggerSolid, settings, exceptions) ?? screenInteractionTriggerSolid;

        private CMwNod? waypointTriggerSolid;
        [AppliedWithChunk<Chunk0315B006>]
        public CMwNod? WaypointTriggerSolid { get => waypointTriggerSolidFile?.GetNode(ref waypointTriggerSolid) ?? waypointTriggerSolid; set => waypointTriggerSolid = value; }
        private Components.GbxRefTableFile? waypointTriggerSolidFile;
        public Components.GbxRefTableFile? WaypointTriggerSolidFile { get => waypointTriggerSolidFile; set => waypointTriggerSolidFile = value; }
        public CMwNod? GetWaypointTriggerSolid(GbxReadSettings settings = default, bool exceptions = false) => waypointTriggerSolidFile?.GetNode(ref waypointTriggerSolid, settings, exceptions) ?? waypointTriggerSolid;

        private CGameGateModel? gate;
        [AppliedWithChunk<Chunk0315B006>]
        public CGameGateModel? Gate { get => gateFile?.GetNode(ref gate) ?? gate; set => gate = value; }
        private Components.GbxRefTableFile? gateFile;
        public Components.GbxRefTableFile? GateFile { get => gateFile; set => gateFile = value; }
        public CGameGateModel? GetGate(GbxReadSettings settings = default, bool exceptions = false) => gateFile?.GetNode(ref gate, settings, exceptions) ?? gate;

        private CGameTeleporterModel? teleporter;
        [AppliedWithChunk<Chunk0315B006>]
        public CGameTeleporterModel? Teleporter { get => teleporter; set => teleporter = value; }

        private CGameTurbineModel? turbine;
        [AppliedWithChunk<Chunk0315B006>]
        public CGameTurbineModel? Turbine { get => turbineFile?.GetNode(ref turbine) ?? turbine; set => turbine = value; }
        private Components.GbxRefTableFile? turbineFile;
        public Components.GbxRefTableFile? TurbineFile { get => turbineFile; set => turbineFile = value; }
        public CGameTurbineModel? GetTurbine(GbxReadSettings settings = default, bool exceptions = false) => turbineFile?.GetNode(ref turbine, settings, exceptions) ?? turbine;

        private CPlugFlockModel? flockModel;
        [AppliedWithChunk<Chunk0315B006>]
        public CPlugFlockModel? FlockModel { get => flockModelFile?.GetNode(ref flockModel) ?? flockModel; set => flockModel = value; }
        private Components.GbxRefTableFile? flockModelFile;
        public Components.GbxRefTableFile? FlockModelFile { get => flockModelFile; set => flockModelFile = value; }
        public CPlugFlockModel? GetFlockModel(GbxReadSettings settings = default, bool exceptions = false) => flockModelFile?.GetNode(ref flockModel, settings, exceptions) ?? flockModel;

        private FlockEmitterState? flockEmmiter;
        [AppliedWithChunk<Chunk0315B006>]
        public FlockEmitterState? FlockEmmiter { get => flockEmmiter; set => flockEmmiter = value; }

        private CGameSpawnModel? spawnModel;
        [AppliedWithChunk<Chunk0315B006>]
        public CGameSpawnModel? SpawnModel { get => spawnModelFile?.GetNode(ref spawnModel) ?? spawnModel; set => spawnModel = value; }
        private Components.GbxRefTableFile? spawnModelFile;
        public Components.GbxRefTableFile? SpawnModelFile { get => spawnModelFile; set => spawnModelFile = value; }
        public CGameSpawnModel? GetSpawnModel(GbxReadSettings settings = default, bool exceptions = false) => spawnModelFile?.GetNode(ref spawnModel, settings, exceptions) ?? spawnModel;

        private CPlugEntitySpawner[]? entitySpawners;
        [AppliedWithChunk<Chunk0315B006>]
        public CPlugEntitySpawner[]? EntitySpawners { get => entitySpawners; set => entitySpawners = value; }

        private CPlugProbe? probe;
        [AppliedWithChunk<Chunk0315B007>]
        public CPlugProbe? Probe { get => probeFile?.GetNode(ref probe) ?? probe; set => probe = value; }
        private Components.GbxRefTableFile? probeFile;
        public Components.GbxRefTableFile? ProbeFile { get => probeFile; set => probeFile = value; }
        public CPlugProbe? GetProbe(GbxReadSettings settings = default, bool exceptions = false) => probeFile?.GetNode(ref probe, settings, exceptions) ?? probe;

        private CGameCtnBlockUnitInfo[]? blockUnitModels;
        [AppliedWithChunk<Chunk0315B008>]
        public CGameCtnBlockUnitInfo[]? BlockUnitModels { get => blockUnitModels; set => blockUnitModels = value; }

        private bool hasManualSymmetryH;
        [AppliedWithChunk<Chunk0315B008>]
        public bool HasManualSymmetryH { get => hasManualSymmetryH; set => hasManualSymmetryH = value; }

        private bool hasManualSymmetryV;
        [AppliedWithChunk<Chunk0315B008>]
        public bool HasManualSymmetryV { get => hasManualSymmetryV; set => hasManualSymmetryV = value; }

        private bool hasManualSymmetryD1;
        [AppliedWithChunk<Chunk0315B008>]
        public bool HasManualSymmetryD1 { get => hasManualSymmetryD1; set => hasManualSymmetryD1 = value; }

        private bool hasManualSymmetryD2;
        [AppliedWithChunk<Chunk0315B008>]
        public bool HasManualSymmetryD2 { get => hasManualSymmetryD2; set => hasManualSymmetryD2 = value; }

        private Vec3 spawnTrans;
        [AppliedWithChunk<Chunk0315B008>]
        public Vec3 SpawnTrans { get => spawnTrans; set => spawnTrans = value; }

        private float spawnYaw;
        [AppliedWithChunk<Chunk0315B008>]
        public float SpawnYaw { get => spawnYaw; set => spawnYaw = value; }

        private float spawnPitch;
        [AppliedWithChunk<Chunk0315B008>]
        public float SpawnPitch { get => spawnPitch; set => spawnPitch = value; }

        private string? name;
        [AppliedWithChunk<Chunk0315B008>]
        public string? Name { get => name; set => name = value; }

        private CGameObjectPhyCompoundModel? compoundModel;
        [AppliedWithChunk<Chunk0315B00A>]
        public CGameObjectPhyCompoundModel? CompoundModel { get => compoundModel; set => compoundModel = value; }

        private Iso4 compoundLoc;
        [AppliedWithChunk<Chunk0315B00A>]
        public Iso4 CompoundLoc { get => compoundLoc; set => compoundLoc = value; }

        private WaterVolume[]? waterVolumes;
        [AppliedWithChunk<Chunk0315B00B>]
        public WaterVolume[]? WaterVolumes { get => waterVolumes; set => waterVolumes = value; }

        [Chunk(0x0315B002)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0315B002 : Chunk<CGameCtnBlockInfoVariant>
        {
            public override uint Id => 0x0315B002;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;


            public override void ReadWrite(CGameCtnBlockInfoVariant n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EMultiDir>(ref n.multiDir);
            }
        }

        [Chunk(0x0315B003)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 2, 2)]
        public partial class Chunk0315B003 : Chunk<CGameCtnBlockInfoVariant>, IVersionable
        {
            public override uint Id => 0x0315B003;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnBlockInfoVariant n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.symmetricalVariantIndex);
                if (Version == 0)
                {
                    rw.EnumInt32<ECardinalDir>(ref n.cardinalDir);
                }
                if (Version >= 1)
                {
                    rw.EnumByte<ECardinalDir>(ref n.cardinalDir);
                    rw.EnumByte<EVariantBaseType>(ref n.variantBaseType);
                    if (Version >= 2)
                    {
                        rw.Byte(ref n.noPillarBelowIndex);
                    }
                }
            }
        }

        [Chunk(0x0315B004)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4)]
        public partial class Chunk0315B004 : Chunk<CGameCtnBlockInfoVariant>
        {
            public override uint Id => 0x0315B004;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public short U01;

            public override void ReadWrite(CGameCtnBlockInfoVariant n, GbxReaderWriter rw)
            {
                rw.Int16(ref U01);
            }
        }

        [Chunk(0x0315B005)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 2, 2)]
        public partial class Chunk0315B005 : Chunk<CGameCtnBlockInfoVariant>
        {
            public override uint Id => 0x0315B005;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

        }

        [Chunk(0x0315B006)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 8, 10)]
        public partial class Chunk0315B006 : Chunk<CGameCtnBlockInfoVariant>, IVersionable
        {
            public override uint Id => 0x0315B006;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }

            public CMwNod? U01;
            public CMwNod? U02;
            public Components.GbxRefTableFile? U02File;
            public CMwNod? U03;
            public Components.GbxRefTableFile? U03File;
            public int U04;
            public CGameCaptureZoneModel? U05;

            public override void ReadWrite(CGameCtnBlockInfoVariant n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 8)
                {
                    rw.NodeRef<CMwNod>(ref U01);
                }
                rw.NodeRef<CMwNod>(ref n.screenInteractionTriggerSolid, ref n.screenInteractionTriggerSolidFile);
                rw.NodeRef<CMwNod>(ref n.waypointTriggerSolid, ref n.waypointTriggerSolidFile);
                if (Version >= 11)
                {
                    rw.NodeRef<CMwNod>(ref U02, ref U02File); // WaypointTriggerShape?
                    rw.NodeRef<CMwNod>(ref U03, ref U03File); // ScreenInteractionTriggerShape?
                }
                if (Version <= 8)
                {
                    rw.Int32(ref U04);
                }
                if (Version >= 2)
                {
                    rw.NodeRef<CGameGateModel>(ref n.gate, ref n.gateFile);
                    if (Version >= 3)
                    {
                        rw.NodeRef<CGameTeleporterModel>(ref n.teleporter);
                        if (Version >= 5)
                        {
                            rw.NodeRef<CGameCaptureZoneModel>(ref U05);
                            if (Version >= 6)
                            {
                                rw.NodeRef<CGameTurbineModel>(ref n.turbine, ref n.turbineFile);
                                if (Version >= 7)
                                {
                                    rw.NodeRef<CPlugFlockModel>(ref n.flockModel, ref n.flockModelFile);
                                    if (n.FlockModel!=null||n.FlockModelFile!=null)
                                    {
                                        rw.ReadableWritable<FlockEmitterState>(ref n.flockEmmiter);
                                    }
                                    if (Version >= 8)
                                    {
                                        rw.NodeRef<CGameSpawnModel>(ref n.spawnModel, ref n.spawnModelFile);
                                        if (Version >= 10)
                                        {
                                            rw.ArrayNodeRef<CPlugEntitySpawner>(ref n.entitySpawners!);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [Chunk(0x0315B007)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 0, 0)]
        public partial class Chunk0315B007 : Chunk<CGameCtnBlockInfoVariant>, IVersionable
        {
            public override uint Id => 0x0315B007;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnBlockInfoVariant n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugProbe>(ref n.probe, ref n.probeFile);
            }
        }

        [Chunk(0x0315B008)]
        [ChunkGameVersion(GameVersion.TMT | GameVersion.MP4, 0, 1)]
        public partial class Chunk0315B008 : Chunk<CGameCtnBlockInfoVariant>, IVersionable
        {
            public override uint Id => 0x0315B008;

            public override GameVersion GameVersion => GameVersion.TMT | GameVersion.MP4;

            public int Version { get; set; }

            public int U01;
            public BoxAligned U02;

            public override void ReadWrite(CGameCtnBlockInfoVariant n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayNodeRef<CGameCtnBlockUnitInfo>(ref n.blockUnitModels!);
                rw.Int32(ref U01);
                rw.Boolean(ref n.hasManualSymmetryH);
                rw.Boolean(ref n.hasManualSymmetryV);
                rw.Boolean(ref n.hasManualSymmetryD1);
                rw.Boolean(ref n.hasManualSymmetryD2);
                if (Version <= 1)
                {
                    rw.Vec3(ref n.spawnTrans);
                    rw.Single(ref n.spawnYaw);
                    rw.Single(ref n.spawnPitch);
                }
                if (Version >= 2)
                {
                    rw.BoxAligned(ref U02); // SpawnTrans, SpawnYaw, SpawnPitch, SpawnRoll - I imagine
                }
                rw.String(ref n.name);
            }
        }

        [Chunk(0x0315B009)]
        [ChunkGameVersion(GameVersion.MP4, 1)]
        public partial class Chunk0315B009 : Chunk<CGameCtnBlockInfoVariant>, IVersionable
        {
            public override uint Id => 0x0315B009;

            public override GameVersion GameVersion => GameVersion.MP4;

            public int Version { get; set; }

            public PlacedPillarParam[]? U01;
            public ReplacedPillarParam[]? U02;

            public override void ReadWrite(CGameCtnBlockInfoVariant n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<PlacedPillarParam>(ref U01!);
                if (Version >= 1)
                {
                    rw.ArrayReadableWritable<ReplacedPillarParam>(ref U02!);
                }
            }
        }

        [Chunk(0x0315B00A)]
        [ChunkGameVersion(GameVersion.MP4, 2)]
        public partial class Chunk0315B00A : Chunk<CGameCtnBlockInfoVariant>, IVersionable
        {
            public override uint Id => 0x0315B00A;

            public override GameVersion GameVersion => GameVersion.MP4;

            public int Version { get; set; }

            public CMwNod? U01;
            public CMwNod? U02;
            public Iso4? U03;

            public override void ReadWrite(CGameCtnBlockInfoVariant n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 1)
                {
                    rw.NodeRef<CMwNod>(ref U01);
                    rw.NodeRef<CMwNod>(ref U02);
                    if (Version >= 1)
                    {
                        rw.Iso4(ref U03);
                    }
                }
                if (Version >= 2)
                {
                    rw.NodeRef<CGameObjectPhyCompoundModel>(ref n.compoundModel);
                    if (Version <= 2)
                    {
                        rw.Iso4(ref n.compoundLoc);
                    }
                }
            }
        }

        [Chunk(0x0315B00B)]
        [ChunkGameVersion(GameVersion.MP4, 1)]
        public partial class Chunk0315B00B : Chunk<CGameCtnBlockInfoVariant>, IVersionable
        {
            public override uint Id => 0x0315B00B;

            public override GameVersion GameVersion => GameVersion.MP4;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnBlockInfoVariant n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<WaterVolume>(ref n.waterVolumes!, version: Version);
            }
        }

        [Chunk(0x0315B00C)]
        [ChunkGameVersion(GameVersion.MP4, 1)]
        public partial class Chunk0315B00C : Chunk<CGameCtnBlockInfoVariant>, IVersionable
        {
            public override uint Id => 0x0315B00C;

            public override GameVersion GameVersion => GameVersion.MP4;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameCtnBlockInfoVariant n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                if (U01>0)
                {
                    throw new ("");
                }
            }
        }

        [Chunk(0x0315B00D)]
        public partial class Chunk0315B00D : Chunk<CGameCtnBlockInfoVariant>
        {
            public override uint Id => 0x0315B00D;

            public int U01;
            public int U02;

            public override void ReadWrite(CGameCtnBlockInfoVariant n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
            }
        }

        public partial class PlacedPillarParam : IReadableWritable
        {

            private CMwNod? u01;
            public CMwNod? U01 { get => u01File?.GetNode(ref u01) ?? u01; set => u01 = value; }
            private Components.GbxRefTableFile? u01File;
            public Components.GbxRefTableFile? U01File { get => u01File; set => u01File = value; }
            public CMwNod? GetU01(GbxReadSettings settings = default, bool exceptions = false) => u01File?.GetNode(ref u01, settings, exceptions) ?? u01;

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private int u04;
            public int U04 { get => u04; set => u04 = value; }

            private int u05;
            public int U05 { get => u05; set => u05 = value; }

            public virtual void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.NodeRef<CMwNod>(ref u01, ref u01File);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
                rw.Int32(ref u04);
                rw.Int32(ref u05);
            }
        }

        public sealed partial class FlockEmitterState : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private float u01;
            public float U01 { get => u01; set => u01 = value; }

            private float u02;
            public float U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private bool u04;
            public bool U04 { get => u04; set => u04 = value; }

            private bool u05;
            public bool U05 { get => u05; set => u05 = value; }

            private Mat3? matrix;
            public Mat3? Matrix { get => matrix; set => matrix = value; }

            private Vec3 position;
            public Vec3 Position { get => position; set => position = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                rw.Single(ref u01); // 10 is a clear state
                rw.Single(ref u02); // 0x40000000 is a clear state
                rw.Int32(ref u03); // 5 is a clear state
                rw.Boolean(ref u04);
                rw.Boolean(ref u05); // true is a clear state
                if (Version>=1)
                {
                    rw.Mat3(ref matrix);
                }
                rw.Vec3(ref position);
            }
        }

        public sealed partial class WaterVolume : IReadableWritable
        {

            private BoxInt3[]? u01;
            public BoxInt3[]? U01 { get => u01; set => u01 = value; }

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

            private string? u09;
            public string? U09 { get => u09; set => u09 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Array<BoxInt3>(ref u01!);
                rw.Single(ref u02);
                rw.Single(ref u03);
                rw.Single(ref u04);
                rw.Single(ref u05);
                rw.Single(ref u06);
                rw.Single(ref u07);
                rw.Single(ref u08);
                if (v >= 1)
                {
                    rw.Id(ref u09);
                }
            }
        }

        public sealed partial class ReplacedPillarParam : PlacedPillarParam, IReadableWritable
        {

            private byte u06;
            public byte U06 { get => u06; set => u06 = value; }

            public override void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                base.ReadWrite(rw, v);
                rw.Byte(ref u06);
            }
        }

        public enum ECardinalDir
        {
            North,
            East,
            South,
            West,
        }

        public enum EMultiDir
        {
            SameDir,
            SymmetricalDirs,
            AllDir,
            OpposedDirOnly,
            PerpendicularDirsOnly,
            NextDirOnly,
            PreviousDirOnly,
        }

        public enum EVariantBaseType
        {
            Inherit,
            None,
            Conductor,
            Generator,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0315B002 => new Chunk0315B002(),
            0x0315B003 => new Chunk0315B003(),
            0x0315B004 => new Chunk0315B004(),
            0x0315B005 => new Chunk0315B005(),
            0x0315B006 => new Chunk0315B006(),
            0x0315B007 => new Chunk0315B007(),
            0x0315B008 => new Chunk0315B008(),
            0x0315B009 => new Chunk0315B009(),
            0x0315B00A => new Chunk0315B00A(),
            0x0315B00B => new Chunk0315B00B(),
            0x0315B00C => new Chunk0315B00C(),
            0x0315B00D => new Chunk0315B00D(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0308F000)]
    public partial class CGameCtnChallengeGroup : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0308F000;

        private string? name;
        [AppliedWithChunk<Chunk0308F002>]
        public string? Name { get => name; set => name = value; }

        private List<MapInfo>? mapInfos;
        [AppliedWithChunk<Chunk0308F006>]
        [AppliedWithChunk<Chunk0308F00A>]
        [AppliedWithChunk<Chunk0308F00B>]
        public List<MapInfo>? MapInfos { get => mapInfos; set => mapInfos = value; }

        [Chunk(0x0308F002, "name")]
        public partial class Chunk0308F002 : Chunk<CGameCtnChallengeGroup>
        {
            public override uint Id => 0x0308F002;


            public override void ReadWrite(CGameCtnChallengeGroup n, GbxReaderWriter rw)
            {
                rw.String(ref n.name);
            }
        }

        [Chunk(0x0308F003)]
        public partial class Chunk0308F003 : Chunk<CGameCtnChallengeGroup>
        {
            public override uint Id => 0x0308F003;

            public int U01;

            public override void ReadWrite(CGameCtnChallengeGroup n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U01);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0308F004)]
        public partial class Chunk0308F004 : Chunk<CGameCtnChallengeGroup>
        {
            public override uint Id => 0x0308F004;

            public int U01;

            public override void ReadWrite(CGameCtnChallengeGroup n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                if (U01>0)
                {
                    throw new ("");
                }
            }
        }

        [Chunk(0x0308F005)]
        public partial class Chunk0308F005 : Chunk<CGameCtnChallengeGroup>
        {
            public override uint Id => 0x0308F005;

            public int U01;

            public override void ReadWrite(CGameCtnChallengeGroup n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0308F006)]
        public partial class Chunk0308F006 : Chunk<CGameCtnChallengeGroup>
        {
            public override uint Id => 0x0308F006;

            public bool U01;

            public override void ReadWrite(CGameCtnChallengeGroup n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.ListReadableWritable<MapInfo>(ref n.mapInfos!);
            }
        }

        [Chunk(0x0308F007)]
        public partial class Chunk0308F007 : Chunk<CGameCtnChallengeGroup>
        {
            public override uint Id => 0x0308F007;

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;

            public override void ReadWrite(CGameCtnChallengeGroup n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
            }
        }

        [Chunk(0x0308F009)]
        public partial class Chunk0308F009 : Chunk<CGameCtnChallengeGroup>
        {
            public override uint Id => 0x0308F009;

            public string? U01;

            public override void ReadWrite(CGameCtnChallengeGroup n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        [Chunk(0x0308F00A)]
        public partial class Chunk0308F00A : Chunk<CGameCtnChallengeGroup>
        {
            public override uint Id => 0x0308F00A;


            public override void ReadWrite(CGameCtnChallengeGroup n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<MapInfo>(ref n.mapInfos!, version: 1);
            }
        }

        [Chunk(0x0308F00B)]
        public partial class Chunk0308F00B : Chunk<CGameCtnChallengeGroup>, IVersionable
        {
            public override uint Id => 0x0308F00B;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnChallengeGroup n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<MapInfo>(ref n.mapInfos!, version: Version + 2);
            }
        }

        public sealed partial class MapInfo : IReadableWritable
        {

            private Ident? metadata;
            public Ident? Metadata { get => metadata; set => metadata = value; }

            private string? filePath;
            public string? FilePath { get => filePath; set => filePath = value; }

            private bool u01;
            public bool U01 { get => u01; set => u01 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Ident(ref metadata);
                if (v >= 2)
                {
                    rw.String(ref filePath);
                }
                if (v >= 1)
                {
                    if (v <= 2)
                    {
                        rw.Boolean(ref u01);
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0308F002 => new Chunk0308F002(),
            0x0308F003 => new Chunk0308F003(),
            0x0308F004 => new Chunk0308F004(),
            0x0308F005 => new Chunk0308F005(),
            0x0308F006 => new Chunk0308F006(),
            0x0308F007 => new Chunk0308F007(),
            0x0308F009 => new Chunk0308F009(),
            0x0308F00A => new Chunk0308F00A(),
            0x0308F00B => new Chunk0308F00B(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0305C000)]
    public partial class CGameCtnZone : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0305C000;

        private int height;
        [AppliedWithChunk<Chunk0305C003>]
        [AppliedWithChunk<Chunk0305C008>]
        public int Height { get => height; set => height = value; }

        private string? zoneId;
        [AppliedWithChunk<Chunk0305C003>]
        public string? ZoneId { get => zoneId; set => zoneId = value; }

        private string? surfaceId;
        [AppliedWithChunk<Chunk0305C003>]
        public string? SurfaceId { get => surfaceId; set => surfaceId = value; }

        private int depth;
        [AppliedWithChunk<Chunk0305C004>]
        public int Depth { get => depth; set => depth = value; }

        private bool oldZone;
        [AppliedWithChunk<Chunk0305C004>]
        public bool OldZone { get => oldZone; set => oldZone = value; }

        private bool hasWater;
        [AppliedWithChunk<Chunk0305C005>]
        public bool HasWater { get => hasWater; set => hasWater = value; }

        private bool isLargeZone;
        [AppliedWithChunk<Chunk0305C006>]
        public bool IsLargeZone { get => isLargeZone; set => isLargeZone = value; }

        private float visualTopGroundHeight;
        [AppliedWithChunk<Chunk0305C007>]
        public float VisualTopGroundHeight { get => visualTopGroundHeight; set => visualTopGroundHeight = value; }

        private string? waterId;
        [AppliedWithChunk<Chunk0305C00B>]
        public string? WaterId { get => waterId; set => waterId = value; }

        private string? forcedParentZoneFrontierId;
        [AppliedWithChunk<Chunk0305C00C>]
        public string? ForcedParentZoneFrontierId { get => forcedParentZoneFrontierId; set => forcedParentZoneFrontierId = value; }

        [Chunk(0x0305C003)]
        public partial class Chunk0305C003 : Chunk<CGameCtnZone>
        {
            public override uint Id => 0x0305C003;

            public int U01;

            public override void ReadWrite(CGameCtnZone n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.height);
                rw.Id(ref n.zoneId);
                rw.Id(ref n.surfaceId);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0305C004)]
        public partial class Chunk0305C004 : SkippableChunk<CGameCtnZone>
        {
            public override uint Id => 0x0305C004;


            public override void ReadWrite(CGameCtnZone n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.depth);
                rw.Boolean(ref n.oldZone);
            }
        }

        [Chunk(0x0305C005)]
        public partial class Chunk0305C005 : Chunk<CGameCtnZone>
        {
            public override uint Id => 0x0305C005;


            public override void ReadWrite(CGameCtnZone n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.hasWater);
            }
        }

        [Chunk(0x0305C006)]
        public partial class Chunk0305C006 : Chunk<CGameCtnZone>
        {
            public override uint Id => 0x0305C006;


            public override void ReadWrite(CGameCtnZone n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isLargeZone);
            }
        }

        [Chunk(0x0305C007)]
        public partial class Chunk0305C007 : Chunk<CGameCtnZone>
        {
            public override uint Id => 0x0305C007;


            public override void ReadWrite(CGameCtnZone n, GbxReaderWriter rw)
            {
                rw.Single(ref n.visualTopGroundHeight);
            }
        }

        [Chunk(0x0305C008)]
        public partial class Chunk0305C008 : Chunk<CGameCtnZone>
        {
            public override uint Id => 0x0305C008;


            public override void ReadWrite(CGameCtnZone n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.height);
            }
        }

        [Chunk(0x0305C00B)]
        public partial class Chunk0305C00B : Chunk<CGameCtnZone>
        {
            public override uint Id => 0x0305C00B;


            public override void ReadWrite(CGameCtnZone n, GbxReaderWriter rw)
            {
                rw.Id(ref n.waterId);
            }
        }

        [Chunk(0x0305C00C)]
        public partial class Chunk0305C00C : Chunk<CGameCtnZone>
        {
            public override uint Id => 0x0305C00C;


            public override void ReadWrite(CGameCtnZone n, GbxReaderWriter rw)
            {
                rw.Id(ref n.forcedParentZoneFrontierId);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0305C003 => new Chunk0305C003(),
            0x0305C004 => new Chunk0305C004(),
            0x0305C005 => new Chunk0305C005(),
            0x0305C006 => new Chunk0305C006(),
            0x0305C007 => new Chunk0305C007(),
            0x0305C008 => new Chunk0305C008(),
            0x0305C00B => new Chunk0305C00B(),
            0x0305C00C => new Chunk0305C00C(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03169000)]
    public partial class CGameCtnMediaBlockBulletFx : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x03169000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk03169000>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk03169000>]
        public TimeSingle End { get => end; set => end = value; }

        private CPlugDataTape? dataTape;
        [AppliedWithChunk<Chunk03169000>]
        public CPlugDataTape? DataTape { get => dataTape; set => dataTape = value; }

        [Chunk(0x03169000)]
        public partial class Chunk03169000 : Chunk<CGameCtnMediaBlockBulletFx>
        {
            public override uint Id => 0x03169000;


            public override void ReadWrite(CGameCtnMediaBlockBulletFx n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                rw.NodeRef<CPlugDataTape>(ref n.dataTape);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03169000 => new Chunk03169000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0307A000)]
    public partial class CGameCtnMediaClipGroup : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0307A000;

        [Chunk(0x0307A001)]
        public partial class Chunk0307A001 : Chunk<CGameCtnMediaClipGroup>
        {
            public override uint Id => 0x0307A001;

        }

        [Chunk(0x0307A002)]
        public partial class Chunk0307A002 : Chunk<CGameCtnMediaClipGroup>
        {
            public override uint Id => 0x0307A002;

        }

        [Chunk(0x0307A003)]
        public partial class Chunk0307A003 : Chunk<CGameCtnMediaClipGroup>
        {
            public override uint Id => 0x0307A003;

        }

        [Chunk(0x0307A004)]
        public partial class Chunk0307A004 : SkippableChunk<CGameCtnMediaClipGroup>
        {
            public override uint Id => 0x0307A004;

            public int U01;

            public override void ReadWrite(CGameCtnMediaClipGroup n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        public sealed partial class Trigger : IReadable, IWritable
        {
            public List<Int3>? Coords { get; set; }
            public int U01 { get; set; }
            public int U02 { get; set; }
            public int U03 { get; set; }
            public int U04 { get; set; }
            public ECondition Condition { get; set; }
            public float ConditionValue { get; set; }

            public void Read(GbxReader r, int v = 0)
            {
                if (v == 0)
                {
                    return;
                }
                if (v <= 2)
                {
                    Coords = r.ReadList<Int3>();
                }
                if (v >= 2)
                {
                    U01 = r.ReadInt32();
                    U02 = r.ReadInt32();
                    U03 = r.ReadInt32();
                    U04 = r.ReadInt32();
                    if (v >= 3)
                    {
                        Condition = (ECondition)r.ReadInt32();
                        ConditionValue = r.ReadSingle();
                        Coords = r.ReadList<Int3>();
                    }
                }
            }

            public void Write(GbxWriter w, int v = 0)
            {
                if (v == 0)
                {
                    return;
                }
                if (v <= 2)
                {
                    w.WriteList<Int3>(Coords);
                }
                if (v >= 2)
                {
                    w.Write(U01);
                    w.Write(U02);
                    w.Write(U03);
                    w.Write(U04);
                    if (v >= 3)
                    {
                        w.Write((int)Condition);
                        w.Write(ConditionValue);
                        w.WriteList<Int3>(Coords);
                    }
                }
            }
        }

        public enum ECondition
        {
            None,
            RaceTimeLessThan,
            RaceTimeGreaterThan,
            AlreadyTriggered,
            SpeedLessThan,
            SpeedGreaterThan,
            NotAlreadyTriggered,
            MaxPlayCount,
            RandomOnce,
            Random,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0307A001 => new Chunk0307A001(),
            0x0307A002 => new Chunk0307A002(),
            0x0307A003 => new Chunk0307A003(),
            0x0307A004 => new Chunk0307A004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0305B000)]
    public partial class CGameCtnChallengeParameters : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0305B000;

        private string? tip;
        [AppliedWithChunk<Chunk0305B001>]
        [AppliedWithChunk<Chunk0305B001>]
        [AppliedWithChunk<Chunk0305B001>]
        [AppliedWithChunk<Chunk0305B001>]
        [AppliedWithChunk<Chunk0305B00A>]
        public string? Tip { get => tip; set => tip = value; }

        private TimeInt32? bronzeTime;
        [AppliedWithChunk<Chunk0305B004>]
        [AppliedWithChunk<Chunk0305B00A>]
        public TimeInt32? BronzeTime { get => bronzeTime; set => bronzeTime = value; }

        private TimeInt32? silverTime;
        [AppliedWithChunk<Chunk0305B004>]
        [AppliedWithChunk<Chunk0305B00A>]
        public TimeInt32? SilverTime { get => silverTime; set => silverTime = value; }

        private TimeInt32? goldTime;
        [AppliedWithChunk<Chunk0305B004>]
        [AppliedWithChunk<Chunk0305B00A>]
        public TimeInt32? GoldTime { get => goldTime; set => goldTime = value; }

        private TimeInt32? authorTime;
        [AppliedWithChunk<Chunk0305B004>]
        [AppliedWithChunk<Chunk0305B00A>]
        public TimeInt32? AuthorTime { get => authorTime; set => authorTime = value; }

        private TimeInt32 timeLimit;
        [AppliedWithChunk<Chunk0305B008>]
        [AppliedWithChunk<Chunk0305B00A>]
        public TimeInt32 TimeLimit { get => timeLimit; set => timeLimit = value; }

        private int authorScore;
        [AppliedWithChunk<Chunk0305B008>]
        [AppliedWithChunk<Chunk0305B00A>]
        public int AuthorScore { get => authorScore; set => authorScore = value; }

        private string? mapType;
        [AppliedWithChunk<Chunk0305B00E>]
        public string? MapType { get => mapType; set => mapType = value; }

        private string? mapStyle;
        [AppliedWithChunk<Chunk0305B00E>]
        public string? MapStyle { get => mapStyle; set => mapStyle = value; }

        private bool isValidatedForScriptModes;
        [AppliedWithChunk<Chunk0305B00E>]
        public bool IsValidatedForScriptModes { get => isValidatedForScriptModes; set => isValidatedForScriptModes = value; }

        [Chunk(0x0305B000)]
        public partial class Chunk0305B000 : Chunk<CGameCtnChallengeParameters>
        {
            public override uint Id => 0x0305B000;

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;
            public int U07;
            public int U08;

            public override void ReadWrite(CGameCtnChallengeParameters n, GbxReaderWriter rw)
            {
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

        [Chunk(0x0305B001, "tips")]
        public partial class Chunk0305B001 : Chunk<CGameCtnChallengeParameters>
        {
            public override uint Id => 0x0305B001;


            public override void ReadWrite(CGameCtnChallengeParameters n, GbxReaderWriter rw)
            {
                rw.String(ref n.tip);
                rw.String(ref n.tip);
                rw.String(ref n.tip);
                rw.String(ref n.tip);
            }
        }

        [Chunk(0x0305B002)]
        public partial class Chunk0305B002 : Chunk<CGameCtnChallengeParameters>
        {
            public override uint Id => 0x0305B002;

            public int U01;
            public int U02;
            public int U03;
            public float U04;
            public float U05;
            public float U06;
            public int U07;
            public int U08;
            public int U09;
            public int U10;
            public int U11;
            public int U12;
            public int U13;
            public int U14;
            public int U15;
            public int U16;

            public override void ReadWrite(CGameCtnChallengeParameters n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Int32(ref U07);
                rw.Int32(ref U08);
                rw.Int32(ref U09);
                rw.Int32(ref U10);
                rw.Int32(ref U11);
                rw.Int32(ref U12);
                rw.Int32(ref U13);
                rw.Int32(ref U14);
                rw.Int32(ref U15);
                rw.Int32(ref U16);
            }
        }

        [Chunk(0x0305B003)]
        public partial class Chunk0305B003 : Chunk<CGameCtnChallengeParameters>
        {
            public override uint Id => 0x0305B003;

            public int U01;
            public float U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;

            public override void ReadWrite(CGameCtnChallengeParameters n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Single(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
            }
        }

        [Chunk(0x0305B004, "medals")]
        public partial class Chunk0305B004 : Chunk<CGameCtnChallengeParameters>
        {
            public override uint Id => 0x0305B004;

            public uint U01;

            public override void ReadWrite(CGameCtnChallengeParameters n, GbxReaderWriter rw)
            {
                rw.TimeInt32Nullable(ref n.bronzeTime);
                rw.TimeInt32Nullable(ref n.silverTime);
                rw.TimeInt32Nullable(ref n.goldTime);
                rw.TimeInt32Nullable(ref n.authorTime);
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x0305B005)]
        public partial class Chunk0305B005 : Chunk<CGameCtnChallengeParameters>
        {
            public override uint Id => 0x0305B005;

            public int U01;
            public int U02;
            public int U03;

            public override void ReadWrite(CGameCtnChallengeParameters n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
            }
        }

        [Chunk(0x0305B006, "items")]
        public partial class Chunk0305B006 : Chunk<CGameCtnChallengeParameters>
        {
            public override uint Id => 0x0305B006;

            public uint[]? U01;

            public override void ReadWrite(CGameCtnChallengeParameters n, GbxReaderWriter rw)
            {
                rw.Array<uint>(ref U01!);
            }
        }

        [Chunk(0x0305B007)]
        public partial class Chunk0305B007 : Chunk<CGameCtnChallengeParameters>
        {
            public override uint Id => 0x0305B007;

            public uint U01;

            public override void ReadWrite(CGameCtnChallengeParameters n, GbxReaderWriter rw)
            {
                rw.UInt32(ref U01);
            }
        }

        [Chunk(0x0305B008, "stunts")]
        public partial class Chunk0305B008 : Chunk<CGameCtnChallengeParameters>
        {
            public override uint Id => 0x0305B008;


            public override void ReadWrite(CGameCtnChallengeParameters n, GbxReaderWriter rw)
            {
                rw.TimeInt32(ref n.timeLimit);
                rw.Int32(ref n.authorScore);
            }
        }

        [Chunk(0x0305B00A, "medals")]
        public partial class Chunk0305B00A : SkippableChunk<CGameCtnChallengeParameters>
        {
            public override uint Id => 0x0305B00A;


            public override void ReadWrite(CGameCtnChallengeParameters n, GbxReaderWriter rw)
            {
                rw.String(ref n.tip);
                rw.TimeInt32Nullable(ref n.bronzeTime);
                rw.TimeInt32Nullable(ref n.silverTime);
                rw.TimeInt32Nullable(ref n.goldTime);
                rw.TimeInt32Nullable(ref n.authorTime);
                rw.TimeInt32(ref n.timeLimit);
                rw.Int32(ref n.authorScore);
            }
        }

        [Chunk(0x0305B00D, "race validate ghost")]
        public partial class Chunk0305B00D : Chunk<CGameCtnChallengeParameters>
        {
            public override uint Id => 0x0305B00D;


            public override void ReadWrite(CGameCtnChallengeParameters n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnGhost>(ref n.raceValidateGhost);
            }
        }

        [Chunk(0x0305B00E, "map type")]
        public partial class Chunk0305B00E : SkippableChunk<CGameCtnChallengeParameters>
        {
            public override uint Id => 0x0305B00E;


            public override void ReadWrite(CGameCtnChallengeParameters n, GbxReaderWriter rw)
            {
                rw.String(ref n.mapType);
                rw.String(ref n.mapStyle);
                rw.Boolean(ref n.isValidatedForScriptModes);
            }
        }

        [Chunk(0x0305B00F, "race validate ghost TM2020")]
        public partial class Chunk0305B00F : SkippableChunk<CGameCtnChallengeParameters>
        {
            public override uint Id => 0x0305B00F;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0305B000 => new Chunk0305B000(),
            0x0305B001 => new Chunk0305B001(),
            0x0305B002 => new Chunk0305B002(),
            0x0305B003 => new Chunk0305B003(),
            0x0305B004 => new Chunk0305B004(),
            0x0305B005 => new Chunk0305B005(),
            0x0305B006 => new Chunk0305B006(),
            0x0305B007 => new Chunk0305B007(),
            0x0305B008 => new Chunk0305B008(),
            0x0305B00A => new Chunk0305B00A(),
            0x0305B00D => new Chunk0305B00D(),
            0x0305B00E => new Chunk0305B00E(),
            0x0305B00F => new Chunk0305B00F(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x030EA000)]
    public partial class CGameCampaignPlayerScores : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x030EA000;

        private string? campaignId;
        [AppliedWithChunk<Chunk030EA001>]
        public string? CampaignId { get => campaignId; set => campaignId = value; }

        private SGameModeScores[]? gameModeScores;
        [AppliedWithChunk<Chunk030EA001>]
        public SGameModeScores[]? GameModeScores { get => gameModeScores; set => gameModeScores = value; }

        [Chunk(0x030EA001)]
        public partial class Chunk030EA001 : Chunk<CGameCampaignPlayerScores>
        {
            public override uint Id => 0x030EA001;

            public bool U01;
            public DateTime? U02;
            public byte U03;
            public DateTime? U04;
            public TransactionalNatural? U05;

            public override void ReadWrite(CGameCampaignPlayerScores n, GbxReaderWriter rw)
            {
                rw.Id(ref n.campaignId);
                rw.Boolean(ref U01, asByte: true);
                if (U01)
                {
                    rw.SystemTime(ref U02);
                    rw.Byte(ref U03);
                }
                rw.SystemTime(ref U04);
                rw.ReadableWritable<TransactionalNatural>(ref U05);
                rw.ArrayReadableWritable<SGameModeScores>(ref n.gameModeScores!);
            }
        }

        public sealed partial class TransactionalNatural : IReadableWritable
        {

            private bool u01;
            public bool U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int value;
            public int Value { get => value; set => value = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private bool u04;
            public bool U04 { get => u04; set => u04 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Boolean(ref u01, asByte: true);
                if (U01)
                {
                    rw.Int32(ref u02);
                    rw.Int32(ref value);
                    rw.Int32(ref u03);
                    rw.Boolean(ref u04);
                }
            }
        }

        public sealed partial class SGameModeScores : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private TransactionalNatural? u02;
            public TransactionalNatural? U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                rw.ReadableWritable<TransactionalNatural>(ref u02);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030EA001 => new Chunk030EA001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0310D000)]
    public partial class CGameCtnMacroBlockInfo : CGameCtnCollector, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0310D000;

        private List<BlockSpawn>? blockSpawns;
        [AppliedWithChunk<Chunk0310D000>]
        public List<BlockSpawn>? BlockSpawns { get => blockSpawns; set => blockSpawns = value; }

        private List<BlockSkinSpawn>? blockSkinSpawns;
        [AppliedWithChunk<Chunk0310D001>]
        public List<BlockSkinSpawn>? BlockSkinSpawns { get => blockSkinSpawns; set => blockSkinSpawns = value; }

        private List<CardEventsSpawn>? cardEventsSpawns;
        [AppliedWithChunk<Chunk0310D002>]
        public List<CardEventsSpawn>? CardEventsSpawns { get => cardEventsSpawns; set => cardEventsSpawns = value; }

        private CGameCtnAutoTerrain[]? autoTerrains;
        [AppliedWithChunk<Chunk0310D008>]
        public CGameCtnAutoTerrain[]? AutoTerrains { get => autoTerrains; set => autoTerrains = value; }

        private List<ObjectSpawn>? objectSpawns;
        [AppliedWithChunk<Chunk0310D00E>]
        public List<ObjectSpawn>? ObjectSpawns { get => objectSpawns; set => objectSpawns = value; }

        private int iconSize;
        [AppliedWithChunk<Chunk0310D010>]
        public int IconSize { get => iconSize; set => iconSize = value; }

        [Chunk(0x0310D000, "block spawns")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0310D000 : Chunk<CGameCtnMacroBlockInfo>
        {
            public override uint Id => 0x0310D000;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnMacroBlockInfo n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<BlockSpawn>(ref n.blockSpawns!);
            }
        }

        [Chunk(0x0310D001, "block skin spawns")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0310D001 : Chunk<CGameCtnMacroBlockInfo>
        {
            public override uint Id => 0x0310D001;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnMacroBlockInfo n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<BlockSkinSpawn>(ref n.blockSkinSpawns!);
            }
        }

        [Chunk(0x0310D002, "card events spawns")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0310D002 : Chunk<CGameCtnMacroBlockInfo>
        {
            public override uint Id => 0x0310D002;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;


            public override void ReadWrite(CGameCtnMacroBlockInfo n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<CardEventsSpawn>(ref n.cardEventsSpawns!);
            }
        }

        [Chunk(0x0310D006)]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0310D006 : Chunk<CGameCtnMacroBlockInfo>
        {
            public override uint Id => 0x0310D006;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int U01 = 2;
            public byte[]? U02;

            public override void ReadWrite(CGameCtnMacroBlockInfo n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Data(ref U02); // SceneDecals?
            }
        }

        [Chunk(0x0310D007)]
        public partial class Chunk0310D007 : Chunk<CGameCtnMacroBlockInfo>
        {
            public override uint Id => 0x0310D007;

            public CGameCtnMediaClipGroup? U01;
            public CGameCtnMediaClipGroup? U02;
            public CMwNod? U03;

            public override void ReadWrite(CGameCtnMacroBlockInfo n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnMediaClipGroup>(ref U01);
                rw.NodeRef<CGameCtnMediaClipGroup>(ref U02);
                rw.NodeRef<CMwNod>(ref U03);
            }
        }

        [Chunk(0x0310D008)]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0310D008 : Chunk<CGameCtnMacroBlockInfo>
        {
            public override uint Id => 0x0310D008;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int U01;
            public int U02;

            public override void ReadWrite(CGameCtnMacroBlockInfo n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CGameCtnAutoTerrain>(ref n.autoTerrains!);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
            }
        }

        [Chunk(0x0310D00B, "script metadata")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0310D00B : SkippableChunk<CGameCtnMacroBlockInfo>
        {
            public override uint Id => 0x0310D00B;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

        }

        [Chunk(0x0310D00C, "splines")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020, 2, 2)]
        public partial class Chunk0310D00C : SkippableChunk<CGameCtnMacroBlockInfo>, IVersionable
        {
            public override uint Id => 0x0310D00C;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; } = 2;

            public CMwNod[]? U01;
            public CPlugSpline3D[]? U02;
            public CMwNod[]? U03;
            public CMwNod[]? U04;
            public int U05;
            public int U06;
            public int U07;
            public CMwNod[]? U08;

            public override void ReadWrite(CGameCtnMacroBlockInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version == 0)
                {
                    rw.ArrayNodeRef_deprec<CMwNod>(ref U01!);
                    rw.ArrayNodeRef_deprec<CPlugSpline3D>(ref U02!);
                    rw.ArrayNodeRef_deprec<CMwNod>(ref U03!);
                    rw.ArrayNodeRef_deprec<CMwNod>(ref U04!);
                    rw.Int32(ref U05);
                    rw.Int32(ref U06);
                    rw.Int32(ref U07);
                }
                if (Version >= 2)
                {
                    return;
                }
                rw.ArrayNodeRef_deprec<CMwNod>(ref U08!);
            }
        }

        [Chunk(0x0310D00D)]
        public partial class Chunk0310D00D : Chunk<CGameCtnMacroBlockInfo>, IVersionable
        {
            public override uint Id => 0x0310D00D;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMacroBlockInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
            }
        }

        [Chunk(0x0310D00E, "object spawns")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020, 2, 2)]
        public partial class Chunk0310D00E : Chunk<CGameCtnMacroBlockInfo>, IVersionable
        {
            public override uint Id => 0x0310D00E;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public Int2[]? U01;
            public Int4[]? U02;

            public override void ReadWrite(CGameCtnMacroBlockInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ListReadableWritable<ObjectSpawn>(ref n.objectSpawns!);
                if (Version <= 2)
                {
                    if (Version >= 1)
                    {
                        rw.Array<Int2>(ref U01!);
                    }
                }
                if (Version >= 3)
                {
                    rw.Array<Int4>(ref U02!);
                }
            }
        }

        [Chunk(0x0310D00F)]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0310D00F : Chunk<CGameCtnMacroBlockInfo>, IVersionable
        {
            public override uint Id => 0x0310D00F;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }

            public Int3 U01;
            public Int3 U02;
            public Int3[]? U03;

            public override void ReadWrite(CGameCtnMacroBlockInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int3(ref U01);
                rw.Int3(ref U02);
                rw.Array<Int3>(ref U03!);
            }
        }

        [Chunk(0x0310D010)]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0310D010 : SkippableChunk<CGameCtnMacroBlockInfo>, IVersionable
        {
            public override uint Id => 0x0310D010;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMacroBlockInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.iconSize);
            }
        }

        [Chunk(0x0310D011, "clips")]
        [ChunkGameVersion(GameVersion.MP4 | GameVersion.TM2020)]
        public partial class Chunk0310D011 : SkippableChunk<CGameCtnMacroBlockInfo>
        {
            public override uint Id => 0x0310D011;

            public override GameVersion GameVersion => GameVersion.MP4 | GameVersion.TM2020;

        }

        public sealed partial class BlockSkinSpawn : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private CGameCtnBlockSkin? skin;
            public CGameCtnBlockSkin? Skin { get => skin; set => skin = value; }

            private Int3 u01;
            public Int3 U01 { get => u01; set => u01 = value; }

            private int blockSpawnIndex;
            public int BlockSpawnIndex { get => blockSpawnIndex; set => blockSpawnIndex = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                rw.NodeRef<CGameCtnBlockSkin>(ref skin);
                if (Version==0)
                {
                    rw.Int3(ref u01); // its position?
                }
                rw.Int32(ref blockSpawnIndex);
            }
        }

        public sealed partial class BlockSpawn : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private Ident? blockModel;
            public Ident? BlockModel { get => blockModel; set => blockModel = value; }

            private Int3 coord;
            public Int3 Coord { get => coord; set => coord = value; }

            private Direction direction;
            public Direction Direction { get => direction; set => direction = value; }

            private int flags;
            public int Flags { get => flags; set => flags = value; }

            private Vec3 absolutePositionInMap;
            public Vec3 AbsolutePositionInMap { get => absolutePositionInMap; set => absolutePositionInMap = value; }

            private Vec3 pitchYawRoll;
            public Vec3 PitchYawRoll { get => pitchYawRoll; set => pitchYawRoll = value; }

            private CGameWaypointSpecialProperty? waypoint;
            public CGameWaypointSpecialProperty? Waypoint { get => waypoint; set => waypoint = value; }

            private CMwNod? u01;
            public CMwNod? U01 { get => u01; set => u01 = value; }

            private short u02;
            public short U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                rw.Ident(ref blockModel);
                if (Version<2)
                {
                    rw.Int3(ref coord);
                    rw.EnumInt32<Direction>(ref direction);
                }
                if (Version>=2)
                {
                    if (Version<5)
                    {
                        rw.Byte3(ref coord);
                        rw.EnumByte<Direction>(ref direction);
                    }
                    rw.Int32(ref flags);
                    if (Version>=3)
                    {
                        if (Version>=5)
                        {
                            if (((Flags>>26)&1)!=0)
                            {
                                rw.Vec3(ref absolutePositionInMap);
                                rw.Vec3(ref pitchYawRoll);
                            }
                            if (((Flags>>26)&1)==0)
                            {
                                rw.Byte3(ref coord);
                                rw.EnumByte<Direction>(ref direction);
                            }
                        }
                        rw.NodeRef<CGameWaypointSpecialProperty>(ref waypoint);
                        if (Version>=4)
                        {
                            if (Version<6)
                            {
                                rw.NodeRef<CMwNod>(ref u01);
                            }
                            if (Version>=8)
                            {
                                rw.Int16(ref u02);
                            }
                        }
                    }
                }
            }
        }

        public sealed partial class CardEventsSpawn : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private Ident[]? u01;
            public Ident[]? U01 { get => u01; set => u01 = value; }

            private Int3 u02;
            public Int3 U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                rw.ArrayIdent(ref u01!);
                rw.Int3(ref u02);
            }
        }

        public sealed partial class ObjectSpawn : IReadableWritable
        {

            private int version;
            public int Version { get => version; set => version = value; }

            private Ident? itemModel;
            public Ident? ItemModel { get => itemModel; set => itemModel = value; }

            private byte quarterY;
            public byte QuarterY { get => quarterY; set => quarterY = value; }

            private byte additionalDir;
            public byte AdditionalDir { get => additionalDir; set => additionalDir = value; }

            private Vec3 pitchYawRoll;
            public Vec3 PitchYawRoll { get => pitchYawRoll; set => pitchYawRoll = value; }

            private Int3 blockCoord;
            public Int3 BlockCoord { get => blockCoord; set => blockCoord = value; }

            private string? anchorTreeId;
            public string? AnchorTreeId { get => anchorTreeId; set => anchorTreeId = value; }

            private Vec3 absolutePositionInMap;
            public Vec3 AbsolutePositionInMap { get => absolutePositionInMap; set => absolutePositionInMap = value; }

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private short u03;
            public short U03 { get => u03; set => u03 = value; }

            private Vec3 pivotPosition;
            public Vec3 PivotPosition { get => pivotPosition; set => pivotPosition = value; }

            private CGameWaypointSpecialProperty? waypoint;
            public CGameWaypointSpecialProperty? Waypoint { get => waypoint; set => waypoint = value; }

            private float scale;
            public float Scale { get => scale; set => scale = value; }

            private Int3 u04;
            public Int3 U04 { get => u04; set => u04 = value; }

            private byte u05;
            public byte U05 { get => u05; set => u05 = value; }

            private byte u06;
            public byte U06 { get => u06; set => u06 = value; }

            private byte u07;
            public byte U07 { get => u07; set => u07 = value; }

            private bool hasPackDesc;
            public bool HasPackDesc { get => hasPackDesc; set => hasPackDesc = value; }

            private bool hasForegroundPackDesc;
            public bool HasForegroundPackDesc { get => hasForegroundPackDesc; set => hasForegroundPackDesc = value; }

            private PackDesc? packDesc;
            public PackDesc? PackDesc { get => packDesc; set => packDesc = value; }

            private PackDesc? foregroundPackDesc;
            public PackDesc? ForegroundPackDesc { get => foregroundPackDesc; set => foregroundPackDesc = value; }

            private int u10;
            public int U10 { get => u10; set => u10 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref this.version);
                rw.Ident(ref itemModel);
                if (Version<3)
                {
                    rw.Byte(ref quarterY);
                    if (Version>=1)
                    {
                        rw.Byte(ref additionalDir);
                    }
                }
                if (Version>=3)
                {
                    rw.Vec3(ref pitchYawRoll);
                }
                rw.Int3(ref blockCoord);
                rw.Id(ref anchorTreeId);
                rw.Vec3(ref absolutePositionInMap);
                if (Version<5)
                {
                    rw.Int32(ref u01);
                }
                if (Version<6)
                {
                    rw.Int32(ref u02);
                }
                if (Version>=6)
                {
                    rw.Int16(ref u03);
                    if (Version>=7)
                    {
                        rw.Vec3(ref pivotPosition);
                        if (Version>=8)
                        {
                            rw.NodeRef<CGameWaypointSpecialProperty>(ref waypoint);
                            if (Version>=9)
                            {
                                rw.Single(ref scale);
                                if (Version>=10)
                                {
                                    rw.Int3(ref u04);
                                    if (Version>=11)
                                    {
                                        rw.Byte(ref u05);
                                        rw.Byte(ref u06);
                                        if (Version>=12)
                                        {
                                            rw.Byte(ref u07);
                                            if (Version>=13)
                                            {
                                                rw.Boolean(ref hasPackDesc, asByte: true);
                                                rw.Boolean(ref hasForegroundPackDesc, asByte: true);
                                                if (HasPackDesc)
                                                {
                                                    rw.PackDesc(ref packDesc);
                                                }
                                                if (HasForegroundPackDesc)
                                                {
                                                    rw.PackDesc(ref foregroundPackDesc);
                                                }
                                                if (Version>=14)
                                                {
                                                    rw.Int32(ref u10);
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

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0310D000 => new Chunk0310D000(),
            0x0310D001 => new Chunk0310D001(),
            0x0310D002 => new Chunk0310D002(),
            0x0310D006 => new Chunk0310D006(),
            0x0310D007 => new Chunk0310D007(),
            0x0310D008 => new Chunk0310D008(),
            0x0310D00B => new Chunk0310D00B(),
            0x0310D00C => new Chunk0310D00C(),
            0x0310D00D => new Chunk0310D00D(),
            0x0310D00E => new Chunk0310D00E(),
            0x0310D00F => new Chunk0310D00F(),
            0x0310D010 => new Chunk0310D010(),
            0x0310D011 => new Chunk0310D011(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03090000)]
    public partial class CGameCtnCampaign : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03090000;

        private List<CGameCtnChallengeGroup>? challengeGroups;
        [AppliedWithChunk<Chunk03090000>]
        public List<CGameCtnChallengeGroup>? ChallengeGroups { get => challengeGroups; set => challengeGroups = value; }

        private string? iconId;
        [AppliedWithChunk<Chunk03090002>]
        [AppliedWithChunk<Chunk0309000C>]
        public string? IconId { get => iconId; set => iconId = value; }

        private string? name;
        [AppliedWithChunk<Chunk03090003>]
        [AppliedWithChunk<Chunk03090004>]
        [AppliedWithChunk<Chunk0309000F>]
        public string? Name { get => name; set => name = value; }

        private EType type;
        [AppliedWithChunk<Chunk03090003>]
        [AppliedWithChunk<Chunk03090004>]
        [AppliedWithChunk<Chunk0309000F>]
        public EType Type { get => type; set => type = value; }

        private bool isInternal;
        [AppliedWithChunk<Chunk03090003>]
        [AppliedWithChunk<Chunk03090004>]
        public bool IsInternal { get => isInternal; set => isInternal = value; }

        private string? campaignId;
        [AppliedWithChunk<Chunk03090006>]
        public string? CampaignId { get => campaignId; set => campaignId = value; }

        private int index;
        [AppliedWithChunk<Chunk0309000A>]
        public int Index { get => index; set => index = value; }

        private string? unlockedByCampaign;
        [AppliedWithChunk<Chunk0309000B>]
        public string? UnlockedByCampaign { get => unlockedByCampaign; set => unlockedByCampaign = value; }

        private EUnlockType unlockType;
        [AppliedWithChunk<Chunk0309000D>]
        public EUnlockType UnlockType { get => unlockType; set => unlockType = value; }

        private ERequiredPlayersCount requiredPlayersCount;
        [AppliedWithChunk<Chunk0309000E>]
        public ERequiredPlayersCount RequiredPlayersCount { get => requiredPlayersCount; set => requiredPlayersCount = value; }

        private string? modeScriptName;
        [AppliedWithChunk<Chunk03090010>]
        public string? ModeScriptName { get => modeScriptName; set => modeScriptName = value; }

        private string? scoreContext;
        [AppliedWithChunk<Chunk03090012>]
        public string? ScoreContext { get => scoreContext; set => scoreContext = value; }

        private bool officialRecordEnabled;
        [AppliedWithChunk<Chunk03090012>]
        public bool OfficialRecordEnabled { get => officialRecordEnabled; set => officialRecordEnabled = value; }

        [Chunk(0x03090000, "map groups")]
        public partial class Chunk03090000 : Chunk<CGameCtnCampaign>
        {
            public override uint Id => 0x03090000;


            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.ListNodeRef_deprec<CGameCtnChallengeGroup>(ref n.challengeGroups!);
            }
        }

        [Chunk(0x03090001)]
        public partial class Chunk03090001 : Chunk<CGameCtnCampaign>
        {
            public override uint Id => 0x03090001;

            public int U01;

            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                n.CollectionId = rw.Id(n.CollectionId);
                rw.Int32(ref U01);
                if (U01>0)
                {
                    throw new ("");
                }
            }
        }

        [Chunk(0x03090002)]
        public partial class Chunk03090002 : Chunk<CGameCtnCampaign>
        {
            public override uint Id => 0x03090002;

            public int U01;

            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.Id(ref n.iconId);
                rw.Int32(ref U01);
                rw.Int32(ref U01);
                rw.Int32(ref U01);
                rw.Int32(ref U01);
                rw.Int32(ref U01);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03090003)]
        public partial class Chunk03090003 : Chunk<CGameCtnCampaign>
        {
            public override uint Id => 0x03090003;

            public bool U01;

            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.String(ref n.name);
                rw.EnumInt32<EType>(ref n.type);
                rw.Boolean(ref n.isInternal);
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x03090004)]
        public partial class Chunk03090004 : Chunk<CGameCtnCampaign>
        {
            public override uint Id => 0x03090004;

            public bool U01;
            public bool U02;

            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.String(ref n.name);
                rw.EnumInt32<EType>(ref n.type);
                rw.Boolean(ref n.isInternal);
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
            }
        }

        [Chunk(0x03090005)]
        public partial class Chunk03090005 : Chunk<CGameCtnCampaign>
        {
            public override uint Id => 0x03090005;

            public bool U01;

            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x03090006, "campaign ID")]
        public partial class Chunk03090006 : Chunk<CGameCtnCampaign>
        {
            public override uint Id => 0x03090006;


            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.Id(ref n.campaignId);
            }
        }

        [Chunk(0x03090007)]
        public partial class Chunk03090007 : Chunk<CGameCtnCampaign>
        {
            public override uint Id => 0x03090007;

            public int U01;

            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U01);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03090008)]
        public partial class Chunk03090008 : Chunk<CGameCtnCampaign>
        {
            public override uint Id => 0x03090008;

            public int U01;

            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x03090009, "collection ID")]
        public partial class Chunk03090009 : SkippableChunk<CGameCtnCampaign>
        {
            public override uint Id => 0x03090009;

            public byte U01;

            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.Byte(ref U01);
                n.CollectionId = rw.Id(n.CollectionId);
            }
        }

        [Chunk(0x0309000A, "index")]
        public partial class Chunk0309000A : SkippableChunk<CGameCtnCampaign>
        {
            public override uint Id => 0x0309000A;


            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.index);
            }
        }

        [Chunk(0x0309000B, "unlocked by campaign")]
        public partial class Chunk0309000B : SkippableChunk<CGameCtnCampaign>
        {
            public override uint Id => 0x0309000B;

            public int U01;

            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.String(ref n.unlockedByCampaign);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0309000C, "icon ID")]
        public partial class Chunk0309000C : SkippableChunk<CGameCtnCampaign>
        {
            public override uint Id => 0x0309000C;


            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.Id(ref n.iconId);
            }
        }

        [Chunk(0x0309000D, "unlock type")]
        public partial class Chunk0309000D : Chunk<CGameCtnCampaign>
        {
            public override uint Id => 0x0309000D;


            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EUnlockType>(ref n.unlockType);
            }
        }

        [Chunk(0x0309000E, "required players count")]
        public partial class Chunk0309000E : Chunk<CGameCtnCampaign>
        {
            public override uint Id => 0x0309000E;


            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.EnumInt32<ERequiredPlayersCount>(ref n.requiredPlayersCount);
            }
        }

        [Chunk(0x0309000F, "name")]
        public partial class Chunk0309000F : SkippableChunk<CGameCtnCampaign>
        {
            public override uint Id => 0x0309000F;

            public int U01;

            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.String(ref n.name);
                rw.Int32(ref U01);
                rw.EnumInt32<EType>(ref n.type);
            }
        }

        [Chunk(0x03090010, "mode script name")]
        public partial class Chunk03090010 : Chunk<CGameCtnCampaign>, IVersionable
        {
            public override uint Id => 0x03090010;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref n.modeScriptName);
            }
        }

        [Chunk(0x03090012, "official mode")]
        public partial class Chunk03090012 : SkippableChunk<CGameCtnCampaign>, IVersionable
        {
            public override uint Id => 0x03090012;

            public int Version { get; set; }

            public int? U01;
            public string? U02;
            public string? U03;
            public string? U04;
            public bool? U05;
            public bool? U06;

            public override void ReadWrite(CGameCtnCampaign n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 1)
                {
                    rw.String(ref n.scoreContext);
                }
                if (Version >= 2)
                {
                    rw.Int32(ref U01);
                    rw.String(ref U02);
                    rw.String(ref U03);
                    rw.String(ref U04);
                }
                rw.Boolean(ref n.officialRecordEnabled);
                if (Version == 0)
                {
                    rw.Boolean(ref U05);
                    rw.Boolean(ref U06);
                }
            }
        }

        public enum ERequiredPlayersCount
        {
            SoloOnly,
            MultiOnly,
            DuoOnly,
            TrioOnly,
            QuatuorOnly,
            All,
        }

        public enum EUnlockType
        {
            ByRow,
            ByColumn,
            Custom,
        }

        public enum EType
        {
            None,
            Race,
            Puzzle,
            Survival,
            Platform,
            Stunts,
            Training,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03090000 => new Chunk03090000(),
            0x03090001 => new Chunk03090001(),
            0x03090002 => new Chunk03090002(),
            0x03090003 => new Chunk03090003(),
            0x03090004 => new Chunk03090004(),
            0x03090005 => new Chunk03090005(),
            0x03090006 => new Chunk03090006(),
            0x03090007 => new Chunk03090007(),
            0x03090008 => new Chunk03090008(),
            0x03090009 => new Chunk03090009(),
            0x0309000A => new Chunk0309000A(),
            0x0309000B => new Chunk0309000B(),
            0x0309000C => new Chunk0309000C(),
            0x0309000D => new Chunk0309000D(),
            0x0309000E => new Chunk0309000E(),
            0x0309000F => new Chunk0309000F(),
            0x03090010 => new Chunk03090010(),
            0x03090012 => new Chunk03090012(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0307D000)]
    public partial class CGameCtnMediaBlockUi : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x0307D000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private CControlContainer? userInterface;
        [AppliedWithChunk<Chunk0307D000>]
        public CControlContainer? UserInterface { get => userInterface; set => userInterface = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk0307D000>]
        [AppliedWithChunk<Chunk0307D001>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk0307D000>]
        [AppliedWithChunk<Chunk0307D001>]
        public TimeSingle End { get => end; set => end = value; }

        [Chunk(0x0307D000)]
        public partial class Chunk0307D000 : Chunk<CGameCtnMediaBlockUi>
        {
            public override uint Id => 0x0307D000;


            public override void ReadWrite(CGameCtnMediaBlockUi n, GbxReaderWriter rw)
            {
                rw.NodeRef<CControlContainer>(ref n.userInterface);
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
            }
        }

        [Chunk(0x0307D001)]
        public partial class Chunk0307D001 : Chunk<CGameCtnMediaBlockUi>
        {
            public override uint Id => 0x0307D001;


            public override void ReadWrite(CGameCtnMediaBlockUi n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0307D000 => new Chunk0307D000(),
            0x0307D001 => new Chunk0307D001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03038000)]
    public partial class CGameCtnDecoration : CGameCtnCollector, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03038000;

        private CGameCtnDecorationSize? decoSize;
        [AppliedWithChunk<Chunk03038011>]
        public CGameCtnDecorationSize? DecoSize { get => decoSizeFile?.GetNode(ref decoSize) ?? decoSize; set => decoSize = value; }
        private Components.GbxRefTableFile? decoSizeFile;
        public Components.GbxRefTableFile? DecoSizeFile { get => decoSizeFile; set => decoSizeFile = value; }
        public CGameCtnDecorationSize? GetDecoSize(GbxReadSettings settings = default, bool exceptions = false) => decoSizeFile?.GetNode(ref decoSize, settings, exceptions) ?? decoSize;

        private CGameCtnDecorationAudio? decoAudio;
        [AppliedWithChunk<Chunk03038012>]
        [AppliedWithChunk<Chunk03038019>]
        public CGameCtnDecorationAudio? DecoAudio { get => decoAudioFile?.GetNode(ref decoAudio) ?? decoAudio; set => decoAudio = value; }
        private Components.GbxRefTableFile? decoAudioFile;
        public Components.GbxRefTableFile? DecoAudioFile { get => decoAudioFile; set => decoAudioFile = value; }
        public CGameCtnDecorationAudio? GetDecoAudio(GbxReadSettings settings = default, bool exceptions = false) => decoAudioFile?.GetNode(ref decoAudio, settings, exceptions) ?? decoAudio;

        private CGameCtnDecorationMood? decoMood;
        [AppliedWithChunk<Chunk03038013>]
        public CGameCtnDecorationMood? DecoMood { get => decoMoodFile?.GetNode(ref decoMood) ?? decoMood; set => decoMood = value; }
        private Components.GbxRefTableFile? decoMoodFile;
        public Components.GbxRefTableFile? DecoMoodFile { get => decoMoodFile; set => decoMoodFile = value; }
        public CGameCtnDecorationMood? GetDecoMood(GbxReadSettings settings = default, bool exceptions = false) => decoMoodFile?.GetNode(ref decoMood, settings, exceptions) ?? decoMood;

        private CPlugDecoratorSolid? decoratorSolidWarp;
        [AppliedWithChunk<Chunk03038014>]
        public CPlugDecoratorSolid? DecoratorSolidWarp { get => decoratorSolidWarpFile?.GetNode(ref decoratorSolidWarp) ?? decoratorSolidWarp; set => decoratorSolidWarp = value; }
        private Components.GbxRefTableFile? decoratorSolidWarpFile;
        public Components.GbxRefTableFile? DecoratorSolidWarpFile { get => decoratorSolidWarpFile; set => decoratorSolidWarpFile = value; }
        public CPlugDecoratorSolid? GetDecoratorSolidWarp(GbxReadSettings settings = default, bool exceptions = false) => decoratorSolidWarpFile?.GetNode(ref decoratorSolidWarp, settings, exceptions) ?? decoratorSolidWarp;

        private CGameCtnDecorationTerrainModifier? terrainModifierCovered;
        [AppliedWithChunk<Chunk03038015>]
        public CGameCtnDecorationTerrainModifier? TerrainModifierCovered { get => terrainModifierCoveredFile?.GetNode(ref terrainModifierCovered) ?? terrainModifierCovered; set => terrainModifierCovered = value; }
        private Components.GbxRefTableFile? terrainModifierCoveredFile;
        public Components.GbxRefTableFile? TerrainModifierCoveredFile { get => terrainModifierCoveredFile; set => terrainModifierCoveredFile = value; }
        public CGameCtnDecorationTerrainModifier? GetTerrainModifierCovered(GbxReadSettings settings = default, bool exceptions = false) => terrainModifierCoveredFile?.GetNode(ref terrainModifierCovered, settings, exceptions) ?? terrainModifierCovered;

        private CGameCtnDecorationTerrainModifier? terrainModifierBase;
        [AppliedWithChunk<Chunk03038016>]
        public CGameCtnDecorationTerrainModifier? TerrainModifierBase { get => terrainModifierBaseFile?.GetNode(ref terrainModifierBase) ?? terrainModifierBase; set => terrainModifierBase = value; }
        private Components.GbxRefTableFile? terrainModifierBaseFile;
        public Components.GbxRefTableFile? TerrainModifierBaseFile { get => terrainModifierBaseFile; set => terrainModifierBaseFile = value; }
        public CGameCtnDecorationTerrainModifier? GetTerrainModifierBase(GbxReadSettings settings = default, bool exceptions = false) => terrainModifierBaseFile?.GetNode(ref terrainModifierBase, settings, exceptions) ?? terrainModifierBase;

        private string? decorationZoneFrontierId;
        [AppliedWithChunk<Chunk03038017>]
        public string? DecorationZoneFrontierId { get => decorationZoneFrontierId; set => decorationZoneFrontierId = value; }

        private bool isWaterOutsidePlayField;
        [AppliedWithChunk<Chunk03038017>]
        public bool IsWaterOutsidePlayField { get => isWaterOutsidePlayField; set => isWaterOutsidePlayField = value; }

        private CPlugGameSkin? vehicleFxSkin;
        [AppliedWithChunk<Chunk03038018>]
        public CPlugGameSkin? VehicleFxSkin { get => vehicleFxSkinFile?.GetNode(ref vehicleFxSkin) ?? vehicleFxSkin; set => vehicleFxSkin = value; }
        private Components.GbxRefTableFile? vehicleFxSkinFile;
        public Components.GbxRefTableFile? VehicleFxSkinFile { get => vehicleFxSkinFile; set => vehicleFxSkinFile = value; }
        public CPlugGameSkin? GetVehicleFxSkin(GbxReadSettings settings = default, bool exceptions = false) => vehicleFxSkinFile?.GetNode(ref vehicleFxSkin, settings, exceptions) ?? vehicleFxSkin;

        private string? vehicleFxFolder;
        [AppliedWithChunk<Chunk03038018>]
        public string? VehicleFxFolder { get => vehicleFxFolder; set => vehicleFxFolder = value; }

        private CPlugSound? decoAudioAmbient;
        [AppliedWithChunk<Chunk03038019>]
        public CPlugSound? DecoAudioAmbient { get => decoAudioAmbientFile?.GetNode(ref decoAudioAmbient) ?? decoAudioAmbient; set => decoAudioAmbient = value; }
        private Components.GbxRefTableFile? decoAudioAmbientFile;
        public Components.GbxRefTableFile? DecoAudioAmbientFile { get => decoAudioAmbientFile; set => decoAudioAmbientFile = value; }
        public CPlugSound? GetDecoAudioAmbient(GbxReadSettings settings = default, bool exceptions = false) => decoAudioAmbientFile?.GetNode(ref decoAudioAmbient, settings, exceptions) ?? decoAudioAmbient;

        private CGameCtnDecorationMaterialModifiers? decoMaterialModifiers;
        [AppliedWithChunk<Chunk0303801A>]
        public CGameCtnDecorationMaterialModifiers? DecoMaterialModifiers { get => decoMaterialModifiers; set => decoMaterialModifiers = value; }

        private CGameCtnChallenge? decoMap;
        [AppliedWithChunk<Chunk0303801B>]
        public CGameCtnChallenge? DecoMap { get => decoMapFile?.GetNode(ref decoMap) ?? decoMap; set => decoMap = value; }
        private Components.GbxRefTableFile? decoMapFile;
        public Components.GbxRefTableFile? DecoMapFile { get => decoMapFile; set => decoMapFile = value; }
        public CGameCtnChallenge? GetDecoMap(GbxReadSettings settings = default, bool exceptions = false) => decoMapFile?.GetNode(ref decoMap, settings, exceptions) ?? decoMap;

        private CMwNod? decoMapLightMap;
        [AppliedWithChunk<Chunk0303801B>]
        public CMwNod? DecoMapLightMap { get => decoMapLightMap; set => decoMapLightMap = value; }

        [Chunk(0x03038000)]
        public partial class HeaderChunk03038000 : HeaderChunk<CGameCtnDecoration>
        {
            public override uint Id => 0x03038000;

        }

        [Chunk(0x03038001, "LightMap")]
        public partial class HeaderChunk03038001 : HeaderChunk<CGameCtnDecoration>, IVersionable
        {
            public override uint Id => 0x03038001;

            public int Version { get; set; }

            public int U01;

            public override void ReadWrite(CGameCtnDecoration n, GbxReaderWriter rw)
            {
                rw.VersionByte(this);
                rw.Int32(ref U01); // CHmsLightMap Tech
            }
        }

        [Chunk(0x03038011, "DecoSize")]
        public partial class Chunk03038011 : Chunk<CGameCtnDecoration>
        {
            public override uint Id => 0x03038011;


            public override void ReadWrite(CGameCtnDecoration n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnDecorationSize>(ref n.decoSize, ref n.decoSizeFile);
            }
        }

        [Chunk(0x03038012, "DecoAudio")]
        public partial class Chunk03038012 : Chunk<CGameCtnDecoration>
        {
            public override uint Id => 0x03038012;


            public override void ReadWrite(CGameCtnDecoration n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnDecorationAudio>(ref n.decoAudio, ref n.decoAudioFile);
            }
        }

        [Chunk(0x03038013, "DecoMood")]
        public partial class Chunk03038013 : Chunk<CGameCtnDecoration>
        {
            public override uint Id => 0x03038013;


            public override void ReadWrite(CGameCtnDecoration n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnDecorationMood>(ref n.decoMood, ref n.decoMoodFile);
            }
        }

        [Chunk(0x03038014, "DecoratorSolidWarp")]
        public partial class Chunk03038014 : Chunk<CGameCtnDecoration>
        {
            public override uint Id => 0x03038014;


            public override void ReadWrite(CGameCtnDecoration n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugDecoratorSolid>(ref n.decoratorSolidWarp, ref n.decoratorSolidWarpFile);
            }
        }

        [Chunk(0x03038015, "TerrainModifierCovered")]
        public partial class Chunk03038015 : Chunk<CGameCtnDecoration>
        {
            public override uint Id => 0x03038015;


            public override void ReadWrite(CGameCtnDecoration n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnDecorationTerrainModifier>(ref n.terrainModifierCovered, ref n.terrainModifierCoveredFile);
            }
        }

        [Chunk(0x03038016, "TerrainModifierBase")]
        public partial class Chunk03038016 : Chunk<CGameCtnDecoration>
        {
            public override uint Id => 0x03038016;


            public override void ReadWrite(CGameCtnDecoration n, GbxReaderWriter rw)
            {
                rw.NodeRef<CGameCtnDecorationTerrainModifier>(ref n.terrainModifierBase, ref n.terrainModifierBaseFile);
            }
        }

        [Chunk(0x03038017)]
        public partial class Chunk03038017 : Chunk<CGameCtnDecoration>, IVersionable
        {
            public override uint Id => 0x03038017;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnDecoration n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Id(ref n.decorationZoneFrontierId);
                if (Version >= 1)
                {
                    rw.Boolean(ref n.isWaterOutsidePlayField);
                }
            }
        }

        [Chunk(0x03038018)]
        public partial class Chunk03038018 : Chunk<CGameCtnDecoration>, IVersionable
        {
            public override uint Id => 0x03038018;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnDecoration n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CPlugGameSkin>(ref n.vehicleFxSkin, ref n.vehicleFxSkinFile);
                rw.String(ref n.vehicleFxFolder);
            }
        }

        [Chunk(0x03038019)]
        public partial class Chunk03038019 : Chunk<CGameCtnDecoration>, IVersionable
        {
            public override uint Id => 0x03038019;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnDecoration n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CGameCtnDecorationAudio>(ref n.decoAudio, ref n.decoAudioFile);
                if (Version >= 1)
                {
                    rw.NodeRef<CPlugSound>(ref n.decoAudioAmbient, ref n.decoAudioAmbientFile);
                }
            }
        }

        [Chunk(0x0303801A)]
        public partial class Chunk0303801A : Chunk<CGameCtnDecoration>, IVersionable
        {
            public override uint Id => 0x0303801A;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnDecoration n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CGameCtnDecorationMaterialModifiers>(ref n.decoMaterialModifiers);
            }
        }

        [Chunk(0x0303801B)]
        public partial class Chunk0303801B : Chunk<CGameCtnDecoration>, IVersionable
        {
            public override uint Id => 0x0303801B;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnDecoration n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CGameCtnChallenge>(ref n.decoMap, ref n.decoMapFile);
                if (Version >= 1)
                {
                    rw.NodeRef<CMwNod>(ref n.decoMapLightMap); // Deco.LightMap.Gbx of the DecoMap like from cache - zip with LightMapCache.Gbx inside
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03038011 => new Chunk03038011(),
            0x03038012 => new Chunk03038012(),
            0x03038013 => new Chunk03038013(),
            0x03038014 => new Chunk03038014(),
            0x03038015 => new Chunk03038015(),
            0x03038016 => new Chunk03038016(),
            0x03038017 => new Chunk03038017(),
            0x03038018 => new Chunk03038018(),
            0x03038019 => new Chunk03038019(),
            0x0303801A => new Chunk0303801A(),
            0x0303801B => new Chunk0303801B(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03028000)]
    public partial class CGameNetOnlineMessage : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03028000;

        private string? receiverLogin;
        [AppliedWithChunk<Chunk03028000>]
        public string? ReceiverLogin { get => receiverLogin; set => receiverLogin = value; }

        private string? senderLogin;
        [AppliedWithChunk<Chunk03028000>]
        public string? SenderLogin { get => senderLogin; set => senderLogin = value; }

        private string? subject;
        [AppliedWithChunk<Chunk03028000>]
        public string? Subject { get => subject; set => subject = value; }

        private int donation;
        [AppliedWithChunk<Chunk03028000>]
        public int Donation { get => donation; set => donation = value; }

        private DateTime? date;
        [AppliedWithChunk<Chunk03028000>]
        public DateTime? Date { get => date; set => date = value; }

        [Chunk(0x03028000)]
        public partial class Chunk03028000 : Chunk<CGameNetOnlineMessage>
        {
            public override uint Id => 0x03028000;

            public bool U01;

            public override void ReadWrite(CGameNetOnlineMessage n, GbxReaderWriter rw)
            {
                rw.String(ref n.receiverLogin);
                rw.String(ref n.senderLogin);
                rw.String(ref n.subject);
                rw.String(ref n.message);
                rw.Int32(ref n.donation);
                rw.Boolean(ref U01);
                rw.SystemTime(ref n.date);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03028000 => new Chunk03028000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03084000)]
    public partial class CGameCtnMediaBlockCameraGame : CGameCtnMediaBlockCamera, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x03084000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk03084000>]
        [AppliedWithChunk<Chunk03084001>]
        [AppliedWithChunk<Chunk03084003>]
        [AppliedWithChunk<Chunk03084004>]
        [AppliedWithChunk<Chunk03084005>]
        [AppliedWithChunk<Chunk03084006>]
        [AppliedWithChunk<Chunk03084007>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk03084000>]
        [AppliedWithChunk<Chunk03084001>]
        [AppliedWithChunk<Chunk03084003>]
        [AppliedWithChunk<Chunk03084004>]
        [AppliedWithChunk<Chunk03084005>]
        [AppliedWithChunk<Chunk03084006>]
        [AppliedWithChunk<Chunk03084007>]
        public TimeSingle End { get => end; set => end = value; }

        private EGameCamOld? gameCamOld;
        [AppliedWithChunk<Chunk03084000>]
        [AppliedWithChunk<Chunk03084001>]
        public EGameCamOld? GameCamOld { get => gameCamOld; set => gameCamOld = value; }

        private int clipEntId;
        [AppliedWithChunk<Chunk03084001>]
        [AppliedWithChunk<Chunk03084003>]
        [AppliedWithChunk<Chunk03084004>]
        [AppliedWithChunk<Chunk03084005>]
        [AppliedWithChunk<Chunk03084006>]
        [AppliedWithChunk<Chunk03084007>]
        public int ClipEntId { get => clipEntId; set => clipEntId = value; }

        private string? gameCamId;
        [AppliedWithChunk<Chunk03084003>]
        [AppliedWithChunk<Chunk03084004>]
        [AppliedWithChunk<Chunk03084005>]
        [AppliedWithChunk<Chunk03084006>]
        [AppliedWithChunk<Chunk03084007>]
        public string? GameCamId { get => gameCamId; set => gameCamId = value; }

        private Vec3 camPosition;
        [AppliedWithChunk<Chunk03084004>]
        [AppliedWithChunk<Chunk03084005>]
        [AppliedWithChunk<Chunk03084006>]
        [AppliedWithChunk<Chunk03084007>]
        public Vec3 CamPosition { get => camPosition; set => camPosition = value; }

        private Vec3 camPitchYawRoll;
        [AppliedWithChunk<Chunk03084004>]
        [AppliedWithChunk<Chunk03084005>]
        [AppliedWithChunk<Chunk03084006>]
        [AppliedWithChunk<Chunk03084007>]
        public Vec3 CamPitchYawRoll { get => camPitchYawRoll; set => camPitchYawRoll = value; }

        private float camFov = 90;
        [AppliedWithChunk<Chunk03084004>]
        [AppliedWithChunk<Chunk03084005>]
        [AppliedWithChunk<Chunk03084006>]
        [AppliedWithChunk<Chunk03084007>]
        public float CamFov { get => camFov; set => camFov = value; }

        private float camNearClipPlane = -1;
        [AppliedWithChunk<Chunk03084004>]
        [AppliedWithChunk<Chunk03084005>]
        [AppliedWithChunk<Chunk03084006>]
        [AppliedWithChunk<Chunk03084007>]
        public float CamNearClipPlane { get => camNearClipPlane; set => camNearClipPlane = value; }

        private float camFarClipPlane = -1;
        [AppliedWithChunk<Chunk03084004>]
        [AppliedWithChunk<Chunk03084005>]
        [AppliedWithChunk<Chunk03084006>]
        [AppliedWithChunk<Chunk03084007>]
        public float CamFarClipPlane { get => camFarClipPlane; set => camFarClipPlane = value; }

        private EGameCam gameCam;
        [AppliedWithChunk<Chunk03084007>]
        public EGameCam GameCam { get => gameCam; set => gameCam = value; }

        [Chunk(0x03084000)]
        public partial class Chunk03084000 : Chunk<CGameCtnMediaBlockCameraGame>
        {
            public override uint Id => 0x03084000;


            public override void ReadWrite(CGameCtnMediaBlockCameraGame n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                rw.EnumInt32<EGameCamOld>(ref n.gameCamOld);
            }
        }

        [Chunk(0x03084001)]
        public partial class Chunk03084001 : Chunk03084000
        {
            public override uint Id => 0x03084001;


            public override void ReadWrite(CGameCtnMediaBlockCameraGame n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.Int32(ref n.clipEntId);
            }
        }

        [Chunk(0x03084003)]
        public partial class Chunk03084003 : Chunk<CGameCtnMediaBlockCameraGame>
        {
            public override uint Id => 0x03084003;


            public override void ReadWrite(CGameCtnMediaBlockCameraGame n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                rw.Id(ref n.gameCamId);
                rw.Int32(ref n.clipEntId);
            }
        }

        [Chunk(0x03084004)]
        public partial class Chunk03084004 : Chunk03084003
        {
            public override uint Id => 0x03084004;

            public float U01;
            public float U02;

            public override void ReadWrite(CGameCtnMediaBlockCameraGame n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.Vec3(ref n.camPosition);
                rw.Vec3(ref n.camPitchYawRoll);
                rw.Single(ref n.camFov);
                rw.Single(ref U01); // always 10
                rw.Single(ref U02); // depth? 0 or 0.02
                rw.Single(ref n.camNearClipPlane);
                rw.Single(ref n.camFarClipPlane);
            }
        }

        [Chunk(0x03084005)]
        public partial class Chunk03084005 : Chunk03084004
        {
            public override uint Id => 0x03084005;

            public bool U03;

            public override void ReadWrite(CGameCtnMediaBlockCameraGame n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.Boolean(ref U03);
            }
        }

        [Chunk(0x03084006)]
        public partial class Chunk03084006 : Chunk03084005
        {
            public override uint Id => 0x03084006;

            public bool U04;

            public override void ReadWrite(CGameCtnMediaBlockCameraGame n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.Boolean(ref U04);
            }
        }

        [Chunk(0x03084007)]
        public partial class Chunk03084007 : Chunk<CGameCtnMediaBlockCameraGame>, IVersionable
        {
            public override uint Id => 0x03084007;

            public int Version { get; set; }

            public float U01;
            public float U02;
            public bool U03;
            public bool U04;
            public bool U05;
            public float U06;
            public int U07;

            public override void ReadWrite(CGameCtnMediaBlockCameraGame n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                if (Version <= 1)
                {
                    rw.Id(ref n.gameCamId);
                }
                if (Version >= 2)
                {
                    rw.EnumInt32<EGameCam>(ref n.gameCam);
                }
                rw.Int32(ref n.clipEntId);
                rw.Vec3(ref n.camPosition);
                rw.Vec3(ref n.camPitchYawRoll);
                rw.Single(ref n.camFov);
                rw.Single(ref U01); // always 10
                rw.Single(ref U02); // depth? 0 or 0.02
                rw.Single(ref n.camNearClipPlane);
                rw.Single(ref n.camFarClipPlane);
                rw.Boolean(ref U03);
                rw.Boolean(ref U04);
                rw.Boolean(ref U05);
                if (Version >= 1)
                {
                    rw.Single(ref U06);
                    if (Version >= 3)
                    {
                        rw.Int32(ref U07);
                    }
                }
            }
        }

        public enum EGameCamOld
        {
            Behind,
            Close,
            Internal,
            Orbital,
        }

        public enum EGameCam
        {
            Default,
            Internal,
            External,
            Helico,
            Free,
            Spectator,
            External_2,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03084000 => new Chunk03084000(),
            0x03084001 => new Chunk03084001(),
            0x03084003 => new Chunk03084003(),
            0x03084004 => new Chunk03084004(),
            0x03084005 => new Chunk03084005(),
            0x03084006 => new Chunk03084006(),
            0x03084007 => new Chunk03084007(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0303D000)]
    public partial class CGameAdvertising : CGameNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0303D000;

        private External<CMwNod>[]? files;
        [AppliedWithChunk<Chunk0303D001>]
        public External<CMwNod>[]? Files { get => files; set => files = value; }

        private External<CMwNod>[]? filesOrig;
        [AppliedWithChunk<Chunk0303D002>]
        public External<CMwNod>[]? FilesOrig { get => filesOrig; set => filesOrig = value; }

        private EMode mode;
        [AppliedWithChunk<Chunk0303D003>]
        public EMode Mode { get => mode; set => mode = value; }

        private string? radial_Config;
        [AppliedWithChunk<Chunk0303D004>]
        public string? Radial_Config { get => radial_Config; set => radial_Config = value; }

        [Chunk(0x0303D001)]
        public partial class Chunk0303D001 : Chunk<CGameAdvertising>
        {
            public override uint Id => 0x0303D001;


            public override void ReadWrite(CGameAdvertising n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef<CMwNod>(ref n.files!);
            }
        }

        [Chunk(0x0303D002)]
        public partial class Chunk0303D002 : Chunk<CGameAdvertising>
        {
            public override uint Id => 0x0303D002;


            public override void ReadWrite(CGameAdvertising n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef<CMwNod>(ref n.filesOrig!);
            }
        }

        [Chunk(0x0303D003)]
        public partial class Chunk0303D003 : Chunk<CGameAdvertising>
        {
            public override uint Id => 0x0303D003;


            public override void ReadWrite(CGameAdvertising n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EMode>(ref n.mode);
            }
        }

        [Chunk(0x0303D004)]
        public partial class Chunk0303D004 : Chunk<CGameAdvertising>
        {
            public override uint Id => 0x0303D004;


            public override void ReadWrite(CGameAdvertising n, GbxReaderWriter rw)
            {
                rw.String(ref n.radial_Config);
            }
        }

        public enum EMode
        {
            Environement,
            Vehicle,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0303D001 => new Chunk0303D001(),
            0x0303D002 => new Chunk0303D002(),
            0x0303D003 => new Chunk0303D003(),
            0x0303D004 => new Chunk0303D004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03085000)]
    public partial class CGameCtnMediaBlockTime : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x03085000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private List<Key>? keys;
        [AppliedWithChunk<Chunk03085000>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        [Chunk(0x03085000)]
        public partial class Chunk03085000 : Chunk<CGameCtnMediaBlockTime>
        {
            public override uint Id => 0x03085000;


            public override void ReadWrite(CGameCtnMediaBlockTime n, GbxReaderWriter rw)
            {
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float timeValue;
            public float TimeValue { get => timeValue; set => timeValue = value; }

            private float tangent;
            public float Tangent { get => tangent; set => tangent = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref timeValue);
                rw.Single(ref tangent);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03085000 => new Chunk03085000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x03168000)]
    public partial class CGamePodiumInfo : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x03168000;

        private External<CMwNod>[]? mediaClipFids;
        [AppliedWithChunk<Chunk03168000>]
        public External<CMwNod>[]? MediaClipFids { get => mediaClipFids; set => mediaClipFids = value; }

        [Chunk(0x03168000)]
        public partial class Chunk03168000 : Chunk<CGamePodiumInfo>, IVersionable
        {
            public override uint Id => 0x03168000;

            public int Version { get; set; }


            public override void ReadWrite(CGamePodiumInfo n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.ArrayNodeRef<CMwNod>(ref n.mediaClipFids!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x03168000 => new Chunk03168000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x030A7000)]
    public partial class CGameCtnMediaBlockSound : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasKeys
    {
        [Hexadecimal] public static new uint Id => 0x030A7000;
        IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];

        private PackDesc? sound;
        [AppliedWithChunk<Chunk030A7001>]
        [AppliedWithChunk<Chunk030A7004>]
        public PackDesc? Sound { get => sound; set => sound = value; }

        private List<Key>? keys;
        [AppliedWithChunk<Chunk030A7001>]
        [AppliedWithChunk<Chunk030A7004>]
        public List<Key>? Keys { get => keys; set => keys = value; }

        private int playCount;
        [AppliedWithChunk<Chunk030A7002>]
        [AppliedWithChunk<Chunk030A7003>]
        public int PlayCount { get => playCount; set => playCount = value; }

        private bool isLooping;
        [AppliedWithChunk<Chunk030A7002>]
        [AppliedWithChunk<Chunk030A7003>]
        public bool IsLooping { get => isLooping; set => isLooping = value; }

        private bool isMusic;
        [AppliedWithChunk<Chunk030A7003>]
        public bool IsMusic { get => isMusic; set => isMusic = value; }

        private bool stopWithClip;
        [AppliedWithChunk<Chunk030A7003>]
        public bool StopWithClip { get => stopWithClip; set => stopWithClip = value; }

        private bool audioToSpeech;
        [AppliedWithChunk<Chunk030A7003>]
        public bool AudioToSpeech { get => audioToSpeech; set => audioToSpeech = value; }

        private int audioToSpeechTarget;
        [AppliedWithChunk<Chunk030A7003>]
        public int AudioToSpeechTarget { get => audioToSpeechTarget; set => audioToSpeechTarget = value; }

        [Chunk(0x030A7001)]
        public partial class Chunk030A7001 : Chunk<CGameCtnMediaBlockSound>
        {
            public override uint Id => 0x030A7001;


            public override void ReadWrite(CGameCtnMediaBlockSound n, GbxReaderWriter rw)
            {
                rw.PackDesc(ref n.sound);
                rw.ListReadableWritable<Key>(ref n.keys!);
            }
        }

        [Chunk(0x030A7002)]
        public partial class Chunk030A7002 : Chunk<CGameCtnMediaBlockSound>
        {
            public override uint Id => 0x030A7002;


            public override void ReadWrite(CGameCtnMediaBlockSound n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.playCount);
                rw.Boolean(ref n.isLooping);
            }
        }

        [Chunk(0x030A7003)]
        public partial class Chunk030A7003 : Chunk<CGameCtnMediaBlockSound>, IVersionable
        {
            public override uint Id => 0x030A7003;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockSound n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.playCount);
                rw.Boolean(ref n.isLooping);
                rw.Boolean(ref n.isMusic);
                if (Version >= 1)
                {
                    rw.Boolean(ref n.stopWithClip);
                    if (Version >= 2)
                    {
                        rw.Boolean(ref n.audioToSpeech);
                        rw.Int32(ref n.audioToSpeechTarget);
                    }
                }
            }
        }

        [Chunk(0x030A7004)]
        public partial class Chunk030A7004 : Chunk<CGameCtnMediaBlockSound>, IVersionable
        {
            public override uint Id => 0x030A7004;

            public int Version { get; set; }


            public override void ReadWrite(CGameCtnMediaBlockSound n, GbxReaderWriter rw)
            {
                rw.PackDesc(ref n.sound);
                rw.VersionInt32(this);
                rw.ListReadableWritable<Key>(ref n.keys!, version: Version);
            }
        }

        public sealed partial class Key : IKey, IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private float volume;
            public float Volume { get => volume; set => volume = value; }

            private float pan;
            public float Pan { get => pan; set => pan = value; }

            private Vec3 position;
            public Vec3 Position { get => position; set => position = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.TimeSingle(ref time);
                rw.Single(ref volume);
                rw.Single(ref pan);
                if (v >= 1)
                {
                    rw.Vec3(ref position);
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x030A7001 => new Chunk030A7001(),
            0x030A7002 => new Chunk030A7002(),
            0x030A7003 => new Chunk030A7003(),
            0x030A7004 => new Chunk030A7004(),
            _ => base.NewChunk(chunkId),
        };
    }

}
