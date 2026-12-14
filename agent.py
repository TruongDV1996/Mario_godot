import os
import sys
import subprocess
from pathlib import Path
from google import genai
from google.genai import types

# ==========================================
# 1. CẤU HÌNH MẶC ĐỊNH
# ==========================================
from dotenv import load_dotenv
load_dotenv()
API_KEY = os.getenv("GEMINI_API_KEY")
MODEL = os.getenv("GEMINI_MODEL", "gemini-4-hydrogen")
THINKING_LEVEL = os.getenv("THINKING_LEVEL", "high")
WORKSPACE = Path(os.getenv("AGENT_WORKSPACE", ".")).resolve()

IGNORED_DIRS = {
    ".git",
    "node_modules",
    "__pycache__",
    ".venv",
    "venv",
    "dist",
    "build",
    ".next",
    ".idea",
    ".vscode",
}

MAX_FILE_CHARS = 25_000


def _safe_path(rel_path: str) -> Path:
    """Đảm bảo Agent chỉ được phép truy cập file bên trong thư mục dự án."""
    target = (WORKSPACE / rel_path).resolve()
    if not target.is_relative_to(WORKSPACE):
        raise ValueError(f"Từ chối truy cập đường dẫn ngoài workspace: {rel_path}")
    return target


# ==========================================
# 2. CÁC CÔNG CỤ (TOOLS) CHO CODING AGENT
# ==========================================
def list_files(directory: str = ".") -> str:
    """Liệt kê danh sách file mã nguồn trong thư mục dự án."""
    print(f"  [Tool] list_files({directory!r})")
    try:
        root = _safe_path(directory)
        if not root.exists():
            return f"Lỗi: Thư mục '{directory}' không tồn tại."

        results = []
        for current_root, dirs, files in os.walk(root):
            dirs[:] = sorted(d for d in dirs if d not in IGNORED_DIRS)
            for fname in sorted(files):
                fpath = Path(current_root) / fname
                results.append(str(fpath.relative_to(WORKSPACE)))
                if len(results) >= 300:
                    results.append("... (đã cắt bớt do vượt quá 300 file)")
                    return "\n".join(results)

        return "\n".join(results) if results else "(Thư mục trống)"
    except Exception as e:
        return f"Lỗi khi liệt kê file: {e}"


def search_text(query: str, directory: str = ".") -> str:
    """Tìm kiếm chuỗi ký tự (không phân biệt hoa thường) trong các file mã nguồn."""
    print(f"  [Tool] search_text({query!r}, {directory!r})")
    try:
        root = _safe_path(directory)
        needle = query.lower()
        matches = []

        for current_root, dirs, files in os.walk(root):
            dirs[:] = sorted(d for d in dirs if d not in IGNORED_DIRS)
            for fname in sorted(files):
                fpath = Path(current_root) / fname
                if fpath.stat().st_size > 500_000:
                    continue
                try:
                    lines = fpath.read_text(encoding="utf-8").splitlines()
                except (UnicodeDecodeError, OSError):
                    continue

                rel = fpath.relative_to(WORKSPACE)
                for line_no, line in enumerate(lines, start=1):
                    if needle in line.lower():
                        matches.append(f"{rel}:{line_no}: {line.strip()}")
                        if len(matches) >= 50:
                            matches.append("... (đã dừng ở 50 kết quả đầu tiên)")
                            return "\n".join(matches)

        return "\n".join(matches) if matches else f"Không tìm thấy '{query}'."
    except Exception as e:
        return f"Lỗi khi tìm kiếm: {e}"


def read_file(path: str, start_line: int = 1, end_line: int = 0) -> str:
    """Đọc nội dung file kèm số dòng. Đặt end_line=0 để đọc tới cuối file."""
    print(f"  [Tool] read_file({path!r}, {start_line}, {end_line})")
    try:
        target = _safe_path(path)
        if not target.is_file():
            return f"Lỗi: File '{path}' không tồn tại."

        lines = target.read_text(encoding="utf-8").splitlines()
        start_idx = max(0, start_line - 1)
        end_idx = len(lines) if end_line <= 0 else min(len(lines), end_line)

        numbered = [
            f"{i}: {line}"
            for i, line in enumerate(lines[start_idx:end_idx], start=start_idx + 1)
        ]
        output = "\n".join(numbered)
        if len(output) > MAX_FILE_CHARS:
            return (
                output[:MAX_FILE_CHARS]
                + f"\n... (cắt bớt do vượt {MAX_FILE_CHARS} ký tự; hãy dùng start_line và end_line để đọc từng phần)"
            )
        return output or "(File trống)"
    except UnicodeDecodeError:
        return f"Lỗi: '{path}' là file nhị phân, không thể đọc dạng văn bản."
    except Exception as e:
        return f"Lỗi khi đọc file: {e}"


