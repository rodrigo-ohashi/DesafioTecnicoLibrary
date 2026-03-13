import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LivrosComponent } from './livros/livros.component';
import { AutoresComponent } from './autores/autores.component';
import { GenerosComponent } from './generos/generos.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, LivrosComponent, AutoresComponent, GenerosComponent],
  template: `
    <nav class="navbar navbar-dark bg-primary p-3">
      <span class="navbar-brand h1 mb-0">Biblioteca Siemens</span>
    </nav>
    <div class="container mt-4">
      <app-autores></app-autores>
      <hr class="divider my-5" />
      <app-generos></app-generos>
      <hr class="divider my-5" />
      <app-livros></app-livros>
    </div>
  `,
  styles: [
    `
      .container {
        max-width: 1200px;
      }

      .divider {
        height: 8px;
        border: none;
        background: linear-gradient(to right, #0d6efd, #6610f2);
        margin: 4rem 0;
        border-radius: 3px;
      }
    `,
  ],
})
export class AppComponent {}
