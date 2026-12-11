"""KENO - original hero concept. 8-bit and 16-bit style tests. Re-run to regenerate."""
import sys, os
sys.path.insert(0, "C:/Users/admin/.claude/skills/pixel-art-studio/scripts")
from pixelstudio import Sprite
from PIL import Image, ImageDraw

# ---------- 8-bit: K outline, T teal, W ivory + overlay S skin, A amber ----------
C8 = {'K':'#101828','T':'#008894','W':'#f8f0d8','S':'#f8b888','A':'#f8a020'}
G8 = """
............KKKKKK............
..........KKTTTTTTK...........
.........KTTTTTTTTTK..........
........KTTTTTTTTTTTK.........
........KTTTTTTTSTTSK.........
.......KWKTTTTTSSSSSK.........
......KWAWKTTTSSKSSKK.........
.......KWKTTTSSSKSSKK.........
........KKTTSSSSSSSK..........
..TT.....KKKSSSSSSK...........
.TTTTT.KTTTTKKKKKK............
TTT.TTTTTTTTTTTTTK............
T....TTTTTTTTTTTK.............
..TT...KKKWWWWWWKK............
.TTTTTKWWKWWAAWKWWK...........
TT....KWWKWWAAWKWWK...........
......KTTKKWWWWKKTTK..........
......KTTK.KTTK..KTTKWK.......
......KWWK.KTTTK..KWWKAA......
.......KK.KTTTTTK..KKKAAAA....
.........KTTKKTTTK.....AAAAA..
.........KTTK.KTTK.......AAAA.
........KWWK...KWWK........AAA
........KWWK...KWWWK.........A
.......KWWWK...KWWWK..........
......KKWWWWK..KWWWWKK........
......KWWWWWK..KWWWWWK........
......KKKKKKK..KKKKKKK........
""".strip().split('\n')
W8=max(map(len,G8))
s=Sprite(W8+2,len(G8)+2,palette=list(C8.values()))
for y,r in enumerate(G8):
    for x,c in enumerate(r):
        if c!='.': s.px(x+1,y+1,C8[c])
s.save_png('keno_8bit.png'); s8=s

# ---------- 16-bit ----------
K='#141428'
H=['#1c2344','#2f3d70','#4f68a0','#86a8d0']      # hair
T=['#0c4450','#12747c','#22a8a0','#74dcc0']      # scarf
I=['#6c6880','#a8a0a8','#dcd4c8','#fffaec']      # ivory armor
B=['#1c2344','#383e5c','#5a6284']                # bodysuit
R=['#64341c','#a86028','#e09848']                # unpainted copper arm
F=['#a85c50','#e09c78','#fcd0a8']                # skin
A=['#f07818','#ffc040','#fff4b0']                # energy
s=Sprite(72,64,palette=[K]+H+T+I+B+R+F+A)
def part(p,base,out=K):
    s.polygon(p,base); s.contour(p,out)
def shade(p,c,only): s.polygon(p,c,only=only)

# scarf tails (behind)
part([(27,25),(20,25),(13,22),(6,23),(2,21),(5,27),(2,29),(11,30),(19,31),(26,29)],T[1])
shade([(26,26),(18,26),(12,24),(6,24),(10,26),(18,28),(26,28)],T[2],T[1])
s.line(12,24,19,27,T[3],only=T[2])
part([(25,28),(18,32),(12,38),(6,39),(10,42),(7,45),(16,42),(22,36),(28,32)],T[0])
shade([(25,30),(18,34),(13,39),(10,41),(16,40),(22,34)],T[1],T[0])

# back arm (left, armoured, held back)
part([(22,30),(27,30),(26,40),(20,40)],B[1])
part([(19,28),(26,27),(28,33),(19,35)],I[1]); shade([(20,29),(25,28),(26,30),(20,32)],I[2],I[1])
part([(18,37),(25,37),(22,46),(16,46)],I[1]); shade([(19,38),(22,38),(19,45),(17,45)],I[2],I[1]); s.line(18,43,22,43,T[1])
part([(15,46),(21,46),(22,50),(19,52),(15,51)],B[1]); s.line(16,47,20,47,B[2]); s.line(17,49,17,50,K); s.line(19,49,19,50,K)

# back leg
part([(27,42),(34,42),(30,52),(23,52)],B[0])
part([(22,49),(31,50),(28,58),(21,58)],I[0]); shade([(23,51),(27,51),(25,57),(22,57)],I[1],I[0])
part([(20,57),(29,57),(31,60),(31,62),(16,62),(16,60)],I[0]); shade([(19,58),(28,58),(24,60),(18,60)],I[1],I[0])
# front leg
part([(33,42),(42,42),(45,52),(37,52)],B[1]); shade([(35,43),(38,43),(41,51),(39,51)],B[2],B[1])
part([(36,49),(47,49),(47,58),(39,58)],I[1]); shade([(38,50),(43,50),(44,57),(39,57)],I[2],I[1]); s.line(39,51,40,56,I[3],only=I[2])
part([(40,48),(46,48),(45,53),(41,53)],T[1]); s.line(42,49,42,51,T[3])
part([(37,57),(50,57),(54,60),(54,62),(37,62)],I[1]); shade([(38,58),(49,58),(52,60),(38,60)],I[2],I[1]); s.line(39,58,45,58,I[3],only=I[2])

