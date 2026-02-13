
import os

file_path = 'd:/PROJETOS/LegislativoTimer/src/app/cronometro_app.py'

with open(file_path, 'r', encoding='utf-8') as f:
    content = f.read()

# Replace hasattr checks
# Using getattr(self, 'app_page', None) is safer equivalent for checking existence if it wasn't set in __init__ (but it is). 
# However, checking if it is not None is better logic if we assume it exists.
# Replacement: `if not self.app_page:`
content = content.replace("if not hasattr(self, 'page'):", "if not getattr(self, 'app_page', None):")
content = content.replace("if hasattr(self, 'page'):", "if getattr(self, 'app_page', None):")

# Also check for other variants if any (grep showed 2 matches in Step 444, maybe more in Step 458?)
# Just in case spaces differ
content = content.replace("hasattr(self, 'page')", "getattr(self, 'app_page', None)")

with open(file_path, 'w', encoding='utf-8') as f:
    f.write(content)
print("Replaced hasattr(self, 'page') usage")
