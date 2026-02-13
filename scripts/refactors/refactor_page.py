
import os

file_path = 'd:/PROJETOS/LegislativoTimer/src/app/cronometro_app.py'

with open(file_path, 'r', encoding='utf-8') as f:
    content = f.read()

# Replace initialization
content = content.replace('self.page = page', 'self.app_page = page')

# Replace all other usages (simple replace is safe enough given the context)
content = content.replace('self.page', 'self.app_page')

with open(file_path, 'w', encoding='utf-8') as f:
    f.write(content)
print("Replaced self.page with self.app_page")
