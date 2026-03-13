import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../services/api.service';
import { Genero, CreateGenero, UpdateGenero } from './../models/genero.model';

@Component({
  selector: 'app-generos',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="row mt-4">
      <div class="col-md-8">
        <h2>📂 Gêneros ({{ generos.length }})</h2>
        <table class="table table-striped" *ngIf="!loading">
          <thead class="table-dark">
            <tr>
              <th>ID</th>
              <th>Nome</th>
              <th>Ações</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let genero of generos">
              <td>{{ genero.id }}</td>
              <td>
                <span *ngIf="!editingId || editingId !== genero.id">
                  {{ genero.nome }}
                </span>
                <input
                  *ngIf="editingId === genero.id"
                  [(ngModel)]="editGenero.nome"
                  class="form-control form-control-sm"
                  (keyup.enter)="salvarEdit(genero.id)"
                  placeholder="Digite novo nome..."
                />
              </td>
              <td>
                <div class="btn-group btn-group-sm" role="group">
                  <!-- Exibe os botões ao clicar no botão Editar -->
                  <button
                    *ngIf="editingId === genero.id"
                    (click)="salvarEdit(genero.id); $event.stopPropagation()"
                    [disabled]="!editGenero.nome.trim()"
                    class="btn btn-success me-1"
                  >
                    💾
                  </button>
                  <button
                    *ngIf="editingId === genero.id"
                    (click)="cancelarEdit()"
                    class="btn btn-secondary me-1"
                  >
                    ❌
                  </button>
                  <!-- Botões da tela principal -->
                  <button
                    *ngIf="!editingId || editingId !== genero.id"
                    (click)="editarGenero(genero)"
                    class="btn btn-warning me-1"
                  >
                    ✏️
                  </button>
                  <button (click)="deletarGenero(genero)" class="btn btn-danger">🗑️</button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
        <div *ngIf="loading" class="alert alert-info">⏳ Carregando gêneros...</div>
      </div>
      <div class="col-md-4">
        <h5>➕ Novo Gênero</h5>
        <div class="card p-3">
          <input
            [(ngModel)]="novoGenero.nome"
            class="form-control mb-2"
            placeholder="Nome do gênero"
          />
          <button
            (click)="criarGenero()"
            [disabled]="!novoGenero.nome.trim()"
            class="btn btn-success w-100"
          >
            Criar
          </button>
        </div>
      </div>
    </div>
  `,
})
export class GenerosComponent implements OnInit {
  generos: Genero[] = [];
  novoGenero: CreateGenero = { nome: '' };
  editGenero: UpdateGenero = { nome: '' };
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
    this.api.getGeneros().subscribe({
      next: (data) => {
        this.generos = data;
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

  criarGenero() {
    if (this.novoGenero.nome.trim()) {
      const dados = { nome: this.novoGenero.nome.trim() };
      this.novoGenero = { nome: '' };
      this.cdr.detectChanges();

      this.api.createGenero(dados).subscribe({
        next: () => this.carregarTudo(),
        error: (err) => {
          console.error('❌ Erro create:', err);
          alert('❌ Erro ao cadastrar gênero!');
          this.cdr.detectChanges();
        },
      });
    }
  }

  deletarGenero(genero: Genero) {
    if (confirm(`🗑️ Deletar "${genero.nome}"?`)) {
      this.api.deleteGenero(genero.id).subscribe({
        next: () => {
          this.carregarTudo();
          console.log(`Gênero ${genero.nome} deletado!`);
        },
        error: (err) => {
          console.error('❌ Erro delete:', err);
          alert('❌ Erro ao deletar gênero!');
          this.cdr.detectChanges();
        },
      });
    }
  }

  editarGenero(genero: Genero) {
    this.editingId = genero.id;
    this.editGenero = { ...genero };
    this.cdr.detectChanges();
  }

  salvarEdit(id: number) {
    if (!this.editGenero.nome?.trim()) return;

    console.log('Salvando:', this.editGenero.nome);

    this.api.updateGenero(id, { nome: this.editGenero.nome.trim() }).subscribe({
      next: () => {
        console.log('✅ Update OK!');
        this.carregarTudo();
        this.cancelarEdit();
      },
      error: (err) => {
        console.error('❌ Erro update:', err);
        alert('❌ Erro ao atualizar gênero!');
      },
    });
  }

  cancelarEdit() {
    this.editingId = null;
    this.editGenero = { nome: '' };
    this.cdr.detectChanges();
  }
}
