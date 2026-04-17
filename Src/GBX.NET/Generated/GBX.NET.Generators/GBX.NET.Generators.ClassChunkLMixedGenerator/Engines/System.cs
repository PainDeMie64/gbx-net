namespace GBX.NET.Engines.System
{
    [Class(0x0B005000)]
    public partial class CSystemConfig : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0B005000;

        private bool audioEnabled;
        [AppliedWithChunk<Chunk0B005004>]
        [AppliedWithChunk<Chunk0B005028>]
        [AppliedWithChunk<Chunk0B00504F>]
        public bool AudioEnabled { get => audioEnabled; set => audioEnabled = value; }

        private float audioSoundVolume;
        [AppliedWithChunk<Chunk0B005004>]
        [AppliedWithChunk<Chunk0B005028>]
        [AppliedWithChunk<Chunk0B00504F>]
        public float AudioSoundVolume { get => audioSoundVolume; set => audioSoundVolume = value; }

        private float audioMusicVolume;
        [AppliedWithChunk<Chunk0B005004>]
        [AppliedWithChunk<Chunk0B005028>]
        [AppliedWithChunk<Chunk0B00504F>]
        public float AudioMusicVolume { get => audioMusicVolume; set => audioMusicVolume = value; }

        private bool audioAllowEFX;
        [AppliedWithChunk<Chunk0B005004>]
        [AppliedWithChunk<Chunk0B005028>]
        [AppliedWithChunk<Chunk0B00504F>]
        public bool AudioAllowEFX { get => audioAllowEFX; set => audioAllowEFX = value; }

        private string? desiredLanguageId;
        [AppliedWithChunk<Chunk0B005008>]
        public string? DesiredLanguageId { get => desiredLanguageId; set => desiredLanguageId = value; }

        private bool isIgnorePlayerSkins;
        [AppliedWithChunk<Chunk0B00500C>]
        [AppliedWithChunk<Chunk0B00501D>]
        [AppliedWithChunk<Chunk0B00503D>]
        [AppliedWithChunk<Chunk0B00504A>]
        public bool IsIgnorePlayerSkins { get => isIgnorePlayerSkins; set => isIgnorePlayerSkins = value; }

        private bool networkUseProxy;
        [AppliedWithChunk<Chunk0B00500D>]
        [AppliedWithChunk<Chunk0B005031>]
        [AppliedWithChunk<Chunk0B005036>]
        [AppliedWithChunk<Chunk0B005039>]
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        [AppliedWithChunk<Chunk0B00505F>]
        public bool NetworkUseProxy { get => networkUseProxy; set => networkUseProxy = value; }

        private int networkServerPort;
        [AppliedWithChunk<Chunk0B00500D>]
        [AppliedWithChunk<Chunk0B005031>]
        [AppliedWithChunk<Chunk0B005036>]
        [AppliedWithChunk<Chunk0B005039>]
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        public int NetworkServerPort { get => networkServerPort; set => networkServerPort = value; }

        private int networkClientPort;
        [AppliedWithChunk<Chunk0B00500D>]
        [AppliedWithChunk<Chunk0B005031>]
        [AppliedWithChunk<Chunk0B005036>]
        [AppliedWithChunk<Chunk0B005039>]
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        public int NetworkClientPort { get => networkClientPort; set => networkClientPort = value; }

        private bool networkForceUseLocalAddress;
        [AppliedWithChunk<Chunk0B00500D>]
        [AppliedWithChunk<Chunk0B005031>]
        [AppliedWithChunk<Chunk0B005036>]
        [AppliedWithChunk<Chunk0B005039>]
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        public bool NetworkForceUseLocalAddress { get => networkForceUseLocalAddress; set => networkForceUseLocalAddress = value; }

        private string? networkForceServerAddress;
        [AppliedWithChunk<Chunk0B00500D>]
        [AppliedWithChunk<Chunk0B005031>]
        [AppliedWithChunk<Chunk0B005036>]
        [AppliedWithChunk<Chunk0B005039>]
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        public string? NetworkForceServerAddress { get => networkForceServerAddress; set => networkForceServerAddress = value; }

        private int tmCarQuality;
        [AppliedWithChunk<Chunk0B00500E>]
        [AppliedWithChunk<Chunk0B00502C>]
        [AppliedWithChunk<Chunk0B005034>]
        [AppliedWithChunk<Chunk0B005052>]
        public int TmCarQuality { get => tmCarQuality; set => tmCarQuality = value; }

        private int tmOpponents;
        [AppliedWithChunk<Chunk0B00500E>]
        [AppliedWithChunk<Chunk0B00502C>]
        [AppliedWithChunk<Chunk0B005034>]
        [AppliedWithChunk<Chunk0B005052>]
        public int TmOpponents { get => tmOpponents; set => tmOpponents = value; }

        private bool isSkipRollingDemo;
        [AppliedWithChunk<Chunk0B00501D>]
        [AppliedWithChunk<Chunk0B00503D>]
        [AppliedWithChunk<Chunk0B00504A>]
        public bool IsSkipRollingDemo { get => isSkipRollingDemo; set => isSkipRollingDemo = value; }

        private bool isSafeMode;
        [AppliedWithChunk<Chunk0B005020>]
        public bool IsSafeMode { get => isSafeMode; set => isSafeMode = value; }

        private CSystemConfigDisplay? display;
        [AppliedWithChunk<Chunk0B005020>]
        public CSystemConfigDisplay? Display { get => display; set => display = value; }

        private bool inputsAlternateMethod;
        [AppliedWithChunk<Chunk0B005022>]
        [AppliedWithChunk<Chunk0B005045>]
        public bool InputsAlternateMethod { get => inputsAlternateMethod; set => inputsAlternateMethod = value; }

        private bool inputsFreezeUnusedAxes;
        [AppliedWithChunk<Chunk0B005022>]
        [AppliedWithChunk<Chunk0B005045>]
        public bool InputsFreezeUnusedAxes { get => inputsFreezeUnusedAxes; set => inputsFreezeUnusedAxes = value; }

        private bool audioDisableDoppler;
        [AppliedWithChunk<Chunk0B005028>]
        [AppliedWithChunk<Chunk0B00504F>]
        public bool AudioDisableDoppler { get => audioDisableDoppler; set => audioDisableDoppler = value; }

        private int audioGlobalQuality;
        [AppliedWithChunk<Chunk0B005028>]
        [AppliedWithChunk<Chunk0B00504F>]
        public int AudioGlobalQuality { get => audioGlobalQuality; set => audioGlobalQuality = value; }

        private bool advertising_DisabledByUser;
        [AppliedWithChunk<Chunk0B00502B>]
        public bool Advertising_DisabledByUser { get => advertising_DisabledByUser; set => advertising_DisabledByUser = value; }

        private float advertising_TunningCoef;
        [AppliedWithChunk<Chunk0B00502B>]
        public float Advertising_TunningCoef { get => advertising_TunningCoef; set => advertising_TunningCoef = value; }

        private int tmMaxOpponents;
        [AppliedWithChunk<Chunk0B00502C>]
        [AppliedWithChunk<Chunk0B005034>]
        [AppliedWithChunk<Chunk0B005052>]
        public int TmMaxOpponents { get => tmMaxOpponents; set => tmMaxOpponents = value; }

        private bool fileTransferEnableDownload;
        [AppliedWithChunk<Chunk0B005030>]
        [AppliedWithChunk<Chunk0B005054>]
        public bool FileTransferEnableDownload { get => fileTransferEnableDownload; set => fileTransferEnableDownload = value; }

        private bool fileTransferEnableUpload;
        [AppliedWithChunk<Chunk0B005030>]
        [AppliedWithChunk<Chunk0B005054>]
        public bool FileTransferEnableUpload { get => fileTransferEnableUpload; set => fileTransferEnableUpload = value; }

        private bool enableLocators;
        [AppliedWithChunk<Chunk0B005030>]
        [AppliedWithChunk<Chunk0B005054>]
        public bool EnableLocators { get => enableLocators; set => enableLocators = value; }

        private bool autoUpdateFromLocator;
        [AppliedWithChunk<Chunk0B005030>]
        [AppliedWithChunk<Chunk0B005054>]
        public bool AutoUpdateFromLocator { get => autoUpdateFromLocator; set => autoUpdateFromLocator = value; }

        private bool autoUpdateFromLocatorAtInternetConnection;
        [AppliedWithChunk<Chunk0B005030>]
        [AppliedWithChunk<Chunk0B005054>]
        public bool AutoUpdateFromLocatorAtInternetConnection { get => autoUpdateFromLocatorAtInternetConnection; set => autoUpdateFromLocatorAtInternetConnection = value; }

        private string? autoUpdateLocatorDBUrl;
        [AppliedWithChunk<Chunk0B005030>]
        [AppliedWithChunk<Chunk0B005054>]
        public string? AutoUpdateLocatorDBUrl { get => autoUpdateLocatorDBUrl; set => autoUpdateLocatorDBUrl = value; }

        private string? blackListUrl;
        [AppliedWithChunk<Chunk0B005030>]
        [AppliedWithChunk<Chunk0B005054>]
        public string? BlackListUrl { get => blackListUrl; set => blackListUrl = value; }

        private bool enableCrashLogUpload;
        [AppliedWithChunk<Chunk0B005030>]
        [AppliedWithChunk<Chunk0B005054>]
        public bool EnableCrashLogUpload { get => enableCrashLogUpload; set => enableCrashLogUpload = value; }

        private bool networkUseNatUPnP;
        [AppliedWithChunk<Chunk0B005031>]
        [AppliedWithChunk<Chunk0B005036>]
        [AppliedWithChunk<Chunk0B005039>]
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        public bool NetworkUseNatUPnP { get => networkUseNatUPnP; set => networkUseNatUPnP = value; }

        private int tmBackgroundQuality;
        [AppliedWithChunk<Chunk0B005034>]
        [AppliedWithChunk<Chunk0B005052>]
        public int TmBackgroundQuality { get => tmBackgroundQuality; set => tmBackgroundQuality = value; }

        private bool networkTestInternetConnection;
        [AppliedWithChunk<Chunk0B005035>]
        [AppliedWithChunk<Chunk0B005043>]
        [AppliedWithChunk<Chunk0B005044>]
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        public bool NetworkTestInternetConnection { get => networkTestInternetConnection; set => networkTestInternetConnection = value; }

        private int networkP2PServerPort;
        [AppliedWithChunk<Chunk0B005036>]
        [AppliedWithChunk<Chunk0B005039>]
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        public int NetworkP2PServerPort { get => networkP2PServerPort; set => networkP2PServerPort = value; }

        private int networkServerBroadcastLength;
        [AppliedWithChunk<Chunk0B005036>]
        [AppliedWithChunk<Chunk0B005039>]
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        public int NetworkServerBroadcastLength { get => networkServerBroadcastLength; set => networkServerBroadcastLength = value; }

        private bool gameProfileEnableMulti;
        [AppliedWithChunk<Chunk0B005038>]
        [AppliedWithChunk<Chunk0B005048>]
        public bool GameProfileEnableMulti { get => gameProfileEnableMulti; set => gameProfileEnableMulti = value; }

        private string? gameProfileName;
        [AppliedWithChunk<Chunk0B005038>]
        [AppliedWithChunk<Chunk0B005048>]
        public string? GameProfileName { get => gameProfileName; set => gameProfileName = value; }

        private int networkDownload;
        [AppliedWithChunk<Chunk0B005039>]
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        public int NetworkDownload { get => networkDownload; set => networkDownload = value; }

        private int networkUpload;
        [AppliedWithChunk<Chunk0B005039>]
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        public int NetworkUpload { get => networkUpload; set => networkUpload = value; }

        private string? networkLastUsedMSAddress;
        [AppliedWithChunk<Chunk0B005043>]
        [AppliedWithChunk<Chunk0B005044>]
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        public string? NetworkLastUsedMSAddress { get => networkLastUsedMSAddress; set => networkLastUsedMSAddress = value; }

        private string? networkLastUsedMSPath;
        [AppliedWithChunk<Chunk0B005043>]
        [AppliedWithChunk<Chunk0B005044>]
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        public string? NetworkLastUsedMSPath { get => networkLastUsedMSPath; set => networkLastUsedMSPath = value; }

        private bool inputsEnableRumble;
        [AppliedWithChunk<Chunk0B005045>]
        public bool InputsEnableRumble { get => inputsEnableRumble; set => inputsEnableRumble = value; }

        private bool inputsCaptureKeyboard;
        [AppliedWithChunk<Chunk0B005045>]
        public bool InputsCaptureKeyboard { get => inputsCaptureKeyboard; set => inputsCaptureKeyboard = value; }

        private string? audioDevice_Oal;
        [AppliedWithChunk<Chunk0B00504F>]
        public string? AudioDevice_Oal { get => audioDevice_Oal; set => audioDevice_Oal = value; }

        private int playerShadow;
        [AppliedWithChunk<Chunk0B005052>]
        public int PlayerShadow { get => playerShadow; set => playerShadow = value; }

        private bool audioSoundHdr;
        [AppliedWithChunk<Chunk0B005053>]
        [AppliedWithChunk<Chunk0B005056>]
        public bool AudioSoundHdr { get => audioSoundHdr; set => audioSoundHdr = value; }

        private bool audioAllowHRTF;
        [AppliedWithChunk<Chunk0B005056>]
        public bool AudioAllowHRTF { get => audioAllowHRTF; set => audioAllowHRTF = value; }

        private int audioDontMuteWhenApplicationUnfocused;
        [AppliedWithChunk<Chunk0B005056>]
        public int AudioDontMuteWhenApplicationUnfocused { get => audioDontMuteWhenApplicationUnfocused; set => audioDontMuteWhenApplicationUnfocused = value; }

        private int networkSpeed;
        [AppliedWithChunk<Chunk0B005057>]
        [AppliedWithChunk<Chunk0B00505E>]
        public int NetworkSpeed { get => networkSpeed; set => networkSpeed = value; }

        private bool fileTransferEnableAvatarDownload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableAvatarDownload { get => fileTransferEnableAvatarDownload; set => fileTransferEnableAvatarDownload = value; }

        private bool fileTransferEnableAvatarUpload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableAvatarUpload { get => fileTransferEnableAvatarUpload; set => fileTransferEnableAvatarUpload = value; }

        private bool fileTransferEnableAvatarLocators;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableAvatarLocators { get => fileTransferEnableAvatarLocators; set => fileTransferEnableAvatarLocators = value; }

        private bool fileTransferEnableMapDownload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableMapDownload { get => fileTransferEnableMapDownload; set => fileTransferEnableMapDownload = value; }

        private bool fileTransferEnableMapUpload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableMapUpload { get => fileTransferEnableMapUpload; set => fileTransferEnableMapUpload = value; }

        private bool fileTransferEnableMapLocators;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableMapLocators { get => fileTransferEnableMapLocators; set => fileTransferEnableMapLocators = value; }

        private bool fileTransferEnableMapModDownload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableMapModDownload { get => fileTransferEnableMapModDownload; set => fileTransferEnableMapModDownload = value; }

        private bool fileTransferEnableMapModUpload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableMapModUpload { get => fileTransferEnableMapModUpload; set => fileTransferEnableMapModUpload = value; }

        private bool fileTransferEnableMapModLocators;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableMapModLocators { get => fileTransferEnableMapModLocators; set => fileTransferEnableMapModLocators = value; }

        private bool fileTransferEnableMapSkinDownload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableMapSkinDownload { get => fileTransferEnableMapSkinDownload; set => fileTransferEnableMapSkinDownload = value; }

        private bool fileTransferEnableMapSkinUpload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableMapSkinUpload { get => fileTransferEnableMapSkinUpload; set => fileTransferEnableMapSkinUpload = value; }

        private bool fileTransferEnableMapSkinLocators;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableMapSkinLocators { get => fileTransferEnableMapSkinLocators; set => fileTransferEnableMapSkinLocators = value; }

        private bool fileTransferEnableTagDownload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableTagDownload { get => fileTransferEnableTagDownload; set => fileTransferEnableTagDownload = value; }

        private bool fileTransferEnableTagUpload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableTagUpload { get => fileTransferEnableTagUpload; set => fileTransferEnableTagUpload = value; }

        private bool fileTransferEnableTagLocators;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableTagLocators { get => fileTransferEnableTagLocators; set => fileTransferEnableTagLocators = value; }

        private bool fileTransferEnableVehicleSkinDownload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableVehicleSkinDownload { get => fileTransferEnableVehicleSkinDownload; set => fileTransferEnableVehicleSkinDownload = value; }

        private bool fileTransferEnableVehicleSkinUpload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableVehicleSkinUpload { get => fileTransferEnableVehicleSkinUpload; set => fileTransferEnableVehicleSkinUpload = value; }

        private bool fileTransferEnableVehicleSkinLocators;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableVehicleSkinLocators { get => fileTransferEnableVehicleSkinLocators; set => fileTransferEnableVehicleSkinLocators = value; }

        private bool fileTransferEnableUnknownTypeDownload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableUnknownTypeDownload { get => fileTransferEnableUnknownTypeDownload; set => fileTransferEnableUnknownTypeDownload = value; }

        private bool fileTransferEnableUnknownTypeUpload;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableUnknownTypeUpload { get => fileTransferEnableUnknownTypeUpload; set => fileTransferEnableUnknownTypeUpload = value; }

        private bool fileTransferEnableUnknownTypeLocators;
        [AppliedWithChunk<Chunk0B005059>]
        public bool FileTransferEnableUnknownTypeLocators { get => fileTransferEnableUnknownTypeLocators; set => fileTransferEnableUnknownTypeLocators = value; }

        private bool disableReplayRecording;
        [AppliedWithChunk<Chunk0B00505A>]
        public bool DisableReplayRecording { get => disableReplayRecording; set => disableReplayRecording = value; }

        private string? antiCheatServerUrl;
        [AppliedWithChunk<Chunk0B00505B>]
        public string? AntiCheatServerUrl { get => antiCheatServerUrl; set => antiCheatServerUrl = value; }

        private int smMaxPlayerResimStepPerFrame;
        [AppliedWithChunk<Chunk0B00505C>]
        public int SmMaxPlayerResimStepPerFrame { get => smMaxPlayerResimStepPerFrame; set => smMaxPlayerResimStepPerFrame = value; }

        private string? networkProxyLogin;
        [AppliedWithChunk<Chunk0B00505E>]
        public string? NetworkProxyLogin { get => networkProxyLogin; set => networkProxyLogin = value; }

        private string? networkProxyPassword;
        [AppliedWithChunk<Chunk0B00505E>]
        public string? NetworkProxyPassword { get => networkProxyPassword; set => networkProxyPassword = value; }

        private string? networkProxyAddress;
        [AppliedWithChunk<Chunk0B00505F>]
        public string? NetworkProxyAddress { get => networkProxyAddress; set => networkProxyAddress = value; }

        [Chunk(0x0B005002)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU)]
        public partial class Chunk0B005002 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005002;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU;

            public string? U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
            }
        }

        [Chunk(0x0B005004)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU)]
        public partial class Chunk0B005004 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005004;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU;

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.audioEnabled);
                rw.Single(ref n.audioSoundVolume);
                rw.Single(ref n.audioMusicVolume);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Boolean(ref n.audioAllowEFX);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
            }
        }

        [Chunk(0x0B005005)]
        public partial class Chunk0B005005 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005005;

            public int U01;
            public int U02;
            public int U03;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
            }
        }

        [Chunk(0x0B005007)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU)]
        public partial class Chunk0B005007 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005007;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU;

            public string? U01;
            public string? U02;
            public string? U03;
            public bool U04;
            public DateTime? U05;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
                rw.String(ref U02);
                rw.String(ref U03);
                rw.Boolean(ref U04);
                rw.FileTime(ref U05);
            }
        }

        [Chunk(0x0B005008)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005008 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005008;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.String(ref n.desiredLanguageId);
            }
        }

        [Chunk(0x0B005009)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005009 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005009;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public string? U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
                rw.String(ref U01);
                rw.String(ref U01);
                rw.String(ref U01);
                rw.String(ref U01);
                rw.String(ref U01);
            }
        }

        [Chunk(0x0B00500A)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU)]
        public partial class Chunk0B00500A : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00500A;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU;

            public Int2 U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;
            public bool U07;
            public bool U08;
            public int U09;
            public int U10;
            public int U11;
            public bool U12;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Int2(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
                rw.Boolean(ref U07);
                rw.Boolean(ref U08);
                rw.Int32(ref U09);
                rw.Int32(ref U10);
                rw.Int32(ref U11);
                rw.Boolean(ref U12);
            }
        }

        [Chunk(0x0B00500B)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B00500B : Chunk0B005005
        {
            public override uint Id => 0x0B00500B;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU | GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public int U04;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                base.ReadWrite(n, rw);
                rw.Int32(ref U04);
            }
        }

        [Chunk(0x0B00500C)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU)]
        public partial class Chunk0B00500C : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00500C;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU;


            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isIgnorePlayerSkins);
            }
        }

        [Chunk(0x0B00500D)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU)]
        public partial class Chunk0B00500D : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00500D;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU;

            public string? U01;
            public string? U02;
            public string? U03;
            public string? U04;
            public string? U05;
            public int U06;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
                rw.String(ref U02);
                rw.Boolean(ref n.networkUseProxy);
                rw.String(ref U03);
                rw.String(ref U04);
                rw.String(ref U05);
                rw.Int32(ref n.networkServerPort);
                rw.Int32(ref n.networkClientPort);
                rw.Boolean(ref n.networkForceUseLocalAddress);
                rw.String(ref n.networkForceServerAddress);
                rw.Int32(ref U06);
            }
        }

        [Chunk(0x0B00500E)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU)]
        public partial class Chunk0B00500E : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00500E;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU;

            public int U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.tmCarQuality);
                rw.Int32(ref U01);
                rw.Int32(ref n.tmOpponents);
            }
        }

        [Chunk(0x0B00500F)]
        [ChunkGameVersion(GameVersion.TM10 | GameVersion.TMPU)]
        public partial class Chunk0B00500F : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00500F;

            public override GameVersion GameVersion => GameVersion.TM10 | GameVersion.TMPU;

            public float U01;
            public float U02;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
            }
        }

        [Chunk(0x0B005012)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk0B005012 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005012;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC;

            public string? U01;
            public string? U02;
            public string? U03;
            public bool U04;
            public int U05;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
                rw.String(ref U02);
                rw.String(ref U03);
                rw.Boolean(ref U04);
                rw.Int32(ref U05);
            }
        }

        [Chunk(0x0B00501D)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5)]
        public partial class Chunk0B00501D : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00501D;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5;


            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isIgnorePlayerSkins);
                rw.Boolean(ref n.isSkipRollingDemo);
            }
        }

        [Chunk(0x0B005020)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005020 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005020;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isSafeMode);
                rw.Node<CSystemConfigDisplay>(ref n.display);
            }
        }

        [Chunk(0x0B005022)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5)]
        public partial class Chunk0B005022 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005022;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5;

            public float U01;
            public float U02;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Boolean(ref n.inputsAlternateMethod);
                rw.Boolean(ref n.inputsFreezeUnusedAxes);
            }
        }

        [Chunk(0x0B005027)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX)]
        public partial class Chunk0B005027 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005027;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX;

            public bool U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0B005028)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5)]
        public partial class Chunk0B005028 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005028;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5;

            public int U01;
            public int U02;
            public int U03;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.audioEnabled);
                rw.Single(ref n.audioSoundVolume);
                rw.Single(ref n.audioMusicVolume);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Boolean(ref n.audioAllowEFX);
                rw.Boolean(ref n.audioDisableDoppler);
                rw.Int32(ref n.audioGlobalQuality);
            }
        }

        [Chunk(0x0B00502B)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B00502B : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00502B;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public int U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Boolean(ref n.advertising_DisabledByUser);
                rw.Single(ref n.advertising_TunningCoef);
            }
        }

        [Chunk(0x0B00502C)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX)]
        public partial class Chunk0B00502C : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00502C;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX;

            public int U01;
            public int U02;
            public bool U03;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.tmCarQuality);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref n.tmOpponents);
                rw.Int32(ref n.tmMaxOpponents);
                rw.Boolean(ref U03);
            }
        }

        [Chunk(0x0B005030)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF)]
        public partial class Chunk0B005030 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005030;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF;

            public int U01;
            public bool U02;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.fileTransferEnableDownload);
                rw.Boolean(ref n.fileTransferEnableUpload);
                rw.Int32(ref U01);
                rw.Boolean(ref U02);
                rw.Boolean(ref n.enableLocators);
                rw.Boolean(ref n.autoUpdateFromLocator);
                rw.Boolean(ref n.autoUpdateFromLocatorAtInternetConnection);
                rw.String(ref n.autoUpdateLocatorDBUrl);
                rw.String(ref n.blackListUrl);
                rw.Boolean(ref n.enableCrashLogUpload);
            }
        }

        [Chunk(0x0B005031)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX)]
        public partial class Chunk0B005031 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005031;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX;

            public string? U01;
            public string? U02;
            public int U03;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.networkUseProxy);
                rw.String(ref U01);
                rw.String(ref U02);
                rw.Int32(ref n.networkServerPort);
                rw.Int32(ref n.networkClientPort);
                rw.Boolean(ref n.networkForceUseLocalAddress);
                rw.String(ref n.networkForceServerAddress);
                rw.Int32(ref U03);
                rw.Boolean(ref n.networkUseNatUPnP);
            }
        }

        [Chunk(0x0B005034)]
        [ChunkGameVersion(GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF)]
        public partial class Chunk0B005034 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005034;

            public override GameVersion GameVersion => GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF;

            public int U01;
            public int U02;
            public bool U03;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.tmCarQuality);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref n.tmOpponents);
                rw.Int32(ref n.tmMaxOpponents);
                rw.Boolean(ref U03);
                rw.Int32(ref n.tmBackgroundQuality);
            }
        }

        [Chunk(0x0B005035)]
        [ChunkGameVersion(GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5)]
        public partial class Chunk0B005035 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005035;

            public override GameVersion GameVersion => GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5;

            public bool U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Boolean(ref n.networkTestInternetConnection);
            }
        }

        [Chunk(0x0B005036)]
        [ChunkGameVersion(GameVersion.TMNESWC)]
        public partial class Chunk0B005036 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005036;

            public override GameVersion GameVersion => GameVersion.TMNESWC;

            public string? U01;
            public string? U02;
            public int U03;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.networkUseProxy);
                rw.String(ref U01);
                rw.String(ref U02);
                rw.Int32(ref n.networkServerPort);
                rw.Int32(ref n.networkP2PServerPort);
                rw.Int32(ref n.networkClientPort);
                rw.Int32(ref n.networkServerBroadcastLength);
                rw.Boolean(ref n.networkForceUseLocalAddress);
                rw.String(ref n.networkForceServerAddress);
                rw.Int32(ref U03);
                rw.Boolean(ref n.networkUseNatUPnP);
            }
        }

        [Chunk(0x0B005037)]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.VSK5)]
        public partial class Chunk0B005037 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005037;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.VSK5;

            public string? U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
            }
        }

        [Chunk(0x0B005038)]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.VSK5)]
        public partial class Chunk0B005038 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005038;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.VSK5;


            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.gameProfileEnableMulti);
                rw.Id(ref n.gameProfileName);
            }
        }

        [Chunk(0x0B005039)]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF)]
        public partial class Chunk0B005039 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005039;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF;

            public string? U01;
            public string? U02;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.networkUseProxy);
                rw.String(ref U01);
                rw.String(ref U02);
                rw.Int32(ref n.networkServerPort);
                rw.Int32(ref n.networkP2PServerPort);
                rw.Int32(ref n.networkClientPort);
                rw.Int32(ref n.networkServerBroadcastLength);
                rw.Boolean(ref n.networkForceUseLocalAddress);
                rw.String(ref n.networkForceServerAddress);
                rw.Int32(ref n.networkDownload);
                rw.Int32(ref n.networkUpload);
                rw.Boolean(ref n.networkUseNatUPnP);
            }
        }

        [Chunk(0x0B00503A)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B00503A : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00503A;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public string? U01;
            public string? U02;
            public int U03;
            public DateTime? U04;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
                rw.String(ref U02);
                rw.Int32(ref U03);
                rw.FileTime(ref U04);
            }
        }

        [Chunk(0x0B00503D)]
        public partial class Chunk0B00503D : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00503D;

            public int U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isIgnorePlayerSkins);
                rw.Boolean(ref n.isSkipRollingDemo);
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0B00503E)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B00503E : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00503E;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public DateTime? U01;
#if NET7_0_OR_GREATER
            public UInt128 U02;

