"""Regenerate the 1 km Cadia height and surface fields. Python 3 + numpy + scipy.
All plans are in metres relative to the fountain, positive Z = north.
The game reads the baked binary directly and has no Python dependency.
"""
from pathlib import Path
import numpy as np
from scipy.ndimage import zoom, gaussian_filter

N=1025
Z,X=np.mgrid[-500:500:1025j,-500:500:1025j].astype(np.float32)
rng=np.random.default_rng(41027)
def noise(grid):
    return zoom(rng.standard_normal((grid,grid),dtype='f'),N/grid,order=3)
def ramp(a,b,t):
    m=np.clip((t-a)/(b-a),0,1)
    return m*m*(3-2*m)
def patch(base,mask,target):
    return base+(target-base)*mask
def dist(x,z):
    return np.hypot(X-x,Z-z)
low,mid,fine,micro=noise(10),noise(40),noise(126),noise(380)
# Rolling farmland, high, broken northern ridgeline, and the north-east citadel.
ride=4*low+1.7*mid+.47*fine+.18*micro
H=15+ride+3*np.sin(X*.018+Z*.006)+np.cos(Z*.038)
mountain=ramp(153,528,Z+32*low-45*np.cos(X*.014))
ridge=1-np.abs(np.sin(.023*X+.014*Z+.21*mid+.08*fine))
cliff=mountain*(100+23*low+15*mid+49*ridge+5*fine+1.6*micro)
H+=cliff+27*ramp(375,522,np.abs(X)+10*mid)+16*ramp(-349,-515,Z+12*mid)
H=np.maximum(10+.63*mid,H)
H=patch(H,ramp(115,30,dist(-20,299)),62+(Z-299)*.24+4*mid+1.5*fine)
H=patch(H,ramp(112,53,dist(346,337)),83)
H=patch(H,ramp(79,35,dist(-35,398)),98)
H=patch(H,ramp(66,28,dist(-350,155)),33)
H=patch(H,ramp(165,105,dist(0,0)),17)
H=patch(H,ramp(80,40,dist(299,-164)),10.75)
H=patch(H,ramp(66,32,dist(209,87)),18)
H=patch(H,ramp(55,26,dist(356,4)),15)
trail=np.full_like(X,4000)
cobble=trail.copy()
roads=[]
def road(points,width,stone=False,grade=True,blend=12):
    if not stone:
        roads.append([(a,b) for a,b,c in points])
    track=cobble if stone else trail
    # Work in a local window to keep the cost of many small lanes linear.
    steps=np.array(points,float)
    pad=width+blend+4
    for u,v in zip(steps,steps[1:]):
        x0,z0,y0=u;x1,z1,y1=v
        def limits(a,b):
            return slice(max(0,int((min(a,b)-pad+500)*1.024)),min(N,int((max(a,b)+pad+500)*1.024)+2))
        idx=(limits(z0,z1),limits(x0,x1))
        x,z=X[idx]-x0,Z[idx]-z0
        dx=x1-x0;dz=z1-z0
        t=np.clip((x*dx+z*dz)/(dx*dx+dz*dz),0,1)
        rad=np.hypot(x-t*dx,z-t*dz)
        local=track[idx]
        if grade:
            mask=ramp(width+blend,width+.55,rad)*(rad-width<local)
            H[idx]=patch(H[idx],mask,y0+t*(y1-y0)+.021*micro[idx])
        np.minimum(local,rad-width,out=local)
