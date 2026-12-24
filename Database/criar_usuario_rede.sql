-- Execute no PC servidor, no MySQL Workbench, conectado como root.
--
-- Antes de executar:
--   1. Troque 192.168.0.% pela faixa de IP da sua rede.
--   2. Troque COLOQUE_UMA_SENHA_FORTE por uma senha nova.
--      Não salve a senha neste arquivo: ele vai para o GitHub.

-- Acesso a partir das outras máquinas da rede
CREATE USER 'emprestimo_rede'@'192.168.0.%' IDENTIFIED BY 'COLOQUE_UMA_SENHA_FORTE';
GRANT ALL PRIVILEGES ON emprestimosbd.* TO 'emprestimo_rede'@'192.168.0.%';

-- Acesso a partir do próprio servidor
CREATE USER 'emprestimo_rede'@'localhost' IDENTIFIED BY 'COLOQUE_UMA_SENHA_FORTE';
GRANT ALL PRIVILEGES ON emprestimosbd.* TO 'emprestimo_rede'@'localhost';
