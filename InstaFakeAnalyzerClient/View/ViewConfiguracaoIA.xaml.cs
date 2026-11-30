using System;
using System.Windows;
using InstaFakeAnalyzerClient.ViewModel;

namespace InstaFakeAnalyzerClient.View
{
    public partial class ViewConfiguracaoIA : Window
    {
        private readonly ConfiguracaoIAVM _viewModel;

        public ViewConfiguracaoIA(ConfiguracaoIAVM viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;
            DataContext = _viewModel;
            Loaded += async (_, _) => await _viewModel.CarregarAsync();
            _viewModel.SalvamentoConcluido += FecharAposSalvar;
        }

        private void FecharAposSalvar()
        {
            DialogResult = true;
        }

        protected override void OnClosed(EventArgs e)
        {
            _viewModel.SalvamentoConcluido -= FecharAposSalvar;
            base.OnClosed(e);
        }
    }
}