# torso
part([(28,28),(42,28),(41,38),(42,44),(28,44),(30,38)],B[1])
part([(27,27),(43,27),(42,36),(35,39),(29,36)],I[1])
shade([(28,28),(39,28),(38,34),(34,37),(30,35)],I[2],I[1]); shade([(29,28),(34,28),(31,32)],I[3],I[2])
s.circle(37,32,3,K,fill=True); s.circle(37,32,2,A[0],fill=True); s.rect(36,31,37,32,A[1]); s.px(36,31,A[2])
s.rect(28,41,42,43,T[0]); s.line(29,41,40,41,T[2]); s.rect(34,40,38,44,K); s.rect(35,41,37,43,I[2])
s.line(31,38,32,40,B[2]); s.line(37,38,36,39,B[2])

# scarf collar
part([(25,23),(32,21),(43,22),(45,27),(38,30),(27,29),(24,26)],T[1])
shade([(26,24),(32,22),(41,23),(42,25),(33,27),(27,26)],T[2],T[1]); s.line(28,24,36,23,T[3],only=T[2])
s.line(33,28,42,27,T[0])

# head
part([(23,6),(28,3),(36,2),(42,5),(44,10),(44,18),(40,23),(32,23),(25,19),(22,13)],H[1])
part([(31,14),(35,11),(44,11),(45,17),(42,22),(36,23),(31,19)],F[1])
shade([(34,13),(43,12),(44,17),(41,21),(37,20)],F[2],F[1]); s.line(32,20,36,22,F[0],only=F[1])
# eyes, brow, mouth
s.rect(37,14,38,17,K); s.rect(42,14,43,17,K); s.px(38,15,A[1]); s.px(43,15,A[1]); s.px(38,16,A[0]); s.px(43,16,A[0])
s.line(35,13,38,13,K); s.line(41,13,44,13,K); s.line(40,20,42,20,F[0])
# hair fringe
part([(27,4),(36,2),(43,5),(46,11),(42,9),(41,13),(37,9),(35,15),(32,11),(31,18),(27,16)],H[1])
shade([(27,5),(35,3),(41,5),(36,7),(30,9)],H[2],H[1]); shade([(30,5),(36,4),(38,5),(32,7)],H[3],H[2])
shade([(23,13),(27,15),(30,18),(31,22),(26,19)],H[0],H[1])
# back hair spikes
part([(24,8),(19,7),(22,11),(17,13),(22,15),(19,19),(26,18)],H[1]); s.line(22,9,24,10,H[2]); s.line(21,13,24,13,H[2]); s.line(22,16,25,17,H[0])
# broken ear unit (round, no helmet)
s.rect(41,10,43,12,H[1]); s.px(44,10,K); s.circle(28,14,4,K,fill=True); s.circle(28,14,3,I[1],fill=True); s.circle(27,13,2,I[2],fill=True,only=I[1]); s.circle(28,14,1,A[0],fill=True); s.px(27,13,A[2])
part([(27,10),(29,10),(29,6),(27,4)],I[1]); s.line(28,6,28,9,I[3])

# energy blade (short, broad, amber) held low forward
bl=[(51,45),(55,41),(69,55),(70,60),(65,59)]
s.polygon(bl,A[1]); s.contour(bl,A[0]); s.polygon([(53,44),(55,43),(67,55),(68,58),(66,57)],A[2],only=A[1])
# front arm: bare copper skeleton
part([(40,29),(47,28),(50,33),(47,36),(41,35)],R[1]); shade([(42,29),(46,29),(47,31),(42,33)],R[2],R[1])
part([(45,35),(49,34),(53,40),(49,43)],R[0]); s.line(48,36,51,40,R[2])
s.circle(47,35,2,K,fill=True); s.circle(47,35,1,I[2],fill=True)
part([(49,39),(54,39),(55,44),(50,45)],R[1]); s.line(51,40,53,40,R[2])
s.line(49,46,57,39,K); s.line(50,46,57,40,I[1]); s.line(50,47,58,40,K)
s.save_silhouette('silhouette_16bit.png'); s.save_png('keno_16bit.png'); print(s.stats())

# ---------- comparison sheet ----------
a=Image.open('keno_8bit.png').convert('RGBA'); b=Image.open('keno_16bit.png').convert('RGBA')
W,Ht=1120,620
im=Image.new('RGBA',(W,Ht),'#3a4058'); d=ImageDraw.Draw(im); d.rectangle((0,540,W,Ht),fill='#2a2e42')
ua=a.resize((a.width*12,a.height*12),0); ub=b.resize((b.width*8,b.height*8),0)
im.alpha_composite(ua,(60,540-ua.height+12)); im.alpha_composite(ub,(490,540-ub.height+8))
im.alpha_composite(a,(20,570)); im.alpha_composite(b,(1030,550))
d.text((200,575),'8-BIT  5 colors',fill='white',font_size=24); d.text((680,575),f'16-BIT  {len(s.used_colors())} colors',fill='white',font_size=24)
im.convert('RGB').save('compare.png')
