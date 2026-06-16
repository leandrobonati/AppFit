using MauiAppFit.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MauiAppFit.ViewModels
{
    public class CadastroAtividadeViewModel
    {
        public event PropertyChangingEventHandler? PropertyChanging;

        string? descricao, observacoes;
        int? id;
        DateTime? data;
        double? peso;

        public string? Descricao
        {
            get => descricao;
            set
            {
                descricao = value;
                PropertyChanging(this, new PropertyChangingEventArgs(nameof(Descricao)));
            }
        }
        public string? Observacao
        {
            get => observacoes;
            set
            {
                observacoes = value;
                PropertyChanging(this, new PropertyChangingEventArgs(nameof(Observacao)));
            }
        }
        public int? Id
        {
            get => id;
            set
            {
                id = value;
                PropertyChanging(this, new PropertyChangingEventArgs(nameof(Id)));
            }
        }
        public DateTime Data
        {
            get => data;
            set
            {
                
                PropertyChanging(this, new PropertyChangingEventArgs(nameof(Data)));
                DateTime data = DateTime.Now;
            }
            
        }
        public double? Peso
        {
            get => peso;
            set
            {
                peso = value;
                PropertyChanging(this, new PropertyChangingEventArgs(nameof(Peso)));
            }
        }
        public ICommand SalvarAtividade 
        {
                get => new Command(async() =>
                {
                    try
                    {
                        Atividade model = new()
                        {
                            Descricao = this.Descricao,
                            Observacao = this.Observacao,
                            Data = this.Data,
                            Peso = this.Peso
                        };
                        if (this.Id == null) {
                            await App.Database.Insert(model);

                        }
                        else
                        {
                            model.Id = this.Id.Value;
                            await App.Database.Update(model);
                        }
                        await Shell.Current.DisplayAlertAsync("Sucesso", "Atividade salva com sucesso!", "OK");
                        await Shell.Current.GoToAsync("//MinhasAtividades"); 

                    }
                    catch (Exception ex)
                    {
                        await Shell.Current.DisplayAlertAsync("Erro", $"Ocorreu um erro ao salvar a atividade: {ex.Message}", "OK");
                    }
                });
        }
    }
}
