using GalaSoft.MvvmLight.Command;
using InstaFakeAnalyzerClient.ApiServices;
using System;
using System.ComponentModel;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;

namespace InstaFakeAnalyzerClient.ViewModel
{
    public class ConfiguracaoIAVM : INotifyPropertyChanged
    {
        private readonly ConfiguracaoIAService _service;
        private string? _provedorPrincipal;
        private string _provedorReserva = "";
        private string _mensagemValidacao = "";
        private bool _ocupado;
        private bool _carregado;

        public ConfiguracaoIAVM(ConfiguracaoIAService service)
        {
            _service = service;
            SalvarCommand = new RelayCommand(
                async () => await SalvarAsync(),
                () => _carregado && !_ocupado);
        }

        public RelayCommand SalvarCommand { get; }

        public string? ProvedorPrincipal
        {
            get => _provedorPrincipal;
            set
            {
                _provedorPrincipal = value;
                OnPropertyChanged();
            }
        }

        public string ProvedorReserva
        {
            get => _provedorReserva;
            set
            {
                _provedorReserva = value ?? "";
                OnPropertyChanged();
            }
        }

        public string MensagemValidacao
        {
            get => _mensagemValidacao;
            private set
            {
                _mensagemValidacao = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(MensagemValidacaoVisibility));
            }
        }

        public Visibility MensagemValidacaoVisibility =>
            string.IsNullOrEmpty(MensagemValidacao)
                ? Visibility.Collapsed
                : Visibility.Visible;

        public event Action? SalvamentoConcluido;
        public event PropertyChangedEventHandler? PropertyChanged;

        public async Task CarregarAsync()
        {
            if (_ocupado || _carregado)
                return;

            DefinirOcupado(true);
            MensagemValidacao = "";

            try
            {
                var (principal, reserva) = await _service.ObterAsync();
                ProvedorPrincipal = principal;
                ProvedorReserva = reserva ?? "";
                _carregado = true;
            }
            catch (HttpRequestException)
            {
                MensagemValidacao = "Não foi possível carregar a configuração de IA. Confira se a API está disponível.";
            }
            catch (TaskCanceledException)
            {
                MensagemValidacao = "A consulta da configuração de IA excedeu o tempo limite.";
            }
            finally
            {
                DefinirOcupado(false);
            }
        }

        private async Task SalvarAsync()
        {
            if (!_carregado || _ocupado)
                return;

            MensagemValidacao = "";
            var principal = ProvedorPrincipal;
            var reserva = string.IsNullOrEmpty(ProvedorReserva) ? null : ProvedorReserva;

            if (string.IsNullOrWhiteSpace(principal))
            {
                MensagemValidacao = "Escolha a IA principal.";
                return;
            }

            if (string.Equals(principal, reserva, StringComparison.OrdinalIgnoreCase))
            {
                MensagemValidacao = "Escolha uma IA de reserva diferente da principal.";
                return;
            }

            DefinirOcupado(true);

            try
            {
                await _service.SalvarAsync(principal, reserva);
            }
            catch (HttpRequestException ex)
            {
                MensagemValidacao = ex.StatusCode is { } status
                    ? $"A API recusou o salvamento (HTTP {(int)status})."
                    : $"Falha ao chamar a API: {ex.Message}";
                return;
            }
            catch (TaskCanceledException)
            {
                MensagemValidacao = "O salvamento excedeu o tempo limite. Reabra a tela para consultar a configuração atual.";
                return;
            }
            finally
            {
                DefinirOcupado(false);
            }

            SalvamentoConcluido?.Invoke();
        }

        private void DefinirOcupado(bool ocupado)
        {
            _ocupado = ocupado;
            SalvarCommand.RaiseCanExecuteChanged();
        }

        private void OnPropertyChanged([CallerMemberName] string? nome = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nome));
        }
    }
}