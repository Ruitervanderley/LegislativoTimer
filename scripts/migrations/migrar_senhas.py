"""
Script de migração para adicionar hash de senhas ao banco de dados existente.
Execute este script UMA VEZ para migrar senhas existentes.
"""
import sqlite3
import bcrypt
from src.utils.config import DATABASE_PATH

def migrar_senhas():
    """Migra todas as senhas em texto plano para bcrypt hash."""
    conn = sqlite3.connect(DATABASE_PATH)
    cursor = conn.cursor()
    
    # Busca todos os usuários
    cursor.execute("SELECT id, senha FROM usuarios")
    usuarios = cursor.fetchall()
    
    print(f"Migrando {len(usuarios)} usuários...")
    
    for usuario_id, senha_texto in usuarios:
        # Verifica se já está em hash (bcrypt hashes começam com $2b$)
        if senha_texto and not senha_texto.startswith('$2b$'):
            # Gera hash da senha
            senha_hash = bcrypt.hashpw(senha_texto.encode('utf-8'), bcrypt.gensalt())
            
            # Atualiza no banco
            cursor.execute(
                "UPDATE usuarios SET senha = ? WHERE id = ?",
                (senha_hash.decode('utf-8'), usuario_id)
            )
            print(f"✓ Usuário ID {usuario_id} migrado")
        else:
            print(f"- Usuário ID {usuario_id} já possui hash")
    
    conn.commit()
    conn.close()
    print("\n✅ Migração concluída!")

if __name__ == "__main__":
    resposta = input("ATENÇÃO: Este script irá modificar todas as senhas no banco de dados.\nDeseja continuar? (sim/não): ")
    if resposta.lower() == 'sim':
        migrar_senhas()
    else:
        print("Migração cancelada.")
