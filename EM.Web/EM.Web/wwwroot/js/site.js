
/* =====================================
   CADASTRO DE ALUNO
===================================== */

.cadastro - container {
    max - width: 1050px;
    padding - top: 35px;
    padding - bottom: 50px;
}

/* Cabeçalho */

.cadastro - header {
    margin - bottom: 22px;
}

.cadastro - header h2 {
    font - size: 26px;
    font - weight: 600;
    color: #273449;
    margin - bottom: 6px;
}

.cadastro - header p {
    color: #7b8492;
    font - size: 14px;
    margin - bottom: 0;
}

/* Card */

.cadastro - card {
    border: 1px solid #e8edf3;
    border - radius: 12px;
    box - shadow: 0 4px 18px rgba(0, 0, 0, 0.05);
}

.cadastro - card.card - body {
    padding: 30px;
}

/* Título da seção */

.form - section - title {
    font - size: 16px;
    font - weight: 600;
    color: #344256;
    padding - bottom: 18px;
    margin - bottom: 22px;
    border - bottom: 1px solid #edf0f4;
}

.form - section - title i {
    margin - right: 7px;
    color: #0d6efd;
}

/* Labels */

.cadastro - card.form - label {
    font - size: 14px;
    font - weight: 500;
    color: #344256;
    margin - bottom: 7px;
}

/* Campos */

.cadastro - card.form - control,
.cadastro - card.form - select {
    min - height: 43px;
    border - radius: 7px;
    border - color: #dce2e9;
    font - size: 14px;
    transition: border - color .2s, box - shadow .2s;
}

.cadastro - card.form - control: focus,
.cadastro - card.form - select:focus {
    border - color: #86b7fe;
    box - shadow: 0 0 0 3px rgba(13, 110, 253, .12);
}

/* Matrícula */

#Matricula {
    font - weight: 600;
    color: #344256;
}

/* Botões */

.cadastro - card.btn {
    min - height: 40px;
    border - radius: 7px;
    padding: 8px 17px;
    font - size: 14px;
    transition: all .2s ease;
}

.cadastro - card.btn - primary {
    background - color: #1769d2;
    border - color: #1769d2;
}

.cadastro - card.btn - primary:hover {
    background - color: #1057b5;
    transform: translateY(-1px);
}

.cadastro - card.btn - outline - secondary:hover {
    transform: translateY(-1px);
}

/* Mensagens de validação */

.cadastro - card.text - danger {
    font - size: 12px;
    margin - top: 5px;
}

.validation - summary:empty {
    display: none;
}

/* Responsividade */

@media(max - width: 767px) {

    .cadastro - container {
        padding: 20px 12px 35px;
    }

    .cadastro - card.card - body {
        padding: 20px 16px;
    }

    .cadastro - header h2 {
        font - size: 22px;
    }

    .cadastro - card.btn {
        flex: 1;
    }

}


/* =====================================
   LISTAGEM DE ALUNOS
===================================== */

.alunos - container {
    max - width: 1050px;
    padding - top: 30px;
    padding - bottom: 50px;
}

/* CABEÇALHO */

.alunos - header {
    display: flex;
    justify - content: space - between;
    align - items: center;
    gap: 15px;
    margin - bottom: 25px;
}

.alunos - header h2 {
    font - size: 26px;
    font - weight: 600;
    color: #273449;
    margin - bottom: 6px;
}

.alunos - header p {
    color: #7b8492;
    font - size: 14px;
    margin - bottom: 0;
}

.btn - novo - aluno {
    border - radius: 7px;
    padding: 10px 17px;
    font - size: 14px;
    white - space: nowrap;
}

/* CARDS */

.alunos - card {
    border: 1px solid #e8edf3;
    border - radius: 12px;
    box - shadow: 0 4px 18px rgba(0, 0, 0, 0.05);
}

.alunos - card.card - body {
    padding: 24px;
}

/* TÍTULOS */

.pesquisa - titulo {
    font - size: 16px;
    font - weight: 600;
    color: #344256;
    margin - bottom: 20px;
}

.pesquisa - titulo i {
    color: #0d6efd;
    margin - right: 7px;
}

/* FORMULÁRIO DE PESQUISA */

.alunos - card.form - label {
    font - size: 13px;
    font - weight: 500;
    color: #344256;
}

.alunos - card.form - control,
.alunos - card.form - select {
    min - height: 42px;
    border - color: #dce2e9;
    border - radius: 7px;
    font - size: 14px;
}

.alunos - card.input - group - text {
    background: #f8fafc;
    border - color: #dce2e9;
    color: #7b8492;
}

.alunos - card.input - group.form - control {
    border - radius: 0 7px 7px 0;
}

.alunos - card.btn {
    border - radius: 7px;
    font - size: 13px;
}

/* TABELA */

.alunos - table {
    margin - bottom: 0;
    font - size: 13px;
}

.alunos - table thead th {
    background: #273449;
    color: #fff;
    font - weight: 600;
    padding: 14px 12px;
    border: none;
    white - space: nowrap;
}

.alunos - table thead th: first - child {
    border - radius: 7px 0 0 0;
}

.alunos - table thead th: last - child {
    border - radius: 0 7px 0 0;
}

.alunos - table tbody td {
    padding: 13px 12px;
    color: #465365;
    border - color: #edf0f4;
    vertical - align: middle;
}

.alunos - table tbody tr {
    transition: background .2s ease;
}

.alunos - table tbody tr:hover {
    background - color: #f5f8fc;
}

/* MATRÍCULA */

.matricula - badge {
    display: inline - block;
    background: #edf4ff;
    color: #1769d2;
    padding: 5px 10px;
    border - radius: 6px;
    font - weight: 600;
}

/* NOME */

.aluno - nome {
    font - weight: 500;
    color: #344256;
    white - space: nowrap;
}

.aluno - nome i {
    color: #8b99aa;
    margin - right: 5px;
}

/* DATA */

.data - aluno {
    white - space: nowrap;
}

.data - aluno i {
    color: #8b99aa;
    margin - right: 5px;
}

/* AÇÕES */

.btn - acao {
    padding: 6px 10px;
    white - space: nowrap;
}

.btn - acao:hover {
    transform: translateY(-1px);
}

/* MENSAGENS */

.alunos - alerta {
    border - radius: 8px;
    font - size: 14px;
}

/* LISTA VAZIA */

.alunos - vazio {
    text - align: center;
    padding: 45px 15px;
}

.alunos - vazio > i {
    font - size: 42px;
    color: #aeb9c8;
}

.alunos - vazio h5 {
    margin - top: 15px;
    color: #344256;
    font - weight: 600;
}

.alunos - vazio p {
    color: #7b8492;
    font - size: 14px;
}

/* RESPONSIVIDADE */

@media(max - width: 767px) {

    .alunos - container {
        padding: 20px 12px 35px;
    }

    .alunos - header {
        align - items: flex - start;
        flex - direction: column;
    }

    .alunos - header h2 {
        font - size: 22px;
    }

    .btn - novo - aluno {
        width: 100 %;
    }

    .alunos - card.card - body {
        padding: 17px;
    }

    .alunos - table {
        min - width: 750px;
    }

    .alunos - table tbody td {
        padding: 10px;
    }

}

