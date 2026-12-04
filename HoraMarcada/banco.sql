CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
);

START TRANSACTION;
CREATE TABLE `Agendamentos` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `NomeCliente` longtext NOT NULL,
    `DataHora` datetime(6) NOT NULL,
    PRIMARY KEY (`Id`)
);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261029225305_AtualizacaoBanco', '10.0.14');

CREATE TABLE `Contatos` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `TelefoneFixo` longtext NOT NULL,
    `Whatsapp` longtext NOT NULL,
    `Celular` longtext NOT NULL,
    `Comercial` longtext NOT NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `Filiados` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nome` longtext NOT NULL,
    `Sobrenome` longtext NOT NULL,
    `DataNascimento` datetime(6) NOT NULL,
    `CPF` longtext NOT NULL,
    `Responsavel` longtext NOT NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `Pessoas` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nome` longtext NOT NULL,
    `Sobrenome` longtext NOT NULL,
    `CPF` longtext NOT NULL,
    `DataNascimento` datetime(6) NOT NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `Usuarios` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Email` longtext NOT NULL,
    `Senha` longtext NOT NULL,
    `DataCriacao` int NOT NULL,
    `Status` longtext NOT NULL,
    PRIMARY KEY (`Id`)
);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261109212423_CriacaoInicial', '10.0.14');

ALTER TABLE `Pessoas` ADD `UsuarioId` int NOT NULL DEFAULT 0;

CREATE UNIQUE INDEX `IX_Pessoas_UsuarioId` ON `Pessoas` (`UsuarioId`);

ALTER TABLE `Pessoas` ADD CONSTRAINT `FK_Pessoas_Usuarios_UsuarioId` FOREIGN KEY (`UsuarioId`) REFERENCES `Usuarios` (`Id`) ON DELETE CASCADE;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261125223349_RelacionaPessoaUsuario', '10.0.14');

ALTER TABLE `Usuarios` MODIFY `Status` varchar(30) NOT NULL;

ALTER TABLE `Usuarios` MODIFY `Senha` varchar(255) NOT NULL;

ALTER TABLE `Usuarios` MODIFY `Email` varchar(150) NOT NULL;

ALTER TABLE `Usuarios` MODIFY `DataCriacao` datetime(6) NOT NULL;

ALTER TABLE `Pessoas` MODIFY `Sobrenome` varchar(150) NOT NULL;

ALTER TABLE `Pessoas` MODIFY `Nome` varchar(100) NOT NULL;

ALTER TABLE `Pessoas` MODIFY `CPF` varchar(14) NOT NULL;

ALTER TABLE `Filiados` MODIFY `Sobrenome` varchar(150) NOT NULL;

ALTER TABLE `Filiados` MODIFY `Responsavel` varchar(150) NOT NULL;

ALTER TABLE `Filiados` MODIFY `Nome` varchar(100) NOT NULL;

ALTER TABLE `Filiados` MODIFY `CPF` varchar(14) NOT NULL;

ALTER TABLE `Filiados` ADD `PessoaId` int NOT NULL DEFAULT 0;

ALTER TABLE `Contatos` MODIFY `Whatsapp` varchar(20) NULL;

ALTER TABLE `Contatos` MODIFY `TelefoneFixo` varchar(20) NULL;

ALTER TABLE `Contatos` MODIFY `Comercial` varchar(20) NULL;

ALTER TABLE `Contatos` MODIFY `Celular` varchar(20) NOT NULL;

ALTER TABLE `Contatos` ADD `PessoaId` int NOT NULL DEFAULT 0;

ALTER TABLE `Agendamentos` MODIFY `NomeCliente` varchar(150) NOT NULL;

ALTER TABLE `Agendamentos` ADD `Ativo` tinyint(1) NOT NULL DEFAULT FALSE;

ALTER TABLE `Agendamentos` ADD `Avaliacao` int NULL;

ALTER TABLE `Agendamentos` ADD `Local` varchar(150) NOT NULL DEFAULT '';

ALTER TABLE `Agendamentos` ADD `PessoaId` int NULL;

ALTER TABLE `Agendamentos` ADD `Profissional` varchar(150) NOT NULL DEFAULT '';

ALTER TABLE `Agendamentos` ADD `TaxaCancelamento` decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE `Agendamentos` ADD `TaxaReservaPercentual` decimal(5,2) NOT NULL DEFAULT 0.0;

ALTER TABLE `Agendamentos` ADD `TipoServico` varchar(150) NOT NULL DEFAULT '';

ALTER TABLE `Agendamentos` ADD `ValorServico` decimal(18,2) NOT NULL DEFAULT 0.0;

CREATE UNIQUE INDEX `IX_Usuarios_Email` ON `Usuarios` (`Email`);

CREATE UNIQUE INDEX `IX_Pessoas_CPF` ON `Pessoas` (`CPF`);

CREATE UNIQUE INDEX `IX_Filiados_CPF` ON `Filiados` (`CPF`);

CREATE INDEX `IX_Filiados_PessoaId` ON `Filiados` (`PessoaId`);

CREATE INDEX `IX_Contatos_PessoaId` ON `Contatos` (`PessoaId`);

CREATE INDEX `IX_Agendamentos_PessoaId` ON `Agendamentos` (`PessoaId`);

ALTER TABLE `Agendamentos` ADD CONSTRAINT `FK_Agendamentos_Pessoas_PessoaId` FOREIGN KEY (`PessoaId`) REFERENCES `Pessoas` (`Id`) ON DELETE SET NULL;

ALTER TABLE `Contatos` ADD CONSTRAINT `FK_Contatos_Pessoas_PessoaId` FOREIGN KEY (`PessoaId`) REFERENCES `Pessoas` (`Id`) ON DELETE CASCADE;

ALTER TABLE `Filiados` ADD CONSTRAINT `FK_Filiados_Pessoas_PessoaId` FOREIGN KEY (`PessoaId`) REFERENCES `Pessoas` (`Id`) ON DELETE CASCADE;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261130204808_Fase1e2ModelagemESeguranca', '10.0.14');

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

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261130224850_AtualizaEstrutura', '10.0.14');

ALTER TABLE `Agendamentos` ADD `FiliadoId` int NULL;

CREATE INDEX `IX_Agendamentos_FiliadoId` ON `Agendamentos` (`FiliadoId`);

ALTER TABLE `Agendamentos` ADD CONSTRAINT `FK_Agendamentos_Filiados_FiliadoId` FOREIGN KEY (`FiliadoId`) REFERENCES `Filiados` (`Id`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261130234950_AdicionaAtivoEFiliadoIdAgendamento', '10.0.14');

ALTER TABLE `Agendamentos` DROP COLUMN `Ativo`;

ALTER TABLE `Agendamentos` ADD `DataHoraFim` datetime(6) NOT NULL DEFAULT '0001-01-01 00:00:00.000000';

ALTER TABLE `Agendamentos` ADD `EstabelecimentoId` int NULL;

ALTER TABLE `Agendamentos` ADD `ServicoId` int NULL;

ALTER TABLE `Agendamentos` ADD `Status` int NOT NULL DEFAULT 0;

CREATE TABLE `Estabelecimentos` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nome` varchar(150) NOT NULL,
    `Endereco` varchar(250) NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `Bloqueios` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `EstabelecimentoId` int NOT NULL,
    `DataHoraInicio` datetime(6) NOT NULL,
    `DataHoraFim` datetime(6) NOT NULL,
    `Motivo` varchar(200) NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Bloqueios_Estabelecimentos_EstabelecimentoId` FOREIGN KEY (`EstabelecimentoId`) REFERENCES `Estabelecimentos` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `HorariosFuncionamento` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `EstabelecimentoId` int NOT NULL,
    `DiaSemana` int NOT NULL,
    `HoraAbertura` time(6) NOT NULL,
    `HoraFechamento` time(6) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_HorariosFuncionamento_Estabelecimentos_EstabelecimentoId` FOREIGN KEY (`EstabelecimentoId`) REFERENCES `Estabelecimentos` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `Servicos` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nome` varchar(150) NOT NULL,
    `DuracaoMinutos` int NOT NULL,
    `Valor` decimal(18,2) NOT NULL,
    `EstabelecimentoId` int NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Servicos_Estabelecimentos_EstabelecimentoId` FOREIGN KEY (`EstabelecimentoId`) REFERENCES `Estabelecimentos` (`Id`) ON DELETE CASCADE
);

