# Unity WebGL 本地预览（支持 .br / .gz Content-Encoding）
# 用法: python serve_webgl.py [Build目录]
# 例:   python serve_webgl.py Build/WebGL
# 然后浏览器打开 http://127.0.0.1:8080

import mimetypes
import os
import sys
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer

ROOT = os.path.abspath(sys.argv[1] if len(sys.argv) > 1 else ".")
PORT = int(sys.argv[2]) if len(sys.argv) > 2 else 8080


class WebGLHandler(SimpleHTTPRequestHandler):
    def __init__(self, *args, **kwargs):
        super().__init__(*args, directory=ROOT, **kwargs)

    def end_headers(self):
        path = self.translate_path(self.path)
        if path.endswith(".br"):
            self.send_header("Content-Encoding", "br")
            if path.endswith(".js.br"):
                self.send_header("Content-Type", "application/javascript")
            elif path.endswith(".wasm.br"):
                self.send_header("Content-Type", "application/wasm")
            elif path.endswith(".data.br"):
                self.send_header("Content-Type", "application/octet-stream")
        elif path.endswith(".gz"):
            self.send_header("Content-Encoding", "gzip")
            if path.endswith(".js.gz"):
                self.send_header("Content-Type", "application/javascript")
            elif path.endswith(".wasm.gz"):
                self.send_header("Content-Type", "application/wasm")
        self.send_header("Cache-Control", "no-cache")
        super().end_headers()

    def guess_type(self, path):
        if path.endswith(".wasm") or path.endswith(".wasm.br") or path.endswith(".wasm.gz"):
            return "application/wasm"
        if path.endswith(".data") or path.endswith(".data.br") or path.endswith(".data.gz"):
            return "application/octet-stream"
        return super().guess_type(path)


if __name__ == "__main__":
    mimetypes.add_type("application/wasm", ".wasm")
    print(f"Serving {ROOT}")
    print(f"Open http://127.0.0.1:{PORT}/")
    ThreadingHTTPServer(("127.0.0.1", PORT), WebGLHandler).serve_forever()
