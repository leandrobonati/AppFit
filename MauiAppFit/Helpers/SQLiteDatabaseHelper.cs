using MauiAppFit.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppFit.Helpers
{
    public class SQLiteDatabaseHelper
    {
        readonly SQLiteAsyncConnection con;

        public SQLiteDatabaseHelper(string path)
        {
            con = new SQLiteAsyncConnection(path);
            con.CreateTableAsync<Models.Atividade>().Wait();
        }
        public Task<List<Atividade>> GetAllRows()
        {
            return con.Table<Atividade>().OrderByDescending(i => i.Id).ToListAsync();
        }
        public Task<Atividade> GetById(int id)
        {
            return con.Table<Atividade>().FirstAsync(i => i.Id == id);
        }
        public Task<int> Insert(Atividade model)
        {
            return con.InsertAsync(model);
        }
        public Task<int> Delete(int id)
        {
            return con.Table<Atividade>().DeleteAsync(i => i.Id == id);
        }
        public Task<List<Atividade>> Update(Atividade model)
        {
            string sql = "UPDATE Atividade" + " SET Descricao =? , Data =? , Peso =? , Observacao =?" +
                "WHERE id=?";
            return con.QueryAsync<Atividade>
                (sql, 
                model.Descricao,
                model.Data,
                model.Peso,
                model.Observacao,
                model.Id
                );
        }


         
    }
}
