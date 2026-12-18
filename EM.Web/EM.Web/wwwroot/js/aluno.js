
document.addEventListener("DOMContentLoaded", function () {

    // ==========================================
    // 1. FORMATAÇÃO DE CPF
    // ==========================================

    function formatarCPF(valor) {

        let cpf = valor.replace(/\D/g, "");

        cpf = cpf.substring(0, 11);

        cpf = cpf.replace(/^(\d{3})(\d)/, "$1.$2");
        cpf = cpf.replace(/^(\d{3})\.(\d{3})(\d)/, "$1.$2.$3");
        cpf = cpf.replace(/\.(\d{3})(\d)/, ".$1-$2");

        return cpf;
    }

    // CPF nos formulários
    document.querySelectorAll(".cpf, #CPF").forEach(function (campo) {

        campo.value = formatarCPF(campo.value);

        campo.addEventListener("input", function () {

            campo.value = formatarCPF(campo.value);

        });

    });

    // CPF na tabela de alunos
    document.querySelectorAll(".cpf-formatado").forEach(function (campo) {

        campo.textContent = formatarCPF(campo.textContent.trim());

    });


    // ==========================================
    // 2. CONTROLE DA MATRÍCULA
    // ==========================================

    const matricula = document.getElementById("Matricula");

    const aumentar = document.getElementById("aumentarMatricula");

    const diminuir = document.getElementById("diminuirMatricula");

    if (matricula) {

        const minimo = 1;
        const maximo = 999999999;

        function atualizarMatricula(valor) {

            valor = Number(valor);

            if (!Number.isFinite(valor)) {
                valor = minimo;
            }

            valor = Math.max(minimo, Math.min(maximo, valor));

            matricula.value = valor;

            if (diminuir) {
                diminuir.disabled = valor <= minimo;
            }

            if (aumentar) {
                aumentar.disabled = valor >= maximo;
            }
        }

        atualizarMatricula(matricula.value);

        if (aumentar) {

            aumentar.addEventListener("click", function () {

                atualizarMatricula(Number(matricula.value) + 1);

            });

        }

        if (diminuir) {

            diminuir.addEventListener("click", function () {

                atualizarMatricula(Number(matricula.value) - 1);

            });

        }
    }


    // ==========================================
    // 3. DATA DE NASCIMENTO
    // ==========================================

    const nascimentoTexto = document.getElementById("NascimentoTexto");

    const nascimentoCalendario = document.getElementById("NascimentoCalendario");

    const abrirCalendario = document.getElementById("abrirCalendario");

    // Compatibilidade com formulário antigo que utiliza
    // somente input type="date" com id Nascimento.
    const nascimentoAntigo = document.getElementById("Nascimento");

    function dataHojeISO() {

        const hoje = new Date();

        const ano = hoje.getFullYear();
        const mes = String(hoje.getMonth() + 1).padStart(2, "0");
        const dia = String(hoje.getDate()).padStart(2, "0");

        return `${ano}-${mes}-${dia}`;
    }

    function validarData(ano, mes, dia) {

        const anoNumero = Number(ano);
        const mesNumero = Number(mes);
        const diaNumero = Number(dia);

        if (
            anoNumero < 1 ||
            anoNumero > new Date().getFullYear() ||
            mesNumero < 1 ||
            mesNumero > 12 ||
            diaNumero < 1 ||
            diaNumero > 31
        ) {
            return false;
        }

        const data = new Date(anoNumero, mesNumero - 1, diaNumero);

        return (
            data.getFullYear() === anoNumero &&
            data.getMonth() === mesNumero - 1 &&
            data.getDate() === diaNumero
        );
    }

    function converterParaISO(valor) {

        const partes = valor.split("/");

        if (partes.length !== 3) {
            return "";
        }

        const [dia, mes, ano] = partes;

        if (
            !/^\d{2}$/.test(dia) ||
            !/^\d{2}$/.test(mes) ||
            !/^\d{4}$/.test(ano)
        ) {
            return "";
        }

        if (!validarData(ano, mes, dia)) {
            return "";
        }

        return `${ano}-${mes}-${dia}`;
    }

    function converterParaBrasileiro(valor) {

        if (!valor) return "";

        const partes = valor.split("-");

        if (partes.length !== 3) return "";

        return `${partes[2]}/${partes[1]}/${partes[0]}`;
    }


    // ==========================================
    // 4. FORMULÁRIO COM CAMPO DE TEXTO + CALENDÁRIO
    // ==========================================

    if (nascimentoTexto && nascimentoCalendario) {

        const formulario = nascimentoTexto.closest("form");

        nascimentoCalendario.max = dataHojeISO();

        // Posiciona o controle nativo junto ao botão
        // para que o calendário abra próximo ao campo.
        if (abrirCalendario) {

            nascimentoCalendario.style.position = "absolute";
            nascimentoCalendario.style.right = "0";
            nascimentoCalendario.style.top = "0";
            nascimentoCalendario.style.width = "44px";
            nascimentoCalendario.style.height = "100%";
            nascimentoCalendario.style.opacity = "0";
            nascimentoCalendario.style.pointerEvents = "none";

            const grupo = abrirCalendario.parentElement;

            if (grupo) {
                grupo.style.position = "relative";
            }

            abrirCalendario.addEventListener("click", function () {

                try {

                    if (typeof nascimentoCalendario.showPicker === "function") {

                        nascimentoCalendario.showPicker();

                    } else {

                        nascimentoCalendario.click();

                    }

                } catch (erro) {

                    nascimentoCalendario.focus();
                    nascimentoCalendario.click();

                }

            });
        }

        // Formata a data durante a digitação.
        nascimentoTexto.addEventListener("input", function () {

            let numeros = nascimentoTexto.value.replace(/\D/g, "");

            // Limita a 8 números: DDMMYYYY.
            numeros = numeros.substring(0, 8);

            let valor = numeros;

            if (numeros.length > 4) {

                valor = numeros.substring(0, 2) + "/" +
                    numeros.substring(2, 4) + "/" +
                    numeros.substring(4, 8);

            } else if (numeros.length > 2) {

                valor = numeros.substring(0, 2) + "/" +
                    numeros.substring(2, 4);

            }

            nascimentoTexto.value = valor;

            // Limpa a data anterior enquanto a nova
            // ainda não estiver completamente válida.
            nascimentoCalendario.value = "";

            const iso = converterParaISO(valor);

            if (iso && iso <= nascimentoCalendario.max) {

                nascimentoCalendario.value = iso;

            }

            nascimentoTexto.setCustomValidity("");

        });

        // Valida a data digitada.
        function validarNascimento() {

            const valor = nascimentoTexto.value.trim();

            nascimentoTexto.setCustomValidity("");

            nascimentoCalendario.value = "";

            if (!valor) {

                nascimentoTexto.setCustomValidity(
                    "Informe a data de nascimento."
                );

                return false;
            }

            if (!/^\d{2}\/\d{2}\/\d{4}$/.test(valor)) {

                nascimentoTexto.setCustomValidity(
                    "Informe a data no formato DD/MM/AAAA."
                );

                return false;
            }

            const [dia, mes, ano] = valor.split("/");

            if (!validarData(ano, mes, dia)) {

                nascimentoTexto.setCustomValidity(
                    "Informe uma data de nascimento válida."
                );

                return false;
            }

            const iso = `${ano}-${mes}-${dia}`;

            if (iso > nascimentoCalendario.max) {

                nascimentoTexto.setCustomValidity(
                    "A data de nascimento não pode ser futura."
                );

                return false;
            }

            nascimentoCalendario.value = iso;

            return true;
        }

        nascimentoTexto.addEventListener("blur", validarNascimento);

        // Atualiza o campo de texto quando selecionar
        // uma data pelo calendário nativo.
        nascimentoCalendario.addEventListener("change", function () {

            if (!nascimentoCalendario.value) return;

            nascimentoTexto.value = converterParaBrasileiro(
                nascimentoCalendario.value
            );

            nascimentoTexto.setCustomValidity("");

        });

        // Validação antes do envio.
        if (formulario) {

            formulario.addEventListener("submit", function (event) {

                if (!validarNascimento()) {

                    event.preventDefault();

                    nascimentoTexto.reportValidity();

                }

            });

        }

        // Inicializa o campo com a data já carregada.
        if (nascimentoCalendario.value) {

            nascimentoTexto.value = converterParaBrasileiro(
                nascimentoCalendario.value
            );

        }

    }


    // ==========================================
    // 5. COMPATIBILIDADE COM INPUT DATE ANTIGO
    // ==========================================

    else if (nascimentoAntigo && nascimentoAntigo.type === "date") {

        nascimentoAntigo.max = dataHojeISO();

        function validarNascimentoAntigo() {

            const valor = nascimentoAntigo.value;

            nascimentoAntigo.setCustomValidity("");

            if (!valor) return true;

            const resultado = valor.match(
                /^(\d{4})-(\d{2})-(\d{2})$/
            );

            if (!resultado) {

                nascimentoAntigo.setCustomValidity(
                    "O ano deve possuir exatamente 4 dígitos."
                );

                return false;
            }

            const [, ano, mes, dia] = resultado;

            if (!validarData(ano, mes, dia)) {

                nascimentoAntigo.setCustomValidity(
                    "Informe uma data válida."
                );

                return false;
            }

            if (valor > nascimentoAntigo.max) {

                nascimentoAntigo.setCustomValidity(
                    "A data de nascimento não pode ser futura."
                );

                return false;
            }

            return true;
        }

        nascimentoAntigo.addEventListener(
            "change",
            validarNascimentoAntigo
        );

        nascimentoAntigo.addEventListener(
            "input",
            validarNascimentoAntigo
        );

        const formulario = nascimentoAntigo.closest("form");

        if (formulario) {

            formulario.addEventListener("submit", function (event) {

                if (!validarNascimentoAntigo()) {

                    event.preventDefault();

                    nascimentoAntigo.reportValidity();

                }

            });

        }

    }

});
