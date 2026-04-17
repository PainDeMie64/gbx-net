namespace GBX.NET.Engines.TrackMania
{
    [Class(0x2407F000)]
    public partial class CCtnMediaBlockEventTrackMania : CGameCtnMediaBlock, IClass, CGameCtnMediaBlock.IHasTwoKeys
    {
        [Hexadecimal] public static new uint Id => 0x2407F000;
        TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }
        TimeSingle IHasTwoKeys.End { get => End; set => End = value; }

        private TimeSingle start;
        [AppliedWithChunk<Chunk2407F000>]
        [AppliedWithChunk<Chunk2407F003>]
        public TimeSingle Start { get => start; set => start = value; }

        private TimeSingle end;
        [AppliedWithChunk<Chunk2407F000>]
        [AppliedWithChunk<Chunk2407F003>]
        public TimeSingle End { get => end; set => end = value; }

        private Stunt[]? stunts;
        [AppliedWithChunk<Chunk2407F000>]
        public Stunt[]? Stunts { get => stunts; set => stunts = value; }

        private Event[]? events;
        [AppliedWithChunk<Chunk2407F003>]
        public Event[]? Events { get => events; set => events = value; }

        [Chunk(0x2407F000)]
        public partial class Chunk2407F000 : Chunk<CCtnMediaBlockEventTrackMania>
        {
            public override uint Id => 0x2407F000;

            public bool U01;

            public override void ReadWrite(CCtnMediaBlockEventTrackMania n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                rw.Boolean(ref U01);
                rw.ArrayReadableWritable<Stunt>(ref n.stunts!);
            }
        }

        [Chunk(0x2407F003)]
        public partial class Chunk2407F003 : Chunk<CCtnMediaBlockEventTrackMania>
        {
            public override uint Id => 0x2407F003;

            public bool U01;

            public override void ReadWrite(CCtnMediaBlockEventTrackMania n, GbxReaderWriter rw)
            {
                rw.TimeSingle(ref n.start);
                rw.TimeSingle(ref n.end);
                rw.Boolean(ref U01);
                rw.ArrayReadableWritable<Event>(ref n.events!);
            }
        }

        public sealed partial class Event : IKey, IReadableWritable
        {
        }

        public sealed partial class EndOfLap : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private int u04;
            public int U04 { get => u04; set => u04 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                if (U01>=2)
                {
                    return;
                }
                rw.TimeSingle(ref time);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
                if (v == 1)
                {
                    rw.Int32(ref u04);
                }
            }
        }

        public sealed partial class Checkpoint : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            private int u03;
            public int U03 { get => u03; set => u03 = value; }

            private int u04;
            public int U04 { get => u04; set => u04 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                if (U01!=0)
                {
                    return;
                }
                rw.TimeSingle(ref time);
                rw.Int32(ref u02);
                rw.Int32(ref u03);
                rw.Int32(ref u04);
            }
        }

        public sealed partial class EndOfRace : IReadableWritable
        {

            private int u01;
            public int U01 { get => u01; set => u01 = value; }

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private int u02;
            public int U02 { get => u02; set => u02 = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                rw.Int32(ref u01);
                if (U01!=0)
                {
                    return;
                }
                rw.TimeSingle(ref time);
                rw.Int32(ref u02);
            }
        }

        public sealed partial class Stunt : IReadableWritable
        {

            private TimeSingle time;
            public TimeSingle Time { get => time; set => time = value; }

            private EStuntFigure figure;
            public EStuntFigure Figure { get => figure; set => figure = value; }

            private int angle;
            public int Angle { get => angle; set => angle = value; }

            private int score;
            public int Score { get => score; set => score = value; }

            private float factor;
            public float Factor { get => factor; set => factor = value; }

            private bool straight;
            public bool Straight { get => straight; set => straight = value; }

            private bool u01;
            public bool U01 { get => u01; set => u01 = value; }

            private bool u02;
            public bool U02 { get => u02; set => u02 = value; }

            private bool u03;
            public bool U03 { get => u03; set => u03 = value; }

            private int combo;
            public int Combo { get => combo; set => combo = value; }

            private int totalScore;
            public int TotalScore { get => totalScore; set => totalScore = value; }

            public void ReadWrite(GbxReaderWriter rw, int v = 0)
            {
                if (v == 0)
                {
                    rw.TimeSingle(ref time);
                }
                rw.EnumInt32<EStuntFigure>(ref figure);
                rw.Int32(ref angle);
                rw.Int32(ref score);
                rw.Single(ref factor);
                rw.Boolean(ref straight);
                rw.Boolean(ref u01);
                rw.Boolean(ref u02);
                rw.Boolean(ref u03);
                rw.Int32(ref combo);
                rw.Int32(ref totalScore);
            }
        }

        public enum EventType
        {
            Stunt,
            Checkpoint,
            EndOfLap,
            EndOfRace,
        }

        public enum EStuntFigure
        {
            None,
            StraightJump,
            Flip,
            BackFlip,
            Spin,
            Aerial,
            AlleyOop,
            Roll,
            Corkscrew,
            SpinOff,
            Rodeo,
            FlipFlap,
            Twister,
            FreeStyle,
            SpinningMix,
            FlippingChaos,
            RollingMadness,
            WreckNone,
            WreckStraightJump,
            WreckFlip,
            WreckBackFlip,
            WreckSpin,
            WreckAerial,
            WreckAlleyOop,
            WreckRoll,
            WreckCorkscrew,
            WreckSpinOff,
            WreckRodeo,
            WreckFlipFlap,
            WreckTwister,
            WreckFreeStyle,
            WreckSpinningMix,
            WreckFlippingChaos,
            WreckRollingMadness,
            TimePenalty,
            RespawnPenalty,
            Grind,
            Reset,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x2407F000 => new Chunk2407F000(),
            0x2407F003 => new Chunk2407F003(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x240D5000)]
    public partial class CGamePlayerProfileChunk_TrackManiaSettings : CGamePlayerProfileChunk, IClass
    {
        [Hexadecimal] public static new uint Id => 0x240D5000;

        [Chunk(0x240D5000)]
        public partial class Chunk240D5000 : SkippableChunk<CGamePlayerProfileChunk_TrackManiaSettings>, IVersionable
        {
            public override uint Id => 0x240D5000;

            public int Version { get; set; }

            public byte U01;

            public override void ReadWrite(CGamePlayerProfileChunk_TrackManiaSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Byte(ref U01);
            }
        }

        [Chunk(0x240D5001)]
        public partial class Chunk240D5001 : SkippableChunk<CGamePlayerProfileChunk_TrackManiaSettings>, IVersionable
        {
            public override uint Id => 0x240D5001;

            public int Version { get; set; }

            public byte[]? U01;

            public override void ReadWrite(CGamePlayerProfileChunk_TrackManiaSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Array<byte>(ref U01!);
            }
        }

        [Chunk(0x240D5002)]
        public partial class Chunk240D5002 : SkippableChunk<CGamePlayerProfileChunk_TrackManiaSettings>, IVersionable
        {
            public override uint Id => 0x240D5002;

            public int Version { get; set; }

            public byte[]? U01;

            public override void ReadWrite(CGamePlayerProfileChunk_TrackManiaSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Array<byte>(ref U01!);
            }
        }

        [Chunk(0x240D5003)]
        public partial class Chunk240D5003 : SkippableChunk<CGamePlayerProfileChunk_TrackManiaSettings>
        {
            public override uint Id => 0x240D5003;

            public override bool Ignore => true;

        }

        [Chunk(0x240D5004)]
        public partial class Chunk240D5004 : SkippableChunk<CGamePlayerProfileChunk_TrackManiaSettings>, IVersionable
        {
            public override uint Id => 0x240D5004;

            public int Version { get; set; }

            public int U01;
            public int U02;

            public override void ReadWrite(CGamePlayerProfileChunk_TrackManiaSettings n, GbxReaderWriter rw)
            {
                rw.VersionInt32(this);
                rw.Int32(ref U01);
                rw.Int32(ref U02);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x240D5000 => new Chunk240D5000(),
            0x240D5001 => new Chunk240D5001(),
            0x240D5002 => new Chunk240D5002(),
            0x240D5003 => new Chunk240D5003(),
            0x240D5004 => new Chunk240D5004(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x24092000)]
    public partial class CCtnMediaBlockUiTMSimpleEvtsDisplay : CGameCtnMediaBlockUi, IClass
    {
        [Hexadecimal] public static new uint Id => 0x24092000;

        private bool stuntFigures;
        [AppliedWithChunk<Chunk24092001>]
        public bool StuntFigures { get => stuntFigures; set => stuntFigures = value; }

        private bool checkpoints;
        [AppliedWithChunk<Chunk24092001>]
        public bool Checkpoints { get => checkpoints; set => checkpoints = value; }

        private bool endOfRace;
        [AppliedWithChunk<Chunk24092001>]
        public bool EndOfRace { get => endOfRace; set => endOfRace = value; }

        private bool endOfLaps;
        [AppliedWithChunk<Chunk24092001>]
        public bool EndOfLaps { get => endOfLaps; set => endOfLaps = value; }

        private bool ghostsName;
        [AppliedWithChunk<Chunk24092001>]
        public bool GhostsName { get => ghostsName; set => ghostsName = value; }

        [Chunk(0x24092000)]
        public partial class Chunk24092000 : Chunk<CCtnMediaBlockUiTMSimpleEvtsDisplay>
        {
            public override uint Id => 0x24092000;

        }

        [Chunk(0x24092001)]
        public partial class Chunk24092001 : Chunk<CCtnMediaBlockUiTMSimpleEvtsDisplay>
        {
            public override uint Id => 0x24092001;


            public override void ReadWrite(CCtnMediaBlockUiTMSimpleEvtsDisplay n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.stuntFigures);
                rw.Boolean(ref n.checkpoints);
                rw.Boolean(ref n.endOfRace);
                rw.Boolean(ref n.endOfLaps);
                rw.Boolean(ref n.ghostsName);
            }
        }

        [Chunk(0x24092002)]
        public partial class Chunk24092002 : Chunk<CCtnMediaBlockUiTMSimpleEvtsDisplay>
        {
            public override uint Id => 0x24092002;

        }

        public enum EDisplayMode
        {
            OnlyTarget,
            Always,
            Never,
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x24092000 => new Chunk24092000(),
            0x24092001 => new Chunk24092001(),
            0x24092002 => new Chunk24092002(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x24086000)]
    public partial class CGameControlCameraTrackManiaRace2 : CGameControlCameraTarget, IClass
    {
        [Hexadecimal] public static new uint Id => 0x24086000;

        private float inputGasDistDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float InputGasDistDelta { get => inputGasDistDelta; set => inputGasDistDelta = value; }

        private int inputGasDistTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int InputGasDistTimeUp { get => inputGasDistTimeUp; set => inputGasDistTimeUp = value; }

        private int inputGasDistTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int InputGasDistTimeDown { get => inputGasDistTimeDown; set => inputGasDistTimeDown = value; }

        private float inputBrakeDistDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float InputBrakeDistDelta { get => inputBrakeDistDelta; set => inputBrakeDistDelta = value; }

        private int inputBrakeDistTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int InputBrakeDistTimeUp { get => inputBrakeDistTimeUp; set => inputBrakeDistTimeUp = value; }

        private int inputBrakeDistTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int InputBrakeDistTimeDown { get => inputBrakeDistTimeDown; set => inputBrakeDistTimeDown = value; }

        private float inputSteerDistDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float InputSteerDistDelta { get => inputSteerDistDelta; set => inputSteerDistDelta = value; }

        private int inputSteerDistTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int InputSteerDistTimeUp { get => inputSteerDistTimeUp; set => inputSteerDistTimeUp = value; }

        private int inputSteerDistTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int InputSteerDistTimeDown { get => inputSteerDistTimeDown; set => inputSteerDistTimeDown = value; }

        private float eventTurboFovDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float EventTurboFovDelta { get => eventTurboFovDelta; set => eventTurboFovDelta = value; }

        private int eventTurboFovTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int EventTurboFovTimeUp { get => eventTurboFovTimeUp; set => eventTurboFovTimeUp = value; }

        private int eventTurboFovTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int EventTurboFovTimeDown { get => eventTurboFovTimeDown; set => eventTurboFovTimeDown = value; }

        private float eventTurboDistDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float EventTurboDistDelta { get => eventTurboDistDelta; set => eventTurboDistDelta = value; }

        private int eventTurboDistTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int EventTurboDistTimeUp { get => eventTurboDistTimeUp; set => eventTurboDistTimeUp = value; }

        private int eventTurboDistTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int EventTurboDistTimeDown { get => eventTurboDistTimeDown; set => eventTurboDistTimeDown = value; }

        private float eventChangeGearDistDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float EventChangeGearDistDelta { get => eventChangeGearDistDelta; set => eventChangeGearDistDelta = value; }

        private int eventChangeGearDistTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int EventChangeGearDistTimeUp { get => eventChangeGearDistTimeUp; set => eventChangeGearDistTimeUp = value; }

        private int eventChangeGearDistTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int EventChangeGearDistTimeDown { get => eventChangeGearDistTimeDown; set => eventChangeGearDistTimeDown = value; }

        private float eventBurningLookAtFactorDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float EventBurningLookAtFactorDelta { get => eventBurningLookAtFactorDelta; set => eventBurningLookAtFactorDelta = value; }

        private int eventBurningLookAtFactorTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int EventBurningLookAtFactorTimeUp { get => eventBurningLookAtFactorTimeUp; set => eventBurningLookAtFactorTimeUp = value; }

        private int eventBurningLookAtFactorTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int EventBurningLookAtFactorTimeDown { get => eventBurningLookAtFactorTimeDown; set => eventBurningLookAtFactorTimeDown = value; }

        private float eventBurningDistDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float EventBurningDistDelta { get => eventBurningDistDelta; set => eventBurningDistDelta = value; }

        private int eventBurningDistTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int EventBurningDistTimeUp { get => eventBurningDistTimeUp; set => eventBurningDistTimeUp = value; }

        private int eventBurningDistTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int EventBurningDistTimeDown { get => eventBurningDistTimeDown; set => eventBurningDistTimeDown = value; }

        private float stateFlyingDistDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float StateFlyingDistDelta { get => stateFlyingDistDelta; set => stateFlyingDistDelta = value; }

        private int stateFlyingDistTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int StateFlyingDistTimeUp { get => stateFlyingDistTimeUp; set => stateFlyingDistTimeUp = value; }

        private int stateFlyingDistTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int StateFlyingDistTimeDown { get => stateFlyingDistTimeDown; set => stateFlyingDistTimeDown = value; }

        private float stateFlyingPlaneDistDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float StateFlyingPlaneDistDelta { get => stateFlyingPlaneDistDelta; set => stateFlyingPlaneDistDelta = value; }

        private int stateFlyingPlaneDistTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int StateFlyingPlaneDistTimeUp { get => stateFlyingPlaneDistTimeUp; set => stateFlyingPlaneDistTimeUp = value; }

        private int stateFlyingPlaneDistTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int StateFlyingPlaneDistTimeDown { get => stateFlyingPlaneDistTimeDown; set => stateFlyingPlaneDistTimeDown = value; }

        private float stateFlyingLookAtFactorDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float StateFlyingLookAtFactorDelta { get => stateFlyingLookAtFactorDelta; set => stateFlyingLookAtFactorDelta = value; }

        private int stateFlyingLookAtFactorTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int StateFlyingLookAtFactorTimeUp { get => stateFlyingLookAtFactorTimeUp; set => stateFlyingLookAtFactorTimeUp = value; }

        private int stateFlyingLookAtFactorTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int StateFlyingLookAtFactorTimeDown { get => stateFlyingLookAtFactorTimeDown; set => stateFlyingLookAtFactorTimeDown = value; }

        private float inputLeftSteerRollDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float InputLeftSteerRollDelta { get => inputLeftSteerRollDelta; set => inputLeftSteerRollDelta = value; }

        private int inputLeftSteerRollTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int InputLeftSteerRollTimeUp { get => inputLeftSteerRollTimeUp; set => inputLeftSteerRollTimeUp = value; }

        private int inputLeftSteerRollTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int InputLeftSteerRollTimeDown { get => inputLeftSteerRollTimeDown; set => inputLeftSteerRollTimeDown = value; }

        private float inputRightSteerRollDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float InputRightSteerRollDelta { get => inputRightSteerRollDelta; set => inputRightSteerRollDelta = value; }

        private int inputRightSteerRollTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int InputRightSteerRollTimeUp { get => inputRightSteerRollTimeUp; set => inputRightSteerRollTimeUp = value; }

        private int inputRightSteerRollTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int InputRightSteerRollTimeDown { get => inputRightSteerRollTimeDown; set => inputRightSteerRollTimeDown = value; }

        private float inputLeftSteerYawDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float InputLeftSteerYawDelta { get => inputLeftSteerYawDelta; set => inputLeftSteerYawDelta = value; }

        private int inputLeftSteerYawTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int InputLeftSteerYawTimeUp { get => inputLeftSteerYawTimeUp; set => inputLeftSteerYawTimeUp = value; }

        private int inputLeftSteerYawTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int InputLeftSteerYawTimeDown { get => inputLeftSteerYawTimeDown; set => inputLeftSteerYawTimeDown = value; }

        private float inputRightSteerYawDelta;
        [AppliedWithChunk<Chunk24086000>]
        public float InputRightSteerYawDelta { get => inputRightSteerYawDelta; set => inputRightSteerYawDelta = value; }

        private int inputRightSteerYawTimeUp;
        [AppliedWithChunk<Chunk24086000>]
        public int InputRightSteerYawTimeUp { get => inputRightSteerYawTimeUp; set => inputRightSteerYawTimeUp = value; }

        private int inputRightSteerYawTimeDown;
        [AppliedWithChunk<Chunk24086000>]
        public int InputRightSteerYawTimeDown { get => inputRightSteerYawTimeDown; set => inputRightSteerYawTimeDown = value; }

        private float stateFlyingLookAtStep;
        [AppliedWithChunk<Chunk24086000>]
        public float StateFlyingLookAtStep { get => stateFlyingLookAtStep; set => stateFlyingLookAtStep = value; }

        private float minSpeed;
        [AppliedWithChunk<Chunk24086000>]
        public float MinSpeed { get => minSpeed; set => minSpeed = value; }

        private int stateFlyingDurationBeforeFlyingMode;
        [AppliedWithChunk<Chunk24086000>]
        public int StateFlyingDurationBeforeFlyingMode { get => stateFlyingDurationBeforeFlyingMode; set => stateFlyingDurationBeforeFlyingMode = value; }

        private int stateFlyingDurationBeforeCameraMove;
        [AppliedWithChunk<Chunk24086000>]
        public int StateFlyingDurationBeforeCameraMove { get => stateFlyingDurationBeforeCameraMove; set => stateFlyingDurationBeforeCameraMove = value; }

        private int inputSteerDurationBeforeBurnoutShowView;
        [AppliedWithChunk<Chunk24086000>]
        public int InputSteerDurationBeforeBurnoutShowView { get => inputSteerDurationBeforeBurnoutShowView; set => inputSteerDurationBeforeBurnoutShowView = value; }

        private int inputSteerDurationBeforeAnticipatingTurnTriggered;
        [AppliedWithChunk<Chunk24086000>]
        public int InputSteerDurationBeforeAnticipatingTurnTriggered { get => inputSteerDurationBeforeAnticipatingTurnTriggered; set => inputSteerDurationBeforeAnticipatingTurnTriggered = value; }

        private int inputSteerDurationBeforeRollTriggered;
        [AppliedWithChunk<Chunk24086000>]
        public int InputSteerDurationBeforeRollTriggered { get => inputSteerDurationBeforeRollTriggered; set => inputSteerDurationBeforeRollTriggered = value; }

        private int inputNoSteerDurationBeforeReset;
        [AppliedWithChunk<Chunk24086000>]
        public int InputNoSteerDurationBeforeReset { get => inputNoSteerDurationBeforeReset; set => inputNoSteerDurationBeforeReset = value; }

        private float maxDeltaPlaneDistStep;
        [AppliedWithChunk<Chunk24086000>]
        public float MaxDeltaPlaneDistStep { get => maxDeltaPlaneDistStep; set => maxDeltaPlaneDistStep = value; }

        private float maxDeltaFovStep;
        [AppliedWithChunk<Chunk24086000>]
        public float MaxDeltaFovStep { get => maxDeltaFovStep; set => maxDeltaFovStep = value; }

        private CFuncKeysReal? lookAtFactorFromUpSpeedRatio;
        [AppliedWithChunk<Chunk24086000>]
        public CFuncKeysReal? LookAtFactorFromUpSpeedRatio { get => lookAtFactorFromUpSpeedRatio; set => lookAtFactorFromUpSpeedRatio = value; }

        private CFuncKeysReal? yawFromSpeed;
        [AppliedWithChunk<Chunk24086000>]
        public CFuncKeysReal? YawFromSpeed { get => yawFromSpeed; set => yawFromSpeed = value; }

        private CFuncKeysReal? rollFromSpeed;
        [AppliedWithChunk<Chunk24086000>]
        public CFuncKeysReal? RollFromSpeed { get => rollFromSpeed; set => rollFromSpeed = value; }

        private float deltaDistDamperKi;
        [AppliedWithChunk<Chunk24086000>]
        public float DeltaDistDamperKi { get => deltaDistDamperKi; set => deltaDistDamperKi = value; }

        private float deltaDistDamperKa;
        [AppliedWithChunk<Chunk24086000>]
        public float DeltaDistDamperKa { get => deltaDistDamperKa; set => deltaDistDamperKa = value; }

        private float deltaLookAtFactorDamperKi;
        [AppliedWithChunk<Chunk24086000>]
        public float DeltaLookAtFactorDamperKi { get => deltaLookAtFactorDamperKi; set => deltaLookAtFactorDamperKi = value; }

        private float deltaLookAtFactorDamperKa;
        [AppliedWithChunk<Chunk24086000>]
        public float DeltaLookAtFactorDamperKa { get => deltaLookAtFactorDamperKa; set => deltaLookAtFactorDamperKa = value; }

        private bool isRollFromInput;
        [AppliedWithChunk<Chunk24086001>]
        public bool IsRollFromInput { get => isRollFromInput; set => isRollFromInput = value; }

        [Chunk(0x24086000)]
        public partial class Chunk24086000 : Chunk<CGameControlCameraTrackManiaRace2>
        {
            public override uint Id => 0x24086000;


            public override void ReadWrite(CGameControlCameraTrackManiaRace2 n, GbxReaderWriter rw)
            {
                rw.Single(ref n.inputGasDistDelta);
                rw.Int32(ref n.inputGasDistTimeUp);
                rw.Int32(ref n.inputGasDistTimeDown);
                rw.Single(ref n.inputBrakeDistDelta);
                rw.Int32(ref n.inputBrakeDistTimeUp);
                rw.Int32(ref n.inputBrakeDistTimeDown);
                rw.Single(ref n.inputSteerDistDelta);
                rw.Int32(ref n.inputSteerDistTimeUp);
                rw.Int32(ref n.inputSteerDistTimeDown);
                rw.Single(ref n.eventTurboFovDelta);
                rw.Int32(ref n.eventTurboFovTimeUp);
                rw.Int32(ref n.eventTurboFovTimeDown);
                rw.Single(ref n.eventTurboDistDelta);
                rw.Int32(ref n.eventTurboDistTimeUp);
                rw.Int32(ref n.eventTurboDistTimeDown);
                rw.Single(ref n.eventChangeGearDistDelta);
                rw.Int32(ref n.eventChangeGearDistTimeUp);
                rw.Int32(ref n.eventChangeGearDistTimeDown);
                rw.Single(ref n.eventBurningLookAtFactorDelta);
                rw.Int32(ref n.eventBurningLookAtFactorTimeUp);
                rw.Int32(ref n.eventBurningLookAtFactorTimeDown);
                rw.Single(ref n.eventBurningDistDelta);
                rw.Int32(ref n.eventBurningDistTimeUp);
                rw.Int32(ref n.eventBurningDistTimeDown);
                rw.Single(ref n.stateFlyingDistDelta);
                rw.Int32(ref n.stateFlyingDistTimeUp);
                rw.Int32(ref n.stateFlyingDistTimeDown);
                rw.Single(ref n.stateFlyingPlaneDistDelta);
                rw.Int32(ref n.stateFlyingPlaneDistTimeUp);
                rw.Int32(ref n.stateFlyingPlaneDistTimeDown);
                rw.Single(ref n.stateFlyingLookAtFactorDelta);
                rw.Int32(ref n.stateFlyingLookAtFactorTimeUp);
                rw.Int32(ref n.stateFlyingLookAtFactorTimeDown);
                rw.Single(ref n.inputLeftSteerRollDelta);
                rw.Int32(ref n.inputLeftSteerRollTimeUp);
                rw.Int32(ref n.inputLeftSteerRollTimeDown);
                rw.Single(ref n.inputRightSteerRollDelta);
                rw.Int32(ref n.inputRightSteerRollTimeUp);
                rw.Int32(ref n.inputRightSteerRollTimeDown);
                rw.Single(ref n.inputLeftSteerYawDelta);
                rw.Int32(ref n.inputLeftSteerYawTimeUp);
                rw.Int32(ref n.inputLeftSteerYawTimeDown);
                rw.Single(ref n.inputRightSteerYawDelta);
                rw.Int32(ref n.inputRightSteerYawTimeUp);
                rw.Int32(ref n.inputRightSteerYawTimeDown);
                rw.Single(ref n.stateFlyingLookAtStep);
                rw.Single(ref n.minSpeed);
                rw.Int32(ref n.stateFlyingDurationBeforeFlyingMode);
                rw.Int32(ref n.stateFlyingDurationBeforeCameraMove);
                rw.Int32(ref n.inputSteerDurationBeforeBurnoutShowView);
                rw.Int32(ref n.inputSteerDurationBeforeAnticipatingTurnTriggered);
                rw.Int32(ref n.inputSteerDurationBeforeRollTriggered);
                rw.Int32(ref n.inputNoSteerDurationBeforeReset);
                rw.Single(ref n.maxDeltaPlaneDistStep);
                rw.Single(ref n.maxDeltaFovStep);
                rw.NodeRef<CFuncKeysReal>(ref n.lookAtFactorFromUpSpeedRatio);
                rw.NodeRef<CFuncKeysReal>(ref n.yawFromSpeed);
                rw.NodeRef<CFuncKeysReal>(ref n.rollFromSpeed);
                rw.Single(ref n.deltaDistDamperKi);
                rw.Single(ref n.deltaDistDamperKa);
                rw.Single(ref n.deltaLookAtFactorDamperKi);
                rw.Single(ref n.deltaLookAtFactorDamperKa);
            }
        }

        [Chunk(0x24086001)]
        public partial class Chunk24086001 : Chunk<CGameControlCameraTrackManiaRace2>
        {
            public override uint Id => 0x24086001;


            public override void ReadWrite(CGameControlCameraTrackManiaRace2 n, GbxReaderWriter rw)
            {
                rw.Boolean(ref n.isRollFromInput);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x24086000 => new Chunk24086000(),
            0x24086001 => new Chunk24086001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x24087000)]
    public partial class CGameControlCameraTrackManiaRace3 : CGameControlCameraTarget, IClass
    {
        [Hexadecimal] public static new uint Id => 0x24087000;

        private float slerpSpeed;
        [AppliedWithChunk<Chunk24087000>]
        public float SlerpSpeed { get => slerpSpeed; set => slerpSpeed = value; }

        private float up;
        [AppliedWithChunk<Chunk24087000>]
        public float Up { get => up; set => up = value; }

        private float far;
        [AppliedWithChunk<Chunk24087000>]
        public float Far { get => far; set => far = value; }

        private int flyDurationBeforeFlyingBehavior;
        [AppliedWithChunk<Chunk24087000>]
        public int FlyDurationBeforeFlyingBehavior { get => flyDurationBeforeFlyingBehavior; set => flyDurationBeforeFlyingBehavior = value; }

        private int inputNoSteerDurationBeforeReset;
        [AppliedWithChunk<Chunk24087000>]
        public int InputNoSteerDurationBeforeReset { get => inputNoSteerDurationBeforeReset; set => inputNoSteerDurationBeforeReset = value; }

        private int inputSteerDurationBeforeBurnoutShowView;
        [AppliedWithChunk<Chunk24087000>]
        public int InputSteerDurationBeforeBurnoutShowView { get => inputSteerDurationBeforeBurnoutShowView; set => inputSteerDurationBeforeBurnoutShowView = value; }

        private float minSpeed;
        [AppliedWithChunk<Chunk24087000>]
        public float MinSpeed { get => minSpeed; set => minSpeed = value; }

        private float minSpeed2;
        [AppliedWithChunk<Chunk24087000>]
        public float MinSpeed2 { get => minSpeed2; set => minSpeed2 = value; }

        private float slerpTargetPosNormalBehaviorDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float SlerpTargetPosNormalBehaviorDelta { get => slerpTargetPosNormalBehaviorDelta; set => slerpTargetPosNormalBehaviorDelta = value; }

        private int slerpTargetPosNormalBehaviorTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int SlerpTargetPosNormalBehaviorTimeUp { get => slerpTargetPosNormalBehaviorTimeUp; set => slerpTargetPosNormalBehaviorTimeUp = value; }

        private int slerpTargetPosNormalBehaviorTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int SlerpTargetPosNormalBehaviorTimeDown { get => slerpTargetPosNormalBehaviorTimeDown; set => slerpTargetPosNormalBehaviorTimeDown = value; }

        private float slerpTargetPosFlyingDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float SlerpTargetPosFlyingDelta { get => slerpTargetPosFlyingDelta; set => slerpTargetPosFlyingDelta = value; }

        private int slerpTargetPosFlyingTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int SlerpTargetPosFlyingTimeUp { get => slerpTargetPosFlyingTimeUp; set => slerpTargetPosFlyingTimeUp = value; }

        private int slerpTargetPosFlyingTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int SlerpTargetPosFlyingTimeDown { get => slerpTargetPosFlyingTimeDown; set => slerpTargetPosFlyingTimeDown = value; }

        private float slerpTargetPosDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float SlerpTargetPosDelta { get => slerpTargetPosDelta; set => slerpTargetPosDelta = value; }

        private int slerpTargetPosTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int SlerpTargetPosTimeUp { get => slerpTargetPosTimeUp; set => slerpTargetPosTimeUp = value; }

        private int slerpTargetPosTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int SlerpTargetPosTimeDown { get => slerpTargetPosTimeDown; set => slerpTargetPosTimeDown = value; }

        private float slerpTargetCamUpDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float SlerpTargetCamUpDelta { get => slerpTargetCamUpDelta; set => slerpTargetCamUpDelta = value; }

        private int slerpTargetCamUpTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int SlerpTargetCamUpTimeUp { get => slerpTargetCamUpTimeUp; set => slerpTargetCamUpTimeUp = value; }

        private int slerpTargetCamUpTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int SlerpTargetCamUpTimeDown { get => slerpTargetCamUpTimeDown; set => slerpTargetCamUpTimeDown = value; }

        private float slerpSpeedFlyingBehavior;
        [AppliedWithChunk<Chunk24087000>]
        public float SlerpSpeedFlyingBehavior { get => slerpSpeedFlyingBehavior; set => slerpSpeedFlyingBehavior = value; }

        private float slerpSpeedDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float SlerpSpeedDelta { get => slerpSpeedDelta; set => slerpSpeedDelta = value; }

        private int slerpSpeedTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int SlerpSpeedTimeUp { get => slerpSpeedTimeUp; set => slerpSpeedTimeUp = value; }

        private int slerpSpeedTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int SlerpSpeedTimeDown { get => slerpSpeedTimeDown; set => slerpSpeedTimeDown = value; }

        private float slerpSpeedCamUp;
        [AppliedWithChunk<Chunk24087000>]
        public float SlerpSpeedCamUp { get => slerpSpeedCamUp; set => slerpSpeedCamUp = value; }

        private float slerpSpeedCamUpFlyingBehavior;
        [AppliedWithChunk<Chunk24087000>]
        public float SlerpSpeedCamUpFlyingBehavior { get => slerpSpeedCamUpFlyingBehavior; set => slerpSpeedCamUpFlyingBehavior = value; }

        private float slerpSpeedCamUpDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float SlerpSpeedCamUpDelta { get => slerpSpeedCamUpDelta; set => slerpSpeedCamUpDelta = value; }

        private int slerpSpeedCamUpTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int SlerpSpeedCamUpTimeUp { get => slerpSpeedCamUpTimeUp; set => slerpSpeedCamUpTimeUp = value; }

        private int slerpSpeedCamUpTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int SlerpSpeedCamUpTimeDown { get => slerpSpeedCamUpTimeDown; set => slerpSpeedCamUpTimeDown = value; }

        private float stateFlyingLookAtFactorDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float StateFlyingLookAtFactorDelta { get => stateFlyingLookAtFactorDelta; set => stateFlyingLookAtFactorDelta = value; }

        private int stateFlyingLookAtFactorTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int StateFlyingLookAtFactorTimeUp { get => stateFlyingLookAtFactorTimeUp; set => stateFlyingLookAtFactorTimeUp = value; }

        private int stateFlyingLookAtFactorTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int StateFlyingLookAtFactorTimeDown { get => stateFlyingLookAtFactorTimeDown; set => stateFlyingLookAtFactorTimeDown = value; }

        private float stateFlyingLookAtStep;
        [AppliedWithChunk<Chunk24087000>]
        public float StateFlyingLookAtStep { get => stateFlyingLookAtStep; set => stateFlyingLookAtStep = value; }

        private float stateFlyingRadiusDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float StateFlyingRadiusDelta { get => stateFlyingRadiusDelta; set => stateFlyingRadiusDelta = value; }

        private int stateFlyingRadiusTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int StateFlyingRadiusTimeUp { get => stateFlyingRadiusTimeUp; set => stateFlyingRadiusTimeUp = value; }

        private int stateFlyingRadiusTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int StateFlyingRadiusTimeDown { get => stateFlyingRadiusTimeDown; set => stateFlyingRadiusTimeDown = value; }

        private float constantFlyingLookDownFactor;
        [AppliedWithChunk<Chunk24087000>]
        public float ConstantFlyingLookDownFactor { get => constantFlyingLookDownFactor; set => constantFlyingLookDownFactor = value; }

        private float flyingLookDownFactorKi;
        [AppliedWithChunk<Chunk24087000>]
        public float FlyingLookDownFactorKi { get => flyingLookDownFactorKi; set => flyingLookDownFactorKi = value; }

        private float flyingLookDownFactorKa;
        [AppliedWithChunk<Chunk24087000>]
        public float FlyingLookDownFactorKa { get => flyingLookDownFactorKa; set => flyingLookDownFactorKa = value; }

        private float radiusDamperKi;
        [AppliedWithChunk<Chunk24087000>]
        public float RadiusDamperKi { get => radiusDamperKi; set => radiusDamperKi = value; }

        private float radiusDamperKa;
        [AppliedWithChunk<Chunk24087000>]
        public float RadiusDamperKa { get => radiusDamperKa; set => radiusDamperKa = value; }

        private float inputGasFarDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float InputGasFarDelta { get => inputGasFarDelta; set => inputGasFarDelta = value; }

        private int inputGasFarTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int InputGasFarTimeUp { get => inputGasFarTimeUp; set => inputGasFarTimeUp = value; }

        private int inputGasFarTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int InputGasFarTimeDown { get => inputGasFarTimeDown; set => inputGasFarTimeDown = value; }

        private float inputBrakeFarDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float InputBrakeFarDelta { get => inputBrakeFarDelta; set => inputBrakeFarDelta = value; }

        private int inputBrakeFarTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int InputBrakeFarTimeUp { get => inputBrakeFarTimeUp; set => inputBrakeFarTimeUp = value; }

        private int inputBrakeFarTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int InputBrakeFarTimeDown { get => inputBrakeFarTimeDown; set => inputBrakeFarTimeDown = value; }

        private float inputSteerFarDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float InputSteerFarDelta { get => inputSteerFarDelta; set => inputSteerFarDelta = value; }

        private int inputSteerFarTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int InputSteerFarTimeUp { get => inputSteerFarTimeUp; set => inputSteerFarTimeUp = value; }

        private int inputSteerFarTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int InputSteerFarTimeDown { get => inputSteerFarTimeDown; set => inputSteerFarTimeDown = value; }

        private float eventTurboFovDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float EventTurboFovDelta { get => eventTurboFovDelta; set => eventTurboFovDelta = value; }

        private int eventTurboFovTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int EventTurboFovTimeUp { get => eventTurboFovTimeUp; set => eventTurboFovTimeUp = value; }

        private int eventTurboFovTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int EventTurboFovTimeDown { get => eventTurboFovTimeDown; set => eventTurboFovTimeDown = value; }

        private float eventTurboFarDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float EventTurboFarDelta { get => eventTurboFarDelta; set => eventTurboFarDelta = value; }

        private int eventTurboFarTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int EventTurboFarTimeUp { get => eventTurboFarTimeUp; set => eventTurboFarTimeUp = value; }

        private int eventTurboFarTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int EventTurboFarTimeDown { get => eventTurboFarTimeDown; set => eventTurboFarTimeDown = value; }

        private float eventChangeGearFarDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float EventChangeGearFarDelta { get => eventChangeGearFarDelta; set => eventChangeGearFarDelta = value; }

        private int eventChangeGearFarTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int EventChangeGearFarTimeUp { get => eventChangeGearFarTimeUp; set => eventChangeGearFarTimeUp = value; }

        private int eventChangeGearFarTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int EventChangeGearFarTimeDown { get => eventChangeGearFarTimeDown; set => eventChangeGearFarTimeDown = value; }

        private float eventBurningLookAtFactorDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float EventBurningLookAtFactorDelta { get => eventBurningLookAtFactorDelta; set => eventBurningLookAtFactorDelta = value; }

        private int eventBurningLookAtFactorTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int EventBurningLookAtFactorTimeDown { get => eventBurningLookAtFactorTimeDown; set => eventBurningLookAtFactorTimeDown = value; }

        private float eventBurningRadiusDelta;
        [AppliedWithChunk<Chunk24087000>]
        public float EventBurningRadiusDelta { get => eventBurningRadiusDelta; set => eventBurningRadiusDelta = value; }

        private int eventBurningRadiusTimeUp;
        [AppliedWithChunk<Chunk24087000>]
        public int EventBurningRadiusTimeUp { get => eventBurningRadiusTimeUp; set => eventBurningRadiusTimeUp = value; }

        private int eventBurningRadiusTimeDown;
        [AppliedWithChunk<Chunk24087000>]
        public int EventBurningRadiusTimeDown { get => eventBurningRadiusTimeDown; set => eventBurningRadiusTimeDown = value; }

        private CFuncKeysReal? slerpSpeedModulationFromSpeed;
        [AppliedWithChunk<Chunk24087000>]
        public CFuncKeysReal? SlerpSpeedModulationFromSpeed { get => slerpSpeedModulationFromSpeed; set => slerpSpeedModulationFromSpeed = value; }

        private CFuncKeysReal? lookAtFactorFromUpSpeedRatio;
        [AppliedWithChunk<Chunk24087000>]
        public CFuncKeysReal? LookAtFactorFromUpSpeedRatio { get => lookAtFactorFromUpSpeedRatio; set => lookAtFactorFromUpSpeedRatio = value; }

        private CFuncKeysReal? flyingLookDownFactorFromSpeedRatio;
        [AppliedWithChunk<Chunk24087000>]
        public CFuncKeysReal? FlyingLookDownFactorFromSpeedRatio { get => flyingLookDownFactorFromSpeedRatio; set => flyingLookDownFactorFromSpeedRatio = value; }

        [Chunk(0x24087000)]
        public partial class Chunk24087000 : Chunk<CGameControlCameraTrackManiaRace3>
        {
            public override uint Id => 0x24087000;

            public int U01;

            public override void ReadWrite(CGameControlCameraTrackManiaRace3 n, GbxReaderWriter rw)
            {
                rw.Single(ref n.slerpSpeed);
                rw.Single(ref n.up);
                rw.Single(ref n.far);
                rw.Int32(ref n.flyDurationBeforeFlyingBehavior);
                rw.Int32(ref n.inputNoSteerDurationBeforeReset);
                rw.Int32(ref n.inputSteerDurationBeforeBurnoutShowView);
                rw.Single(ref n.minSpeed);
                rw.Single(ref n.minSpeed2);
                rw.Single(ref n.slerpTargetPosNormalBehaviorDelta);
                rw.Int32(ref n.slerpTargetPosNormalBehaviorTimeUp);
                rw.Int32(ref n.slerpTargetPosNormalBehaviorTimeDown);
                rw.Single(ref n.slerpTargetPosFlyingDelta);
                rw.Int32(ref n.slerpTargetPosFlyingTimeUp);
                rw.Int32(ref n.slerpTargetPosFlyingTimeDown);
                rw.Single(ref n.slerpTargetPosDelta);
                rw.Int32(ref n.slerpTargetPosTimeUp);
                rw.Int32(ref n.slerpTargetPosTimeDown);
                rw.Single(ref n.slerpTargetCamUpDelta);
                rw.Int32(ref n.slerpTargetCamUpTimeUp);
                rw.Int32(ref n.slerpTargetCamUpTimeDown);
                rw.Single(ref n.slerpSpeedFlyingBehavior);
                rw.Single(ref n.slerpSpeedDelta);
                rw.Int32(ref n.slerpSpeedTimeUp);
                rw.Int32(ref n.slerpSpeedTimeDown);
                rw.Single(ref n.slerpSpeedCamUp);
                rw.Single(ref n.slerpSpeedCamUpFlyingBehavior);
                rw.Single(ref n.slerpSpeedCamUpDelta);
                rw.Int32(ref n.slerpSpeedCamUpTimeUp);
                rw.Int32(ref n.slerpSpeedCamUpTimeDown);
                rw.Single(ref n.stateFlyingLookAtFactorDelta);
                rw.Int32(ref n.stateFlyingLookAtFactorTimeUp);
                rw.Int32(ref n.stateFlyingLookAtFactorTimeDown);
                rw.Single(ref n.stateFlyingLookAtStep);
                rw.Single(ref n.stateFlyingRadiusDelta);
                rw.Int32(ref n.stateFlyingRadiusTimeUp);
                rw.Int32(ref n.stateFlyingRadiusTimeDown);
                rw.Single(ref n.constantFlyingLookDownFactor);
                rw.Single(ref n.flyingLookDownFactorKi);
                rw.Single(ref n.flyingLookDownFactorKa);
                rw.Single(ref n.radiusDamperKi);
                rw.Single(ref n.radiusDamperKa);
                rw.Single(ref n.inputGasFarDelta);
                rw.Int32(ref n.inputGasFarTimeUp);
                rw.Int32(ref n.inputGasFarTimeDown);
                rw.Single(ref n.inputBrakeFarDelta);
                rw.Int32(ref n.inputBrakeFarTimeUp);
                rw.Int32(ref n.inputBrakeFarTimeDown);
                rw.Single(ref n.inputSteerFarDelta);
                rw.Int32(ref n.inputSteerFarTimeUp);
                rw.Int32(ref n.inputSteerFarTimeDown);
                rw.Single(ref n.eventTurboFovDelta);
                rw.Int32(ref n.eventTurboFovTimeUp);
                rw.Int32(ref n.eventTurboFovTimeDown);
                rw.Single(ref n.eventTurboFarDelta);
                rw.Int32(ref n.eventTurboFarTimeUp);
                rw.Int32(ref n.eventTurboFarTimeDown);
                rw.Single(ref n.eventChangeGearFarDelta);
                rw.Int32(ref n.eventChangeGearFarTimeUp);
                rw.Int32(ref n.eventChangeGearFarTimeDown);
                rw.Single(ref n.eventBurningLookAtFactorDelta);
                rw.Int32(ref U01);
                rw.Int32(ref n.eventBurningLookAtFactorTimeDown);
                rw.Single(ref n.eventBurningRadiusDelta);
                rw.Int32(ref n.eventBurningRadiusTimeUp);
                rw.Int32(ref n.eventBurningRadiusTimeDown);
                rw.NodeRef<CFuncKeysReal>(ref n.slerpSpeedModulationFromSpeed);
                rw.NodeRef<CFuncKeysReal>(ref n.lookAtFactorFromUpSpeedRatio);
                rw.NodeRef<CFuncKeysReal>(ref n.flyingLookDownFactorFromSpeedRatio);
            }
        }

        [Chunk(0x24087001)]
        public partial class Chunk24087001 : Chunk<CGameControlCameraTrackManiaRace3>
        {
            public override uint Id => 0x24087001;

            public float U01;

            public override void ReadWrite(CGameControlCameraTrackManiaRace3 n, GbxReaderWriter rw)
            {
                rw.Single(ref U01);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x24087000 => new Chunk24087000(),
            0x24087001 => new Chunk24087001(),
            _ => base.NewChunk(chunkId),
        };
    }

    [Class(0x24085000)]
    public partial class CGameControlCameraTrackManiaRace : CGameControlCameraTarget, IClass
    {
        [Hexadecimal] public static new uint Id => 0x24085000;

        private float coneAperture;
        [AppliedWithChunk<Chunk24085000>]
        public float ConeAperture { get => coneAperture; set => coneAperture = value; }

        private float coneMinSpeed;
        [AppliedWithChunk<Chunk24085000>]
        public float ConeMinSpeed { get => coneMinSpeed; set => coneMinSpeed = value; }

        private float coneMaxSpeed;
        [AppliedWithChunk<Chunk24085000>]
        public float ConeMaxSpeed { get => coneMaxSpeed; set => coneMaxSpeed = value; }

        private bool useSpeedDir;
        [AppliedWithChunk<Chunk24085000>]
        public bool UseSpeedDir { get => useSpeedDir; set => useSpeedDir = value; }

        private float carCameraHeight;
        [AppliedWithChunk<Chunk24085000>]
        public float CarCameraHeight { get => carCameraHeight; set => carCameraHeight = value; }

        private float carCameraDistance;
        [AppliedWithChunk<Chunk24085000>]
        public float CarCameraDistance { get => carCameraDistance; set => carCameraDistance = value; }

        private float carCameraTargetDistance;
        [AppliedWithChunk<Chunk24085000>]
        public float CarCameraTargetDistance { get => carCameraTargetDistance; set => carCameraTargetDistance = value; }

        private float carCameraAlign;
        [AppliedWithChunk<Chunk24085000>]
        public float CarCameraAlign { get => carCameraAlign; set => carCameraAlign = value; }

        private bool isSegmentCast;
        [AppliedWithChunk<Chunk24085000>]
        public bool IsSegmentCast { get => isSegmentCast; set => isSegmentCast = value; }

        private float segmentCastMinDist;
        [AppliedWithChunk<Chunk24085000>]
        public float SegmentCastMinDist { get => segmentCastMinDist; set => segmentCastMinDist = value; }

        private float segmentCastLength;
        [AppliedWithChunk<Chunk24085000>]
        public float SegmentCastLength { get => segmentCastLength; set => segmentCastLength = value; }

        [Chunk(0x24085000)]
        public partial class Chunk24085000 : Chunk<CGameControlCameraTrackManiaRace>
        {
            public override uint Id => 0x24085000;

            public float U01;
            public float U02;
            public float U03;

            public override void ReadWrite(CGameControlCameraTrackManiaRace n, GbxReaderWriter rw)
            {
                rw.Single(ref n.coneAperture);
                rw.Single(ref n.coneMinSpeed);
                rw.Single(ref n.coneMaxSpeed);
                rw.Boolean(ref n.useSpeedDir);
                rw.Single(ref n.carCameraHeight);
                rw.Single(ref n.carCameraDistance);
                rw.Single(ref n.carCameraTargetDistance);
                rw.Single(ref n.carCameraAlign);
                rw.Boolean(ref n.isSegmentCast);
                rw.Single(ref n.segmentCastMinDist);
                rw.Single(ref n.segmentCastLength);
                rw.Single(ref U01);
                rw.Single(ref U02);
                rw.Single(ref U03);
            }
        }

        internal override IChunk? NewChunk(uint chunkId) => chunkId switch
        {
            0x24085000 => new Chunk24085000(),
            _ => base.NewChunk(chunkId),
        };
    }

}
