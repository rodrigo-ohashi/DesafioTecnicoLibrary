import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Livro, CreateLivro } from './../models/livro.model';
import { Autor, CreateAutor } from './../models/autor.model';
import { Genero, CreateGenero } from './../models/genero.model';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private apiUrl = 'https://localhost:7279/api/v1'; // API - Library.API

  constructor(private http: HttpClient) {}

  // Endpoint - Autores
  getAutores(): Observable<Autor[]> {
    return this.http.get<Autor[]>(`${this.apiUrl}/autores`);
  }
  createAutor(autor: CreateAutor): Observable<Autor> {
    return this.http.post<Autor>(`${this.apiUrl}/autores`, autor);
  }
  updateAutor(id: number, autor: CreateAutor): Observable<Autor> {
    return this.http.put<Autor>(`${this.apiUrl}/autores/${id}`, autor);
  }
  deleteAutor(id: number): Observable<Autor> {
    return this.http.delete<Autor>(`${this.apiUrl}/autores/${id}`);
  }

  // Endpoint - Gêneros
  getGeneros(): Observable<Genero[]> {
    return this.http.get<Genero[]>(`${this.apiUrl}/generos`);
  }
  createGenero(genero: CreateGenero): Observable<Genero> {
    return this.http.post<Genero>(`${this.apiUrl}/generos`, genero);
  }
  updateGenero(id: number, genero: CreateGenero): Observable<Genero> {
    return this.http.put<Genero>(`${this.apiUrl}/generos/${id}`, genero);
  }
  deleteGenero(id: number): Observable<Genero> {
    return this.http.delete<Genero>(`${this.apiUrl}/generos/${id}`);
  }

  // Endpoint - Livros
  getLivros(): Observable<Livro[]> {
    return this.http.get<Livro[]>(`${this.apiUrl}/livros`);
  }
  createLivro(livro: CreateLivro): Observable<Livro> {
    return this.http.post<Livro>(`${this.apiUrl}/livros`, livro);
  }
  updateLivro(id: number, livro: CreateLivro): Observable<Livro> {
    return this.http.put<Livro>(`${this.apiUrl}/livros/${id}`, livro);
  }
  deleteLivro(id: number): Observable<Livro> {
    return this.http.delete<Livro>(`${this.apiUrl}/livros/${id}`);
  }
}
