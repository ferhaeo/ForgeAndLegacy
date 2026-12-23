"""Generate the short looping water bed for Cadia from filtered noise and bubbles."""
from pathlib import Path
import numpy as np
from scipy.signal import butter,sosfilt
from scipy.io.wavfile import write
rng=np.random.default_rng(4084)
fs=24000
n=fs*16
t=np.arange(n)/fs
def band(a,b):
    src=rng.standard_normal(n)
    layer=sosfilt(butter(3,[a,b],btype="bandpass",fs=fs,output="sos"),src)
    return layer/np.std(layer)
soft=band(90,570)*.37+band(380,1130)*.2+band(820,3960)*.125
stream=soft*(.81+.045*np.sin(t*np.pi*.5)+.078*np.cos(t*np.pi*1.5))
for _ in range(2050):
    length=int(rng.uniform(.025,.164)*fs)
    u=t[:length]
    f=rng.uniform(232,1112)
    level=rng.uniform(.09,.41)
    pulse=level*(1-np.exp(-u*1040))*np.exp(-u*rng.uniform(39,100))*np.sin(u*2*np.pi*f*(1+u*1.8))
    start=rng.integers(0,n-length)
    stream[start:start+length]+=pulse
stream[:1200]=np.linspace(0,1,1200)*stream[:1200]+np.linspace(1,0,1200)*stream[-1200:]
write(Path(__file__).resolve().parents[1]/"Assets/Resources/Cadia/Brook.wav",fs,(np.tanh(stream[:-1200]*.81)*29000).astype("<i2"))
