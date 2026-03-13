import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../services/api.service';
import { Autor, CreateAutor, UpdateAutor } from './../models/autor.model';

@Component({
  selector: 'app-autores',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="row mt-4">
      <div class="col-md-8">
        <h2>👤 Autores ({{ autores.length }})</h2>
        <table class="table table-striped" *ngIf="!loading">
          <thead class="table-dark">
            <tr>
              <th>ID</th>
              <th>Nome</th>
              <th>Ações</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let autor of autores">
              <td>{{ autor.id }}</td>
              <td>
                <span *ngIf="!editingId || editingId !== autor.id">
                  {{ autor.nome }}
                </span>
                <input
                  *ngIf="editingId === autor.id"
                  [(ngModel)]="editAutor.nome"
                  class="form-control form-control-sm"
                  (keyup.enter)="salvarEdit(autor.id)"
                  placeholder="Digite novo nome..."
                />
              </td>
              <td>
                <div class="btn-group btn-group-sm" role="group">
                  <!-- Exibe os botões ao clicar no botão Editar -->
                  <button
                    *ngIf="editingId === autor.id"
                    (click)="salvarEdit(autor.id); $event.stopPropagation()"
                    [disabled]="!editAutor.nome.trim()"
                    class="btn btn-success me-1"
                  >
                    💾
                  </button>
                  <button
                    *ngIf="editingId === autor.id"
                    (click)="cancelarEdit()"
                    class="btn btn-secondary me-1"
                  >
                    ❌
                  </button>
                  <!-- Botões da tela principal -->
                  <button
                    *ngIf="!editingId || editingId !== autor.id"
                    (click)="editarAutor(autor)"
                    class="btn btn-warning me-1"
                  >
                    ✏️
                  </button>
                  <button (click)="deletarAutor(autor)" class="btn btn-danger">🗑️</button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
        <div *ngIf="loading" class="alert alert-info">⏳ Carregando autores...</div>
      </div>
      <div class="col-md-4">
        <h5>➕ Novo Autor</h5>
        <div class="card p-3">
          <input
            [(ngModel)]="novoAutor.nome"
            class="form-control mb-2"
            placeholder="Nome do autor"
          />
          <button
            (click)="criarAutor()"
            [disabled]="!novoAutor.nome.trim()"
            class="btn btn-success w-100"
          >
            Criar
          </button>
        </div>
      </div>
    </div>
  `,
})
export class AutoresComponent implements OnInit {
  autores: Autor[] = [];
  novoAutor: CreateAutor = { nome: '' };
  editAutor: UpdateAutor = { nome: '' };
  editingId: number | null = null;
  loading = true;

  constructor(
    private api: ApiService,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit() {
    this.carregarTudo();
  }

  // Refresh automático
  carregarTudo() {
    this.loading = true;
    this.api.getAutores().subscribe({
      next: (autores) => {
        this.autores = autores;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('❌ Erro submit:', err);
        this.loading = false;
        alert('❌ Erro ao carregar tela!');
        this.cdr.detectChanges();
      },
    });
  }

  criarAutor() {
    if (this.novoAutor.nome.trim()) {
      const dados = { nome: this.novoAutor.nome.trim() };
      this.novoAutor = { nome: '' };
      this.cdr.detectChanges();

      this.api.createAutor(dados).subscribe({
        next: () => this.carregarTudo(),
        error: (err) => {
          console.error('❌ Erro create:', err);
          alert('❌ Erro ao cadastrar autor!');
          this.cdr.detectChanges();
        },
      });
    }
  }

  deletarAutor(autor: Autor) {
    if (confirm(`🗑️ Deletar "${autor.nome}"?`)) {
      this.api.deleteAutor(autor.id).subscribe({
        next: () => this.carregarTudo(),
        error: (err) => {
          console.error('❌ Erro delete:', err);
          alert('❌ Erro ao deletar autor!');
          this.cdr.detectChanges();
        },
      });
    }
  }

  editarAutor(autor: Autor) {
    this.editingId = autor.id;
    this.editAutor = { ...autor };
    this.cdr.detectChanges();
  }

  // Salvar edição
  salvarEdit(id: number) {
    if (!this.editAutor.nome?.trim()) return;

    console.log('Salvando:', this.editAutor.nome);

    this.api.updateAutor(id, { nome: this.editAutor.nome.trim() }).subscribe({
      next: () => {
        console.log('✅ Update OK!');
        this.carregarTudo();
        this.cancelarEdit();
      },
      error: (err) => {
        console.error('❌ Erro update:', err);
        alert('❌ Erro ao atualizar autor!');
      },
    });
  }

  cancelarEdit() {
    this.editingId = null;
    this.editAutor = { nome: '' };
    this.cdr.detectChanges();
  }
}
