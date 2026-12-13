import re, sys, math
from collections import deque
SRC=sys.argv[1]
src=open(SRC).read()
L,R,T,B=48.,1680.,250.,1005.
SX,SY=30.,15.   # RoomBlueprint.size
PPU=8  # grid cells per unit (coarse ok)
def W(x,y): return ((x-L)/(R-L)-0.5)*SX, (0.5-(y-T)/(B-T))*SY
def WS(w,h): return w/(R-L)*SX, h/(B-T)*SY
nums=lambda s:[float(v) for v in re.findall(r'-?\d+(?:\.\d+)?',s)]

# helper bodies (walls etc.) for pieces
helpers={}
for m in re.finditer(r'private static void (\w+)\(RoomBlueprint r[^)]*\)\s*\{(.*?)\n    \}',src,re.S): helpers[m.group(1)]=m.group(2)
rooms={}
for m in re.finditer(r'private static RoomBlueprint (\w+)\(\)\s*\{(.*?)\n    \}',src,re.S):
    rooms[m.group(1)]=m.group(2)
order=[]
for m in re.finditer(r'case (\d+): return new List<RoomBlueprint> \{([^}]*)\}',src):
    for n in re.findall(r'(\w+)\(\)',m.group(2)): order.append((int(m.group(1)),n))
for m in re.finditer(r'case (\d+): return (\w+)\(\);',src): order.append((int(m.group(1)),m.group(2)))

def call_args(body,name):
    out=[]
    for m in re.finditer(r'\.'+name+r'\(([^()]*)\)',body): out.append(nums(m.group(1)))
    return out

nx,ny=int(SX*PPU),int(SY*PPU)
def cells():
    for j in range(ny):
        for i in range(nx):
            yield i,j,-SX/2+(i+.5)/PPU,-SY/2+(j+.5)/PPU
def segd(p,a,b):
    ax,ay=a;bx,by=b;px,py=p
    dx,dy=bx-ax,by-ay; l=dx*dx+dy*dy
    t=0 if l==0 else max(0,min(1,((px-ax)*dx+(py-ay)*dy)/l))
    return math.hypot(px-ax-t*dx,py-ay-t*dy)