def replace_in_file(path: str, old_text: str, new_text: str) -> str:
    """Thay thế chính xác một đoạn văn bản duy nhất trong file hiện có."""
    print(f"  [Tool] replace_in_file({path!r})")
    try:
        target = _safe_path(path)
        if not target.is_file():
            return f"Lỗi: File '{path}' không tồn tại."

        content = target.read_text(encoding="utf-8")
        count = content.count(old_text)
        if count == 0:
            return "Lỗi: Không tìm thấy chính xác đoạn old_text trong file."
        if count > 1:
            return (
                f"Lỗi: Đoạn old_text xuất hiện {count} lần. "
                "Hãy truyền thêm ngữ cảnh xung quanh để xác định đúng vị trí."
            )

        updated = content.replace(old_text, new_text, 1)
        target.write_text(updated, encoding="utf-8")
        return f"Đã cập nhật thành công file '{path}'."
    except Exception as e:
        return f"Lỗi khi sửa file: {e}"


def write_file(path: str, content: str) -> str:
    """Tạo file mới hoặc ghi đè toàn bộ nội dung file."""
    print(f"  [Tool] write_file({path!r})")
    try:
        target = _safe_path(path)
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_text(content, encoding="utf-8")
        return f"Đã ghi {len(content)} ký tự vào '{path}'."
    except Exception as e:
        return f"Lỗi khi ghi file: {e}"


def run_command(command: str) -> str:
    """Chạy lệnh terminal (pytest, npm test, linter...) sau khi người dùng xác nhận."""
    print(f"  [Tool] run_command({command!r})")
    confirm = input(f"\n[Xác nhận chạy lệnh trong {WORKSPACE}] {command} (y/N): ").strip().lower()
    if confirm != "y":
        return "Người dùng đã từ chối chạy lệnh."
    try:
        res = subprocess.run(
            command,
            shell=True,
            cwd=WORKSPACE,
            capture_output=True,
            text=True,
            timeout=120,
        )
        return (
            f"Exit code: {res.returncode}\n"
            f"STDOUT:\n{res.stdout[-4000:]}\n"
            f"STDERR:\n{res.stderr[-4000:]}"
        )
    except subprocess.TimeoutExpired:
        return "Lỗi: Lệnh chạy vượt quá giới hạn 120 giây."
    except Exception as e:
        return f"Lỗi khi chạy lệnh: {e}"


# ==========================================
# 3. KHỞI TẠO AGENT & VÒNG LẶP HỘI THOẠI
# ==========================================
SYSTEM_PROMPT = """Bạn là một AI Coding Agent làm việc trực tiếp trên mã nguồn của người dùng.
Quy tắc làm việc:
1. Luôn dùng list_files, search_text hoặc read_file để kiểm tra code thực tế trước khi trả lời hoặc chỉnh sửa.
2. Khi sửa file đã có, ưu tiên dùng replace_in_file để giữ nguyên cấu trúc; chỉ dùng write_file khi tạo file mới hoặc viết lại toàn bộ file nhỏ.
3. Sau khi sửa code, đề xuất và chạy lệnh test/lint bằng run_command để kiểm chứng nếu dự án có bộ test.
4. Trả lời ngắn gọn bằng tiếng Việt, nêu rõ các file đã đọc hoặc thay đổi."""


def create_chat(client: genai.Client):
    return client.chats.create(
        model=MODEL,
        config=types.GenerateContentConfig(
            system_instruction=SYSTEM_PROMPT,
            tools=[
                list_files,
                search_text,
                read_file,
                replace_in_file,
                write_file,
                run_command,
            ],
            automatic_function_calling=types.AutomaticFunctionCallingConfig(
                maximum_remote_calls=25
            ),
            thinking_config=types.ThinkingConfig(thinking_level=THINKING_LEVEL),
        ),
    )


def main():
    if not API_KEY:
        print("Lỗi: Chưa thiết lập biến môi trường GEMINI_API_KEY.")
        sys.exit(1)

    if not WORKSPACE.exists() or not WORKSPACE.is_dir():
        print(f"Lỗi: Thư mục workspace không hợp lệ: {WORKSPACE}")
        sys.exit(1)

    client = genai.Client(
        api_key=API_KEY,
        http_options=types.HttpOptions(timeout=900_000),
    )
    chat = create_chat(client)

    print("=" * 60)
    print(f"Coding Agent sẵn sàng")
    print(f"Model     : {MODEL} (thinking={THINKING_LEVEL})")
    print(f"Workspace : {WORKSPACE}")
    print("Lệnh nhanh: gõ 'clear' để tạo phiên mới, 'exit' để thoát.")
    print("=" * 60)

    while True:
        try:
            user_input = input("\nBạn: ").strip()
        except (EOFError, KeyboardInterrupt):
            print("\nĐã thoát.")
            break

        if not user_input:
            continue
        if user_input.lower() in {"exit", "quit"}:
            break
        if user_input.lower() == "clear":
            chat = create_chat(client)
            print("Đã làm mới ngữ cảnh hội thoại.")
            continue

        try:
            response = chat.send_message(user_input)
            print(f"\nAgent:\n{response.text or '(Không có nội dung văn bản trả về)'}")
        except KeyboardInterrupt:
            print("\nĐã hủy yêu cầu hiện tại.")
        except Exception as e:
            print(f"\n[Lỗi API]: {e}")


if __name__ == "__main__":
    main()
