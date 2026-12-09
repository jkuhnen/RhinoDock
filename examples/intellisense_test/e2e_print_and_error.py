"""Output/traceback fixture. A RuntimeError is intentional."""

print("RHINODOCK_STDOUT before intentional exception — Grüße 世界")
raise RuntimeError("RHINODOCK_EXPECTED_ERROR — traceback must reach Visual Studio")