road([(0,91,17),(-5,129,19),(12,173,24),(-23,201,30),(-65,226,38),(-60,241,40),(17,272,54),(19,285,56),(-62,315,69),(-70,331,73),(-11,356,86),(-7,371,90),(-35,388,98),(-35,399,98)],3.35,blend=18)
road([(-91,0,17),(-125,2,17),(-158,17,16),(-197,22,16),(-227,57,17),(-273,64,20),(-295,99,24),(-334,115,28),(-350,147,33),(-350,155,33)],3.35)
road([(92,0,17),(136,3,16),(176,35,16),(209,71,18),(252,89,18),(277,142,21),(313,178,27),(295,203,34),(274,223,41),(319,242,51),(365,254,60),(382,274,66),(340,294,82),(346,318,83),(346,337,83)],3.65,blend=15)
road([(136,3,16),(171,-25,13),(222,-41,13),(255,-107,12),(286,-147,10.75),(301,-171,10.75),(333,-167,10),(370,-191,10),(370,-290,10),(394,-349,13),(455,-403,16),(513,-417,23)],3)
road([(210,71,18),(291,35,16),(336,0,15),(399,12,16),(466,45,21),(505,78,26)],3.1)
road([(0,-92,17),(5,-136,14),(0,-185,10),(0,-283,10),(3,-313,10),(-17,-364,14),(29,-432,18),(16,-483,20),(18,-520,24)],4.35)
road([(5,-136,14),(68,-132,12),(113,-117,12),(167,-144,11),(228,-153,11),(286,-147,10.75)],2.7)
road([(-17,-364,14),(-71,-359,13),(-141,-382,14),(-196,-368,11),(-216,-330,9)],2.5)
road([(-158,17,16),(-163,-25,13),(-142,-65,11),(-150,-137,10),(-127,-167,9)],2.1)
road([(3,-313,10),(86,-338,12),(217,-324,11),(307,-356,12),(394,-349,13)],2.4)
# Town lanes follow the four gate axes, cross lanes and inner patrol road.
def lane(points,width=2.25):
    road([(x,z,17) for x,z in points],width,True,False)
lane([(-104,0),(104,0)],4.65)
lane([(0,-107),(0,101)],4.7)
for i in (-1,1):
    lane([(i*36,-72),(i*36,72)],3.1)
    lane([(-72,i*36),(72,i*36)],3.1)
angles=np.linspace(0,2*np.pi,65)
lane(list(zip(81*np.cos(angles),81*np.sin(angles))),2.45)
cobble=np.minimum(cobble,np.maximum(abs(X)-23,abs(Z)-21))
cobble=np.minimum(cobble,dist(346,337)-34)
trail=np.minimum(trail,np.minimum(dist(-35,398),dist(-350,155))-13)
for x,z,r in [(299,-164,20),(209,87,17),(356,4,15)]:
    trail=np.minimum(trail,dist(x,z)-r)
# A lake, the river, and a wooded copper creek. Constant water level at 6 m.
river=-235+22*np.sin(.016*X)+11*np.sin(.027*X+.3)
river=patch(river,ramp(82,14,abs(X)),-235)
river=patch(river,ramp(102,13,abs(X-370)),-230)
river=patch(river,ramp(86,11,abs(X-299)),-198)
riverDist=abs(Z-river)-(16+2.95*np.sin(.031*X)+2*mid+.88*fine+.23*micro)
lake=(np.hypot((X+344)*.88,(Z+327)*1.08)-89+6*mid+2.5*fine)
creekX=-381+14*np.sin(.033*Z+1)+5*np.sin(Z*.089)
creek=np.hypot(X-creekX,np.maximum(Z-135,0))-5.2-.8*mid
sdf=np.minimum(np.minimum(riverDist,lake),creek)
H=patch(H,ramp(44,4,sdf),9.5+.19*sdf+.33*fine)
H=patch(H,ramp(10,-1,sdf),6+sdf*.41+.14*micro)
# Bridge aprons terminate on either bank, below the deck.
for x,z,w in [(0,-235,7),(370,-230,5)]:
    bank=np.abs(Z-z)
    H=patch(H,ramp(w+6,w,abs(X-x))*ramp(49,31,bank),np.interp(bank,[0,17,29,31,50],[1.9,5,9.5,10,10]))
