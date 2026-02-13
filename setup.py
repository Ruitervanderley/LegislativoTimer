#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Setup script para LegislativoTimer
"""

from setuptools import setup, find_packages
import os

# Lê o README para a descrição longa
def read_readme():
    with open("README.md", "r", encoding="utf-8") as fh:
        return fh.read()

# Lê os requisitos
def read_requirements():
    with open("requirements.txt", "r", encoding="utf-8") as fh:
        return [line.strip() for line in fh if line.strip() and not line.startswith("#")]

setup(
    name="legislativo-timer",
    version="1.0.0",
    author="Desenvolvedor",
    author_email="dev@legislativotimer.com",
    description="Cronômetro profissional para uso legislativo",
    long_description=read_readme(),
    long_description_content_type="text/markdown",
    url="https://github.com/Ruitervanderley/pomodoro-timer-app",
    packages=find_packages(where="src"),
    package_dir={"": "src"},
    classifiers=[
        "Development Status :: 5 - Production/Stable",
        "Intended Audience :: Legal Industry",
        "License :: Other/Proprietary License",
        "Operating System :: OS Independent",
        "Programming Language :: Python :: 3",
        "Programming Language :: Python :: 3.8",
        "Programming Language :: Python :: 3.9",
        "Programming Language :: Python :: 3.10",
        "Programming Language :: Python :: 3.11",
        "Programming Language :: Python :: 3.12",
        "Topic :: Office/Business",
        "Topic :: Utilities",
    ],
    python_requires=">=3.8",
    install_requires=read_requirements(),
    extras_require={
        "dev": [
            "pytest>=7.0.0",
            "black>=23.0.0",
            "flake8>=6.0.0",
            "mypy>=1.0.0",
        ],
        "win": [
            "pywin32>=306",
        ],
    },
    entry_points={
        "console_scripts": [
            "legislativo-timer=main:main",
        ],
    },
    include_package_data=True,
    package_data={
        "": ["*.txt", "*.md", "*.ini", "*.json", "*.yaml", "*.yml"],
    },
    zip_safe=False,
)
