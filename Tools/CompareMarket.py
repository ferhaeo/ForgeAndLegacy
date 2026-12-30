"""Compare matched -cadiaCheck -marketBench sets. The first pass (0) is warmup."""
import argparse
import csv
import math
from pathlib import Path
import re
from statistics import median

SITES = ("Forge", "Road", "Market", "Seller", "Evening", "Night")


def percentile(values, q):
    return sorted(values)[math.ceil(q * len(values)) - 1]


def read(folder):
    system = (folder / "market-system.txt").read_text(encoding="utf-8-sig")
    config = system.splitlines()[0].split(" GP / ")[1]
    memory = {name: int(mib) for name, mib in re.findall(r"(\w+) Unity allocated (\d+) MiB", system)}
    with (folder / "market-frames.csv").open(encoding="utf-8-sig") as f:
        timings = list(csv.DictReader(f))
    stats = {}
    for name in SITES:
        scene = [row for row in timings if row["scene"] == name]
        if [int(row["frame"]) for row in scene] != list(range(240)):
            raise ValueError(f"Incomplete run: {folder.name}/{name}")
        frame = [float(row["ms"]) for row in scene]
        camera = [float(row["camera_ms"]) for row in scene]
        stats[name] = (median(frame), percentile(frame, .95), percentile(frame, .99),
                       percentile(camera, .95), memory[name])
    return config, stats


def compare(root, old, new):
    runs = {v: [read(root / f"{v}-{n}") for n in range(4)] for v in (old, new)}
    configs = {c for batch in runs.values() for c, _ in batch}
    if len(configs) != 1:
        raise ValueError("Hardware, quality or resolution mismatch")
    print(configs.pop())
    print("scene version p50_ms p95_ms p99_ms camera_p95_ms allocated_MiB | p95_by_run_ms")
    for name in SITES:
        for v in (old, new):
            rows = [s[name] for _, s in runs[v][1:]]
            values = [median(m) for m in zip(*rows)]
            print(name, v, *(f"{x:.3f}" for x in values), "|", *(f"{r[1]:.3f}" for r in rows))
            if v == old:
                base = values[1]
            else:
                print(f"{name} P95 {(values[1]/base-1)*100:+.2f}%")


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("root", type=Path)
    parser.add_argument("--old", default="73")
    parser.add_argument("--new", default="74")
    args = parser.parse_args()
    compare(args.root, args.old, args.new)
