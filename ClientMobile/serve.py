"""Serve the customer site on the LAN and forward its requests to ViVu.Api."""

import argparse
import http.client
import json
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
import re
from urllib.parse import urlsplit

ROOT = Path(__file__).resolve().parent
API_PORT = 59948
MAX_BODY = 64 * 1024
CUSTOMER_ROUTES = {
    "GET": {"/api/loaixe", "/api/xe/search", "/api/donthue/cuatoi"},
    "POST": {"/api/auth/login", "/api/auth/register", "/api/donthue"},
    "PUT": set(),
}
VEHICLE_IMAGE = re.compile(r"/images/xe/[\w.-]+\.(?:jpe?g|png|webp|gif)", re.IGNORECASE)
ORDER_STATUS = re.compile(r"/api/donthue/[0-9]+/trangthai")


class CustomerHandler(SimpleHTTPRequestHandler):
    def __init__(self, *args, **kwargs):
        super().__init__(*args, directory=str(ROOT), **kwargs)

    def list_directory(self, path):
        self.send_error(404)

    def do_GET(self):
        self.dispatch()

    def do_HEAD(self):
        self.dispatch()

    def do_POST(self):
        self.dispatch()

    def do_PUT(self):
        self.dispatch()

    def dispatch(self):
        path = urlsplit(self.path).path
        if path == "/vivu-config.js" and self.command in ("GET", "HEAD"):
            script = b'window.VIVU_USE_SAME_ORIGIN = true;'
            self.send_bytes(200, script, "application/javascript")
            return
        method = "GET" if self.command == "HEAD" else self.command
        if (path in CUSTOMER_ROUTES[method]
                or (method == "GET" and VEHICLE_IMAGE.fullmatch(path))
                or (method == "PUT" and ORDER_STATUS.fullmatch(path))):
            self.forward()
        elif method == "GET" and (path in ("/", "/index.html", "/login.html", "/don-cua-toi.html")
                                  or re.fullmatch(r"/(?:assets|js)/[\w.-]+", path)):
            if self.command == "HEAD":
                super().do_HEAD()
            else:
                super().do_GET()
        else:
            self.send_json_error(404, "Địa chỉ không tồn tại.")

    def send_bytes(self, status, body, content_type):
        self.send_response(status)
        self.send_header("Content-Type", content_type)
        self.send_header("Content-Length", str(len(body)))
        self.send_header("Cache-Control", "no-store")
        self.send_header("X-Content-Type-Options", "nosniff")
        self.end_headers()
        if self.command != "HEAD":
            self.wfile.write(body)

    def send_json_error(self, status, message):
        data = json.dumps({"Code": status, "Message": message}, ensure_ascii=False).encode("utf-8")
        self.send_bytes(status, data, "application/json; charset=utf-8")

    def forward(self):
        try:
            length = int(self.headers.get("Content-Length", "0"))
        except ValueError:
            self.send_json_error(400, "Dữ liệu gửi đi không hợp lệ.")
            return
        if not 0 <= length <= MAX_BODY or "Transfer-Encoding" in self.headers:
            self.send_json_error(413, "Dữ liệu gửi đi quá lớn hoặc không được hỗ trợ.")
            return

        headers = {key: self.headers[key] for key in ("Authorization", "Content-Type", "Accept")
                   if key in self.headers}
        connection = http.client.HTTPConnection("localhost", API_PORT, timeout=8)
        try:
            body = self.rfile.read(length) if length else None
            connection.request(self.command, self.path, body=body, headers=headers)
            response = connection.getresponse()
            content_type = response.getheader("Content-Type", "application/octet-stream")
            data = response.read()
        except (OSError, http.client.HTTPException):
            self.send_json_error(503, "ViVu.Api chưa phản hồi. Hãy chạy ViVu.Api trong Visual Studio rồi thử lại.")
        else:
            self.send_bytes(response.status, data, content_type)
        finally:
            connection.close()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--port", type=int, default=3000)
    args = parser.parse_args()
    with ThreadingHTTPServer(("0.0.0.0", args.port), CustomerHandler) as server:
        print(f"ViVu: http://localhost:{args.port}", flush=True)
        print(f"Galaxy A20 cùng Wi-Fi: http://<IPv4-Wi-Fi-của-laptop>:{args.port}", flush=True)
        server.serve_forever()
