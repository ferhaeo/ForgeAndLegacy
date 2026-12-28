from pathlib import Path
import json,statistics,csv,math,sys
root=Path(__file__).resolve().parents[1]
def check(actual,expected,path):
    if isinstance(expected,dict):
        for key,value in expected.items():
            check(actual[key],value,path+'.'+key)
    elif isinstance(expected,list):
        assert actual==expected,(path,actual,expected)
    elif isinstance(expected,float):
        assert abs(actual-expected)<.001,(path,actual,expected)
    else: assert actual==expected,(path,actual,expected)
def validate(run):
    assert 'BASELINE DONE True' in (run/'player.log').read_text('utf-8-sig',errors='replace')
    fixtures=sorted((root/'Kayitlar').glob('*.json'))
    assert [x.stem for x in fixtures]==['v1-disarisi','v2-vadi','v3-canta','v3-ocak','v3-ors','v3-raf']
    for f in fixtures:
        assert f.read_bytes()==(run/'Fixtures'/f.name).read_bytes()
        old=json.loads(f.read_text('utf-8-sig'))
        result=json.loads((run/('out-'+f.name)).read_text('utf-8-sig'))
        assert result['version']==4
        assert len(result['veins'])==len(result['hits'])==len(result['returns'])==30
        assert len(set(result['veins']))==30 and not any(result['hits'][12:]+result['returns'][12:])
        assert len(result['pack']['items'])==sum(result[k] for k in ('ore','copper','gold','silver','diamond'))
        assert all(p['grams']==2160 for p in result['pack']['items'])
        assert result['mine']['durability']==[36,18]
        version=old.pop('version')
        if version==1:
            for k in ['position','yaw','pitch','rocks']:old.pop(k)
            assert abs(result['position']['x']-1939)<.05
            assert len(result['rocks'])==1 and result['rocks'][0]['x']>1900
        if version<4:
            for key in ['hits','returns','veins']:
                if key not in old:continue
                before=old.pop(key)
                assert result[key][:len(before)]==before,key
        if version<3:
            assert not any(result['ledger']['stock']+result['ledger']['shelf'])
        check(result,old,f.stem)
    frames=measure(run,'frames.csv',180)
    costs=measure(run,'camera.csv',60)
    print(run.name, '6 fixtures, 1620 frames, 540 synchronized camera renders')
    return frames,costs

def measure(run,file,count):
    samples={}
    for row in csv.DictReader((run/file).open(encoding='utf-8-sig')):
        xs=samples.setdefault(row['scene'],[])
        assert int(row['frame'])==len(xs)
        value=float(row['ms'])
        assert math.isfinite(value) and value>0
        xs.append(value)
    assert set(samples)=={'Atolye','Carsi','Meydan','DerinMaden','Vadi','Aksam','BakirGaleri','DemirGaleri','DerinGaleri'}
    for k in list(samples)+['Sun7','Sun12','Sun17']:
        with (run/(k+'.png')).open('rb') as stream:
            header=stream.read(24)
            assert header[:8]==bytes.fromhex('89504e470d0a1a0a') and header[16:24]==bytes.fromhex('000005a00000032a'), k
    assert len(samples)==9 and all(len(v)==count for v in samples.values())
    return samples
def stats(xs):
    return [round(n,2) for n in [statistics.median(xs),sorted(xs)[math.ceil(.95*len(xs))-1],1000/statistics.mean(xs),100*sum(t>33.3333 for t in xs)/len(xs)]]
if __name__=='__main__':
    runs=[root/'Olcum'/n for n in sys.argv[1:]]
    assert runs and len(set(runs))==len(runs)
    passed=[validate(r) for r in runs]
    for index,file in enumerate(['Sonuclar.csv','Kamera.csv']):
        rows=[pair[index] for pair in passed]
        with (root/file).open('w',encoding='utf-8-sig',newline='') as f:
            writer=csv.writer(f)
            def values(xs):
                values=stats(xs)
                return values[:2] if index else values
            writer.writerow(['Sahne','Koşu','Medyan ms','P95 ms']+([] if index else ['Ort. kare/sn','33 ms üzeri %']))
            for key in rows[0]:
                for run,row in zip(runs,rows):
                    writer.writerow([key,run.name,*values(row[key])])
                pooled=values(sum((row[key] for row in rows),[]))
                writer.writerow([key,'Toplam',*pooled])
                print(file,key,pooled)
