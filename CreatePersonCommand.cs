using System;
using System.Collections.Generic;
using Rhino;
using Rhino.Commands;
using Rhino.Geometry;
using Rhino.Input;
using Rhino.Input.Custom;

namespace Person;

public class CreatePersonCommand : Command
{

    public override string EnglishName => "Person";

    protected override Result RunCommand(RhinoDoc doc, RunMode mode)
    {
        List<Curve> personCurves = GetAPerson.GetCurves();
        
        double scale = Rhino.RhinoMath.UnitScale(UnitSystem.Millimeters, doc.ModelUnitSystem);
        foreach(Curve curve in personCurves)
        {
            curve.Scale(scale);
        }

        Hatch[] hatches = Hatch.Create(personCurves, 0, 0, 1, doc.ModelAbsoluteTolerance);
        
        int index = doc.Layers.CurrentLayerIndex;
        foreach(Hatch hatch in hatches)
        {
            doc.Objects.AddHatch(hatch, new Rhino.DocObjects.ObjectAttributes() { LayerIndex = index });
        }

        doc.Views.Redraw();

        return Result.Success;
    }
}
