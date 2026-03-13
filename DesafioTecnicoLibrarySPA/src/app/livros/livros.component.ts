import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../services/api.service';
import { Livro, CreateLivro, UpdateLivro } from './../models/livro.model';
import { Autor } from './../models/autor.model';
import { Genero } from './../models/genero.model';

@Component({
  selector: 'app-livros',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="row mt-4">
      <div class="col-md-8">
        <h2>📚 Livros ({{ livros.length }})</h2>
        <table class="table table-striped" *ngIf="livros.length">
          <thead class="table-dark">
            <tr>
              <th>ID</th>
              <th>Título</th>
              <th>Autor</th>
              <th>Gênero</th>
              <th>Ações</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let livro of livros">
              <td>{{ livro.id }}</td>
              <td>
                <span *ngIf="!editingId || editingId !== livro.id">
                  {{ livro.titulo }}
                </span>
                <input
                  *ngIf="editingId === livro.id"
                  [(ngModel)]="editLivro.titulo"
                  class="form-control form-control-sm"
                  (keyup.enter)="salvarEdit(livro)"
                  placeholder="Digite novo título..."
                />
              </td>
              <td>{{ buscarAutor(livro.autorId)?.nome || 'N/A' }}</td>
              <td>{{ buscarGenero(livro.generoId)?.nome || 'N/A' }}</td>
              <td>
                <div class="btn-group btn-group-sm" role="group">
                  <!-- Exibe os botões ao clicar no botão Editar -->
                  <button
                    *ngIf="editingId === livro.id"
                    (click)="salvarEdit(livro); $event.stopPropagation()"
                    [disabled]="!editLivro.titulo.trim()"
                    class="btn btn-success me-1"
                  >
                    💾
                  </button>
                  <button
                    *ngIf="editingId === livro.id"
                    (click)="cancelarEdit()"
                    class="btn btn-secondary me-1"
                  >
                    ❌
                  </button>
                  <!-- Botões da tela principal -->
                  <button
                    *ngIf="!editingId || editingId !== livro.id"
                    (click)="editarLivro(livro)"
                    class="btn btn-warning me-1"
                  >
                    ✏️
                  </button>
                  <button (click)="deletarLivro(livro)" class="btn btn-danger">🗑️</button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
        <div *ngIf="!livros.length" class="alert alert-info">Carregando livros...</div>
      </div>
      <div class="col-md-4">
        <h5>➕ Novo Livro</h5>
        <div class="card p-3">
          <input [(ngModel)]="novoLivro.titulo" class="form-control mb-2" placeholder="Título" />
          <select [(ngModel)]="novoLivro.autorId" class="form-select mb-2">
            <option value="0">Autor...</option>
            <option *ngFor="let autor of autores" [value]="autor.id">{{ autor.nome }}</option>
          </select>
          <select [(ngModel)]="novoLivro.generoId" class="form-select mb-3">
            <option value="0">Gênero...</option>
            <option *ngFor="let genero of generos" [value]="genero.id">{{ genero.nome }}</option>
          </select>
          <button (click)="criarLivro()" [disabled]="!isFormValid()" class="btn btn-success w-100">
            Criar
          </button>
        </div>
      </div>
    </div>
  `,
})
export class LivrosComponent implements OnInit {
  livros: Livro[] = [];
  autores: Autor[] = [];
  generos: Genero[] = [];
  novoLivro: CreateLivro = {
    titulo: '',
    autorId: 0,
    generoId: 0,
  };
  editLivro: UpdateLivro = { titulo: '', autorId: 0, generoId: 0 };
  editingId: number | null = null;
  loading = true;

  constructor(
    private api: ApiService,
    private cdr: ChangeDetectorRef,
  ) {
    this.editLivro = { titulo: '', autorId: 0, generoId: 0 };
  }

  ngOnInit() {
    this.carregarTudo();
  }

  // Refresh automático
  carregarTudo() {
    this.loading = true;

    this.api.getAutores().subscribe((autores) => {
      this.autores = autores;
      this.cdr.detectChanges();
      this.api.getGeneros().subscribe((generos) => {
        this.generos = generos;
        this.cdr.detectChanges();
        this.api.getLivros().subscribe({
          next: (livros) => {
            this.livros = livros;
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
      });
    });
  }

  criarLivro() {
    if (this.isFormValid()) {
      const dados = { ...this.novoLivro };
      this.novoLivro = { titulo: '', autorId: 0, generoId: 0 };
      this.cdr.detectChanges();

      this.api.createLivro(dados).subscribe({
        next: () => this.carregarTudo(),
        error: (err) => {
          console.error('❌ Erro create:', err);
          alert('❌ Erro ao cadastrar livro!');
          this.cdr.detectChanges();
        },
      });
    }
  }

  deletarLivro(livro: Livro) {
    if (confirm(`🗑️ Deletar "${livro.titulo}"?`)) {
      this.api.deleteLivro(livro.id).subscribe({
        next: () => {
          this.carregarTudo();
          console.log(`Livro ${livro.titulo} deletado!`);
        },
        error: (err) => {
          console.error('❌ Erro delete:', err);
          alert('❌ Erro ao deletar livro!');
          this.cdr.detectChanges();
        },
      });
    }
  }

  editarLivro(livro: Livro) {
    this.editingId = livro.id;
    this.editLivro = {
      titulo: livro.titulo || '',
      autorId: livro.autorId || 0,
      generoId: livro.generoId || 0,
    };
    this.cdr.detectChanges();
  }

  salvarEdit(livro: Livro) {
    if (!this.editLivro.titulo?.trim()) return;

    console.log('Salvando:', this.editLivro.titulo);

    this.api
      .updateLivro(livro.id, {
        titulo: this.editLivro.titulo.trim(),
        autorId: livro.autorId,
        generoId: livro.generoId,
      })
      .subscribe({
        next: () => {
          console.log('✅ Update OK!');
          this.carregarTudo();
          this.cancelarEdit();
        },
        error: (err) => {
          console.error('❌ Erro update:', err);
          alert('❌ Erro ao atualizar livro!');
        },
      });
  }

  cancelarEdit() {
    this.editingId = null;
    this.editLivro = { titulo: '', autorId: 0, generoId: 0 };
    this.cdr.detectChanges();
  }

  isFormValid() {
    return !!(
      this.novoLivro.titulo.trim() &&
      this.novoLivro.autorId > 0 &&
      this.novoLivro.generoId > 0
    );
  }

  buscarAutor(id: number): Autor | null {
    return this.autores.find((a) => a.id === id) || null;
  }
  buscarGenero(id: number): Genero | null {
    return this.generos.find((g) => g.id === id) || null;
  }
}