#endif
            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.FileTime(ref U01);
#if NET7_0_OR_GREATER
                rw.UInt128(ref U02);
#endif
            }
        }

        [Chunk(0x0B005041)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk0B005041 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005041;

            public override GameVersion GameVersion => GameVersion.TMF;

            public string? U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
            }
        }

        [Chunk(0x0B005043)]
        public partial class Chunk0B005043 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005043;

            public bool U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Boolean(ref n.networkTestInternetConnection);
                rw.String(ref n.networkLastUsedMSAddress);
                rw.String(ref n.networkLastUsedMSPath);
            }
        }

        [Chunk(0x0B005044)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk0B005044 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005044;

            public override GameVersion GameVersion => GameVersion.TMF;

            public int[]? U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.networkTestInternetConnection);
                rw.String(ref n.networkLastUsedMSAddress);
                rw.String(ref n.networkLastUsedMSPath);
                rw.Array<int>(ref U01!);
            }
        }

        [Chunk(0x0B005045)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005045 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005045;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.inputsAlternateMethod);
                rw.Boolean(ref n.inputsFreezeUnusedAxes);
                rw.Boolean(ref n.inputsEnableRumble);
                rw.Boolean(ref n.inputsCaptureKeyboard);
            }
        }

        [Chunk(0x0B005047)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005047 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005047;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public bool U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0B005048)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005048 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005048;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.gameProfileEnableMulti);
                rw.String(ref n.gameProfileName);
            }
        }

        [Chunk(0x0B005049)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005049 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005049;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public DateTime? U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.FileTime(ref U01);
            }
        }

        [Chunk(0x0B00504A)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B00504A : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00504A;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public int U01;
            public int U02;
            public int U03;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isIgnorePlayerSkins);
                rw.Boolean(ref n.isSkipRollingDemo);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
            }
        }

        [Chunk(0x0B00504C)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk0B00504C : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00504C;

            public override GameVersion GameVersion => GameVersion.TMF;

            public bool U01;
            public bool U02;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
            }
        }

        [Chunk(0x0B00504D)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk0B00504D : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00504D;

            public override GameVersion GameVersion => GameVersion.TMF;

            public string? U01;
            public bool U02;
            public bool U03;
            public bool U04;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
                rw.Boolean(ref U02);
                rw.Boolean(ref U03);
                rw.Boolean(ref U04);
            }
        }

        [Chunk(0x0B00504E)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3)]
        public partial class Chunk0B00504E : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00504E;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3;

            public string[]? U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.ArrayString(ref U01!);
            }
        }

        [Chunk(0x0B00504F)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B00504F : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00504F;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public int U01;
            public int U02;
            public int U03;
            public bool U04;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.audioEnabled);
                rw.Single(ref n.audioSoundVolume);
                rw.Single(ref n.audioMusicVolume);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Boolean(ref n.audioAllowEFX);
                rw.Boolean(ref n.audioDisableDoppler);
                rw.Boolean(ref U04);
                rw.Int32(ref n.audioGlobalQuality);
                rw.String(ref n.audioDevice_Oal);
            }
        }

        [Chunk(0x0B005050)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005050 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005050;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public bool U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0B005051)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005051 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005051;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public string? U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
            }
        }

        [Chunk(0x0B005052)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005052 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005052;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public int U01;
            public int U02;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.tmCarQuality);
                rw.Int32(ref U01);
                rw.Int32(ref n.playerShadow);
                rw.Int32(ref U02);
                rw.Int32(ref n.tmOpponents);
                rw.Int32(ref n.tmMaxOpponents);
                rw.Int32(ref n.tmBackgroundQuality);
            }
        }

        [Chunk(0x0B005053)]
        public partial class Chunk0B005053 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005053;


            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.audioSoundHdr);
            }
        }

        [Chunk(0x0B005054)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005054 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005054;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public ulong U01;
            public bool U02;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.fileTransferEnableDownload);
                rw.Boolean(ref n.fileTransferEnableUpload);
                rw.UInt64(ref U01);
                rw.Boolean(ref U02);
                rw.Boolean(ref n.enableLocators);
                rw.Boolean(ref n.autoUpdateFromLocator);
                rw.Boolean(ref n.autoUpdateFromLocatorAtInternetConnection);
                rw.String(ref n.autoUpdateLocatorDBUrl);
                rw.String(ref n.blackListUrl);
                rw.Boolean(ref n.enableCrashLogUpload);
            }
        }

        [Chunk(0x0B005055)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005055 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005055;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public string? U01;
            public bool U02;
            public bool U03;
            public bool U04;
            public bool U05;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.String(ref U01);
                rw.Boolean(ref U02);
                rw.Boolean(ref U03);
                rw.Boolean(ref U04);
                rw.Boolean(ref U05);
            }
        }

        [Chunk(0x0B005056)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005056 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005056;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public bool U01;
            public int U02;
            public bool U03;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Boolean(ref n.audioAllowHRTF);
                rw.Int32(ref n.audioDontMuteWhenApplicationUnfocused);
                rw.Int32(ref U02);
                rw.Boolean(ref n.audioSoundHdr);
                rw.Boolean(ref U03);
            }
        }

        [Chunk(0x0B005057)]
        public partial class Chunk0B005057 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005057;

            public string? U01;
            public string? U02;
            public int[]? U03;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.networkUseProxy);
                rw.String(ref U01);
                rw.String(ref U02);
                rw.Int32(ref n.networkServerPort);
                rw.Int32(ref n.networkP2PServerPort);
                rw.Int32(ref n.networkClientPort);
                rw.Int32(ref n.networkServerBroadcastLength);
                rw.Boolean(ref n.networkForceUseLocalAddress);
                rw.String(ref n.networkForceServerAddress);
                rw.Int32(ref n.networkDownload);
                rw.Int32(ref n.networkUpload);
                rw.Boolean(ref n.networkUseNatUPnP);
                rw.Boolean(ref n.networkTestInternetConnection);
                rw.String(ref n.networkLastUsedMSAddress);
                rw.String(ref n.networkLastUsedMSPath);
                rw.Array<int>(ref U03!);
                rw.Int32(ref n.networkSpeed);
            }
        }

        [Chunk(0x0B005058)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005058 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005058;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public int U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0B005059)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B005059 : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B005059;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.fileTransferEnableAvatarDownload);
                rw.Boolean(ref n.fileTransferEnableAvatarUpload);
                rw.Boolean(ref n.fileTransferEnableAvatarLocators);
                rw.Boolean(ref n.fileTransferEnableMapDownload);
                rw.Boolean(ref n.fileTransferEnableMapUpload);
                rw.Boolean(ref n.fileTransferEnableMapLocators);
                rw.Boolean(ref n.fileTransferEnableMapModDownload);
                rw.Boolean(ref n.fileTransferEnableMapModUpload);
                rw.Boolean(ref n.fileTransferEnableMapModLocators);
                rw.Boolean(ref n.fileTransferEnableMapSkinDownload);
                rw.Boolean(ref n.fileTransferEnableMapSkinUpload);
                rw.Boolean(ref n.fileTransferEnableMapSkinLocators);
                rw.Boolean(ref n.fileTransferEnableTagDownload);
                rw.Boolean(ref n.fileTransferEnableTagUpload);
                rw.Boolean(ref n.fileTransferEnableTagLocators);
                rw.Boolean(ref n.fileTransferEnableVehicleSkinDownload);
                rw.Boolean(ref n.fileTransferEnableVehicleSkinUpload);
                rw.Boolean(ref n.fileTransferEnableVehicleSkinLocators);
                rw.Boolean(ref n.fileTransferEnableUnknownTypeDownload);
                rw.Boolean(ref n.fileTransferEnableUnknownTypeUpload);
                rw.Boolean(ref n.fileTransferEnableUnknownTypeLocators);
            }
        }

        [Chunk(0x0B00505A)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B00505A : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00505A;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public bool U01;
            public bool U02;
            public bool U03;
            public int U04;
            public int U05;
            public int U06;
            public string? U07;
            public string? U08;
            public float U09;
            public float U10;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.disableReplayRecording);
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
                rw.Boolean(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
                rw.String(ref U07);
                rw.String(ref U08);
                rw.Single(ref U09);
                rw.Single(ref U10);
            }
        }

        [Chunk(0x0B00505B)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B00505B : SkippableChunk<CSystemConfig>, IVersionable
        {
            public override uint Id => 0x0B00505B;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public int Version { get; set; }


            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref n.antiCheatServerUrl);
            }
        }

        [Chunk(0x0B00505C)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B00505C : SkippableChunk<CSystemConfig>, IVersionable
        {
            public override uint Id => 0x0B00505C;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public int Version { get; set; }


            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref n.smMaxPlayerResimStepPerFrame);
            }
        }

        [Chunk(0x0B00505D)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B00505D : SkippableChunk<CSystemConfig>, IVersionable
        {
            public override uint Id => 0x0B00505D;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public int Version { get; set; }

            public string? U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.String(ref U01);
            }
        }

        [Chunk(0x0B00505E)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B00505E : SkippableChunk<CSystemConfig>, IVersionable
        {
            public override uint Id => 0x0B00505E;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public int Version { get; set; }

            public int[]? U01;

            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Boolean(ref n.networkUseProxy);
                rw.String(ref n.networkProxyLogin);
                rw.String(ref n.networkProxyPassword);
                rw.Int32(ref n.networkServerPort);
                rw.Int32(ref n.networkP2PServerPort);
                rw.Int32(ref n.networkClientPort);
                rw.Int32(ref n.networkServerBroadcastLength);
                rw.Boolean(ref n.networkForceUseLocalAddress);
                rw.String(ref n.networkForceServerAddress);
                rw.Int32(ref n.networkDownload);
                rw.Int32(ref n.networkUpload);
                rw.Boolean(ref n.networkUseNatUPnP);
                rw.Boolean(ref n.networkTestInternetConnection);
                rw.String(ref n.networkLastUsedMSAddress);
                rw.String(ref n.networkLastUsedMSPath);
                rw.Array<int>(ref U01!);
                rw.Int32(ref n.networkSpeed);
            }
        }

        [Chunk(0x0B00505F)]
        [ChunkGameVersion(GameVersion.MP4)]
        public partial class Chunk0B00505F : SkippableChunk<CSystemConfig>
        {
            public override uint Id => 0x0B00505F;

            public override GameVersion GameVersion => GameVersion.MP4;


            public override void ReadWrite(CSystemConfig n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.networkUseProxy);
                rw.String(ref n.networkProxyAddress);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0B005002 => new Chunk0B005002(),
            0x0B005004 => new Chunk0B005004(),
            0x0B005005 => new Chunk0B005005(),
            0x0B005007 => new Chunk0B005007(),
            0x0B005008 => new Chunk0B005008(),
            0x0B005009 => new Chunk0B005009(),
            0x0B00500A => new Chunk0B00500A(),
            0x0B00500B => new Chunk0B00500B(),
            0x0B00500C => new Chunk0B00500C(),
            0x0B00500D => new Chunk0B00500D(),
            0x0B00500E => new Chunk0B00500E(),
            0x0B00500F => new Chunk0B00500F(),
            0x0B005012 => new Chunk0B005012(),
            0x0B00501D => new Chunk0B00501D(),
            0x0B005020 => new Chunk0B005020(),
            0x0B005022 => new Chunk0B005022(),
            0x0B005027 => new Chunk0B005027(),
            0x0B005028 => new Chunk0B005028(),
            0x0B00502B => new Chunk0B00502B(),
            0x0B00502C => new Chunk0B00502C(),
            0x0B005030 => new Chunk0B005030(),
            0x0B005031 => new Chunk0B005031(),
            0x0B005034 => new Chunk0B005034(),
            0x0B005035 => new Chunk0B005035(),
            0x0B005036 => new Chunk0B005036(),
            0x0B005037 => new Chunk0B005037(),
            0x0B005038 => new Chunk0B005038(),
            0x0B005039 => new Chunk0B005039(),
            0x0B00503A => new Chunk0B00503A(),
            0x0B00503D => new Chunk0B00503D(),
            0x0B00503E => new Chunk0B00503E(),
            0x0B005041 => new Chunk0B005041(),
            0x0B005043 => new Chunk0B005043(),
            0x0B005044 => new Chunk0B005044(),
            0x0B005045 => new Chunk0B005045(),
            0x0B005047 => new Chunk0B005047(),
            0x0B005048 => new Chunk0B005048(),
            0x0B005049 => new Chunk0B005049(),
            0x0B00504A => new Chunk0B00504A(),
            0x0B00504C => new Chunk0B00504C(),
            0x0B00504D => new Chunk0B00504D(),
            0x0B00504E => new Chunk0B00504E(),
            0x0B00504F => new Chunk0B00504F(),
            0x0B005050 => new Chunk0B005050(),
            0x0B005051 => new Chunk0B005051(),
            0x0B005052 => new Chunk0B005052(),
            0x0B005053 => new Chunk0B005053(),
            0x0B005054 => new Chunk0B005054(),
            0x0B005055 => new Chunk0B005055(),
            0x0B005056 => new Chunk0B005056(),
            0x0B005057 => new Chunk0B005057(),
            0x0B005058 => new Chunk0B005058(),
            0x0B005059 => new Chunk0B005059(),
            0x0B00505A => new Chunk0B00505A(),
            0x0B00505B => new Chunk0B00505B(),
            0x0B00505C => new Chunk0B00505C(),
            0x0B00505D => new Chunk0B00505D(),
            0x0B00505E => new Chunk0B00505E(),
            0x0B00505F => new Chunk0B00505F(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x0B013000)]
    public partial class CSystemConfigDisplay : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x0B013000;

        private Int2 screenSizeFS;
        [AppliedWithChunk<Chunk0B013001>]
        [AppliedWithChunk<Chunk0B013029>]
        [AppliedWithChunk<Chunk0B013036>]
        public Int2 ScreenSizeFS { get => screenSizeFS; set => screenSizeFS = value; }

        private int refreshRate;
        [AppliedWithChunk<Chunk0B013001>]
        [AppliedWithChunk<Chunk0B013029>]
        [AppliedWithChunk<Chunk0B013036>]
        public int RefreshRate { get => refreshRate; set => refreshRate = value; }

        private bool emulateCursorGDI;
        [AppliedWithChunk<Chunk0B013003>]
        [AppliedWithChunk<Chunk0B013026>]
        public bool EmulateCursorGDI { get => emulateCursorGDI; set => emulateCursorGDI = value; }

        private bool optimPartDynaGeom;
        [AppliedWithChunk<Chunk0B013003>]
        [AppliedWithChunk<Chunk0B013026>]
        public bool OptimPartDynaGeom { get => optimPartDynaGeom; set => optimPartDynaGeom = value; }

        private bool enableFullscreenGDI;
        [AppliedWithChunk<Chunk0B013005>]
        public bool EnableFullscreenGDI { get => enableFullscreenGDI; set => enableFullscreenGDI = value; }

        private int zClipNbBlock;
        [AppliedWithChunk<Chunk0B013008>]
        public int ZClipNbBlock { get => zClipNbBlock; set => zClipNbBlock = value; }

        private bool postFx;
        [AppliedWithChunk<Chunk0B013009>]
        public bool PostFx { get => postFx; set => postFx = value; }

        private bool disableZBufferRange;
        [AppliedWithChunk<Chunk0B01300B>]
        public bool DisableZBufferRange { get => disableZBufferRange; set => disableZBufferRange = value; }

        private float agpUseFactor;
        [AppliedWithChunk<Chunk0B01300B>]
        public float AgpUseFactor { get => agpUseFactor; set => agpUseFactor = value; }

        private bool customize;
        [AppliedWithChunk<Chunk0B01300D>]
        [AppliedWithChunk<Chunk0B013022>]
        [AppliedWithChunk<Chunk0B01302A>]
        public bool Customize { get => customize; set => customize = value; }

        private float geomLodScaleZ;
        [AppliedWithChunk<Chunk0B013010>]
        public float GeomLodScaleZ { get => geomLodScaleZ; set => geomLodScaleZ = value; }

        private bool disableWindowedAntiAlias;
        [AppliedWithChunk<Chunk0B013015>]
        public bool DisableWindowedAntiAlias { get => disableWindowedAntiAlias; set => disableWindowedAntiAlias = value; }

        private bool enableCheckLags;
        [AppliedWithChunk<Chunk0B013016>]
        public bool EnableCheckLags { get => enableCheckLags; set => enableCheckLags = value; }

        private bool multiThread;
        [AppliedWithChunk<Chunk0B01301C>]
        public bool MultiThread { get => multiThread; set => multiThread = value; }

        private int threadCountMax;
        [AppliedWithChunk<Chunk0B01301C>]
        public int ThreadCountMax { get => threadCountMax; set => threadCountMax = value; }

        private bool stereoByDefault;
        [AppliedWithChunk<Chunk0B013020>]
        public bool StereoByDefault { get => stereoByDefault; set => stereoByDefault = value; }

        private bool stereoAdvanced;
        [AppliedWithChunk<Chunk0B013020>]
        public bool StereoAdvanced { get => stereoAdvanced; set => stereoAdvanced = value; }

        private bool waterGeomStadium;
        [AppliedWithChunk<Chunk0B013021>]
        public bool WaterGeomStadium { get => waterGeomStadium; set => waterGeomStadium = value; }

        private EFilterAnisoQ filterAnisoQ;
        [AppliedWithChunk<Chunk0B013022>]
        [AppliedWithChunk<Chunk0B01302A>]
        public EFilterAnisoQ FilterAnisoQ { get => filterAnisoQ; set => filterAnisoQ = value; }

        private EFxBloomHdr fxBloomHdr;
        [AppliedWithChunk<Chunk0B013025>]
        public EFxBloomHdr FxBloomHdr { get => fxBloomHdr; set => fxBloomHdr = value; }

        private EGpuSync gpuSync0;
        [AppliedWithChunk<Chunk0B013026>]
        public EGpuSync GpuSync0 { get => gpuSync0; set => gpuSync0 = value; }

        private EDisplaySync displaySync;
        [AppliedWithChunk<Chunk0B013029>]
        [AppliedWithChunk<Chunk0B013036>]
        public EDisplaySync DisplaySync { get => displaySync; set => displaySync = value; }

        private EShaderQ shaderQuality;
        [AppliedWithChunk<Chunk0B01302A>]
        public EShaderQ ShaderQuality { get => shaderQuality; set => shaderQuality = value; }

        private EVehicleReflect vehicleReflect;
        [AppliedWithChunk<Chunk0B01302C>]
        public EVehicleReflect VehicleReflect { get => vehicleReflect; set => vehicleReflect = value; }

        private EFxMotionBlur fxMotionBlur;
        [AppliedWithChunk<Chunk0B01302D>]
        public EFxMotionBlur FxMotionBlur { get => fxMotionBlur; set => fxMotionBlur = value; }

        private int maxFps;
        [AppliedWithChunk<Chunk0B01302F>]
        public int MaxFps { get => maxFps; set => maxFps = value; }

        private ELightMapQuality lM_Quality;
        [AppliedWithChunk<Chunk0B013030>]
        public ELightMapQuality LM_Quality { get => lM_Quality; set => lM_Quality = value; }

        private bool lM_QUltra;
        [AppliedWithChunk<Chunk0B013030>]
        public bool LM_QUltra { get => lM_QUltra; set => lM_QUltra = value; }

        private bool lM_iLight;
        [AppliedWithChunk<Chunk0B013030>]
        public bool LM_iLight { get => lM_iLight; set => lM_iLight = value; }

        private bool decals_3D__TextureDecals;
        [AppliedWithChunk<Chunk0B013031>]
        public bool Decals_3D__TextureDecals { get => decals_3D__TextureDecals; set => decals_3D__TextureDecals = value; }

        private bool decals_2D__TextureDecals;
        [AppliedWithChunk<Chunk0B013031>]
        public bool Decals_2D__TextureDecals { get => decals_2D__TextureDecals; set => decals_2D__TextureDecals = value; }

        private bool disableHdrCubeRenderMipMap;
        [AppliedWithChunk<Chunk0B013033>]
        public bool DisableHdrCubeRenderMipMap { get => disableHdrCubeRenderMipMap; set => disableHdrCubeRenderMipMap = value; }

        private float fxMotionBlurIntens;
        [AppliedWithChunk<Chunk0B013035>]
        public float FxMotionBlurIntens { get => fxMotionBlurIntens; set => fxMotionBlurIntens = value; }

        private EDisplayMode displayMode;
        [AppliedWithChunk<Chunk0B013036>]
        public EDisplayMode DisplayMode { get => displayMode; set => displayMode = value; }

        private string? adapter;
        [AppliedWithChunk<Chunk0B013036>]
        public string? Adapter { get => adapter; set => adapter = value; }

        private EScreenShotExt screenShotExt;
        [AppliedWithChunk<Chunk0B013039>]
        public EScreenShotExt ScreenShotExt { get => screenShotExt; set => screenShotExt = value; }

        private float particleMaxGpuLoadMs;
        [AppliedWithChunk<Chunk0B01303B>]
        public float ParticleMaxGpuLoadMs { get => particleMaxGpuLoadMs; set => particleMaxGpuLoadMs = value; }

        private bool asyncRender;
        [AppliedWithChunk<Chunk0B01303D>]
        public bool AsyncRender { get => asyncRender; set => asyncRender = value; }

        [Chunk(0x0B013001)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF)]
        public partial class Chunk0B013001 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013001;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF;

            public int U01;
            public int U02;
            public int U03;
            public bool U04;
            public bool U05;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int2(ref n.screenSizeFS);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref n.refreshRate);
                rw.Boolean(ref U04); // DisplaySync and DisplayMode
                rw.Boolean(ref U05);
            }
        }

        [Chunk(0x0B013003)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF)]
        public partial class Chunk0B013003 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013003;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF;

            public bool U01;
            public int U02;
            public int U03;
            public bool U04;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Int32(ref U02); // something with GpuSync0
                rw.Boolean(ref n.emulateCursorGDI);
                rw.Int32(ref U03);
                rw.Boolean(ref n.optimPartDynaGeom);
                rw.Boolean(ref U04);
            }
        }

        [Chunk(0x0B013004)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013004 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013004;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public bool U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01); // sometimes weird number?
            }
        }

        [Chunk(0x0B013005)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013005 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013005;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.enableFullscreenGDI);
            }
        }

        [Chunk(0x0B013008)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013008 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013008;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public int U01;
            public int U02;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref n.zClipNbBlock);
            }
        }

        [Chunk(0x0B013009)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013009 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013009;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public int U01;
            public int U02;
            public bool U03;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Boolean(ref n.postFx);
                rw.Boolean(ref U03);
            }
        }

        [Chunk(0x0B01300A)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF)]
        public partial class Chunk0B01300A : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01300A;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF;

            public bool U01;
            public bool U02;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
                rw.Boolean(ref U02);
            }
        }

        [Chunk(0x0B01300B)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B01300B : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01300B;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.disableZBufferRange);
                rw.Single(ref n.agpUseFactor);
            }
        }

        [Chunk(0x0B01300D)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5)]
        public partial class Chunk0B01300D : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01300D;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5;

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;
            public int U06;
            public int U07;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Boolean(ref n.customize);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.Int32(ref U06);
                rw.Int32(ref U07);
            }
        }

        [Chunk(0x0B01300E)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC)]
        public partial class Chunk0B01300E : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01300E;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC;

            public bool U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0B01300F)]
        [ChunkGameVersion(GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B01300F : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01300F;

            public override GameVersion GameVersion => GameVersion.TMO | GameVersion.TMSX | GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public bool U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0B013010)]
        [ChunkGameVersion(GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF)]
        public partial class Chunk0B013010 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013010;

            public override GameVersion GameVersion => GameVersion.TMNESWC | GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Single(ref n.geomLodScaleZ);
            }
        }

        [Chunk(0x0B013011)]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF)]
        public partial class Chunk0B013011 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013011;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF;

            public bool U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0B013013)]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF)]
        public partial class Chunk0B013013 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013013;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF;

            public int U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0B013015)]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013015 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013015;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.disableWindowedAntiAlias);
            }
        }

        [Chunk(0x0B013016)]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013016 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013016;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.enableCheckLags);
            }
        }

        [Chunk(0x0B013017)]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013017 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013017;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public int U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01); // bool but weird number
            }
        }

        [Chunk(0x0B013018)]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013018 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013018;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public int U01 = 8;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0B013019)]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013019 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013019;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public int U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01); // bool but weird number
            }
        }

        [Chunk(0x0B01301A)]
        [ChunkGameVersion(GameVersion.TMU | GameVersion.VSK5)]
        public partial class Chunk0B01301A : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01301A;

            public override GameVersion GameVersion => GameVersion.TMU | GameVersion.VSK5;

            public bool U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0B01301B)]
        [ChunkGameVersion(GameVersion.VSK5 | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B01301B : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01301B;

            public override GameVersion GameVersion => GameVersion.VSK5 | GameVersion.TMU | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;

            public int U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0B01301C)]
        [ChunkGameVersion(GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B01301C : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01301C;

            public override GameVersion GameVersion => GameVersion.VSK5 | GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.multiThread);
                rw.Int32(ref n.threadCountMax);
            }
        }

        [Chunk(0x0B01301D)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk0B01301D : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01301D;

            public override GameVersion GameVersion => GameVersion.TMF;

            public int U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0B01301E)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk0B01301E : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01301E;

            public override GameVersion GameVersion => GameVersion.TMF;

            public bool U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0B013020)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013020 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013020;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.stereoByDefault);
                rw.Boolean(ref n.stereoAdvanced);
            }
        }

        [Chunk(0x0B013021)]
        [ChunkGameVersion(GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013021 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013021;

            public override GameVersion GameVersion => GameVersion.TMF | GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.waterGeomStadium);
            }
        }

        [Chunk(0x0B013022)]
        [ChunkGameVersion(GameVersion.TMF)]
        public partial class Chunk0B013022 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013022;

            public override GameVersion GameVersion => GameVersion.TMF;

            public int U01;
            public int U02;
            public int U03;
            public int U04;
            public int U05;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Boolean(ref n.customize);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref U04);
                rw.Int32(ref U05);
                rw.EnumInt32<EFilterAnisoQ>(ref n.filterAnisoQ);
            }
        }

        [Chunk(0x0B013025)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013025 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013025;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public int U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.EnumInt32<EFxBloomHdr>(ref n.fxBloomHdr);
            }
        }

        [Chunk(0x0B013026)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013026 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013026;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public int U01;
            public int U02;
            public int U03;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01); // bool but weird number
                rw.EnumInt32<EGpuSync>(ref n.gpuSync0);
                rw.Boolean(ref n.emulateCursorGDI);
                rw.Int32(ref U02);
                rw.Boolean(ref n.optimPartDynaGeom);
                rw.Int32(ref U03); // bool but weird number
            }
        }

        [Chunk(0x0B013029)]
        public partial class Chunk0B013029 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013029;

            public int U01;
            public int U02;
            public int U03;
            public bool U04;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int2(ref n.screenSizeFS);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref n.refreshRate);
                rw.EnumInt32<EDisplaySync>(ref n.displaySync);
                rw.Boolean(ref U04);
            }
        }

        [Chunk(0x0B01302A)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B01302A : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01302A;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public int U01;
            public int U02;
            public int U03;
            public int U04;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.Boolean(ref n.customize);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.EnumInt32<EShaderQ>(ref n.shaderQuality);
                rw.Int32(ref U04);
                rw.EnumInt32<EFilterAnisoQ>(ref n.filterAnisoQ);
            }
        }

        [Chunk(0x0B01302C)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B01302C : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01302C;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EVehicleReflect>(ref n.vehicleReflect);
            }
        }

        [Chunk(0x0B01302D)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B01302D : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01302D;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EFxMotionBlur>(ref n.fxMotionBlur);
            }
        }

        [Chunk(0x0B01302E)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B01302E : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01302E;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public bool U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0B01302F)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B01302F : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01302F;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref n.maxFps);
            }
        }

        [Chunk(0x0B013030)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013030 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013030;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public int U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
                rw.EnumInt32<ELightMapQuality>(ref n.lM_Quality);
                rw.Boolean(ref n.lM_QUltra);
                rw.Boolean(ref n.lM_iLight);
            }
        }

        [Chunk(0x0B013031)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013031 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013031;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.decals_3D__TextureDecals);
                rw.Boolean(ref n.decals_2D__TextureDecals);
            }
        }

        [Chunk(0x0B013032)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013032 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013032;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public int U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0B013033)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013033 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013033;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.disableHdrCubeRenderMipMap);
            }
        }

        [Chunk(0x0B013035)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013035 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013035;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Single(ref n.fxMotionBlurIntens);
            }
        }

        [Chunk(0x0B013036)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013036 : SkippableChunk<CSystemConfigDisplay>, IVersionable
        {
            public override uint Id => 0x0B013036;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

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

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int2(ref n.screenSizeFS);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
                rw.Int32(ref U03);
                rw.Int32(ref n.refreshRate);
                rw.EnumInt32<EDisplaySync>(ref n.displaySync);
                rw.EnumInt32<EDisplayMode>(ref n.displayMode);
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
                            rw.String(ref n.adapter);
                        }
                    }
                }
            }
        }

        [Chunk(0x0B013038)]
        [ChunkGameVersion(GameVersion.MP3)]
        public partial class Chunk0B013038 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013038;

            public override GameVersion GameVersion => GameVersion.MP3;

            public bool U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0B013039)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B013039 : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B013039;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.EnumInt32<EScreenShotExt>(ref n.screenShotExt);
            }
        }

        [Chunk(0x0B01303A)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B01303A : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01303A;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;

            public int U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Int32(ref U01);
            }
        }

        [Chunk(0x0B01303B)]
        [ChunkGameVersion(GameVersion.MP3 | GameVersion.MP4)]
        public partial class Chunk0B01303B : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01303B;

            public override GameVersion GameVersion => GameVersion.MP3 | GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Single(ref n.particleMaxGpuLoadMs);
            }
        }

        [Chunk(0x0B01303C)]
        [ChunkGameVersion(GameVersion.MP4)]
        public partial class Chunk0B01303C : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01303C;

            public override GameVersion GameVersion => GameVersion.MP4;

            public bool U01;

            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref U01);
            }
        }

        [Chunk(0x0B01303D)]
        [ChunkGameVersion(GameVersion.MP4)]
        public partial class Chunk0B01303D : SkippableChunk<CSystemConfigDisplay>
        {
            public override uint Id => 0x0B01303D;

            public override GameVersion GameVersion => GameVersion.MP4;


            public override void ReadWrite(CSystemConfigDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.asyncRender);
            }
        }

        public enum EVehicleReflect
        {
            Low,
            HighInReplay,
            High,
        }

        public enum EGpuSync
        {
            None,
            _3Frames,
            _2Frames,
            _1Frame,
            Immediate,
        }

        public enum EDisplaySync
        {
            DisplaySync_None,
            DisplaySync_1_Interval,
            DisplaySync_2_Intervals,
            DisplaySync_3_Intervals,
        }

        public enum ELightMapQuality
        {
            None,
            VeryFast,
            Fast,
            Default,
            High,
        }

        public enum EFxBloomHdr
        {
            None,
            Medium,
            High,
        }

        public enum EScreenShotExt
        {
            JPG,
            WebP,
            TGA,
        }

        public enum EFxMotionBlur
        {
            Off,
            On,
        }

        public enum EShaderQ
        {
            Very_Fast,
            Fast,
            Nice,
            Very_Nice,
        }

        public enum EFilterAnisoQ
        {
            Bilinear,
            Trilinear,
            Anisotropic__2x,
            Anisotropic__4x,
            Anisotropic__8x,
            Anisotropic_16x,
            Aniso_16x_everywhere,
        }

        public enum EDisplayMode
        {
            DisplayMode_FullScreen,
            DisplayMode_Windowed,
            DisplayMode_WindowedFul,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x0B013001 => new Chunk0B013001(),
            0x0B013003 => new Chunk0B013003(),
            0x0B013004 => new Chunk0B013004(),
            0x0B013005 => new Chunk0B013005(),
            0x0B013008 => new Chunk0B013008(),
            0x0B013009 => new Chunk0B013009(),
            0x0B01300A => new Chunk0B01300A(),
            0x0B01300B => new Chunk0B01300B(),
            0x0B01300D => new Chunk0B01300D(),
            0x0B01300E => new Chunk0B01300E(),
            0x0B01300F => new Chunk0B01300F(),
            0x0B013010 => new Chunk0B013010(),
            0x0B013011 => new Chunk0B013011(),
            0x0B013013 => new Chunk0B013013(),
            0x0B013015 => new Chunk0B013015(),
            0x0B013016 => new Chunk0B013016(),
            0x0B013017 => new Chunk0B013017(),
            0x0B013018 => new Chunk0B013018(),
            0x0B013019 => new Chunk0B013019(),
            0x0B01301A => new Chunk0B01301A(),
            0x0B01301B => new Chunk0B01301B(),
            0x0B01301C => new Chunk0B01301C(),
            0x0B01301D => new Chunk0B01301D(),
            0x0B01301E => new Chunk0B01301E(),
            0x0B013020 => new Chunk0B013020(),
            0x0B013021 => new Chunk0B013021(),
            0x0B013022 => new Chunk0B013022(),
            0x0B013025 => new Chunk0B013025(),
            0x0B013026 => new Chunk0B013026(),
            0x0B013029 => new Chunk0B013029(),
            0x0B01302A => new Chunk0B01302A(),
            0x0B01302C => new Chunk0B01302C(),
            0x0B01302D => new Chunk0B01302D(),
            0x0B01302E => new Chunk0B01302E(),
            0x0B01302F => new Chunk0B01302F(),
            0x0B013030 => new Chunk0B013030(),
            0x0B013031 => new Chunk0B013031(),
            0x0B013032 => new Chunk0B013032(),
            0x0B013033 => new Chunk0B013033(),
            0x0B013035 => new Chunk0B013035(),
            0x0B013036 => new Chunk0B013036(),
            0x0B013038 => new Chunk0B013038(),
            0x0B013039 => new Chunk0B013039(),
            0x0B01303A => new Chunk0B01303A(),
            0x0B01303B => new Chunk0B01303B(),
            0x0B01303C => new Chunk0B01303C(),
            0x0B01303D => new Chunk0B01303D(),
            _ => base.NewChunk(chunkId),
        };
    }

}
