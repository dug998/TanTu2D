#!/usr/bin/env python3
"""Công cụ sinh 12 file bố cục map lớp 1 từ CSV thiết kế và map_bo_cuc.json.

Cách dùng:
    python tools/v12/gen_map_bo_cuc.py [--map MAP_001] [--ra Assets/_MainProject/Resources/Maps] [--in]
"""

from __future__ import annotations

import argparse
import csv
import json
import math
import random
import re
import sys
import zlib
from collections import deque
from pathlib import Path

MAP_LOP_1 = [
    "MAP_001",
    "MAP_101",
    "MAP_002",
    "MAP_003",
    "MAP_005",
    "MAP_006",
    "MAP_102",
    "MAP_103",
    "MAP_104",
    "MAP_201",
    "MAP_903",
    "MAP_910",
]

SECT_MAPS = {"MAP_003", "MAP_005", "MAP_006"}
WALKABLE_CHARS = {".", "=", ":", "/", "H"}
SIZE_PX_RE = re.compile(r"(\d+)\s*[×xX]\s*(\d+)")
TILE_PX = 64


def read_csv_rows(path: Path) -> list[dict[str, str]]:
    with path.open("r", encoding="utf-8-sig", newline="") as f:
        return list(csv.DictReader(f))


def load_asset_sizes(asset_csv: Path) -> dict[str, tuple[int, int]]:
    """Đọc kích thước (số ô rộng, số ô cao) từ cột kich_thuoc trong asset_list.csv."""
    sizes: dict[str, tuple[int, int]] = {}
    for row in read_csv_rows(asset_csv):
        asset_id = (row.get("asset_id") or "").strip()
        if not asset_id:
            continue
        raw = (row.get("kich_thuoc") or "").strip()
        m = SIZE_PX_RE.search(raw)
        if m:
            w_px = int(m.group(1))
            h_px = int(m.group(2))
            w_cells = max(1, math.ceil(w_px / TILE_PX))
            h_cells = max(1, math.ceil(h_px / TILE_PX))
            sizes[asset_id] = (w_cells, h_cells)
    return sizes


def get_asset_size(
    asset_id: str,
    kind: str,
    asset_sizes: dict[str, tuple[int, int]],
) -> tuple[int, int]:
    if asset_id in asset_sizes:
        return asset_sizes[asset_id]
    fallback = {
        "CAO": (2, 3),
        "THAP": (1, 1),
        "BIMAT": (1, 1),
        "TIEN_CANH": (3, 2),
        "NEN_XA": (20, 6),
        "LANDMARK": (2, 2),
    }
    return fallback.get(kind, (1, 1))


def trace_line_4(x0: int, y0: int, x1: int, y1: int) -> list[tuple[int, int]]:
    """Vẽ đoạn thẳng 4 hướng liên thông giữa hai ô nguyên."""
    points = [(x0, y0)]
    x, y = x0, y0
    dx = abs(x1 - x0)
    dy = abs(y1 - y0)
    sx = 1 if x1 >= x0 else -1
    sy = 1 if y1 >= y0 else -1
    err = dx - dy
    while x != x1 or y != y1:
        e2 = 2 * err
        step_x = e2 > -dy and x != x1
        step_y = e2 < dx and y != y1
        if step_x and step_y:
            err -= dy
            x += sx
            points.append((x, y))
            err += dx
            y += sy
            points.append((x, y))
        elif step_x:
            err -= dy
            x += sx
            points.append((x, y))
        elif step_y:
            err += dx
            y += sy
            points.append((x, y))
    return points


def paint_rect(grid: list[list], w: int, h: int, rect: list[int], value) -> None:
    rx, ry, rw, rh = rect[0], rect[1], rect[2], rect[3]
    x0 = max(0, rx)
    y0 = max(0, ry)
    x1 = min(w, rx + rw)
    y1 = min(h, ry + rh)
    for yy in range(y0, y1):
        row = grid[yy]
        for xx in range(x0, x1):
            row[xx] = value


