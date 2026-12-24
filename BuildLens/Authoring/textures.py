from layout import *
from PIL import Image
import numpy as np
base=root/'Assets/BuildLens/Art'
preview=root/'Assets/WebGLTemplates/BuildLens'
rng=np.random.default_rng(733)
y,x=np.mgrid[0:256,0:256]
def noise(n,m=0):
    return np.asarray(Image.fromarray(rng.normal(size=(n,m or n)).astype('f')).resize((256,256),Image.Resampling.BICUBIC))
def texture(k,a,c):
    rgb=np.clip(np.array(tuple(bytes.fromhex(c)))[None,None,:]*a[:,:,None],0,255).astype('uint8')
    Image.fromarray(rgb).resize((100,100)).save(preview/(k+'.jpg'),quality=92)
    Image.fromarray(np.uint8(np.clip(a*222,0,255))).save(base/(k+'.png'))
grain=noise(256)*.034
texture('Concrete',1+grain*.42+noise(22)*.008,'FCF9F4')
texture('Cement',1+grain*.81+noise(43)*.025+noise(6)*.016,'B9B5AC')
texture('Metal',1+noise(150,2)*.047,'262B30')
for name,c in [('Oak','BE8955'),('Walnut','754931')]:
    g=1+grain+.07*noise(5,196)+.04*noise(3,42)+.062*np.sin(x*.62+noise(6)*3)
    g-=(x%32<1)*.19
    texture(name,g,c)
texture('Marble',1+grain*.25-.32*np.exp(-np.abs((x-y*.65+noise(6)*19+noise(55)*3)%103-51)*.42)-.08*abs(noise(6)),'F1ECE3')
texture('Tile',1+grain*.5-((x%128<2)|(y%128<2))*.23,'D8D1C4')
texture('Brick',1+grain+noise(8,4)*.092+(((x+32*(y//32))%64<2)|(y%32<2))*.49,'AF533B')
texture('Glass',.83+x/1088,'8DB8CA')
texture('Water',.94+grain*.3+.28*np.exp(-abs(noise(8)+.07*noise(18))*8),'40B9BC')
