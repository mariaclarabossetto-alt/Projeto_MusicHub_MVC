document.addEventListener('DOMContentLoaded', function () {
    const inputFoto = document.getElementById('foto-input');
    const previewFoto = document.getElementById('foto-preview');
    const placeholderFoto = document.getElementById('foto-placeholder');

    if (!inputFoto) return;

    inputFoto.addEventListener('change', function (event) {
        const arquivo = event.target.files[0];

        if (!arquivo) return;

        // Valida os mesmos formatos definidos no atributo accept do Razor
        const tiposPermitidos = ['image/jpeg', 'image/png', 'image/webp'];
        if (!tiposPermitidos.includes(arquivo.type)) {
            alert('Por favor, selecione uma imagem nos formatos JPG, PNG ou WEBP.');
            inputFoto.value = ''; // Limpa o input inválido
            return;
        }

        const leitor = new FileReader();

        leitor.onload = function (e) {
            previewFoto.src = e.target.result;
            previewFoto.classList.remove('oculto');

            if (placeholderFoto) {
                placeholderFoto.classList.add('oculto');
            }
        };

        leitor.readAsDataURL(arquivo);
    });
});