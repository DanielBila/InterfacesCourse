# 🚗 CarRest — Aluguel de carros com interfaces

Aplicação de console em **C# / .NET 8** que calcula a **fatura de um aluguel de carro**: valor básico (por hora ou por dia), imposto e total.

O projeto foi feito para praticar **interfaces** e **injeção de dependência**: o `RentalService` calcula o aluguel sem saber qual imposto está sendo usado — ele recebe um `ITaxService` pelo construtor. Hoje a implementação é a `BrazilTaxService`, mas outra regra de imposto pode ser trocada sem alterar o serviço de aluguel.

## ✨ Regras de negócio

- Aluguel de **até 12 horas**: cobrado **por hora** (frações de hora arredondadas para cima)
- Aluguel **acima de 12 horas**: cobrado **por dia** (frações de dia arredondadas para cima)
- Imposto brasileiro (`BrazilTaxService`):
  - **20%** se o valor básico for até R$ 100,00
  - **15%** se for acima de R$ 100,00

## 🚀 Como executar

Pré-requisito: [.NET SDK 8](https://dotnet.microsoft.com/download) ou superior.

```bash
git clone https://github.com/DanielBila/InterfacesCourse.git
cd InterfacesCourse
dotnet run --project CarRest
```

### Exemplo

```
Enter rental data
Model: Civic
Pickup (dd/mm/yyyy hh:mm): 25/06/2018 10:30
Return (dd/mm/yyyy hh:mm): 25/06/2018 14:40
Enter price per hour: 10.00
Enter price per day: 130.00
INVOICE:
Basic payment: $50.00
Tax: $10.00
Total payment: $60.00
```

## 🏗️ Estrutura

```
CarRest/
├── Entities/
│   ├── Vehicle.cs          # Veículo (modelo)
│   ├── CarRental.cs        # Aluguel: retirada, devolução, veículo e fatura
│   └── Invoice.cs          # Fatura: valor básico, imposto e total
├── Services/
│   ├── ITaxService.cs      # Interface do serviço de imposto
│   ├── BrazilTaxService.cs # Regra de imposto brasileira
│   └── RentalService.cs    # Calcula a fatura usando ITaxService
└── Program.cs              # Entrada de dados e exibição da fatura
```

## 🧠 Conceitos aplicados

- **Interfaces** e **inversão de dependência**
- Composição de objetos (aluguel → veículo → fatura)
- Cálculo com `DateTime` e `TimeSpan`
- Formatação de datas e moeda com `CultureInfo`

## 🛠️ Tecnologias

- C#
- .NET 8
- Aplicação de console

## 👤 Autor

**Daniel Bila** — [GitHub](https://github.com/DanielBila)
