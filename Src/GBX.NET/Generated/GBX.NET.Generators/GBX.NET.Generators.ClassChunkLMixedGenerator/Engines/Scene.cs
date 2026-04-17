namespace GBX.NET.Engines.Scene
{
    [Class(0x0A083000)]
    public partial class CSceneVehicleCarMarksSamples : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A083000;

        private uint[]? stops;
        [AppliedWithChunk<Chunk0A083002>]
        public uint[]? Stops { get => stops; set => stops = value; }

        private string? name;
        [AppliedWithChunk<Chunk0A083003>]
        public string? Name { get => name; set => name = value; }

        private bool disabled;
        [AppliedWithChunk<Chunk0A083004>]
        public bool Disabled { get => disabled; set => disabled = value; }

        private Sample[]? samples;
        [AppliedWithChunk<Chunk0A083006>]
        public Sample[]? Samples { get => samples; set => samples = value; }

        [Chunk(0x0A083002)]
        public partial class Chunk0A083002 : Chunk<CSceneVehicleCarMarksSamples>
        {
            public override uint Id => 0x0A083002;


            public override void ReadWrite(CSceneVehicleCarMarksSamples n, GbxReaderWriter rw)
            {
                rw.Array<uint>(ref n.stops!);
            }
        }

        [Chunk(0x0A083003)]
        public partial class Chunk0A083003 : Chunk<CSceneVehicleCarMarksSamples>
        {
            public override uint Id => 0x0A083003;


            public override void ReadWrite(CSceneVehicleCarMarksSamples n, GbxReaderWriter rw)
            {
                rw.String(ref n.name);
            }
        }

        [Chunk(0x0A083004)]
        public partial class Chunk0A083004 : Chunk<CSceneVehicleCarMarksSamples>
        {
            public override uint Id => 0x0A083004;


            public override void ReadWrite(CSceneVehicleCarMarksSamples n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.disabled);
            }
        }

        [Chunk(0x0A083006)]
        public partial class Chunk0A083006 : Chunk<CSceneVehicleCarMarksSamples>, IVersionable
        {
            public override uint Id => 0x0A083006;

            public int Version { get; set; }


            public override void ReadWrite(CSceneVehicleCarMarksSamples n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version >= 1)
                {
                    throw new ("");
                }
                rw.ArrayReadableWritable<Sample>(ref n.samples!);
            }
        }

        public sealed partial class Sample : IReadableWritable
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

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A083002 => new Chunk0A083002(),
            0x0A083003 => new Chunk0A083003(),
            0x0A083004 => new Chunk0A083004(),
            0x0A083006 => new Chunk0A083006(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A007000)]
    public partial class CSceneLocation : CSceneObject, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A007000;
    }

    [Class(0x0A060000)]
    public partial class CSceneVehicle : CSceneMobil, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A060000;

        private CPlugVehiclePhyTunings? vehicleTunings;
        [AppliedWithChunk<Chunk0A060000>]
        public CPlugVehiclePhyTunings? VehicleTunings { get => vehicleTuningsFile?.GetNode(ref vehicleTunings) ?? vehicleTunings; set => vehicleTunings = value; }
        private Components.GbxRefTableFile? vehicleTuningsFile;
        public Components.GbxRefTableFile? VehicleTuningsFile { get => vehicleTuningsFile; set => vehicleTuningsFile = value; }
        public CPlugVehiclePhyTunings? GetVehicleTunings(GbxReadSettings settings = default, bool exceptions = false) => vehicleTuningsFile?.GetNode(ref vehicleTunings, settings, exceptions) ?? vehicleTunings;

        private CMwRefBuffer? vehicleMaterials;
        [AppliedWithChunk<Chunk0A060000>]
        public CMwRefBuffer? VehicleMaterials { get => vehicleMaterialsFile?.GetNode(ref vehicleMaterials) ?? vehicleMaterials; set => vehicleMaterials = value; }
        private Components.GbxRefTableFile? vehicleMaterialsFile;
        public Components.GbxRefTableFile? VehicleMaterialsFile { get => vehicleMaterialsFile; set => vehicleMaterialsFile = value; }
        public CMwRefBuffer? GetVehicleMaterials(GbxReadSettings settings = default, bool exceptions = false) => vehicleMaterialsFile?.GetNode(ref vehicleMaterials, settings, exceptions) ?? vehicleMaterials;

        private CSceneVehicleEnvironment? environment;
        [AppliedWithChunk<Chunk0A060000>]
        public CSceneVehicleEnvironment? Environment { get => environment; set => environment = value; }

        private CPlugVehicleVisModelShared? vehicleStruct;
        [AppliedWithChunk<Chunk0A060000>]
        public CPlugVehicleVisModelShared? VehicleStruct { get => vehicleStructFile?.GetNode(ref vehicleStruct) ?? vehicleStruct; set => vehicleStruct = value; }
        private Components.GbxRefTableFile? vehicleStructFile;
        public Components.GbxRefTableFile? VehicleStructFile { get => vehicleStructFile; set => vehicleStructFile = value; }
        public CPlugVehicleVisModelShared? GetVehicleStruct(GbxReadSettings settings = default, bool exceptions = false) => vehicleStructFile?.GetNode(ref vehicleStruct, settings, exceptions) ?? vehicleStruct;

        [Chunk(0x0A060000)]
        public partial class Chunk0A060000 : Chunk<CSceneVehicle>
        {
            public override uint Id => 0x0A060000;

            public CMwNod? U01;

            public override void ReadWrite(CSceneVehicle n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugVehiclePhyTunings>(ref n.vehicleTunings, ref n.vehicleTuningsFile);
                rw.NodeRef<CMwRefBuffer>(ref n.vehicleMaterials, ref n.vehicleMaterialsFile);
                rw.NodeRef<CSceneVehicleEnvironment>(ref n.environment);
                rw.NodeRef<CMwNod>(ref U01);
                rw.NodeRef<CPlugVehicleVisModelShared>(ref n.vehicleStruct, ref n.vehicleStructFile);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A060000 => new Chunk0A060000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A003000)]
    public partial class CSceneLayout : CScene, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A003000;

        private float cameraFarZ;
        [AppliedWithChunk<Chunk0A003010>]
        [AppliedWithChunk<Chunk0A00301C>]
        public float CameraFarZ { get => cameraFarZ; set => cameraFarZ = value; }

        private Vec3 cameraClearColor;
        [AppliedWithChunk<Chunk0A003010>]
        public Vec3 CameraClearColor { get => cameraClearColor; set => cameraClearColor = value; }

        private CSceneSector[]? sectors;
        [AppliedWithChunk<Chunk0A003018>]
        [AppliedWithChunk<Chunk0A00301B>]
        public CSceneSector[]? Sectors { get => sectors; set => sectors = value; }

        private SceneMobil[]? scene;
        [AppliedWithChunk<Chunk0A003018>]
        [AppliedWithChunk<Chunk0A00301B>]
        public SceneMobil[]? Scene { get => scene; set => scene = value; }

        private SceneLoc[]? sceneLocations;
        [AppliedWithChunk<Chunk0A003018>]
        [AppliedWithChunk<Chunk0A00301B>]
        public SceneLoc[]? SceneLocations { get => sceneLocations; set => sceneLocations = value; }

        private External<CSceneLight>[]? lights;
        [AppliedWithChunk<Chunk0A003018>]
        [AppliedWithChunk<Chunk0A00301B>]
        public External<CSceneLight>[]? Lights { get => lights; set => lights = value; }

        private SceneLoc[]? lightLocations;
        [AppliedWithChunk<Chunk0A003018>]
        [AppliedWithChunk<Chunk0A00301B>]
        public SceneLoc[]? LightLocations { get => lightLocations; set => lightLocations = value; }

        private CSceneObject[]? sounds;
        [AppliedWithChunk<Chunk0A003018>]
        [AppliedWithChunk<Chunk0A00301B>]
        public CSceneObject[]? Sounds { get => sounds; set => sounds = value; }

        private SceneLoc[]? soundLocations;
        [AppliedWithChunk<Chunk0A003018>]
        [AppliedWithChunk<Chunk0A00301B>]
        public SceneLoc[]? SoundLocations { get => soundLocations; set => soundLocations = value; }

        private CSceneObject[]? locations;
        [AppliedWithChunk<Chunk0A003018>]
        [AppliedWithChunk<Chunk0A00301B>]
        public CSceneObject[]? Locations { get => locations; set => locations = value; }

        private SceneLoc[]? locationLocations;
        [AppliedWithChunk<Chunk0A003018>]
        [AppliedWithChunk<Chunk0A00301B>]
        public SceneLoc[]? LocationLocations { get => locationLocations; set => locationLocations = value; }

        private CSceneObject[]? fields;
        [AppliedWithChunk<Chunk0A003018>]
        public CSceneObject[]? Fields { get => fields; set => fields = value; }

        private SceneLoc[]? fieldLocations;
        [AppliedWithChunk<Chunk0A003018>]
        public SceneLoc[]? FieldLocations { get => fieldLocations; set => fieldLocations = value; }

        private CSceneGate[]? gates;
        [AppliedWithChunk<Chunk0A003018>]
        public CSceneGate[]? Gates { get => gates; set => gates = value; }

        private CScenePath[]? paths;
        [AppliedWithChunk<Chunk0A003018>]
        public CScenePath[]? Paths { get => paths; set => paths = value; }

        private CSceneTrafficGraph? trafficGraph;
        [AppliedWithChunk<Chunk0A003018>]
        public CSceneTrafficGraph? TrafficGraph { get => trafficGraph; set => trafficGraph = value; }

        private CSceneTrafficPath[]? trafficPaths;
        [AppliedWithChunk<Chunk0A003018>]
        public CSceneTrafficPath[]? TrafficPaths { get => trafficPaths; set => trafficPaths = value; }

        private CSceneFxNod? sceneFxNod;
        [AppliedWithChunk<Chunk0A003018>]
        [AppliedWithChunk<Chunk0A00301B>]
        [AppliedWithChunk<Chunk0A00301C>]
        public CSceneFxNod? SceneFxNod { get => sceneFxNodFile?.GetNode(ref sceneFxNod) ?? sceneFxNod; set => sceneFxNod = value; }
        private Components.GbxRefTableFile? sceneFxNodFile;
        public Components.GbxRefTableFile? SceneFxNodFile { get => sceneFxNodFile; set => sceneFxNodFile = value; }
        public CSceneFxNod? GetSceneFxNod(GbxReadSettings settings = default, bool exceptions = false) => sceneFxNodFile?.GetNode(ref sceneFxNod, settings, exceptions) ?? sceneFxNod;

        private CSceneObject[]? objects;
        [AppliedWithChunk<Chunk0A00301C>]
        public CSceneObject[]? Objects { get => objects; set => objects = value; }

        private Iso4[]? objectLocations;
        [AppliedWithChunk<Chunk0A00301C>]
        public Iso4[]? ObjectLocations { get => objectLocations; set => objectLocations = value; }

        private External<CPlugWeatherModel>[]? weatherModels;
        [AppliedWithChunk<Chunk0A00301C>]
        public External<CPlugWeatherModel>[]? WeatherModels { get => weatherModels; set => weatherModels = value; }

        private CPlugWeatherModel? weatherModel;
        [AppliedWithChunk<Chunk0A00301C>]
        public CPlugWeatherModel? WeatherModel { get => weatherModelFile?.GetNode(ref weatherModel) ?? weatherModel; set => weatherModel = value; }
        private Components.GbxRefTableFile? weatherModelFile;
        public Components.GbxRefTableFile? WeatherModelFile { get => weatherModelFile; set => weatherModelFile = value; }
        public CPlugWeatherModel? GetWeatherModel(GbxReadSettings settings = default, bool exceptions = false) => weatherModelFile?.GetNode(ref weatherModel, settings, exceptions) ?? weatherModel;

        private CPlugBitmap? bitmapWaterFog;
        [AppliedWithChunk<Chunk0A00301C>]
        public CPlugBitmap? BitmapWaterFog { get => bitmapWaterFogFile?.GetNode(ref bitmapWaterFog) ?? bitmapWaterFog; set => bitmapWaterFog = value; }
        private Components.GbxRefTableFile? bitmapWaterFogFile;
        public Components.GbxRefTableFile? BitmapWaterFogFile { get => bitmapWaterFogFile; set => bitmapWaterFogFile = value; }
        public CPlugBitmap? GetBitmapWaterFog(GbxReadSettings settings = default, bool exceptions = false) => bitmapWaterFogFile?.GetNode(ref bitmapWaterFog, settings, exceptions) ?? bitmapWaterFog;

        private CPlugBitmap? bitmapCubeReflectHardSpecA;
        [AppliedWithChunk<Chunk0A00301C>]
        public CPlugBitmap? BitmapCubeReflectHardSpecA { get => bitmapCubeReflectHardSpecAFile?.GetNode(ref bitmapCubeReflectHardSpecA) ?? bitmapCubeReflectHardSpecA; set => bitmapCubeReflectHardSpecA = value; }
        private Components.GbxRefTableFile? bitmapCubeReflectHardSpecAFile;
        public Components.GbxRefTableFile? BitmapCubeReflectHardSpecAFile { get => bitmapCubeReflectHardSpecAFile; set => bitmapCubeReflectHardSpecAFile = value; }
        public CPlugBitmap? GetBitmapCubeReflectHardSpecA(GbxReadSettings settings = default, bool exceptions = false) => bitmapCubeReflectHardSpecAFile?.GetNode(ref bitmapCubeReflectHardSpecA, settings, exceptions) ?? bitmapCubeReflectHardSpecA;

        private CPlugBitmap? bitmapCubeReflectHdrAlpha2;
        [AppliedWithChunk<Chunk0A00301C>]
        public CPlugBitmap? BitmapCubeReflectHdrAlpha2 { get => bitmapCubeReflectHdrAlpha2File?.GetNode(ref bitmapCubeReflectHdrAlpha2) ?? bitmapCubeReflectHdrAlpha2; set => bitmapCubeReflectHdrAlpha2 = value; }
        private Components.GbxRefTableFile? bitmapCubeReflectHdrAlpha2File;
        public Components.GbxRefTableFile? BitmapCubeReflectHdrAlpha2File { get => bitmapCubeReflectHdrAlpha2File; set => bitmapCubeReflectHdrAlpha2File = value; }
        public CPlugBitmap? GetBitmapCubeReflectHdrAlpha2(GbxReadSettings settings = default, bool exceptions = false) => bitmapCubeReflectHdrAlpha2File?.GetNode(ref bitmapCubeReflectHdrAlpha2, settings, exceptions) ?? bitmapCubeReflectHdrAlpha2;

        [Chunk(0x0A00300C)]
        public partial class Chunk0A00300C : Chunk<CSceneLayout>
        {
            public override uint Id => 0x0A00300C;

            public int U01;

            public override void ReadWrite(CSceneLayout n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0A003010)]
        public partial class Chunk0A003010 : Chunk<CSceneLayout>
        {
            public override uint Id => 0x0A003010;


            public override void ReadWrite(CSceneLayout n, GbxReaderWriter rw)
            {
                rw.Single(ref n.cameraFarZ);
                rw.Vec3(ref n.cameraClearColor);
            }
        }

        [Chunk(0x0A003014)]
        public partial class Chunk0A003014 : Chunk<CSceneLayout>
        {
            public override uint Id => 0x0A003014;

            public int U01;
            public bool U02;
            public BoxAligned U03;
            public Iso4 U04;

            public override void ReadWrite(CSceneLayout n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Boolean(ref U02);
                rw.BoxAligned(ref U03);
                rw.Iso4(ref U04);
            }
        }

        [Chunk(0x0A003017)]
        public partial class Chunk0A003017 : Chunk<CSceneLayout>
        {
            public override uint Id => 0x0A003017;

            public override bool Ignore => true;

        }

        [Chunk(0x0A003018)]
        public partial class Chunk0A003018 : Chunk<CSceneLayout>, IVersionable
        {
            public override uint Id => 0x0A003018;

            public int Version { get; set; }

            public CSceneObject[]? U01;
            public SceneLoc[]? U02;

            public override void ReadWrite(CSceneLayout n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CSceneSector>(ref n.sectors!);
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<SceneMobil>(ref n.scene!);
                rw.ArrayReadableWritable<SceneLoc>(ref n.sceneLocations!);
                rw.ArrayNodeRef_deprec<CSceneObject>(ref U01!);
                rw.ArrayReadableWritable<SceneLoc>(ref U02!);
                rw.ArrayNodeRef_deprec<CSceneLight>(ref n.lights!);
                rw.ArrayReadableWritable<SceneLoc>(ref n.lightLocations!);
                rw.ArrayNodeRef_deprec<CSceneObject>(ref n.sounds!);
                rw.ArrayReadableWritable<SceneLoc>(ref n.soundLocations!);
                rw.ArrayNodeRef_deprec<CSceneObject>(ref n.locations!);
                rw.ArrayReadableWritable<SceneLoc>(ref n.locationLocations!);
                rw.ArrayNodeRef_deprec<CSceneObject>(ref n.fields!);
                rw.ArrayReadableWritable<SceneLoc>(ref n.fieldLocations!);
                rw.ArrayNodeRef_deprec<CSceneGate>(ref n.gates!);
                rw.ArrayNodeRef_deprec<CScenePath>(ref n.paths!);
                rw.NodeRef<CSceneTrafficGraph>(ref n.trafficGraph);
                rw.ArrayNodeRef_deprec<CSceneTrafficPath>(ref n.trafficPaths!);
                rw.NodeRef<CSceneFxNod>(ref n.sceneFxNod, ref n.sceneFxNodFile);
            }
        }

        [Chunk(0x0A003019)]
        public partial class Chunk0A003019 : Chunk<CSceneLayout>
        {
            public override uint Id => 0x0A003019;

            public int U01;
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

            public override void ReadWrite(CSceneLayout n, GbxReaderWriter rw)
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
                rw.Single(ref U10);
                rw.Single(ref U11);
                rw.Single(ref U12);
            }
        }

        [Chunk(0x0A00301B)]
        public partial class Chunk0A00301B : Chunk<CSceneLayout>, IVersionable
        {
            public override uint Id => 0x0A00301B;

            public int Version { get; set; }

            public CSceneObject[]? U01;
            public SceneLoc[]? U02;
            public int U03;
            public int U04;

            public override void ReadWrite(CSceneLayout n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CSceneSector>(ref n.sectors!);
                rw.VersionInt32(this);
                rw.ArrayReadableWritable<SceneMobil>(ref n.scene!);
                rw.ArrayReadableWritable<SceneLoc>(ref n.sceneLocations!);
                rw.ArrayNodeRef_deprec<CSceneObject>(ref U01!);
                rw.ArrayReadableWritable<SceneLoc>(ref U02!);
                rw.ArrayNodeRef_deprec<CSceneLight>(ref n.lights!);
                rw.ArrayReadableWritable<SceneLoc>(ref n.lightLocations!);
                rw.ArrayNodeRef_deprec<CSceneObject>(ref n.sounds!);
                rw.ArrayReadableWritable<SceneLoc>(ref n.soundLocations!);
                rw.ArrayNodeRef_deprec<CSceneObject>(ref n.locations!);
                rw.ArrayReadableWritable<SceneLoc>(ref n.locationLocations!);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.NodeRef<CSceneFxNod>(ref n.sceneFxNod, ref n.sceneFxNodFile);
            }
        }

        [Chunk(0x0A00301C)]
        public partial class Chunk0A00301C : Chunk<CSceneLayout>, IVersionable
        {
            public override uint Id => 0x0A00301C;

            public int Version { get; set; }

            public Unknown2[]? U01;
            public Unknown3[]? U02;
            public CSceneConfig? U03;
            public uint[]? U04;
            public CSceneLocation[]? U05;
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
            public float U17;
            public float U18;
            public float U19;

            public override void ReadWrite(CSceneLayout n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                if (Version <= 2)
                {
                    rw.ArrayNodeRef_deprec<CSceneObject>(ref n.objects!);
                    rw.Array<Iso4>(ref n.objectLocations!);
                }
                if (Version >= 3)
                {
                    rw.ArrayReadableWritable<Unknown2>(ref U01!);
                    rw.ArrayReadableWritable<Unknown3>(ref U02!, version: Version);
                }
                rw.NodeRef<CSceneConfig>(ref U03);
                if (Version <= 1)
                {
                    rw.ArrayNodeRef_deprec<CPlugWeatherModel>(ref n.weatherModels!);
                }
                if (Version >= 2)
                {
                    rw.NodeRef<CPlugWeatherModel>(ref n.weatherModel, ref n.weatherModelFile);
                }
                rw.Array<uint>(ref U04!);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapWaterFog, ref n.bitmapWaterFogFile);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapCubeReflectHardSpecA, ref n.bitmapCubeReflectHardSpecAFile);
                rw.NodeRef<CPlugBitmap>(ref n.bitmapCubeReflectHdrAlpha2, ref n.bitmapCubeReflectHdrAlpha2File);
                if (Version == 0)
                {
                    rw.ArrayNodeRef<CSceneLocation>(ref U05!);
                }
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
                rw.Single(ref U16);
                rw.Single(ref n.cameraFarZ);
                rw.Single(ref U17);
                rw.Single(ref U18);
                rw.Single(ref U19);
                rw.NodeRef<CSceneFxNod>(ref n.sceneFxNod, ref n.sceneFxNodFile);
            }
        }

        public sealed partial class Unknown : IReadableWritable
        {

            private CMwNod? u01;
            public CMwNod? U01 { get => u01; set => u01 = value; }

            private string? u02;
            public string? U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private CMwNod? u04;
            public CMwNod? U04 { get => u04; set => u04 = value; }

            private string? u05;
            public string? U05 { get => u05; set => u05 = value; }

            private int u06;
            public int U06 { get => u06; set => u06 = value; }

            private Iso4 u07;
            public Iso4 U07 { get => u07; set => u07 = value; }

            private Iso4 u08;
            public Iso4 U08 { get => u08; set => u08 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.NodeRef<CMwNod>(ref u01);
                rw.Id(ref u02);
                rw.Int32(ref u03);
                rw.NodeRef<CMwNod>(ref u04);
                rw.Id(ref u05);
                rw.Int32(ref u06);
                rw.Iso4(ref u07);
                rw.Iso4(ref u08);
            }
        }

        public sealed partial class SceneLoc : IReadableWritable
        {

            private CMwNod? u01;
            public CMwNod? U01 { get => u01; set => u01 = value; }

            private Iso4 u02;
            public Iso4 U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.NodeRef<CMwNod>(ref u01);
                rw.Iso4(ref u02);
            }
        }

        public sealed partial class SceneMobil : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private CMwNod? mobil;
            public CMwNod? Mobil { get => mobil; set => mobil = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                if (U01==-2)
                {
                    rw.NodeRef<CMwNod>(ref mobil);
                }
            }
        }

        public sealed partial class Unknown2 : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private TransQuat u02;
            public TransQuat U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private CPlugBitmap? u04;
            public CPlugBitmap? U04 { get => u04; set => u04 = value; }

            private CPlugBitmap? u05;
            public CPlugBitmap? U05 { get => u05; set => u05 = value; }

            private CPlugBitmap? u06;
            public CPlugBitmap? U06 { get => u06; set => u06 = value; }

            private GxLight? u07;
            public GxLight? U07 { get => u07; set => u07 = value; }

            private int u08;
            public int U08 { get => u08; set => u08 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.TransQuat(ref u02);
                rw.Int32(ref u03);
                rw.NodeRef<CPlugBitmap>(ref u04);
                rw.NodeRef<CPlugBitmap>(ref u05);
                rw.NodeRef<CPlugBitmap>(ref u06);
                rw.NodeRef<GxLight>(ref u07);
                rw.Int32(ref u08);
            }
        }

        public sealed partial class Unknown3 : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private TransQuat u02;
            public TransQuat U02 { get => u02; set => u02 = value; }

            private short u03;
            public short U03 { get => u03; set => u03 = value; }

            private ulong u04;
            public ulong U04 { get => u04; set => u04 = value; }

            private CPlugSolid? u05;
            public CPlugSolid? U05 { get => u05; set => u05 = value; }

            private CPlugSolid2Model? u06;
            public CPlugSolid2Model? U06 { get => u06; set => u06 = value; }

            private CPlugPrefab? u07;
            public CPlugPrefab? U07 { get => u07; set => u07 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.TransQuat(ref u02);
                rw.Int16(ref u03);
                rw.UInt64(ref u04);
                rw.NodeRef<CPlugSolid>(ref u05);
                if (v >= 4)
                {
                    rw.NodeRef<CPlugSolid2Model>(ref u06);
                    if (v >= 5)
                    {
                        rw.NodeRef<CPlugPrefab>(ref u07);
                    }
                }
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A00300C => new Chunk0A00300C(),
            0x0A003010 => new Chunk0A003010(),
            0x0A003014 => new Chunk0A003014(),
            0x0A003017 => new Chunk0A003017(),
            0x0A003018 => new Chunk0A003018(),
            0x0A003019 => new Chunk0A003019(),
            0x0A00301B => new Chunk0A00301B(),
            0x0A00301C => new Chunk0A00301C(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A002000)]
    public partial class CScene2d : CScene, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A002000;

        private Rect overlay;
        [AppliedWithChunk<Chunk0A002000>]
        public Rect Overlay { get => overlay; set => overlay = value; }

        private CSceneSector? sector;
        [AppliedWithChunk<Chunk0A002000>]
        public CSceneSector? Sector { get => sector; set => sector = value; }

        [Chunk(0x0A002000)]
        public partial class Chunk0A002000 : Chunk<CScene2d>
        {
            public override uint Id => 0x0A002000;


            public override void ReadWrite(CScene2d n, GbxReaderWriter rw)
            {
                rw.Rect(ref n.overlay);
                rw.NodeRef<CSceneSector>(ref n.sector);
            }
        }

        [Chunk(0x0A002003)]
        public partial class Chunk0A002003 : Chunk<CScene2d>
        {
            public override uint Id => 0x0A002003;

            public override bool Ignore => true;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A002000 => new Chunk0A002000(),
            0x0A002003 => new Chunk0A002003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A05E000)]
    public partial class CSceneMobilLeaves : CSceneMobil, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A05E000;

        private CPlugShader? leafShader;
        [AppliedWithChunk<Chunk0A05E000>]
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public CPlugShader? LeafShader { get => leafShaderFile?.GetNode(ref leafShader) ?? leafShader; set => leafShader = value; }
        private Components.GbxRefTableFile? leafShaderFile;
        public Components.GbxRefTableFile? LeafShaderFile { get => leafShaderFile; set => leafShaderFile = value; }
        public CPlugShader? GetLeafShader(GbxReadSettings settings = default, bool exceptions = false) => leafShaderFile?.GetNode(ref leafShader, settings, exceptions) ?? leafShader;

        private float leafRadiusBase;
        [AppliedWithChunk<Chunk0A05E000>]
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public float LeafRadiusBase { get => leafRadiusBase; set => leafRadiusBase = value; }

        private float leafRadiusRandom;
        [AppliedWithChunk<Chunk0A05E000>]
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public float LeafRadiusRandom { get => leafRadiusRandom; set => leafRadiusRandom = value; }

        private int leafMaxCount;
        [AppliedWithChunk<Chunk0A05E000>]
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public int LeafMaxCount { get => leafMaxCount; set => leafMaxCount = value; }

        private float leafFallingSpeedBase;
        [AppliedWithChunk<Chunk0A05E000>]
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public float LeafFallingSpeedBase { get => leafFallingSpeedBase; set => leafFallingSpeedBase = value; }

        private float leafAlphaSpeedMax;
        [AppliedWithChunk<Chunk0A05E000>]
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public float LeafAlphaSpeedMax { get => leafAlphaSpeedMax; set => leafAlphaSpeedMax = value; }

        private float leafBetaSpeedlMax;
        [AppliedWithChunk<Chunk0A05E000>]
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public float LeafBetaSpeedlMax { get => leafBetaSpeedlMax; set => leafBetaSpeedlMax = value; }

        private Vec3 wind;
        [AppliedWithChunk<Chunk0A05E000>]
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public Vec3 Wind { get => wind; set => wind = value; }

        private float respawnPeriod;
        [AppliedWithChunk<Chunk0A05E000>]
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public float RespawnPeriod { get => respawnPeriod; set => respawnPeriod = value; }

        private float leafFallingSpeedRandom;
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public float LeafFallingSpeedRandom { get => leafFallingSpeedRandom; set => leafFallingSpeedRandom = value; }

        private float leafOscillationAmplitudeBase;
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public float LeafOscillationAmplitudeBase { get => leafOscillationAmplitudeBase; set => leafOscillationAmplitudeBase = value; }

        private float leafOscillationAmplitudeRandom;
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public float LeafOscillationAmplitudeRandom { get => leafOscillationAmplitudeRandom; set => leafOscillationAmplitudeRandom = value; }

        private float leafOscillationPeriodBase;
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public float LeafOscillationPeriodBase { get => leafOscillationPeriodBase; set => leafOscillationPeriodBase = value; }

        private float leafOscillationPeriodRandom;
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E002>]
        [AppliedWithChunk<Chunk0A05E003>]
        public float LeafOscillationPeriodRandom { get => leafOscillationPeriodRandom; set => leafOscillationPeriodRandom = value; }

        private float farZ;
        [AppliedWithChunk<Chunk0A05E001>]
        [AppliedWithChunk<Chunk0A05E003>]
        public float FarZ { get => farZ; set => farZ = value; }

        private int leafEmitterMaxCount;
        [AppliedWithChunk<Chunk0A05E003>]
        public int LeafEmitterMaxCount { get => leafEmitterMaxCount; set => leafEmitterMaxCount = value; }

        private float curvature;
        [AppliedWithChunk<Chunk0A05E003>]
        public float Curvature { get => curvature; set => curvature = value; }

        [Chunk(0x0A05E000)]
        public partial class Chunk0A05E000 : Chunk<CSceneMobilLeaves>
        {
            public override uint Id => 0x0A05E000;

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

            public override void ReadWrite(CSceneMobilLeaves n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugShader>(ref n.leafShader, ref n.leafShaderFile);
                rw.Single(ref n.leafRadiusBase);
                rw.Single(ref n.leafRadiusRandom);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Int32(ref n.leafMaxCount);
                rw.Single(ref n.leafFallingSpeedBase);
                rw.Single(ref n.leafAlphaSpeedMax);
                rw.Single(ref n.leafBetaSpeedlMax);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Vec3(ref n.wind);
                rw.Single(ref U06);
                rw.Single(ref U07);
                rw.Single(ref U08);
                rw.Single(ref U09);
                rw.Single(ref n.respawnPeriod);
                rw.Single(ref U10);
            }
        }

        [Chunk(0x0A05E001)]
        public partial class Chunk0A05E001 : Chunk<CSceneMobilLeaves>
        {
            public override uint Id => 0x0A05E001;


            public override void ReadWrite(CSceneMobilLeaves n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugShader>(ref n.leafShader, ref n.leafShaderFile);
                rw.Single(ref n.leafRadiusBase);
                rw.Single(ref n.leafRadiusRandom);
                rw.Int32(ref n.leafMaxCount);
                rw.Single(ref n.leafFallingSpeedBase);
                rw.Single(ref n.leafFallingSpeedRandom);
                rw.Single(ref n.leafAlphaSpeedMax);
                rw.Single(ref n.leafBetaSpeedlMax);
                rw.Single(ref n.leafOscillationAmplitudeBase);
                rw.Single(ref n.leafOscillationAmplitudeRandom);
                rw.Single(ref n.leafOscillationPeriodBase);
                rw.Single(ref n.leafOscillationPeriodRandom);
                rw.Vec3(ref n.wind);
                rw.Single(ref n.respawnPeriod);
                rw.Single(ref n.farZ);
            }
        }

        [Chunk(0x0A05E002)]
        public partial class Chunk0A05E002 : Chunk<CSceneMobilLeaves>
        {
            public override uint Id => 0x0A05E002;


            public override void ReadWrite(CSceneMobilLeaves n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugShader>(ref n.leafShader, ref n.leafShaderFile);
                rw.Single(ref n.leafRadiusBase);
                rw.Single(ref n.leafRadiusRandom);
                rw.Int32(ref n.leafMaxCount);
                rw.Single(ref n.leafFallingSpeedBase);
                rw.Single(ref n.leafFallingSpeedRandom);
                rw.Single(ref n.leafAlphaSpeedMax);
                rw.Single(ref n.leafBetaSpeedlMax);
                rw.Single(ref n.leafOscillationAmplitudeBase);
                rw.Single(ref n.leafOscillationAmplitudeRandom);
                rw.Single(ref n.leafOscillationPeriodBase);
                rw.Single(ref n.leafOscillationPeriodRandom);
                rw.Vec3(ref n.wind);
                rw.Single(ref n.respawnPeriod);
            }
        }

        [Chunk(0x0A05E003)]
        public partial class Chunk0A05E003 : Chunk<CSceneMobilLeaves>
        {
            public override uint Id => 0x0A05E003;


            public override void ReadWrite(CSceneMobilLeaves n, GbxReaderWriter rw)
            {
                rw.NodeRef<CPlugShader>(ref n.leafShader, ref n.leafShaderFile);
                rw.Single(ref n.leafRadiusBase);
                rw.Single(ref n.leafRadiusRandom);
                rw.Int32(ref n.leafMaxCount);
                rw.Int32(ref n.leafEmitterMaxCount);
                rw.Single(ref n.leafFallingSpeedBase);
                rw.Single(ref n.leafFallingSpeedRandom);
                rw.Single(ref n.leafAlphaSpeedMax);
                rw.Single(ref n.leafBetaSpeedlMax);
                rw.Single(ref n.leafOscillationAmplitudeBase);
                rw.Single(ref n.leafOscillationAmplitudeRandom);
                rw.Single(ref n.leafOscillationPeriodBase);
                rw.Single(ref n.leafOscillationPeriodRandom);
                rw.Vec3(ref n.wind);
                rw.Single(ref n.respawnPeriod);
                rw.Single(ref n.farZ);
                rw.Single(ref n.curvature);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A05E000 => new Chunk0A05E000(),
            0x0A05E001 => new Chunk0A05E001(),
            0x0A05E002 => new Chunk0A05E002(),
            0x0A05E003 => new Chunk0A05E003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A00C000)]
    public partial class CSceneController : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A00C000;
    }

    [Class(0x0A040000)]
    public partial class CSceneConfig : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A040000;
    }

    [Class(0x0A014000)]
    public partial class CSceneObjectLink : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A014000;

        private CSceneObject? @object;
        [AppliedWithChunk<Chunk0A00F000>]
        [AppliedWithChunk<Chunk0A014001>]
        public CSceneObject? Object { get => @object; set => @object = value; }

        private Iso4 relativeLocation;
        [AppliedWithChunk<Chunk0A00F000>]
        [AppliedWithChunk<Chunk0A014001>]
        public Iso4 RelativeLocation { get => relativeLocation; set => relativeLocation = value; }

        private CSceneMobil? mobil;
        [AppliedWithChunk<Chunk0A014001>]
        public CSceneMobil? Mobil { get => mobilFile?.GetNode(ref mobil) ?? mobil; set => mobil = value; }
        private Components.GbxRefTableFile? mobilFile;
        public Components.GbxRefTableFile? MobilFile { get => mobilFile; set => mobilFile = value; }
        public CSceneMobil? GetMobil(GbxReadSettings settings = default, bool exceptions = false) => mobilFile?.GetNode(ref mobil, settings, exceptions) ?? mobil;

        private string? name;
        [AppliedWithChunk<Chunk0A014001>]
        public string? Name { get => name; set => name = value; }

        private string? mobilTreeId;
        [AppliedWithChunk<Chunk0A014002>]
        public string? MobilTreeId { get => mobilTreeId; set => mobilTreeId = value; }

        [Chunk(0x0A00F000)]
        public partial class Chunk0A00F000 : Chunk<CSceneObjectLink>
        {
            public override uint Id => 0x0A00F000;

            public bool U01;

            public override void ReadWrite(CSceneObjectLink n, GbxReaderWriter rw)
            {
                rw.NodeRef<CSceneObject>(ref n.@object);
                rw.Iso4(ref n.relativeLocation);
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0A00F001)]
        public partial class Chunk0A00F001 : Chunk<CSceneObjectLink>
        {
            public override uint Id => 0x0A00F001;

            public float U01;
            public float U02;
            public float U03;
            public float U04;
            public float U05;
            public float U06;
            public bool U07;

            public override void ReadWrite(CSceneObjectLink n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
                rw.Single(ref U04);
                rw.Single(ref U05);
                rw.Single(ref U06);
                rw.Boolean(ref U07);
            }
        }

        [Chunk(0x0A00F002)]
        public partial class Chunk0A00F002 : Chunk<CSceneObjectLink>
        {
            public override uint Id => 0x0A00F002;

            public bool U01;

            public override void ReadWrite(CSceneObjectLink n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0A014001)]
        public partial class Chunk0A014001 : Chunk<CSceneObjectLink>
        {
            public override uint Id => 0x0A014001;

            public bool U01;
            public int U02;
            public int U03;
            public int U05;
            public bool U06;

            public override void ReadWrite(CSceneObjectLink n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                if (U01)
                {
                    rw.NodeRef<CSceneMobil>(ref n.mobil, ref n.mobilFile);
                    rw.Int32(ref U02); // array of tree ids?
                    if (U02==2)
                    {
                        rw.Int32(ref U03);
                    }
                    rw.Id(ref n.name);
                    rw.Int32(ref U05);
                }
                if (!U01)
                {
                    rw.NodeRef<CSceneObject>(ref n.@object);
                }
                rw.Iso4(ref n.relativeLocation);
                rw.Boolean(ref U06);
            }
        }

        [Chunk(0x0A014002)]
        public partial class Chunk0A014002 : Chunk<CSceneObjectLink>
        {
            public override uint Id => 0x0A014002;

            public bool U01;
            public bool U02;

            public override void ReadWrite(CSceneObjectLink n, GbxReaderWriter rw)
            {
                rw.Id(ref n.mobilTreeId);
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
            }
        }

        [Chunk(0x0A014003)]
        public partial class Chunk0A014003 : Chunk<CSceneObjectLink>
        {
            public override uint Id => 0x0A014003;

            public string? U01;

            public override void ReadWrite(CSceneObjectLink n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A00F000 => new Chunk0A00F000(),
            0x0A00F001 => new Chunk0A00F001(),
            0x0A00F002 => new Chunk0A00F002(),
            0x0A014001 => new Chunk0A014001(),
            0x0A014002 => new Chunk0A014002(),
            0x0A014003 => new Chunk0A014003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A011000)]
    public partial class CSceneMobil : CSceneObject, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A011000;

        private CSceneObjectLink[]? objectLink;
        [AppliedWithChunk<Chunk0A011003>]
        public CSceneObjectLink[]? ObjectLink { get => objectLink; set => objectLink = value; }

        private CHmsItem? item;
        [AppliedWithChunk<Chunk0A011005>]
        public CHmsItem? Item { get => item; set => item = value; }

        private CSceneMessageHandler? messageHandler;
        [AppliedWithChunk<Chunk0A011006>]
        public CSceneMessageHandler? MessageHandler { get => messageHandler; set => messageHandler = value; }

        [Chunk(0x0A011003)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF)]
        public partial class Chunk0A011003 : Chunk<CSceneMobil>
        {
            public override uint Id => 0x0A011003;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF;


            public override void ReadWrite(CSceneMobil n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef<CSceneObjectLink>(ref n.objectLink!);
            }
        }

        [Chunk(0x0A011004)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX)]
        public partial class Chunk0A011004 : Chunk<CSceneMobil>
        {
            public override uint Id => 0x0A011004;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX;

            public CMwNod? U01;

            public override void ReadWrite(CSceneMobil n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
            }
        }

        [Chunk(0x0A011005)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF)]
        public partial class Chunk0A011005 : Chunk<CSceneMobil>
        {
            public override uint Id => 0x0A011005;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF;


            public override void ReadWrite(CSceneMobil n, GbxReaderWriter rw)
            {
                rw.Node<CHmsItem>(ref n.item);
            }
        }

        [Chunk(0x0A011006)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF)]
        public partial class Chunk0A011006 : Chunk<CSceneMobil>
        {
            public override uint Id => 0x0A011006;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF;


            public override void ReadWrite(CSceneMobil n, GbxReaderWriter rw)
            {
                rw.NodeRef<CSceneMessageHandler>(ref n.messageHandler);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A011003 => new Chunk0A011003(),
            0x0A011004 => new Chunk0A011004(),
            0x0A011005 => new Chunk0A011005(),
            0x0A011006 => new Chunk0A011006(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A006000)]
    public partial class CSceneGate : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A006000;
    }

    [Class(0x0A033000)]
    public partial class CSceneVehicleEnvironment : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A033000;

        private External<CPlugMaterial>[]? materials;
        [AppliedWithChunk<Chunk0A033002>]
        public External<CPlugMaterial>[]? Materials { get => materials; set => materials = value; }

        [Chunk(0x0A033000)]
        public partial class Chunk0A033000 : Chunk<CSceneVehicleEnvironment>
        {
            public override uint Id => 0x0A033000;

            public bool U01;

            public override void ReadWrite(CSceneVehicleEnvironment n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0A033002)]
        public partial class Chunk0A033002 : Chunk<CSceneVehicleEnvironment>
        {
            public override uint Id => 0x0A033002;


            public override void ReadWrite(CSceneVehicleEnvironment n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef<CPlugMaterial>(ref n.materials!);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A033000 => new Chunk0A033000(),
            0x0A033002 => new Chunk0A033002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A072000)]
    public abstract partial class CSceneFx : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A072000;
    }

    [Class(0x0A062000)]
    public partial class CSceneTrafficGraph : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A062000;

        [Chunk(0x0A062004)]
        public partial class Chunk0A062004 : Chunk<CSceneTrafficGraph>
        {
            public override uint Id => 0x0A062004;

        }

        [Chunk(0x0A062005)]
        public partial class Chunk0A062005 : Chunk<CSceneTrafficGraph>
        {
            public override uint Id => 0x0A062005;

        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A062004 => new Chunk0A062004(),
            0x0A062005 => new Chunk0A062005(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A005000)]
    public abstract partial class CSceneObject : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A005000;

        private string? name;
        [AppliedWithChunk<Chunk0A005001>]
        public string? Name { get => name; set => name = value; }

        private CMotion? motion;
        [AppliedWithChunk<Chunk0A005003>]
        public CMotion? Motion { get => motion; set => motion = value; }

        [Chunk(0x0A005001)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF)]
        public partial class Chunk0A005001 : Chunk<CSceneObject>
        {
            public override uint Id => 0x0A005001;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF;


            public override void ReadWrite(CSceneObject n, GbxReaderWriter rw)
            {
                rw.Id(ref n.name);
            }
        }

        [Chunk(0x0A005002)]
        public partial class Chunk0A005002 : Chunk<CSceneObject>
        {
            public override uint Id => 0x0A005002;

            public bool U01;

            public override void ReadWrite(CSceneObject n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01); // same as 0x004 U01
            }
        }

        [Chunk(0x0A005003)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF)]
        public partial class Chunk0A005003 : Chunk<CSceneObject>
        {
            public override uint Id => 0x0A005003;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX | GameVersion.TMF;


            public override void ReadWrite(CSceneObject n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMotion>(ref n.motion);
            }
        }

        [Chunk(0x0A005004)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMSX)]
        public partial class Chunk0A005004 : Chunk<CSceneObject>
        {
            public override uint Id => 0x0A005004;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMSX;

            public int U01;

            public override void ReadWrite(CSceneObject n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01); // same as 0x002 U01
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A005001 => new Chunk0A005001(),
            0x0A005002 => new Chunk0A005002(),
            0x0A005003 => new Chunk0A005003(),
            0x0A005004 => new Chunk0A005004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A00B000)]
    public partial class CSceneLight : CScenePoc, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A00B000;

        private CHmsLight? light;
        [AppliedWithChunk<Chunk0A00B000>]
        public CHmsLight? Light { get => light; set => light = value; }

        [Chunk(0x0A00B000)]
        public partial class Chunk0A00B000 : Chunk<CSceneLight>
        {
            public override uint Id => 0x0A00B000;


            public override void ReadWrite(CSceneLight n, GbxReaderWriter rw)
            {
                rw.Node<CHmsLight>(ref n.light);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A00B000 => new Chunk0A00B000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A009000)]
    public abstract partial class CScenePoc : CSceneObject, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A009000;

        private bool isActive;
        [AppliedWithChunk<Chunk0A009000>]
        public bool IsActive { get => isActive; set => isActive = value; }

        [Chunk(0x0A009000)]
        public partial class Chunk0A009000 : Chunk<CScenePoc>
        {
            public override uint Id => 0x0A009000;


            public override void ReadWrite(CScenePoc n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isActive);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A009000 => new Chunk0A009000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A019000)]
    public partial class CSceneCharVis : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A019000;
    }

    [Class(0x0A01F000)]
    public partial class CSceneMessageHandler : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A01F000;

        private CMwNod? onClickScript;
        [AppliedWithChunk<Chunk0A01F000>]
        public CMwNod? OnClickScript { get => onClickScriptFile?.GetNode(ref onClickScript) ?? onClickScript; set => onClickScript = value; }
        private Components.GbxRefTableFile? onClickScriptFile;
        public Components.GbxRefTableFile? OnClickScriptFile { get => onClickScriptFile; set => onClickScriptFile = value; }
        public CMwNod? GetOnClickScript(GbxReadSettings settings = default, bool exceptions = false) => onClickScriptFile?.GetNode(ref onClickScript, settings, exceptions) ?? onClickScript;

        private CMwNod? onContactScript;
        [AppliedWithChunk<Chunk0A01F001>]
        public CMwNod? OnContactScript { get => onContactScriptFile?.GetNode(ref onContactScript) ?? onContactScript; set => onContactScript = value; }
        private Components.GbxRefTableFile? onContactScriptFile;
        public Components.GbxRefTableFile? OnContactScriptFile { get => onContactScriptFile; set => onContactScriptFile = value; }
        public CMwNod? GetOnContactScript(GbxReadSettings settings = default, bool exceptions = false) => onContactScriptFile?.GetNode(ref onContactScript, settings, exceptions) ?? onContactScript;

        [Chunk(0x0A01F000)]
        public partial class Chunk0A01F000 : Chunk<CSceneMessageHandler>
        {
            public override uint Id => 0x0A01F000;


            public override void ReadWrite(CSceneMessageHandler n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref n.onClickScript, ref n.onClickScriptFile);
            }
        }

        [Chunk(0x0A01F001)]
        public partial class Chunk0A01F001 : Chunk<CSceneMessageHandler>
        {
            public override uint Id => 0x0A01F001;


            public override void ReadWrite(CSceneMessageHandler n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref n.onContactScript, ref n.onContactScriptFile);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A01F000 => new Chunk0A01F000(),
            0x0A01F001 => new Chunk0A01F001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A02B000)]
    public partial class CSceneVehicleCar : CSceneVehicle, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A02B000;

        private VisualVehicle[]? visualVehicles;
        [AppliedWithChunk<Chunk0A02B009>]
        public VisualVehicle[]? VisualVehicles { get => visualVehicles; set => visualVehicles = value; }

        [Chunk(0x0A02B003)]
        public partial class Chunk0A02B003 : Chunk<CSceneVehicleCar>
        {
            public override uint Id => 0x0A02B003;

        }

        [Chunk(0x0A02B005)]
        public partial class Chunk0A02B005 : Chunk<CSceneVehicleCar>
        {
            public override uint Id => 0x0A02B005;

            public CMwNod? U01;
            public Vec3 U02;

            public override void ReadWrite(CSceneVehicleCar n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
                rw.Vec3(ref U02);
            }
        }

        [Chunk(0x0A02B007)]
        public partial class Chunk0A02B007 : Chunk<CSceneVehicleCar>
        {
            public override uint Id => 0x0A02B007;

            public CMwNod? U01;
            public Vec3 U02;

            public override void ReadWrite(CSceneVehicleCar n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
                rw.Vec3(ref U02);
            }
        }

        [Chunk(0x0A02B008)]
        public partial class Chunk0A02B008 : Chunk<CSceneVehicleCar>
        {
            public override uint Id => 0x0A02B008;

        }

        [Chunk(0x0A02B009)]
        public partial class Chunk0A02B009 : Chunk<CSceneVehicleCar>
        {
            public override uint Id => 0x0A02B009;


            public override void ReadWrite(CSceneVehicleCar n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<VisualVehicle>(ref n.visualVehicles!);
            }
        }

        [Chunk(0x0A02B00B)]
        public partial class Chunk0A02B00B : Chunk<CSceneVehicleCar>
        {
            public override uint Id => 0x0A02B00B;

            public CMwNod? U01;
            public CMwNod? U02;

            public override void ReadWrite(CSceneVehicleCar n, GbxReaderWriter rw)
            {
                rw.NodeRef<CMwNod>(ref U01);
                rw.NodeRef<CMwNod>(ref U02);
            }
        }

        [Chunk(0x0A02B00C)]
        public partial class Chunk0A02B00C : Chunk<CSceneVehicleCar>
        {
            public override uint Id => 0x0A02B00C;

            public float U01;
            public float U02;
            public BoxAligned U03;

            public override void ReadWrite(CSceneVehicleCar n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.BoxAligned(ref U03);
            }
        }

        [Chunk(0x0A02B014)]
        public partial class Chunk0A02B014 : Chunk<CSceneVehicleCar>
        {
            public override uint Id => 0x0A02B014;

        }

        public sealed partial class VisualVehicle : IReadableWritable
        {

            private string? u01;
            public string? U01 { get => u01; set => u01 = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private string? u03;
            public string? U03 { get => u03; set => u03 = value; }

            private string? u04;
            public string? U04 { get => u04; set => u04 = value; }

            private bool u05;
            public bool U05 { get => u05; set => u05 = value; }

            private bool u06;
            public bool U06 { get => u06; set => u06 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Id(ref u01);
                rw.Int32(ref u02);
                rw.Id(ref u03);
                rw.Id(ref u04);
                rw.Boolean(ref u05);
                rw.Boolean(ref u06);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A02B003 => new Chunk0A02B003(),
            0x0A02B005 => new Chunk0A02B005(),
            0x0A02B007 => new Chunk0A02B007(),
            0x0A02B008 => new Chunk0A02B008(),
            0x0A02B009 => new Chunk0A02B009(),
            0x0A02B00B => new Chunk0A02B00B(),
            0x0A02B00C => new Chunk0A02B00C(),
            0x0A02B014 => new Chunk0A02B014(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A008000)]
    public partial class CScenePath : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A008000;
    }

    [Class(0x0A004000)]
    public partial class CSceneSector : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A004000;

        private int scene;
        [AppliedWithChunk<Chunk0A004000>]
        public int Scene { get => scene; set => scene = value; }

        private CHmsZone? zone;
        [AppliedWithChunk<Chunk0A004000>]
        public CHmsZone? Zone { get => zone; set => zone = value; }

        [Chunk(0x0A004000)]
        public partial class Chunk0A004000 : Chunk<CSceneSector>
        {
            public override uint Id => 0x0A004000;


            public override void ReadWrite(CSceneSector n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.scene);
                rw.NodeRef<CHmsZone>(ref n.zone);
            }
        }

        [Chunk(0x0A004001)]
        public partial class Chunk0A004001 : Chunk<CSceneSector>
        {
            public override uint Id => 0x0A004001;

            public Iso4 U01;

            public override void ReadWrite(CSceneSector n, GbxReaderWriter rw)
            {
                rw.Iso4(ref U01);
            }
        }

        [Chunk(0x0A004002)]
        public partial class Chunk0A004002 : Chunk<CSceneSector>
        {
            public override uint Id => 0x0A004002;

            public string? U01;

            public override void ReadWrite(CSceneSector n, GbxReaderWriter rw)
            {
                rw.Id(ref U01);
            }
        }

        [Chunk(0x0A004004)]
        public partial class Chunk0A004004 : Chunk<CSceneSector>
        {
            public override uint Id => 0x0A004004;

            public BoxAligned U01;

            public override void ReadWrite(CSceneSector n, GbxReaderWriter rw)
            {
                rw.BoxAligned(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A004000 => new Chunk0A004000(),
            0x0A004001 => new Chunk0A004001(),
            0x0A004002 => new Chunk0A004002(),
            0x0A004004 => new Chunk0A004004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A001000)]
    public abstract partial class CScene : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A001000;

        private CSceneConfig? sceneConfig;
        [AppliedWithChunk<Chunk0A001003>]
        public CSceneConfig? SceneConfig { get => sceneConfig; set => sceneConfig = value; }

        private External<CMotionManager>[]? motionManagerModels;
        [AppliedWithChunk<Chunk0A001005>]
        public External<CMotionManager>[]? MotionManagerModels { get => motionManagerModels; set => motionManagerModels = value; }

        private OldSceneMobil[]? oldMobils;
        [AppliedWithChunk<Chunk0A001006>]
        public OldSceneMobil[]? OldMobils { get => oldMobils; set => oldMobils = value; }

        [Chunk(0x0A001003)]
        public partial class Chunk0A001003 : Chunk<CScene>
        {
            public override uint Id => 0x0A001003;


            public override void ReadWrite(CScene n, GbxReaderWriter rw)
            {
                rw.NodeRef<CSceneConfig>(ref n.sceneConfig);
            }
        }

        [Chunk(0x0A001004)]
        public partial class Chunk0A001004 : Chunk<CScene>
        {
            public override uint Id => 0x0A001004;

            public uint[]? U01;

            public override void ReadWrite(CScene n, GbxReaderWriter rw)
            {
                rw.Array<uint>(ref U01!);
            }
        }

        [Chunk(0x0A001005)]
        public partial class Chunk0A001005 : Chunk<CScene>
        {
            public override uint Id => 0x0A001005;


            public override void ReadWrite(CScene n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CMotionManager>(ref n.motionManagerModels!);
            }
        }

        [Chunk(0x0A001006)]
        public partial class Chunk0A001006 : Chunk<CScene>
        {
            public override uint Id => 0x0A001006;

            public override bool Ignore => true;


            public override void ReadWrite(CScene n, GbxReaderWriter rw)
            {
                rw.ArrayReadableWritable<OldSceneMobil>(ref n.oldMobils!);
            }
        }

        public sealed partial class OldSceneMobil : IReadableWritable
        {

            private CMwNod? u01;
            public CMwNod? U01 { get => u01File?.GetNode(ref u01) ?? u01; set => u01 = value; }
            private Components.GbxRefTableFile? u01File;
            public Components.GbxRefTableFile? U01File { get => u01File; set => u01File = value; }
            public CMwNod? GetU01(GbxReadSettings settings = default, bool exceptions = false) => u01File?.GetNode(ref u01, settings, exceptions) ?? u01;

            private CMwNod? u02;
            public CMwNod? U02 { get => u02File?.GetNode(ref u02) ?? u02; set => u02 = value; }
            private Components.GbxRefTableFile? u02File;
            public Components.GbxRefTableFile? U02File { get => u02File; set => u02File = value; }
            public CMwNod? GetU02(GbxReadSettings settings = default, bool exceptions = false) => u02File?.GetNode(ref u02, settings, exceptions) ?? u02;

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.NodeRef<CMwNod>(ref u01, ref u01File);
                rw.NodeRef<CMwNod>(ref u02, ref u02File);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A001003 => new Chunk0A001003(),
            0x0A001004 => new Chunk0A001004(),
            0x0A001005 => new Chunk0A001005(),
            0x0A001006 => new Chunk0A001006(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A063000)]
    public partial class CSceneTrafficPath : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A063000;
    }

    [Class(0x0A401000)]
    public partial class CSceneMobilCharVis : CSceneMobil, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A401000;
    }

    [Class(0x0A03A000)]
    public partial class CSceneFxNod : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A03A000;

        private CSceneFx? fx;
        [AppliedWithChunk<Chunk0A03A000>]
        public CSceneFx? Fx { get => fx; set => fx = value; }

        private CSceneFxNod[]? nodInputs;
        [AppliedWithChunk<Chunk0A03A001>]
        public CSceneFxNod[]? NodInputs { get => nodInputs; set => nodInputs = value; }

        [Chunk(0x0A03A000)]
        public partial class Chunk0A03A000 : Chunk<CSceneFxNod>
        {
            public override uint Id => 0x0A03A000;


            public override void ReadWrite(CSceneFxNod n, GbxReaderWriter rw)
            {
                rw.NodeRef<CSceneFx>(ref n.fx);
            }
        }

        [Chunk(0x0A03A001)]
        public partial class Chunk0A03A001 : Chunk<CSceneFxNod>
        {
            public override uint Id => 0x0A03A001;

            public int U01;

            public override void ReadWrite(CSceneFxNod n, GbxReaderWriter rw)
            {
                rw.ArrayNodeRef_deprec<CSceneFxNod>(ref n.nodInputs!);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0A03A002)]
        public partial class Chunk0A03A002 : Chunk<CSceneFxNod>, IVersionable
        {
            public override uint Id => 0x0A03A002;

            public int Version { get; set; }

            public CMwNod? U01;
            public CMwNod? U02;

            public override void ReadWrite(CSceneFxNod n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.NodeRef<CMwNod>(ref U01);
                rw.NodeRef<CMwNod>(ref U02);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A03A000 => new Chunk0A03A000(),
            0x0A03A001 => new Chunk0A03A001(),
            0x0A03A002 => new Chunk0A03A002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A018000)]
    public partial class CSceneVehicleVis : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A018000;

        public enum ReactorBoostType
        {
            None,
            Up,
            Down,
            UpAndDown,
        }

        public enum ReactorBoostLvl
        {
            None,
            Lvl1,
            Lvl2,
        }
    }

    [Class(0x0A00E000)]
    public partial class CSceneSoundSource : CScenePoc, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A00E000;

        private CHmsSoundSource? soundSource;
        [AppliedWithChunk<Chunk0A00E000>]
        public CHmsSoundSource? SoundSource { get => soundSource; set => soundSource = value; }

        [Chunk(0x0A00E000)]
        public partial class Chunk0A00E000 : Chunk<CSceneSoundSource>
        {
            public override uint Id => 0x0A00E000;


            public override void ReadWrite(CSceneSoundSource n, GbxReaderWriter rw)
            {
                rw.Node<CHmsSoundSource>(ref n.soundSource); // Gliding/AfterBurnout/Burnout
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0A00E000 => new Chunk0A00E000(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0A012000)]
    public partial class CSceneToy : CSceneMobil, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A012000;
    }

    [Class(0x0A103000)]
    public partial class CSceneToyVehicleTrackMania : CSceneVehicleCar, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0A103000;
    }

}