H=patch(H,ramp(27,14,dist(-350,155)),33)
H=patch(H,ramp(17,11,dist(299,-164)),10.75)
# Taper the valley footpaths to the dock, north face and copper outcrop.
road([(-216,-330,10.2),(-237,-330,8.7),(-248,-330,7.2)],2.38,blend=8)
H=patch(H,ramp(7,3,abs(Z+330))*ramp(-246,-249,X)*ramp(-272,-262,X),np.interp(X,[-273,-256,-252,-249,-246],[1,2,5.8,7.1,7.6]))
# Smooth cliffs beside the switchbacks without changing the walking surface.
H=patch(H,ramp(-.45,6,trail)*ramp(129,204,Z),gaussian_filter(H,1.55))
# Bed the gate towers of the hilltop keep into a shared rock shelf.
H=patch(H,ramp(54,41,dist(346,337)),83)
H=np.clip(H,1,248)
slope=np.hypot(*np.gradient(H))
stone=ramp(.33,.83,slope+.08*mid)+ramp(89,136,H+4*mid)
stone=np.maximum(stone,ramp(6,.7,sdf))
stone=np.clip(stone,0,1)
mud=ramp(1.1,-.38,trail+.3*fine+.22*micro)
mud=np.maximum(mud,ramp(9,1,sdf)*(sdf>=0)*.38)
mud=np.maximum(mud,ramp(.34,2.1,mid+.43*fine)*.27)
pave=ramp(.8,-.33,cobble+.22*micro)
stone*=1-mud
surface=np.stack([(1-stone-mud)*(1-pave),mud*(1-pave),pave,stone*(1-pave)],2)
dest=Path(__file__).resolve().parents[1]/'Assets/Resources/Cadia/Relief.bytes'
with dest.open('wb') as f:
    f.write(np.rint(H*256).astype('<u2').tobytes())
    f.write(np.rint(np.clip(surface[:-1,:-1],0,1)*255).astype('uint8').tobytes())
# The same control points guide walking, map routes and the compass.
import struct
roads += [
    [(-91,0),(-81,0),(-61,0),(-36,0),(-6,0),(-6,6),(0,6),(6,6),(6,0),(36,0),(81,0),(92,0)],
    [(0,91),(0,81),(0,36),(0,6)],
    [(0,-92),(0,-81),(0,-36),(0,-6),(-6,-6),(-6,0)],
    [(0,-6),(6,-6),(6,0)],[(-61,0),(-61,-3.15)],[(301,-171),(294,-174)],
    [(0,-185),(0,-235),(0,-283)],[(346,318),(346,316)],
    [(209,71),(210,71)],[(209,71),(209,72)]]
for sign in (-1,1):
    roads.append([(36*sign,-72),(36*sign,-36),(36*sign,0),(36*sign,36),(36*sign,72)])
    roads.append([(-72,36*sign),(-36,36*sign),(0,36*sign),(36,36*sign),(72,36*sign)])
# Split the bridge centre so that it can be a destination, and connect outside ring roads.
for row in roads:
    if (0,-185) in row and (0,-235) not in row: row.insert(row.index((0,-185))+1,(0,-235))
ring=[(0,81),(36,72),(57,57),(72,36),(81,0),(72,-36),(57,-57),(36,-72),(0,-81),(-36,-72),(-57,-57),(-72,-36),(-81,0),(-72,36),(-57,57),(-36,72),(0,81)]
roads.append(ring)
roads += [[(-248,-330),(-246,-330)],[(-350,147),(-350,152)],[(-35,388),(-35,395)]]
edges=set()
for row in roads:
    for a,b in zip(row,row[1:]):
        edges.add(tuple(sorted((a,b))))
with dest.with_name("Trails.bytes").open("wb") as f:
    for a,b in sorted(edges):
        f.write(struct.pack("<ffff",*a,*b))
print("trails",len(edges))
print(dest.name, dest.stat().st_size,H.min(),H.max())
for x,z in [(-350,155),(-35,398),(0,-235),(300,-166),(346,337),(-61,-5)]:
    print(x,z,H[round((z+500)*1.024),round((x+500)*1.024)])
