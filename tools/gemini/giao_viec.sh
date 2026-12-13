#!/usr/bin/env bash
# Claude Code giao một việc cho Gemini qua Antigravity CLI (agy), kèm luật dự án.
# Dùng: tools/gemini/giao_viec.sh <file_de_bai.md> [model] [mode]
#   model mặc định gemini-4-neon-high; mode: accept-edits (sửa file) | plan (chỉ đọc)
# Log: tools/gemini/log/<giờ>.txt (không lên git)
set -euo pipefail
cd "$(dirname "$0")/../.."
de_bai="${1:?Thiếu file đề bài}"
model="${2:-gemini-4-neon-high}"
mode="${3:-accept-edits}"
mkdir -p tools/gemini/log
log="tools/gemini/log/$(date +%Y%m%d_%H%M%S)_$(basename "$de_bai" .md).txt"
prompt="$(cat tools/gemini/LUAT.md)

# Việc được giao
$(cat "$de_bai")"
agy -p "$prompt" --model "$model" --mode "$mode" --add-dir "$PWD" --print-timeout 1800s 2>&1 | tee "$log"
echo "== log: $log"