def collect_map_points(
    map_id: str,
    gates_rows: list[dict[str, str]],
    npc_rows: list[dict[str, str]],
    spawn_rows: list[dict[str, str]],
    boss_rows: list[dict[str, str]],
    quest_rows: list[dict[str, str]],
) -> dict[str, list[dict]]:
    gates: list[dict] = []
    for row in gates_rows:
        if row.get("map_a") == map_id:
            gates.append({
                "label": f"Cổng {row['gate_id']} (A)",
                "x": int(row["x_a"]),
                "y": int(row["y_a"]),
                "tang": None,
            })
        if row.get("map_b") == map_id:
            gates.append({
                "label": f"Cổng {row['gate_id']} (B)",
                "x": int(row["x_b"]),
                "y": int(row["y_b"]),
                "tang": None,
            })

    npcs: list[dict] = []
    for row in npc_rows:
        if row.get("map_id") == map_id:
            npcs.append({
                "label": f"NPC {row['npc_id']}",
                "x": int(row["x"]),
                "y": int(row["y"]),
                "tang": None,
            })

    spawns: list[dict] = []
    for row in spawn_rows:
        if row.get("map_id") == map_id:
            spawns.append({
                "label": f"Bãi {row['khu']} ({row['mob_id']})",
                "x": int(row["tam_x"]),
                "y": int(row["tam_y"]),
                "radius": int(row["ban_kinh"]),
                "tang": int(row["tang"]),
            })

    bosses: list[dict] = []
    for row in boss_rows:
        if row.get("map_id") == map_id:
            bx = int(row["x"])
            by = int(row["y"])
            if bx == 0 and by == 0:
                continue
            bosses.append({
                "label": f"Boss {row['boss_id']}#{row['stt']}",
                "x": bx,
                "y": by,
                "tang": None,
            })

    quests: list[dict] = []
    seen_q: set[tuple[str, int, int]] = set()
    for row in quest_rows:
        q_map = (row.get("map_id") or "").strip()
        if q_map != map_id and not (q_map == "SECT_HOME" and map_id in SECT_MAPS):
            continue
        sx = (row.get("x") or "").strip()
        sy = (row.get("y") or "").strip()
        if not sx or not sy:
            continue
        qx, qy = int(sx), int(sy)
        key = (row["quest_id"], qx, qy)
        if key in seen_q:
            continue
        seen_q.add(key)
        quests.append({
            "label": f"NV {row['quest_id']}#{row['stt']}",
            "x": qx,
            "y": qy,
            "tang": None,
        })

    return {
        "gates": gates,
        "npcs": npcs,
        "spawns": spawns,
        "bosses": bosses,
        "quests": quests,
    }


def collect_csv_roads(map_id: str, road_rows: list[dict[str, str]]) -> list[list[tuple[int, int]]]:
    grouped: dict[str, list[tuple[int, int, int]]] = {}
    for row in road_rows:
        if row.get("map_id") != map_id:
            continue
        did = row["duong_id"]
        order = int(row["thu_tu"])
        grouped.setdefault(did, []).append((order, int(row["x"]), int(row["y"])))
    roads: list[list[tuple[int, int]]] = []
    for did in sorted(grouped.keys()):
        pts = sorted(grouped[did], key=lambda item: item[0])
        roads.append([(p[1], p[2]) for p in pts])
    return roads


def apply_auto_cliffs(tiers: list[list[int]], cells: list[list[str]], w: int, h: int) -> None:
    """Bước 2: tạo vách cliff tự động ở phía tầng thấp (2 ô phía Nam, 1 ô các hướng khác)."""
    cliff_cells: set[tuple[int, int]] = set()
    for y in range(h):
        for x in range(w):
            if cells[y][x] in ("~", "v"):
                continue
            t = tiers[y][x]
            # Phía Bắc cao hơn -> mặt vách nhìn thấy cao 2 ô về phía Nam
            if y > 0 and tiers[y - 1][x] > t:
                cliff_cells.add((x, y))
                if y + 1 < h and tiers[y + 1][x] <= t and cells[y + 1][x] not in ("~", "v"):
                    cliff_cells.add((x, y + 1))
            # Các hướng còn lại -> 1 ô vách ở phía tầng thấp
            if y + 1 < h and tiers[y + 1][x] > t:
                cliff_cells.add((x, y))
            if x > 0 and tiers[y][x - 1] > t:
                cliff_cells.add((x, y))
            if x + 1 < w and tiers[y][x + 1] > t:
                cliff_cells.add((x, y))

    for cx, cy in cliff_cells:
        if cells[cy][cx] not in ("~", "v"):
            cells[cy][cx] = "#"


