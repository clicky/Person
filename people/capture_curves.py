#! python 3
import Rhino
import rhinoscriptsyntax as rs
import json

ids = rs.GetObjects("Select 2 curves to save", rs.filter.curve,
                    minimum_count=2, maximum_count=2, preselect=True)
if ids:
    opts = Rhino.FileIO.SerializationOptions()
    blobs = [json.loads(rs.coercegeometry(cid).ToJSON(opts)) for cid in ids]
    path = rs.SaveFileName("Save curves", "JSON (*.json)|*.json||")
    if path:
        with open(path, "w") as f:
            json.dump(blobs, f)
        print("Saved {} curves -> {}".format(len(blobs), path))