#!/usr/bin/env python3
"""Generate a static contributor map from the checked-out Git history."""

from __future__ import annotations

import hashlib
import json
import re
import subprocess
import sys
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
OUTPUT = ROOT / "site/AntDesign.Docs/wwwroot/data/contributors.json"
MAX_CONTRIBUTORS_PER_FILE = 53
GITHUB_NOREPLY = re.compile(r"^(?:\d+\+)?([^@]+)@users\.noreply\.github\.com$", re.I)


def main() -> int:
    tracked = subprocess.run(
        ["git", "-C", str(ROOT), "ls-files", "-z", "--", "docs", "site/AntDesign.Docs/Demos"],
        check=True,
        capture_output=True,
    ).stdout.decode("utf-8", errors="replace").split("\0")
    eligible = {
        path for path in tracked
        if path and Path(path).suffix.lower() in {".md", ".razor"}
    }

    history = subprocess.run(
        [
            "git", "-C", str(ROOT), "log", "--all", "--no-renames",
            "--format=%x1e%aN%x00%aE", "--name-only", "--", "docs",
            "site/AntDesign.Docs/Demos",
        ],
        check=True,
        capture_output=True,
    ).stdout.decode("utf-8", errors="replace")

    result: dict[str, list[dict[str, str | None]]] = {}
    author: tuple[str, str] | None = None
    seen: dict[str, set[str]] = {}
    for line in history.split("\n"):
        if line.startswith("\x1e"):
            name, _, email = line[1:].partition("\x00")
            author = (name.strip(), email.strip().lower())
            continue
        path = line.strip()
        if not author or path not in eligible:
            continue

        name, email = author
        match = GITHUB_NOREPLY.match(email)
        if match:
            username = match.group(1)
            key = f"github:{username.lower()}"
            avatar_url = f"https://github.com/{username}.png?size=80"
            profile_url = f"https://github.com/{username}"
        else:
            key = f"email:{email}" if email else f"name:{name.lower()}"
            digest = hashlib.md5(email.encode("utf-8")).hexdigest()
            avatar_url = f"https://www.gravatar.com/avatar/{digest}?d=identicon&s=80"
            profile_url = None
            username = name

        keys = seen.setdefault(path, set())
        if key in keys:
            continue
        if len(result.get(path, ())) >= MAX_CONTRIBUTORS_PER_FILE:
            continue
        keys.add(key)
        result.setdefault(path, []).append(
            {"username": username, "url": avatar_url, "profileUrl": profile_url}
        )

    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    OUTPUT.write_text(json.dumps(result, ensure_ascii=False, separators=(",", ":")) + "\n", encoding="utf-8")
    print(f"Generated contributors for {len(result)} files at {OUTPUT.relative_to(ROOT)}")
    return 0


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except subprocess.CalledProcessError as error:
        print(f"Failed to generate contributor data: {error}", file=sys.stderr)
        raise SystemExit(1)
