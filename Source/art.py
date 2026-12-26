from PIL import Image,ImageDraw
import numpy as np
from pathlib import Path
p=Path(__file__).resolve().parents[1]/'Assets/Art'
rng=np.random.default_rng(91)
y,x=np.indices((512,512))
d=np.minimum.reduce([x,y,511-x,511-y,abs(y-64),abs(y-447)])
h=np.clip(d/8,0,1)
h[(x>110)&(x<402)&(y>190)&(y<322)&(x%22<9)]=.4
for i in (30,481):
 for j in (29,483):h[(x-i)**2+(y-j)**2<65]=.15
a=h[:,:,None]*np.array([158,192,207])+rng.random((512,512,1))*12
a[(y>76)&(y<95)&((x+y)%56<28)]=[255,125,35]
Image.fromarray(a.astype('uint8')).save(p/'Hull.png')
gy,gx=np.gradient(h)
n=np.stack([-2*gx,-2*gy,np.ones_like(h)],2)
Image.fromarray(((n/np.linalg.norm(n,axis=2,keepdims=True)+1)*127.5).astype('uint8')).save(p/'Relief.png')
Image.fromarray(np.stack([h*160,h*0,h*0,h*190],2).astype('uint8')).save(p/'Alloy.png')
y,x=np.indices((1024,2048))
f=np.exp(-((y-470-130*np.sin(x*.00614))/105)**2)
im=Image.fromarray((np.array([3,7,20])+f[:,:,None]*np.array([22,27,57])).astype('uint8'))
draw=ImageDraw.Draw(im)
for i in range(6200):
 u,v=rng.integers(2048),rng.integers(1024);b=int(rng.integers(45,252))
 draw.point((u,v),(b,b,min(b+30,255)))
for r in range(210,0,-1):
 t=r/210
 draw.ellipse((1400-r,575-r,1400+r,575+r),(int(9+100*t**14),int(16+188*t**12),int(41+210*t**10)))
im.save(p/'Orbit.png')
