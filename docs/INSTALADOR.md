# Criar o instalador do Legislativo Timer

O instalador é gerado com **Inno Setup**. O script usa um **ícone** (`.ico`) para o instalador, atalhos e desinstalador.

## 1. Ícone (obrigatório para o instalador)

O script espera um arquivo **`assets\app.ico`** na raiz do repositório.

- Se você já tiver um ícone em `.ico`, coloque em **`assets\app.ico`**.
- Se tiver apenas **`assets\logo.png`**, converta para `.ico`:
  - [Convertio PNG → ICO](https://convertio.co/pt/png-ico/) (ou outro conversor)
  - Tamanhos úteis: 16x16, 32x32, 48x48 (um .ico pode conter vários tamanhos)
  - Salve como **`assets\app.ico`**

Sem `assets\app.ico`, a compilação do Inno Setup falhará ao tentar usar o ícone.

## 2. Instalar o Inno Setup

1. Baixe em: [https://jrsoftware.org/isdl.php](https://jrsoftware.org/isdl.php)
2. Instale (incluindo o compilador em linha de comando, padrão na instalação).
3. O compilador `iscc.exe` ficará em algo como:  
   `C:\Program Files (x86)\Inno Setup 6\ISCC.exe`

## 3. Publicar o aplicativo

Na raiz do repositório:

```bat
dotnet publish wpf\LegislativoTimer.Wpf\LegislativoTimer.Wpf.csproj -c Release
```

A saída estará em:  
`wpf\LegislativoTimer.Wpf\bin\Release\net8.0-windows\`

## 4. Compilar o instalador

Abra o prompt na pasta do instalador e rode:

```bat
cd installer
"C:\Program Files (x86)\Inno Setup 6\ISCC.exe" LegislativoTimer.iss
```

Ou use o **`build-installer.bat`** na raiz do repositório (ele publica e depois chama o Inno Setup).

O instalador será gerado em:  
**`release\LegislativoTimer-Setup-1.0.0.exe`**

## 5. Onde o ícone é usado

| Onde | Uso |
|------|-----|
| **SetupIconFile** | Ícone do arquivo `.exe` do instalador e da janela de instalação |
| **UninstallDisplayIcon** | Ícone do programa na lista “Adicionar ou remover programas” |
| **Icons** | Ícone dos atalhos (Menu Iniciar, área de trabalho, barra de tarefas) |

A versão exibida no instalador vem da diretiva `#define MyAppVersion` no arquivo **`installer\LegislativoTimer.iss`**. Ao lançar uma nova versão, altere também a versão no `.csproj` e no **`release\update.json`** (para o “Verificar atualizações”).

## 6. Resumo rápido

1. Colocar **`assets\app.ico`** (criar a partir de `logo.png` se necessário).
2. Instalar Inno Setup.
3. `dotnet publish ... -c Release`
4. Compilar o script: `iscc installer\LegislativoTimer.iss`
5. Usar **`release\LegislativoTimer-Setup-1.0.0.exe`** para distribuir.
