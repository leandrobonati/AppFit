#  MauiApp Fit

Aplicativo mobile desenvolvido com **.NET MAUI** para **registro e acompanhamento de atividades físicas**, usando o padrão arquitetural **MVVM** (Model-View-ViewModel) e persistência local com **SQLite**.

---

##  Funcionamento do App

O app permite ao usuário registrar e acompanhar sua rotina de exercícios e evolução física:

- **Cadastro de atividades** com descrição, data, peso corporal e observações
- **Lista de atividades** registradas com busca e atualização
- **Edição e exclusão** de atividades existentes
- **Tela "Sobre"** com informações do aplicativo
- Navegação via **abas (TabBar)** no rodapé da tela
- Dados persistidos localmente com **SQLite**

### Modelo de Dados — `Atividade`

| Campo      | Tipo     | Descrição                        |
|------------|----------|----------------------------------|
| Id         | int      | Chave primária (auto incremento) |
| Descricao  | string   | Nome/tipo da atividade           |
| Data       | DateTime | Data da atividade                |
| Peso       | double?  | Peso corporal registrado (kg)    |
| Observacao | string?  | Observações adicionais           |

---

##  Estrutura do Projeto

```
MauiAppFit/
├── Models/
│   └── Atividade.cs                      # Modelo de dados da atividade
├── ViewModels/
│   ├── CadastroAtividadeViewModel.cs     # ViewModel do formulário de cadastro
│   └── ListaAtividadeViewModel.cs        # ViewModel da listagem
├── Views/
│   ├── CadastroAtividade.xaml(.cs)       # Tela de cadastro/edição
│   ├── ListaAtividade.xaml(.cs)          # Tela de listagem com busca
│   └── Sobre.xaml(.cs)                   # Tela "Sobre"
├── Helpers/
│   └── SQLiteDatabaseHelper.cs           # Operações CRUD no banco
├── AppShell.xaml                         # Navegação por abas (TabBar)
└── Resources/
    └── Styles/
```

---

##  Conteúdos Aprendidos

###  Padrão MVVM (Model-View-ViewModel)
Separação de responsabilidades entre a interface (View), a lógica de apresentação (ViewModel) e os dados (Model). A View se conecta ao ViewModel via `BindingContext`:

```csharp
// Na View (CadastroAtividade.xaml.cs)
BindingContext = new CadastroAtividadeViewModel();
```
###  INotifyPropertyChanged / PropertyChangingEventHandler
Implementação de notificação de mudança de propriedade para atualizar a UI automaticamente quando os dados mudam no ViewModel:

```csharp
public event PropertyChangingEventHandler? PropertyChanging;

public string? Descricao
{
    get => descricao;
    set
    {
        descricao = value;
        PropertyChanging(this, new PropertyChangingEventArgs(nameof(Descricao)));
    }
}
```

###  ICommand com Command
Uso de `ICommand` no ViewModel para vincular ações (salvar, buscar, atualizar) diretamente a botões na View sem código no code-behind:

```csharp
public ICommand SalvarAtividade
{
    get => new Command(async () =>
    {
        Atividade model = new() { Descricao = this.Descricao, ... };
        await App.Database.Insert(model);
        await Shell.Current.GoToAsync("//MinhasAtividades");
    });
}
```

```xml
<!-- Na View, o botão é vinculado ao comando -->
<Button Text="Salvar" Command="{Binding SalvarAtividade}" />
```

###  TabBar no Shell
Navegação com abas no rodapé, configurando múltiplas tabs no `AppShell`:

```xml
<TabBar>
    <Tab Title="Nova Atividade" Route="CadastroAtividade">
        <ShellContent><Views:CadastroAtividade /></ShellContent>
    </Tab>
    <Tab Title="Lista de Atividades" Route="ListaAtividade">
        <ShellContent><Views:ListaAtividade /></ShellContent>
    </Tab>
    <Tab Title="Sobre" Route="Sobre">
        <ShellContent><Views:Sobre /></ShellContent>
    </Tab>
</TabBar>
```

###  ListView com DataTemplate
Exibição de lista de itens com template personalizado usando `ListView`, `DataTemplate` e `ViewCell`:

```xml
<ListView ItemsSource="{Binding Atividades}">
    <ListView.ItemTemplate>
        <DataTemplate>
            <ViewCell>
                <Grid ColumnDefinitions="*, *, *">
                    <Label Grid.Column="0" Text="{Binding Id}"/>
                    <Label Grid.Column="1" Text="{Binding Descricao}"/>
                    <Label Grid.Column="2" Text="{Binding Data, StringFormat='{0:dd/MM/yyyy}'}"/>
                </Grid>
            </ViewCell>
        </DataTemplate>
    </ListView.ItemTemplate>
</ListView>
```

###  RefreshView e ToolbarItem
Uso do `RefreshView` para pull-to-refresh na lista e `ToolbarItem` para adicionar botão na barra de navegação:

```xml
<ContentPage.ToolbarItems>
    <ToolbarItem Text="Atualizar" Command="{Binding AtualizarLista}" Order="Primary" />
</ContentPage.ToolbarItems>
```

###  SearchBar com Data Binding
Uso do controle `SearchBar` vinculado a uma propriedade do ViewModel para filtrar a lista:

```xml
<SearchBar Text="{Binding ParametroBusca}" Placeholder="Pesquisar..." />
<Button Text="Buscar" Command="{Binding BuscarAtividadesCommand}" />
```

###  SQLite com Tipos Nullable
Uso de tipos nullable (`string?`, `double?`) no modelo para campos opcionais, compatível com o mapeamento do SQLite:

```csharp
public double? Peso { get; set; }
public string? Observacao { get; set; }
```

###  Navegação Programática via Shell
Navegação entre telas de forma programática usando rotas Shell:

```csharp
await Shell.Current.GoToAsync("//MinhasAtividades");
```

###  StringFormat no Binding
Formatação de datas diretamente no XAML usando `StringFormat` no binding:

```xml
Text="{Binding Data, StringFormat='{0:dd/MM/yyyy}'}"
```

---

##  Tecnologias Utilizadas

- .NET MAUI
- C#
- XAML
- Padrão MVVM
- SQLite (`sqlite-net-pcl`)
- Programação assíncrona (`async/await`)
- Navegação com Shell e TabBar
