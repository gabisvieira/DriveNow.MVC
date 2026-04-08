using DriveNow.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace DriveNow.MVC.Controllers
{
    public class LocacoesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LocacoesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Nova()
        {
            var model = new LocacaoViewModel
            {
                DataRetirada = DateTime.Today,
                DataDevolucao = DateTime.Today.AddDays(1)
            };

            await CarregarListas(model);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Nova(LocacaoViewModel model)
        {
  
            if (!ModelState.IsValid)
            {
                await CarregarListas(model);
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("DriveNowAPI");

            var locacao = new
            {
                clienteId = model.ClienteId,
                veiculoId = model.VeiculoId,
                dataRetirada = model.DataRetirada,
                dataDevolucao = model.DataDevolucao,
                valorTotal = 0
            };

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var json = JsonSerializer.Serialize(locacao, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/locacoes", content);

            if (response.IsSuccessStatusCode)
            {
                var novoModel = new LocacaoViewModel
                {
                    DataRetirada = DateTime.Today,
                    DataDevolucao = DateTime.Today.AddDays(1),
                    MensagemSucesso = "Locação cadastrada com sucesso."
                };

                await CarregarListas(novoModel);
                return View(novoModel);
            }

            var erro = await response.Content.ReadAsStringAsync();
            model.MensagemErro = erro;

            await CarregarListas(model);
            return View(model);
        }

        private async Task CarregarListas(LocacaoViewModel model)
        {
            var client = _httpClientFactory.CreateClient("DriveNowAPI");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var clientesResponse = await client.GetAsync("api/clientes");
            if (clientesResponse.IsSuccessStatusCode)
            {
                var clientesJson = await clientesResponse.Content.ReadAsStringAsync();
                var clientes = JsonSerializer.Deserialize<List<ClienteViewModel>>(clientesJson, options);

                model.Clientes = clientes ?? new List<ClienteViewModel>();
            }

            var veiculosResponse = await client.GetAsync("api/veiculos");
            if (veiculosResponse.IsSuccessStatusCode)
            {
                var veiculosJson = await veiculosResponse.Content.ReadAsStringAsync();
                var veiculos = JsonSerializer.Deserialize<List<VeiculoViewModel>>(veiculosJson, options);

                model.Veiculos = veiculos ?? new List<VeiculoViewModel>();
            }
        }
    }
}