report=[]
for stage,name in sorted(order):
    body=rooms[name]
    for h,hb in helpers.items():
        if h+'(r' in body: body+=hb
    flags={f:bool(re.search(f+r'\s*=\s*true',body)) for f in ['pit','lava','poisonWater','icePit','isBoss','ichor']}
    deadly=flags['pit'] or flags['lava'] or flags['poisonWater']
    entry=W(*nums(re.search(r'entry = new Vector2\(([^)]*)\)',body).group(1)))
    exit_=W(*nums(re.search(r'exit = new Vector2\(([^)]*)\)',body).group(1)))
    wet=[[False]*nx for _ in range(ny)]
    for x,y,w,h in call_args(body,'Pond'):
        cx,cy=W(x,y);rx,ry=[v/2 for v in WS(w,h)]
        for i,j,px,py in cells():
            if ((px-cx)/rx)**2+((py-cy)/ry)**2<1: wet[j][i]=True
    for args in call_args(body,'River'):
        w=WS(args[0],0)[0]/2; pts=[W(args[k],args[k+1]) for k in range(1,len(args)-1,2)]
        for i,j,px,py in cells():
            if min(segd((px,py),pts[k],pts[k+1]) for k in range(len(pts)-1))<w: wet[j][i]=True
    for x,y,w,h in call_args(body,'Island'):
        cx,cy=W(x,y);rx,ry=[v/2 for v in WS(w,h)]
        for i,j,px,py in cells():
            if ((px-cx)/rx)**2+((py-cy)/ry)**2<1: wet[j][i]=False
    def iswet(p):
        i=int((p[0]+SX/2)*PPU); j=int((p[1]+SY/2)*PPU)
        return 0<=i<nx and 0<=j<ny and wet[j][i]
    walk=[row[:] for row in wet]
    def carve(x0,y0,x1,y1):
        for i,j,px,py in cells():
            if x0<=px<=x1 and y0<=py<=y1: walk[j][i]=False
    issues=[]
    bridges=[(a,False) for a in call_args(body,'Bridge')]+[(a,True) for a in call_args(body,'BridgeUp')]
    for (x,y,length),up in bridges:
        c=W(x,y); ln=WS(0,length)[1] if up else WS(length,0)[0]
        ax=(0,1) if up else (1,0); sd=(1,0) if up else (0,1)
        def Wet(p): return iswet(p) or iswet((p[0]+sd[0]*.55,p[1]+sd[1]*.55)) or iswet((p[0]-sd[0]*.55,p[1]-sd[1]*.55))
        half=ln/2; ends=[]
        for s in (1,-1):
            t=half
            while t<half+5 and Wet((c[0]+ax[0]*s*t,c[1]+ax[1]*s*t)): t+=.1
            ends.append(min(half+5,t+(.35 if t>half else 0)))
        grow=ends[0]+ends[1]-ln
        if grow>0.05: issues.append(f"bridge @({x:.0f},{y:.0f}) {'up' if up else 'side'} short by {grow:.1f}u (auto-fit now)")
        nl=ends[0]+ends[1]; cc=(c[0]+ax[0]*(ends[0]-ends[1])/2,c[1]+ax[1]*(ends[0]-ends[1])/2)
        if up: carve(cc[0]-.75,cc[1]-nl/2,cc[0]+.75,cc[1]+nl/2)
        else: carve(cc[0]-nl/2,cc[1]-.75,cc[0]+nl/2,cc[1]+.75)
    for m in re.finditer(r'PieceKind\.SteppingStone,\s*([\d.]+),\s*([\d.]+)',body):
        p=W(float(m.group(1)),float(m.group(2))); carve(p[0]-.5,p[1]-.35,p[0]+.5,p[1]+.55)
    marks=[('entry',entry),('exit',exit_)]
    marks+= [('mob',W(*a)) for a in call_args(body,'Mob')]
    for k in ('elite','boss'):
        mm=re.search(k+r' = new Vector2\(([^)]*)\)',body)
        if mm: marks.append((k,W(*nums(mm.group(1)))))
    def walkat(p):
        i=int((p[0]+SX/2)*PPU); j=int((p[1]+SY/2)*PPU)
        return 0<=i<nx and 0<=j<ny and walk[j][i]
    for k,p in marks:
        if abs(p[0])>SX/2-.4 or abs(p[1])>SY/2-.4: issues.append(f"{k} at the wall {p[0]:.1f},{p[1]:.1f}")
        if walkat(p): issues.append(f"{k} ON {'DEADLY floor' if deadly else 'water'} {p[0]:.1f},{p[1]:.1f}")
    if deadly:
        # flood from entry
        si=int((entry[0]+SX/2)*PPU); sj=int((entry[1]+SY/2)*PPU)
        seen=[[False]*nx for _ in range(ny)]; q=deque([(si,sj)]); seen[sj][si]=True
        while q:
            i,j=q.popleft()
            for di,dj in ((1,0),(-1,0),(0,1),(0,-1)):
                a,b=i+di,j+dj
                if 0<=a<nx and 0<=b<ny and not seen[b][a] and not walk[b][a]: seen[b][a]=True; q.append((a,b))
        for k,p in marks:
            i=int((p[0]+SX/2)*PPU); j=int((p[1]+SY/2)*PPU)
            if 0<=i<nx and 0<=j<ny and not seen[j][i] and not walk[j][i]: issues.append(f"{k} UNREACHABLE from entry {p[0]:.1f},{p[1]:.1f}")
    kind=[f for f in ('pit','lava','poisonWater','ichor') if flags[f]]
    print(f"S{stage} {name} {'/'.join(kind)}: "+("OK" if not issues else ""))
    for s in issues: print("    - "+s)
