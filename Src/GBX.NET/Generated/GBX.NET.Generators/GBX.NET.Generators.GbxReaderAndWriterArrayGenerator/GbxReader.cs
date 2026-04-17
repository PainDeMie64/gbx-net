namespace GBX.NET.Serialization;

partial interface IGbxReader
{
    string[] ReadArrayString(int length);
    string[] ReadArrayString();
    string[] ReadArrayString_deprec();
    List<string> ReadListString(int length);
    List<string> ReadListString();
    List<string> ReadListString_deprec();
    Ident[] ReadArrayIdent(int length);
    Ident[] ReadArrayIdent();
    Ident[] ReadArrayIdent_deprec();
    List<Ident> ReadListIdent(int length);
    List<Ident> ReadListIdent();
    List<Ident> ReadListIdent_deprec();
    PackDesc[] ReadArrayPackDesc(int length);
    PackDesc[] ReadArrayPackDesc();
    PackDesc[] ReadArrayPackDesc_deprec();
    List<PackDesc> ReadListPackDesc(int length);
    List<PackDesc> ReadListPackDesc();
    List<PackDesc> ReadListPackDesc_deprec();
    ZlibData[] ReadArrayZlibData(int length);
    ZlibData[] ReadArrayZlibData();
    ZlibData[] ReadArrayZlibData_deprec();
    List<ZlibData> ReadListZlibData(int length);
    List<ZlibData> ReadListZlibData();
    List<ZlibData> ReadListZlibData_deprec();
}

partial class GbxReader
{
    public string[] ReadArrayString(int length)
    {
        if (length == 0)
        {
            return [];
        }

        EnsureValidLength(length);

        var array = new string[length];

        for (int i = 0; i < length; i++)
        {
            array[i] = ReadString();
        }

        return array;
    }

    public string[] ReadArrayString() => ReadArrayString(ReadInt32());

    public string[] ReadArrayString_deprec()
    {
        ReadDeprecVersion();
        return ReadArrayString();
    }

    public List<string> ReadListString(int length)
    {
        if (length == 0)
        {
            return new List<string>();
        }

        EnsureValidLength(length);

        var list = new List<string>(length);

        for (int i = 0; i < length; i++)
        {
            list.Add(ReadString());
        }

        return list;
    }

    public List<string> ReadListString() => ReadListString(ReadInt32());

    public List<string> ReadListString_deprec()
    {
        ReadDeprecVersion();
        return ReadListString();
    }

    public Ident[] ReadArrayIdent(int length)
    {
        if (length == 0)
        {
            return [];
        }

        EnsureValidLength(length);

        var array = new Ident[length];

        for (int i = 0; i < length; i++)
        {
            array[i] = ReadIdent();
        }

        return array;
    }

    public Ident[] ReadArrayIdent() => ReadArrayIdent(ReadInt32());

    public Ident[] ReadArrayIdent_deprec()
    {
        ReadDeprecVersion();
        return ReadArrayIdent();
    }

    public List<Ident> ReadListIdent(int length)
    {
        if (length == 0)
        {
            return new List<Ident>();
        }

        EnsureValidLength(length);

        var list = new List<Ident>(length);

        for (int i = 0; i < length; i++)
        {
            list.Add(ReadIdent());
        }

        return list;
    }

    public List<Ident> ReadListIdent() => ReadListIdent(ReadInt32());

    public List<Ident> ReadListIdent_deprec()
    {
        ReadDeprecVersion();
        return ReadListIdent();
    }

    public PackDesc[] ReadArrayPackDesc(int length)
    {
        if (length == 0)
        {
            return [];
        }

        EnsureValidLength(length);

        var array = new PackDesc[length];

        for (int i = 0; i < length; i++)
        {
            array[i] = ReadPackDesc();
        }

        return array;
    }

    public PackDesc[] ReadArrayPackDesc() => ReadArrayPackDesc(ReadInt32());

    public PackDesc[] ReadArrayPackDesc_deprec()
    {
        ReadDeprecVersion();
        return ReadArrayPackDesc();
    }

    public List<PackDesc> ReadListPackDesc(int length)
    {
        if (length == 0)
        {
            return new List<PackDesc>();
        }

        EnsureValidLength(length);

        var list = new List<PackDesc>(length);

        for (int i = 0; i < length; i++)
        {
            list.Add(ReadPackDesc());
        }

        return list;
    }

    public List<PackDesc> ReadListPackDesc() => ReadListPackDesc(ReadInt32());

    public List<PackDesc> ReadListPackDesc_deprec()
    {
        ReadDeprecVersion();
        return ReadListPackDesc();
    }

    public ZlibData[] ReadArrayZlibData(int length)
    {
        if (length == 0)
        {
            return [];
        }

        EnsureValidLength(length);

        var array = new ZlibData[length];

        for (int i = 0; i < length; i++)
        {
            array[i] = ReadZlibData();
        }

        return array;
    }

    public ZlibData[] ReadArrayZlibData() => ReadArrayZlibData(ReadInt32());

    public ZlibData[] ReadArrayZlibData_deprec()
    {
        ReadDeprecVersion();
        return ReadArrayZlibData();
    }

    public List<ZlibData> ReadListZlibData(int length)
    {
        if (length == 0)
        {
            return new List<ZlibData>();
        }

        EnsureValidLength(length);

        var list = new List<ZlibData>(length);

        for (int i = 0; i < length; i++)
        {
            list.Add(ReadZlibData());
        }

        return list;
    }

    public List<ZlibData> ReadListZlibData() => ReadListZlibData(ReadInt32());

    public List<ZlibData> ReadListZlibData_deprec()
    {
        ReadDeprecVersion();
        return ReadListZlibData();
    }

}