def paint_road_cell(cells: list[list[str]], x: int, y: int, road_cells: set[tuple[int, int]]) -> None:
    road_cells.add((x, y))
    cur = cells[y][x]
    if cur == ".":
        cells[y][x] = "="
    elif cur == "#":
        cells[y][x] = "/"
    elif cur in ("~", "v"):
        cells[y][x] = "H"


def apply_roads(
    tiers: list[list[int]],
    cells: list[list[str]],
    w: int,
    h: int,
    roads: list[list[tuple[int, int]]],
) -> set[tuple[int, int]]:
    """Bước 3: vẽ đường chính rộng 2 ô, tự cắt vách thành '/' và qua nước thành 'H'."""
    road_cells: set[tuple[int, int]] = set()
    for polyline in roads:
        if len(polyline) < 2:
            if len(polyline) == 1:
                px, py = polyline[0]
                if 0 <= px < w and 0 <= py < h:
                    paint_road_cell(cells, px, py, road_cells)
            continue

        for i in range(len(polyline) - 1):
            x0, y0 = polyline[i]
            x1, y1 = polyline[i + 1]
            dx = abs(x1 - x0)
            dy = abs(y1 - y0)
            horizontal = dx >= dy
            pts = trace_line_4(x0, y0, x1, y1)
            for px, py in pts:
                if not (0 <= px < w and 0 <= py < h):
                    continue
                center_tier = tiers[py][px]
                center_was_cliff = cells[py][px] == "#"
                paint_road_cell(cells, px, py, road_cells)

                # Chọn ô thứ 2 cùng tầng (hoặc cùng vách) để không tràn qua mép vách
                candidates = [(px, py + 1), (px, py - 1)] if horizontal else [(px + 1, py), (px - 1, py)]
                for sx, sy in candidates:
                    if not (0 <= sx < w and 0 <= sy < h):
                        continue
                    if tiers[sy][sx] == center_tier or (center_was_cliff and cells[sy][sx] == "#"):
                        paint_road_cell(cells, sx, sy, road_cells)
                        break
    return road_cells


