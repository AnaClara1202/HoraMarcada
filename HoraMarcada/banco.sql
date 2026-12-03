CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
);

START TRANSACTION;
IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261029225305_AtualizacaoBanco')
BEGIN
    CREATE TABLE `Agendamentos` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `NomeCliente` longtext NOT NULL,
        `DataHora` datetime(6) NOT NULL,
        PRIMARY KEY (`Id`)
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261029225305_AtualizacaoBanco')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261029225305_AtualizacaoBanco', '10.0.14');
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261109212423_CriacaoInicial')
BEGIN
    CREATE TABLE `Contatos` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `TelefoneFixo` longtext NOT NULL,
        `Whatsapp` longtext NOT NULL,
        `Celular` longtext NOT NULL,
        `Comercial` longtext NOT NULL,
        PRIMARY KEY (`Id`)
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261109212423_CriacaoInicial')
BEGIN
    CREATE TABLE `Filiados` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `Nome` longtext NOT NULL,
        `Sobrenome` longtext NOT NULL,
        `DataNascimento` datetime(6) NOT NULL,
        `CPF` longtext NOT NULL,
        `Responsavel` longtext NOT NULL,
        PRIMARY KEY (`Id`)
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261109212423_CriacaoInicial')
BEGIN
    CREATE TABLE `Pessoas` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `Nome` longtext NOT NULL,
        `Sobrenome` longtext NOT NULL,
        `CPF` longtext NOT NULL,
        `DataNascimento` datetime(6) NOT NULL,
        PRIMARY KEY (`Id`)
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261109212423_CriacaoInicial')
BEGIN
    CREATE TABLE `Usuarios` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `Email` longtext NOT NULL,
        `Senha` longtext NOT NULL,
        `DataCriacao` int NOT NULL,
        `Status` longtext NOT NULL,
        PRIMARY KEY (`Id`)
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261109212423_CriacaoInicial')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261109212423_CriacaoInicial', '10.0.14');
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261125223349_RelacionaPessoaUsuario')
BEGIN
    ALTER TABLE `Pessoas` ADD `UsuarioId` int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261125223349_RelacionaPessoaUsuario')
