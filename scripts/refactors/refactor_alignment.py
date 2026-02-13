
import os
import re

file_path = 'd:/PROJETOS/LegislativoTimer/src/app/cronometro_app.py'

with open(file_path, 'r', encoding='utf-8') as f:
    content = f.read()

# Define replacements
replacements = {
    'ft.alignment.center_left': 'ft.Alignment.CENTER_LEFT',
    'ft.alignment.center_right': 'ft.Alignment.CENTER_RIGHT',
    'ft.alignment.center': 'ft.Alignment.CENTER',
    'ft.alignment.top_center': 'ft.Alignment.TOP_CENTER',
    'ft.alignment.bottom_center': 'ft.Alignment.BOTTOM_CENTER',
    'ft.alignment.top_left': 'ft.Alignment.TOP_LEFT',
    'ft.alignment.top_right': 'ft.Alignment.TOP_RIGHT',
    'ft.alignment.bottom_left': 'ft.Alignment.BOTTOM_LEFT',
    'ft.alignment.bottom_right': 'ft.Alignment.BOTTOM_RIGHT',
}

for old, new in replacements.items():
    content = content.replace(old, new)

with open(file_path, 'w', encoding='utf-8') as f:
    f.write(content)
print("Replaced ft.alignment usages")