CREATE INDEX `IX_Bloqueios_EstabelecimentoId` ON `Bloqueios` (`EstabelecimentoId`);

CREATE INDEX `IX_HorariosFuncionamento_EstabelecimentoId` ON `HorariosFuncionamento` (`EstabelecimentoId`);

CREATE INDEX `IX_Servicos_EstabelecimentoId` ON `Servicos` (`EstabelecimentoId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261201184037_RegrasAgendamento', '10.0.14');

ALTER TABLE `Contatos` ADD `PessoaId1` int NULL;

CREATE UNIQUE INDEX `IX_Contatos_PessoaId1` ON `Contatos` (`PessoaId1`);

ALTER TABLE `Contatos` ADD CONSTRAINT `FK_Contatos_Pessoas_PessoaId1` FOREIGN KEY (`PessoaId1`) REFERENCES `Pessoas` (`Id`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261201185445_AdicionaContatoLimpo', '10.0.14');

ALTER TABLE `Contatos` DROP CONSTRAINT `FK_Contatos_Pessoas_PessoaId1`;

DROP INDEX IX_Contatos_PessoaId1 ON Contatos;

ALTER TABLE `Estabelecimentos` DROP COLUMN `Endereco`;

ALTER TABLE `Contatos` CHANGE `PessoaId1` `EstabelecimentoId` int NULL;

ALTER TABLE `Pessoas` ADD `EnderecoId` int NULL;

ALTER TABLE `Estabelecimentos` ADD `EnderecoId` int NULL;

CREATE INDEX `IX_Pessoas_EnderecoId` ON `Pessoas` (`EnderecoId`);

CREATE INDEX `IX_Estabelecimentos_EnderecoId` ON `Estabelecimentos` (`EnderecoId`);

CREATE INDEX `IX_Contatos_EstabelecimentoId` ON `Contatos` (`EstabelecimentoId`);

ALTER TABLE `Contatos` ADD CONSTRAINT `FK_Contatos_Estabelecimentos_EstabelecimentoId` FOREIGN KEY (`EstabelecimentoId`) REFERENCES `Estabelecimentos` (`Id`);

ALTER TABLE `Estabelecimentos` ADD CONSTRAINT `FK_Estabelecimentos_Enderecos_EnderecoId` FOREIGN KEY (`EnderecoId`) REFERENCES `Enderecos` (`Id`);

ALTER TABLE `Pessoas` ADD CONSTRAINT `FK_Pessoas_Enderecos_EnderecoId` FOREIGN KEY (`EnderecoId`) REFERENCES `Enderecos` (`Id`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261201203406_AjustesModelos', '10.0.14');

ALTER TABLE `Contatos` DROP CONSTRAINT `FK_Contatos_Estabelecimentos_EstabelecimentoId`;

ALTER TABLE `Estabelecimentos` DROP CONSTRAINT `FK_Estabelecimentos_Enderecos_EnderecoId`;

ALTER TABLE `Pessoas` DROP CONSTRAINT `FK_Pessoas_Enderecos_EnderecoId`;

ALTER TABLE `Filiados` DROP COLUMN `Responsavel`;

ALTER TABLE `Usuarios` ADD `Tipo` int NOT NULL DEFAULT 0;

ALTER TABLE `Filiados` MODIFY `CPF` varchar(14) NULL;

ALTER TABLE `Contatos` MODIFY `PessoaId` int NULL;

ALTER TABLE `Contatos` ADD CONSTRAINT `FK_Contatos_Estabelecimentos_EstabelecimentoId` FOREIGN KEY (`EstabelecimentoId`) REFERENCES `Estabelecimentos` (`Id`) ON DELETE CASCADE;

ALTER TABLE `Estabelecimentos` ADD CONSTRAINT `FK_Estabelecimentos_Enderecos_EnderecoId` FOREIGN KEY (`EnderecoId`) REFERENCES `Enderecos` (`Id`) ON DELETE SET NULL;

ALTER TABLE `Pessoas` ADD CONSTRAINT `FK_Pessoas_Enderecos_EnderecoId` FOREIGN KEY (`EnderecoId`) REFERENCES `Enderecos` (`Id`) ON DELETE SET NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261202015704_AdicionarTipoUsuario', '10.0.14');

ALTER TABLE `Agendamentos` MODIFY `ServicoId` int NOT NULL DEFAULT 0;

ALTER TABLE `Agendamentos` MODIFY `EstabelecimentoId` int NOT NULL DEFAULT 0;

CREATE INDEX `IX_Agendamentos_EstabelecimentoId` ON `Agendamentos` (`EstabelecimentoId`);

CREATE INDEX `IX_Agendamentos_ServicoId` ON `Agendamentos` (`ServicoId`);

ALTER TABLE `Agendamentos` ADD CONSTRAINT `FK_Agendamentos_Estabelecimentos_EstabelecimentoId` FOREIGN KEY (`EstabelecimentoId`) REFERENCES `Estabelecimentos` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `Agendamentos` ADD CONSTRAINT `FK_Agendamentos_Servicos_ServicoId` FOREIGN KEY (`ServicoId`) REFERENCES `Servicos` (`Id`) ON DELETE RESTRICT;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261202021512_RelacionarAgendamentoEstabelecimentoServico', '10.0.14');

ALTER TABLE `Usuarios` MODIFY `Tipo` int NOT NULL DEFAULT 1;

ALTER TABLE `Servicos` ADD `Ativo` tinyint(1) NOT NULL DEFAULT TRUE;

ALTER TABLE `Servicos` ADD `TaxaCancelamento` decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE `Servicos` ADD `TaxaReservaPercentual` decimal(5,2) NOT NULL DEFAULT 0.0;

ALTER TABLE `Estabelecimentos` ADD `Ativo` tinyint(1) NOT NULL DEFAULT TRUE;

ALTER TABLE `Estabelecimentos` ADD `EmpresaId` int NULL;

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

CREATE INDEX `IX_Estabelecimentos_EmpresaId` ON `Estabelecimentos` (`EmpresaId`);

CREATE UNIQUE INDEX `IX_Empresas_CNPJ` ON `Empresas` (`CNPJ`);

CREATE UNIQUE INDEX `IX_Empresas_Slug` ON `Empresas` (`Slug`);

CREATE UNIQUE INDEX `IX_Empresas_UsuarioId` ON `Empresas` (`UsuarioId`);

ALTER TABLE `Estabelecimentos` ADD CONSTRAINT `FK_Estabelecimentos_Empresas_EmpresaId` FOREIGN KEY (`EmpresaId`) REFERENCES `Empresas` (`Id`) ON DELETE CASCADE;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261202203714_LadoEmpresa', '10.0.14');

UPDATE Pessoas SET CPF = REPLACE(REPLACE(REPLACE(CPF, '.', ''), '-', ''), ' ', '');

UPDATE Filiados SET CPF = REPLACE(REPLACE(REPLACE(CPF, '.', ''), '-', ''), ' ', '') WHERE CPF IS NOT NULL;

UPDATE Filiados SET CPF = NULL WHERE CPF = '';

UPDATE Empresas SET CNPJ = UPPER(REPLACE(REPLACE(REPLACE(REPLACE(CNPJ, '.', ''), '-', ''), '/', ''), ' ', ''));

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261203200000_NormalizaCpfCnpj', '10.0.14');

ALTER TABLE `HorariosFuncionamento` ADD `ProfissionalId` int NULL;

ALTER TABLE `Agendamentos` ADD `ProfissionalId` int NULL;

CREATE TABLE `Profissionais` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nome` varchar(150) NOT NULL,
    `Especialidade` varchar(100) NULL,
    `Ativo` tinyint(1) NOT NULL,
    `EstabelecimentoId` int NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Profissionais_Estabelecimentos_EstabelecimentoId` FOREIGN KEY (`EstabelecimentoId`) REFERENCES `Estabelecimentos` (`Id`) ON DELETE CASCADE
);

CREATE INDEX `IX_HorariosFuncionamento_ProfissionalId` ON `HorariosFuncionamento` (`ProfissionalId`);

CREATE INDEX `IX_Agendamentos_ProfissionalId` ON `Agendamentos` (`ProfissionalId`);

CREATE INDEX `IX_Profissionais_EstabelecimentoId` ON `Profissionais` (`EstabelecimentoId`);

ALTER TABLE `Agendamentos` ADD CONSTRAINT `FK_Agendamentos_Profissionais_ProfissionalId` FOREIGN KEY (`ProfissionalId`) REFERENCES `Profissionais` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `HorariosFuncionamento` ADD CONSTRAINT `FK_HorariosFuncionamento_Profissionais_ProfissionalId` FOREIGN KEY (`ProfissionalId`) REFERENCES `Profissionais` (`Id`) ON DELETE CASCADE;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261204025749_CadastroProfissionais', '10.0.14');

ALTER TABLE `Bloqueios` ADD `ProfissionalId` int NULL;

ALTER TABLE `Agendamentos` ADD `TaxaCancelamentoCobrada` decimal(18,2) NULL;

CREATE INDEX `IX_Bloqueios_ProfissionalId` ON `Bloqueios` (`ProfissionalId`);

ALTER TABLE `Bloqueios` ADD CONSTRAINT `FK_Bloqueios_Profissionais_ProfissionalId` FOREIGN KEY (`ProfissionalId`) REFERENCES `Profissionais` (`Id`) ON DELETE CASCADE;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261204031519_BloqueioProfissionalETaxaCobrada', '10.0.14');

COMMIT;

