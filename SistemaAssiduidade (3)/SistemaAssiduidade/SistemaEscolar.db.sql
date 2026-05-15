BEGIN TRANSACTION;
CREATE TABLE IF NOT EXISTS "Administradores" (
	"Id"	INTEGER NOT NULL,
	"Nome"	TEXT NOT NULL,
	"Login"	TEXT NOT NULL,
	"SenhaHash"	TEXT NOT NULL,
	CONSTRAINT "PK_Administradores" PRIMARY KEY("Id" AUTOINCREMENT)
);
CREATE TABLE IF NOT EXISTS "Alunos" (
	"Id"	INTEGER NOT NULL,
	"Nome"	TEXT NOT NULL,
	"Matricula"	TEXT NOT NULL,
	"TurmaId"	INTEGER,
	"Ativo"	INTEGER NOT NULL,
	CONSTRAINT "PK_Alunos" PRIMARY KEY("Id" AUTOINCREMENT),
	CONSTRAINT "FK_Alunos_Turmas_TurmaId" FOREIGN KEY("TurmaId") REFERENCES "Turmas"("Id") ON DELETE SET NULL
);
CREATE TABLE IF NOT EXISTS "Cursos" (
	"Id"	INTEGER NOT NULL,
	"Nome"	TEXT NOT NULL,
	"Descricao"	TEXT,
	CONSTRAINT "PK_Cursos" PRIMARY KEY("Id" AUTOINCREMENT)
);
CREATE TABLE IF NOT EXISTS "Disciplinas" (
	"Id"	INTEGER NOT NULL,
	"Nome"	TEXT NOT NULL,
	"Descricao"	TEXT,
	"CursoId"	INTEGER,
	"Ativo"	INTEGER NOT NULL,
	CONSTRAINT "PK_Disciplinas" PRIMARY KEY("Id" AUTOINCREMENT),
	CONSTRAINT "FK_Disciplinas_Cursos_CursoId" FOREIGN KEY("CursoId") REFERENCES "Cursos"("Id") ON DELETE SET NULL
);
CREATE TABLE IF NOT EXISTS "Presencas" (
	"Id"	INTEGER NOT NULL,
	"AlunoId"	INTEGER NOT NULL,
	"TurmaId"	INTEGER NOT NULL,
	"ProfessorId"	INTEGER NOT NULL,
	"Data"	TEXT NOT NULL,
	"Presente"	INTEGER NOT NULL,
	"Observacao"	TEXT,
	CONSTRAINT "PK_Presencas" PRIMARY KEY("Id" AUTOINCREMENT),
	CONSTRAINT "FK_Presencas_Alunos_AlunoId" FOREIGN KEY("AlunoId") REFERENCES "Alunos"("Id") ON DELETE RESTRICT,
	CONSTRAINT "FK_Presencas_Professores_ProfessorId" FOREIGN KEY("ProfessorId") REFERENCES "Professores"("Id") ON DELETE RESTRICT,
	CONSTRAINT "FK_Presencas_Turmas_TurmaId" FOREIGN KEY("TurmaId") REFERENCES "Turmas"("Id") ON DELETE RESTRICT
);
CREATE TABLE IF NOT EXISTS "ProfessorTurmas" (
	"Id"	INTEGER NOT NULL,
	"ProfessorId"	INTEGER NOT NULL,
	"TurmaId"	INTEGER NOT NULL,
	"DisciplinaId"	INTEGER,
	"Data"	TEXT NOT NULL,
	CONSTRAINT "PK_ProfessorTurmas" PRIMARY KEY("Id" AUTOINCREMENT),
	CONSTRAINT "FK_ProfessorTurmas_Disciplinas_DisciplinaId" FOREIGN KEY("DisciplinaId") REFERENCES "Disciplinas"("Id") ON DELETE SET NULL,
	CONSTRAINT "FK_ProfessorTurmas_Professores_ProfessorId" FOREIGN KEY("ProfessorId") REFERENCES "Professores"("Id") ON DELETE RESTRICT,
	CONSTRAINT "FK_ProfessorTurmas_Turmas_TurmaId" FOREIGN KEY("TurmaId") REFERENCES "Turmas"("Id") ON DELETE RESTRICT
);
CREATE TABLE IF NOT EXISTS "Professores" (
	"Id"	INTEGER NOT NULL,
	"Nome"	TEXT NOT NULL,
	"Login"	TEXT NOT NULL,
	"SenhaHash"	TEXT NOT NULL,
	"Email"	TEXT,
	"Ativo"	INTEGER NOT NULL,
	CONSTRAINT "PK_Professores" PRIMARY KEY("Id" AUTOINCREMENT)
);
CREATE TABLE IF NOT EXISTS "Turmas" (
	"Id"	INTEGER NOT NULL,
	"Nome"	TEXT NOT NULL,
	"AnoLetivo"	INTEGER NOT NULL,
	"CursoId"	INTEGER NOT NULL,
	CONSTRAINT "PK_Turmas" PRIMARY KEY("Id" AUTOINCREMENT),
	CONSTRAINT "FK_Turmas_Cursos_CursoId" FOREIGN KEY("CursoId") REFERENCES "Cursos"("Id") ON DELETE RESTRICT
);
INSERT INTO "Administradores" VALUES (1,'Administrador','admin','$2a$11$Dfc0Y1WoYLZ21upwHRoG4evsgZtz7MHdgFY/iTD4/VYZ0IfucdZca');
CREATE INDEX IF NOT EXISTS "IX_Alunos_TurmaId" ON "Alunos" (
	"TurmaId"
);
CREATE INDEX IF NOT EXISTS "IX_Disciplinas_CursoId" ON "Disciplinas" (
	"CursoId"
);
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Presencas_AlunoId_Data" ON "Presencas" (
	"AlunoId",
	"Data"
);
CREATE INDEX IF NOT EXISTS "IX_Presencas_ProfessorId" ON "Presencas" (
	"ProfessorId"
);
CREATE INDEX IF NOT EXISTS "IX_Presencas_TurmaId" ON "Presencas" (
	"TurmaId"
);
CREATE INDEX IF NOT EXISTS "IX_ProfessorTurmas_DisciplinaId" ON "ProfessorTurmas" (
	"DisciplinaId"
);
CREATE UNIQUE INDEX IF NOT EXISTS "IX_ProfessorTurmas_ProfessorId_TurmaId_DisciplinaId_Data" ON "ProfessorTurmas" (
	"ProfessorId",
	"TurmaId",
	"DisciplinaId",
	"Data"
);
CREATE INDEX IF NOT EXISTS "IX_ProfessorTurmas_TurmaId" ON "ProfessorTurmas" (
	"TurmaId"
);
CREATE INDEX IF NOT EXISTS "IX_Turmas_CursoId" ON "Turmas" (
	"CursoId"
);
COMMIT;