BEGIN
    CREATE UNIQUE INDEX `IX_Pessoas_UsuarioId` ON `Pessoas` (`UsuarioId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261125223349_RelacionaPessoaUsuario')
BEGIN
    ALTER TABLE `Pessoas` ADD CONSTRAINT `FK_Pessoas_Usuarios_UsuarioId` FOREIGN KEY (`UsuarioId`) REFERENCES `Usuarios` (`Id`) ON DELETE CASCADE;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261125223349_RelacionaPessoaUsuario')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261125223349_RelacionaPessoaUsuario', '10.0.14');
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Usuarios` MODIFY `Status` varchar(30) NOT NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Usuarios` MODIFY `Senha` varchar(255) NOT NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Usuarios` MODIFY `Email` varchar(150) NOT NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Usuarios` MODIFY `DataCriacao` datetime(6) NOT NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Pessoas` MODIFY `Sobrenome` varchar(150) NOT NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Pessoas` MODIFY `Nome` varchar(100) NOT NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Pessoas` MODIFY `CPF` varchar(14) NOT NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Filiados` MODIFY `Sobrenome` varchar(150) NOT NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Filiados` MODIFY `Responsavel` varchar(150) NOT NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Filiados` MODIFY `Nome` varchar(100) NOT NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Filiados` MODIFY `CPF` varchar(14) NOT NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Filiados` ADD `PessoaId` int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Contatos` MODIFY `Whatsapp` varchar(20) NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Contatos` MODIFY `TelefoneFixo` varchar(20) NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Contatos` MODIFY `Comercial` varchar(20) NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Contatos` MODIFY `Celular` varchar(20) NOT NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Contatos` ADD `PessoaId` int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Agendamentos` MODIFY `NomeCliente` varchar(150) NOT NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Agendamentos` ADD `Ativo` tinyint(1) NOT NULL DEFAULT FALSE;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Agendamentos` ADD `Avaliacao` int NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Agendamentos` ADD `Local` varchar(150) NOT NULL DEFAULT '';
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Agendamentos` ADD `PessoaId` int NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Agendamentos` ADD `Profissional` varchar(150) NOT NULL DEFAULT '';
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Agendamentos` ADD `TaxaCancelamento` decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Agendamentos` ADD `TaxaReservaPercentual` decimal(5,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Agendamentos` ADD `TipoServico` varchar(150) NOT NULL DEFAULT '';
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Agendamentos` ADD `ValorServico` decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    CREATE UNIQUE INDEX `IX_Usuarios_Email` ON `Usuarios` (`Email`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    CREATE UNIQUE INDEX `IX_Pessoas_CPF` ON `Pessoas` (`CPF`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    CREATE UNIQUE INDEX `IX_Filiados_CPF` ON `Filiados` (`CPF`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    CREATE INDEX `IX_Filiados_PessoaId` ON `Filiados` (`PessoaId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    CREATE INDEX `IX_Contatos_PessoaId` ON `Contatos` (`PessoaId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    CREATE INDEX `IX_Agendamentos_PessoaId` ON `Agendamentos` (`PessoaId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Agendamentos` ADD CONSTRAINT `FK_Agendamentos_Pessoas_PessoaId` FOREIGN KEY (`PessoaId`) REFERENCES `Pessoas` (`Id`) ON DELETE SET NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Contatos` ADD CONSTRAINT `FK_Contatos_Pessoas_PessoaId` FOREIGN KEY (`PessoaId`) REFERENCES `Pessoas` (`Id`) ON DELETE CASCADE;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    ALTER TABLE `Filiados` ADD CONSTRAINT `FK_Filiados_Pessoas_PessoaId` FOREIGN KEY (`PessoaId`) REFERENCES `Pessoas` (`Id`) ON DELETE CASCADE;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130204808_Fase1e2ModelagemESeguranca')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261130204808_Fase1e2ModelagemESeguranca', '10.0.14');
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130224850_AtualizaEstrutura')
BEGIN
    CREATE TABLE `Enderecos` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `Cep` varchar(9) NOT NULL,
        `Logradouro` varchar(150) NOT NULL,
        `Numero` varchar(10) NOT NULL,
        `Complemento` varchar(60) NULL,
        `Bairro` varchar(80) NOT NULL,
        `Cidade` varchar(80) NOT NULL,
        `Uf` varchar(2) NOT NULL,
        PRIMARY KEY (`Id`)
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130224850_AtualizaEstrutura')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261130224850_AtualizaEstrutura', '10.0.14');
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130234950_AdicionaAtivoEFiliadoIdAgendamento')
BEGIN
    ALTER TABLE `Agendamentos` ADD `FiliadoId` int NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130234950_AdicionaAtivoEFiliadoIdAgendamento')
BEGIN
    CREATE INDEX `IX_Agendamentos_FiliadoId` ON `Agendamentos` (`FiliadoId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130234950_AdicionaAtivoEFiliadoIdAgendamento')
BEGIN
    ALTER TABLE `Agendamentos` ADD CONSTRAINT `FK_Agendamentos_Filiados_FiliadoId` FOREIGN KEY (`FiliadoId`) REFERENCES `Filiados` (`Id`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261130234950_AdicionaAtivoEFiliadoIdAgendamento')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261130234950_AdicionaAtivoEFiliadoIdAgendamento', '10.0.14');
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201184037_RegrasAgendamento')
BEGIN
    ALTER TABLE `Agendamentos` DROP COLUMN `Ativo`;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201184037_RegrasAgendamento')
BEGIN
    ALTER TABLE `Agendamentos` ADD `DataHoraFim` datetime(6) NOT NULL DEFAULT '0001-01-01 00:00:00.000000';
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201184037_RegrasAgendamento')
BEGIN
    ALTER TABLE `Agendamentos` ADD `EstabelecimentoId` int NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201184037_RegrasAgendamento')
BEGIN
    ALTER TABLE `Agendamentos` ADD `ServicoId` int NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201184037_RegrasAgendamento')
BEGIN
    ALTER TABLE `Agendamentos` ADD `Status` int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201184037_RegrasAgendamento')
BEGIN
    CREATE TABLE `Estabelecimentos` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `Nome` varchar(150) NOT NULL,
        `Endereco` varchar(250) NULL,
        PRIMARY KEY (`Id`)
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201184037_RegrasAgendamento')
BEGIN
    CREATE TABLE `Bloqueios` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `EstabelecimentoId` int NOT NULL,
        `DataHoraInicio` datetime(6) NOT NULL,
        `DataHoraFim` datetime(6) NOT NULL,
        `Motivo` varchar(200) NULL,
        PRIMARY KEY (`Id`),
        CONSTRAINT `FK_Bloqueios_Estabelecimentos_EstabelecimentoId` FOREIGN KEY (`EstabelecimentoId`) REFERENCES `Estabelecimentos` (`Id`) ON DELETE CASCADE
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201184037_RegrasAgendamento')
BEGIN
    CREATE TABLE `HorariosFuncionamento` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `EstabelecimentoId` int NOT NULL,
        `DiaSemana` int NOT NULL,
        `HoraAbertura` time(6) NOT NULL,
        `HoraFechamento` time(6) NOT NULL,
        PRIMARY KEY (`Id`),
        CONSTRAINT `FK_HorariosFuncionamento_Estabelecimentos_EstabelecimentoId` FOREIGN KEY (`EstabelecimentoId`) REFERENCES `Estabelecimentos` (`Id`) ON DELETE CASCADE
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201184037_RegrasAgendamento')
BEGIN
    CREATE TABLE `Servicos` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `Nome` varchar(150) NOT NULL,
        `DuracaoMinutos` int NOT NULL,
        `Valor` decimal(18,2) NOT NULL,
        `EstabelecimentoId` int NOT NULL,
        PRIMARY KEY (`Id`),
        CONSTRAINT `FK_Servicos_Estabelecimentos_EstabelecimentoId` FOREIGN KEY (`EstabelecimentoId`) REFERENCES `Estabelecimentos` (`Id`) ON DELETE CASCADE
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201184037_RegrasAgendamento')
BEGIN
    CREATE INDEX `IX_Bloqueios_EstabelecimentoId` ON `Bloqueios` (`EstabelecimentoId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201184037_RegrasAgendamento')
BEGIN
    CREATE INDEX `IX_HorariosFuncionamento_EstabelecimentoId` ON `HorariosFuncionamento` (`EstabelecimentoId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201184037_RegrasAgendamento')
BEGIN
    CREATE INDEX `IX_Servicos_EstabelecimentoId` ON `Servicos` (`EstabelecimentoId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201184037_RegrasAgendamento')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261201184037_RegrasAgendamento', '10.0.14');
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201185445_AdicionaContatoLimpo')
BEGIN
    ALTER TABLE `Contatos` ADD `PessoaId1` int NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201185445_AdicionaContatoLimpo')
BEGIN
    CREATE UNIQUE INDEX `IX_Contatos_PessoaId1` ON `Contatos` (`PessoaId1`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201185445_AdicionaContatoLimpo')
BEGIN
    ALTER TABLE `Contatos` ADD CONSTRAINT `FK_Contatos_Pessoas_PessoaId1` FOREIGN KEY (`PessoaId1`) REFERENCES `Pessoas` (`Id`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201185445_AdicionaContatoLimpo')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261201185445_AdicionaContatoLimpo', '10.0.14');
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201203406_AjustesModelos')
BEGIN
    ALTER TABLE `Contatos` DROP CONSTRAINT `FK_Contatos_Pessoas_PessoaId1`;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201203406_AjustesModelos')
BEGIN
    DROP INDEX IX_Contatos_PessoaId1 ON Contatos;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201203406_AjustesModelos')
BEGIN
    ALTER TABLE `Estabelecimentos` DROP COLUMN `Endereco`;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201203406_AjustesModelos')
BEGIN
    ALTER TABLE `Contatos` CHANGE `PessoaId1` `EstabelecimentoId` int NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201203406_AjustesModelos')
BEGIN
    ALTER TABLE `Pessoas` ADD `EnderecoId` int NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201203406_AjustesModelos')
BEGIN
    ALTER TABLE `Estabelecimentos` ADD `EnderecoId` int NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201203406_AjustesModelos')
BEGIN
    CREATE INDEX `IX_Pessoas_EnderecoId` ON `Pessoas` (`EnderecoId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201203406_AjustesModelos')
BEGIN
    CREATE INDEX `IX_Estabelecimentos_EnderecoId` ON `Estabelecimentos` (`EnderecoId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201203406_AjustesModelos')
BEGIN
    CREATE INDEX `IX_Contatos_EstabelecimentoId` ON `Contatos` (`EstabelecimentoId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201203406_AjustesModelos')
BEGIN
    ALTER TABLE `Contatos` ADD CONSTRAINT `FK_Contatos_Estabelecimentos_EstabelecimentoId` FOREIGN KEY (`EstabelecimentoId`) REFERENCES `Estabelecimentos` (`Id`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201203406_AjustesModelos')
BEGIN
    ALTER TABLE `Estabelecimentos` ADD CONSTRAINT `FK_Estabelecimentos_Enderecos_EnderecoId` FOREIGN KEY (`EnderecoId`) REFERENCES `Enderecos` (`Id`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201203406_AjustesModelos')
BEGIN
    ALTER TABLE `Pessoas` ADD CONSTRAINT `FK_Pessoas_Enderecos_EnderecoId` FOREIGN KEY (`EnderecoId`) REFERENCES `Enderecos` (`Id`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261201203406_AjustesModelos')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261201203406_AjustesModelos', '10.0.14');
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202015704_AdicionarTipoUsuario')
BEGIN
    ALTER TABLE `Contatos` DROP CONSTRAINT `FK_Contatos_Estabelecimentos_EstabelecimentoId`;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202015704_AdicionarTipoUsuario')
BEGIN
    ALTER TABLE `Estabelecimentos` DROP CONSTRAINT `FK_Estabelecimentos_Enderecos_EnderecoId`;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202015704_AdicionarTipoUsuario')
BEGIN
    ALTER TABLE `Pessoas` DROP CONSTRAINT `FK_Pessoas_Enderecos_EnderecoId`;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202015704_AdicionarTipoUsuario')
BEGIN
    ALTER TABLE `Filiados` DROP COLUMN `Responsavel`;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202015704_AdicionarTipoUsuario')
BEGIN
    ALTER TABLE `Usuarios` ADD `Tipo` int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202015704_AdicionarTipoUsuario')
BEGIN
    ALTER TABLE `Filiados` MODIFY `CPF` varchar(14) NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202015704_AdicionarTipoUsuario')
BEGIN
    ALTER TABLE `Contatos` MODIFY `PessoaId` int NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202015704_AdicionarTipoUsuario')
BEGIN
    ALTER TABLE `Contatos` ADD CONSTRAINT `FK_Contatos_Estabelecimentos_EstabelecimentoId` FOREIGN KEY (`EstabelecimentoId`) REFERENCES `Estabelecimentos` (`Id`) ON DELETE CASCADE;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202015704_AdicionarTipoUsuario')
BEGIN
    ALTER TABLE `Estabelecimentos` ADD CONSTRAINT `FK_Estabelecimentos_Enderecos_EnderecoId` FOREIGN KEY (`EnderecoId`) REFERENCES `Enderecos` (`Id`) ON DELETE SET NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202015704_AdicionarTipoUsuario')
BEGIN
    ALTER TABLE `Pessoas` ADD CONSTRAINT `FK_Pessoas_Enderecos_EnderecoId` FOREIGN KEY (`EnderecoId`) REFERENCES `Enderecos` (`Id`) ON DELETE SET NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202015704_AdicionarTipoUsuario')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261202015704_AdicionarTipoUsuario', '10.0.14');
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202021512_RelacionarAgendamentoEstabelecimentoServico')
BEGIN
    ALTER TABLE `Agendamentos` MODIFY `ServicoId` int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202021512_RelacionarAgendamentoEstabelecimentoServico')
BEGIN
    ALTER TABLE `Agendamentos` MODIFY `EstabelecimentoId` int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202021512_RelacionarAgendamentoEstabelecimentoServico')
BEGIN
    CREATE INDEX `IX_Agendamentos_EstabelecimentoId` ON `Agendamentos` (`EstabelecimentoId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202021512_RelacionarAgendamentoEstabelecimentoServico')
BEGIN
    CREATE INDEX `IX_Agendamentos_ServicoId` ON `Agendamentos` (`ServicoId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202021512_RelacionarAgendamentoEstabelecimentoServico')
BEGIN
    ALTER TABLE `Agendamentos` ADD CONSTRAINT `FK_Agendamentos_Estabelecimentos_EstabelecimentoId` FOREIGN KEY (`EstabelecimentoId`) REFERENCES `Estabelecimentos` (`Id`) ON DELETE RESTRICT;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202021512_RelacionarAgendamentoEstabelecimentoServico')
BEGIN
    ALTER TABLE `Agendamentos` ADD CONSTRAINT `FK_Agendamentos_Servicos_ServicoId` FOREIGN KEY (`ServicoId`) REFERENCES `Servicos` (`Id`) ON DELETE RESTRICT;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202021512_RelacionarAgendamentoEstabelecimentoServico')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261202021512_RelacionarAgendamentoEstabelecimentoServico', '10.0.14');
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202203714_LadoEmpresa')
BEGIN
    ALTER TABLE `Usuarios` MODIFY `Tipo` int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202203714_LadoEmpresa')
BEGIN
    ALTER TABLE `Servicos` ADD `Ativo` tinyint(1) NOT NULL DEFAULT TRUE;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202203714_LadoEmpresa')
BEGIN
    ALTER TABLE `Servicos` ADD `TaxaCancelamento` decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202203714_LadoEmpresa')
BEGIN
    ALTER TABLE `Servicos` ADD `TaxaReservaPercentual` decimal(5,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202203714_LadoEmpresa')
BEGIN
    ALTER TABLE `Estabelecimentos` ADD `Ativo` tinyint(1) NOT NULL DEFAULT TRUE;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202203714_LadoEmpresa')
BEGIN
    ALTER TABLE `Estabelecimentos` ADD `EmpresaId` int NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202203714_LadoEmpresa')
BEGIN
    CREATE TABLE `Empresas` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `NomeFantasia` varchar(150) NOT NULL,
        `RazaoSocial` varchar(200) NOT NULL,
        `CNPJ` varchar(18) NOT NULL,
        `Slug` varchar(160) NOT NULL,
        `UsuarioId` int NOT NULL,
        PRIMARY KEY (`Id`),
        CONSTRAINT `FK_Empresas_Usuarios_UsuarioId` FOREIGN KEY (`UsuarioId`) REFERENCES `Usuarios` (`Id`) ON DELETE CASCADE
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202203714_LadoEmpresa')
BEGIN
    CREATE INDEX `IX_Estabelecimentos_EmpresaId` ON `Estabelecimentos` (`EmpresaId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202203714_LadoEmpresa')
BEGIN
    CREATE UNIQUE INDEX `IX_Empresas_CNPJ` ON `Empresas` (`CNPJ`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202203714_LadoEmpresa')
BEGIN
    CREATE UNIQUE INDEX `IX_Empresas_Slug` ON `Empresas` (`Slug`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202203714_LadoEmpresa')
BEGIN
    CREATE UNIQUE INDEX `IX_Empresas_UsuarioId` ON `Empresas` (`UsuarioId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202203714_LadoEmpresa')
BEGIN
    ALTER TABLE `Estabelecimentos` ADD CONSTRAINT `FK_Estabelecimentos_Empresas_EmpresaId` FOREIGN KEY (`EmpresaId`) REFERENCES `Empresas` (`Id`) ON DELETE CASCADE;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261202203714_LadoEmpresa')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261202203714_LadoEmpresa', '10.0.14');
END;

COMMIT;

