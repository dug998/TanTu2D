#!/usr/bin/env bash
# Claude Code giao một việc cho Codex (OpenAI, tài khoản ChatGPT Plus của khách) qua `codex exec`, kèm luật dự án.
# Dùng: tools/codex/giao_viec.sh <file_de_bai.md> [sandbox=workspace-write]
#   sandbox: workspace-write (sửa file trong repo, chạy lệnh trong sandbox) | read-only (chỉ đọc)
# Luật chung ở tools/gemini/LUAT.md; Codex khác Gemini ở chỗ ĐƯỢC chạy build/test (xem phần thêm bên dưới).
# Log: tools/codex/log/<giờ>_<đề bài>.txt (không lên git)
set -euo pipefail
cd "$(dirname "$0")/../.."
de_bai="${1:?Thiếu file đề bài}"
sandbox="${2:-workspace-write}"
mkdir -p tools/codex/log
log="tools/codex/log/$(date +%Y%m%d_%H%M%S)_$(basename "$de_bai" .md).txt"
prompt="$(cat tools/gemini/LUAT.md)

# Riêng Codex (thay cho luật 'không dùng terminal' ở trên)
- Được chạy build/test để tự kiểm: \`D:\\dotnet8\\dotnet.exe build server/Game.Server\`, \`D:\\dotnet8\\dotnet.exe test server/Game.Tests\`, \`python tools/...\` (đặt PYTHONUTF8=1).
- Vẫn không: git, cài phần mềm, mở Unity, sửa file ngoài việc được giao.
- Báo cáo cuối ghi rõ lệnh build/test đã chạy và kết quả.

# Việc được giao
$(cat "$de_bai")"
codex exec --sandbox "$sandbox" --skip-git-repo-check -C "$PWD" "$prompt" 2>&1 | tee "$log"
echo "== log: $log"
