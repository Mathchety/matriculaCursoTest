using matriculaCursoTest.Models;

Pessoa p1 = new Pessoa(nome: "Matheus", sobrenome: "Marchetti");
Pessoa p2 = new Pessoa("Larissa", "Brigido Moreira");
Pessoa p3 = new Pessoa("Mike", "Roberson");
Pessoa p4 = new Pessoa("Leonardo", "Paradox");
Pessoa p5 = new Pessoa("Melissa", "Anã");

Curso cursoDeAlemao = new Curso("Alemão");

cursoDeAlemao.AdicionarAluno(p1);
cursoDeAlemao.AdicionarAluno(p2);
cursoDeAlemao.AdicionarAluno(p3);
cursoDeAlemao.AdicionarAluno(p4);
cursoDeAlemao.AdicionarAluno(p5);
cursoDeAlemao.ListarAlunos();

cursoDeAlemao.RemoverAluno(p2);
cursoDeAlemao.RemoverAluno(p4);
//cursoDeAlemao.RemoverAluno(p4);
cursoDeAlemao.ObterQntdDeAlunosMatriculados();
cursoDeAlemao.ListarAlunos(); 