def apply_objects_and_decor(
    map_id: str,
    tileset: str,
    cfg: dict,
    cells: list[list[str]],
    w: int,
    h: int,
    asset_sizes: dict[str, tuple[int, int]],
    points: dict[str, list[dict]],
    road_cells: set[tuple[int, int]],
) -> list[tuple[str, int, int, int, int, str]]:
    """Bước 5 & 6: đặt landmark, bí mật, nền xa, rải cây/bụi và tiền cảnh."""
    objects: list[tuple[str, int, int, int, int, str]] = []
    protected_exact: set[tuple[int, int]] = set()
    protected_near: set[tuple[int, int]] = set()

    for group_name in ("gates", "npcs", "spawns", "bosses", "quests"):
        for pt in points[group_name]:
            px, py = pt["x"], pt["y"]
            protected_exact.add((px, py))
            for dy in (-1, 0, 1):
                for dx in (-1, 0, 1):
                    protected_near.add((px + dx, py + dy))

    for item in cfg.get("bimat", []):
        bx, by = int(item[1]), int(item[2])
        protected_exact.add((bx, by))
        for dy in (-1, 0, 1):
            for dx in (-1, 0, 1):
                protected_near.add((bx + dx, by + dy))

    # Bước 5: Landmark, bí mật, nền xa
    for item in cfg.get("landmark", []):
        asset_id, ox, oy = str(item[0]), int(item[1]), int(item[2])
        ow, oh = get_asset_size(asset_id, "LANDMARK", asset_sizes)
        objects.append((asset_id, ox, oy, ow, oh, "LANDMARK"))
        if "CAU" in asset_id.upper():
            continue
        foot_h = 2 if oh >= 3 else 1
        x0 = ox - ow // 2
        x1 = x0 + ow
        y0 = oy - foot_h + 1
        y1 = oy + 1
        for yy in range(max(0, y0), min(h, y1)):
            for xx in range(max(0, x0), min(w, x1)):
                if (xx, yy) in protected_exact or (xx, yy) in road_cells:
                    continue
                if cells[yy][xx] in (".", ":"):
                    cells[yy][xx] = "x"

    for item in cfg.get("bimat", []):
        asset_id, ox, oy = str(item[0]), int(item[1]), int(item[2])
        ow, oh = get_asset_size(asset_id, "BIMAT", asset_sizes)
        objects.append((asset_id, ox, oy, ow, oh, "BIMAT"))

    for item in cfg.get("nen_xa", []):
        asset_id, ox, oy = str(item[0]), int(item[1]), int(item[2])
        ow, oh = get_asset_size(asset_id, "NEN_XA", asset_sizes)
        objects.append((asset_id, ox, oy, ow, oh, "NEN_XA"))

    # Bước 6: rải trang trí CAO và THAP xác định theo seed ổn định
    rng = random.Random(zlib.crc32(map_id.encode("utf-8")))
    mat_do_cao = float(cfg.get("mat_do_cao", 0.03))
    mat_do_thap = float(cfg.get("mat_do_thap", 0.08))
    spawns = points["spawns"]

    decor_coords: set[tuple[int, int]] = set()

    def is_in_spawn_circle(x: int, y: int) -> bool:
        for sp in spawns:
            dx = x - sp["x"]
            dy = y - sp["y"]
            if dx * dx + dy * dy <= sp["radius"] * sp["radius"]:
                return True
        return False

    def is_safe_for_cao(x: int, y: int) -> bool:
        if x <= 0 or x >= w - 1 or y <= 0 or y >= h - 1:
            return False
        if cells[y][x] != "." or (x, y) in protected_near or (x, y) in road_cells:
            return False
        if is_in_spawn_circle(x, y):
            return False
        # Không đặt thân cây sát vật cản/vách/lối nối để không bao giờ bịt lối đi
        for ny in range(y - 1, y + 2):
            for nx in range(x - 1, x + 2):
                if nx == x and ny == y:
                    continue
                if cells[ny][nx] not in (".", "=", ":"):
                    return False
        return True

    for y in range(h):
        for x in range(w):
            if cells[y][x] != "." or (x, y) in protected_near or (x, y) in road_cells:
                continue
            roll = rng.random()
            if roll < mat_do_cao and is_safe_for_cao(x, y):
                variant = rng.randint(1, 3)
                objects.append((f"DEC_{tileset}_CAO_{variant}", x, y, 2, 3, "CAO"))
                cells[y][x] = "x"
                decor_coords.add((x, y))
            elif roll < mat_do_cao + mat_do_thap:
                variant = rng.randint(1, 3)
                objects.append((f"DEC_{tileset}_THAP_{variant}", x, y, 1, 1, "THAP"))
                decor_coords.add((x, y))

    # Bổ sung THAP bảo đảm K6 (M4): không có khối 5x5 ô '.' nào trống vật THAP/CAO
    for y in range(0, h - 4):
        for x in range(0, w - 4):
            all_dot = True
            has_decor = False
            for yy in range(y, y + 5):
                for xx in range(x, x + 5):
                    if cells[yy][xx] != ".":
                        all_dot = False
                        break
                    if (xx, yy) in decor_coords:
                        has_decor = True
                if not all_dot:
                    break
            if all_dot and not has_decor:
                # Ưu tiên ô không nằm gần NPC/cổng/tâm bãi
                chosen: tuple[int, int] | None = None
                for yy in range(y + 2, y + 5):
                    for xx in range(x + 2, x + 5):
                        if (xx, yy) not in protected_near and (xx, yy) not in road_cells:
                            chosen = (xx, yy)
                            break
                    if chosen is not None:
                        break
                if chosen is None:
                    for yy in range(y, y + 5):
                        for xx in range(x, x + 5):
                            if (xx, yy) not in protected_exact:
                                chosen = (xx, yy)
                                break
                        if chosen is not None:
                            break
                if chosen is None:
                    chosen = (x + 2, y + 2)
                variant = rng.randint(1, 3)
                objects.append((f"DEC_{tileset}_THAP_{variant}", chosen[0], chosen[1], 1, 1, "THAP"))
                decor_coords.add(chosen)

    # Tiền cảnh 6 cái dọc mép Nam / Tây / Đông (trong khoảng 4–8)
    tc_positions = [
        (max(1, w // 4), h - 1),
        (max(2, w // 2), h - 1),
        (max(3, (3 * w) // 4), h - 1),
        (0, max(1, h // 3)),
        (w - 1, max(1, h // 3)),
        (w - 1, max(2, (2 * h) // 3)),
    ]
    for idx, (tx, ty) in enumerate(tc_positions):
        variant = (idx % 2) + 1
        objects.append((f"DEC_{tileset}_TIEN_CANH_{variant}", tx, ty, 3, 2, "TIEN_CANH"))

    return objects


def count_clusters(cells: list[list[str]], w: int, h: int, target: str) -> int:
    visited = [[False] * w for _ in range(h)]
    clusters = 0
    for y in range(h):
        for x in range(w):
            if cells[y][x] != target or visited[y][x]:
                continue
            clusters += 1
            queue = deque([(x, y)])
            visited[y][x] = True
            while queue:
                cx, cy = queue.popleft()
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    nx, ny = cx + dx, cy + dy
                    if 0 <= nx < w and 0 <= ny < h and not visited[ny][nx] and cells[ny][nx] == target:
                        visited[ny][nx] = True
                        queue.append((nx, ny))
    return clusters


def bfs_reachable(
    tiers: list[list[int]],
    cells: list[list[str]],
    w: int,
    h: int,
    start: tuple[int, int],
) -> set[tuple[int, int]]:
    sx, sy = start
    if not (0 <= sx < w and 0 <= sy < h) or cells[sy][sx] not in WALKABLE_CHARS:
        return set()
    visited = {(sx, sy)}
    queue = deque([(sx, sy)])
    while queue:
        cx, cy = queue.popleft()
        ct = tiers[cy][cx]
        cc = cells[cy][cx]
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nx, ny = cx + dx, cy + dy
            if not (0 <= nx < w and 0 <= ny < h) or (nx, ny) in visited:
                continue
            nc = cells[ny][nx]
            if nc not in WALKABLE_CHARS:
                continue
            nt = tiers[ny][nx]
            if nt != ct and cc not in ("/", "H") and nc not in ("/", "H"):
                continue
            visited.add((nx, ny))
            queue.append((nx, ny))
    return visited


def verify_map(
    map_id: str,
    map_row: dict[str, str],
    brief_row: dict[str, str],
    tiers: list[list[int]],
    cells: list[list[str]],
    objects: list[tuple[str, int, int, int, int, str]],
    points: dict[str, list[dict]],
) -> list[tuple[str, bool, str]]:
    """Chạy 8 mục kiểm K1–K8, trả về danh sách (mã, đạt, chi tiết)."""
    w = int(map_row["rong"])
    h = int(map_row["cao"])
    results: list[tuple[str, bool, str]] = []

    all_k1: list[dict] = []
    for key in ("gates", "npcs", "spawns", "bosses", "quests"):
        all_k1.extend(points[key])

    # K1: mọi điểm đi được và đúng tầng
    k1_errors: list[str] = []
    for pt in all_k1:
        px, py = pt["x"], pt["y"]
        if not (0 <= px < w and 0 <= py < h):
            k1_errors.append(f"{pt['label']} ({px},{py}) ngoài biên")
            continue
        c = cells[py][px]
        if c not in WALKABLE_CHARS:
            k1_errors.append(f"{pt['label']} ({px},{py}) trúng ô '{c}'")
        if pt["tang"] is not None and tiers[py][px] != pt["tang"]:
            k1_errors.append(f"{pt['label']} ({px},{py}) tầng {tiers[py][px]} != {pt['tang']}")
    results.append(("K1", len(k1_errors) == 0, "; ".join(k1_errors) if k1_errors else f"{len(all_k1)} điểm hợp lệ"))

    # K2: BFS từ cổng đầu tiên (hoặc NPC đầu, hoặc điểm K1 đầu) tới mọi điểm K1
    start_pt: dict | None = None
    if points["gates"]:
        start_pt = points["gates"][0]
    elif points["npcs"]:
        start_pt = points["npcs"][0]
    elif all_k1:
        start_pt = all_k1[0]

    if start_pt is None:
        results.append(("K2", True, "không có điểm cố định"))
    else:
        reached = bfs_reachable(tiers, cells, w, h, (start_pt["x"], start_pt["y"]))
        missing = [
            f"{pt['label']} ({pt['x']},{pt['y']})"
            for pt in all_k1
            if (pt["x"], pt["y"]) not in reached
        ]
        results.append((
            "K2",
            len(missing) == 0,
            f"không tới được: {', '.join(missing)}" if missing else f"thông {len(all_k1)}/{len(all_k1)} điểm từ {start_pt['label']}",
        ))

    # K3: không có hai ô đi được kề nhau khác tầng mà cả hai không phải '/'
    k3_bad: list[str] = []
    for y in range(h):
        for x in range(w):
            c = cells[y][x]
            if c not in WALKABLE_CHARS:
                continue
            t = tiers[y][x]
            for dx, dy in ((1, 0), (0, 1)):
                nx, ny = x + dx, y + dy
                if nx >= w or ny >= h:
                    continue
                nc = cells[ny][nx]
                if nc not in WALKABLE_CHARS:
                    continue
                if tiers[ny][nx] != t and c != "/" and nc != "/":
                    k3_bad.append(f"({x},{y}:t{t},'{c}')-({nx},{ny}:t{tiers[ny][nx]},'{nc}')")
                    if len(k3_bad) >= 5:
                        break
            if len(k3_bad) >= 5:
                break
        if len(k3_bad) >= 5:
            break
    results.append(("K3", len(k3_bad) == 0, "; ".join(k3_bad) if k3_bad else "không xuyên vách"))

    # K4: số tầng thật = so_tang; số cụm '/' >= so_loi_noi_tang
    so_tang_yc = int(brief_row["so_tang"])
    so_loi_noi_yc = int(brief_row["so_loi_noi_tang"] or "0")
    actual_tiers = len({tiers[y][x] for y in range(h) for x in range(w)})
    ramp_clusters = count_clusters(cells, w, h, "/")
    k4_ok = actual_tiers == so_tang_yc and ramp_clusters >= so_loi_noi_yc
    results.append((
        "K4",
        k4_ok,
        f"tầng {actual_tiers}/{so_tang_yc}, cụm '/' {ramp_clusters} (cần >= {so_loi_noi_yc})",
    ))

    # K5: >= 3 LANDMARK hoặc NEN_XA (MAP_903, MAP_910 cần >= 2)
    min_lm = 2 if map_id in ("MAP_903", "MAP_910") else 3
    lm_count = sum(1 for obj in objects if obj[5] in ("LANDMARK", "NEN_XA"))
    results.append(("K5", lm_count >= min_lm, f"{lm_count} landmark/nền xa (cần >= {min_lm})"))

    # K6: không có khối 5x5 ô '.' nào không chứa THAP/CAO
    decor_set = {(obj[1], obj[2]) for obj in objects if obj[5] in ("THAP", "CAO")}
    empty_5x5: tuple[int, int] | None = None
    for y in range(0, h - 4):
        for x in range(0, w - 4):
            all_dot = True
            has_dec = False
            for yy in range(y, y + 5):
                for xx in range(x, x + 5):
                    if cells[yy][xx] != ".":
                        all_dot = False
                        break
                    if (xx, yy) in decor_set:
                        has_dec = True
                if not all_dot:
                    break
            if all_dot and not has_dec:
                empty_5x5 = (x, y)
                break
        if empty_5x5 is not None:
            break
    results.append((
        "K6",
        empty_5x5 is None,
        f"khối 5x5 trống ở {empty_5x5}" if empty_5x5 is not None else "không có khối 5x5 trống",
    ))

    # K7: >= 70% ô trong vòng tròn mỗi bãi đi được
    k7_bad: list[str] = []
    for sp in points["spawns"]:
        cx, cy, r = sp["x"], sp["y"], sp["radius"]
        total = 0
        walkable = 0
        for yy in range(max(0, cy - r), min(h, cy + r + 1)):
            for xx in range(max(0, cx - r), min(w, cx + r + 1)):
                if (xx - cx) ** 2 + (yy - cy) ** 2 <= r * r:
                    total += 1
                    if cells[yy][xx] in WALKABLE_CHARS:
                        walkable += 1
        ratio = walkable / total if total > 0 else 0.0
        if ratio < 0.70:
            k7_bad.append(f"{sp['label']} {ratio * 100:.1f}%")
    results.append(("K7", len(k7_bad) == 0, "; ".join(k7_bad) if k7_bad else f"{len(points['spawns'])} bãi >= 70%"))

    # K8: map vùng (loai = BAI) có >= 1 BIMAT
    loai_map = (map_row.get("loai") or "").strip()
    bimat_count = sum(1 for obj in objects if obj[5] == "BIMAT")
    k8_ok = bimat_count >= 1 if loai_map == "BAI" else True
    results.append(("K8", k8_ok, f"{bimat_count} góc bí mật (loại {loai_map})"))

    return results


def serialize_map(
    map_id: str,
    w: int,
    h: int,
    tileset: str,
    tiers: list[list[int]],
    cells: list[list[str]],
    objects: list[tuple[str, int, int, int, int, str]],
) -> str:
    lines = [f"MAP {map_id} {w} {h} {tileset}", "TANG"]
    for y in range(h):
        lines.append("".join(str(t) for t in tiers[y]))
    lines.append("O")
    for y in range(h):
        lines.append("".join(cells[y]))
    for asset_id, ox, oy, ow, oh, kind in objects:
        lines.append(f"OBJ {asset_id} {ox} {oy} {ow} {oh} {kind}")
    return "\n".join(lines) + "\n"


def print_ascii_preview(map_id: str, cells: list[list[str]], w: int, h: int) -> None:
    step = 2 if w > 64 else 1
    print(f"--- Bản đồ ASCII {map_id} ({w}x{h}, bước {step}) ---")
    for y in range(0, h, step):
        print("".join(cells[y][x] for x in range(0, w, step)))


def generate_one(
    map_id: str,
    map_row: dict[str, str],
    brief_row: dict[str, str],
    cfg: dict,
    asset_sizes: dict[str, tuple[int, int]],
    road_rows: list[dict[str, str]],
    gates_rows: list[dict[str, str]],
    npc_rows: list[dict[str, str]],
    spawn_rows: list[dict[str, str]],
    boss_rows: list[dict[str, str]],
    quest_rows: list[dict[str, str]],
    out_dir: Path,
    print_ascii: bool,
) -> bool:
    w = int(map_row["rong"])
    h = int(map_row["cao"])
    tileset = map_row["tileset"].strip()

    # Bước 1: lưới tầng, nước, vực, vách tay, sân
    tiers = [[0] * w for _ in range(h)]
    cells = [["."] * w for _ in range(h)]
    for rect in cfg.get("tang", []):
        paint_rect(tiers, w, h, rect, int(rect[4]))
    for rect in cfg.get("nuoc", []):
        paint_rect(cells, w, h, rect, "~")
    for rect in cfg.get("vuc", []):
        paint_rect(cells, w, h, rect, "v")
    for rect in cfg.get("vach", []):
        paint_rect(cells, w, h, rect, "#")
    for rect in cfg.get("san", []):
        paint_rect(cells, w, h, rect, ":")

    # Bước 2: vách cliff tự động
    apply_auto_cliffs(tiers, cells, w, h)

    # Bước 3: đường chính từ CSV + JSON
    roads = collect_csv_roads(map_id, road_rows)
    for raw_line in cfg.get("duong", []):
        roads.append([(int(p[0]), int(p[1])) for p in raw_line])
    road_cells = apply_roads(tiers, cells, w, h, roads)

    # Bước 4: lối nối và cầu từ JSON
    for rect in cfg.get("loi_noi", []):
        paint_rect(cells, w, h, rect, "/")
    for rect in cfg.get("cau", []):
        paint_rect(cells, w, h, rect, "H")

    # Bước 5 & 6: vật thể và trang trí
    points = collect_map_points(map_id, gates_rows, npc_rows, spawn_rows, boss_rows, quest_rows)
    objects = apply_objects_and_decor(map_id, tileset, cfg, cells, w, h, asset_sizes, points, road_cells)

    # Ghi file đầu ra
    out_dir.mkdir(parents=True, exist_ok=True)
    out_path = out_dir / f"{map_id}.txt"
    out_path.write_text(serialize_map(map_id, w, h, tileset, tiers, cells, objects), encoding="utf-8")

    # Bước 7: kiểm K1–K8
    checks = verify_map(map_id, map_row, brief_row, tiers, cells, objects, points)
    all_ok = all(ok for _, ok, _ in checks)
    status = "OK" if all_ok else "LỖI"
    print(f"[{status}] {map_id} ({w}x{h}, {tileset}, {len(objects)} vật thể) -> {out_path}")
    for code, ok, detail in checks:
        mark = "OK " if ok else "LỖI"
        print(f"    {mark} {code}: {detail}")

    if print_ascii:
        print_ascii_preview(map_id, cells, w, h)

    return all_ok


def main() -> int:
    parser = argparse.ArgumentParser(description="Sinh bố cục ô cho 12 map lớp 1.")
    parser.add_argument("--map", dest="map_id", help="Chỉ sinh 1 map cụ thể (ví dụ MAP_001).")
    parser.add_argument(
        "--ra",
        dest="out_dir",
        default="Assets/_MainProject/Resources/Maps",
        help="Thư mục xuất file .txt (mặc định Assets/_MainProject/Resources/Maps).",
    )
    parser.add_argument("--in", dest="print_ascii", action="store_true", help="In bản đồ ASCII thu nhỏ.")
    args = parser.parse_args()

    repo_root = Path(__file__).resolve().parents[2]
    data_dir = repo_root / "docs" / "gdd" / "data"
    config_path = Path(__file__).resolve().parent / "map_bo_cuc.json"
    out_dir = Path(args.out_dir)
    if not out_dir.is_absolute():
        out_dir = repo_root / out_dir

    configs = json.loads(config_path.read_text(encoding="utf-8"))
    maps_by_id = {row["map_id"]: row for row in read_csv_rows(data_dir / "map.csv")}
    brief_by_id = {row["map_id"]: row for row in read_csv_rows(data_dir / "map_brief.csv")}
    road_rows = read_csv_rows(data_dir / "map_duong.csv")
    gates_rows = read_csv_rows(data_dir / "map_gate.csv")
    npc_rows = read_csv_rows(data_dir / "npc.csv")
    spawn_rows = read_csv_rows(data_dir / "spawn.csv")
    boss_rows = read_csv_rows(data_dir / "boss_dat.csv")
    quest_rows = read_csv_rows(data_dir / "quest_objective.csv")
    asset_sizes = load_asset_sizes(data_dir / "asset_list.csv")

    target_maps = [args.map_id] if args.map_id else list(MAP_LOP_1)
    has_error = False
    for map_id in target_maps:
        if map_id not in configs:
            print(f"[LỖI] Không thấy cấu hình '{map_id}' trong {config_path}")
            has_error = True
            continue
        if map_id not in maps_by_id or map_id not in brief_by_id:
            print(f"[LỖI] Thiếu '{map_id}' trong map.csv hoặc map_brief.csv")
            has_error = True
            continue
        ok = generate_one(
            map_id,
            maps_by_id[map_id],
            brief_by_id[map_id],
            configs[map_id],
            asset_sizes,
            road_rows,
            gates_rows,
            npc_rows,
            spawn_rows,
            boss_rows,
            quest_rows,
            out_dir,
            args.print_ascii,
        )
        if not ok:
            has_error = True

    print("TỔNG KẾT:", "ĐẠT TẤT CẢ" if not has_error else "CÓ LỖI CẦN SỬA")
    return 1 if has_error else 0


if __name__ == "__main__":
    sys.exit(main())
