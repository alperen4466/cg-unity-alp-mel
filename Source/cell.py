import bpy,math
from pathlib import Path
from math import sin,cos,pi
root=Path(__file__).resolve().parents[1]
bpy.ops.wm.read_factory_settings(use_empty=True)
verts=[]; faces=[]
# Stepped titanium capsule with two flared end collars
rings=[(-.71,.12),(-.61,.32),(-.56,.35),(-.49,.35),(-.46,.25),(-.37,.24),(-.32,.29),(.32,.29),(.37,.24),(.46,.25),(.49,.35),(.56,.35),(.61,.32),(.71,.12)]
n=12
for i,(z,r) in enumerate(rings):
 for j in range(n):
  a=2*pi*j/n
  verts.append((r*cos(a),r*sin(a),z))
  if i:
   k=(i-1)*n+j;l=(i-1)*n+(j+1)%n
   faces.append((k,l,l+n,k+n))
faces.extend([tuple(reversed(range(n))),tuple(range(len(verts)-n,len(verts)))])
m=bpy.data.meshes.new('Ion');m.from_pydata(verts,[],faces);m.update()
o=bpy.data.objects.new('Ion',m);bpy.context.collection.objects.link(o)
o.select_set(True);bpy.context.view_layer.objects.active=o
bpy.ops.object.mode_set(mode='EDIT')
bpy.ops.mesh.select_all(action='SELECT')
bpy.ops.uv.smart_project(island_margin=.025)
bpy.ops.object.mode_set(mode='OBJECT')
mat=bpy.data.materials.new('Ceramic');mat.use_nodes=True
tex=mat.node_tree.nodes.new('ShaderNodeTexImage')
tex.image=bpy.data.images.load(str(root/'Assets/Art/Hull.png'));tex.image.pack()
mat.node_tree.links.new(tex.outputs[0],mat.node_tree.nodes.get('Principled BSDF').inputs[0])
m.materials.append(mat)
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Source/Ion.blend'))
bpy.ops.export_scene.fbx(filepath=str(root/'Assets/Art/Ion.fbx'),use_selection=True,bake_space_transform=True,path_mode='STRIP')
