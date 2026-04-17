namespace GBX.NET.Engines.MetaNotPersistent
{
    [Class(0x301B5000)]
    public partial class NPlugItemPlacement_SPlacementOption : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x301B5000;
    }

    [Class(0x300E5000)]
    public abstract partial class SMetaPtr : CMwNod, IClass
    {
        [Hexadecimal] public static new uint Id => 0x300E5000;
    }

    [Class(0x301AD000)]
    public partial class NPlugItem_SVariant : CMwNod, IClass, IReadableWritable
    {
        [Hexadecimal] public static new uint Id => 0x301AD000;
    }

}
