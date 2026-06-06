namespace Person;

public class PersonPlugin : Rhino.PlugIns.PlugIn
{
    public PersonPlugin()
    {
        Instance = this;
    }

    ///<summary>Gets the only instance of the personPlugin plug-in.</summary>
    public static PersonPlugin Instance { get; private set; }

}