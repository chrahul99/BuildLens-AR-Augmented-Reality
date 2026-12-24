"""Refresh the Vercel payload from the standard Unity BuildLens WebGL export."""
from pathlib import Path
import gzip
import shutil
import tempfile


def refresh(source, public):
    binaries = ['WebGL.data', 'WebGL.wasm']
    fixed = ['Build/WebGL.framework.js', 'Build/WebGL.loader.js', 'target.png',
             'house.mind', 'House-01.pdf', 'cover.png', 'tracker.js']
    fixed += [p.name for p in source.glob('*.jpg')]
    for name in fixed + ['Build/' + f for f in binaries]:
        if not (source / name).is_file():
            raise FileNotFoundError(source / name)
    with tempfile.TemporaryDirectory(dir=public.parent) as tmp:
        staging = Path(tmp)
        (staging / 'Build').mkdir()
        for name in binaries:
            dest = staging / 'Build' / (name + '.bin')
            payload = (source / 'Build' / name).read_bytes()
            dest.write_bytes(gzip.compress(payload, compresslevel=9, mtime=0))
        for name in fixed:
            shutil.copyfile(source / name, staging / name)
        (public / 'Build').mkdir(parents=True, exist_ok=True)
        for path in staging.rglob('*'):
            if path.is_file():
                path.replace(public / path.relative_to(staging))
    shutil.copyfile(public / 'House-01.pdf', public.parent / 'House-01.pdf')


if __name__ == '__main__':
    root = Path(__file__).resolve().parent
    refresh(root / 'WebGL', root / 'public')
