using System.IO;
using System.Text.Json;
using System.Collections.Generic;

using Rhino.Geometry;

namespace Person;

public static class GetAPerson
{

  public static List<Curve> GetCurves()
  {
    var curves = new List<Curve>();

    Stream stream = typeof(GetAPerson).Assembly.GetManifestResourceStream("Person.people.bob.json");
    using StreamReader reader = new(stream);
    string json = reader.ReadToEnd();

    using JsonDocument doc = JsonDocument.Parse(json);
    foreach (JsonElement element in doc.RootElement.EnumerateArray())
    {
      // FromJSON wants string values, but the archive has numeric version/archive3dm/opennurbs.
      var archive = new Dictionary<string, string>();
      foreach (JsonProperty prop in element.EnumerateObject())
      {
        archive[prop.Name] = prop.Value.ValueKind == JsonValueKind.String
          ? prop.Value.GetString()
          : prop.Value.GetRawText();
      }

      if (Rhino.Runtime.CommonObject.FromJSON(archive) is Curve curve)
        curves.Add(curve);
    }

    return curves;
  }

}