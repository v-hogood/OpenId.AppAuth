using Object = Java.Lang.Object;
using IComparable = Java.Lang.IComparable;

namespace OpenId.AppAuth.Browser;

public partial class DelimitedVersion : Object, IComparable
{
    int IComparable.CompareTo(Object o) => CompareTo((DelimitedVersion)o);
}
