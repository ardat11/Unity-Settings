"""Restore only the upstream code, keeping Settings translations and prefabs."""
import hashlib
import io
from pathlib import Path
import sys
import tarfile
from urllib.request import urlopen

REVISION = "4755dcd9f4be64ef328b892e03712ccc485066c4"
SHA256 = "6f16e15bd30bfc1d176eac86bb035c7a0df5c45fd9ffed31c49192ef4e1476cf"
URL = f"https://raw.githubusercontent.com/ardat11/Unity-Localization/{REVISION}/Package/ardat11_LocalizationPackage.unitypackage"
ROOT = Path(__file__).resolve().parents[1] / "Assets/ardat11_Settings/ardat11_Localization"


def restore(data):
    if hashlib.sha256(data).hexdigest() != SHA256:
        raise ValueError("Unexpected Unity-Localization package version")
    with tarfile.open(fileobj=io.BytesIO(data), mode="r:gz") as package:
        for member in package:
            if not member.name.endswith("/pathname"):
                continue
            path = Path(package.extractfile(member).read().decode()).relative_to("Assets/ardat11_Localization")
            if not path.parts or path.parts[0] not in ("Editor", "Scripts"):
                continue
            guid = member.name.split("/")[0]
            target = ROOT / path
            if path.suffix:
                target.parent.mkdir(parents=True, exist_ok=True)
                target.write_bytes(package.extractfile(guid + "/asset").read())
            else:
                target.mkdir(parents=True, exist_ok=True)
            Path(str(target) + ".meta").write_bytes(package.extractfile(guid + "/asset.meta").read())


if __name__ == "__main__":
    if len(sys.argv) > 1:
        restore(Path(sys.argv[1]).read_bytes())
    else:
        with urlopen(URL, timeout=30) as response:
            restore(response.read())
