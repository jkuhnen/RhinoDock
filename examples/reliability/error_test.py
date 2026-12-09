import Rhino
import scriptcontext as sc

print("Rhino version:", Rhino.RhinoApp.Version)
print("Document:", sc.doc.Name)

raise RuntimeError("Rhino Dock error handling test")
