
using Conexão_BancoDeDados.Dao;
using Conexão_BancoDeDados.Models;
using Conexão_BancoDeDados.Utilitarios;

/*
//Conexao.Conectar();

Funcionario f = new Funcionario();
f.Nome = "Diego Thomaz";
f.Email = "diegothomaz@gmail.com";
f.DataNasc = new DateOnly(2003, 08, 29);
f.DataAdmissao = new DateOnly(2018, 03, 12);
f.Telefone = "69 9000-0000";

FuncionarioDAO fdao = new FuncionarioDAO();
fdao.Insert(f); //chamar o metodo
*/

FuncionarioDAO fdao = new FuncionarioDAO();
List<Funcionario> lista = fdao.List();

foreach(Funcionario f in lista)
{
    Console.WriteLine(f.Nome);
}